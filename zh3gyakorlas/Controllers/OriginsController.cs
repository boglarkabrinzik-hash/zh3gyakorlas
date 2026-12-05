using Microsoft.AspNetCore.Mvc;
using zh3gyakorlas.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace zh3gyakorlas.Controllers
{
    [Route("api/origins")]
    [ApiController]
    public class OriginsController : ControllerBase
    {
        // GET api/origins – az összes régió (ezt a weboldal használja)
        [HttpGet]
        public IActionResult Get()
        {
            KavezoDbContext context = new KavezoDbContext();
            return Ok(context.Origins.ToList());
        }

        // GET api/origins/3 – egy kiválasztott régió (2p)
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


        // POST api/<OriginsController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<OriginsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<OriginsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
