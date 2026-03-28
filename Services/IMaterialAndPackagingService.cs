namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface IMaterialAndPackagingService
{
    Task<PaginatedList<MaterialImport>> GetMaterialImportsPaginatedAsync(PagingRequest pageInfo);
    Task<List<MaterialImport>?> CreateMaterialImportsAsync(List<MaterialImportRequest> request, MaterialImportReason importReason, int? originId);
    Task<bool?> RemoveMaterialImportAsync(int matImportId);

    Task<PaginatedList<MaterialExport>> GetMaterialExportsPaginatedAsync(PagingRequest pageInfo);
    Task<List<MaterialExport>?> CreateMaterialExportsAsync(int batchId, int productId);
    Task<bool?> RemoveMaterialExportAsync(int matExportId);

    Task<decimal?> GetMaterialAvailableQuantity(int materialId);
    Task<PaginatedList<MaterialResponse>> GetMaterialsPaginatedAsync(PagingRequest pageInfo);
    Task<MaterialResponse?> CreateMaterialAsync(MaterialRequest request);
    Task<MaterialResponse?> UpdateMaterialAsync(int matId, MaterialRequest request);
    Task<bool> RemoveMaterialAsync(int matId);

    Task<PaginatedList<MaterialImport>> GetPackagingMaterialImportsPaginatedAsync(PagingRequest pageInfo);
    Task<List<MaterialImport>?> CreatePackagingMaterialImportsAsync(List<MaterialImportRequest> request, MaterialImportReason importReason, int? originId);
    Task<bool?> RemovePackagingMaterialImportAsync(int matImportId);

    Task<PaginatedList<MaterialExport>> GetPackagingMaterialExportsPaginatedAsync(PagingRequest pageInfo);
    Task<List<MaterialExport>?> CreatePackagingMaterialExportsAsync(int batchId, int productId);
    Task<bool?> RemovePackagingMaterialExportAsync(int matExportId);

    Task<int?> GetPackagingMaterialAvailableQuantity(int materialId);
    Task<PackagingMaterial?> GetPackagingMaterialByUnitAsync(string unit);
    Task<PaginatedList<PackagingMaterial>> GetPackagingMaterialPaginatedAsync(PagingRequest pageInfo);
    Task<PackagingMaterial> CreatePackagingMaterialAsync(PackagingMaterialRequest request);
    Task<PackagingMaterial?> UpdatePackagingMaterialAsync(int packMatId, PackagingMaterialRequest request);
    Task<bool> RemovePackagingMaterialAsync(int packMatId);
}