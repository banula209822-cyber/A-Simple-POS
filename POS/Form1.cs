using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace POS
{
    public partial class Form1 : Form
    {// Database එක තියෙන තැන (මෙතනදී අපේ project folder එකේම "pos.db" කියලා file එකක් හැදෙයි)
        string connString = "Data Source=pos.db;Version=3;";
        public Form1()
        {
            InitializeComponent();
        }

        // Method ekata UDA meka thiyenna oni
        double grandTotal = 0;

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // TryParse පාවිච්චි කරන්නේ App එක Crash නොවී තියාගන්න (Professional Way)
            if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
                !decimal.TryParse(txtQty.Text, out decimal qty))
            {
                MessageBox.Show("කරුණාකර නිවැරදි මිල සහ ප්‍රමාණය ඇතුළත් කරන්න.");
                return;
            }

            string unit = cmbUnit.Text;
            decimal total = 0;

            // Grams Logic එක - හරියටම ගණන් හැදෙන්න
            if (unit == "Grams")
            {
                total = (price / 1000) * qty;
            }
            else
            {
                total = price * qty;
            }

            // මෙතන අන්තිමට unit (Grams) දාන්න එපා. total එක විතරක් දාන්න.
            dataGridView1.Rows.Add(txtItemName.Text, price.ToString("N2"), qty, total.ToString("N2"));

            // Net Total එක Update කිරීම
            CalculateNetTotal();

            // Textbox Clear කිරීම
            txtItemName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            txtItemName.Focus();
        }
        // මේක btnAdd_Click එකෙන් එළියේ තියෙන්න ඕනේ
        private void CalculateNetTotal()
        {
            decimal netTotal = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // 3 වෙනි Column එකේ තියෙන Total එක එකතු කරනවා
                if (row.Cells[3].Value != null)
                {
                    netTotal += Convert.ToDecimal(row.Cells[3].Value);
                }
            }
            // "N2" දැම්මම රුපියල් දශම දෙකකට ලස්සනට පේනවා (උදා: 1,250.00)
            lblTotal.Text = "Total: Rs. " + netTotal.ToString("N2");
        }


        private void lblGrandTotal_Click(object sender, EventArgs e)
        {
            // Form1 class eka athule, uda me variable eka danna
            double grandTotal = 0;


            {
                try
                {
                    string name = txtItemName.Text;
                    double price = double.Parse(txtPrice.Text);
                    int qty = int.Parse(txtQty.Text);

                    double total = price * qty;

                    // Grid ekata add kirima
                    dataGridView1.Rows.Add(name, price, qty, total);

                    // Grand Total eka update kirima
                    grandTotal += total;
                    lblTotal.Text = "Total: Rs. " + grandTotal.ToString("N2"); // N2 demmama decimal 2k enawa

                    // Textboxes clear kirima
                    txtItemName.Clear();
                    txtPrice.Clear();
                    txtQty.Clear();
                    txtItemName.Focus(); // Ayeth mulata cursor eka genath thiyanawa
                }
                catch (Exception ex)
                {
                    MessageBox.Show("P!");
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connString))
                {
                    conn.Open();
                    // Products table එක නැත්නම් හදන්න කියලා මෙතනින් කියනවා
                    string query = @"CREATE TABLE IF NOT EXISTS Products (
                                ID INTEGER PRIMARY KEY AUTOINCREMENT, 
                                ItemName TEXT, 
                                Price REAL, 
                                Unit TEXT)";
                    SQLiteCommand cmd = new SQLiteCommand(query, conn);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Table Error: " + ex.Message);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            {
                SalesHistoryForm historyWindow = new SalesHistoryForm();
                // ShowDialog() dammoth history eka wahanakan cashier ta billing karanna ba. 
                // Eka professional apps wala paththakin thiyaganna puluwan wenna Show() use karanawa.
                historyWindow.Show();
            }
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                SalesHistoryForm historyWindow = new SalesHistoryForm();
                // ShowDialog() dammoth history eka wahanakan cashier ta billing karanna ba. 
                // Eka professional apps wala paththakin thiyaganna puluwan wenna Show() use karanawa.
                historyWindow.Show();
            }
        }

        private void txtItemName_KeyDown(object sender, KeyEventArgs e)
        {
           
            {
                if (e.KeyCode == Keys.Enter)
                {
                    txtPrice.Focus(); // Enter ebuwama Price box ekata yanawa
                    e.SuppressKeyPress = true; // Enter eke "Beep" sadde nathi karanna
                }
            }
        }

        private void txtPrice_KeyDown(object sender, KeyEventArgs e)
        {
            
            {
                if (e.KeyCode == Keys.Enter)
                {
                    txtQty.Focus(); // Price ebuwama Qty box ekata yanawa
                    e.SuppressKeyPress = true;
                }
            }
        }

        private void txtQty_KeyDown(object sender, KeyEventArgs e)
        {
             
            {
                if (e.KeyCode == Keys.Enter)
                {
                    // Add Button eke name eka "btnAdd" nam:
                    btnAdd.PerformClick();
                    e.SuppressKeyPress = true;
                }
            }
        }

        private void txtItemName_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtItemName.Text)) return;

            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();
                // Price එකයි Unit එකයි දෙකම ගන්නවා
                string query = "SELECT Price, Unit FROM Products WHERE ItemName = @name";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", txtItemName.Text);

                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtPrice.Text = reader["Price"].ToString();
                        cmbUnit.Text = reader["Unit"].ToString(); // Unit එකත් auto වැටෙනවා
                    }
                }
            }
        }

        private void cmbUnit_Click(object sender, EventArgs e)
        {

        }

        private void btnGoToProducts_Click(object sender, EventArgs e)
        {

            {
                ProductForm pForm = new ProductForm();
                pForm.Show();
                this.Hide(); // Billing form එක තාවකාලිකව වහනවා
            }
        }
    }
}
