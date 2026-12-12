namespace DBapplication
{
    partial class HallsForm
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
            this.dgvHalls = new System.Windows.Forms.DataGridView();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblTerminal = new System.Windows.Forms.Label();
            this.cmbTerminal = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHalls)).BeginInit();
            this.grpAdd.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvHalls
            // 
            this.dgvHalls.AllowUserToAddRows = false;
            this.dgvHalls.AllowUserToDeleteRows = false;
            this.dgvHalls.AllowUserToResizeRows = false;
            this.dgvHalls.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHalls.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvHalls.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHalls.MultiSelect = false;
            this.dgvHalls.ReadOnly = true;
            this.dgvHalls.RowHeadersVisible = false;
            this.dgvHalls.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHalls.Location = new System.Drawing.Point(12, 12);
            this.dgvHalls.Name = "dgvHalls";
            this.dgvHalls.Size = new System.Drawing.Size(736, 300);
            this.dgvHalls.TabIndex = 1;
            // 
            // grpAdd
            // 
            this.grpAdd.Controls.Add(this.lblName);
            this.grpAdd.Controls.Add(this.txtName);
            this.grpAdd.Controls.Add(this.lblType);
            this.grpAdd.Controls.Add(this.cmbType);
            this.grpAdd.Controls.Add(this.lblTerminal);
            this.grpAdd.Controls.Add(this.cmbTerminal);
            this.grpAdd.Controls.Add(this.btnAdd);
            this.grpAdd.Controls.Add(this.lblHint);
            this.grpAdd.Location = new System.Drawing.Point(12, 322);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(736, 186);
            this.grpAdd.TabIndex = 2;
            this.grpAdd.Text = "Add a hall";
            this.grpAdd.TabStop = false;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(16, 36);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Hall name";
            // 
            // txtName
            // 
            this.txtName.MaxLength = 50;
            this.txtName.Location = new System.Drawing.Point(140, 33);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(260, 27);
            this.txtName.TabIndex = 2;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(16, 72);
            this.lblType.Name = "lblType";
            this.lblType.TabIndex = 3;
            this.lblType.Text = "Hall type";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(140, 69);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(260, 28);
            this.cmbType.TabIndex = 4;
            // 
            // lblTerminal
            // 
            this.lblTerminal.AutoSize = true;
            this.lblTerminal.Location = new System.Drawing.Point(16, 108);
            this.lblTerminal.Name = "lblTerminal";
            this.lblTerminal.TabIndex = 5;
            this.lblTerminal.Text = "Terminal";
            // 
            // cmbTerminal
            // 
            this.cmbTerminal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTerminal.FormattingEnabled = true;
            this.cmbTerminal.Location = new System.Drawing.Point(140, 105);
            this.cmbTerminal.Name = "cmbTerminal";
            this.cmbTerminal.Size = new System.Drawing.Size(260, 28);
            this.cmbTerminal.TabIndex = 6;
            // 
            // btnAdd
            // 
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Location = new System.Drawing.Point(140, 142);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(170, 36);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add hall";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblHint
            // 
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(420, 36);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(300, 100);
            this.lblHint.TabIndex = 8;
            this.lblHint.Text = "Departure halls hold gates, Arrival halls hold baggage carousels, Mixed halls hold both.";
            // 
            // HallsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 520);
            this.Controls.Add(this.grpAdd);
            this.Controls.Add(this.dgvHalls);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "HallsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Halls";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.HallsForm_FormClosing);
            this.Load += new System.EventHandler(this.HallsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHalls)).EndInit();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvHalls;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblTerminal;
        private System.Windows.Forms.ComboBox cmbTerminal;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblHint;
    }
}
