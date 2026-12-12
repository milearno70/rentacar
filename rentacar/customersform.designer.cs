namespace rentacar
{
    partial class customersform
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
            this.lblname = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.lblphone = new System.Windows.Forms.Label();
            this.txtphone = new System.Windows.Forms.TextBox();
            this.lbllicense = new System.Windows.Forms.Label();
            this.txtlicense = new System.Windows.Forms.TextBox();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.dgvcustomers = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcustomers)).BeginInit();
            this.SuspendLayout();
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Location = new System.Drawing.Point(20, 15);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(54, 15);
            this.lblname.TabIndex = 0;
            this.lblname.Text = "Ad Soyad";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(20, 35);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(200, 23);
            this.txtname.TabIndex = 1;
            // 
            // lblphone
            // 
            this.lblphone.AutoSize = true;
            this.lblphone.Location = new System.Drawing.Point(235, 15);
            this.lblphone.Name = "lblphone";
            this.lblphone.Size = new System.Drawing.Size(45, 15);
            this.lblphone.TabIndex = 2;
            this.lblphone.Text = "Telefon";
            // 
            // txtphone
            // 
            this.txtphone.Location = new System.Drawing.Point(235, 35);
            this.txtphone.Name = "txtphone";
            this.txtphone.Size = new System.Drawing.Size(150, 23);
            this.txtphone.TabIndex = 3;
            // 
            // lbllicense
            // 
            this.lbllicense.AutoSize = true;
            this.lbllicense.Location = new System.Drawing.Point(400, 15);
            this.lbllicense.Name = "lbllicense";
            this.lbllicense.Size = new System.Drawing.Size(119, 15);
            this.lbllicense.TabIndex = 4;
            this.lbllicense.Text = "Sürücülük vəsiqəsi №";
            // 
            // txtlicense
            // 
            this.txtlicense.Location = new System.Drawing.Point(400, 35);
            this.txtlicense.Name = "txtlicense";
            this.txtlicense.Size = new System.Drawing.Size(200, 23);
            this.txtlicense.TabIndex = 5;
            // 
            // btnadd
            // 
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Location = new System.Drawing.Point(20, 75);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(100, 30);
            this.btnadd.TabIndex = 6;
            this.btnadd.Text = "Əlavə et";
            this.btnadd.Click += new System.EventHandler(this.btnadd_click);
            // 
            // btnupdate
            // 
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Location = new System.Drawing.Point(130, 75);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(100, 30);
            this.btnupdate.TabIndex = 7;
            this.btnupdate.Text = "Yenilə";
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_click);
            // 
            // btndelete
            // 
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Location = new System.Drawing.Point(240, 75);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(100, 30);
            this.btndelete.TabIndex = 8;
            this.btndelete.Text = "Sil";
            this.btndelete.Click += new System.EventHandler(this.btndelete_click);
            // 
            // btnclear
            // 
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Location = new System.Drawing.Point(350, 75);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(100, 30);
            this.btnclear.TabIndex = 9;
            this.btnclear.Text = "Təmizlə";
            this.btnclear.Click += new System.EventHandler(this.btnclear_click);
            // 
            // dgvcustomers
            // 
            this.dgvcustomers.AllowUserToAddRows = false;
            this.dgvcustomers.AllowUserToDeleteRows = false;
            this.dgvcustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvcustomers.MultiSelect = false;
            this.dgvcustomers.ReadOnly = true;
            this.dgvcustomers.RowHeadersVisible = false;
            this.dgvcustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvcustomers.Location = new System.Drawing.Point(20, 120);
            this.dgvcustomers.Name = "dgvcustomers";
            this.dgvcustomers.Size = new System.Drawing.Size(600, 300);
            this.dgvcustomers.TabIndex = 10;
            this.dgvcustomers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvcustomers_cellclick);
            // 
            // customersform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 440);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lblphone);
            this.Controls.Add(this.txtphone);
            this.Controls.Add(this.lbllicense);
            this.Controls.Add(this.txtlicense);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.dgvcustomers);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "customersform";
            this.Text = "Müştərilər";
            this.Load += new System.EventHandler(this.customersform_load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvcustomers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label lblphone;
        private System.Windows.Forms.TextBox txtphone;
        private System.Windows.Forms.Label lbllicense;
        private System.Windows.Forms.TextBox txtlicense;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.DataGridView dgvcustomers;
    }
}
