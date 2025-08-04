using System;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Web;
using Telerik.ReportViewer.Html5.WebForms;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;

namespace GrupoCargo.ModFact
{
    public partial class frm_NotacrdbTotalFact : System.Web.UI.Page
    {

        string empresa = "";
        GeneralDAO GenDAO = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {

            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            //panelcabezagen.Style.Add("background-color", val);
            BtnGenerar.Style.Add("background-color", val);
            if(RdteFechaInicial.SelectedDate == null || RdteFechaInicial.SelectedDate.ToString() == "")
            {
                RdteFechaInicial.SelectedDate = DateTime.Now.Date;
            }
            CargarPropiedades();

        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboDOCNota, "DOCUMENTO","DOCUMENTO IN('NC','NR','CU','ND','DU')");
            UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboDOCFact, "DOCUMENTO", "DOCUMENTO LIKE 'F%'");

        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            UcGeneralControl.CargarDatosSelect(e.Value, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected DataTable GetData(string query)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.Fill(DtConsulta);
            return DtConsulta;
        }

        protected void BtnGenerar_Click(object sender, EventArgs e)
        {
            //carga poput de la pagina para cargar reporte   

            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

            string empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string qsempresa = "EMPRESA=" + empresa;
            string refCOSCO = chkRefactura.Checked == true ? "S" : "N";
            string fecha = RdteFechaInicial.SelectedDate.Value.Year.ToString() + RdteFechaInicial.SelectedDate.Value.Month.ToString().PadLeft(2,'0') + RdteFechaInicial.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
            int continua = 1;
            if(cboDOCNota.SelectedValue.Trim() == "CU" || cboDOCNota.SelectedValue.Trim() == "DU")
            {
                string wcomm = "select * from factcab where documento like 'D%' and num_fac = '" + Num_Factura.Text.Trim() + "'";
                DataTable dtconsulta = new DataTable();
                dtconsulta = GetData(wcomm);
                if(dtconsulta.Rows.Count == 0)
                { 
                    RadNotificationMensajesgrd.Show("el documento NO PERTENECE a una factura en DOLARES (USD)");
                    continua = 0;
                }
            }

            if (continua == 1)
            {
                SqlConnection Connection = new SqlConnection();
                Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                SqlCommand command = new SqlCommand("SP_NOTA_CRDB_TOTAL_FACT", Connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Dcto", cboDOCNota.SelectedValue.Trim());
                command.Parameters.AddWithValue("@Numero", Num_Nota.Text.Trim());
                command.Parameters.AddWithValue("@DctoFAC", cboDOCFact.SelectedValue.Trim());
                command.Parameters.AddWithValue("@NumeroFAC", Num_Factura.Text.Trim());
                command.Parameters.AddWithValue("@empresa", empresa);
                command.Parameters.AddWithValue("@Usuario", persona.usuario.Trim());
                command.Parameters.AddWithValue("@fecha", fecha);
                command.Parameters.AddWithValue("@CONCEPTO", txtCausal.Text.Trim());
                command.Parameters.AddWithValue("@Refactura", refCOSCO);
                command.Parameters.AddWithValue("@cruzaCXC", cboCruza.SelectedValue);

                Connection.Open();
                SqlDataReader dr = command.ExecuteReader();
                Connection.Close();

                string wdocumento = cboDOCNota.SelectedValue.Trim();
                string wnumero = Num_Nota.Text.Trim();

                string wfecha = "";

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

        protected void cboDOCNota_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboDOCNota.SelectedValue != null && cboDOCNota.SelectedValue != "")
            {
                string wdoc = cboDOCNota.SelectedValue.Trim();
                DataTable DtExterna = new DataTable();
                string sqlSelectCommand = "SELECT case when MAX(CONVERT(INT,DOC_NUMDOC)) is null then 0 else MAX(CONVERT(INT,DOC_NUMDOC)) end AS NUMERO FROM DOCUMENT WHERE DOCUMENTO = '" + wdoc + "'";

                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                adapter.Fill(DtExterna);
                if (DtExterna.Rows.Count > 0)
                {
                    DataRow rw = DtExterna.Rows[0];
                    Num_Nota.Text = rw["numero"].ToString();
                }
            }
        }

        protected void btnConsulta_Click(object sender, EventArgs e)
        {

            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
            string wdocumento = cboDOCNota.SelectedValue.Trim();
            string wnumero = Num_Nota.Text.Trim();

            var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();

            reportSource.IdentifierType = IdentifierType.TypeReportSource;
            reportSource.Identifier = typeof(ReportesCargo.ModFact.Rp_Notas).AssemblyQualifiedName;

            reportSource.Parameters.Add("Documento", wdocumento);
            reportSource.Parameters.Add("NUMERO_CPB", wnumero);
            reportSource.Parameters.Add("empresa", empresa);
            reportSource.Parameters.Add("usuario", persona.usuario.Trim());
            ReportViewer1.ReportSource = reportSource;
            ReportViewer1.DataBind();
            ReportViewer1.Visible = true;
        }
    }
}