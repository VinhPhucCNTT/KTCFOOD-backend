using Backend.Entities;
using Backend.Models;

namespace Backend.Services;

public interface IMaterialAndPackagingService
{
    Task<PaginatedList<MaterialImport>> GetMaterialImportPaginatedAsync(int pageIndex, int pageSize);
    Task<List<MaterialImport>?> CreateMaterialImportsAsync(int supplierId, List<MaterialImportRequest> request);
    Task<List<MaterialImport>?> CreateProductionCancelImportsAsync(int productId, int batchId);
    Task<bool?> RemoveMaterialImportAsync(int matImportId, bool update = true);

    Task<PaginatedList<MaterialExport>> GetMaterialExportPaginatedAsync(int pageIndex, int pageSize);
    Task<List<MaterialExport>?> CreateMaterialExportsAsync(int batchId, int productId);
    Task<bool?> RemoveMaterialExportAsync(int matExportId, bool update = true);

    Task<PaginatedList<Material>> GetMaterialsPaginatedAsync(int pageIndex, int pageSize);
    Task<Material?> CreateMaterialAsync(MaterialRequest request);
    Task<Material?> UpdateMaterialAsync(int matId, MaterialRequest request);
    Task<bool> RemoveMaterialAsync(int matId);

    // NOTE: PRIVATE FUNCTIONS
    // Task<bool> SubtractBOMAsync(int productId);
    // Task<bool> AddBOMAsync(int productId);

    // TODO: Packaging
}