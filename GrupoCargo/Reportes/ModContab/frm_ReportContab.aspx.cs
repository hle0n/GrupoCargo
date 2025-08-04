using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using Telerik.ReportViewer.Html5.WebForms;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;


namespace GrupoCargo.Reportes.ModContab
{
    public partial class frm_ReportContab : System.Web.UI.Page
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
            if (IsPostBack == false)
            {
                RdteFechaInicial.SelectedDate = DateTime.Now;
                RdteFechaFinal.SelectedDate = DateTime.Now;
            }
        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboDOCUMENTO, "DOCUMENTO", "");
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTercero, "TERCERO", "ACTIVO=1 AND TERCERO IN(SELECT DISTINCT H.TERCERO FROM HOJACLIE H)");
            UcGeneralControl.Cargarlista("COD_CUENTA", "(RTRIM(COD_CUENTA) + '-' + RTRIM(CUE_DESCRI)) as info", "CUENTAS", cboCuentaIni, " CUE_ACTIVA = 'S' ORDER BY COD_CUENTA", true);
            UcGeneralControl.Cargarlista("COD_CUENTA", "(RTRIM(COD_CUENTA) + '-' + RTRIM(CUE_DESCRI)) as info", "CUENTAS", cboCuentaFin, " CUE_ACTIVA = 'S' ORDER BY COD_CUENTA", true);
            UcGeneralControl.Cargarlista("CEN_COSTO", "(RTRIM(CEN_COSTO) + '-' + RTRIM(CCO_DESCRI)) as info", "TABCCOST", cboCosto, " CEN_COSTO <> ''  ORDER BY CEN_COSTO,SUB_COSTO", true);
            UcGeneralControl.Cargarlista("CEN_UTILID", "(RTRIM(CEN_UTILID) + '-' + RTRIM(CUT_DESCRI)) as info", "TABCUTIL", cboUtilid, " CEN_UTILID <> ''  ORDER BY CEN_UTILID,SUB_UTILID", true);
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

            string empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            

            string wdocumento = cboDOCUMENTO.SelectedValue.Trim();
            string wnumero = RtxtNUM_FAC.Text.Trim();
            string wtercero = "";
            string wccosto = "";
            string wcutil = "";
            string wfechi = "";
            string wfechf = "";
            string wctaini = "";
            string wctafin = "";

            DataSet DS = new DataSet();

            DS = GenDAO.ConsultQuery("SELECT NombreBaseD FROM EMPRESA WHERE NOMBRE = '" + empresa + "'", "ULS");
            if (DS.Tables[0].Rows.Count > 0)
            {
                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

                if (RdteFechaInicial.SelectedDate != null)
                {
                    wfechi = RdteFechaInicial.SelectedDate.Value.Year.ToString().Trim() + RdteFechaInicial.SelectedDate.Value.Month.ToString().Trim().PadLeft(2, '0') + RdteFechaInicial.SelectedDate.Value.Day.ToString().Trim().PadLeft(2, '0');
                }
                if (RdteFechaFinal.SelectedDate != null)
                {
                    wfechf = RdteFechaFinal.SelectedDate.Value.Year.ToString().Trim() + RdteFechaFinal.SelectedDate.Value.Month.ToString().Trim().PadLeft(2, '0') + RdteFechaFinal.SelectedDate.Value.Day.ToString().Trim().PadLeft(2, '0');
                }

                if (cboCuentaIni.SelectedValue != null && cboCuentaIni.SelectedValue != "")
                {
                    wctaini = cboCuentaIni.SelectedValue;
                }
                if (cboCuentaFin.SelectedValue != null && cboCuentaIni.SelectedValue != "")
                {
                    wctafin = cboCuentaFin.SelectedValue;
                }

                if (cboCosto.SelectedValue != null && cboCosto.SelectedValue != "")
                {
                    wccosto = cboCosto.SelectedValue.Trim();
                }
                else
                {
                    wccosto = " ";
                }
                if (cboUtilid.SelectedValue != null && cboUtilid.SelectedValue != "")
                {
                    wcutil = cboUtilid.SelectedValue.Trim();
                }
                else
                {
                    wcutil = " ";
                }
                if (cboTercero.SelectedValue != null && cboTercero.SelectedValue != "")
                {
                    wtercero = cboTercero.SelectedValue.Trim();
                }
                else
                {
                    wtercero = " ";
                }

                Telerik.Reporting.SqlDataSource SqlDataS = new Telerik.Reporting.SqlDataSource();
                SqlDataS.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                SqlDataS.SelectCommandType = Telerik.Reporting.SqlDataSourceCommandType.StoredProcedure;


                if (RbOption.Items[0].Selected == true)     //  Documento Contable
                {

                    ReportViewer1.Attributes.Clear();
                    ReportViewer1.Parameters = null;

                    //ruta = ConfigurationManager.AppSettings["rutaserver"].ToString() + "/Reportes/ReportGen.aspx" + QueryStringparam + separam + "NReport=ModBanco.RpComrpobanteCheque";
                    wfechi = RdteFechaInicial.SelectedDate.Value.Year.ToString() + "/" + RdteFechaInicial.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + RdteFechaInicial.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                    reportSource.Identifier = "ReportesCargo.ModContab.Rep_DctoContable" + ", ReportesCargo";
                    reportSource.Parameters.Add("Dcto", wdocumento);
                    reportSource.Parameters.Add("Numero", wnumero);
                    reportSource.Parameters.Add("Fecha", wfechi);
                    reportSource.Parameters.Add("empresa", empresa);

                    ReportViewer1.ReportSource = reportSource;
                    ReportViewer1.DataBind();
                    ReportViewer1.Visible = true;
                }

                if (RbOption.Items[1].Selected == true)     //  Libro auxiliar
                {
                    ReportViewer1.Attributes.Clear();
                    ReportViewer1.Parameters = null;

                    wfechi = RdteFechaInicial.SelectedDate.Value.Month.ToString().PadLeft(2, '0') ;
                    wfechf = RdteFechaFinal.SelectedDate.Value.Month.ToString().PadLeft(2, '0');

                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                    reportSource.Identifier = "ReportesCargo.ModContab.Rep_Aux_Contab" + ", ReportesCargo";
                    reportSource.Parameters.Add("CodCtaINi", wctaini);
                    reportSource.Parameters.Add("CodCtaFin", wctafin);
                    reportSource.Parameters.Add("FechIni", wfechi);
                    reportSource.Parameters.Add("FechFin", wfechf);
                    reportSource.Parameters.Add("year", RdteFechaInicial.SelectedDate.Value.Year.ToString());
                    reportSource.Parameters.Add("Tercero", wtercero);
                    reportSource.Parameters.Add("CenCosto", wccosto);
                    reportSource.Parameters.Add("CenUtilidad", wcutil);
                    reportSource.Parameters.Add("Numperiodo", RdteFechaInicial.SelectedDate.Value.Month);
                    reportSource.Parameters.Add("orden", 1);
                    reportSource.Parameters.Add("empresa", empresa);


                    ReportViewer1.ReportSource = reportSource;
                    ReportViewer1.DataBind();
                    ReportViewer1.Visible = true;


                }

                if (RbOption.Items[2].Selected == true)     //  Balanace general
                {
                    ReportViewer1.Attributes.Clear();
                    ReportViewer1.Parameters = null;

                    if(wtercero.Trim() == "")
                    {
                        wtercero = "N";
                    }
                    if (wcutil.Trim() == "")
                    {
                        wcutil = "N";
                    }
                    wfechi = RdteFechaInicial.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                    wfechf = RdteFechaFinal.SelectedDate.Value.Month.ToString().PadLeft(2, '0');

                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();

                    reportSource.Identifier = "ReportesCargo.ModContab.Rep_BalanceGeneral" + ", ReportesCargo";

                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                    reportSource.Parameters.Add("year", RdteFechaInicial.SelectedDate.Value.Year.ToString());
                    reportSource.Parameters.Add("PERIODOFIN", cboPeriodo.SelectedValue);
                    reportSource.Parameters.Add("nivel", cboNivel.SelectedValue);
                    reportSource.Parameters.Add("CUENTAINI", wctaini.Trim().Substring(0, 1));
                    reportSource.Parameters.Add("CUENTAFIN", wctafin.Trim());
                    reportSource.Parameters.Add("TERCERO", wtercero);
                    reportSource.Parameters.Add("CENUTILIDAD", wcutil);
                    reportSource.Parameters.Add("empresa", empresa);

                    ReportViewer1.ReportSource = reportSource;
                    ReportViewer1.DataBind();
                    ReportViewer1.Visible = true;
                }
            }
        }
    }
}