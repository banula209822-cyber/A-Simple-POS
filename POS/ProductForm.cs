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
            string name = txtItemName.Text;
            string priceStr = txtPrice.Text;
            string unit = cmbUnit.Text;

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connString))
                {
                    conn.Open();
                    string query = "INSERT INTO Products (ItemName, Price, Unit) VALUES (@name, @price, @unit)";
                    SQLiteCommand cmd = new SQLiteCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@price", double.Parse(priceStr));
                    cmd.Parameters.AddWithValue("@unit", unit);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show(name + " saved successfully!");
                }
                LoadProducts(); // අලුත් එක Save වුණ ගමන් Grid එක refresh වෙනවා

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        } // <--- බටන් එකේ ඉවරය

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
                dataGridView1.DataSource = dt; // Grid එකට දත්ත ටික දානවා
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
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
    }
}