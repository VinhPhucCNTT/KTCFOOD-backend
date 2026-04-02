namespace Backend.Services;

using System.Linq.Expressions;
using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class MaterialAndPackagingService(AppDbContext context) : IMaterialAndPackagingService
{
    private async Task<bool> TrySaveChangesAsync()
    {
        try
        {
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return false;
        }
        return true;
    }

    // [MATERIAL IMPORT]

    public async Task<MaterialImportResponse?> GetMaterialImportByIdAsync(int importId)
    {
        var import = await context.MaterialImports.FirstOrDefaultAsync(mi => mi.Id == importId);
        return import is null ? null : new MaterialImportResponse(import);
    }

    public async Task<QueryResponse<MaterialImportResponse>> QueryMaterialImportsAsync(QuerySpecification<MaterialImport> spec)
    {
        var response = await QueryResponse<MaterialImportResponse>.CreateAsync(context.MaterialImports, spec, mi => new MaterialImportResponse(mi));
        return response;
    }

    public async Task<List<MaterialImportResponse>?> CreateMaterialImportsAsync(List<MaterialImportRequest> request, MaterialImportReason importReason, int? originId)
    {
        if (importReason != MaterialImportReason.InventoryAdjustment)
        {
            if ((importReason == MaterialImportReason.Purchased &&
                !await context.Suppliers.AnyAsync(s => s.Id == originId))
                ||
                (importReason == MaterialImportReason.BatchCanceled &&
                !await context.ProductionBatches.AnyAsync(b => b.Id == originId)))
            {
                return null;
            }
        }

        foreach (var r in request)
            if (!await context.Materials.AnyAsync(m => m.Id == r.MaterialId))
                return null;

        var matImports = new List<MaterialImport>();
        foreach (var r in request)
        {
            if (r.Quantity < 0 && importReason != MaterialImportReason.InventoryAdjustment) return null;
            var matImport = new MaterialImport
            {
                ImportReason = importReason,
                MaterialId = r.MaterialId,
                Quantity = r.Quantity,
                ImportCost = r.ImportCost,
                ImportDate = r.ImportDate,
                Status = r.Note
            };

            switch (importReason)
            {
                case MaterialImportReason.Purchased:
                    matImport.SupplierId = originId;
                    matImport.ProductionBatchId = null;
                    break;
                case MaterialImportReason.BatchCanceled:
                    matImport.SupplierId = null;
                    matImport.ProductionBatchId = originId;
                    break;
                default: // Correction
                    matImport.SupplierId = null;
                    matImport.ProductionBatchId = null;
                    break;
            }

            matImports.Add(matImport);
        }

        using (var transaction = await context.Database.BeginTransactionAsync())
        {
            try
            {
                context.MaterialImports.AddRange(matImports);
                await context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                await transaction.RollbackAsync();
                return null;
            }
        }

        var response = matImports.Select(mi => new MaterialImportResponse(mi)).ToList();

        return response;
    }

    // public async Task<bool?> INTERNAL_RemoveMaterialImportAsync(int matImportId)
    // {
    //     var matImport = await context.MaterialImports.FirstOrDefaultAsync(mi => mi.Id == matImportId);
    //     if (matImport is null)
    //         return null;

    //     context.MaterialImports.Remove(matImport);
    //     await context.SaveChangesAsync();
    //     return true;
    // }

    // [MATERIAL EXPORT]

    public async Task<MaterialExportResponse?> GetMaterialExportByIdAsync(int exportId)
    {
        var export = await context.MaterialExports.FirstOrDefaultAsync(me => me.Id == exportId);
        return export is null ? null : new MaterialExportResponse(export);
    }

    public async Task<QueryResponse<MaterialExportResponse>> QueryMaterialExportsAsync(QuerySpecification<MaterialExport> spec)
    {
        var response = await QueryResponse<MaterialExportResponse>.CreateAsync(context.MaterialExports, spec, me => new MaterialExportResponse(me));
        return response;
    }

    public async Task<List<MaterialExportResponse>?> CreateMaterialExportsAsync(int batchId, int productId)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null || !await context.Products.AnyAsync(p => p.Id == productId))
            return null;

        var boms = await context.BOMs.Where(b => b.IsMaterial && b.ProductId == productId).ToListAsync();
        if (boms.Count == 0)
            return null;

        var dateNow = DateOnly.FromDateTime(DateTime.Now);
        var materialExports = new List<MaterialExport>();
        foreach (var b in boms)
        {
            if (b.MaterialId is null || b.QuantityPerUnit < 0) return null;

            var remaining = await GetMaterialAvailableQuantity(b.MaterialId ?? -1); // Null check handled
            var required = batch.PlannedQuantity * b.QuantityPerUnit;
            if (remaining < required) return null;

            var materialExport = new MaterialExport
            {
                MaterialId = b.MaterialId ?? -1,
                ProductionBatchId = batchId,
                Quantity = b.QuantityPerUnit * batch.PlannedQuantity,
                ExportDate = dateNow
            };
            materialExports.Add(materialExport);
        }

        using (var transaction = await context.Database.BeginTransactionAsync())
        {
            try
            {
                context.MaterialExports.AddRange(materialExports);
                await context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                await transaction.RollbackAsync();
                return null;
            }
        }

        var response = materialExports.Select(me => new MaterialExportResponse(me)).ToList();
        return response;
    }

    // public async Task<bool?> INTERNAL_RemoveMaterialExportAsync(int matExportId)
    // {
    //     var matExport = await context.MaterialExports.FirstOrDefaultAsync(mi => mi.Id == matExportId);
    //     if (matExport is null)
    //         return null;

    //     context.MaterialExports.Remove(matExport);
    //     await context.SaveChangesAsync();
    //     return true;
    // }

    // [MATERIALS]

    public async Task<MaterialResponse?> GetMaterialByIdAsync(int materialId)
    {
        var material = await context.Materials.FirstOrDefaultAsync(m => m.Id == materialId);
        return material is null ? null : new MaterialResponse(material);
    }

    public async Task<decimal?> GetMaterialAvailableQuantity(int materialId)
    {
        if (!context.Materials.Any(m => m.Id == materialId))
            return null;

        decimal exportQuantities = await context.MaterialExports.Where(me => me.MaterialId == materialId).SumAsync(me => me.Quantity);
        decimal importQuantities = await context.MaterialImports.Where(mi => mi.MaterialId == materialId).SumAsync(mi => mi.Quantity);

        return importQuantities - exportQuantities;
    }

    public async Task<QueryResponse<MaterialResponse>> QueryMaterialsAsync(QuerySpecification<Material> spec)
    {
        var response = await QueryResponse<Material>.CreateAsync(context.Materials, spec, m => new MaterialResponse(m));
        return response;
    }

    public async Task<MaterialResponse?> CreateMaterialAsync(MaterialRequest request)
    {
        if (await context.Materials.AnyAsync(m => m.Name == request.Name))
            return null;

        var material = new Material
        {
            Name = request.Name,
            Unit = request.Unit,
            Type = request.Type,
            Note = request.Note,
        };
        context.Materials.Add(material);

        if (!await TrySaveChangesAsync())
            return null;

        return new MaterialResponse(material);
    }

    public async Task<MaterialResponse?> UpdateMaterialAsync(int matId, MaterialRequest request)
    {
        var material = await context.Materials.FirstOrDefaultAsync(m => m.Id == matId);
        if (material is null)
            return null;

        material.Name = request.Name;
        material.Unit = request.Unit;
        material.Type = request.Type;
        material.Note = request.Note;

        if (!await TrySaveChangesAsync())
            return null;

        return new MaterialResponse(material);
    }

    public async Task<bool> RemoveMaterialAsync(int matId)
    {
        var material = await context.Materials.FirstOrDefaultAsync(m => m.Id == matId);
        if (material is null)
            return false;

        context.Materials.Remove(material);
        if (!await TrySaveChangesAsync())
            return false;

        return true;
    }

    // [PACKAGING IMPORT]

    public async Task<PackagingImportResponse?> GetPackagingImportByIdAsync(int importId)
    {
        var import = await context.PackagingImports.FirstOrDefaultAsync(pi => pi.Id == importId);
        return import is null ? null : new PackagingImportResponse(import);
    }

    public async Task<QueryResponse<PackagingImportResponse>> QueryPackagingMaterialImportsAsync(QuerySpecification<PackagingImport> spec)
    {
        var response = await QueryResponse<PackagingImportResponse>.CreateAsync(context.PackagingImports, spec, pi => new PackagingImportResponse(pi));
        return response;
    }

    public async Task<List<PackagingImportResponse>?> CreatePackagingImportsAsync(List<PackagingImportRequest> request, PackagingImportReason importReason, int? originId)
    {
        if (importReason != PackagingImportReason.InventoryAdjustment)
        {
            if ((importReason == PackagingImportReason.Purchased &&
                !await context.Suppliers.AnyAsync(s => s.Id == originId))
                ||
                (importReason == PackagingImportReason.BatchCanceled &&
                !await context.ProductionBatches.AnyAsync(b => b.Id == originId)))
            {
                return null;
            }
        }

        foreach (var r in request)
            if (!await context.PackagingMaterials.AnyAsync(m => m.Id == r.PackagingMaterialId))
                return null;

        var pacImports = new List<PackagingImport>();
        foreach (var r in request)
        {
            if (r.Quantity < 0 && importReason != PackagingImportReason.InventoryAdjustment) return null;
            var pacImport = new PackagingImport
            {
                ImportReason = importReason,
                PackagingMaterialId = r.PackagingMaterialId,
                Quantity = r.Quantity,
                ImportDate = r.ImportDate,
            };

            switch (importReason)
            {
                case PackagingImportReason.Purchased:
                    pacImport.SupplierId = originId;
                    pacImport.ProductionBatchId = null;
                    break;
                case PackagingImportReason.BatchCanceled:
                    pacImport.SupplierId = null;
                    pacImport.ProductionBatchId = originId;
                    break;
                default: // Correction
                    pacImport.SupplierId = null;
                    pacImport.ProductionBatchId = null;
                    break;
            }

            pacImports.Add(pacImport);
        }

        using (var transaction = await context.Database.BeginTransactionAsync())
        {
            try
            {
                context.PackagingImports.AddRange(pacImports);
                await context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                await transaction.RollbackAsync();
                return null;
            }
        }

        var response = pacImports.Select(pi => new PackagingImportResponse(pi)).ToList();
        return response;
    }

    // [PACKAGING EXPORT]

    public async Task<PackagingImportResponse?> GetPackagingExportByIdAsync(int importId)
    {
        var import = await context.PackagingImports.FirstOrDefaultAsync(pi => pi.Id == importId);
        return import is null ? null : new PackagingImportResponse(import);
    }

    public async Task<QueryResponse<PackagingExportResponse>> QueryPackagingMaterialExportsAsync(QuerySpecification<PackagingExport> spec)
    {
        var response = await QueryResponse<PackagingExportResponse>.CreateAsync(context.PackagingExports, spec, pe => new PackagingExportResponse(pe));
        return response;
    }

    public async Task<List<PackagingExportResponse>?> CreatePackagingExportsAsync(int batchId, int productId)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null || !await context.Products.AnyAsync(p => p.Id == productId))
            return null;

        var boms = await context.BOMs.Where(b => !b.IsMaterial && b.ProductId == productId).ToListAsync();
        if (boms.Count == 0)
            return null;

        var dateNow = DateOnly.FromDateTime(DateTime.Now);
        var packagingExports = new List<PackagingExport>();
        foreach (var b in boms)
        {
            if (b.QuantityPerUnit < 0 || b.PackagingMaterialId is null) return null;

            var remaining = await GetPackagingMaterialAvailableQuantity(b.PackagingMaterialId ?? -1); // Null check handled
            var required = batch.PlannedQuantity * Convert.ToInt32(b.QuantityPerUnit);
            if (remaining < required) return null;

            var packagingExport = new PackagingExport
            {
                PackagingMaterialId = b.PackagingMaterialId ?? -1, // Handled by null check above
                ProductionBatchId = batchId,
                Quantity = required,
                ExportDate = dateNow
            };
            packagingExports.Add(packagingExport);
        }

        using (var transaction = await context.Database.BeginTransactionAsync())
        {
            try
            {
                context.PackagingExports.AddRange(packagingExports);
                await context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                await transaction.RollbackAsync();
                return null;
            }
        }

        var response = packagingExports.Select(pe => new PackagingExportResponse(pe)).ToList();

        return response;
    }

    // [PACKAGING MATERIAL]

    public async Task<PackagingMaterialResponse?> GetPackagingMaterialByIdAsync(int packagingId)
    {
        var packaging = await context.PackagingMaterials.FirstOrDefaultAsync(pm => pm.Id == packagingId);
        return packaging is null ? null : new PackagingMaterialResponse(packaging);
    }

    public async Task<int?> GetPackagingMaterialAvailableQuantity(int packagingId)
    {
        if (!await context.PackagingMaterials.AnyAsync(m => m.Id == packagingId))
            return null;

        int exportQuantities = await context.PackagingExports.Where(pe => pe.PackagingMaterialId == packagingId).SumAsync(pe => pe.Quantity);
        int importQuantities = await context.PackagingImports.Where(pi => pi.PackagingMaterialId == packagingId).SumAsync(pi => pi.Quantity);

        return importQuantities - exportQuantities;
    }

    public async Task<QueryResponse<PackagingMaterialResponse>> QueryPackagingMaterialsAsync(QuerySpecification<PackagingMaterial> spec)
    {
        var response = await QueryResponse<PackagingMaterialResponse>.CreateAsync(context.PackagingMaterials, spec, pm => new PackagingMaterialResponse(pm));
        return response;
    }

    public async Task<PackagingMaterialResponse?> CreatePackagingMaterialAsync(PackagingMaterialRequest request)
    {
        var packagingMaterial = new PackagingMaterial
        {
            PackageName = request.PackageName,
            Unit = request.Unit,
        };
        context.PackagingMaterials.Add(packagingMaterial);
        if (!await TrySaveChangesAsync())
            return null;

        return new PackagingMaterialResponse(packagingMaterial);
    }

    public async Task<PackagingMaterialResponse?> UpdatePackagingMaterialAsync(int packMatId, PackagingMaterialRequest request)
    {
        var packagingMaterial = await context.PackagingMaterials.FirstOrDefaultAsync(pm => pm.Id == packMatId);
        if (packagingMaterial is null)
            return null;

        packagingMaterial.PackageName = request.PackageName;
        packagingMaterial.Unit = request.Unit;
        if (!await TrySaveChangesAsync())
            return null;

        return new PackagingMaterialResponse(packagingMaterial);
    }

    public async Task<bool> RemovePackagingMaterialAsync(int packMatId)
    {
        var packagingMaterial = await context.PackagingMaterials.FirstOrDefaultAsync(pm => pm.Id == packMatId);
        if (packagingMaterial is null)
            return false;

        context.PackagingMaterials.Remove(packagingMaterial);
        if (!await TrySaveChangesAsync())
            return false;
        return true;
    }

}