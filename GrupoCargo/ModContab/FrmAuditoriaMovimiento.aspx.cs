using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.ReportViewer.Html5.WebForms;

namespace GrupoCargo.ModContab
{
    public partial class FrmAuditoriaMovimiento : System.Web.UI.Page
    {
        GeneralDAO gendao = new GeneralDAO();
        DataTable Dtbuscar = new DataTable();
        string empresa = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            if (!Page.IsPostBack)
            {
                rdpFechaProceso.SelectedDate = DateTime.Now;
            }
            //lblLeyenda.Text = "CONTABILIDAD / UTILIDADES / AUDITORÍA DE MOVIMIENTO";
            //DataTable datosTickerGenerales = new DataTable();
            //datosTickerGenerales.Columns.Add("ID");
            //datosTickerGenerales.Columns.Add("Texto");
            //datosTickerGenerales.Rows.Add(new object[] { "1", "1 - Para realizar el proceso debe comenzar seleccionando el intervalo de documentos o el rango de fechas" });
            //datosTickerGenerales.Rows.Add(new object[] { "2", "2 - Puede realizar una búsqueda por meses o de manera anual; al finalizar el proceso se abrirá la ventana del informe" });
            //RadTickerAudi.DataSource = datosTickerGenerales;
            //RadTickerAudi.DataTextField = "Texto";
            //RadTickerAudi.DataBind();
        }

        #region Métodos
        /// <summary>
        /// Carga combobox de Documentos de la tabla DOCUMENT
        /// </summary>

        public void LimpiarFormulario()
        {
            rdpFechaProceso.SelectedDate = DateTime.Now;
            cbodocumento.Text = string.Empty;
            cbodocumento.SelectedValue = string.Empty;
            cbodocuHasta.Text = string.Empty;
            cbodocuHasta.SelectedValue = string.Empty;
            rbtMes.Checked = true;
            rbtAnual.Checked = false;
            hdfdocdesde.Value = string.Empty;
            hdfdocuhasta.Value = string.Empty;
        }
        #endregion

        #region Combos
        /// <summary>
        /// Carga la lista con los códigos de los documentos desde
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void cbodocumento_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlcomm = "SELECT TOP 20 DOCUMENTO,(RTRIM(DOCUMENTO) + ' - ' + RTRIM(DOC_DESCRI)) AS DESCRIP FROM DOCUMENT WHERE DOCUMENTO LIKE '" + e.Text + "%' OR DOC_DESCRI LIKE '" + e.Text + "%' ORDER BY DOCUMENTO";
            cbodocumento.DataSource = GetData(sqlcomm);
            cbodocumento.DataTextField = "DESCRIP";
            cbodocumento.DataValueField = "DOCUMENTO";
            cbodocumento.Font.Size = 8;
            cbodocumento.Font.Name = "Tahoma";
            cbodocumento.DataBind();
        }
        /// <summary>
        /// Método que valida la selección del usuario con la base de datos
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        /// <summary>
        /// Carga la lista con los códigos de los documentos desde
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void cbodocuHasta_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlcomm = "SELECT TOP 20 DOCUMENTO,(RTRIM(DOCUMENTO) + ' - ' + RTRIM(DOC_DESCRI)) AS DESCRIP FROM DOCUMENT WHERE DOCUMENTO LIKE '" + e.Text + "%' OR DOC_DESCRI LIKE '" + e.Text + "%' ORDER BY DOCUMENTO";
            cbodocuHasta.DataSource = GetData(sqlcomm);
            cbodocuHasta.DataTextField = "DESCRIP";
            cbodocuHasta.DataValueField = "DOCUMENTO";
            cbodocuHasta.Font.Size = 8;
            cbodocuHasta.Font.Name = "Tahoma";
            cbodocuHasta.DataBind();
        }
        /// <summary>
        /// Método que valida la selección del usuario con la base de datos
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        #endregion

        #region Botón
        /// <summary>
        /// Método que permite verificar que los datos ingresados por el usuario están correctos y guardar en la tabla temporal para realizar el informe de errores 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            string Sqlcomando = "";
            Dtbuscar.Clear();
            RdDetalle.DataSource = null;
            string wfecha = rdpFechaProceso.SelectedDate.Value.Year.ToString() + rdpFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + rdpFechaProceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

            if (RbOption.Items[0].Selected == true)
            {
                Sqlcomando = "EXEC Sp_AuditoriaMovimiento '" + cbodocumento.SelectedValue.Trim() + "','" + cbodocuHasta.SelectedValue.Trim() + "','" + rdpFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,'" + wfecha + "'," + rdpFechaProceso.SelectedDate.Value.Year.ToString();
            }

            if (RbOption.Items[1].Selected == true)
            {
                Sqlcomando = "EXEC Sp_Auditoria_Consecutivo '" + cbodocumento.SelectedValue.Trim() + "','" + cbodocuHasta.SelectedValue.Trim() + "','" + rdpFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "'";
            }

            Dtbuscar = GetData(Sqlcomando);
            Session["Dtbuscar"] = Dtbuscar;

            RdDetalle.DataSource = Dtbuscar;
            RdDetalle.DataBind();

        }
        /// <summary>
        /// Método que permite limpiar el formulario cuando el usuario desea reiniciar el formulario
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }
        #endregion

        protected DataTable GetData(string query)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.SelectCommand.CommandTimeout = 60000;
            adapter.Fill(DtConsulta);
            return DtConsulta;
        }

        protected void RdDetalle_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (Session["Dtbuscar"] != null)
            {
                Dtbuscar = (DataTable)Session["Dtbuscar"];
                RdDetalle.DataSource = Dtbuscar;
            }
        }
    }
}