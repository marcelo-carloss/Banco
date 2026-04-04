public interface ICategoryHandler
{
    Task<Response<Category?>> CreateAsync(CreateCategoryRequest request);
    Task<Response<Category?>> UpdateAsync(UpdateCategoryRequest request);
    Task<Response<Category?>> DeleteCategory(DeleteCategoryRequest request);
    Task<Response<Category?>> GetByIdCategory(GetByIdCategoryRequest request);
    Task<PagedResponse<List<Category?>>> GetAllAsync(GetAllCategoriesRequest request);

}