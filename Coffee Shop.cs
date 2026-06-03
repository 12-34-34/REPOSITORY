using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Coffe_Shop_MS
{
    public partial class PayCom : Form
    {
        readonly SqlConnection Con = new SqlConnection(
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\uswab\OneDrive\Documents\Coffee Ms.mdf;Integrated Security=True;Connect Timeout=30");

        public PayCom()

        {
            InitializeComponent();
            DisplayCoffee();
        }

        private void DisplayCoffee()
        {
            try
            {
                Con.Open();

                string Query = "SELECT * FROM [Table]";
                SqlDataAdapter sda = new SqlDataAdapter(Query, Con);

                DataSet ds = new DataSet();
                sda.Fill(ds);

                dataGridView1.DataSource = ds.Tables[0];

                Con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                if (Con.State == ConnectionState.Open)
                {
                    Con.Close();
                }
            }
        }

        private void Coffee_shop_Load(object sender, EventArgs e)
        {

        }

        int id = 0;

        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (CoffeeCom.SelectedIndex == -1 ||
                TypeCom.SelectedIndex == -1 ||
                QuanCom.SelectedIndex == -1 ||
                PayTxt.Text == "")
            {
                MessageBox.Show("Missing information");
            }
            else
            {
                try
                {
                    Con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO [Table](CoffeeName,Type,Quantity,Payment) VALUES(@CN,@CT,@CQ,@P)",
                        Con);

                    cmd.Parameters.AddWithValue("@CN", CoffeeCom.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@CT", TypeCom.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@CQ", QuanCom.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@P", PayTxt.Text);

                    cmd.ExecuteNonQuery();

                    Con.Close();

                    MessageBox.Show("Data Entered Successfully");
                    DisplayCoffee();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                    if (Con.State == ConnectionState.Open)
                    {
                        Con.Close();
                    }
                }
            }
        }
        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Select a record first");
                return;
            }

            try
            {
                Con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM [Table] WHERE Id=@ID", Con);

                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();

                Con.Close();

                MessageBox.Show("Record Deleted");

                DisplayCoffee();

                id = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (Con.State == ConnectionState.Open)
                    Con.Close();
            }
        }
        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Select a record first");
                return;
            }

            try
            {
                Con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE [Table] SET CoffeeName=@CN, Type=@CT, Quantity=@CQ, Payment=@P WHERE Id=@ID",
                    Con);

                cmd.Parameters.AddWithValue("@CN", CoffeeCom.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@CT", TypeCom.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@CQ", QuanCom.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@P", PayTxt.Text);
                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();

                Con.Close();

                MessageBox.Show("Data Updated Successfully");
                DisplayCoffee();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (Con.State == ConnectionState.Open)
                {
                    Con.Close();
                }
            }
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            CoffeeCom.SelectedIndex = -1;
            TypeCom.SelectedIndex = -1;
            QuanCom.SelectedIndex = -1;
            PayTxt.Text = "";
            id = 0;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

                CoffeeCom.SelectedItem =
                    dataGridView1.CurrentRow.Cells["CoffeeName"].Value.ToString();

                TypeCom.SelectedItem =
                    dataGridView1.CurrentRow.Cells["Type"].Value.ToString();

                QuanCom.SelectedItem =
                    dataGridView1.CurrentRow.Cells["Quantity"].Value.ToString();

                PayTxt.Text =
                    dataGridView1.CurrentRow.Cells["Payment"].Value.ToString();
            }
        }

        private void Cross_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Select a record first");
                return;
            }

            try
            {
                Con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM [Table] WHERE Id=@ID", Con);

                cmd.Parameters.AddWithValue("@ID", id);

                cmd.ExecuteNonQuery();

                Con.Close();

                MessageBox.Show("Record Deleted");

                DisplayCoffee();

                id = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (Con.State == ConnectionState.Open)
                    Con.Close();
            }
        }
    }
    }
