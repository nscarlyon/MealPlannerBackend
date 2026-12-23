using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanner.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreparedMealsController : ControllerBase
    {
        // GET: api/<PreparedMealsController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return ["value1", "value2"];
        }

        // GET api/<PreparedMealsController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<PreparedMealsController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<PreparedMealsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<PreparedMealsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
