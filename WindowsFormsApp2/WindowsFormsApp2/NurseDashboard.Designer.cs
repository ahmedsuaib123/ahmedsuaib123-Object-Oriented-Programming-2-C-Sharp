namespace Hospital_Managment_Sytem
{
    partial class NurseDashboard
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
            this.NurseProfileBTN = new System.Windows.Forms.Button();
            this.PatientsListBTN = new System.Windows.Forms.Button();
            this.DutyScheduleBTN = new System.Windows.Forms.Button();
            this.DepartmentInfoBTN = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.ExitNurseDashboardBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // NurseProfileBTN
            // 
            this.NurseProfileBTN.Location = new System.Drawing.Point(666, 27);
            this.NurseProfileBTN.Name = "NurseProfileBTN";
            this.NurseProfileBTN.Size = new System.Drawing.Size(109, 39);
            this.NurseProfileBTN.TabIndex = 0;
            this.NurseProfileBTN.Text = "Myprofile";
            this.NurseProfileBTN.UseVisualStyleBackColor = true;
            this.NurseProfileBTN.Click += new System.EventHandler(this.NurseProfileBTN_Click);
            // 
            // PatientsListBTN
            // 
            this.PatientsListBTN.Location = new System.Drawing.Point(73, 100);
            this.PatientsListBTN.Name = "PatientsListBTN";
            this.PatientsListBTN.Size = new System.Drawing.Size(160, 23);
            this.PatientsListBTN.TabIndex = 1;
            this.PatientsListBTN.Text = "View Patients";
            this.PatientsListBTN.UseVisualStyleBackColor = true;
            // 
            // DutyScheduleBTN
            // 
            this.DutyScheduleBTN.Location = new System.Drawing.Point(73, 203);
            this.DutyScheduleBTN.Name = "DutyScheduleBTN";
            this.DutyScheduleBTN.Size = new System.Drawing.Size(160, 23);
            this.DutyScheduleBTN.TabIndex = 2;
            this.DutyScheduleBTN.Text = "Duty Schedule";
            this.DutyScheduleBTN.UseVisualStyleBackColor = true;
            // 
            // DepartmentInfoBTN
            // 
            this.DepartmentInfoBTN.Location = new System.Drawing.Point(73, 316);
            this.DepartmentInfoBTN.Name = "DepartmentInfoBTN";
            this.DepartmentInfoBTN.Size = new System.Drawing.Size(160, 23);
            this.DepartmentInfoBTN.TabIndex = 3;
            this.DepartmentInfoBTN.Text = "Department Info";
            this.DepartmentInfoBTN.UseVisualStyleBackColor = true;
            this.DepartmentInfoBTN.Click += new System.EventHandler(this.DepartmentInfoBTN_Click);
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(418, 159);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(299, 180);
            this.listBox1.TabIndex = 5;
            // 
            // ExitNurseDashboardBTN
            // 
            this.ExitNurseDashboardBTN.Location = new System.Drawing.Point(637, 405);
            this.ExitNurseDashboardBTN.Name = "ExitNurseDashboardBTN";
            this.ExitNurseDashboardBTN.Size = new System.Drawing.Size(75, 23);
            this.ExitNurseDashboardBTN.TabIndex = 6;
            this.ExitNurseDashboardBTN.Text = "Exit";
            this.ExitNurseDashboardBTN.UseVisualStyleBackColor = true;
            // 
            // NurseDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ExitNurseDashboardBTN);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.DepartmentInfoBTN);
            this.Controls.Add(this.DutyScheduleBTN);
            this.Controls.Add(this.PatientsListBTN);
            this.Controls.Add(this.NurseProfileBTN);
            this.Name = "NurseDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nurse dashboard";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button NurseProfileBTN;
        private System.Windows.Forms.Button PatientsListBTN;
        private System.Windows.Forms.Button DutyScheduleBTN;
        private System.Windows.Forms.Button DepartmentInfoBTN;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button ExitNurseDashboardBTN;
    }
}

