namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface IMaterialAndPackagingService
{
    Task<MaterialImportResponse?> GetMaterialImportByIdAsync(int importId);
    Task<QueryResponse<MaterialImportResponse>> QueryMaterialImportsAsync(QuerySpecification<MaterialImport> spec);
    Task<List<MaterialImportResponse>?> CreateMaterialImportsAsync(List<MaterialImportRequest> request, MaterialImportReason importReason, int? originId);

    Task<MaterialExportResponse?> GetMaterialExportByIdAsync(int exportId);
    Task<QueryResponse<MaterialExportResponse>> QueryMaterialExportsAsync(QuerySpecification<MaterialExport> spec);
    Task<List<MaterialExportResponse>?> CreateMaterialExportsAsync(int batchId, int productId);

    Task<MaterialResponse?> GetMaterialByIdAsync(int materialId);
    Task<decimal?> GetMaterialAvailableQuantity(int materialId);
    Task<QueryResponse<MaterialResponse>> QueryMaterialsAsync(QuerySpecification<Material> spec);
    Task<MaterialResponse?> CreateMaterialAsync(MaterialRequest request);
    Task<MaterialResponse?> UpdateMaterialAsync(int matId, MaterialRequest request);
    Task<bool> RemoveMaterialAsync(int matId);

    Task<PackagingImportResponse?> GetPackagingImportByIdAsync(int importId);
    Task<QueryResponse<PackagingImportResponse>> QueryPackagingMaterialImportsAsync(QuerySpecification<PackagingImport> spec);
    Task<List<PackagingImportResponse>?> CreatePackagingImportsAsync(List<PackagingImportRequest> request, PackagingImportReason importReason, int? originId);

    Task<PackagingImportResponse?> GetPackagingExportByIdAsync(int importId);
    Task<QueryResponse<PackagingExportResponse>> QueryPackagingMaterialExportsAsync(QuerySpecification<PackagingExport> spec);
    Task<List<PackagingExportResponse>?> CreatePackagingExportsAsync(int batchId, int productId);

    Task<PackagingMaterialResponse?> GetPackagingMaterialByIdAsync(int packagingId);
    Task<int?> GetPackagingMaterialAvailableQuantity(int packagingId);
    Task<QueryResponse<PackagingMaterialResponse>> QueryPackagingMaterialsAsync(QuerySpecification<PackagingMaterial> spec);
    Task<PackagingMaterialResponse?> CreatePackagingMaterialAsync(PackagingMaterialRequest request);
    Task<PackagingMaterialResponse?> UpdatePackagingMaterialAsync(int packMatId, PackagingMaterialRequest request);
    Task<bool> RemovePackagingMaterialAsync(int packMatId);
}