using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.Web.UI.Skins;
using static GrupoCargo.ModComercial.frmVisitas;

namespace GrupoCargo.ModComercial
{
    public partial class frmVisitas : System.Web.UI.Page
    {
        public string empresa;
        GeneralDAO gendao;
        UsuarioDTO persona;
        private string instancia;

        protected void Page_Load(object sender, EventArgs e)
        {
            gendao = new GeneralDAO();
            persona = (UsuarioDTO)Session["persona"];
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            instancia = ObtenerInstancia(empresa);
            if (!ValidarRoles(persona.roles))
            {
                if (!ValidarRoles(persona.roles))
                {
                    RdEmpresas.Columns[10].Visible = true;
                    RdEmpresas.Columns[11].Visible = true;
                }

            }

            if (Request["__EVENTTARGET"] == RdEmpresas.UniqueID)
            {
                RdEmpresas.Rebind();
            }
        }

        private string ObtenerInstancia(string empresa)
        {
            switch (empresa)
            {
                case "ULS":
                    return "icrm_uls.dbo";
                case "OVERSEAS":
                    return "icrm_ovs.dbo";
                default:
                    return "";
            }
        }

        protected bool ValidarRoles(IList<RolDTO> roles)
        {
            foreach (RolDTO rol in roles)
            {
                if (rol.idRol == 1 || rol.idRol == 16 || rol.idRol == 10)
                {
                    return false;
                }
            }
            return true;
        }

        protected void RdEmpresas_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (RdEmpresas.DataSource == null)
            {
                if (ValidarRoles(persona.roles))
                    RdEmpresas.DataSource = gendao.ListarDocumentos<CuentaId>(new List<string> { persona.usuario.Trim(), empresa }, "SP_TraerCuentasCRM");
                else
                    RdEmpresas.DataSource = gendao.ListarDocumentos<CuentaId>(new List<string> { "", empresa }, "SP_TraerCuentasCRM");
            }
        }

        protected void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            string qsempresa = $"EMPRESA={empresa}";
            RadWindow1.NavigateUrl = $"~/ModComercial/frmAgregarCuentaVisitas.aspx?" + qsempresa;
            string script = "function f(){openRadWindow().maximize(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
        }



        protected void RdEmpresas_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == "AgregarContacto" || e.CommandName == "AgregarVisita")
            {
                GridDataItem item = e.Item as GridDataItem;
                var idCuenta = item.GetDataKeyValue("IdCuenta");
                string qsempresa = $"EMPRESA={empresa}";
                string form = e.CommandName == "AgregarContacto" ? "frmAgregarContactoVisitas.aspx" : "frmAgregarVisita.aspx";
                RadWindow1.NavigateUrl = $"~/ModComercial/{form}?Cuenta={idCuenta}&" + qsempresa;
                string script = "function f(){openRadWindow().maximize(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
            }

            if (e.CommandName == "EliminarRegistro")
            {
                GridDataItem item = e.Item as GridDataItem;
                var idCuenta = item.GetDataKeyValue("IdCuenta");
                gendao.LimpiarTabla($"{instancia}.[Cuenta]", empresa, $"IdCuenta={idCuenta}");
                RdEmpresas.Rebind();
            }

            if (e.CommandName == "EditarVisita")
            {
                GridDataItem item = e.Item as GridDataItem;
                var idCuenta = item.GetDataKeyValue("IdCuenta");
                string qsempresa = $"EMPRESA={empresa}";
                //string wnombre = item["NombreCuenta"].ToString();

                RadWindow1.NavigateUrl = $"~/ModComercial/frmEditarCuentaVisitas.aspx?Cuenta={idCuenta}&" + qsempresa;

                string script = "function f(){openRadWindow().maximize(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
            }
        }

        //protected void CargarComerciales()
        //{
        //    List<ComercialCRM> comerciales;
        //    if (ValidarRoles(persona.roles))
        //        comerciales = gendao.ListarDocumentos<ComercialCRM>(new List<string> { persona.usuario, empresa }, "SP_TraerComercialCRM");
        //    else
        //        comerciales = gendao.ListarDocumentos<ComercialCRM>(new List<string> { "", empresa }, "SP_TraerComercialCRM");


        //}
    }
}