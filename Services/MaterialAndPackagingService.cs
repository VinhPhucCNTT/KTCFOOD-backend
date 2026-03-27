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
    }

    public async Task<List<MaterialExport>?> CreateMaterialExportsAsync(int batchId, int productId)
    {
    }

    public async Task<bool?> RemoveMaterialExportsAsync(int matExportId)
    {
    }


    public async Task<PaginatedList<Material>> GetMaterialsPaginatedAsync(PagingRequest pageInfo)
    {
    }

    public async Task<Material?> CreateMaterialAsync(MaterialRequest request)
    {
    }

    public async Task<Material?> UpdateMaterialAsync(int matId, MaterialRequest request)
    {
    }

    public async Task<bool> RemoveMaterialAsync(int matId)
    {
    }


    public async Task<PaginatedList<PackagingMaterial>> GetPackagingMaterialPaginatedAsync(PagingRequest pageInfo)
    {
    }

    public async Task<PackagingMaterial> CreatePackagingMaterialAsync(PackagingMaterialRequest request)
    {
    }

    public async Task<PackagingMaterial?> UpdatePackagingMaterialAsync(int packMatId, PackagingMaterialRequest request)
    {
    }

    public async Task<bool> RemovePackagingMaterialAsync(int packMatId)
    {
    }

}