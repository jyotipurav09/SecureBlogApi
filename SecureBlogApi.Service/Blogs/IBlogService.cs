using SecureBlogApi.Domain;
using SecureBlogApi.Service.Blogs.Dtos;

namespace SecureBlogApi.Service.Blogs
{
    public interface IBlogService
    {
        Task<BlogDto> CreateBlog(int userId,CreateUpdateBlogDto blog);
        Task<BlogDto> GetById(int id);
        Task<List<BlogDto>> GetAllBlogs();

        Task<BlogDto> UpdateBlog(int Id, CreateUpdateBlogDto input);
        Task<List<BlogDto>> GetPublishedBlogs();
        
        Task<List<Blog>> CreatedByEmployeeId(int id );


    }
}
