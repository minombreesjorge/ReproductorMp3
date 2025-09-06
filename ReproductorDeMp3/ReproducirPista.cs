using System;

namespace ReproductorDeMp3
{
	public class ReproducirPista
	{
		private int identReproduccion;
		
		public int IdentReproduccion {
			get { return identReproduccion; }
			set { identReproduccion = value; }
		}
		
		private string identUsuario;
		
		public string IdentUsuario {
			get { return identUsuario; }
			set { identUsuario = value; }
		}

		private int identPista;
		
		public int IdentPista {
			get { return identPista; }
			set { identPista = value; }
		}


        private DateTime fechaReprodcucion;
        
		public DateTime FechaReprodcucion {
			get { return fechaReprodcucion; }
			set { fechaReprodcucion = value; }
		}
        
        		
		public ReproducirPista()
		{
		}
	}
}
