using Xunit;
using SistemaGesionGimnasio.Modelos;

namespace SistemaGimnasio
{
    public class UsuarioTest
    {
        [Fact]
        public void AsignarRutina_DebeAsignarCorrectamente()
        {
            //Arange
            Usuario usuario = new Usuario("Juan", 10, "Musculo");
            Rutina rutina = new Rutina("Brazo", 120);

            //Act
            usuario.AsignarRutina(rutina);

            //Assert

            Assert.Equal("Brazo", usuario.RutinaAsignada.Nombre);
        }
    }
}
