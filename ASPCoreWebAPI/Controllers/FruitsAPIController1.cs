using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ASPCoreWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FruitsAPIController1 : ControllerBase
    {
        private List<string> fruits = new List<string>()
        {
            "Apple",
            "Banana",
            "Mango",
            "Cherry",
            "Grapes"
        };

        [HttpGet]
        public ActionResult<List<string>> GetStrings()
        {
            return Ok(fruits);
        }

        [HttpGet("{id}")]
        public ActionResult<string> GetFruitsByIndex(int id)
        {
            if (id < 0 || id >= fruits.Count)
            {
                return NotFound($"Fruit not found at index {id}");
            }

            return Ok(fruits[id]);
        }
    }
}
