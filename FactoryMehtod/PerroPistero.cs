using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FactoryMehtod.Producto;

namespace FactoryMehtod.Producto
{
	public class PerroPistero : Perro
	{
		public override void MostrarTipo()
		{
			Console.WriteLine("Soy un perro pistero");
		}
	}
}
