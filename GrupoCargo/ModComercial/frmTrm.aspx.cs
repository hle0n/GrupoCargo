using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GrupoCargo.GenaralDao;
using System.Configuration;
using Telerik.Web.UI;
namespace GrupoCargo.ModComercial
{
    public partial class frmTrm : System.Web.UI.Page
    {
        GeneralDAO genraldat = new GeneralDAO();
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            BtnGuardar.Style.Add("background-color", val);
            Btnuevo.Style.Add("background-color", val);
            if (!IsPostBack)
            {
                RdteFechaTrm.SelectedDate =DateTime.Parse(DateTime.Now.ToString());
                RdtefechaValoEmp.SelectedDate = DateTime.Parse(DateTime.Now.ToString());
            }

        }
        protected void BtnGuardar_Click(object sender, EventArgs e)
        {

            try
            {
                genraldat.InsertarDatos("MONEDA, MCB_VALOR,	MCB_FECHA,BLOQUEAR", "(TRM," + RNtxValortrm.Value.ToString() + ",'" + RdteFechaTrm.SelectedDate.ToString() + "'," + "0" + "),(" + empresa + ", " + RNtxtValorEmp.Value.ToString() + ", '" + RdtefechaValoEmp.SelectedDate.ToString() + "',0)", "MCB_VALOR", empresa);
                RadNotificaMensaje.Title = "Ok";
                RadNotificaMensaje.ContentIcon = "ok";
                RadNotificaMensaje.Text = "Informacion Guardada con exito";
                RadNotificaMensaje.Show();

            }
            catch (Exception)
            {
                RadNotificaMensaje.Animation = NotificationAnimation.Slide;
                RadNotificaMensaje.Title = "Error";
                RadNotificaMensaje.ContentIcon = "warning";
                RadNotificaMensaje.Text = "Error al ingresar Datos";
                RadNotificaMensaje.Show();
                throw;
            }

        }
        protected void Btnuevo_Click(object sender, EventArgs e)
        {
            RNtxValortrm.Value = 0;
            RNtxtValorEmp.Value =0;
            RdteFechaTrm.SelectedDate = DateTime.Parse(DateTime.Now.ToString());
            RdtefechaValoEmp.SelectedDate = DateTime.Parse(DateTime.Now.ToString());
        }
    }
}