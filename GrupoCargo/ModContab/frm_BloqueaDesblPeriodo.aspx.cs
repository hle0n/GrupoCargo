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
    public partial class frm_BloqueaDesblPeriodo : System.Web.UI.Page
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
                datosTickerGenerales.Rows.Add(new object[] { "1", "1 - Seleccione la fecha de proceso para realizar el cambio; finalmente de clic en guardar para realizar el proceso" });
                RadTickerBlo_Des.DataSource = datosTickerGenerales;
                RadTickerBlo_Des.DataTextField = "Texto";
                RadTickerBlo_Des.DataBind();
            }
        }

        private void LimpiarFormulario()
        {
            rdpFechaProceso.SelectedDate = DateTime.Now;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            string sql = "";
            string anio = "";
            string mes = "";

            if (rdpFechaProceso.IsEmpty)
                RadNotificationMensajes.Show("Debe seleccionar una fecha de proceso adecuada");
            else
            {
                DateTime dt = Convert.ToDateTime(rdpFechaProceso.SelectedDate);
                anio = dt.Year.ToString();
                mes = dt.Month.ToString();

                if (RbOption.Items[0].Selected == true)     //  Bloquear Periodo
                {
                    sql = "UPDATE APL_EST1 SET ACT_PERIOD = (SELECT STUFF(ACT_PERIOD, " + mes + " ,1, 'I') FROM APL_EST1 WHERE ANO = " + anio + ") WHERE ANO = " + anio;
                }
                if (RbOption.Items[1].Selected == true)     //  Bloquear Periodo
                {
                    sql = "UPDATE APL_EST1 SET ACT_PERIOD = (SELECT STUFF(ACT_PERIOD, " + mes + " ,1, 'N') FROM APL_EST1 WHERE ANO = " + anio + ") WHERE ANO = " + anio;
                }
                SqlConnection Connection = new SqlConnection();
                try
                {
                    Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                    SqlCommand Command = new SqlCommand(sql, Connection);

                    if (Connection.State.Equals(ConnectionState.Closed))
                        Connection.Open();
                    Object resultadoEscalar = Command.ExecuteNonQuery();
                    Connection.Close();
                    LimpiarFormulario();

                }
                catch (Exception ex)
                {
                    RadNotificationMensajes.Show("Error al Bloquear / Desbloquear Periodo !!!" + ex.Message);
                    Connection.Close();
                    LimpiarFormulario();
                }

                RadNotificationMensajes.Show("El periódo se Bloqueo / Desbloqueo correctamente");
            }
        }

    }
}