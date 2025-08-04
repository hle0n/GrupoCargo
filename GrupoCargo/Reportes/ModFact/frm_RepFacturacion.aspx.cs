using System;

using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Web;
using Telerik.ReportViewer.Html5.WebForms;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;

namespace GrupoCargo.Reportes.ModFact
{
    public partial class frm_RepFacturacion : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO GenDAO = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {

            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            //panelcabezagen.Style.Add("background-color", val);
            BtnGenerar.Style.Add("background-color", val);

            CargarPropiedades();


        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboDOCUMENTO, "DOCUMENTO", "");
            UcGeneralControl.Cargarlista("LNA", "NOL", "LINEAMAR", cboLinea, "PAIS = 'CO'", true);
            UcGeneralControl.Cargarlistapor("BCO_CODIGO", "BCO_NOMBRE", "TAB_BCOS", cboBanco, "BCO_CODIGO", "");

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

            string wdocumento = cboDOCUMENTO.SelectedValue.Trim();
            string wnumero = RtxtNUM_FAC.Text.Trim();
            string wbanco = "";
            string wlinea = "";
            string wfecha = "";
            string nombase = "";

            DataSet DS = new DataSet();

            DS = GenDAO.ConsultQuery("SELECT NombreBaseD FROM EMPRESA WHERE NOMBRE = '" + empresa + "'", "ULS");
            if (DS.Tables[0].Rows.Count > 0)
            {
                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

                nombase = DS.Tables[0].Rows[0]["NombreBaseD"].ToString().Trim();

                if (cboBanco.SelectedValue != null)
                    wbanco = cboBanco.SelectedValue.Trim();

                if (cboLinea.SelectedValue != null)
                    wlinea = cboLinea.SelectedValue.Trim();

                if (RdteFechaInicial.SelectedDate != null)
                    wfecha = RdteFechaInicial.SelectedDate.Value.Year.ToString().Trim() + RdteFechaInicial.SelectedDate.Value.Month.ToString().Trim().PadLeft(2, '0') + RdteFechaInicial.SelectedDate.Value.Day.ToString().Trim().PadLeft(2, '0');

                Telerik.Reporting.SqlDataSource SqlDataS = new Telerik.Reporting.SqlDataSource();
                SqlDataS.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                SqlDataS.SelectCommandType = Telerik.Reporting.SqlDataSourceCommandType.StoredProcedure;


                if (RbOption.Items[0].Selected == true)     //  Imprimir Notas
                {
                    //ruta = ConfigurationManager.AppSettings["rutaserver"].ToString() + "/Reportes/ReportGen.aspx" + QueryStringparam + separam + "NReport=ModBanco.RpComrpobanteCheque";
                    ruta = "http://" + HttpContext.Current.Request.Url.Authority + "/Reportes/ReportGen.aspx" + QueryStringparam + separam + "NReport=ModFact.Rp_Factura_org" + "&DOCUMENTO=" + wdocumento + "&NUMERO_CPB=" + wnumero;
                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                    reportSource.Identifier = "ReportesCargo.ModFact.Rp_Factura_org" + ", ReportesCargo";
                    reportSource.Parameters.Add("Documento", wdocumento);
                    reportSource.Parameters.Add("num_fac", wnumero);
                    reportSource.Parameters.Add("empresa", empresa);
                    reportSource.Parameters.Add("usuario", persona.usuario.Trim());

                    ReportViewer1.ReportSource = reportSource;
                    ReportViewer1.DataBind();
                    ReportViewer1.Visible = true;
                }

                if (RbOption.Items[1].Selected == true)     //  Imprimir Factura
                {
                    //ruta = ConfigurationManager.AppSettings["rutaserver"].ToString() + "/Reportes/ReportGen.aspx" + QueryStringparam + separam + "NReport=ModBanco.RpComrpobanteCheque";
                    //ruta = "http://" + HttpContext.Current.Request.Url.Authority + "/Reportes/ReportGen.aspx" + QueryStringparam + separam + "NReport=ModFact.Rp_Notas" + "&DOCUMENTO=" + wdocumento + "&NUMERO_CPB=" + wnumero;
                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                    reportSource.Identifier = "ReportesCargo.ModFact.Rp_Notas" + ", ReportesCargo";
                    reportSource.Parameters.Add("Documento", wdocumento);
                    reportSource.Parameters.Add("NUMERO_CPB", wnumero);
                    reportSource.Parameters.Add("empresa", empresa);
                    reportSource.Parameters.Add("usuario", persona.usuario.Trim());

                    ReportViewer1.ReportSource = reportSource;
                    ReportViewer1.DataBind();
                    ReportViewer1.Visible = true;
                }

                if (RbOption.Items[2].Selected == true)     //  Documento contable
                {
                    //ruta = "http://" + HttpContext.Current.Request.Url.Authority + "/Reportes/ReportGen.aspx" + QueryStringparam + separam + "NReport=ModBanco.Rp_RecaudosXPeriodo" + "&Fechaini=" + RdteFechaInicial.SelectedDate.ToString() + "&Fechafin=" + RdteFechaFinal.SelectedDate.ToString();
                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                    reportSource.Identifier = "ReportesCargo.ModContab.Rep_DctoContable" + ", ReportesCargo";
                    reportSource.Parameters.Add("Dcto", wdocumento);
                    reportSource.Parameters.Add("Numero", wnumero);
                    if (RdteFechaInicial.SelectedDate != null)
                    {
                        reportSource.Parameters.Add("fecha", RdteFechaInicial.SelectedDate);
                    }
                    else
                    {
                        wfecha = DateTime.Today.Year.ToString().Trim() + DateTime.Today.Month.ToString().Trim().PadLeft(2, '0') + DateTime.Today.Day.ToString().Trim().PadLeft(2, '0');
                        reportSource.Parameters.Add("fecha", DateTime.Today.Date);
                    }

                    reportSource.Parameters.Add("empresa", empresa);
                    ReportViewer1.ReportSource = reportSource;
                    ReportViewer1.DataBind();
                    ReportViewer1.Visible = true;
                }
            }
        }
    }
}