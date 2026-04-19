using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;


namespace POS
{
    public partial class SalesHistoryForm : Form
    {
        // Database eka thiyena thana
        string connString = "Data Source=pos.db;Version=3;";

        public SalesHistoryForm()
        {
            InitializeComponent();
        }




        private void SalesHistoryForm_Load(object sender, EventArgs e)
        {

            LoadData(); // මෙන්න මෙතනටයි මේක එන්න ඕනේ
        }
                private void LoadData()
                {
                    using (SQLiteConnection conn = new SQLiteConnection(connString))
                    {
                        try
                        {
                            conn.Open();
                    string query = "SELECT * FROM Sales ORDER BY SaleDate DESC";
                    SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvHistory.DataSource = dt;
                    double grandTotal = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        grandTotal += Convert.ToDouble(row["Total"]);
                    }
                    lblGrandTotal.Text = "Total Sales: Rs. " + grandTotal.ToString("N2");
                }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }

        private void button1_Click(object sender, EventArgs e)
        {
           
            {
                this.Close(); // Me window eka vitharak wahala danawa
            }
        }

        private void dgvHistory_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
        }


