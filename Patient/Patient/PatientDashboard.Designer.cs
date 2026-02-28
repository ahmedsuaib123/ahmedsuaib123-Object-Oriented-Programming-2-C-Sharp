namespace Patient
{
    partial class PatientDashboard
    {
        private System.ComponentModel.IContainer components = null;

        // Tabs
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabProfile;
        private System.Windows.Forms.TabPage tabAppointments;
        private System.Windows.Forms.TabPage tabBook;
        private System.Windows.Forms.TabPage tabHistory;

        // Profile tab controls
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblBloodGroup;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblDiagnosis;
        private System.Windows.Forms.Label lblReminders;
        private System.Windows.Forms.ListBox lstReminders;
        private System.Windows.Forms.Button btnLogout;

        // Appointments tab controls
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Button btnCancelAppt;

        // Book appointment tab controls
        private System.Windows.Forms.ComboBox cmbDoctors;
        private System.Windows.Forms.ComboBox cmbSlots;
        private System.Windows.Forms.DateTimePicker dtpAppointment;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Label lblDoctorDept;
        private System.Windows.Forms.Label lblDoctorQual;

        // History tab controls
        private System.Windows.Forms.DataGridView dgvHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.tabAppointments = new System.Windows.Forms.TabPage();
            this.tabBook = new System.Windows.Forms.TabPage();
            this.tabHistory = new System.Windows.Forms.TabPage();

            // Profile tab controls
            this.lblName = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblBloodGroup = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblDiagnosis = new System.Windows.Forms.Label();
            this.lblReminders = new System.Windows.Forms.Label();
            this.lstReminders = new System.Windows.Forms.ListBox();
            this.btnLogout = new System.Windows.Forms.Button();

            // Appointments tab controls
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.btnCancelAppt = new System.Windows.Forms.Button();

            // Book appointment tab controls
            this.cmbDoctors = new System.Windows.Forms.ComboBox();
            this.cmbSlots = new System.Windows.Forms.ComboBox();
            this.dtpAppointment = new System.Windows.Forms.DateTimePicker();
            this.btnBook = new System.Windows.Forms.Button();
            this.lblDoctorDept = new System.Windows.Forms.Label();
            this.lblDoctorQual = new System.Windows.Forms.Label();

            // History tab controls
            this.dgvHistory = new System.Windows.Forms.DataGridView();

            // ===== TabControl =====
            this.tabControl.Controls.Add(this.tabProfile);
            this.tabControl.Controls.Add(this.tabAppointments);
            this.tabControl.Controls.Add(this.tabBook);
            this.tabControl.Controls.Add(this.tabHistory);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;

            // ===== Profile Tab =====
            this.tabProfile.Text = "Profile";
            this.tabProfile.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblName, this.lblAge, this.lblGender, this.lblBloodGroup, this.lblContact,
                this.lblAddress, this.lblDiagnosis, this.lblReminders, this.lstReminders, this.btnLogout
            });

            this.lblName.Location = new System.Drawing.Point(30, 20);
            this.lblAge.Location = new System.Drawing.Point(30, 50);
            this.lblGender.Location = new System.Drawing.Point(30, 80);
            this.lblBloodGroup.Location = new System.Drawing.Point(30, 110);
            this.lblContact.Location = new System.Drawing.Point(30, 140);
            this.lblAddress.Location = new System.Drawing.Point(30, 170);
            this.lblDiagnosis.Location = new System.Drawing.Point(30, 200);

            this.lblReminders.Text = "Upcoming Appointments:";
            this.lblReminders.Location = new System.Drawing.Point(30, 240);
            this.lstReminders.Location = new System.Drawing.Point(30, 270);
            this.lstReminders.Size = new System.Drawing.Size(400, 100);

            this.btnLogout.Text = "Logout";
            this.btnLogout.Location = new System.Drawing.Point(600, 20);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // ===== Appointments Tab =====
            this.tabAppointments.Text = "Appointments";
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvAppointments.Height = 350;
            this.dgvAppointments.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellDoubleClick);

            this.btnCancelAppt.Text = "Cancel Appointment";
            this.btnCancelAppt.Location = new System.Drawing.Point(30, 360);
            this.btnCancelAppt.Click += new System.EventHandler(this.btnCancelAppt_Click);

            this.tabAppointments.Controls.Add(this.dgvAppointments);
            this.tabAppointments.Controls.Add(this.btnCancelAppt);

            // ===== Book Appointment Tab =====
            this.tabBook.Text = "Book Appointment";
            this.tabBook.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.cmbDoctors, this.dtpAppointment, this.cmbSlots, this.btnBook, this.lblDoctorDept, this.lblDoctorQual
            });

            this.cmbDoctors.Location = new System.Drawing.Point(30, 30);
            this.cmbDoctors.SelectedIndexChanged += new System.EventHandler(this.cmbDoctors_SelectedIndexChanged);

            this.dtpAppointment.Location = new System.Drawing.Point(30, 70);
            this.dtpAppointment.ValueChanged += new System.EventHandler(this.dtpAppointment_ValueChanged);

            this.cmbSlots.Location = new System.Drawing.Point(30, 110);

            this.lblDoctorDept.Location = new System.Drawing.Point(250, 30);
            this.lblDoctorQual.Location = new System.Drawing.Point(250, 60);

            this.btnBook.Text = "Book";
            this.btnBook.Location = new System.Drawing.Point(30, 150);
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);

            // ===== History Tab =====
            this.tabHistory.Text = "History";
            this.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabHistory.Controls.Add(this.dgvHistory);

            // ===== Form =====
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.tabControl);
            this.Text = "Patient Dashboard";
        }
    }
}
