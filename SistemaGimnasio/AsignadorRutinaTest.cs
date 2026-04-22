using Xunit;
using SistemaGesionGimnasio.Modelos;
using SistemaGesionGimnasio.Servicios;

namespace SistemaGimnasio
{
    public class AsignadorRutinaTest
    {
        [Fact]
        public void AsignarUsuarios_DebeAsignarCorrectamente()
        {
            //Arange
            Usuario usuario = new Usuario("Juan", 10, "Musculo");
            AsignadorRutinas asignador = new AsignadorRutinas();
            Rutina rutina = new Rutina("Brazo", 20);
            //Act
            asignador.AsignarRutinaAUsuario(usuario, rutina);

            //Assert
            Assert.Equal(rutina,usuario.RutinaAsignada);
        }
        [Fact]
        public void AsignarUsuarioAEntrenador_DebeAsignarCorrectamente()
        {
            //Arange
            Usuario usuario = new Usuario("Juan", 10, "Musculo");
            AsignadorRutinas asignador = new AsignadorRutinas();
            Entrenador entrenador = new Entrenador("Pancho", "Musculo");

            //Act
            asignador.AsignarUsuarioAEntrenador(usuario, entrenador);

            //Assert
            Assert.Contains(usuario,entrenador.ObtneerUsuarios());

        }
    }
}
