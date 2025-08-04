using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using GrupoCargo.GenaralDao;
using Telerik.ReportViewer.Html5.WebForms;
using Telerik.Reporting.Processing;
using GrupoCargo.GeneralEntid;

namespace GrupoCargo.ModBancos
{
    public partial class frm_AnulaDctos : System.Web.UI.Page
    {

        GeneralDAO GenDAO = new GeneralDAO();
        DataSet Cartera = new DataSet();
        DataSet DsCausales = new DataSet();
        DataSet Descompone = new DataSet();
        string empresa = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            string empresa = "";
            GeneralDAO GenDAO = new GeneralDAO();

            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            //panelcabezagen.Style.Add("background-color", val);
            BtnGenerar.Style.Add("background-color", val);

            CargarPropiedades();


        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboDOCUMENTO, "DOCUMENTO", "");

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
            string qsempresa = "EMPRESA=" + empresa;

            string wdocumento = cboDOCUMENTO.SelectedValue.Trim();
            string wnumero = RtxtNumero.Text.Trim();
            string opcion = "";
            string causal = txtCausal.Text.Trim();
            string wfecha = RdteFechaInicial.SelectedDate.Value.Year.ToString().Trim() + RdteFechaInicial.SelectedDate.Value.Month.ToString().Trim().PadLeft(2, '0') + RdteFechaInicial.SelectedDate.Value.Day.ToString().Trim().PadLeft(2, '0');


            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
            
            if (RdOperacion.Items[0].Selected == true)     //  Imprimir cheques
             {
                opcion = "1";
            }

            if (RdOperacion.Items[1].Selected == true)     //  imprimir recibos
            {
                opcion = "2";
            }
        

            string sqlUpdateCommandDET = "EXEC Sp_Anular_Dcto " + opcion + ",'" + wdocumento + "','" + wnumero + "','" + causal + "','" + empresa + "','" + persona.usuario.Trim() + "','" + wfecha + "'";
            string sqlTrans = @"BEGIN TRANSACTION
                    SET NOCOUNT off
                    BEGIN TRY  
                            " + sqlUpdateCommandDET + @"             
            			            COMMIT TRANSACTION
                        END TRY  
                    BEGIN CATCH 
                                        ROLLBACK TRANSACTION
                            SELECT ERROR_MESSAGE() AS ErrorNumber;
                    END CATCH ";


            SqlConnection Connection = new SqlConnection();
            Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
            SqlCommand Command = new SqlCommand(sqlTrans, Connection);
            Command.CommandTimeout = 10;
            string result = "";

            if (Connection.State.Equals(ConnectionState.Closed))
            {
                Connection.Open();
            }

            Command.CommandText = sqlTrans;
            Object resultadoEscalar = Command.ExecuteScalar();

            if (resultadoEscalar != null)
            {
                result = resultadoEscalar.ToString();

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
                    //wfecha = DateTime.Today.Year.ToString().Trim() + DateTime.Today.Month.ToString().Trim().PadLeft(2, '0') + DateTime.Today.Day.ToString().Trim().PadLeft(2, '0');
                    reportSource.Parameters.Add("fecha", DateTime.Today.Date);
                }

                reportSource.Parameters.Add("empresa", empresa);
                ReportViewer1.ReportSource = reportSource;
                ReportViewer1.DataBind();
                ReportViewer1.Visible = true;

                RadNotification1.Show("El documento se grabo correctamente No. " + result);
            }
           
           
        }
    }
}