using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Model;
using Service.Interface;



namespace API.Controllers
{
    [ApiController]
    public class BlogCategoryController : ControllerBase
    {
        private readonly IBlogCategoryInterface _blogrepo;
        public BlogCategoryController(IBlogCategoryInterface blogRepo)
        {
            _blogrepo = blogRepo;
        }


        [HttpPost()]
        [Route("api/blogcategory")]
        public async Task<IActionResult> InOne(BlogCategory req)
        {
            var students = await _blogrepo.ManageBlogCategory(req);
            return Ok(students);
        }
    }
}
