namespace Backend.Services;

using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class MaterialAndPackagingService(AppDbContext context) : IMaterialAndPackagingService
{
    public async Task<PaginatedList<MaterialImport>> GetMaterialImportsPaginatedAsync(PagingRequest pageInfo)
    {
        var list = await PaginatedList<MaterialImport>.CreateAsync(context.MaterialImports, pageInfo);
        return list;
    }

    public async Task<List<MaterialImport>?> CreateMaterialImportsAsync(List<MaterialImportRequest> request, MaterialImportReason importReason, int? originId)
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

        var isInvalid = false;
        request.ForEach(async r =>
        {
            if (!await context.Materials.AnyAsync(m => m.Id == r.MaterialId))
            {
                isInvalid = true;
                return;
            }
        });
        if (isInvalid)
            return null;

        var matImports = new List<MaterialImport>();
        request.ForEach(r =>
        {
            var matImport = new MaterialImport
            {
                ImportReason = importReason,
                MaterialId = r.MaterialId,
                Quantity = r.Quantity,
                ImportCost = r.ImportCost,
                ImportDate = r.ImportDate,
                Status = r.Status
            };

            switch (importReason)
            {
                case MaterialImportReason.Purchased:
                    matImport.SupplierId = originId;
                    matImport.BatchId = null;
                    break;
                case MaterialImportReason.BatchCanceled:
                    matImport.SupplierId = null;
                    matImport.BatchId = originId;
                    break;
                default: // Correction
                    matImport.SupplierId = null;
                    matImport.BatchId = null;
                    break;
            }

            matImports.Add(matImport);
        });

        context.MaterialImports.AddRange(matImports);
        await context.SaveChangesAsync();

        return matImports;
    }

    public async Task<bool?> RemoveMaterialImportAsync(int matImportId)
    {
        var matImport = await context.MaterialImports.FirstOrDefaultAsync(mi => mi.Id == matImportId);
        if (matImport is null)
            return null;

        context.MaterialImports.Remove(matImport);
        await context.SaveChangesAsync();
        return true;
    }


    public async Task<PaginatedList<MaterialExport>> GetMaterialExportsPaginatedAsync(PagingRequest pageInfo)
    {
        var list = await PaginatedList<MaterialExport>.CreateAsync(context.MaterialExports, pageInfo);
        return list;
    }

    public async Task<List<MaterialExport>?> CreateMaterialExportsAsync(int batchId, int productId)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null || !await context.Products.AnyAsync(p => p.Id == productId))
            return null;

        var boms = context.BOMs.Where(b => b.ProductId == productId);
        if (!await boms.AnyAsync())
            return null;

        var dateNow = DateOnly.FromDateTime(DateTime.Now);
        var materialExports = new List<MaterialExport>();
        await boms.ForEachAsync(b =>
        {
            var materialExport = new MaterialExport
            {
                MaterialId = b.MaterialId,
                BatchId = batchId,
                Quantity = b.QuantityPerUnit,
                ExportDate = dateNow
            };
            materialExports.Add(materialExport);
        });

        return materialExports;
    }

    public async Task<bool?> RemoveMaterialExportAsync(int matExportId)
    {
        var matExport = await context.MaterialExports.FirstOrDefaultAsync(mi => mi.Id == matExportId);
        if (matExport is null)
            return null;

        context.MaterialExports.Remove(matExport);
        await context.SaveChangesAsync();
        return true;
    }


    public async Task<PaginatedList<Material>> GetMaterialsPaginatedAsync(PagingRequest pageInfo)
    {
        var list = await PaginatedList<Material>.CreateAsync(context.Materials, pageInfo);
        return list;
    }

    public async Task<Material?> CreateMaterialAsync(MaterialRequest request)
    {
        if (await context.Materials.AnyAsync(m => m.Name == request.Name))
            return null;

        var material = new Material
        {
            Name = request.Name,
            Unit = request.Unit,
            Type = request.Type,
            Note = request.Note,
            AvgPrice = request.AvgPrice
        };
        context.Materials.Add(material);
        await context.SaveChangesAsync();

        return material;
    }

    public async Task<Material?> UpdateMaterialAsync(int matId, MaterialRequest request)
    {
        var material = await context.Materials.FirstOrDefaultAsync(m => m.Id == matId);
        if (material is null)
            return null;

        material.Name = request.Name;
        material.Unit = request.Unit;
        material.Type = request.Type;
        material.Note = request.Note;
        material.AvgPrice = request.AvgPrice;

        await context.SaveChangesAsync();
        return material;
    }

    public async Task<bool> RemoveMaterialAsync(int matId)
    {
        throw new NotImplementedException();
    }


    public async Task<PaginatedList<PackagingMaterial>> GetPackagingMaterialPaginatedAsync(PagingRequest pageInfo)
    {
        throw new NotImplementedException();
    }

    public async Task<PackagingMaterial> CreatePackagingMaterialAsync(PackagingMaterialRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<PackagingMaterial?> UpdatePackagingMaterialAsync(int packMatId, PackagingMaterialRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> RemovePackagingMaterialAsync(int packMatId)
    {
        throw new NotImplementedException();
    }

}