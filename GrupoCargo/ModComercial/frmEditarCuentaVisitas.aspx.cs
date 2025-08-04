using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using Telerik.Web.UI;


namespace GrupoCargo.ModComercial
{
    public partial class frmEditarCuentaVisitas : System.Web.UI.Page
    {

        GeneralDAO gendao;
        private string instancia;
        UsuarioDTO persona;
        protected string empresa;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gendao = new GeneralDAO();
                persona = (UsuarioDTO)Session["persona"];

                empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));
                string idCuenta = Convert.ToString(Request.QueryString["Cuenta"]);

                instancia = ObtenerInstancia(empresa);

                CargarComerciales();

                if (!string.IsNullOrEmpty(idCuenta))
                {
                    CargarDatosCuenta(idCuenta);
                }
            }
            ClientScript.RegisterStartupScript(this.GetType(), "setEmpresa", $"var EMPRESA = '{empresa}';", true);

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

        protected void CargarComerciales()
        {
            List<ComercialCRM> comerciales;
            if (ValidarRoles(persona.roles))
                comerciales = gendao.ListarDocumentos<ComercialCRM>(new List<string> { persona.usuario, empresa }, "SP_TraerComercialCRM");
            else
                comerciales = gendao.ListarDocumentos<ComercialCRM>(new List<string> { "", empresa }, "SP_TraerComercialCRM");

            comercial.DataSource = comerciales;
            comercial.DataValueField = "IdUsuario";
            comercial.DataTextField = "NombreComercial";
            comercial.DataBind();
            comercial.Value = "";
        }

        private void CargarDatosCuenta(string idCuenta)
        {
            // Asumimos que ya tienes el DAO inicializado y la instancia de empresa
            var parametros = new List<string> { idCuenta, empresa };

         
            var cuentas = gendao.ObtenerCuentaPorId(idCuenta, empresa);


            if (cuentas != null && cuentas.Count > 0)
            {
                var cuenta = cuentas[0];
             
                empresa_cuenta.Value = cuenta.NombreCuenta;
                comercial.Value = cuenta.AsignadoA.ToString(); 

                // Si habilitas estos campos, los puedes llenar así:
                // nit.Value = cuenta.Nit;
                // direccion.Value = cuenta.Direccion;
                // telefono1_cuenta.Value = cuenta.Telefono;
                // telefono2.Value = cuenta.TelefonoAlternativo;
                // email1_cuenta.Value = cuenta.EMail;
                // email2_cuenta.Value = cuenta.EMailAlternativo;
            }
        }


        protected bool ValidarCampos(HttpRequest request)
        {
            var requiredFields = new List<string>
            {
                "empresa_cuenta",
                "nit",
                "email1_cuenta",
                "telefono1_cuenta",
                "comercial"
            };

            foreach (var field in requiredFields)
            {
                if (string.IsNullOrEmpty(request.Form[field]) || request.Form[field].ToLower() == "null")
                {
                    return false;
                }
            }
            return true;
        }


        protected Cuenta ObtenerCuenta(HttpRequest request)
        {
            return new Cuenta
            {
                CreatedBy = persona.usuario,
                CreatedDate = DateTime.Now,
                UpdatedBy = persona.usuario,
                UpdatedDate = DateTime.Now,
                NombreCuenta = request.Form["empresa_cuenta"],
                Telefono = request.Form["telefono1_cuenta"],
                PaginaWeb = string.Empty,
                Fax = string.Empty,
                TelefonoAlternativo = request.Form["telefono2"],
                EMail = request.Form["email1_cuenta"],
                EMailAlternativo = request.Form["email2_cuenta"],
                AreaContacto = null,
                AsignadoA = Convert.ToInt32(request.Form["comercial"]),
                Descripcion = string.Empty,
                Direccion = request.Form["direccion"],
                idContacto = null,
                Nit = request.Form["nit"],
                ClienteFAM = null,
                Id_Tipo = 4
            };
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

    }
}
