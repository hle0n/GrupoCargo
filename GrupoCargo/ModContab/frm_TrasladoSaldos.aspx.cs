using GrupoCargo.GenaralDao;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GrupoCargo.ModContab
{
    public partial class frm_TrasladoSaldos : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (IsPostBack == false)
            {
                rdpFechaProceso.SelectedDate = DateTime.Now;
            }
        }

        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            SqlConnection Connection = new SqlConnection();

            try
            {

                string wyear = rdpFechaProceso.SelectedDate.Value.Year.ToString();
                string wyearSig = (rdpFechaProceso.SelectedDate.Value.Year + 1).ToString();

                string sqlSelectCommand1 = "EXEC Sp_trasladoSaldos " + wyear + "," + wyearSig;

                Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                SqlCommand Command = new SqlCommand(sqlSelectCommand1, Connection);
                Connection.Open();
                Command.CommandTimeout = 60000;
                Object resultadoEscalar = Command.ExecuteNonQuery();
                string Numdoc = Convert.ToString(resultadoEscalar);
                Connection.Close();

                //txtNumero.Text = Numdoc;
                RadNotificationMensajes.Show("Proceso realizado correctamente NO OLVIDE REIMPUTAR !!");
            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show("Proceso NO SE REALIZO " + ex.Message);
                Connection.Close();
            }
        }
    }
}