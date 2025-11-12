using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ApiCursosEnLinea.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GestionController : Controller
    {

        #region-->lista de cursos
        private static List<Models.GestionModel> cursos = new List<Models.GestionModel>()
        {
             new Models.GestionModel ()
            {
                Id = 1, NombreCurso = "Introducción a la Programación en C#", Instructor = "Eduardo Corrales",
                DuracionHoras = 30, Nivel = "SuperPro", Costo = 1200.50m, CupoDisponible = 25
            },
            new Models.GestionModel ()
            {
                Id = 2, NombreCurso = "Desarrollo Web con ASP.NET Core", Instructor = "Raul Leal",
                DuracionHoras = 40, Nivel = "Intermedio", Costo = 1800.00m, CupoDisponible = 20
            },
            new Models.GestionModel ()
            {
                Id = 3, NombreCurso = "Fundamentos de Bases de Datos SQL Server", Instructor = "Javier Ortega",
                DuracionHoras = 35, Nivel = "Intermedio", Costo = 1500.75m, CupoDisponible = 15
            },
            new Models.GestionModel ()
            {
                Id = 4, NombreCurso = "Machine Learning con Python", Instructor = "Juan Valverde",
                DuracionHoras = 50, Nivel = "Avanzado", Costo = 2500.99m, CupoDisponible = 10
            },
            new Models.GestionModel ()
            {
                Id = 5, NombreCurso = "Diseño UX/UI para Aplicaciones Móviles", Instructor = "Andrés Pérez",
                DuracionHoras = 25, Nivel = "Principiante", Costo = 1000.00m, CupoDisponible = 30
            },
            new Models.GestionModel ()
            {
                Id = 6, NombreCurso = "Marketing Digital y Estrategias en Redes Sociales", Instructor = "Sofía Ramírez",
                DuracionHoras = 20, Nivel = "Intermedio", Costo = 900.00m, CupoDisponible = 40
            }
        };
        #endregion


        #region-->get
        [HttpGet]
        public IActionResult GetGEstion()
        {
            return Ok(cursos);
        }
        #endregion


        #region-->get by id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);
            if (curso == null) return NotFound();
            return Ok(curso);
        }
        #endregion


        #region-->post
        [HttpPost]
        public IActionResult PostGestion([FromBody] Models.GestionModel nuevoCurso)
        {
            if (nuevoCurso == null)
                return BadRequest(new { mensaje = "Datos inválidos" });

            nuevoCurso.Id = cursos.Count > 0 ? cursos.Max(c => c.Id) + 1 : 1;
            cursos.Add(nuevoCurso);

            return CreatedAtAction(nameof(GetById), new { id = nuevoCurso.Id }, nuevoCurso);
        }
        #endregion


        #region-->put
        [HttpPut("{id}")]
        public IActionResult PutGestion(int id, [FromBody] Models.GestionModel cursoActualizado)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);
            if (curso == null)
                return NotFound(new { mensaje = "Curso no encontrado" });

            curso.NombreCurso = cursoActualizado.NombreCurso;
            curso.Instructor = cursoActualizado.Instructor;
            curso.DuracionHoras = cursoActualizado.DuracionHoras;
            curso.Nivel = cursoActualizado.Nivel;
            curso.Costo = cursoActualizado.Costo;
            curso.CupoDisponible = cursoActualizado.CupoDisponible;

            return Ok(new { mensaje = "Curso actualizado correctamente", curso });
        }
        #endregion


        #region-->delete
        [HttpDelete("{id}")]
        public IActionResult DeleteGestion(int id)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);
            if (curso == null)
                return NotFound(new { mensaje = "Curso no encontrado" });

            cursos.Remove(curso);
            return Ok(new { mensaje = "Curso eliminado correctamente" });
        }
        #endregion
    }
}
