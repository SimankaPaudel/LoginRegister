using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Model;
using Service.Interface;

namespace API.Controllers
{
    [ApiController]
    public class BlogPostsController : ControllerBase
    {
        private readonly IBlogPostsInterface _blogrepo;
        public BlogPostsController(IBlogPostsInterface blogrepo)
        {
           _blogrepo = blogrepo; 
        }

        [HttpPost]
        [Route("api/blogPosts")]
        public async Task<IActionResult> InOne(BlogPosts req)
        {
            var result = await _blogrepo.ManageBlogPosts(req);
            return Ok(result);
        }

    }
}
