using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalksAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        //[Route("api/hello")]
        [HttpGet]
        public string get()
        {
            return "Students";
        }
    }
}
