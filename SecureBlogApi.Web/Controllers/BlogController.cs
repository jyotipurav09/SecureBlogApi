using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using SecureBlogApi.Domain;
using SecureBlogApi.Service.Blogs;
using SecureBlogApi.Service.Blogs.Dtos;
using System.Security.Claims;

namespace SecureBlogApi.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetPublishedBlogs()
        {
            var blogs = await _blogService.GetPublishedBlogs();
            return Ok(blogs);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var blog = await _blogService.GetById(id);
            if (blog == null)
                return NotFound();

            return Ok(blog);
        }

        [HttpPost]
        [Authorize]
        public async Task<int> Post(CreateUpdateBlogDto input)
        {
            var user = HttpContext.User;
            var userid = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue("Sub");
            

            var blog = await _blogService.CreateBlog(Convert.ToInt32( userid),input);
            return blog.Id;
        }

        [HttpPut("{id}")]
        public async Task Put(int id, CreateUpdateBlogDto input)
        {
            await _blogService.GetById(id);
        }



    }
}
