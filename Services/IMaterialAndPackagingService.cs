namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface IMaterialAndPackagingService
{
    Task<PaginatedList<MaterialImport>> GetMaterialImportsPaginatedAsync(PagingRequest pageInfo);
    Task<QueryResponse<MaterialImport>> QueryMaterialImportsAsync(QuerySpecification<MaterialImport> spec);
    Task<List<MaterialImport>?> CreateMaterialImportsAsync(List<MaterialImportRequest> request, MaterialImportReason importReason, int? originId);

    Task<PaginatedList<MaterialExport>> GetMaterialExportsPaginatedAsync(PagingRequest pageInfo);
    Task<QueryResponse<MaterialExport>> QueryMaterialExportsAsync(QuerySpecification<MaterialExport> spec);
    Task<List<MaterialExport>?> CreateMaterialExportsAsync(int batchId, int productId);

    Task<decimal?> GetMaterialAvailableQuantity(int materialId);
    Task<PaginatedList<MaterialResponse>> GetMaterialsPaginatedAsync(PagingRequest pageInfo);
    Task<QueryResponse<MaterialResponse>> QueryMaterialsAsync(QuerySpecification<Material> spec);
    Task<MaterialResponse?> CreateMaterialAsync(MaterialRequest request);
    Task<MaterialResponse?> UpdateMaterialAsync(int matId, MaterialRequest request);
    Task<bool> RemoveMaterialAsync(int matId);

    Task<PaginatedList<PackagingImport>> GetPackagingImportsPaginatedAsync(PagingRequest pageInfo);
    Task<QueryResponse<PackagingImport>> QueryPackagingMaterialImportsAsync(QuerySpecification<PackagingImport> spec);
    Task<List<PackagingImport>?> CreatePackagingImportsAsync(List<PackagingImportRequest> request, PackagingImportReason importReason, int? originId);

    Task<PaginatedList<PackagingExport>> GetPackagingExportsPaginatedAsync(PagingRequest pageInfo);
    Task<QueryResponse<PackagingExport>> QueryPackagingMaterialExportsAsync(QuerySpecification<PackagingExport> spec);
    Task<List<PackagingExport>?> CreatePackagingExportsAsync(int batchId, int productId);

    Task<int?> GetPackagingMaterialAvailableQuantity(int packagingId);
    Task<PackagingMaterial?> GetPackagingMaterialByUnitAsync(string unit);
    Task<PaginatedList<PackagingMaterial>> GetPackagingMaterialPaginatedAsync(PagingRequest pageInfo);
    Task<QueryResponse<PackagingMaterialResponse>> QueryPackagingMaterialsAsync(QuerySpecification<PackagingMaterial> spec);
    Task<PackagingMaterial> CreatePackagingMaterialAsync(PackagingMaterialRequest request);
    Task<PackagingMaterial?> UpdatePackagingMaterialAsync(int packMatId, PackagingMaterialRequest request);
    Task<bool> RemovePackagingMaterialAsync(int packMatId);
}