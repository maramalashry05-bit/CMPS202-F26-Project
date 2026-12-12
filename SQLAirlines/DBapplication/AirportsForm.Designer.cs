namespace DBapplication
{
    partial class AirportsForm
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
            this.dgvAirports = new System.Windows.Forms.DataGridView();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblCountry = new System.Windows.Forms.Label();
            this.txtCountry = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAirports)).BeginInit();
            this.grpAdd.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAirports
            // 
            this.dgvAirports.AllowUserToAddRows = false;
            this.dgvAirports.AllowUserToDeleteRows = false;
            this.dgvAirports.AllowUserToResizeRows = false;
            this.dgvAirports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAirports.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvAirports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAirports.MultiSelect = false;
            this.dgvAirports.ReadOnly = true;
            this.dgvAirports.RowHeadersVisible = false;
            this.dgvAirports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAirports.Location = new System.Drawing.Point(12, 12);
            this.dgvAirports.Name = "dgvAirports";
            this.dgvAirports.Size = new System.Drawing.Size(736, 300);
            this.dgvAirports.TabIndex = 1;
            // 
            // grpAdd
            // 
            this.grpAdd.Controls.Add(this.lblCode);
            this.grpAdd.Controls.Add(this.txtCode);
            this.grpAdd.Controls.Add(this.lblName);
            this.grpAdd.Controls.Add(this.txtName);
            this.grpAdd.Controls.Add(this.lblCity);
            this.grpAdd.Controls.Add(this.txtCity);
            this.grpAdd.Controls.Add(this.lblCountry);
            this.grpAdd.Controls.Add(this.txtCountry);
            this.grpAdd.Controls.Add(this.btnAdd);
            this.grpAdd.Location = new System.Drawing.Point(12, 322);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(736, 226);
            this.grpAdd.TabIndex = 2;
            this.grpAdd.Text = "Add an airport (an origin or destination of flights)";
            this.grpAdd.TabStop = false;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(16, 36);
            this.lblCode.Name = "lblCode";
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "Code (3 letters)";
            // 
            // txtCode
            // 
            this.txtCode.MaxLength = 3;
            this.txtCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCode.Location = new System.Drawing.Point(160, 33);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(80, 27);
            this.txtCode.TabIndex = 2;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(16, 72);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Airport name";
            // 
            // txtName
            // 
            this.txtName.MaxLength = 100;
            this.txtName.Location = new System.Drawing.Point(160, 69);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(400, 27);
            this.txtName.TabIndex = 4;
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Location = new System.Drawing.Point(16, 108);
            this.lblCity.Name = "lblCity";
            this.lblCity.TabIndex = 5;
            this.lblCity.Text = "City";
            // 
            // txtCity
            // 
            this.txtCity.MaxLength = 60;
            this.txtCity.Location = new System.Drawing.Point(160, 105);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(260, 27);
            this.txtCity.TabIndex = 6;
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.Location = new System.Drawing.Point(16, 144);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.TabIndex = 7;
            this.lblCountry.Text = "Country";
            // 
            // txtCountry
            // 
            this.txtCountry.MaxLength = 60;
            this.txtCountry.Location = new System.Drawing.Point(160, 141);
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.Size = new System.Drawing.Size(260, 27);
            this.txtCountry.TabIndex = 8;
            // 
            // btnAdd
            // 
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Location = new System.Drawing.Point(160, 180);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(170, 36);
            this.btnAdd.TabIndex = 9;
            this.btnAdd.Text = "Add airport";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // AirportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.Controls.Add(this.grpAdd);
            this.Controls.Add(this.dgvAirports);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AirportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Airports";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AirportsForm_FormClosing);
            this.Load += new System.EventHandler(this.AirportsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAirports)).EndInit();
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAirports;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.TextBox txtCountry;
        private System.Windows.Forms.Button btnAdd;
    }
}
