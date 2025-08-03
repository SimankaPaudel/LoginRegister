using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Models.Model;
using Service.Interface;

namespace API.Controllers
{
    
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IUserInterface _registerrepo;
        public RegistrationController(IUserInterface registerrepo)
        {
            _registerrepo = registerrepo;
        }
        [HttpPost]
        [Route("api/Register")]
        public async Task<IActionResult> Here(User req)
        {
            var result = await _registerrepo.ManageUser(req);
            return Ok(result);
        }
    }
}
