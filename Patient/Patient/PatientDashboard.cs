using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Patient
{
    public partial class PatientDashboard : Form
    {
        private int patientID;
        private SqlConnection connection;

        public PatientDashboard(int loggedInPatientID)
        {
            InitializeComponent();
            patientID = loggedInPatientID;
            connection = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=Hospital;Integrated Security=True;TrustServerCertificate=True");

            LoadPatientProfile();
            LoadAppointments();
            LoadHistory();
            LoadDoctors();
            LoadReminders();
        }

        // ===== PROFILE =====
        private void LoadPatientProfile()
        {
            string query = "SELECT * FROM Patient WHERE PatientID=@pid";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@pid", patientID);

            connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                lblName.Text = "Name: " + reader["PatientName"];
                lblAge.Text = "Age: " + reader["PatientAge"];
                lblGender.Text = "Gender: " + reader["Gender"];
                lblBloodGroup.Text = "Blood Group: " + reader["BloodGroup"];
                lblContact.Text = "Contact: " + reader["PatientContact"];
                lblAddress.Text = "Address: " + reader["PatientAddress"];
                lblDiagnosis.Text = "Diagnosis: " + reader["Diagnosis"];
            }
            connection.Close();
        }

        // ===== APPOINTMENTS =====
        private void LoadAppointments()
        {
            string query = @"SELECT a.AppointmentDate, a.AppointmentSlot, a.AppointmentStatus, d.DoctorName 
                             FROM Appointment a
                             JOIN Doctor d ON a.DoctorID = d.DoctorID
                             WHERE a.PatientID=@pid ORDER BY a.AppointmentDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, connection);
            da.SelectCommand.Parameters.AddWithValue("@pid", patientID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvAppointments.DataSource = dt;
        }

        private void dgvAppointments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];

            string doctorName = row.Cells["DoctorName"].Value.ToString();
            DateTime apptDate = Convert.ToDateTime(row.Cells["AppointmentDate"].Value);
            string slot = row.Cells["AppointmentSlot"].Value.ToString();
            string status = row.Cells["AppointmentStatus"].Value.ToString();

            string dept = "", qual = "";
            string query = "SELECT Department, Qualification FROM Doctor WHERE DoctorName=@name";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@name", doctorName);

            connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                dept = reader["Department"].ToString();
                qual = reader["Qualification"].ToString();
            }
            connection.Close();

            string info = $"Doctor: Dr. {doctorName}\nDepartment: {dept}\nQualification: {qual}\nDate: {apptDate.ToShortDateString()}\nSlot: {slot}\nStatus: {status}";
            MessageBox.Show(info, "Appointment Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancelAppt_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appointment to cancel.");
                return;
            }

            DataGridViewRow row = dgvAppointments.SelectedRows[0];
            DateTime apptDate = Convert.ToDateTime(row.Cells["AppointmentDate"].Value);
            string status = row.Cells["AppointmentStatus"].Value.ToString();

            if (status == "Cancelled")
            {
                MessageBox.Show("This appointment is already cancelled.");
                return;
            }
            if (apptDate.Date < DateTime.Today)
            {
                MessageBox.Show("You cannot cancel past appointments.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to cancel this appointment?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                int doctorID = GetDoctorIdByName(row.Cells["DoctorName"].Value.ToString());
                string slot = row.Cells["AppointmentSlot"].Value.ToString();

                string query = @"UPDATE Appointment SET AppointmentStatus='Cancelled' 
                                 WHERE PatientID=@pid AND DoctorID=@did AND AppointmentDate=@date AND AppointmentSlot=@slot";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@pid", patientID);
                cmd.Parameters.AddWithValue("@did", doctorID);
                cmd.Parameters.AddWithValue("@date", apptDate);
                cmd.Parameters.AddWithValue("@slot", slot);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Appointment cancelled successfully!");
                LoadAppointments();
                LoadAvailableSlots();
                LoadReminders();
            }
        }

        private int GetDoctorIdByName(string doctorName)
        {
            string query = "SELECT DoctorID FROM Doctor WHERE DoctorName=@name";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@name", doctorName);

            connection.Open();
            object result = cmd.ExecuteScalar();
            connection.Close();
            return result != null ? Convert.ToInt32(result) : -1;
        }

        // ===== HISTORY =====
        private void LoadHistory()
        {
            string query = @"SELECT m.Date, m.Diagnosis, d.DoctorName
                             FROM MedicalRecords m
                             JOIN Doctor d ON m.DoctorID = d.DoctorID
                             WHERE m.PatientID=@pid ORDER BY m.Date DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, connection);
            da.SelectCommand.Parameters.AddWithValue("@pid", patientID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvHistory.DataSource = dt;
        }

        // ===== DOCTORS & BOOKING =====
        private void LoadDoctors()
        {
            string query = "SELECT DoctorID, DoctorName, Department, Qualification, AvailableSlot FROM Doctor";
            SqlDataAdapter da = new SqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbDoctors.DataSource = dt;
            cmbDoctors.DisplayMember = "DoctorName";
            cmbDoctors.ValueMember = "DoctorID";
        }

        private void cmbDoctors_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDoctors.SelectedItem is DataRowView row)
            {
                lblDoctorDept.Text = "Department: " + row["Department"];
                lblDoctorQual.Text = "Qualification: " + row["Qualification"];
            }
            LoadAvailableSlots();
        }

        private void dtpAppointment_ValueChanged(object sender, EventArgs e)
        {
            LoadAvailableSlots();
        }

        private void LoadAvailableSlots()
        {
            if (cmbDoctors.SelectedValue == null) return;

            string query = "SELECT AvailableSlot FROM Doctor WHERE DoctorID=@did";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@did", cmbDoctors.SelectedValue);

            connection.Open();
            object slotData = cmd.ExecuteScalar();
            connection.Close();

            if (slotData != null)
            {
                string[] allSlots = slotData.ToString().Split(',');
                DataTable dt = new DataTable();
                dt.Columns.Add("Slot");

                foreach (string slot in allSlots)
                {
                    if (!IsSlotBooked((int)cmbDoctors.SelectedValue, dtpAppointment.Value.Date, slot.Trim()))
                        dt.Rows.Add(slot.Trim());
                }

                cmbSlots.DataSource = dt;
                cmbSlots.DisplayMember = "Slot";
            }
        }

        private bool IsSlotBooked(int doctorID, DateTime date, string slot)
        {
            string query = @"SELECT COUNT(*) FROM Appointment WHERE DoctorID=@did AND AppointmentDate=@date AND AppointmentSlot=@slot AND AppointmentStatus <> 'Cancelled'";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@did", doctorID);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.Parameters.AddWithValue("@slot", slot);

            connection.Open();
            int count = (int)cmd.ExecuteScalar();
            connection.Close();
            return count > 0;
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (cmbDoctors.SelectedValue == null || cmbSlots.SelectedValue == null)
            {
                MessageBox.Show("Please select a doctor and a slot.");
                return;
            }

            string query = @"INSERT INTO Appointment (PatientID, DoctorID, PatientContact, AppointmentDate, AppointmentSlot, AppointmentStatus)
                             VALUES (@pid, @did, @contact, @date, @slot, 'Pending')";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@pid", patientID);
            cmd.Parameters.AddWithValue("@did", cmbDoctors.SelectedValue);
            cmd.Parameters.AddWithValue("@contact", lblContact.Text.Replace("Contact: ", ""));
            cmd.Parameters.AddWithValue("@date", dtpAppointment.Value);
            cmd.Parameters.AddWithValue("@slot", cmbSlots.Text);

            connection.Open();
            cmd.ExecuteNonQuery();
            connection.Close();

            MessageBox.Show("Appointment booked successfully!");
            LoadAppointments();
            LoadAvailableSlots();
            LoadReminders();
        }

        // ===== REMINDERS =====
        private void LoadReminders()
        {
            string query = @"SELECT TOP 3 a.AppointmentDate, a.AppointmentSlot, d.DoctorName 
                             FROM Appointment a
                             JOIN Doctor d ON a.DoctorID = d.DoctorID
                             WHERE a.PatientID=@pid AND a.AppointmentDate >= CAST(GETDATE() AS DATE)
                             ORDER BY a.AppointmentDate ASC";

            SqlDataAdapter da = new SqlDataAdapter(query, connection);
            da.SelectCommand.Parameters.AddWithValue("@pid", patientID);
            DataTable dt = new DataTable();
            da.Fill(dt);

            lstReminders.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                DateTime apptDate = Convert.ToDateTime(row["AppointmentDate"]);
                string item = $"{apptDate.ToShortDateString()} | {row["AppointmentSlot"]} | Dr. {row["DoctorName"]}";

                if (apptDate.Date == DateTime.Today)
                    lstReminders.Items.Add("🟥 " + item); // today
                else if (apptDate.Date == DateTime.Today.AddDays(1))
                    lstReminders.Items.Add("🟧 " + item); // tomorrow
                else
                    lstReminders.Items.Add("🟩 " + item); // later
            }
        }

        // ===== LOGOUT =====
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
           // LoginForm login = new LoginForm();
           // login.Show();
        }
    }
}
