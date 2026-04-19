using System;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Drawing;
using System.Data;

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
            // අලුත් Grid එකට (dgvBill) තමයි දත්ත ඇඩ් කරන්නේ
            // Error එක ආපු තැන මෙන්න මෙහෙම හදන්න:
            // dgvBill කියන්නේ ඔයා අලුතෙන් දාපු Grid එකේ (Name) එක.
            dgvBill.Rows.Add(txtItemName.Text, price.ToString("N2"), qty, total.ToString("N2"));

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

            // මෙතන අනිවාර්යයෙන්ම dgvBill (අලුත් Grid එක) වෙන්න ඕනේ
            foreach (DataGridViewRow row in dgvBill.Rows)
            {
                // Total එක තියෙන Column එක (ඔයාගේ අලුත් Grid එකේ 3 වෙනි Column එක නම්)
                if (row.Cells[3].Value != null && row.Cells[3].Value.ToString() != "")
                {
                    try
                    {
                        netTotal += Convert.ToDecimal(row.Cells[3].Value);
                    }
                    catch { /* ගාණක් නෙවෙයි නම් Skip කරනවා */ }
                }
            }

            // Label එකට Total එක දානවා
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

        private void btnClearBill_Click(object sender, EventArgs e)
        {
            // 1. බිල් එක තියෙන අලුත් Grid එක (dgvBill) මකනවා
            // මේක DataSource එකක් නැති නිසා ලස්සනට Clear වෙනවා
            dgvBill.Rows.Clear();

            // 2. සර්ච් රිසල්ට් තියෙන Grid එක (dataGridView1) හිස් කරනවා
            // මේක ඩේටාබේස් එකට බැඳිලා තියෙන නිසා මෙහෙමයි කරන්නේ:
            dataGridView1.DataSource = null;

            // 3. ටෝටල් එක බිංදුව කරනවා
            lblTotal.Text = "Total: Rs. 0.00";

            // 4. ටෙක්ස්ට් බොක්ස් ටික හිස් කරනවා
            txtItemName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            txtSearch.Clear();

            // 5. කරර් එක සර්ච් එකට අරන් යනවා
            txtSearch.Focus();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
           
            {
                // 1. Grid එකේ බඩු තියෙනවද බලනවා
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("බිල්පත හිස්!");
                    return;
                }

                try
                {
                    // 2. Database එකට Save කරන කෑල්ල (අත්‍යවශ්‍යයි)
                    using (SQLiteConnection conn = new SQLiteConnection("Data Source=pos.db;Version=3;"))
                    {
                        conn.Open();
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (row.IsNewRow) continue;
                            string query = "INSERT INTO Sales (ItemName, Price, Quantity, Total, SaleDate) VALUES (@name, @price, @qty, @total, datetime('now'))";
                            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@name", row.Cells[0].Value);
                                cmd.Parameters.AddWithValue("@price", row.Cells[1].Value);
                                cmd.Parameters.AddWithValue("@qty", row.Cells[2].Value);
                                cmd.Parameters.AddWithValue("@total", row.Cells[3].Value);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // 3. මෙන්න බිල් එක පෙන්වන පේළිය
                    printPreviewDialog1.Document = printDocument1;
                    printPreviewDialog1.ShowDialog();

                    // 4. බිල් එක ගැහුවට පස්සේ Screen එක Clear කරනවා
                    dataGridView1.Rows.Clear();
                    lblTotal.Text = "0.00";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // මේකෙන් ප්‍රින්ට් කරන ඒරියා එක බිල් එකට ගැලපෙන්න කොට කරනවා
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("Custom", 300, 700);
            {
                Graphics graphics = e.Graphics;
                Font font = new Font("Courier New", 10); // බිල් වලට ගැලපෙන Font එක
                float fontHeight = font.GetHeight();
                
                int startX = 20;
                int startY = 20;
                int offset = 40;

                // 1. කඩේ නම (Header)
                graphics.DrawString("--- MY AWESOME SHOP ---", new Font("Courier New", 14, FontStyle.Bold), Brushes.Black, startX, startY);
                graphics.DrawString("No 123, Highlevel Road, Colombo", font, Brushes.Black, startX, startY + 20);
                graphics.DrawString("Date: " + DateTime.Now.ToString(), font, Brushes.Black, startX, startY + 40);
                graphics.DrawString("----------------------------------", font, Brushes.Black, startX, startY + 60);

                offset = offset + 50;

                // 2. Grid එකේ තියෙන බඩු ටික (Items)
                graphics.DrawString("Item          Qty    Price    Total", new Font("Courier New", 10, FontStyle.Bold), Brushes.Black, startX, startY + offset);
                offset = offset + 20;

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    string name = row.Cells[0].Value.ToString();
                    string qty = row.Cells[2].Value.ToString();
                    string price = row.Cells[1].Value.ToString();
                    string total = row.Cells[3].Value.ToString();

                    string line = string.Format("{0,-13} {1,-6} {2,-8} {3,-8}", name, qty, price, total);
                    graphics.DrawString(line, font, Brushes.Black, startX, startY + offset);
                    offset = offset + (int)fontHeight + 5;
                }

                // 3. මුළු මුදල (Footer)
                offset = offset + 20;
                graphics.DrawString("----------------------------------", font, Brushes.Black, startX, startY + offset);
                graphics.DrawString("GRAND TOTAL: " + lblTotal.Text, new Font("Courier New", 12, FontStyle.Bold), Brushes.Black, startX, startY + offset + 20);
                graphics.DrawString("--- THANK YOU! COME AGAIN ---", font, Brushes.Black, startX, startY + offset + 50);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // header එක click කරොත් එන error එක නවත්තන්න index එක 0 ට වඩා වැඩිද බලනවා
            if (e.RowIndex >= 0)
            {
                // dataGridView1 එකේ (Search results) තෝරගත්ත row එක ගන්නවා
                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];

                // TextBox වලට දත්ත ටික දානවා (DB එකේ column names පාවිච්චි කරන්න)
                txtItemName.Text = row.Cells["ItemName"].Value?.ToString() ?? "";
                // "Price" වෙනුවට column index එක (2) පාවිච්චි කරලා බලන්න
                txtPrice.Text = row.Cells[2].Value?.ToString() ?? "0";

                // කරර් එක කෙලින්ම Quantity එකට අරන් යනවා
                txtQty.Focus();
                txtQty.SelectAll();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            
            {
                try
                {
                    using (SQLiteConnection conn = new SQLiteConnection("Data Source=pos.db;Version=3;"))
                    {
                        conn.Open();
                        // Item කියන Column එකේ ඔයා ටයිප් කරන අකුරු තියෙන ඒවා හොයනවා
                        string query = "SELECT * FROM Products WHERE ItemName LIKE @search";
                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                        adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // මේක වැදගත්: ඔයාගේ Grid එකේ නම dataGridView1 නම් ඒකට මේ දත්ත ටික දානවා
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    // මොකක් හරි වැරදුණොත් මෙතනින් බලාගන්න පුළුවන්
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvBill_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            {
                if (e.RowIndex >= 0)
                {
                    // බිල් එකේ තියෙන පේළියක් double click කරොත් ඒක අයින් වෙනවා
                    dgvBill.Rows.RemoveAt(e.RowIndex);

                    // අයින් කරාට පස්සේ Total එක ආයේ ගණන් හදන්න (ඔයා ගාව CalculateNetTotal වගේ function එකක් ඇති)
                    CalculateNetTotal();
                }
            }
        }
    }
            }
        
