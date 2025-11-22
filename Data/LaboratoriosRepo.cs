using LaboratoriosCampusTech.Models;

namespace LaboratoriosCampusTech.Data
{
    public class LaboratoriosRepo
    {
        private static readonly List<Laboratorio> _laboratorios = new();

        private static int _nextId = 1;

        public static IEnumerable<Laboratorio> ObtenerTodos() => _laboratorios.AsReadOnly();


        public static void Agregar(Laboratorio l)
        {
            l.Id = _nextId++;
            _laboratorios.Add(l);
        }

    }
}
