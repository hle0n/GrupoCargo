using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.ReportViewer.Html5.WebForms;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.Web.UI;

namespace GrupoCargo.Reportes.ModCXC
{
    public partial class frm_Reportes_CXC : System.Web.UI.Page
    {

        string empresa = "";
        GeneralDAO GenDAO = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            //ReportViewer2.Width = Unit.Percentage(100);
            //ReportViewer2.Height = 800;// Unit.Percentage(100);
            //ReportViewer2.ProcessingMode = ProcessingMode.Remote;
            //IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("edgarleon", "El..0928", "famcargo");
            //ReportViewer2.ServerReport.ReportServerCredentials = irsc;
            ////Microsoft.Reporting.WebForms.ReportParameter p = new Microsoft.Reporting.WebForms.ReportParameter("Tercero", "72272639");
            ////this.reportViewer1.ServerReport.SetParameters(new ReportParameter[] { p });                 
            //ReportViewer2.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
            //ReportViewer2.ServerReport.ReportPath = "/Uls Reportes/Consulta_Obligaciones";
            ////ReportViewer2.ServerReport.SetParameters(new Microsoft.Reporting.WebForms.ReportParameter[] { p });
            //ReportViewer2.ServerReport.Refresh();

            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            //panelcabezagen.Style.Add("background-color", val);
            BtnGenerar.Style.Add("background-color", val);

            if (RdteFechaInicial.SelectedDate != null)
            {
                RdteFechaInicial.SelectedDate = DateTime.Today;
                RdteFechaInicial.DataBind();
            }

