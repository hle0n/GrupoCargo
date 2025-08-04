using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;


namespace GrupoCargo.ModComercial
{
    public partial class frmAgregarCuentaVisitas : System.Web.UI.Page
    {

        GeneralDAO gendao;
        private string instancia;
        UsuarioDTO persona;
        string empresa;

        protected void Page_Load(object sender, EventArgs e)
        {            
            if (!IsPostBack)
            {
                gendao = new GeneralDAO();                             
                persona = (UsuarioDTO)Session["persona"];
                empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));
                instancia = ObtenerInstancia(empresa);          
                CargarComerciales();
                if (Request.HttpMethod == "POST")
                {
                    if(ValidarCampos(Request))
                        CrearRegistroCuenta(ObtenerCuenta(Request));              
                }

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

        protected void CargarComerciales()
        {
            List<ComercialCRM> comerciales;
            if(ValidarRoles(persona.roles))
                comerciales = gendao.ListarDocumentos<ComercialCRM>(new List<string> { persona.usuario,empresa }, "SP_TraerComercialCRM");
            else
                comerciales = gendao.ListarDocumentos<ComercialCRM>(new List<string> { "", empresa }, "SP_TraerComercialCRM");

            comercial.DataSource = comerciales;
            comercial.DataValueField = "IdUsuario";
            comercial.DataTextField = "NombreComercial";
            comercial.DataBind();
            comercial.Value = "";


        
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


        protected void CrearRegistroCuenta(Cuenta cuenta)
        {
            try
            {
                if (!ExisteCuenta(cuenta.Nit))
                {
                    gendao.InsertarRegistro<Cuenta>(cuenta, $"{instancia}.Cuenta");
                    ClientScript.RegisterStartupScript(this.GetType(), "LlaveUnica", "alert('Empresa creada con éxito');", true);
                }
                ClientScript.RegisterStartupScript(this.GetType(), "LlaveUnica", "alert('La empresa ya se encuentra creada previamente');", true);




            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error al crear la empresa:{ex.Message}');", true);      
            }

        }    
        
        private bool ExisteCuenta(string nit)
        {
            var cuenta = gendao.ConsultaSelected($"select nit from {instancia}.Cuenta where Nit ='{nit}'", "ULS");
            if (cuenta.Tables[0].Rows.Count>0)
                return true;
            return false;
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