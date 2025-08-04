using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using System.Data;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using Telerik.Web.UI;
using Telerik.Reporting;
using Telerik.Web.UI.PersistenceFramework;
using System.Collections;
using ReportParameter = Microsoft.Reporting.WebForms.ReportParameter;


//using System.Security.Cryptography.X509Certificates;
//using System.Net.Security;

namespace GrupoCargo.Reportes
{
    public partial class frmListReportes : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        string empresa = "";
        string idpadre = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            //System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object sendel, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            idpadre = Convert.ToString(Request.QueryString["idpadre"].Replace("'", ""));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            Ssl.EnableTrustedHosts();
        }


        public static class Ssl { private static readonly string[] TrustedHosts = new[] { "https://famnet.famcargo.com/" }; public static void EnableTrustedHosts() { System.Net.ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => { if (errors == System.Net.Security.SslPolicyErrors.None) { return true; } var request = sender as System.Net.HttpWebRequest; if (request != null) { return TrustedHosts.Contains(request.RequestUri.Host); } return false; }; } }

        protected void CboConsultReport_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            
            DataSet DS = new DataSet();
            DS= genraldat.ConsultQuery("SELECT NombreBaseD FROM EMPRESA WHERE NOMBRE = '" + empresa + "'", "ULS");
            string bdEmpresa = DS.Tables[0].Rows[0]["NombreBaseD"].ToString().Trim();
            DS = genraldat.ConsultQuery("SELECT pathReportes FROM EMPRESA WHERE NOMBRE = '" + empresa + "'", "ULS");
            if (DS.Tables[0].Rows.Count > 0)
            {

                EmpresaDTO empres = (EmpresaDTO)Session["empresa"];
                string pathInicial = "/" + DS.Tables[0].Rows[0]["pathReportes"] + "/";
                string Nreport = e.Value.Replace(CboConsultReport.SelectedValue.Substring(0, 3), "");
                int tiporeport = int.Parse(CboConsultReport.SelectedValue.Substring(0, 3).Replace("(", "").Replace(")", ""));
                string rutafamnet = ConfigurationManager.AppSettings["reportServer"];
                string usuario = ConfigurationManager.AppSettings["reportUser"];
                string pass = ConfigurationManager.AppSettings["reportPass"];
                string dominio = ConfigurationManager.AppSettings["reportDominio"];

                if (tiporeport == 0)
                {
                    pathInicial = "/reportes_net/";
                    ReportViewer2.ProcessingMode = ProcessingMode.Remote;                    
                    IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials(usuario, pass, dominio);
                    ReportViewer2.ServerReport.ReportServerCredentials = irsc;
                    ReportViewer2.ServerReport.ReportServerUrl = new Uri(rutafamnet);
                    ReportViewer2.ServerReport.Refresh();
                    List<ReportParameter> paramList = new List<ReportParameter>();
                    paramList.Add(new ReportParameter("empresa", bdEmpresa, false));
                    ReportViewer2.ServerReport.ReportPath = pathInicial + Nreport;//";//.Substring(1,Nreport.Length-1); 
                    ReportViewer2.ServerReport.SetParameters(paramList);
                    ReportViewer2.Visible = true;
                    ReportViewer2.ServerReport.Refresh();
                    divButton.Visible = true;

                }
                else if (tiporeport == 1)
                {
                    //FAMcloudSQL(SQL Server 13.0.1742.0 - FAMcloudSQL\sqladmin)
                    ReportViewer2.ProcessingMode = ProcessingMode.Remote;

                    //if (empresa == "KEY" || empresa == "KNN")

                    //{
                    //    IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials(usuario, pass, dominio);
                    //    ServerReport serverReport = ReportViewer2.ServerReport;
                    //    ReportViewer2.ServerReport.ReportServerCredentials = irsc;
                    //    serverReport.ReportServerUrl = new Uri(rutafamnet);
                    //    //serverReport.ReportPath = "/Key_Agencia/" + Nreport.Trim();
                    //    serverReport.Refresh();
                    //    serverReport.ReportPath = "/" + empresa + "_Agencia/" + Nreport.Trim();

                    //}
                    //else
                    //{
                    //    IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials(usuario, pass, dominio);
                    //    ReportViewer2.ServerReport.ReportServerCredentials = irsc;
                    //    ReportViewer2.ServerReport.ReportServerUrl = new Uri(rutafamnet);
                    //    ReportViewer2.ServerReport.Refresh();
                    //    ReportViewer2.ServerReport.ReportPath = "/" + empresa + "Reportes/" + Nreport;//";//.Substring(1,Nreport.Length-1);                                                                                                   //ReportViewer2.ServerReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter[] { p });
                    //}

                    // http://famnet.famcargo.com/reports/report/Key_Agencia/Actividades_Key_Fecha

                    IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials(usuario, pass, dominio);
                    ReportViewer2.ServerReport.ReportServerCredentials = irsc;
                    ReportViewer2.ServerReport.ReportServerUrl = new Uri(rutafamnet);
                    ReportViewer2.ServerReport.Refresh();
                    ReportViewer2.ServerReport.ReportPath = pathInicial + Nreport;//";//.Substring(1,Nreport.Length-1); 

                    ReportViewer2.Visible = true;
                    ReportViewer2.ServerReport.Refresh();
                    divButton.Visible = true;

                }
                else if (tiporeport == 2)
                {
                    Response.Redirect(Nreport);
                    Response.End();
                }
                else if (tiporeport == 3)
                {
                    string file = Server.MapPath("~/" + Nreport);
                    System.IO.FileInfo toDownload = new System.IO.FileInfo(file);
                    Response.BufferOutput = true;
                    Response.ClearContent();
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + toDownload.Name);
                    Response.AddHeader("Content-Length", toDownload.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.TransmitFile(file);
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    Response.End();

                }
            }
           
        }

        protected void CboConsultReport_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            DataSet DS = new DataSet();
            int numeroReportes=0,i=0;
            string empresaReporte="";            
            if (empresa == "KEY" || empresa == "KNN")
            {        
                empresaReporte = empresa + "_agencia";
            }           
            else
            {
                empresaReporte = empresa;
            }            
            if (empresa == "KEY")
            {
                UsuarioDTO persona = (UsuarioDTO)Session["persona"];
                IList<RolDTO> roles = persona.roles;
                string rol2 = roles[0].idRol.ToString(), cadenaConsulta = "";
                IList<ListaReportesDTO> reportes = genraldat.ListarReportes(empresaReporte);
                numeroReportes = reportes.Count();
                string[] nombreReporte = new string[numeroReportes];
                foreach (ListaReportesDTO reporte in reportes)
                {
                    string cadena = "";
                    if (String.IsNullOrEmpty(reporte.Opcion_Role))
                    {
                        cadena = "99";
                    }
                    else
                    {
                        cadena = reporte.Opcion_Role.ToString();
                    }
                    IList<Rol2DTO> roles2 = genraldat.ConsultarRoles(cadena, empresaReporte);
                    foreach (Rol2DTO role in roles2)
                    {
                        if (rol2 == role.name || role.name == "99" || rol2 == "1")
                        {
                            nombreReporte[i] = reporte.Titulo.ToString();
                            break;
                        }
                        else
                        {
                            nombreReporte[i] = "";
                        }
                    }
                    i++;
                }
                for (int j = 0; j < nombreReporte.Length; j++)
                {
                    if (j == 0 && nombreReporte[j] != "")
                    {
                        cadenaConsulta = nombreReporte[j];
                    }
                    else if (nombreReporte[j] != "" && cadenaConsulta == "")
                    {
                        cadenaConsulta = nombreReporte[j];
                    }
                    else if (nombreReporte[j] != "")
                    {
                        cadenaConsulta = cadenaConsulta + "','" + nombreReporte[j];
                    }

                }
                if (idpadre != "1")
                {
                    DS = genraldat.ConsultGen("Tbl_ListaReportes", "Titulo,'('+convert (varchar(1),Tipo_Reporte)+')' + Reporte as Reporte", "Titulo LIKE '%" + e.Text + "%' AND Activo=1 AND IdOpcionPadre=" + idpadre + " and Titulo in ('" + cadenaConsulta + "') order by Titulo ", empresa);
                }
                else
                {
                    DS = genraldat.ConsultGen("Tbl_ListaReportes", "Titulo,'('+convert (varchar(1),Tipo_Reporte)+')' + Reporte as Reporte", "Titulo LIKE '%" + e.Text + "%' AND Activo=1 " + " and Titulo in ('" + cadenaConsulta + "') order by Titulo ", empresa);
                }
            }
            else
            {
                if (idpadre != "1")
                {
                    DS = genraldat.ConsultGen("Tbl_ListaReportes", "Titulo,'('+convert (varchar(1),Tipo_Reporte)+')' + Reporte as Reporte", "Titulo LIKE '%" + e.Text + "%' AND Activo=1 AND IdOpcionPadre=" + idpadre + " order by Titulo ", empresa);
                }
                else
                {
                    DS = genraldat.ConsultGen("Tbl_ListaReportes", "Titulo,'('+convert (varchar(1),Tipo_Reporte)+')' + Reporte as Reporte", "Titulo LIKE '%" + e.Text + "%' AND Activo=1 order by Titulo ", empresa);
                }

            }
                   
            CboConsultReport.DataSource = DS;
            CboConsultReport.DataTextField = "Titulo";
            CboConsultReport.DataValueField = "Reporte";
            CboConsultReport.DataBind();
        }



        protected void ImbPdf_Click(object sender, ImageClickEventArgs e)
        {
            if (ReportViewer2.CurrentPage != 0)
            {
                string filename;
                filename = string.Format("{0}.{1}", CboConsultReport.Text, "pdf");
                Warning[] warn = null;
                String[] streamids = null;
                String mimeType = "application/pdf";
                String encoding = String.Empty;
                String extension = String.Empty;
                Byte[] byteViewer;
                byteViewer = ReportViewer2.ServerReport.Render("pdf", null, out mimeType, out encoding, out extension, out streamids, out warn);
                Response.Buffer = true;
                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=" + filename + ".pdf");
                Response.BinaryWrite(byteViewer);
                Response.Flush();
                Response.End();

            }
            else
            {
                string mensaje = "Primero Debe Cosultar Informacion para poder Exportar";
                RadNotificationMensajesgrd.Animation = NotificationAnimation.Slide;
                RadNotificationMensajesgrd.Title = "Validar datos";
                RadNotificationMensajesgrd.ContentIcon = "warning";
                RadNotificationMensajesgrd.Text = mensaje;
                RadNotificationMensajesgrd.Show(mensaje);
            }
        }

        protected void Imbexcel_Click(object sender, ImageClickEventArgs e)
        {
            if (ReportViewer2.CurrentPage != 0)
            {
                Warning[] warnings;
                string[] streamids;
                string mimeType;
                string encoding;
                string extension;
                string filename;

                byte[] bytes = ReportViewer2.ServerReport.Render(
                   "Excel", null, out mimeType, out encoding,
                    out extension,
                   out streamids, out warnings);

                filename = string.Format("{0}.{1}", CboConsultReport.Text, "xls");
                Response.ClearHeaders();
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment;filename=" + filename);
                Response.ContentType = mimeType;
                Response.BinaryWrite(bytes);
                Response.Flush();
                Response.End();

            }
            else
            {
                string mensaje = "Primero Debe Cosultar Informacion para poder Exportar";
                RadNotificationMensajesgrd.Animation = NotificationAnimation.Slide;
                RadNotificationMensajesgrd.Title = "Validar datos";
                RadNotificationMensajesgrd.ContentIcon = "warning";
                RadNotificationMensajesgrd.Text = mensaje;
                RadNotificationMensajesgrd.Show(mensaje);
            }
        }
    }
}