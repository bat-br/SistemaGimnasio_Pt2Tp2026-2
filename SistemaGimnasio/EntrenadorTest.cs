using Xunit;
using SistemaGesionGimnasio.Modelos;


namespace SistemaGimnasio
{
    public class EntrenadorTest
    {
        [Fact]
        public void AsignarUsuario_DebeAgregarUsuario()
        {
          
            //Arrange
            Usuario usuario = new Usuario("Juan", 10, "Musculo");
            Entrenador entrenador = new Entrenador("Pancho", "Musculo");

            //Act
            entrenador.AgregarUsuario(usuario);

            //Assert
            Assert.Contains("Juan", entrenador.ObtneerUsuarios()[0].Nombre);
            Assert.Contains(usuario, entrenador.ObtneerUsuarios());
        }
    }
}
