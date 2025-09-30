using SecureBlogApi.Data.Blogs;
using SecureBlogApi.Domain;
using SecureBlogApi.Service.Blogs.Dtos;

namespace SecureBlogApi.Service.Blogs
{
    public class BlogService : IBlogService
    {
        private readonly IBlogRepository _blogRepository;
        public BlogService(IBlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }

        public async Task<BlogDto> CreateBlog(int userId,CreateUpdateBlogDto input)
        { 
            var Blog = new Blog();
            Blog.Title = input.Title;
            Blog.Description = input.Description;
            Blog.CreatedDate = DateTime.Now;
            Blog.UpdatedDate = DateTime.Now;
            Blog.CreatedByEmployeeId = userId;
            var result = await _blogRepository.CreateBlog(Blog);
            var blogDto = new BlogDto
            {
                Id = result.Id,
                Title = result.Title,
                Description = result.Description,
                CreatedDate = result.CreatedDate,
                UpdatedDate = result.UpdatedDate
            };
            return blogDto;
  }
        public async Task<List<Blog>> CreatedByEmployeeId(int id)
        {
            var Blogs = await _blogRepository.CreatedByEmployeeId(id);
            return Blogs;
        }

        public async Task<List<BlogDto>> GetAllBlogs()
        {
            var blogs = await _blogRepository.GetAllBlogs();
            return blogs.Select(blog => new BlogDto
            {
                Id = blog.Id,
                Title = blog.Title,
                Description = blog.Description,
                CreatedDate = blog.CreatedDate,
                UpdatedDate = blog.UpdatedDate
            }).ToList();
        }

        public async Task<BlogDto> GetById(int id)
        {
            var blog = await _blogRepository.GetById(id);
            if (blog == null)
            {
                return null;
            }
            return new BlogDto
            {
                Id = blog.Id,
                Title = blog.Title,
                Description = blog.Description,
                CreatedDate = blog.CreatedDate,
                UpdatedDate = blog.UpdatedDate
            };

        }

        public async Task<List<BlogDto>> GetPublishedBlogs()
        {
          var blogs = await _blogRepository.GetPublishedBlogs();
            return blogs.Select(blog => new BlogDto
            {
                Id = blog.Id,
                Title = blog.Title,
                Description = blog.Description,
                CreatedDate = blog.CreatedDate,
                UpdatedDate = blog.UpdatedDate
            }).ToList();
        }


        public async Task<BlogDto> UpdateBlog(int Id, CreateUpdateBlogDto input)
        {
           var blog = await _blogRepository.GetById(Id);
            if (blog == null)
            {
                return null;
            }
            blog.Title = input.Title;
            blog.Description = input.Description;
            blog.UpdatedDate = DateTime.Now;
            var result = await _blogRepository.UpdateBlog(blog);
            return new BlogDto
            {
                Id = result.Id,
                Title = result.Title,
                Description = result.Description,
                CreatedDate = result.CreatedDate,
                UpdatedDate = result.UpdatedDate
            };
        }
    }
}
