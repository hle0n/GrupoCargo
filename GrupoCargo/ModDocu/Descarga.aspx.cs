using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GrupoCargo.ModDocu
{
    public partial class Descarga : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        
            Response.ClearContent();
            Response.Clear();
         
            Response.ContentType = "application/xls";// ext[1].ToString().Trim(); //+ ext[1].ToString().Trim();
            Response.AppendHeader("content-disposition", "attachment; filename=" + "COMERCIAL Visitas comerciales semanal (3).xls");
            string file = Server.MapPath("~/DATOSDSV/FILEKeyLog/26/COMERCIAL Visitas comerciales semanal (3).xls");
            Response.WriteFile(file);
            HttpContext.Current.ApplicationInstance.CompleteRequest();
           
        }
    }
}