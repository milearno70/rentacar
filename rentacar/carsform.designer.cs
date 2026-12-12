namespace rentacar
{
    partial class carsform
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
            this.lblbrand = new System.Windows.Forms.Label();
            this.txtbrand = new System.Windows.Forms.TextBox();
            this.lblmodel = new System.Windows.Forms.Label();
            this.txtmodel = new System.Windows.Forms.TextBox();
            this.lblyear = new System.Windows.Forms.Label();
            this.txtyear = new System.Windows.Forms.TextBox();
            this.lblplate = new System.Windows.Forms.Label();
            this.txtplate = new System.Windows.Forms.TextBox();
            this.lblprice = new System.Windows.Forms.Label();
            this.txtprice = new System.Windows.Forms.TextBox();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.lblsearch = new System.Windows.Forms.Label();
            this.txtsearch = new System.Windows.Forms.TextBox();
            this.dgvcars = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcars)).BeginInit();
            this.SuspendLayout();
            // 
            // lblbrand
            // 
            this.lblbrand.AutoSize = true;
            this.lblbrand.Location = new System.Drawing.Point(20, 15);
            this.lblbrand.Name = "lblbrand";
            this.lblbrand.Size = new System.Drawing.Size(38, 15);
            this.lblbrand.TabIndex = 0;
            this.lblbrand.Text = "Marka";
            // 
            // txtbrand
            // 
            this.txtbrand.Location = new System.Drawing.Point(20, 35);
            this.txtbrand.Name = "txtbrand";
            this.txtbrand.Size = new System.Drawing.Size(140, 23);
            this.txtbrand.TabIndex = 1;
            // 
            // lblmodel
            // 
            this.lblmodel.AutoSize = true;
            this.lblmodel.Location = new System.Drawing.Point(175, 15);
            this.lblmodel.Name = "lblmodel";
            this.lblmodel.Size = new System.Drawing.Size(39, 15);
            this.lblmodel.TabIndex = 2;
            this.lblmodel.Text = "Model";
            // 
            // txtmodel
            // 
            this.txtmodel.Location = new System.Drawing.Point(175, 35);
            this.txtmodel.Name = "txtmodel";
            this.txtmodel.Size = new System.Drawing.Size(140, 23);
            this.txtmodel.TabIndex = 3;
            // 
            // lblyear
            // 
            this.lblyear.AutoSize = true;
            this.lblyear.Location = new System.Drawing.Point(330, 15);
            this.lblyear.Name = "lblyear";
            this.lblyear.Size = new System.Drawing.Size(14, 15);
            this.lblyear.TabIndex = 4;
            this.lblyear.Text = "İl";
            // 
            // txtyear
            // 
            this.txtyear.Location = new System.Drawing.Point(330, 35);
            this.txtyear.Name = "txtyear";
            this.txtyear.Size = new System.Drawing.Size(70, 23);
            this.txtyear.TabIndex = 5;
            // 
            // lblplate
            // 
            this.lblplate.AutoSize = true;
            this.lblplate.Location = new System.Drawing.Point(415, 15);
            this.lblplate.Name = "lblplate";
            this.lblplate.Size = new System.Drawing.Size(44, 15);
            this.lblplate.TabIndex = 6;
            this.lblplate.Text = "Nömrə";
            // 
            // txtplate
            // 
            this.txtplate.Location = new System.Drawing.Point(415, 35);
            this.txtplate.Name = "txtplate";
            this.txtplate.Size = new System.Drawing.Size(110, 23);
            this.txtplate.TabIndex = 7;
            // 
            // lblprice
            // 
            this.lblprice.AutoSize = true;
            this.lblprice.Location = new System.Drawing.Point(540, 15);
            this.lblprice.Name = "lblprice";
            this.lblprice.Size = new System.Drawing.Size(91, 15);
            this.lblprice.TabIndex = 8;
            this.lblprice.Text = "Gündəlik qiymət";
            // 
            // txtprice
            // 
            this.txtprice.Location = new System.Drawing.Point(540, 35);
            this.txtprice.Name = "txtprice";
            this.txtprice.Size = new System.Drawing.Size(110, 23);
            this.txtprice.TabIndex = 9;
            // 
            // btnadd
            // 
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Location = new System.Drawing.Point(20, 75);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(100, 30);
            this.btnadd.TabIndex = 10;
            this.btnadd.Text = "Əlavə et";
            this.btnadd.Click += new System.EventHandler(this.btnadd_click);
            // 
            // btnupdate
            // 
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Location = new System.Drawing.Point(130, 75);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(100, 30);
            this.btnupdate.TabIndex = 11;
            this.btnupdate.Text = "Yenilə";
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_click);
            // 
            // btndelete
            // 
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Location = new System.Drawing.Point(240, 75);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(100, 30);
            this.btndelete.TabIndex = 12;
            this.btndelete.Text = "Sil";
            this.btndelete.Click += new System.EventHandler(this.btndelete_click);
            // 
            // btnclear
            // 
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Location = new System.Drawing.Point(350, 75);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(100, 30);
            this.btnclear.TabIndex = 13;
            this.btnclear.Text = "Təmizlə";
            this.btnclear.Click += new System.EventHandler(this.btnclear_click);
            // 
            // lblsearch
            // 
            this.lblsearch.AutoSize = true;
            this.lblsearch.Location = new System.Drawing.Point(520, 83);
            this.lblsearch.Name = "lblsearch";
            this.lblsearch.Size = new System.Drawing.Size(38, 15);
            this.lblsearch.TabIndex = 14;
            this.lblsearch.Text = "Axtar:";
            // 
            // txtsearch
            // 
            this.txtsearch.Location = new System.Drawing.Point(575, 79);
            this.txtsearch.Name = "txtsearch";
            this.txtsearch.Size = new System.Drawing.Size(185, 23);
            this.txtsearch.TabIndex = 15;
            this.txtsearch.TextChanged += new System.EventHandler(this.txtsearch_textchanged);
            // 
            // dgvcars
            // 
            this.dgvcars.AllowUserToAddRows = false;
            this.dgvcars.AllowUserToDeleteRows = false;
            this.dgvcars.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvcars.MultiSelect = false;
            this.dgvcars.ReadOnly = true;
            this.dgvcars.RowHeadersVisible = false;
            this.dgvcars.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvcars.Location = new System.Drawing.Point(20, 120);
            this.dgvcars.Name = "dgvcars";
            this.dgvcars.Size = new System.Drawing.Size(740, 360);
            this.dgvcars.TabIndex = 16;
            this.dgvcars.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvcars_cellclick);
            // 
            // carsform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.lblbrand);
            this.Controls.Add(this.txtbrand);
            this.Controls.Add(this.lblmodel);
            this.Controls.Add(this.txtmodel);
            this.Controls.Add(this.lblyear);
            this.Controls.Add(this.txtyear);
            this.Controls.Add(this.lblplate);
            this.Controls.Add(this.txtplate);
            this.Controls.Add(this.lblprice);
            this.Controls.Add(this.txtprice);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.lblsearch);
            this.Controls.Add(this.txtsearch);
            this.Controls.Add(this.dgvcars);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "carsform";
            this.Text = "Maşınlar";
            this.Load += new System.EventHandler(this.carsform_load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvcars)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblbrand;
        private System.Windows.Forms.TextBox txtbrand;
        private System.Windows.Forms.Label lblmodel;
        private System.Windows.Forms.TextBox txtmodel;
        private System.Windows.Forms.Label lblyear;
        private System.Windows.Forms.TextBox txtyear;
        private System.Windows.Forms.Label lblplate;
        private System.Windows.Forms.TextBox txtplate;
        private System.Windows.Forms.Label lblprice;
        private System.Windows.Forms.TextBox txtprice;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Label lblsearch;
        private System.Windows.Forms.TextBox txtsearch;
        private System.Windows.Forms.DataGridView dgvcars;
    }
}
