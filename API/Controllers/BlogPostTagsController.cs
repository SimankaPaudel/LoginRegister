using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Model;
using Service.Interface;

namespace API.Controllers
{
    
    [ApiController]
    public class BlogPostTagsController : ControllerBase
    {
        private readonly IBlogPostTagsInterface _blogrepo;
        public BlogPostTagsController(IBlogPostTagsInterface blogrepo) 
        {
           _blogrepo = blogrepo; 
        }

        [HttpPost]
        [Route("api/blogPostTags")]
        public async Task<IActionResult> All(BlogPostTags req)
        {
            var request = await _blogrepo.ManageBlogPostTags(req);
            return Ok(request);
        }
    }
}