            CargarPropiedades();


        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTercero, "TERCERO", "");
            UcGeneralControl.Cargarlista("LNA", "NOL", "LINEAMAR", cboLinea, "PAIS = 'CO'", true);
            UcGeneralControl.Cargarlista("COD_CUENTA", "COD_CUENTA", "CUENTAS", cboCtaInicial, "CUE_TERMIN='S' AND CUE_INTERF='4' AND CUE_ACTIVA='S'");
            UcGeneralControl.Cargarlista("COD_CUENTA", "COD_CUENTA", "CUENTAS", cboctaFinal, "CUE_TERMIN='S' AND CUE_INTERF='4' AND CUE_ACTIVA='S'");

        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            UcGeneralControl.CargarDatosSelect(e.Value, ((Telerik.Web.UI.RadComboBox)(sender)));
        }


        protected void BtnGenerar_Click(object sender, EventArgs e)
        {
            //carga poput de la pagina para cargar reporte            
            string QueryStringparam = "";
            string separam = "";
            string empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string qsempresa = "EMPRESA=" + empresa;
            if (Session["DatakeyCabeza"] != null)
            {
                QueryStringparam = Session["DatakeyCabeza"].ToString().Trim();
                QueryStringparam = QueryStringparam + "&" + qsempresa;
            }

            if (QueryStringparam == "")
            {

                QueryStringparam = "?" + qsempresa;
                separam = "&";
            }
            else
            {
                separam = "&";
            }

            string ruta = "";
            string wlinea = "";
            string nombase = "";

            DataSet DS = new DataSet();

            DS = GenDAO.ConsultQuery("SELECT NombreBaseD FROM EMPRESA WHERE NOMBRE = '" + empresa + "'", "ULS");
            if (DS.Tables[0].Rows.Count > 0)
            {
                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

                nombase = DS.Tables[0].Rows[0]["NombreBaseD"].ToString().Trim();

                if (cboLinea.SelectedValue != null)
                    wlinea = cboLinea.SelectedValue.Trim();

                //if (RdteFechaInicial.SelectedDate != null)
                //    wfecha = RdteFechaInicial.SelectedDate.Value.Year.ToString().Trim() + RdteFechaInicial.SelectedDate.Value.Month.ToString().Trim().PadLeft(2, '0') + RdteFechaInicial.SelectedDate.Value.Day.ToString().Trim().PadLeft(2, '0');

                Telerik.Reporting.SqlDataSource SqlDataS = new Telerik.Reporting.SqlDataSource();
                SqlDataS.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                SqlDataS.SelectCommandType = Telerik.Reporting.SqlDataSourceCommandType.StoredProcedure;


                if (RbOption.Items[0].Selected == true)     //  Imprimir Obligaciones por terceros
                {
                    if (cboTercero.SelectedValue != null && cboTercero.SelectedValue != "")
                    {

                        var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                        reportSource.IdentifierType = IdentifierType.TypeReportSource;
                        reportSource.Identifier = "ReportesCargo.ModCXC.Rp_ConsOblgXTercero" + ", ReportesCargo";
                        reportSource.Parameters.Add("Tercero", cboTercero.SelectedValue.Trim());
                        reportSource.Parameters.Add("empresa", empresa);

                        ReportViewer1.ReportSource = reportSource;
                        ReportViewer1.DataBind();
                        ReportViewer1.Visible = true;
                    }
                    else
                    {
                        RadNotificationMensajesgrd.Show("No hay criterios de busqueda selecionados");
                    }
                }

                if (RbOption.Items[1].Selected == true)     //  imprimir recibos
                {
                    if (cboCtaInicial.SelectedValue != null && cboCtaInicial.SelectedValue != "" && cboctaFinal.SelectedValue != null && cboctaFinal.SelectedValue != "")
                    {
                        string wtercero = "";
                        if (cboTercero.SelectedValue != null && cboTercero.SelectedValue != "")
                        {
                            wtercero = cboTercero.SelectedValue.Trim();
                        }


                        var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                        reportSource.IdentifierType = IdentifierType.TypeReportSource;
                        reportSource.Identifier = "ReportesCargo.ModCXC.Rp_CXCCtaLinea" + ", ReportesCargo";
                        reportSource.Parameters.Add("FechaCorte", RdteFechaInicial.SelectedDate.ToString());
                        reportSource.Parameters.Add("Tercero", wtercero);
                        reportSource.Parameters.Add("CuentaIni", cboCtaInicial.SelectedValue.Trim());
                        reportSource.Parameters.Add("CuentaFin", cboctaFinal.SelectedValue.Trim());
                        reportSource.Parameters.Add("empresa", empresa);

                        ReportViewer1.ReportSource = reportSource;
                        ReportViewer1.DataBind();
                        ReportViewer1.Visible = true;
                    }
                    else
                    {
                        RadNotificationMensajesgrd.Show("No hay criterios de busqueda selecionados");
                    }
                }

                if (RbOption.Items[2].Selected == true)     //  imprimir recibos
                {
                    string wtercero = "";
                    if (cboTercero.SelectedValue != null && cboTercero.SelectedValue != "")
                    {
                        wtercero = cboTercero.SelectedValue.Trim();
                    }

                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                    reportSource.Identifier = "ReportesCargo.ModCXC.Rp_CXCConcepALL" + ", ReportesCargo";
                    reportSource.Parameters.Add("Tercero", wtercero);
                    reportSource.Parameters.Add("empresa", empresa);

                    ReportViewer1.ReportSource = reportSource;
                    ReportViewer1.DataBind();
                    ReportViewer1.Visible = true;

                }

                if (RbOption.Items[3].Selected == true)     
                {
                    string wtercero = "";
                    if (cboTercero.SelectedValue != null && cboTercero.SelectedValue != "")
                    {
                        wtercero = cboTercero.SelectedValue.Trim();
                    }

                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                    reportSource.Identifier = "ReportesCargo.ModCXC.Rp_CarteraGeneral" + ", ReportesCargo";
                    reportSource.Parameters.Add("TERCERO", wtercero);
                    reportSource.Parameters.Add("empresa", empresa);

                    ReportViewer1.ReportSource = reportSource;
                    ReportViewer1.DataBind();
                    ReportViewer1.Visible = true;

                }

            }
        }
    }
}