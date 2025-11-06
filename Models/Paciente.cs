using System.ComponentModel.DataAnnotations;

namespace Clínica_PetCare.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MinLength(2,ErrorMessage = "Debe tener al menos 2 caracteres.")]
        [Display(Name = "Mascota")]
        public string NombreMascota { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar una especie.")]
        public string? Especie { get; set; }

        [Required(ErrorMessage = "Debe ingresar una raza.")]
        public string Raza {  get; set; } = string.Empty;

        [Range(0,25, ErrorMessage = "La edad debe ser entre 0 años a 25 años.")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MinLength(3, ErrorMessage = "Debe tener al menos 3 caracteres.")]
        [Display(Name = "Nombre")]
        public string NombreDueno { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [Phone(ErrorMessage ="Formato no valido.")]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "Debe tener 8 caracteres.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Display(Name = "Fecha de Registro")]
        [DataType(DataType.DateTime)]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
