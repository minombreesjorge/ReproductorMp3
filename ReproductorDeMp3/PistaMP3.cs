using System;

namespace ReproductorDeMp3
{

	public class PistaMP3
	{
		private string album;
		
		public string Album {
			get { return album; }
			set { album = value; }
		}
		
		private int numeroRegistro;
		
		public int NumeroRegistro {
			get { return numeroRegistro; }
			set { numeroRegistro = value; }
		}
		
         private string nombreCancion;
         
		public string NombreCancion {
			get { return nombreCancion; }
			set { nombreCancion = value; }
		}
          
		private string cantante;
		
		public string Cantante {
			get { return cantante; }
			set { cantante = value; }
		}
		
		private DateTime fechaRegistro;
		
		public DateTime FechaRegistro {
			get { return fechaRegistro; }
			set { fechaRegistro = value; }
		}

		private string nombreArchivo;
		
		public string NombreArchivo {
			get { return nombreArchivo; }
			set { nombreArchivo = value; }
		}
       
		private bool esPublica;
		
		public bool EsPublica {
			get { return esPublica; }
			set { esPublica = value; }
		}
			
		private string genero;
		
		public string Genero {
			get { return genero; }
			set { genero = value; }
		}
		public PistaMP3()
		{
		}
	}
}
