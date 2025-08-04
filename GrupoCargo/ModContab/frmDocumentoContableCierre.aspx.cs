using System;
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
using System.Collections;
using GrupoCargo.GeneralEntid;

namespace GrupoCargo.ModContab
{
    public partial class frmDocumentoContableCierre : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
                rdpFechaProceso.SelectedDate = DateTime.Now;

            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        }

        protected DataTable GetData(string query)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.Fill(DtConsulta);
            return DtConsulta;

        }


        protected void cboDocumento_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(DOCUMENTO) AS CODIGO,(RTRIM(DOCUMENTO) + '-' + RTRIM(DOC_DESCRI)) AS NOMBRE FROM DOCUMENT where DOCUMENTO like '" + e.Text + "%' OR DOC_DESCRI like '" + e.Text + "%' ORDER BY NOMBRE ";

            DtExterna = GetData(sqlSelectCommand);
            cboDocumento.ClearSelection();
            cboDocumento.Items.Clear();
            cboDocumento.DataSource = DtExterna;
            cboDocumento.DataSource = DtExterna;
            cboDocumento.DataTextField = "NOMBRE";
            cboDocumento.DataValueField = "CODIGO";
            cboDocumento.Font.Size = 8;
            cboDocumento.Font.Name = "Tahoma";

            cboDocumento.DataBind();
        }

        protected void cboDocumento_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboDocumento.SelectedValue != null && cboDocumento.SelectedValue != "")
            {
                DataTable dtDcto = new DataTable();
                string sqlSelectCommand1 = "SELECT DOC_NUMDOC AS NUMERO  FROM DOCUMENT WHERE DOCUMENTO = '" + cboDocumento.SelectedValue.Trim() + "'";
                dtDcto = GetData(sqlSelectCommand1);
                if (dtDcto.Rows.Count > 0)
                {
                    string Numdoc = dtDcto.Rows[0]["NUMERO"].ToString().Trim();
                    txtNumero.Text = Numdoc;
                }
            }
        }

        protected void cboCuentaIni_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(COD_CUENTA) AS COD_CUENTA,(RTRIM(COD_CUENTA) + '-' + RTRIM(CUE_DESCRI)) AS NOMBRE FROM CUENTAS where CUE_ACTIVA='S' AND COD_CUENTA like '" + e.Text + "%' OR CUE_DESCRI like '" + e.Text + "%'  ORDER BY CUE_DESCRI ";
            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "COD_CUENTA";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void cboCuentaFin_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(COD_CUENTA) AS COD_CUENTA,(RTRIM(COD_CUENTA) + '-' + RTRIM(CUE_DESCRI)) AS NOMBRE FROM CUENTAS where CUE_ACTIVA='S' AND CUE_TERMIN='S' AND COD_CUENTA like '" + e.Text + "%' OR CUE_DESCRI like '" + e.Text + "%'  ORDER BY CUE_DESCRI ";
            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "COD_CUENTA";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void cboCuentaCie_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 RTRIM(COD_CUENTA) AS COD_CUENTA,(RTRIM(COD_CUENTA) + '-' + RTRIM(CUE_DESCRI)) AS NOMBRE FROM CUENTAS where CUE_ACTIVA='S' AND CUE_TERMIN='S' AND COD_CUENTA like '" + e.Text + "%' OR CUE_DESCRI like '" + e.Text + "%'  ORDER BY CUE_DESCRI ";
            DtExterna = GetData(sqlSelectCommand);
            combo.ClearSelection();
            combo.Items.Clear();
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "COD_CUENTA";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cboDocumento.SelectedValue) || string.IsNullOrEmpty(cboCuentaIni.SelectedValue) || string.IsNullOrEmpty(cboCuentaFin.SelectedValue) ||
                    string.IsNullOrEmpty(cboCuentaCie.SelectedValue) || string.IsNullOrEmpty(rdpFechaProceso.SelectedDate.ToString()) || string.IsNullOrEmpty(txtNumero.Text))
                {
                    RadNotificationMensajes.Show("Todos los campos son obligatorios: <br/>" +
                       (string.IsNullOrEmpty(cboDocumento.SelectedValue) ? "Seleccione el documento </br>" : "") +
                       (string.IsNullOrEmpty(cboCuentaIni.SelectedValue) ? "Seleccione la cuenta inicial </br>" : "") +
                       (string.IsNullOrEmpty(cboCuentaFin.SelectedValue) ? "Seleccione la cuenta final </br>" : "") +
                       (string.IsNullOrEmpty(cboCuentaCie.SelectedValue) ? "Seleccione la cuenta de cierre </br>" : "") +
                       (string.IsNullOrEmpty(rdpFechaProceso.SelectedDate.ToString()) ? "Seleccione la fecha de proceso </br>" : "") +
                       (string.IsNullOrEmpty(txtNumero.Text) ? "Debe diligenciar el numero consecutivo  </br>" : "")
                       );
                    return;
                }
                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                object objempresa = (object)Activator.CreateInstance(System.Reflection.Assembly.Load("Parametros").GetType("Parametros.Empresa.Linea"));
                string wlinea = "";
                wlinea = objempresa.GetType().GetProperty(empresa).GetValue(objempresa, null).ToString(); ;

                string fecha = rdpFechaProceso.SelectedDate.Value.Year + rdpFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + rdpFechaProceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

                //Guardado

                //contabilidadNegocio.GenerarDocumentoCierreContable(cboDocumento.SelectedValue, Session["login"].ToString().Trim(), cboCuentaIni.SelectedValue.Trim(),
                //    cboCuentaFin.SelectedValue.Trim(), cboCuentaCie.SelectedValue.Trim(), empresa, fecha, Convert.ToInt32(ConfigurationManager.AppSettings["YEAR_CONTBILIDAD"].ToString()));
                //EscalaNegocio escalaNegocio = new EscalaNegocio();
                //int numero = Convert.ToInt32(escalaNegocio.consultarConsecutivoDocumentoAumentado(cboDocumento.SelectedValue));
                string dcto = cboDocumento.SelectedValue.Trim();
                string wuser = persona.usuario;
                string ctaini = cboCuentaIni.SelectedValue.Trim();
                string ctafin = cboCuentaFin.SelectedValue.Trim();
                string ctacierr = cboCuentaCie.SelectedValue.Trim();
                string wyear = rdpFechaProceso.SelectedDate.Value.Year.ToString();

                SqlConnection Connection = new SqlConnection();

                try
                {
                    string sqlSelectCommand1 = "EXEC Sp_GenerarDocumentoCierreContable '" + dcto + "','" + persona.usuario + "','" + ctaini + "','" + ctafin + "','" + ctacierr + "','" + wlinea + "','" + fecha + "'," + wyear;

                    Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                    SqlCommand Command = new SqlCommand(sqlSelectCommand1, Connection);
                    Connection.Open();
                    Object resultadoEscalar = Command.ExecuteScalar();
                    string Numdoc = Convert.ToString(resultadoEscalar);
                    Connection.Close();

                    //txtNumero.Text = Numdoc;
                    RadNotificationMensajes.Show("Proceso realizado correctamente Documento:" + cboDocumento.SelectedValue + "-" + txtNumero.Text.Trim());
                }
                catch (Exception ex)
                {
                    RadNotificationMensajes.Show("Proceso NO SE REALIZO " + ex.Message);
                    Connection.Close();
                }

            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show("Error en el proceso" + ex.Message);
            }

        }
    }
}