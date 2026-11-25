using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SonicRetro.SonLVL.GodotExporter;
using SonicRetro.SonLVL.API;

namespace SonicRetro.SonLVL
{
	public partial class GdExportSettingsDialog : Form
	{

		public GdExportSettingsDialog()
		{
			InitializeComponent();
		}

		private void GdExportSettingsDialog_Load(object sender, EventArgs e)
		{
			ProjectRootSelector.FileName = Exporter.GodotProjectRoot;
		}

		private void CancelButton_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void ApplyButton_Click(object sender, EventArgs e)
		{
			Exporter.GodotProjectRoot = ProjectRootSelector.FileName;
		}

		private void OKButton_Click(object sender, EventArgs e)
		{
			ApplyButton_Click(sender, e);
			CancelButton_Click(sender, e);
		}
	}
}
