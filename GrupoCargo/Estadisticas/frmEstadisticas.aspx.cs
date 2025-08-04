using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace GrupoCargo.Estadisticas
{
    public partial class frmEstadisticas : System.Web.UI.Page
    {
       
        protected void Page_Load(object sender, EventArgs e)
        {

            //string ruta = ConfigurationSettings.AppSettings["url_estadisticas"];
            //string myScript = @"<script type='text/javascript'>
            //         function redirigir()
            //         {
            //           window.open('"+ruta+"', '_blank');"+
            //         "}"+
            //        "</script>";

            //Page.ClientScript.RegisterStartupScript(this.GetType(), "redirigir", myScript);

            //Page.ClientScript.RegisterStartupScript(this.GetType(), "llamarRedirigir", "redirigir();", addScriptTags: true);
            

        }
    }
}