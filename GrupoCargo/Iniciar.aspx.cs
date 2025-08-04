using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.Web.UI;
using System.Data;


namespace GrupoCargo
{
    public partial class Iniciar : System.Web.UI.Page
    {

        private GeneralDAO genraldat;
        protected void Page_Load(object sender, EventArgs e)
        {

            //DataSet DS1 = new DataSet();
            //genraldat = new GeneralDAO();
            //DS1 = genraldat.ConsultGen("Empresa", "nombre,idEmpresa,logo", "activa='A'", "ULS");
            //RadListView1.DataSource = DS1;

            //obtener la dirreccion
            string empresaurl = "";
            string filtroempresa = "";
            string url = HttpContext.Current.Request.Url.AbsoluteUri;
         

            if (url.Contains("gol"))
            {
                empresaurl = url.Replace("https://", "").Replace("http://", "").Replace("gol.", "").Replace(".com", "").Replace(".co", "").Replace(".cargoamc", "").Replace("cargo", "").Replace("/Iniciar.aspx", "").Replace(".agpagencia", "").Replace("gol", "");
            }
            if (url.Contains("goltest"))
            {
                empresaurl = url.Replace("https://", "").Replace("http://", "").Replace("goltest.", "").Replace(".com", "").Replace(".co", "").Replace("cargo", "").Replace("/Iniciar.aspx", "").Replace(".agpagencia", "").Replace("goltest", "");
            }

            DataSet DS = new DataSet();
            genraldat = new GeneralDAO();
            Session["persona"] = null;

            if (empresaurl.Trim()!="")
            {
                filtroempresa= " and nombre='"+empresaurl+"'";
                cboempresa.Enabled = false;
            }

            if (!IsPostBack)
            {
                DS = genraldat.ConsultGen("Empresa", "nombre,idEmpresa", "activa='A'"+ filtroempresa, "ULS");
                cboempresa.DataSource = DS;
                cboempresa.DataTextField = "nombre";
                cboempresa.DataValueField = "idEmpresa";
                cboempresa.DataBind();          
            }

            if (IsPostBack && (Session["persona"] != null))
            {
                UsuarioDTO persona = (UsuarioDTO)Session["persona"];
                IList<RolDTO> roles = persona.roles;
                if (roles.Count == 1)
                {
                    string empresa = cboempresa.SelectedValue.ToString();
                    if (!empresa.Equals("0"))
                    {

                        if (persona.Act_Contrasena)
                        {
                            Response.Redirect("~/ModAdmin/frmUsuarios.aspx?EMPRESA='" + genraldat.EncriptarQurEmp(cboempresa.SelectedItem.Text) + "'");
                        }
                        else
                        {
                            Response.Redirect("~/Default.aspx?EMPRESA='" + genraldat.EncriptarQurEmp(cboempresa.SelectedItem.Text) + "'");
                        }                   
                    }                   
                }
            }

            //btnIngresar_Click(null,null);
        }
        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            
            string usuario = txtUsuario.Text;
            string contrasena = txtPassword.Text;
            if (!usuario.Equals(string.Empty) && !contrasena.Equals(string.Empty))
            {
                UsuarioDTO persona = null;
                persona = genraldat.Autenticacion(usuario, contrasena, "ULS");
                if (persona != null)
                {
                    if (persona.roles != null)
                    {
                        Session["persona"] = persona;
                        if (cboempresa.Items.Count > 0)
                        {

                            if (persona.Act_Contrasena)
                            {
                                Response.Redirect("~/ModAdmin/frmUsuarios.aspx?EMPRESA='" + genraldat.EncriptarQurEmp(cboempresa.SelectedItem.Text) + "'");
                            }
                            else
                            {
                                Response.Redirect("~/Default.aspx?EMPRESA='" + genraldat.EncriptarQurEmp(cboempresa.SelectedItem.Text) + "'", true);
                            }                       
                        }
                        else
                        {
                            RadNotificationMensajes.Show("Debe seleccionar una Empresa");
                        }
                    }
                    else
                    {
                        txtUsuario.Text = "";
                        txtPassword.Text = "";
                        RadNotificationMensajes.Show("Error de inicio de sesión. No existe el usuario");
                    }
                }
                else //No se encontro la persona
                {
                    txtUsuario.Text = "";
                    txtPassword.Text = "";
                    RadNotificationMensajes.Show("Error de inicio de sesión. No existe el usuario");
                }
            }
            else
            {
                if (Page.IsPostBack)
                    RadNotificationMensajes.Show("Debe ingresar los datos de inicio de sesión");
            }

        }
        /// <summary>
        /// Lanzar la ventana emergente para escoger roles y la empresa
        /// </summary>
        /// <param name="tituloVentana"></param>
        private void ventanaEmergente(string tituloVentana)
        {
            RadWindowManager manejadorVentanas = new RadWindowManager();
            manejadorVentanas.Height = 350;
            manejadorVentanas.Height = 350;
            RadWindow ventanaRoles = new RadWindow();
            ventanaRoles.NavigateUrl = "Roles.aspx";
            ventanaRoles.ID = "ventanaRoles";
            ventanaRoles.VisibleOnPageLoad = true; // Set this property to True for showing window from code
            ventanaRoles.Title = tituloVentana;
            ventanaRoles.Behaviors = WindowBehaviors.None;
            ventanaRoles.CssClass = "text-center";
            ventanaRoles.InitialBehaviors = WindowBehaviors.Resize;
            ventanaRoles.Modal = true;
            ventanaRoles.CenterIfModal = true;
            manejadorVentanas.Windows.Add(ventanaRoles);
            this.form1.Controls.Add(ventanaRoles);
        }
    }
}