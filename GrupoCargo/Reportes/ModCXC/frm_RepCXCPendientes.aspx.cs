using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.ReportViewer.Html5.WebForms;


namespace GrupoCargo.ModCXC
{
    public partial class frm_RepCXCPendientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            { 
                var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                reportSource.IdentifierType = IdentifierType.TypeReportSource;
                //reportSource.Identifier = typeof(RptCntrFaVia).AssemblyQualifiedName;Estas 3 lineas de comentarios con las de pasarle los parametros al reporte y la siguiente pues es ya la del source que ya los coloca como lo necesite
                //reportSource.Parameters.Add("LINEA", LINEA);
                //reportSource.Parameters.Add("VIAJE", VIAJE);
                //ReportViewer.ReportSource = reportSource;

                ReportViewer1.Width = 1000;
                ReportViewer1.Height = 600;
                ReportViewer1.ProcessingMode = ProcessingMode.Remote;
                IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("edgarleon", "El..0928", "famcargo");
                ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Consulta_CXC_Pendiente";

                ReportViewer1.ServerReport.Refresh();
            }

        }

    }


}