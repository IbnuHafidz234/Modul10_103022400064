using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Modul10_103022400064.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : Controller
    {
        public List<Game> _data = new List<Game>
        {
            new Game{id=4, nama="Valorant", developer="riot", tahunRilis=202, genre="abc", rating=0.0, platform=new List<string>{"a"}, mode=new List<string>{"a"}, isOnline=true, harga=200000 },
            new Game{id=1, nama="Valorant", developer="riot", tahunRilis=202, genre="abc", rating=0.0, platform=new List<string>{"a"}, mode=new List<string>{"a"}, isOnline=true, harga=200000 },
            new Game{id=2, nama="Valorant", developer="riot", tahunRilis=202, genre="abc", rating=0.0, platform=new List<string>{"a"}, mode=new List<string>{"a"}, isOnline=true, harga=200000 },
            new Game{id=3, nama="Valorant", developer="riot", tahunRilis=202, genre="abc", rating=0.0, platform=new List<string>{"a"}, mode=new List<string>{"a"}, isOnline=true, harga=200000 },

        };

        [HttpGet]
        public ActionResult<IEnumerable<Game>> Get()
        {
            return Ok(_data); 
        }

        [HttpGet("{id}")]
        public ActionResult<Game> Get(int id)
        {
            foreach (Game game in _data)
            {
                if (game.id == id) return game;
            }
            return NotFound();
        }

        [HttpPost]
        public void Post([FromBody] Game game)
        {
            _data.Add(game);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            foreach (Game game in _data)
            {
                if (game.id == id) _data.Remove(item: game);
                return Ok();
            }
            return NotFound();
        }

        [HttpPut("{id}")]
        public ActionResult Edit(int id, [FromBody] Game game)
        {
            foreach (Game g in _data)
            {
                if (g.id == id)
                {
                    _data.Remove(g);
                    _data.Add(g);
                }
                return Ok();
            }
            return NotFound();
        }
    }
}
