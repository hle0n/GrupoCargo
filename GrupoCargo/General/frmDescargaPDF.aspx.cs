using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralDatos;
using System.Text;
using System.IO;
using System.Configuration;

using System.Data.SqlClient;
using System.Data.SqlTypes;


namespace GrupoCargo.General
{
    public partial class frmDescargaPDF : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();
            DataSet ds = genraldat.ConsultGen("FACB_ELECTR", "PDF_FAC", "ULS");
            byte[] PRUEBA =  (byte[])ds.Tables[0].Rows[0]["PDF_FAC"];
            //Byte[] PDF = Encoding.ASCII.GetBytes(ds.Tables[0].Rows[0]["PDF_FAC"].ToString());
            Response.Buffer = true;
            Response.Charset = "";
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/pdf";
            //Response.AddHeader("content-disposition", "attachment;filename=" + "d");
            Response.BinaryWrite(PRUEBA);
            Response.End();
        }
    }
}



