using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using System.Configuration;
using DocumentFormat.OpenXml.Office2013.PowerPoint.Roaming;
using Fam.Entidades;

namespace GrupoCargo.ModLogi
{
    public partial class frmConsultaCntrs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            //string lafecha = Rdfechaproceso.SelectedDate.Value.Year.ToString() + "/" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
            //var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
            //reportSource.IdentifierType = IdentifierType.TypeReportSource;
            //reportSource.Identifier = "ReportesCargo.ModBanco.Rep_ProgPagos" + ", ReportesCargo";
            //reportSource.Parameters.Add("Bancogi", WCBanco);
            //reportSource.Parameters.Add("lna", "");
            //reportSource.Parameters.Add("Fecha", lafecha);
            //reportSource.Parameters.Add("empresa", empresa);

            //ReportViewer1.ReportSource = reportSource;
            //ReportViewer1.DataBind();
            //ReportViewer1.Visible = true;
           string rsFamCloud =  ConfigurationManager.AppSettings["rsFamCloud"];
            ReportViewer1.Width = 1200;
            ReportViewer1.Height = 800;
            ReportViewer1.ProcessingMode = ProcessingMode.Remote;
            IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("sqlreports", "Famteam..2020..", "famcloudx.famcargo.com");
            ReportViewer1.ServerReport.ReportServerCredentials = irsc;
            ReportViewer1.ServerReport.ReportServerUrl = new Uri(rsFamCloud + "/ReportServer2019/");
            ReportViewer1.ServerReport.ReportPath = "/reports2019/report/Lch_Agencia/Cntr Movimiento Key";     
            ReportViewer1.ServerReport.Refresh();

        }
    }
}