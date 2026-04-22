using SistemaGesionGimnasio.Modelos;
namespace SistemaGesionGimnasio.Gestores
{
    public class GestorEntrenadores
    {
        private List<Entrenador> entrenadores;

        public GestorEntrenadores()
        {
            entrenadores = new List<Entrenador>();
        }
        public void RegistrarEntrenador(string nombre, string especialidad)
        {
            entrenadores.Add(new Entrenador(nombre, especialidad));
        }
        public Entrenador BuscarEntrenadores(string nombre)
        {
            return entrenadores.FirstOrDefault(e => e.Nombre == nombre);
        }
    }
}
