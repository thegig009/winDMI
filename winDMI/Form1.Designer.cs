namespace winDMI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            formToolStripMenuItem = new ToolStripMenuItem();
            ขยายMaximizeToolStripMenuItem = new ToolStripMenuItem();
            ยอminimzeToolStripMenuItem = new ToolStripMenuItem();
            ปดโปรเเกรมExitToolStripMenuItem = new ToolStripMenuItem();
            mmuNormal = new ToolStripMenuItem();
            mmuClose = new ToolStripMenuItem();
            mmuCloseAll = new ToolStripMenuItem();
            formAToolStripMenuItem = new ToolStripMenuItem();
            formBToolStripMenuItem = new ToolStripMenuItem();
            formCToolStripMenuItem = new ToolStripMenuItem();
            GIG = new ToolStripMenuItem();
            tileHorizontal = new ToolStripMenuItem();
            tileVertical = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { formToolStripMenuItem, formAToolStripMenuItem, formBToolStripMenuItem, formCToolStripMenuItem, GIG });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // formToolStripMenuItem
            // 
            formToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ขยายMaximizeToolStripMenuItem, ยอminimzeToolStripMenuItem, ปดโปรเเกรมExitToolStripMenuItem, mmuNormal, mmuClose, mmuCloseAll });
            formToolStripMenuItem.Name = "formToolStripMenuItem";
            formToolStripMenuItem.Size = new Size(55, 24);
            formToolStripMenuItem.Text = "form";
            // 
            // ขยายMaximizeToolStripMenuItem
            // 
            ขยายMaximizeToolStripMenuItem.Name = "ขยายMaximizeToolStripMenuItem";
            ขยายMaximizeToolStripMenuItem.Size = new Size(255, 26);
            ขยายMaximizeToolStripMenuItem.Text = "ขยาย (Maximize)";
            ขยายMaximizeToolStripMenuItem.Click += ขยายMaximizeToolStripMenuItem_Click_1;
            // 
            // ยอminimzeToolStripMenuItem
            // 
            ยอminimzeToolStripMenuItem.Name = "ยอminimzeToolStripMenuItem";
            ยอminimzeToolStripMenuItem.Size = new Size(255, 26);
            ยอminimzeToolStripMenuItem.Text = "ย่อ(minimze)";
            ยอminimzeToolStripMenuItem.Click += ยอminimzeToolStripMenuItem_Click;
            // 
            // ปดโปรเเกรมExitToolStripMenuItem
            // 
            ปดโปรเเกรมExitToolStripMenuItem.Name = "ปดโปรเเกรมExitToolStripMenuItem";
            ปดโปรเเกรมExitToolStripMenuItem.Size = new Size(255, 26);
            ปดโปรเเกรมExitToolStripMenuItem.Text = "ปิดโปรเเกรม(Exit)";
            ปดโปรเเกรมExitToolStripMenuItem.Click += ปดโปรเเกรมExitToolStripMenuItem_Click;
            // 
            // mmuNormal
            // 
            mmuNormal.Name = "mmuNormal";
            mmuNormal.Size = new Size(255, 26);
            mmuNormal.Text = "ปรับเป็นปกติ(Normal)";
            mmuNormal.Click += mmuNormal_Click;
            // 
            // mmuClose
            // 
            mmuClose.Name = "mmuClose";
            mmuClose.Size = new Size(255, 26);
            mmuClose.Text = "ปิดฟอร์ม(Close)";
            mmuClose.Click += mmuClose_Click;
            // 
            // mmuCloseAll
            // 
            mmuCloseAll.Name = "mmuCloseAll";
            mmuCloseAll.Size = new Size(255, 26);
            mmuCloseAll.Text = "เปิดฟอร์มทั้งหมด(Close All)";
            mmuCloseAll.Click += mmuCloseAll_Click;
            // 
            // formAToolStripMenuItem
            // 
            formAToolStripMenuItem.Name = "formAToolStripMenuItem";
            formAToolStripMenuItem.Size = new Size(65, 24);
            formAToolStripMenuItem.Text = "formA";
            formAToolStripMenuItem.Click += formAToolStripMenuItem_Click;
            // 
            // formBToolStripMenuItem
            // 
            formBToolStripMenuItem.Name = "formBToolStripMenuItem";
            formBToolStripMenuItem.Size = new Size(64, 24);
            formBToolStripMenuItem.Text = "formB";
            formBToolStripMenuItem.Click += formBToolStripMenuItem_Click;
            // 
            // formCToolStripMenuItem
            // 
            formCToolStripMenuItem.Name = "formCToolStripMenuItem";
            formCToolStripMenuItem.Size = new Size(64, 24);
            formCToolStripMenuItem.Text = "formC";
            formCToolStripMenuItem.Click += formCToolStripMenuItem_Click;
            // 
            // GIG
            // 
            GIG.DropDownItems.AddRange(new ToolStripItem[] { tileHorizontal, tileVertical });
            GIG.Name = "GIG";
            GIG.Size = new Size(96, 24);
            GIG.Text = "จัดเรียงฟอร์ม";
            GIG.Click += GIG_Click;
            // 
            // tileHorizontal
            // 
            tileHorizontal.Name = "tileHorizontal";
            tileHorizontal.Size = new Size(186, 26);
            tileHorizontal.Text = "TileHorizontal";
            tileHorizontal.Click += tileHorizontal_Click;
            // 
            // tileVertical
            // 
            tileVertical.Name = "tileVertical";
            tileVertical.Size = new Size(186, 26);
            tileVertical.Text = "TileVertical";
            tileVertical.Click += tileVertical_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "ทดสอบ  DMI";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem formToolStripMenuItem;
        private ToolStripMenuItem ขยายMaximizeToolStripMenuItem;
        private ToolStripMenuItem ยอminimzeToolStripMenuItem;
        private ToolStripMenuItem ปดโปรเเกรมExitToolStripMenuItem;
        private ToolStripMenuItem formAToolStripMenuItem;
        private ToolStripMenuItem formBToolStripMenuItem;
        private ToolStripMenuItem formCToolStripMenuItem;
        private ToolStripMenuItem mmuNormal;
        private ToolStripMenuItem mmuClose;
        private ToolStripMenuItem mmuCloseAll;
        private ToolStripMenuItem GIG;
        private ToolStripMenuItem tileHorizontal;
        private ToolStripMenuItem tileVertical;
    }
}
