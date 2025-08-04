using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModContab
{
    public partial class frm_InicializaPeriodo : System.Web.UI.Page
    {
        #region Cargar página
        decimal anio = 0.0m;
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (!Page.IsPostBack)
            {
                rdpFechaProceso.SelectedDate = DateTime.Now;

                lblTitulo.Text = "INICIALIZAR PERIODO";
                DataTable datosTickerGenerales = new DataTable();
                datosTickerGenerales.Columns.Add("ID");
                datosTickerGenerales.Columns.Add("Texto");
                datosTickerGenerales.Rows.Add(new object[] { "1", "1 - Seleccione la fecha de proceso para realizar la inicialización; finalmente de clic en guardar para realizar el proceso" });
                RadTickerIniPer.DataSource = datosTickerGenerales;
                RadTickerIniPer.DataTextField = "Texto";
                RadTickerIniPer.DataBind();
            }
        }
        #endregion

        #region Controles de seguridad
        /// <summary>
        /// Verifica que el usuario tenga los permisos para realizar consulta, insercción, actualización o eliminación
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        #endregion

        #region Métodos
        /// <summary>
        /// Borra los campos del formulario cuando se termina la operación exitosamente o se cancelo en el proceso a causa de estados de transacción negativa
        /// </summary>
        private void LimpiarFormulario()
        {
            rdpFechaProceso.SelectedDate = DateTime.Now;
        }
        #endregion

        #region Botón guardar
        /// <summary>
        /// Método para insertar un nuevo registro o para actualizar el registro en la tabla apl_est1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (rdpFechaProceso.IsEmpty)
                RadNotificationMensajes.Show("Debe seleccionar una fecha de proceso adecuada para inicializar el periodo");
            else
            {
                SqlConnection Connection = new SqlConnection();
                try
                {
                    DateTime dt = Convert.ToDateTime(rdpFechaProceso.SelectedDate);
                    anio = dt.Year;
                        
                    Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                    SqlCommand Command = new SqlCommand("EXEC Sp_InicializaPeriodo '" + anio.ToString() + "'", Connection);
                    Command.CommandTimeout = 60000;
                    string result = "";

                    if (Connection.State.Equals(ConnectionState.Closed))
                        Connection.Open();
                    //Command.CommandText = "EXEC Sp_InicializaPeriodo '" + anio.ToString() + "'";
                    Object resultadoEscalar = Command.ExecuteNonQuery();

                    Connection.Close();
                        
                }
                catch (Exception ex)
                {

                    RadNotificationMensajes.Show("Error al Inicializar Periodo " + ex.Message);
                    Connection.Close();
                    LimpiarFormulario();
                }
                RadNotificationMensajes.Show("El periódo se ha inicializado correctamente");
                LimpiarFormulario();
            }
        }
        #endregion
    }
}