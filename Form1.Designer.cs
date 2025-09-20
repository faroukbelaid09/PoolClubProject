namespace PoolClubProject
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ctrlPoolTable1 = new PoolClubProject.ctrlPoolTable();
            this.ctrlPoolTable2 = new PoolClubProject.ctrlPoolTable();
            this.ctrlPoolTable3 = new PoolClubProject.ctrlPoolTable();
            this.ctrlPoolTable4 = new PoolClubProject.ctrlPoolTable();
            this.SuspendLayout();
            // 
            // ctrlPoolTable1
            // 
            this.ctrlPoolTable1.BackColor = System.Drawing.SystemColors.Desktop;
            this.ctrlPoolTable1.Location = new System.Drawing.Point(12, 12);
            this.ctrlPoolTable1.Name = "ctrlPoolTable1";
            this.ctrlPoolTable1.Size = new System.Drawing.Size(419, 294);
            this.ctrlPoolTable1.TabIndex = 0;
            this.ctrlPoolTable1.TableFree += new System.EventHandler<PoolClubProject.PooTableEvent>(this.ctrlPoolTable1_TableFree);
            // 
            // ctrlPoolTable2
            // 
            this.ctrlPoolTable2.BackColor = System.Drawing.SystemColors.Desktop;
            this.ctrlPoolTable2.Location = new System.Drawing.Point(12, 312);
            this.ctrlPoolTable2.Name = "ctrlPoolTable2";
            this.ctrlPoolTable2.Size = new System.Drawing.Size(419, 294);
            this.ctrlPoolTable2.TabIndex = 1;
            this.ctrlPoolTable2.TableFree += new System.EventHandler<PoolClubProject.PooTableEvent>(this.ctrlPoolTable2_TableFree);
            // 
            // ctrlPoolTable3
            // 
            this.ctrlPoolTable3.BackColor = System.Drawing.SystemColors.Desktop;
            this.ctrlPoolTable3.Location = new System.Drawing.Point(450, 12);
            this.ctrlPoolTable3.Name = "ctrlPoolTable3";
            this.ctrlPoolTable3.Size = new System.Drawing.Size(419, 294);
            this.ctrlPoolTable3.TabIndex = 2;
            this.ctrlPoolTable3.TableFree += new System.EventHandler<PoolClubProject.PooTableEvent>(this.ctrlPoolTable3_TableFree);
            // 
            // ctrlPoolTable4
            // 
            this.ctrlPoolTable4.BackColor = System.Drawing.SystemColors.Desktop;
            this.ctrlPoolTable4.Location = new System.Drawing.Point(450, 312);
            this.ctrlPoolTable4.Name = "ctrlPoolTable4";
            this.ctrlPoolTable4.Size = new System.Drawing.Size(419, 294);
            this.ctrlPoolTable4.TabIndex = 3;
            this.ctrlPoolTable4.TableFree += new System.EventHandler<PoolClubProject.PooTableEvent>(this.ctrlPoolTable4_TableFree);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.ClientSize = new System.Drawing.Size(883, 618);
            this.Controls.Add(this.ctrlPoolTable4);
            this.Controls.Add(this.ctrlPoolTable3);
            this.Controls.Add(this.ctrlPoolTable2);
            this.Controls.Add(this.ctrlPoolTable1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlPoolTable ctrlPoolTable1;
        private ctrlPoolTable ctrlPoolTable2;
        private ctrlPoolTable ctrlPoolTable3;
        private ctrlPoolTable ctrlPoolTable4;
    }
}

