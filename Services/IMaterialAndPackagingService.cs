namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface IMaterialAndPackagingService
{
    Task<QueryResponse<MaterialImport>> QueryMaterialImportsAsync(QuerySpecification<MaterialImport> spec);
    Task<List<MaterialImport>?> CreateMaterialImportsAsync(List<MaterialImportRequest> request, MaterialImportReason importReason, int? originId);

    Task<QueryResponse<MaterialExport>> QueryMaterialExportsAsync(QuerySpecification<MaterialExport> spec);
    Task<List<MaterialExport>?> CreateMaterialExportsAsync(int batchId, int productId);

    Task<Material?> GetMaterialByIdAsync(int materialId);
    Task<decimal?> GetMaterialAvailableQuantity(int materialId);
    Task<QueryResponse<MaterialResponse>> QueryMaterialsAsync(QuerySpecification<Material> spec);
    Task<MaterialResponse?> CreateMaterialAsync(MaterialRequest request);
    Task<MaterialResponse?> UpdateMaterialAsync(int matId, MaterialRequest request);
    Task<bool> RemoveMaterialAsync(int matId);

    Task<QueryResponse<PackagingImport>> QueryPackagingMaterialImportsAsync(QuerySpecification<PackagingImport> spec);
    Task<List<PackagingImport>?> CreatePackagingImportsAsync(List<PackagingImportRequest> request, PackagingImportReason importReason, int? originId);

    Task<QueryResponse<PackagingExport>> QueryPackagingMaterialExportsAsync(QuerySpecification<PackagingExport> spec);
    Task<List<PackagingExport>?> CreatePackagingExportsAsync(int batchId, int productId);

    Task<PackagingMaterial?> GetPackagingMaterialByIdAsync(int packagingId);
    Task<int?> GetPackagingMaterialAvailableQuantity(int packagingId);
    Task<PackagingMaterial?> GetPackagingMaterialByUnitAsync(string unit);
    Task<QueryResponse<PackagingMaterialResponse>> QueryPackagingMaterialsAsync(QuerySpecification<PackagingMaterial> spec);
    Task<PackagingMaterial> CreatePackagingMaterialAsync(PackagingMaterialRequest request);
    Task<PackagingMaterial?> UpdatePackagingMaterialAsync(int packMatId, PackagingMaterialRequest request);
    Task<bool> RemovePackagingMaterialAsync(int packMatId);
}