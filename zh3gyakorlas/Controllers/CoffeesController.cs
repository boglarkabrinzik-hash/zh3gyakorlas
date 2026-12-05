using Microsoft.AspNetCore.Mvc;
using zh3gyakorlas.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace zh3gyakorlas.Controllers
{
    [Route("api/coffees")]
    [ApiController]
    public class CoffeesController : ControllerBase
    {
        // GET api/coffees – teljes tábla (3p)
        [HttpGet]
        public IActionResult Get()
        {
            KavezoDbContext context = new KavezoDbContext();
            return Ok(context.Coffees.ToList());
        }

        // GET api/coffees/5 – egy rekord (2p)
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
        // GET api/coffees/search/jázmin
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


        // POST api/coffees/5/score/88.5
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

        // PUT api/<CoffeesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CoffeesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
