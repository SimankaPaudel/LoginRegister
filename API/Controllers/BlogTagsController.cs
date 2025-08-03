using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Model;
using Service.Interface;

namespace API.Controllers
{
    [ApiController]
    public class BlogTagsController : ControllerBase
    {
        private readonly IBlogTagsInterface _blogrepo;

        public BlogTagsController(IBlogTagsInterface blogrepo)
        {
           _blogrepo = blogrepo; 
        }

        [HttpPost]
        [Route("api/blogTags")]

        public async Task<IActionResult> In(BlogTags req)
        {
            var result = await _blogrepo.ManageBlogTags(req);
            return Ok(result);
        }

    }
}
