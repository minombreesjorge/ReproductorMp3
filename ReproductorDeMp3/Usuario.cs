
using System;

namespace ReproductorDeMp3
{
	/// <summary>
	/// Description of Usuario.
	/// </summary>
	public class Usuario
	{
	        private string nombre;
	        
			public string Nombre {
				get { return nombre; }
				set { nombre = value; }
			}
	        
			private string apellidos;
			
			public string Apellidos {
				get { return apellidos; }
				set { apellidos = value; }
			}
			
			private string cI;
			
			public string CI {
				get { return cI; }
				set { cI = value; }
			}
			
			private string nombreUsuario;
			
			public string NombreUsuario {
				get { return nombreUsuario; }
				set { nombreUsuario = value; }
			}
			
			private DateTime fechaNacimiento;
			
			public DateTime FechaNacimiento {
				get { return fechaNacimiento; }
				set { fechaNacimiento = value; }
			}
			
			private DateTime fechaRegistro;
			
			public DateTime FechaRegistro {
				get { return fechaRegistro; }
				set { fechaRegistro = value; }
			}
			
			
		public Usuario()
		{
			
		}
	}
}
