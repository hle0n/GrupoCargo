using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.Web.UI.Skins;

namespace GrupoCargo.ModLogi
{
    public partial class frmCntrOperaciones : System.Web.UI.Page
    {
        public string empresa;
        GeneralDAO gendao;
        UsuarioDTO persona;

        protected void Page_Load(object sender, EventArgs e)
        {
            gendao = new GeneralDAO();
            persona = (UsuarioDTO)Session["persona"];
            empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));
        }

        protected void RdContenedores_NeedDataSource(object sender, EventArgs e)
        {
            if (RdContenedores.DataSource == null)
            {
                var fechaInicial = Convert.ToDateTime(FcInicial.SelectedDate).ToString("MM-dd-yyyy");
                var fechaFinal = Convert.ToDateTime(FcFinal.SelectedDate).ToString("MM-dd-yyyy");


                if (fechaInicial.Equals("01-01-0001") && fechaFinal.Equals("01-01-0001"))
                {
                    RdContenedores.DataSource = gendao.ListarDocumentos<OperCntr>("", "[Lch_Agencia].[dbo].SP_ConsultaOperCntr");
                }
                else
                {
                    List<string> parametros = new List<string>
                    {
                        fechaInicial,fechaFinal
                    };

                    RdContenedores.DataSource = gendao.ListarDocumentos<OperCntr>(parametros, "[Lch_Agencia].[dbo].SP_ConsultaOperCntrFechas");
                }
            }
        }

        protected void MostrarMensaje(string mensaje, string titulo, string content)
        {
            RadNotificationMensajesgrd.Animation = NotificationAnimation.Slide;
            RadNotificationMensajesgrd.Title = titulo;
            RadNotificationMensajesgrd.ContentIcon = content;
            RadNotificationMensajesgrd.Text = mensaje;
            RadNotificationMensajesgrd.Show();
        }

        protected void btn_filtrar_Click(object sender, EventArgs e)
        {
            
            var fechaInicial = Convert.ToDateTime(FcInicial.SelectedDate).ToString("MM-dd-yyyy HH:mm:ss");
            var fechaFinal = Convert.ToDateTime(FcFinal.SelectedDate).ToString("MM-dd-yyyy HH:mm:ss");

            if (fechaInicial.Equals("01-01-0001") && fechaFinal.Equals("01-01-0001"))
            {
                RdContenedores.Rebind();
            }
            else if (fechaInicial.Equals("01-01-0001") || fechaFinal.Equals("01-01-0001"))
            {              
                MostrarMensaje("Debe seleccionar la fecha inicial y la fecha final", "Revisar", "warning");
            }
            else if (FcInicial.SelectedDate > FcFinal.SelectedDate)
            {                
                MostrarMensaje("La fecha inicial no puede ser mayor a la final", "Revisar", "warning");
            }
            else
            {
                RdContenedores.Rebind();
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            RdContenedores.ExportSettings.FileName = "DatosOperaciones";
            RdContenedores.ExportSettings.ExportOnlyData = true;
            RdContenedores.ExportSettings.IgnorePaging = true;
            RdContenedores.ExportSettings.OpenInNewWindow = true;
            RdContenedores.MasterTableView.ExportToExcel();
        }
    }
}