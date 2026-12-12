namespace DBapplication
{
    partial class GatesForm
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
            this.dgvGates = new System.Windows.Forms.DataGridView();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblHall = new System.Windows.Forms.Label();
            this.cmbHall = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGates)).BeginInit();
            this.grpAdd.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvGates
            // 
            this.dgvGates.AllowUserToAddRows = false;
            this.dgvGates.AllowUserToDeleteRows = false;
            this.dgvGates.AllowUserToResizeRows = false;
            this.dgvGates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGates.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvGates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGates.MultiSelect = false;
            this.dgvGates.ReadOnly = true;
            this.dgvGates.RowHeadersVisible = false;
            this.dgvGates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGates.Location = new System.Drawing.Point(12, 12);
            this.dgvGates.Name = "dgvGates";
            this.dgvGates.Size = new System.Drawing.Size(736, 300);
            this.dgvGates.TabIndex = 1;
            // 
            // grpAdd
            // 
            this.grpAdd.Controls.Add(this.lblCode);
            this.grpAdd.Controls.Add(this.txtCode);
            this.grpAdd.Controls.Add(this.lblHall);
            this.grpAdd.Controls.Add(this.cmbHall);
            this.grpAdd.Controls.Add(this.btnAdd);
            this.grpAdd.Controls.Add(this.lblHint);
            this.grpAdd.Location = new System.Drawing.Point(12, 322);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(736, 166);
            this.grpAdd.TabIndex = 2;
            this.grpAdd.Text = "Add a gate";
            this.grpAdd.TabStop = false;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(16, 36);
            this.lblCode.Name = "lblCode";
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "Gate code";
            // 
            // txtCode
            // 
            this.txtCode.MaxLength = 10;
            this.txtCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCode.Location = new System.Drawing.Point(140, 33);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(140, 27);
            this.txtCode.TabIndex = 2;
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
            this.cmbHall.Location = new System.Drawing.Point(140, 69);
            this.cmbHall.Name = "cmbHall";
            this.cmbHall.Size = new System.Drawing.Size(400, 28);
            this.cmbHall.TabIndex = 4;
            // 
            // btnAdd
            // 
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Location = new System.Drawing.Point(140, 110);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(170, 36);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Add gate";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(330, 119);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 6;
            this.lblHint.Text = "Only Departure and Mixed halls are listed. Gate status is set by Flight Operations.";
            // 
            // GatesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 500);
            this.Controls.Add(this.grpAdd);
            this.Controls.Add(this.dgvGates);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "GatesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gates";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GatesForm_FormClosing);
            this.Load += new System.EventHandler(this.GatesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGates)).EndInit();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvGates;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblHall;
        private System.Windows.Forms.ComboBox cmbHall;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblHint;
    }
}
