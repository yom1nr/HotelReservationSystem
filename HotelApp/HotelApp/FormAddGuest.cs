using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HotelApp
{
    public partial class FormAddGuest : Form
    {
        private readonly string? _editGuestId;

        // ── Add mode ──
        public FormAddGuest() { _editGuestId = null; InitializeComponent(); this.Text = "เพิ่มลูกค้าใหม่"; }

        // ── Edit mode ──
        public FormAddGuest(string guestId)
        {
            _editGuestId = guestId;
            InitializeComponent();
            this.Text = "แก้ไขข้อมูลลูกค้า";
            btnSave.Text = "💾 บันทึกการแก้ไข";
            LoadExistingData(guestId);
        }

        private void LoadExistingData(string id)
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM guest WHERE GuestID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    txtFirstName.Text = r["FirstName"].ToString();
                    txtLastName.Text = r["LastName"].ToString();
                    txtPhone.Text = r["Phone"].ToString();
                    txtEmail.Text = r["Email"].ToString();
                    chkPDPA.Checked = Convert.ToInt32(r["ConsentAccepted"]) == 1;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void FormAddGuest_Load(object sender, EventArgs e) { }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstName.Text) || string.IsNullOrEmpty(txtLastName.Text))
            { MessageBox.Show("กรุณากรอกชื่อและนามสกุลด้วยครับ", "แจ้งเตือน"); return; }

            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                MySqlCommand cmd;

                if (_editGuestId == null)
                {
                    // INSERT
                    string guestID = "G" + DateTime.Now.ToString("ffffff");
                    cmd = new MySqlCommand("INSERT INTO guest (GuestID, FirstName, LastName, Phone, Email, ConsentAccepted) VALUES (@id, @fn, @ln, @phone, @email, @pdpa)", conn);
                    cmd.Parameters.AddWithValue("@id", guestID);
                }
                else
                {
                    // UPDATE
                    cmd = new MySqlCommand("UPDATE guest SET FirstName=@fn, LastName=@ln, Phone=@phone, Email=@email, ConsentAccepted=@pdpa WHERE GuestID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", _editGuestId);
                }

                cmd.Parameters.AddWithValue("@fn", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@ln", txtLastName.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@pdpa", chkPDPA.Checked ? 1 : 0);
                cmd.ExecuteNonQuery();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}
