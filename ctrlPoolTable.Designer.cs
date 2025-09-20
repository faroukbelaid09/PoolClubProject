namespace PoolClubProject
{
    partial class ctrlPoolTable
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlPoolTable));
            this.TableGB = new System.Windows.Forms.GroupBox();
            this.TimeSpent = new System.Windows.Forms.Label();
            this.EndBTN = new System.Windows.Forms.Button();
            this.StartBTN = new System.Windows.Forms.Button();
            this.PlayerName = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Counter = new System.Windows.Forms.Timer(this.components);
            this.TableGB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // TableGB
            // 
            this.TableGB.BackColor = System.Drawing.SystemColors.Desktop;
            this.TableGB.Controls.Add(this.TimeSpent);
            this.TableGB.Controls.Add(this.EndBTN);
            this.TableGB.Controls.Add(this.StartBTN);
            this.TableGB.Controls.Add(this.PlayerName);
            this.TableGB.Controls.Add(this.pictureBox1);
            this.TableGB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TableGB.ForeColor = System.Drawing.SystemColors.Control;
            this.TableGB.Location = new System.Drawing.Point(3, 3);
            this.TableGB.Name = "TableGB";
            this.TableGB.Size = new System.Drawing.Size(412, 286);
            this.TableGB.TabIndex = 0;
            this.TableGB.TabStop = false;
            this.TableGB.Text = "Table";
            // 
            // TimeSpent
            // 
            this.TimeSpent.AutoSize = true;
            this.TimeSpent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TimeSpent.Location = new System.Drawing.Point(140, 251);
            this.TimeSpent.Name = "TimeSpent";
            this.TimeSpent.Size = new System.Drawing.Size(79, 20);
            this.TimeSpent.TabIndex = 4;
            this.TimeSpent.Text = "00:00:00";
            // 
            // EndBTN
            // 
            this.EndBTN.BackColor = System.Drawing.SystemColors.Desktop;
            this.EndBTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EndBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EndBTN.ForeColor = System.Drawing.SystemColors.Control;
            this.EndBTN.Location = new System.Drawing.Point(298, 152);
            this.EndBTN.Name = "EndBTN";
            this.EndBTN.Size = new System.Drawing.Size(89, 35);
            this.EndBTN.TabIndex = 3;
            this.EndBTN.Text = "End";
            this.EndBTN.UseVisualStyleBackColor = false;
            this.EndBTN.Click += new System.EventHandler(this.EndBTN_Click_1);
            // 
            // StartBTN
            // 
            this.StartBTN.BackColor = System.Drawing.SystemColors.Desktop;
            this.StartBTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StartBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StartBTN.ForeColor = System.Drawing.SystemColors.Control;
            this.StartBTN.Location = new System.Drawing.Point(298, 93);
            this.StartBTN.Name = "StartBTN";
            this.StartBTN.Size = new System.Drawing.Size(89, 35);
            this.StartBTN.TabIndex = 2;
            this.StartBTN.Text = "Start";
            this.StartBTN.UseVisualStyleBackColor = false;
            this.StartBTN.Click += new System.EventHandler(this.StartBTN_Click_1);
            // 
            // PlayerName
            // 
            this.PlayerName.AutoSize = true;
            this.PlayerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerName.Location = new System.Drawing.Point(149, 25);
            this.PlayerName.Name = "PlayerName";
            this.PlayerName.Size = new System.Drawing.Size(58, 20);
            this.PlayerName.TabIndex = 1;
            this.PlayerName.Text = "Player";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(20, 62);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(259, 170);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Counter
            // 
            this.Counter.Interval = 1000;
            this.Counter.Tick += new System.EventHandler(this.Counter_Tick);
            // 
            // ctrlPoolTable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.Controls.Add(this.TableGB);
            this.Name = "ctrlPoolTable";
            this.Size = new System.Drawing.Size(419, 294);
            this.TableGB.ResumeLayout(false);
            this.TableGB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox TableGB;
        private System.Windows.Forms.Label PlayerName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button StartBTN;
        private System.Windows.Forms.Button EndBTN;
        private System.Windows.Forms.Label TimeSpent;
        private System.Windows.Forms.Timer Counter;
    }
}
