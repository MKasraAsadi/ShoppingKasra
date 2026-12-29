using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingKasraAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get(string barcode)
        {
            string message = $"Cant Find Product By This {barcode} Barcode";
            return BadRequest(message);
        }
    }
}
