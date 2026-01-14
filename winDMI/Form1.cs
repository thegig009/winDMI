namespace winDMI
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
			this.IsMdiContainer = true;
		}

		// ===== ø—ß°Ï™—π‡¥’¬« ‡ª‘¥øÕ√Ï¡ (‰¡Ë‡ª‘¥´È”) =====
		private void OpenForm(Type formType)
		{
			foreach (Form f in this.MdiChildren)
			{
				if (f.GetType() == formType)
				{
					f.Activate(); // ∂È“‡ª‘¥Õ¬ŸË·≈È«
					return;
				}
			}

			Form frm = (Form)Activator.CreateInstance(formType);
			frm.MdiParent = this;
			frm.Show();
		}

		// ===== ‡¡πŸ‡ª‘¥øÕ√Ï¡ =====
		private void formAToolStripMenuItem_Click(object sender, EventArgs e)
		{
			OpenForm(typeof(formA));
		}

		private void formBToolStripMenuItem_Click(object sender, EventArgs e)
		{
			OpenForm(typeof(formB));
		}

		private void formCToolStripMenuItem_Click(object sender, EventArgs e)
		{
			OpenForm(typeof(formC));
		}

		// ===== §«∫§ÿ¡ÀπÈ“µË“ß =====
		private void ¢¬“¬MaximizeToolStripMenuItem_Click_1(object sender, EventArgs e)
		{
			this.WindowState = FormWindowState.Maximized;
		}

		private void ¬ÕminimzeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.WindowState = FormWindowState.Minimized;
		}

		private void mmuNormal_Click(object sender, EventArgs e)
		{
			this.WindowState = FormWindowState.Normal;
		}

		// ===== ®—¥‡√’¬ß MDI =====
		private void GIG_Click(object sender, EventArgs e)
		{
			this.LayoutMdi(MdiLayout.Cascade);
		}

		private void tileHorizontal_Click(object sender, EventArgs e)
		{
			this.LayoutMdi(MdiLayout.TileHorizontal);
		}

		private void tileVertical_Click(object sender, EventArgs e)
		{
			this.LayoutMdi(MdiLayout.TileVertical);
		}

		// ===== ª‘¥øÕ√Ï¡ =====
		private void mmuClose_Click(object sender, EventArgs e)
		{
			if (this.ActiveMdiChild != null)
			{
				this.ActiveMdiChild.Close();
			}
		}

		private void mmuCloseAll_Click(object sender, EventArgs e)
		{
			foreach (Form frm in this.MdiChildren)
			{
				frm.Close();
			}
		}

		// ===== ÕÕ°®“°‚ª√·°√¡ =====
		private void ª¥‚ª√‡‡°√¡ExitToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}
