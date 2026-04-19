using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FactoryMehtod.Producto;

namespace FactoryMehtod.Creador
{
	public class CreadorPerroNormal : CreadorPerro
	{
		public override Perro FactoryMethod()
		{
			return new PerroNormal();
		}
	}
}
