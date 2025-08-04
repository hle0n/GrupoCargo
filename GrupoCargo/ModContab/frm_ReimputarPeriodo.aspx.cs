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
    public partial class frm_ReimputarPeriodo : System.Web.UI.Page
    {
        decimal anio = 0.0m;
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (!Page.IsPostBack)
            {
                rdpFechaProceso.SelectedDate = DateTime.Now;
                //Títulos de encabezado de las páginas dependiendo de la opción del menú eligida por el usuario

                DataTable datosTickerGenerales = new DataTable();
                datosTickerGenerales.Columns.Add("ID");
                datosTickerGenerales.Columns.Add("Texto");
                datosTickerGenerales.Rows.Add(new object[] { "1", "1 - Seleccione la fecha para realizar el proceso; finalmente de clic en guardar para ejecutarlo" });
                RadTickerBlo_Des.DataSource = datosTickerGenerales;
                RadTickerBlo_Des.DataTextField = "Texto";
                RadTickerBlo_Des.DataBind();
            }
        }

        private void LimpiarFormulario()
        {
            rdpFechaProceso.SelectedDate = DateTime.Now;
        }

        protected DataTable GetData(string query)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.Fill(DtConsulta);
            return DtConsulta;

        }

         protected void cboCuenta_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "SELECT RTRIM(COD_CUENTA) AS CODIGO ,RTRIM(COD_CUENTA) + '-' + RTRIM(CUE_DESCRI) AS NOMBRE FROM CUENTAS WHERE (COD_CUENTA LIKE '%" + e.Text + "%' OR CUE_DESCRI LIKE '%" + e.Text + "%') AND CUE_ACTIVA = 'S'  ORDER BY nombre";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboCuenta.DataSource = DTLinea;
            cboCuenta.DataTextField = "NOMBRE";
            cboCuenta.DataValueField = "CODIGO";
            cboCuenta.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (rdpFechaProceso.IsEmpty)
                RadNotificationMensajes.Show("Debe seleccionar una fecha de proceso adecuada para inicializar el periodo");
            else
            {
                DateTime dt = Convert.ToDateTime(rdpFechaProceso.SelectedDate);
                string anio = dt.Year.ToString();
                string mes = dt.Month.ToString();
                string sql = "";
                string Wcuenta  = "%";
                string cuenta = "%";
                cuenta = cboCuenta.SelectedValue == null ? "" : cboCuenta.SelectedValue.Trim() + Wcuenta;

                if (RbOption.Items[0].Selected == true)     //  Reimputar X Periodo
                {
                    sql = "EXEC reimputa '" + anio.ToString() + "','" + mes + "','" + Wcuenta + "'";
                }
                if (RbOption.Items[1].Selected == true)     //  Reimputar X Año
                {
                    sql = "EXEC reimputa '" + anio.ToString() + "','" + mes + "','" + Wcuenta + "'";
                }
                SqlConnection Connection = new SqlConnection();
                try
                {
                    Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                    SqlCommand Command = new SqlCommand(sql, Connection);

                    if (Connection.State.Equals(ConnectionState.Closed))
                        Connection.Open();
                    Command.CommandTimeout = 6000;
                    Object resultadoEscalar = Command.ExecuteNonQuery();
                    Connection.Close();
                    LimpiarFormulario();

                }
                catch (Exception ex)
                {
                    RadNotificationMensajes.Show("Error al Ejecutar Proceso !!!" + ex.Message);
                    Connection.Close();
                    LimpiarFormulario();
                }

                RadNotificationMensajes.Show("El proceso finalizo correctamente");
            }
        }
    }
}