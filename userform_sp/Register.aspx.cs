using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace userform_sp
{
    public partial class Register : System.Web.UI.Page
    {
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Please fill all fields before saving!";
                return;
                //Response.Write("<script>alert('Please fill all fields!');</script>");
                //return;
            }

            using (SqlConnection con = new SqlConnection("data source=LAPTOP-CB85HTKQ\\SQLEXPRESS;initial catalog=userdb;integrated security=True"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_insertuser", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                SqlParameter p1=new SqlParameter("@Name",System.Data.SqlDbType.NVarChar,20);
                p1.Value=txtName.Text;
                cmd.Parameters.Add(p1);

                SqlParameter p2 = new SqlParameter("@Phone", System.Data.SqlDbType.NVarChar, 15);
                p2.Value=txtPhone.Text;
                cmd.Parameters.Add(p2);


                SqlParameter p3 = new SqlParameter("@Email", System.Data.SqlDbType.NVarChar, 50);
                p3.Value=txtEmail.Text;
                cmd.Parameters.Add(p3);

                cmd.ExecuteNonQuery();
                con.Close();



                lblMsg.Text = "Record inserted successfully!";



            }
        }
    }
}