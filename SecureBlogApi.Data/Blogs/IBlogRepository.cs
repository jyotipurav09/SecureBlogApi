using SecureBlogApi.Domain;

namespace SecureBlogApi.Data.Blogs
{
    public interface IBlogRepository
    {
        Task<Blog> CreateBlog(Blog blog);
        Task<Blog> GetById(int id);
        Task<List<Blog>> GetAllBlogs();

        Task<Blog> UpdateBlog(Blog blog);
        Task<List<Blog>> GetPublishedBlogs();
        
        Task<List<Blog>> CreatedByEmployeeId(int employeeId);






    }

}
