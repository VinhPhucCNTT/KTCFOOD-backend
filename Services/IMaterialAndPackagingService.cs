namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface IMaterialAndPackagingService
{
    Task<PaginatedList<MaterialImport>> GetMaterialImportsPaginatedAsync(PagingRequest pageInfo);
    Task<List<MaterialImport>?> CreateMaterialImportsAsync(List<MaterialImportRequest> request, MaterialImportReason importReason, int? originId);
    Task<bool?> RemoveMaterialImportsAsync(int matImportId);

    Task<PaginatedList<MaterialExport>> GetMaterialExportsPaginatedAsync(PagingRequest pageInfo);
    Task<List<MaterialExport>?> CreateMaterialExportsAsync(int batchId, int productId);
    Task<bool?> RemoveMaterialExportsAsync(int matExportId);

    Task<PaginatedList<Material>> GetMaterialsPaginatedAsync(PagingRequest pageInfo);
    Task<Material?> CreateMaterialAsync(MaterialRequest request);
    Task<Material?> UpdateMaterialAsync(int matId, MaterialRequest request);
    Task<bool> RemoveMaterialAsync(int matId);

    Task<PaginatedList<PackagingMaterial>> GetPackagingMaterialPaginatedAsync(PagingRequest pageInfo);
    Task<PackagingMaterial> CreatePackagingMaterialAsync(PackagingMaterialRequest request);
    Task<PackagingMaterial?> UpdatePackagingMaterialAsync(int packMatId, PackagingMaterialRequest request);
    Task<bool> RemovePackagingMaterialAsync(int packMatId);

    // NOTE: PRIVATE FUNCTIONS
    // Task<bool> SubtractBOMAsync(int productId);
    // Task<bool> AddBOMAsync(int productId);
}