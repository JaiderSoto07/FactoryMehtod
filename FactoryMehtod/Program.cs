using FactoryMehtod.Creador;
using FactoryMehtod.Producto;

CreadorPerro creador;

Console.WriteLine("Seleccione el tipo de perro:");
Console.WriteLine($"\n1 - Perro Normal" +
	"\n2 - Perro Policia" +
	"\n3 - Perro Robot" +
	"\n4 - Perro Pastor" +
	"\n5 - Perro Callejero" +
	"\n6 - Perro Pistero");

int opcion = int.Parse(Console.ReadLine());

switch (opcion)
{
	case 1:
		creador = new CreadorPerroNormal();
		break;
	case 2:
		creador = new CreadorPerroPolicia();
		break;
	case 3:
		creador = new CreadorPerroRobot();
		break;
	case 4:
		creador = new CreadorPerroPastor();
		break;
	case 5:
		creador = new CreadorPerroCallejero();
		break;
	case 6:
		creador = new CreadorPerroPistero();
		break;
	default:
		Console.WriteLine("Opción no válida");
		return;
}

Perro perro = creador.FactoryMethod();
perro.MostrarTipo();

Console.WriteLine("\nPrueba pull request");