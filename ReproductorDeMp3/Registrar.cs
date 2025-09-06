using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace ReproductorDeMp3
{
	public partial class Registrar : Form
	{
		public Registrar()
		{
			InitializeComponent();
			
		}
	
		
		void Button1Click(object sender, EventArgs e)
		{
			Usuario user = new Usuario();
			user.Nombre = txtNombre.Text;
			user.Apellidos = txtApellido.Text;
			user.CI =  txtNroCedula.Text;
			user.FechaNacimiento = Convert.ToDateTime(dtpFechaNacimiento);
			user.NombreUsuario = txtNombreUsuario.Text;
			
		}
	}
}
