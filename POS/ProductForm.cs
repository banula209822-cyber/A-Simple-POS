using System;
using System.Data;
using System.Data.SQLite; // මේක අනිවාර්යයි
using System.Windows.Forms;

namespace POS
{
    public partial class ProductForm : Form
    {
        // 1. මේ ලයින් එක මෙතන තියෙන්නම ඕනේ
        string connString = "Data Source=pos.db;Version=3;";

        public ProductForm()
        {
            InitializeComponent();
        }

        private void btnSaveProduct_Click(object sender, EventArgs e)
        {
            // 1. Textboxes වල තියෙන දත්ත ලබාගැනීම
            string name = txtItemName.Text;
            string priceStr = txtPrice.Text;
            string unit = cmbUnit.Text;

            // 2. හිස්ද කියලා චෙක් කිරීම (Validation)
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(priceStr))
            {
                MessageBox.Show("කරුණාකර නම සහ මිල ඇතුළත් කරන්න!");
                return;
            }

            try
            {
                // 3. Database එකට සම්බන්ධ වීම
                using (SQLiteConnection conn = new SQLiteConnection(connString))
                {
                    conn.Open();
                    // ඔයාගේ Database Table එකේ තියෙන විදිහටම (ItemName, Price, Unit)
                    string query = "INSERT INTO Products (ItemName, Price, Unit) VALUES (@name, @price, @unit)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@price", double.Parse(priceStr)); // මිල Number එකක් විදිහට දානවා
                        cmd.Parameters.AddWithValue("@unit", unit);

                        cmd.ExecuteNonQuery(); // ඩේටා සේව් කරනවා
                        MessageBox.Show(name + " සාර්ථකව ඇතුළත් කළා!");
                    }
                }

                // 4. සේව් වුණාට පස්සේ Grid එක refresh කරනවා
                LoadProducts();

                // 5. Input ටික clear කරනවා
                txtItemName.Clear();
                txtPrice.Clear();
                cmbUnit.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                // මොකක් හරි වැරැද්දක් වුණොත් මැසේජ් එකක් දෙනවා
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // 2. මෙන්න මෙතන තමයි අලුත් Method එක තියෙන්න ඕනේ
        private void LoadProducts()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string query = "SELECT * FROM Products";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // මේක තමයි වැදගත්ම පේළිය
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
            {
                // 1. අපි දාපු Delete බටන් එකමද එබුවේ කියලා බලනවා
                if (e.ColumnIndex == dataGridView1.Columns["btnDeleteCol"].Index && e.RowIndex >= 0)
                {
                    // 2. අදාළ පේළියේ ID එක සහ නම ගන්නවා
                    // (මතක ඇතුව මෙතන "ID" සහ "ItemName" කියන තැනට ඔයාගේ Grid එකේ Column Names දෙන්න)
                    string id = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                    string itemName = dataGridView1.Rows[e.RowIndex].Cells["ItemName"].Value.ToString();

                    // 3. Confirm message එකක් අහනවා
                    var result = MessageBox.Show(itemName + " ඉවත් කරන්නද?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            using (SQLiteConnection conn = new SQLiteConnection(connString))
                            {
                                conn.Open();
                                string query = "DELETE FROM Products WHERE ID = @id";
                                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                                {
                                    cmd.Parameters.AddWithValue("@id", id);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            MessageBox.Show("සාර්ථකව ඉවත් කළා!");
                            LoadProducts(); // ලිස්ට් එක Refresh කරනවා
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

            {
                Form1 billingForm = new Form1();
                billingForm.Show();
                this.Close(); // Product form එක සම්පූර්ණයෙන්ම වහනවා
            }
        }

        private void cmbUnit_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
          
            {
                LoadProducts(); // Form එක open වෙද්දීම කලින් දත්ත ටික මෙතනින් පෙන්නනවා
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            
            {
                // Textboxes ඔක්කොම හිස් කරනවා
                txtItemName.Clear();
                txtPrice.Clear();

                // ComboBox එක මුල් තත්වයට පත් කරනවා
                cmbUnit.SelectedIndex = -1;

                // Cursor එක ආයෙත් මුල්ම කොටුවට (Item Name) ගෙනියනවා
                txtItemName.Focus();
            }
        }
    }
}