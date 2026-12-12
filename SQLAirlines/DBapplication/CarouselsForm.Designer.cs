namespace DBapplication
{
    partial class CarouselsForm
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
            this.dgvCarousels = new System.Windows.Forms.DataGridView();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.lblNumber = new System.Windows.Forms.Label();
            this.numNumber = new System.Windows.Forms.NumericUpDown();
            this.lblHall = new System.Windows.Forms.Label();
            this.cmbHall = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarousels)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNumber)).BeginInit();
            this.grpAdd.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvCarousels
            // 
            this.dgvCarousels.AllowUserToAddRows = false;
            this.dgvCarousels.AllowUserToDeleteRows = false;
            this.dgvCarousels.AllowUserToResizeRows = false;
            this.dgvCarousels.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCarousels.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCarousels.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCarousels.MultiSelect = false;
            this.dgvCarousels.ReadOnly = true;
            this.dgvCarousels.RowHeadersVisible = false;
            this.dgvCarousels.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCarousels.Location = new System.Drawing.Point(12, 12);
            this.dgvCarousels.Name = "dgvCarousels";
            this.dgvCarousels.Size = new System.Drawing.Size(736, 300);
            this.dgvCarousels.TabIndex = 1;
            // 
            // grpAdd
            // 
            this.grpAdd.Controls.Add(this.lblNumber);
            this.grpAdd.Controls.Add(this.numNumber);
            this.grpAdd.Controls.Add(this.lblHall);
            this.grpAdd.Controls.Add(this.cmbHall);
            this.grpAdd.Controls.Add(this.btnAdd);
            this.grpAdd.Controls.Add(this.lblHint);
            this.grpAdd.Location = new System.Drawing.Point(12, 322);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(736, 166);
            this.grpAdd.TabIndex = 2;
            this.grpAdd.Text = "Add a baggage carousel";
            this.grpAdd.TabStop = false;
            // 
            // lblNumber
            // 
            this.lblNumber.AutoSize = true;
            this.lblNumber.Location = new System.Drawing.Point(16, 36);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.TabIndex = 1;
            this.lblNumber.Text = "Carousel number";
            // 
            // numNumber
            // 
            this.numNumber.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.numNumber.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numNumber.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numNumber.Location = new System.Drawing.Point(160, 34);
            this.numNumber.Name = "numNumber";
            this.numNumber.Size = new System.Drawing.Size(120, 27);
            this.numNumber.TabIndex = 2;
            // 
            // lblHall
            // 
            this.lblHall.AutoSize = true;
            this.lblHall.Location = new System.Drawing.Point(16, 72);
            this.lblHall.Name = "lblHall";
            this.lblHall.TabIndex = 3;
            this.lblHall.Text = "Hall";
            // 
            // cmbHall
            // 
            this.cmbHall.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHall.FormattingEnabled = true;
            this.cmbHall.Location = new System.Drawing.Point(160, 69);
            this.cmbHall.Name = "cmbHall";
            this.cmbHall.Size = new System.Drawing.Size(400, 28);
            this.cmbHall.TabIndex = 4;
            // 
            // btnAdd
            // 
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Location = new System.Drawing.Point(160, 110);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(170, 36);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Add carousel";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(350, 119);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 6;
            this.lblHint.Text = "Only Arrival and Mixed halls are listed.";
            // 
            // CarouselsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 500);
            this.Controls.Add(this.grpAdd);
            this.Controls.Add(this.dgvCarousels);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "CarouselsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Baggage carousels";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CarouselsForm_FormClosing);
            this.Load += new System.EventHandler(this.CarouselsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarousels)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNumber)).EndInit();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCarousels;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.NumericUpDown numNumber;
        private System.Windows.Forms.Label lblHall;
        private System.Windows.Forms.ComboBox cmbHall;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblHint;
    }
}
