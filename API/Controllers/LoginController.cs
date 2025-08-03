using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.Model;
using Service.Interface;

namespace API.Controllers
{
    
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginInterface _userrepo;
        public LoginController(ILoginInterface userrepo)
        {
            _userrepo = userrepo;
        }

        [HttpPost]
        [Route("api/login")]

        public async Task<IActionResult> InOne(User req)
        {
            var result = await _userrepo.LoginUser(req);
            return Ok(result);
        }


    }
}
