using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GrupoCargo.ModDocu
{
    public partial class FrmDrivePoderCli : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            String LINK = "https://agpagencia-my.sharepoint.com/:f:/p/it/EqJi6s-dJK1LiqoUXsfHBfQBFcOrtX2wWQw5uslnh5t2OQ?e=pikkmn";
            //string myScript = @"<script type='text/javascript'>
            //         function ShowExisting1()
            //         {
            //           window.radopen(""" + LINK + @""", 'RadWindow1', 1300, 930); 
            //         }
            //      </script>";
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "ShowExisting1", myScript);


          
            Response.Write("<script>window.open('" + LINK + "', '_blank'); </script>");
        }
    }
}