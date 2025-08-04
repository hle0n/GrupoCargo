using System;
using System.Web.UI.WebControls;
using Telerik.Reporting;
//using ReportLibraryULS;
using Microsoft.Reporting.WebForms;
using Telerik.ReportViewer.Html5.WebForms;
using System.Data;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;

namespace GrupoCargo.Reportes
{
    public partial class ReportGen : System.Web.UI.Page
    {
        GeneralDAO GenDAO = new GeneralDAO();
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

                empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));
                DataSet DS = new DataSet();

                DS = GenDAO.ConsultQuery("SELECT NombreBaseD FROM EMPRESA WHERE NOMBRE = '" + empresa + "'", "ULS");
                if (DS.Tables[0].Rows.Count > 0)
                {

                    string nombase = DS.Tables[0].Rows[0]["NombreBaseD"].ToString().Trim();
                   // nombase = nombase + ".dbo.";

                    //reportViewer1.PersistSession = true;

                    //reportViewer1.ServiceUrl = "~/api/reports/";
                    // reportViewer1.TemplateUrl = "~/api/reports/resources/templates/telerikReportViewerTemplate.html";


                    //reportViewer1.ServiceUrl = "~/resources/templates/telerikReportViewerTemplate-html";
                    //reportViewer1.ReportSource.TypeName = "Telerik.Reporting.Examples.CSharp.ListBoundReport, CSharp.ReportLibrary";

                    //RptFileCab rpt = new RptFileCab();
                    //rpt.ReportParameters["CODIGO"].Value = "12IM038174";
                    string Nreport = Convert.ToString(Request.QueryString["NReport"].Replace("'", ""));

                    if (Nreport.Substring(0, 1) != "_")
                    {                   

                        var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                        reportSource.IdentifierType = IdentifierType.TypeReportSource;
                        string identifier;
                        
                        switch (Nreport)
                        {
                            case "rptRepDctoContable":
                                identifier = typeof(ReportesCargo.ModContab.Rep_DctoContable).AssemblyQualifiedName;
                                break;
                            default:
                                identifier = "ReportesCargo." + Nreport + ", ReportesCargo";
                                break;                            
                        }

                        reportSource.Identifier = identifier;
                        foreach (string n in Request.QueryString)
                        {
                            if (n != "NReport")
                            {
                                string valparam = Convert.ToString(Request.QueryString[n].Replace("'", ""));
                                reportSource.Parameters.Add(n, valparam);
                            }
                        }
                        //reportSource.Parameters.Add("empresa", nombase);
                        reportSource.Parameters.Add("Usuario", persona.usuario.Trim());

                        reportViewer1.ReportSource = reportSource;
                        reportViewer1.DataBind();
                        reportViewer1.Visible = true;

                    }
                    else
                    {

                        ReportViewer2.Width = Unit.Percentage(100);
                        ReportViewer2.Height = Unit.Percentage(100);
                        ReportViewer2.ProcessingMode = ProcessingMode.Remote;
                        IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("edgarleon", "El..0928", "famcargo");
                        ReportViewer2.ServerReport.ReportServerCredentials = irsc;
                        //Microsoft.Reporting.WebForms.ReportParameter p = new Microsoft.Reporting.WebForms.ReportParameter("Tercero", "72272639");
                        //this.reportViewer1.ServerReport.SetParameters(new ReportParameter[] { p });                 
                        ReportViewer2.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                        ReportViewer2.ServerReport.ReportPath = "/Uls Reportes/" + Nreport.Substring(1, Nreport.Length - 1);
                        //ReportViewer2.ServerReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter[] { p });
                        ReportViewer2.Visible = true;
                        ReportViewer2.ServerReport.Refresh();
                    }
                }
            }
        }
    }
}