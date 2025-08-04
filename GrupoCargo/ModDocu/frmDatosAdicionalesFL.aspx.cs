using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace GrupoCargo.ModDocu
{
    public partial class frmDatosAdicionalesFL : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        private string empresa = "";
        private string deli_cus = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();
            RadMenu menu = (RadMenu)Master.FindControl("menu");
            System.Web.UI.HtmlControls.HtmlGenericControl nav = (System.Web.UI.HtmlControls.HtmlGenericControl)Master.FindControl("navcabeza");
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            menu.Visible = false;
            nav.Visible = false;
            string codigo = Convert.ToString(Request.QueryString["CODIGO"].Replace("'", ""));
            FILECAB filecab = genraldat.TraerFileCab(codigo);
            if (filecab.DELI_CUS != null && filecab.DELI_CUS.Trim() != "")
                deli_cus = filecab.DELI_CUS.Trim();
            else
                deli_cus = string.Empty;

            CargarCabecera();
        }

        protected void CargarCabecera()
        {
            if (deli_cus != null && deli_cus != string.Empty)
            {
                OTROS_DATOS_FEN otros_datos = genraldat.TraerOtrosDatos(deli_cus);
                if (otros_datos != null)
                {
                    txtVendedor.Text = otros_datos.COD_VEND.Trim();
                    txtContacto.Text = otros_datos.NOTIROUINS.Trim();
                    txtTipoClie.Text = otros_datos.CLI_REFERIDO.Trim();
                    txtComentarios.Text = otros_datos.COMENTARIO.Trim();
                }
            }
                
        }

        protected void rdDatosAdicionales_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if(deli_cus != null && deli_cus != string.Empty)
            {
                List<DATOS_AUXILIARES_FEN> auxiliares = genraldat.TraerDatosAuxiliaresFEN(deli_cus);
                rdDatosAdicionales.DataSource = auxiliares;                
            }
            else
            {
                rdDatosAdicionales.DataSource = string.Empty;
            }   



        }
    }
}