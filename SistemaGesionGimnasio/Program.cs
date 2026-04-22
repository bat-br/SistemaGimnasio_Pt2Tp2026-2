using SistemaGesionGimnasio.Modelos;
using SistemaGesionGimnasio.Gestores;
using SistemaGesionGimnasio.Servicios;

Console.WriteLine("Sitema de Gestion de Gimnasio");

//Crear Usuario

Console.WriteLine("Ingresa el nombre del Usuario");
string nombreUsuario = Console.ReadLine()??"";
Console.WriteLine("Ingresa la edad del Usuario");
int edadUsuario =int.Parse(Console.ReadLine()??"");
Console.WriteLine("Ingresa el objetivo del Usuario");
string objetivoUsuario = Console.ReadLine() ?? "";

Usuario usuario = new Usuario(nombreUsuario,edadUsuario,objetivoUsuario);

//Crear entrenador


Console.WriteLine("Ingresa el nombre del Entrenador");
string nombreEntrenador = Console.ReadLine() ?? "";
Console.WriteLine("Ingresa la especialidad del Entrenador");
string especialidadEntrenador = Console.ReadLine() ?? "";

Entrenador entrenador = new Entrenador(nombreEntrenador, especialidadEntrenador);

//Crear Rutina
Console.WriteLine("Ingresa el nombre de la Rutina");
string nombreRutina = Console.ReadLine() ?? "";
Console.WriteLine("Ingresa la duracion de la Rutina");
int duracionRutina = int.Parse(Console.ReadLine() ?? "");

Rutina rutina = new Rutina(nombreRutina, duracionRutina);

//Agregar ejercicios a rutina

Console.WriteLine("Cuantos ejercicios tendra la rutina: ");
int numEjercicios = int.Parse(Console.ReadLine() ?? "");

for (int i=1; i<= numEjercicios; i++)
{
    Console.WriteLine($"Ejercicio {i}");
    Console.WriteLine("Nombre del Ejercicio:");
    string nombreEjercicio = Console.ReadLine() ?? "";
    Console.WriteLine("Numero de Repeticiones:");
    int repeticionesEjercicio =int.Parse( Console.ReadLine() ?? "");
    Console.WriteLine("Numero de Series:");
    int seriesEjercicio = int.Parse(Console.ReadLine() ?? "");
    Console.WriteLine("Tiempo descanso segundos:");
    int descansoEjercicio = int.Parse(Console.ReadLine() ?? "");

    Ejercicio ejercicio = new Ejercicio(nombreEjercicio,repeticionesEjercicio,seriesEjercicio,descansoEjercicio);
    rutina.AgregarEjercicio(ejercicio);
}
//Asignar rutina y entrenador a Usuario

AsignadorRutinas asignador = new AsignadorRutinas();

asignador.AsignarRutinaAUsuario(usuario, rutina);
asignador.AsignarUsuarioAEntrenador(usuario, entrenador);

//Mostrar resumen
Console.WriteLine("RESUMEN DE ASIGNACION");

Console.WriteLine($"Usuario {usuario.Nombre}| Objetivo {usuario.Objetivo}");
Console.WriteLine($"RutinaAsignada {usuario.RutinaAsignada.Nombre} | {usuario.RutinaAsignada.Duracion}");
Console.WriteLine($"Entrenador: {entrenador.Nombre}");

GestorUsuarios gestorUsuarios = new GestorUsuarios();
gestorUsuarios.RegistrarUsuario(usuario.Nombre,usuario.Edad,usuario.Objetivo);
var usuarioBuscado=gestorUsuarios.BuscarUsuario(usuario.Nombre);
var usuariosAsignados = entrenador.ObtneerUsuarios();

if(usuariosAsignados.Contains(usuarioBuscado))
{
    Console.WriteLine($"Entrenador asignado {entrenador.Nombre}");
}

