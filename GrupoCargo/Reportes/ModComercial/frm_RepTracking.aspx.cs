using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using GrupoCargo.GenaralDao;
using System.Configuration;

namespace GrupoCargo.Reportes.ModComercial
{
    public partial class frm_RepTracking : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (IsPostBack == false)
            {
                //ReportViewer1.Width = 1000;
                //ReportViewer1.Height = 600;
                ReportViewer1.ProcessingMode = ProcessingMode.Remote;
                string usuario = ConfigurationManager.AppSettings["reportUser"];
                string pass = ConfigurationManager.AppSettings["reportPass"];
                string dominio = ConfigurationManager.AppSettings["reportDominio"];
                IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials(usuario, pass, dominio);
                ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                ReportViewer1.ServerReport.ReportPath = "/"+empresa+" Reportes/Filtra_Tracking";
                ReportViewer1.ServerReport.Refresh();
            }
        }
    }
}