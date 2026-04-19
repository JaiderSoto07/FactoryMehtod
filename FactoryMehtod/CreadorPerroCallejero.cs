using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FactoryMehtod.Producto;

namespace FactoryMehtod.Creador
{
	public class CreadorPerroCallejero : CreadorPerro
	{
		public override Perro FactoryMethod()
		{
			return new PerroCallejero();
		}
	}
}
