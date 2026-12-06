using Microsoft.AspNetCore.Mvc;
using zh3gyakorlas.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace zh3gyakorlas.Controllers
{
    [Route("api/coffees")]
    [ApiController]
    public class CoffeesController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            KavezoDbContext context = new KavezoDbContext();
            return Ok(context.Coffees.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            KavezoDbContext context = new KavezoDbContext();
            var kave = (from x in context.Coffees
                        where x.Id == id
                        select x).FirstOrDefault();
            if (kave == null)
            {
                return NotFound();
            }
            return Ok(kave);
        }
        [HttpGet("search/{izjegy}")]
        public IActionResult Search(string izjegy)
        {
            KavezoDbContext context = new KavezoDbContext();
            List<Coffee> talalatok = new List<Coffee>();

            foreach (var kave in context.Coffees.ToList())
            {
                if (kave.TastingNotes == null)
                {
                    continue;
                }
                string[] izek = Regex.Split(kave.TastingNotes, ",\\s*");
                foreach (string iz in izek)
                {
                    if (iz.ToLower().Contains(izjegy.ToLower()))
                    {
                        talalatok.Add(kave);
                        break;
                    }
                }
            }
            return Ok(talalatok);
        }

        [HttpPost("{id}/score/{pont}")]
        public IActionResult UpdateScore(int id, decimal pont)
        {
            KavezoDbContext context = new KavezoDbContext();
            var kave = (from x in context.Coffees
                        where x.Id == id
                        select x).FirstOrDefault();
            if (kave == null)
            {
                return NotFound();
            }
            kave.ScaScore = pont;
            context.SaveChanges();
            return Ok(kave);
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
