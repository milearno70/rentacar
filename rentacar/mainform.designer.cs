namespace rentacar
{
    partial class mainform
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
            this.lbltitle = new System.Windows.Forms.Label();
            this.lblinfo = new System.Windows.Forms.Label();
            this.btncars = new System.Windows.Forms.Button();
            this.btncustomers = new System.Windows.Forms.Button();
            this.btnrentals = new System.Windows.Forms.Button();
            this.btnexit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbltitle
            // 
            this.lbltitle.AutoSize = true;
            this.lbltitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbltitle.Location = new System.Drawing.Point(20, 15);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(130, 30);
            this.lbltitle.TabIndex = 0;
            this.lbltitle.Text = "Rent a Car";
            // 
            // lblinfo
            // 
            this.lblinfo.Location = new System.Drawing.Point(20, 65);
            this.lblinfo.Name = "lblinfo";
            this.lblinfo.Size = new System.Drawing.Size(380, 70);
            this.lblinfo.TabIndex = 1;
            this.lblinfo.Text = "";
            // 
            // btncars
            // 
            this.btncars.UseVisualStyleBackColor = true;
            this.btncars.Location = new System.Drawing.Point(20, 150);
            this.btncars.Name = "btncars";
            this.btncars.Size = new System.Drawing.Size(180, 40);
            this.btncars.TabIndex = 2;
            this.btncars.Text = "Maşınlar";
            this.btncars.Click += new System.EventHandler(this.btncars_click);
            // 
            // btncustomers
            // 
            this.btncustomers.UseVisualStyleBackColor = true;
            this.btncustomers.Location = new System.Drawing.Point(220, 150);
            this.btncustomers.Name = "btncustomers";
            this.btncustomers.Size = new System.Drawing.Size(180, 40);
            this.btncustomers.TabIndex = 3;
            this.btncustomers.Text = "Müştərilər";
            this.btncustomers.Click += new System.EventHandler(this.btncustomers_click);
            // 
            // btnrentals
            // 
            this.btnrentals.UseVisualStyleBackColor = true;
            this.btnrentals.Location = new System.Drawing.Point(20, 200);
            this.btnrentals.Name = "btnrentals";
            this.btnrentals.Size = new System.Drawing.Size(180, 40);
            this.btnrentals.TabIndex = 4;
            this.btnrentals.Text = "İcarələr";
            this.btnrentals.Click += new System.EventHandler(this.btnrentals_click);
            // 
            // btnexit
            // 
            this.btnexit.UseVisualStyleBackColor = true;
            this.btnexit.Location = new System.Drawing.Point(220, 200);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(180, 40);
            this.btnexit.TabIndex = 5;
            this.btnexit.Text = "Çıxış";
            this.btnexit.Click += new System.EventHandler(this.btnexit_click);
            // 
            // mainform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 270);
            this.Controls.Add(this.lbltitle);
            this.Controls.Add(this.lblinfo);
            this.Controls.Add(this.btncars);
            this.Controls.Add(this.btncustomers);
            this.Controls.Add(this.btnrentals);
            this.Controls.Add(this.btnexit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "mainform";
            this.Text = "Rent a Car";
            this.Load += new System.EventHandler(this.mainform_load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltitle;
        private System.Windows.Forms.Label lblinfo;
        private System.Windows.Forms.Button btncars;
        private System.Windows.Forms.Button btncustomers;
        private System.Windows.Forms.Button btnrentals;
        private System.Windows.Forms.Button btnexit;
    }
}
