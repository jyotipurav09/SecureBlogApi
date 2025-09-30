using Microsoft.EntityFrameworkCore;
using SecureBlogApi.Domain;

namespace SecureBlogApi.Data.Blogs
{
    public class BlogRepository : IBlogRepository
    {
        private readonly ProjectContext _context;
        public BlogRepository(ProjectContext context)
        {
            _context = context;
        }

        public async Task<Blog> CreateBlog(Blog blog)
        {
           _context .Blogs .Add(blog);
            await _context.SaveChangesAsync();
            return blog;
        }

         public async Task<List<Blog>> GetAllBlogs()
        {
            return await _context.Blogs.ToListAsync();

        }

        public async Task<Blog> GetById(int id)
        {
           return await _context.Blogs.FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Blog>> GetPublishedBlogs()
        {
            return await _context.Blogs
                .Where(b => b.IsPublished)
                .ToListAsync();
        }

        public async Task<Blog> UpdateBlog(Blog blog)
        {
            _context .Blogs .Update(blog);
            await _context.SaveChangesAsync();
            return blog;

        }

        async Task<List<Blog>> IBlogRepository.CreatedByEmployeeId(int employeeId)
        {
           return await _context.Blogs
                .Where(b => b.CreatedByEmployeeId == employeeId)
                .ToListAsync();
        }
    }
}









