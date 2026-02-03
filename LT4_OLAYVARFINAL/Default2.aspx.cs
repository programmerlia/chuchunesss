using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LT4_OLAYVARFINAL
{
    public partial class Contact : Page
    {
        string connString = ConfigurationManager.ConnectionStrings["MyAccessConn"].ConnectionString;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid2();
            }
        }



        private void BindGrid2()
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                string query = "SELECT * FROM inventory";
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    conn.Open();
                    gvInventory.DataSource = cmd.ExecuteReader();
                    gvInventory.DataBind();
                }
            }
        }

        protected void btn2Submit_Click(object sender, EventArgs e)
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                string query = "INSERT INTO inventory (ProductName, ProductDescription, Quantity) VALUES (?, ?, ?)";
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", txtprodname.Text);
                    cmd.Parameters.AddWithValue("@desc", txtproddesc.Text);
                    cmd.Parameters.AddWithValue("@qty", txtqtty.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            txtprodname.Text = "";
            txtproddesc.Text = "";
            txtqtty.Text = "";
            BindGrid2();
        }

        protected void gvInventory_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvInventory.EditIndex = e.NewEditIndex;
            BindGrid2();
        }

        protected void gvInventory_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvInventory.EditIndex = -1;
            BindGrid2();
        }

        protected void gvInventory_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int productId = Convert.ToInt32(gvInventory.DataKeys[e.RowIndex].Value);
            GridViewRow row = gvInventory.Rows[e.RowIndex];

            string name = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
            string desc = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
            string qty = ((TextBox)row.Cells[3].Controls[0]).Text.Trim();

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                string query = "UPDATE inventory SET ProductName = ?, ProductDescription = ?, Quantity = ? WHERE ProductID = ?";
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@desc", desc);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@id", productId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            gvInventory.EditIndex = -1;
            BindGrid2();
        }

        protected void gvInventory_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int productId = Convert.ToInt32(gvInventory.DataKeys[e.RowIndex].Value);

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                string query = "DELETE FROM inventory WHERE ProductID = ?";
                using (OleDbCommand cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", productId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            BindGrid2();
        }
    }
}