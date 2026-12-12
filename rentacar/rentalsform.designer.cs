namespace rentacar
{
    partial class rentalsform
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
            this.lblcar = new System.Windows.Forms.Label();
            this.cmbcar = new System.Windows.Forms.ComboBox();
            this.lblcustomer = new System.Windows.Forms.Label();
            this.cmbcustomer = new System.Windows.Forms.ComboBox();
            this.lblstart = new System.Windows.Forms.Label();
            this.dtpstart = new System.Windows.Forms.DateTimePicker();
            this.lblend = new System.Windows.Forms.Label();
            this.dtpend = new System.Windows.Forms.DateTimePicker();
            this.lbltotal = new System.Windows.Forms.Label();
            this.btnrent = new System.Windows.Forms.Button();
            this.btnreturn = new System.Windows.Forms.Button();
            this.chkactive = new System.Windows.Forms.CheckBox();
            this.dgvrentals = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvrentals)).BeginInit();
            this.SuspendLayout();
            // 
            // lblcar
            // 
            this.lblcar.AutoSize = true;
            this.lblcar.Location = new System.Drawing.Point(20, 15);
            this.lblcar.Name = "lblcar";
            this.lblcar.Size = new System.Drawing.Size(147, 15);
            this.lblcar.TabIndex = 0;
            this.lblcar.Text = "Maşın (yalnız boş olanlar)";
            // 
            // cmbcar
            // 
            this.cmbcar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbcar.FormattingEnabled = true;
            this.cmbcar.Location = new System.Drawing.Point(20, 35);
            this.cmbcar.Name = "cmbcar";
            this.cmbcar.Size = new System.Drawing.Size(260, 23);
            this.cmbcar.TabIndex = 1;
            this.cmbcar.SelectedIndexChanged += new System.EventHandler(this.cmbcar_selectedindexchanged);
            // 
            // lblcustomer
            // 
            this.lblcustomer.AutoSize = true;
            this.lblcustomer.Location = new System.Drawing.Point(300, 15);
            this.lblcustomer.Name = "lblcustomer";
            this.lblcustomer.Size = new System.Drawing.Size(47, 15);
            this.lblcustomer.TabIndex = 2;
            this.lblcustomer.Text = "Müştəri";
            // 
            // cmbcustomer
            // 
            this.cmbcustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbcustomer.FormattingEnabled = true;
            this.cmbcustomer.Location = new System.Drawing.Point(300, 35);
            this.cmbcustomer.Name = "cmbcustomer";
            this.cmbcustomer.Size = new System.Drawing.Size(220, 23);
            this.cmbcustomer.TabIndex = 3;
            // 
            // lblstart
            // 
            this.lblstart.AutoSize = true;
            this.lblstart.Location = new System.Drawing.Point(540, 15);
            this.lblstart.Name = "lblstart";
            this.lblstart.Size = new System.Drawing.Size(83, 15);
            this.lblstart.TabIndex = 4;
            this.lblstart.Text = "Götürmə tarixi";
            // 
            // dtpstart
            // 
            this.dtpstart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpstart.Location = new System.Drawing.Point(540, 35);
            this.dtpstart.Name = "dtpstart";
            this.dtpstart.Size = new System.Drawing.Size(120, 23);
            this.dtpstart.TabIndex = 5;
            this.dtpstart.ValueChanged += new System.EventHandler(this.dtpstart_valuechanged);
            // 
            // lblend
            // 
            this.lblend.AutoSize = true;
            this.lblend.Location = new System.Drawing.Point(675, 15);
            this.lblend.Name = "lblend";
            this.lblend.Size = new System.Drawing.Size(90, 15);
            this.lblend.TabIndex = 6;
            this.lblend.Text = "Qaytarma tarixi";
            // 
            // dtpend
            // 
            this.dtpend.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpend.Location = new System.Drawing.Point(675, 35);
            this.dtpend.Name = "dtpend";
            this.dtpend.Size = new System.Drawing.Size(120, 23);
            this.dtpend.TabIndex = 7;
            this.dtpend.ValueChanged += new System.EventHandler(this.dtpend_valuechanged);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lbltotal.Location = new System.Drawing.Point(20, 80);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(100, 15);
            this.lbltotal.TabIndex = 8;
            this.lbltotal.Text = "Cəmi: 0 AZN";
            // 
            // btnrent
            // 
            this.btnrent.UseVisualStyleBackColor = true;
            this.btnrent.Location = new System.Drawing.Point(300, 72);
            this.btnrent.Name = "btnrent";
            this.btnrent.Size = new System.Drawing.Size(140, 32);
            this.btnrent.TabIndex = 9;
            this.btnrent.Text = "İcarəyə ver";
            this.btnrent.Click += new System.EventHandler(this.btnrent_click);
            // 
            // btnreturn
            // 
            this.btnreturn.UseVisualStyleBackColor = true;
            this.btnreturn.Location = new System.Drawing.Point(450, 72);
            this.btnreturn.Name = "btnreturn";
            this.btnreturn.Size = new System.Drawing.Size(140, 32);
            this.btnreturn.TabIndex = 10;
            this.btnreturn.Text = "Qaytarıldı";
            this.btnreturn.Click += new System.EventHandler(this.btnreturn_click);
            // 
            // chkactive
            // 
            this.chkactive.AutoSize = true;
            this.chkactive.UseVisualStyleBackColor = true;
            this.chkactive.Location = new System.Drawing.Point(620, 79);
            this.chkactive.Name = "chkactive";
            this.chkactive.Size = new System.Drawing.Size(140, 19);
            this.chkactive.TabIndex = 11;
            this.chkactive.Text = "Yalnız aktiv icarələr";
            this.chkactive.CheckedChanged += new System.EventHandler(this.chkactive_checkedchanged);
            // 
            // dgvrentals
            // 
            this.dgvrentals.AllowUserToAddRows = false;
            this.dgvrentals.AllowUserToDeleteRows = false;
            this.dgvrentals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvrentals.MultiSelect = false;
            this.dgvrentals.ReadOnly = true;
            this.dgvrentals.RowHeadersVisible = false;
            this.dgvrentals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvrentals.Location = new System.Drawing.Point(20, 120);
            this.dgvrentals.Name = "dgvrentals";
            this.dgvrentals.Size = new System.Drawing.Size(780, 380);
            this.dgvrentals.TabIndex = 12;
            // 
            // rentalsform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 520);
            this.Controls.Add(this.lblcar);
            this.Controls.Add(this.cmbcar);
            this.Controls.Add(this.lblcustomer);
            this.Controls.Add(this.cmbcustomer);
            this.Controls.Add(this.lblstart);
            this.Controls.Add(this.dtpstart);
            this.Controls.Add(this.lblend);
            this.Controls.Add(this.dtpend);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.btnrent);
            this.Controls.Add(this.btnreturn);
            this.Controls.Add(this.chkactive);
            this.Controls.Add(this.dgvrentals);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "rentalsform";
            this.Text = "İcarələr";
            this.Load += new System.EventHandler(this.rentalsform_load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvrentals)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblcar;
        private System.Windows.Forms.ComboBox cmbcar;
        private System.Windows.Forms.Label lblcustomer;
        private System.Windows.Forms.ComboBox cmbcustomer;
        private System.Windows.Forms.Label lblstart;
        private System.Windows.Forms.DateTimePicker dtpstart;
        private System.Windows.Forms.Label lblend;
        private System.Windows.Forms.DateTimePicker dtpend;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Button btnrent;
        private System.Windows.Forms.Button btnreturn;
        private System.Windows.Forms.CheckBox chkactive;
        private System.Windows.Forms.DataGridView dgvrentals;
    }
}
