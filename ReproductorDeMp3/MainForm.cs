using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ReproductorDeMp3
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			
		}
		
		
		void Button1Click(object sender, EventArgs e)
		{
			Form formulario = new Registrar();
			formulario.Show();
		}
	}
}
