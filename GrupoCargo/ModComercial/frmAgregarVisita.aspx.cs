using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GrupoCargo.ModComercial
{
    public partial class frmAgregarVisita : System.Web.UI.Page
    {
        GeneralDAO gendao;
        private string instancia;
        UsuarioDTO persona;
        string cuenta;
        string empresa;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gendao = new GeneralDAO();
                persona = (UsuarioDTO)Session["persona"];       
                cuenta = Request.QueryString["Cuenta"];
                empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));
                instancia = ObtenerInstancia(empresa);
                CargarContactos(cuenta);
                CargarPuertos();
                if (Request.HttpMethod == "POST")
                {
                    if (ValidarCampos(Request))
                        CrearRegistroVisita(ObtenerVisita(Request, Convert.ToInt32(cuenta)));

                }
            }
        }

        protected void CargarContactos(string cuenta)
        {
            var paises = gendao.ListarDocumentos<ContactoId>(new List<string> { cuenta,empresa }, "SP_TraerContactosCRM");

            contacto_visita.DataSource = paises;
            contacto_visita.DataValueField = "IdContacto";
            contacto_visita.DataTextField = "NombreCompleto";
            contacto_visita.DataBind();
            contacto_visita.Value = "";
        }

        protected void CargarPuertos()
        {
            var puertos = gendao.ListarDocumentos<CboPuerto>(new List<string> { "",empresa }, "SP_TraerPuertosCRM");

            origen_visita.DataSource = puertos;
            origen_visita.DataValueField = "Codigo";
            origen_visita.DataTextField = "Nombre";
            origen_visita.DataBind();
            origen_visita.Value = "";

            destino_visita.DataSource = puertos;
            destino_visita.DataValueField = "Codigo";
            destino_visita.DataTextField = "Nombre";
            destino_visita.DataBind();
            destino_visita.Value = "";
        }

        protected bool ValidarCampos(HttpRequest request)
        {           
            var requiredFields = new List<string>
            {
                "origen_visita",
                "contacto_visita",
                "destino_visita",
                "plan_visita"          
            };

            if(request.Form["tipo_visita"].ToString()=="null")
            {
                return false;
            }

            foreach (var field in requiredFields)
            {
                if (string.IsNullOrEmpty(request.Form[field]) || request.Form[field].ToLower() == "null")
                {                    
                    return false;
                }
            }
            return true;
        }

        protected Visitas ObtenerVisita(HttpRequest request, int cuenta)
        {
            var telemercadeo = request.Form["tipo_visita"] == "1" ? 1 : 0;
            Visitas visita = new Visitas
            {
                CreatedBy = persona.usuario,
                CreatedDate = DateTime.Now,
                UpdatedBy = persona.usuario,
                UpdatedDate = DateTime.Now,
                clienteActual = 0,
                apl = 0,
                ewl = 0,
                las2 = 0,
                apll = 0,
                objetivos = request.Form["comentarios_visita"],
                notas = string.Empty,
                otroPlan = string.Empty,
                evento = IdEvento(telemercadeo,Convert.ToInt32(request.Form["contacto_visita"]),cuenta),
                IdCuenta = cuenta,
                IdPlanAccion = Convert.ToInt32(request.Form["plan_visita"].ToString().Trim()),
                Telemercadeo = telemercadeo,
                Cotizacion = null,
                PtoOrigen = request.Form["origen_visita"].ToString().Trim(),
                PtoDestino = request.Form["destino_visita"].ToString().Trim(),
                Modalidad = Convert.ToInt32(request.Form["tipo2_visita"].ToString().Trim())
            };
            return visita;
        }


        protected void CrearRegistroVisita(Visitas visita)
        {
            try
            {
                gendao.InsertarRegistro<Visitas>(visita, $"{instancia}.Visitas");
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Visita creada con éxito!');", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Ocurrió un error al crearse la visita: {ex.Message}');", true);
            }

        }

        protected void RdVisitas_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (RdVisitas.DataSource == null)
            {
                gendao = new GeneralDAO();
                RdVisitas.DataSource = gendao.ListarDocumentos<VisitaDTO>(new List<string> { cuenta,empresa }, "SP_TraerVisitasCRM");
            }

        }

        protected void RdVisitas_ItemCommand(object sender, Telerik.Web.UI.GridCommandEventArgs e)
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

        protected int IdEvento(int telemercadeo, int contacto, int cuenta)
        {
            int idEvento = 0;
            try
            {
                Evento evento = new Evento
                {
                    CreatedBy = persona.usuario,
                    CreatedDate = DateTime.Now,
                    UpdatedBy = persona.usuario,
                    UpdatedDate = DateTime.Now,
                    Asunto = telemercadeo == 1 ? "Llamada" : "Visita",
                    FechaInicio = DateTime.Now,
                    HoraInicio = DateTime.Now.Hour,
                    MinutoInicio = DateTime.Now.Minute,
                    FechaExpiracion = null,
                    DuracionHora = 1,
                    DuracionMinutos = 0,
                    IdContacto = contacto,
                    IdEventoPeriodico = null,
                    IdEstadoEvento = 1,
                    EnviaNotificacion = 0,
                    IdTipoActividad = 2,
                    Ubicacion = 0,
                    EnviarRecordatorio = 0,
                    DiasAntes = 0,
                    HorasAntes = 0,
                    MinutosAntes = 0,
                    Descripcion = 0,
                    AsignadoA = 17,
                    idOportunidad = null,
                    Razon = telemercadeo == 1 ? "Llamada" : "Visita",
                    IdCompania = cuenta
                };

                string result = gendao.InsertarRegistro<Evento>(evento, $"{instancia}.Evento");
                if (result.Equals("Ok"))
                {
                    idEvento = Convert.ToInt32(gendao.ObtenerUltimoId($"{instancia}.Evento", empresa));
                }
                else
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error al crear el evento!');", true);

                return idEvento;
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error al crear el evento!');", true);
                return idEvento;
            }

        }
    }
}