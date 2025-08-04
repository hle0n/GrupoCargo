using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;


namespace GrupoCargo.ModComercial
{
    public partial class frmAgregarContactoVisitas : System.Web.UI.Page
    {
        GeneralDAO gendao;
        private string instancia;
        UsuarioDTO persona;
        int cuenta;
        string empresa;

        protected void Page_Load(object sender, EventArgs e)
        {            
            if (!IsPostBack)
            {
                gendao = new GeneralDAO();
                persona = (UsuarioDTO)Session["persona"];
                empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));
                instancia = ObtenerInstancia(empresa);
                cuenta = Convert.ToInt32(Request.QueryString["Cuenta"]);            
                CargarEmpresas(cuenta);
                CargarCiudades();
                if (Request.HttpMethod == "POST")
                {
                    if (ValidarCampos(Request))
                        CrearRegistroContacto(ObtenerContacto(Request,cuenta));

                }
            }
        }

        //cargar lista empresas
        protected void CargarEmpresas(int IdCuenta)
        {         
            var cuentas = gendao.ListarDocumentos<CboCuenta>(IdCuenta.ToString(), $"{instancia}.SP_TraerCuentas");
           
            empresa_contacto.DataSource = cuentas;
            empresa_contacto.DataValueField = "IdCuenta";
            empresa_contacto.DataTextField = "NombreCuenta";
            empresa_contacto.DataBind();
    
            var selectedItem = empresa_contacto.Items.FindByValue(IdCuenta.ToString());
            if (selectedItem != null)
            {
                selectedItem.Selected = true;
            }
            else
            {    
                empresa_contacto.SelectedIndex = -1;
            }
        }

        protected void CargarCiudades()
        {
            var ciudades = gendao.ListarDocumentos<CboCiudad>("", $"{instancia}.SP_TraerCiudad");

            ciudad_contacto.DataSource = ciudades;
            ciudad_contacto.DataValueField = "IdCiudad";
            ciudad_contacto.DataTextField = "nombre";
            ciudad_contacto.DataBind();
            ciudad_contacto.Value = "";
        }

        protected bool ValidarCampos(HttpRequest request)
        {
            var empresa1 = request.Form["empresa_contacto"];
            var requiredFields = new List<string>
            {
                "nombre_contacto",
                "apellido_contacto",
                "empresa_contacto",
                "cargo_contacto",
                "telefono_contacto",
                "email1_contacto" 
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

        protected Contacto ObtenerContacto(HttpRequest request, int cuenta)
        {
            try
            {
                return new Contacto
                {
                    CreatedBy = persona.usuario,
                    CreatedDate = DateTime.Now,
                    UpdatedBy = persona.usuario,
                    UpdatedDate = DateTime.Now,
                    NombreContacto = request.Form["nombre_contacto"].Trim(),
                    Apellido = request.Form["apellido_contacto"].Trim(),
                    Cuenta = cuenta,
                    Telefono = request.Form["telefono_contacto"].ToString().Trim(),
                    EMail = request.Form["email1_contacto"].Trim(),
                    AsignadoA = 0,
                    Ciudad = Convert.ToInt32(request.Form["ciudad_contacto"].Trim()),
                    OtroTelefono = request.Form["telefono2_contacto"].ToString().Trim(),
                    Direccion = request.Form["direccion_contacto"].Trim(),
                    Cargo = Convert.ToInt32(request.Form["cargo_contacto"].Trim()),
                    elegidoNotificacionZarpe = 0,
                    elegidoNotificacionArribo = 0,
                    Direccion2 = string.Empty,
                    Activo = 1,
                    fechaCumple = DateTime.Now
                };
            }
            catch (Exception ex) 
            {
                return null;
            }
 
        }  

        protected void CrearRegistroContacto(Contacto contacto)
        {
            try
            {
                gendao.InsertarRegistro<Contacto>(contacto, $"{instancia}.Contacto");
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Contacto creado con éxito');", true);
                RdContactos.Rebind();
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error al crear el contacto: {ex.Message}');", true);
            }

        }

        protected void RdContactos_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (RdContactos.DataSource == null)
            {
                gendao = new GeneralDAO();
                RdContactos.DataSource = gendao.ListarDocumentos<ContactoId>(new List<string> { cuenta.ToString(),empresa }, "SP_TraerContactosCRM");
            }
        }

        protected void RdContactos_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
        {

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