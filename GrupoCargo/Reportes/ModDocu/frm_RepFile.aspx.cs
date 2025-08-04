using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;

namespace GrupoCargo.Reportes.ModDocu
{
    public partial class frm_RepFile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (IsPostBack == false)
            {

                //ReportParameter parametro = new ReportParameter();
                //parametro.Name = "FechaInicial";
                //parametro.Values.Add("01/01/2018");
                //parametro.Visible = false;

                ReportViewer1.ProcessingMode = ProcessingMode.Remote;
                IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("edgarleon", "El..0928", "famcargo");
                ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                ReportViewer1.ServerReport.ReportPath = "/Reportes Overseas/Listado_File_Overse";
                //ReportViewer1.ServerReport.SetParameters(parametro);
                ReportViewer1.ServerReport.Refresh();
            }
        }
    }
}