using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleNoteApi.Models;

namespace SimpleNoteApi.Controllers
{
    [Route("api/[controller]")] // Ez mondja meg, hogy a cím: /api/notes
    [ApiController]
    public class NotesController : ControllerBase
    {
        // Most csak egy memóriában lévő listát használunk adatbázis helyett az egyszerűség kedvéért
        // A "static" miatt megmaradnak az adatok, amíg fut a szerver
        private static List<Note> notes = new List<Note>
        {
            new Note { Id = 1, Title = "Bevásárlás", Content = "Tej, kenyér, sör" },
            new Note { Id = 2, Title = "Projekt ötlet", Content = "Csinálni egy Web API-t C#-ban" }
        };

        // GET: api/notes -> Visszaadja az összes jegyzetet
        [HttpGet]
        public ActionResult<List<Note>> GetAllNotes()
        {
            return Ok(notes); // 200 OK státuszkód
        }

        // GET: api/notes/1 -> Visszaad egy konkrét jegyzetet
        [HttpGet("{id}")]
        public ActionResult<Note> GetNoteById(int id)
        {
            var note = notes.Find(n => n.Id == id);
            if (note == null)
            {
                return NotFound("Nincs ilyen jegyzet!"); // 404 Hiba
            }
            return Ok(note);
        }

        // POST: api/notes -> Új jegyzet létrehozása
        [HttpPost]
        public ActionResult<Note> CreateNote(Note newNote)
        {
            // Generálunk neki egy új ID-t (az utolsó + 1)
            newNote.Id = notes.Count > 0 ? notes.Max(n => n.Id) + 1 : 1;

            notes.Add(newNote);
            return Ok(newNote);
        }

        // DELETE: api/notes/1 -> Törlés
        [HttpDelete("{id}")]
        public ActionResult DeleteNote(int id)
        {
            var note = notes.Find(n => n.Id == id);
            if (note == null)
            {
                return NotFound("Nem találtam mit törölni.");
            }

            notes.Remove(note);
            return Ok("Sikeres törlés!");
        }
    }
}
