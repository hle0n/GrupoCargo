using System;
using System.Linq;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using GrupoCargo.GeneralEntid;
using Telerik.Web.UI;
using System.Web.UI.HtmlControls;
using System.Configuration;
using GrupoCargo.GenaralDao;
namespace GrupoCargo
{
    public partial class SiteMaster : MasterPage
    {
        private GeneralDAO adminNegocio;
        string EMPRESA = "";
        string valuecolor = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            var validaqs = Convert.ToString(Request.QueryString["EMPRESA"]);
            if (validaqs != null)
            {
                adminNegocio = new GeneralDAO();
                EMPRESA = adminNegocio.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                string prueba = Lbltitulo.Text;
               
                valuecolor = ConfigurationManager.AppSettings[EMPRESA];
                Page.Title = EMPRESA;

                var valskin = ConfigurationManager.AppSettings[EMPRESA + "Menu"];
                if (valskin != null)
                {
                    menu.Skin = ConfigurationManager.AppSettings[EMPRESA + "Menu"];
                }
                else
                {
                    menu.Skin = "Default";
                }
                menu.Attributes.Add("style", "background-color:" + valuecolor + "!important; ");


                menu.Style.Add("background-color", valuecolor);
                menu.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);// Color.CadetBlue;
                menu.Style.Add("BackColor", valuecolor);
                menu.Attributes.Add("style", "BackColor:" + valuecolor + "; ");
                menu.Style.Add("background-color", valuecolor);
                if (Session["persona"] != null)
                {
                    string parametro = Request["__EVENTARGUMENT"];
                    switch (parametro)
                    {
                        case "CerrarSesion":
                            Session["Persona"] = null;
                            Response.Redirect("~/Iniciar.aspx");
                            break;
                        default:
                            break;
                    }
                    string empresa = EMPRESA.ToString();
                    cargarEstilos(empresa);
                    UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                    lblNUsuario.Text = persona.usuario;
                    cargarMenu(persona, "");
                }
                else
                    Response.Redirect("~/Iniciar.aspx");
            }
            else
            {
                Response.Redirect("~/Iniciar.aspx");
            }
        }

        #region Metodos Menu
        public void cargarMenu(UsuarioDTO persona, string nombreOpcion)
        {
            string consul = "";
            string sep = "";
            for (int i = 0; i < persona.roles.Count(); i++)
            {
                consul += sep + persona.roles[i].idRol.ToString();
                sep = ",";
            }

            menu.Items.Clear();
            IList<RolOpcionDTO> opciones = adminNegocio.OpcionesRol(consul, EMPRESA, nombreOpcion);
            cargarOpcionesPrincipales(opciones);
        }

        private void cargarOpcionesPrincipales(IList<RolOpcionDTO> opciones)
        {
            RadMenuItem item = new RadMenuItem();

            foreach (RolOpcionDTO opcion in opciones.Where(op => op.idOpcionPadre == 1).OrderBy(op2 => op2.orden))
            {


                item = llenarOpcionesSecundarias(opcion, opciones.Where(o => o.idOpcionPadre == opcion.idOpcion).ToList(), opciones);


                if (!menu.Items.Contains(item))
                {
                    menu.Items.Add(item);
                }


            }
            menu.DataBind();
        }

        private RadMenuItem llenarOpcionesSecundarias(RolOpcionDTO papa, IList<RolOpcionDTO> hijos, IList<RolOpcionDTO> opcionesGlobal)
        {
            RadMenuItem opcion, item;

            opcion = new RadMenuItem();

            opcion.Text = papa.NombreOpcion;
            opcion.Value = papa.idOpcion.ToString();
            if (papa.idOpcion == 179)
            {
                opcion.NavigateUrl = papa.URL + "?EMPRESA=" +  adminNegocio.EncriptarQurEmp(EMPRESA) + "&" + "idpadre=" + papa.idOpcionPadre;
            }
            else
            {
                opcion.NavigateUrl = papa.URL + "?EMPRESA=" + adminNegocio.EncriptarQurEmp(EMPRESA);
            }
            if (hijos.Count > 0)
            {
                foreach (RolOpcionDTO opcion2 in hijos)
                {
                    item = llenarOpcionesSecundarias(opcion2, opcionesGlobal.Where(o => o.idOpcionPadre == opcion2.idOpcion).ToList(), opcionesGlobal);
                    if (item != null)
                    {

                        if (!menu.Items.Contains(item))
                        {
                            opcion.Items.Add(item);
                        }
                    }
                }
                return opcion;
            }
            else
            {
                if (opcion != null)
                    return opcion;
                else
                    return null;
            }
        }
        #endregion


        #region Eventos botones
        /// <summary>
        /// Evento de cerrar sesion del sistema
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            UsuarioDTO persona = (UsuarioDTO)Session["persona"];
            persona.roles = null;
            persona = null;
            Session["persona"] = persona;
            Session.RemoveAll();
            Response.Redirect("~/Iniciar.aspx");
        }
        #endregion
        #region Metodos
        /// <summary>
        /// Cargar las hojas de estilos dependiendo la empresa
        /// </summary>
        /// <param name="empresa"></param>
        private void cargarEstilos(string empresa)
        {
            var link = new HtmlLink();
            string val = ConfigurationManager.AppSettings[empresa];
            navcabeza.Style.Add("background-color", val);
            Lbltitulo.Text = empresa;
        }

        #endregion

        protected void menu_ItemClick(object sender, RadMenuEventArgs e)
        {
            Session["buscar"] = null;
        }


        protected void RadMenu1_ItemDataBound(object sender, RadMenuEventArgs e)
        {
            e.Item.Attributes["NavigateUrl"] = e.Item.NavigateUrl; e.Item.NavigateUrl = "";
        }
        protected void RadMenu1_ItemClick(object sender, RadMenuEventArgs e)
        {

        }
    }
}