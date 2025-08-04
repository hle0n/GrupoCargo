using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;

namespace GrupoCargo.Reportes.ModDocu
{
    public partial class frm_Rep_BL : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            {

                ReportViewer1.ProcessingMode = ProcessingMode.Remote;
                IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("edgarleon", "El..0928", "famcargo");
                ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                ReportViewer1.ServerReport.Refresh();
                ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Reporte_BL";

                ReportViewer1.ServerReport.Refresh();
            }
        }

        protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RadioButtonList1.SelectedValue == "Con Formato")
            {

                ReportViewer1.Width = 1000;
                ReportViewer1.Height = 600;
                ReportViewer1.ProcessingMode = ProcessingMode.Remote;
                IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("edgarleon", "El..0928", "famcargo");
                ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                ReportViewer1.ServerReport.Refresh();
                ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Reporte_BL_Formato";

                ReportViewer1.ServerReport.Refresh();
            }
            else
            {
                ReportViewer1.Width = 1000;
                ReportViewer1.Height = 600;
                ReportViewer1.ProcessingMode = ProcessingMode.Remote;
                IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("edgarleon", "El..0928", "famcargo");
                ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                ReportViewer1.ServerReport.Refresh();
                ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Reporte_BL";

                ReportViewer1.ServerReport.Refresh();
            }
        }
    }
}