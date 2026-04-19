using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMehtod.Producto
{
	public class PerroCallejero : Perro
	{
		public override void MostrarTipo()
		{
			Console.WriteLine("Soy un perro callejero ");
		}
	}
}
