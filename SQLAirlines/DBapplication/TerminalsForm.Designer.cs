namespace DBapplication
{
    partial class TerminalsForm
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
            this.dgvTerminals = new System.Windows.Forms.DataGridView();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.numCapacity = new System.Windows.Forms.NumericUpDown();
            this.lblRate = new System.Windows.Forms.Label();
            this.numRate = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSaveRate = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTerminals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).BeginInit();
            this.grpAdd.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTerminals
            // 
            this.dgvTerminals.AllowUserToAddRows = false;
            this.dgvTerminals.AllowUserToDeleteRows = false;
            this.dgvTerminals.AllowUserToResizeRows = false;
            this.dgvTerminals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTerminals.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvTerminals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTerminals.MultiSelect = false;
            this.dgvTerminals.ReadOnly = true;
            this.dgvTerminals.RowHeadersVisible = false;
            this.dgvTerminals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTerminals.Location = new System.Drawing.Point(12, 12);
            this.dgvTerminals.Name = "dgvTerminals";
            this.dgvTerminals.Size = new System.Drawing.Size(736, 300);
            this.dgvTerminals.TabIndex = 1;
            // 
            // grpAdd
            // 
            this.grpAdd.Controls.Add(this.lblName);
            this.grpAdd.Controls.Add(this.txtName);
            this.grpAdd.Controls.Add(this.lblCapacity);
            this.grpAdd.Controls.Add(this.numCapacity);
            this.grpAdd.Controls.Add(this.lblRate);
            this.grpAdd.Controls.Add(this.numRate);
            this.grpAdd.Controls.Add(this.btnAdd);
            this.grpAdd.Controls.Add(this.btnSaveRate);
            this.grpAdd.Controls.Add(this.lblHint);
            this.grpAdd.Location = new System.Drawing.Point(12, 322);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(736, 226);
            this.grpAdd.TabIndex = 2;
            this.grpAdd.Text = "Add a terminal, or select one to change its parking rate";
            this.grpAdd.TabStop = false;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(16, 36);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Terminal name";
            // 
            // txtName
            // 
            this.txtName.MaxLength = 50;
            this.txtName.Location = new System.Drawing.Point(170, 33);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 27);
            this.txtName.TabIndex = 2;
            // 
            // lblCapacity
            // 
            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Location = new System.Drawing.Point(16, 72);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.TabIndex = 3;
            this.lblCapacity.Text = "Capacity";
            // 
            // numCapacity
            // 
            this.numCapacity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numCapacity.Value = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numCapacity.Location = new System.Drawing.Point(170, 70);
            this.numCapacity.Name = "numCapacity";
            this.numCapacity.Size = new System.Drawing.Size(150, 27);
            this.numCapacity.TabIndex = 4;
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(16, 108);
            this.lblRate.Name = "lblRate";
            this.lblRate.TabIndex = 5;
            this.lblRate.Text = "Parking rate / hour";
            // 
            // numRate
            // 
            this.numRate.DecimalPlaces = 2;
            this.numRate.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numRate.Location = new System.Drawing.Point(170, 106);
            this.numRate.Name = "numRate";
            this.numRate.Size = new System.Drawing.Size(150, 27);
            this.numRate.TabIndex = 6;
            // 
            // btnAdd
            // 
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Location = new System.Drawing.Point(170, 150);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(170, 38);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add terminal";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSaveRate
            // 
            this.btnSaveRate.UseVisualStyleBackColor = true;
            this.btnSaveRate.Location = new System.Drawing.Point(350, 150);
            this.btnSaveRate.Name = "btnSaveRate";
            this.btnSaveRate.Size = new System.Drawing.Size(230, 38);
            this.btnSaveRate.TabIndex = 8;
            this.btnSaveRate.Text = "Save rate of selected";
            this.btnSaveRate.Click += new System.EventHandler(this.btnSaveRate_Click);
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(16, 198);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 9;
            this.lblHint.Text = "A new rate applies to parking tickets closed from now on.";
            // 
            // TerminalsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.Controls.Add(this.grpAdd);
            this.Controls.Add(this.dgvTerminals);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "TerminalsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Terminals and parking rates";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TerminalsForm_FormClosing);
            this.Load += new System.EventHandler(this.TerminalsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTerminals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).EndInit();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTerminals;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.NumericUpDown numCapacity;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.NumericUpDown numRate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSaveRate;
        private System.Windows.Forms.Label lblHint;
    }
}
