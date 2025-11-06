using Clínica_PetCare.Data;
using Clínica_PetCare.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Clínica_PetCare.Controllers
{
    public class PacientesController : Controller
    {
   
        private void CargarEspecies()
        {
            ViewBag.Especies = new List<SelectListItem>
            {
                new SelectListItem { Value = "Perro", Text = "Perro" },
                new SelectListItem { Value = "Gato",  Text = "Gato"  },
                new SelectListItem { Value = "Ave",   Text = "Ave"   },
                new SelectListItem { Value = "Otro",  Text = "Otro"  }
            };
        }

        public IActionResult Index()
        {
            var pacientes = PacientesRepo.ObtenerTodos();
            return View(pacientes);
        }


        public IActionResult Create()
        {
            CargarEspecies();              
            return View(new Paciente());
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Paciente model)
        {
            if (!ModelState.IsValid)
            {
                CargarEspecies();           
                return View(model);
            }

            model.FechaRegistro = DateTime.Now;

            PacientesRepo.Agregar(model);
            TempData["Mensaje"] = $"'{model.NombreMascota}' registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}


