using System.Net;
using System.Web.Http;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    [RoutePrefix("api/songs")]
    public class SongsController : ApiController
    {
        private readonly SongRepository repository = new SongRepository();

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(repository.GetAll());
        }

        [HttpGet]
        [Route("{id:int}", Name = "GetSongById")]
        public IHttpActionResult GetById(int id)
        {
            Song song = repository.GetById(id);
            if (song == null)
            {
                return NotFound();
            }

            return Ok(song);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(Song song)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (song == null)
            {
                return BadRequest("Se requiere una canción en el cuerpo de la solicitud.");
            }

            song.Id = repository.Create(song);
            return CreatedAtRoute("GetSongById", new { id = song.Id }, song);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, Song song)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (song == null)
            {
                return BadRequest("Se requiere una canción en el cuerpo de la solicitud.");
            }
            if (song.Id != 0 && song.Id != id)
            {
                return BadRequest("El identificador del cuerpo debe coincidir con el de la URL.");
            }
            if (!repository.Update(id, song))
            {
                return NotFound();
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            if (!repository.Delete(id))
            {
                return NotFound();
            }

            return StatusCode(HttpStatusCode.NoContent);
        }
    }
}
