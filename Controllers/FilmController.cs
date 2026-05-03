using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TP_MODUL10_103022400087.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private static List<Film> filmList = new List<Film>
        {
            new Film("Inception", "Christopher Nolan", "2010", "Sci-Fi", "9.0"),
            new Film("Interstellar", "Christopher Nolan", "2014", "Sci-Fi", "8.7"),
            new Film("Parasite", "Bong Joon-ho", "2019", "Thriller", "8.6")

        };
        [HttpGet]
        public ActionResult<List<Film>> GetAll()
        {
            return filmList;
        }

        [HttpGet("{id}")]
        public ActionResult<Film> GetById(int id)
        {
            if(id < 0 || id >= filmList.Count)
            {
                return NotFound("Film tidak ditemukan");
            }
            return filmList[id];
        }

        [HttpPost]
        public ActionResult AddFilm([FromBody] Film newFilm)
        {
            filmList.Add(newFilm);
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteFilm(int id)
        {
            if (id < 0 || id >= filmList.Count)
                return NotFound("Film tidak ditemukan");

            filmList.RemoveAt(id);
            return Ok("Film berhasil dihapus");
        }


    }
}
