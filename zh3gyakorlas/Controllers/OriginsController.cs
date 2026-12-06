using Microsoft.AspNetCore.Mvc;
using zh3gyakorlas.Models;
using Microsoft.AspNetCore.Mvc;

namespace zh3gyakorlas.Controllers
{
    [Route("api/origins")]
    [ApiController]
    public class OriginsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            KavezoDbContext context = new KavezoDbContext();
            return Ok(context.Origins.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            KavezoDbContext context = new KavezoDbContext();
            var regio = (from x in context.Origins
                         where x.Id == id
                         select x).FirstOrDefault();
            if (regio == null)
            {
                return NotFound();
            }
            return Ok(regio);
        }

        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
