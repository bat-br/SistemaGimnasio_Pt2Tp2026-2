using Xunit;
using SistemaGesionGimnasio.Modelos;


namespace SistemaGimnasio
{
    public class RutinaTest
    {
        [Fact]
        public void AgregarEjercicio_DebeAgregarALista()
        {
            //Arrange
            Rutina rutina = new Rutina("Brazo", 20);
            Ejercicio ejercicio1 = new Ejercicio("Press",4,2,60);
            Ejercicio ejercicio2 = new Ejercicio("Fondos", 10, 3, 60);
            Ejercicio ejercicio3 = new Ejercicio("Lagartija", 15, 3, 60);

            //Act
            rutina.AgregarEjercicio(ejercicio1);
            rutina.AgregarEjercicio(ejercicio2);
            rutina.AgregarEjercicio(ejercicio3);

            //Assert

            Assert.Contains("Press", rutina.ObtenerEjercicios()[0].Nombre);
            Assert.NotEmpty(rutina.ObtenerEjercicios());
        }
    }
}
