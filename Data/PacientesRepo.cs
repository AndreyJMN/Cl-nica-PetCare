using Clínica_PetCare.Models;

namespace Clínica_PetCare.Data
{
    public class PacientesRepo
    {
        private static readonly List<Paciente> _pacientes = new();
        private static int _nextId = 1;
        public static IReadOnlyList<Paciente> ObtenerTodos() => _pacientes.AsReadOnly();
        public static void Agregar(Paciente p)
        {
            p.Id = _nextId++;
            _pacientes.Add(p);
        }
    }
}
