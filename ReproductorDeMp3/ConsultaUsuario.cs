using System;

namespace ReproductorDeMp3
{
	public class ConsultaUsuario
	{
		private int idConsulta;
		
		public int IdConsulta {
			get { return idConsulta; }
			set { idConsulta = value; }
		}

		private int idUsuario;
		
		public int IdUsuario {
			get { return idUsuario; }
			set { idUsuario = value; }
		}
		private DateTime fechaDevolucion;
		
		public DateTime FechaDevolucion {
			get { return fechaDevolucion; }
			set { fechaDevolucion = value; }
		}
		
		public ConsultaUsuario()
		{
		}
	}
}
