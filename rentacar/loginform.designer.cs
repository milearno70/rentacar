namespace rentacar
{
    partial class loginform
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
            this.lbluser = new System.Windows.Forms.Label();
            this.txtuser = new System.Windows.Forms.TextBox();
            this.lblpass = new System.Windows.Forms.Label();
            this.txtpass = new System.Windows.Forms.TextBox();
            this.btnlogin = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbluser
            // 
            this.lbluser.AutoSize = true;
            this.lbluser.Location = new System.Drawing.Point(20, 20);
            this.lbluser.Name = "lbluser";
            this.lbluser.Size = new System.Drawing.Size(87, 15);
            this.lbluser.TabIndex = 0;
            this.lbluser.Text = "İstifadəçi adı:";
            // 
            // txtuser
            // 
            this.txtuser.Location = new System.Drawing.Point(20, 40);
            this.txtuser.Name = "txtuser";
            this.txtuser.Size = new System.Drawing.Size(250, 23);
            this.txtuser.TabIndex = 1;
            // 
            // lblpass
            // 
            this.lblpass.AutoSize = true;
            this.lblpass.Location = new System.Drawing.Point(20, 75);
            this.lblpass.Name = "lblpass";
            this.lblpass.Size = new System.Drawing.Size(38, 15);
            this.lblpass.TabIndex = 2;
            this.lblpass.Text = "Parol:";
            // 
            // txtpass
            // 
            this.txtpass.PasswordChar = '*';
            this.txtpass.Location = new System.Drawing.Point(20, 95);
            this.txtpass.Name = "txtpass";
            this.txtpass.Size = new System.Drawing.Size(250, 23);
            this.txtpass.TabIndex = 3;
            // 
            // btnlogin
            // 
            this.btnlogin.UseVisualStyleBackColor = true;
            this.btnlogin.Location = new System.Drawing.Point(20, 135);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(250, 30);
            this.btnlogin.TabIndex = 4;
            this.btnlogin.Text = "Daxil ol";
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_click);
            // 
            // loginform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 190);
            this.Controls.Add(this.lbluser);
            this.Controls.Add(this.txtuser);
            this.Controls.Add(this.lblpass);
            this.Controls.Add(this.txtpass);
            this.Controls.Add(this.btnlogin);
            this.AcceptButton = this.btnlogin;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "loginform";
            this.Text = "Giriş";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbluser;
        private System.Windows.Forms.TextBox txtuser;
        private System.Windows.Forms.Label lblpass;
        private System.Windows.Forms.TextBox txtpass;
        private System.Windows.Forms.Button btnlogin;
    }
}
