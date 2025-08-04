#region Imports
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using Telerik.Web.UI;
using System.Linq;
using System.Data;
using System.Configuration;

#endregion

namespace GrupoCargo.ModAdmin
{
    public partial class frmUsuarios : System.Web.UI.Page
    {
        private GeneralDAO general;
        string EMPRESA = "";

        UsuarioDTO personase = new UsuarioDTO();
        protected void Page_Load(object sender, EventArgs e)
        {

            personase = (UsuarioDTO)Session["persona"];
            general = new GeneralDAO();
            EMPRESA = general.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));            
            if (personase.roles[0].idRol.ToString() == "1")
            {
                if (!Page.IsPostBack)
                {
                    cargarCiudades();
                    cbociudad.SelectedValue = "BOG";
                    cargarRoles();
                    rdpFechaNacimiento.SelectedDate = DateTime.Now;
                    placeHolderControl.Controls.Add(ControlFiltroTextBoxExtender("txtNumeroIdentificacion", 15));
                    placeHolderControl.Controls.Add(ControlFiltroTextBoxExtender("txtCelular", 15));
                    placeHolderControl.Controls.Add(ControlFiltroTextBoxExtender("txtTelefonoFijo", 15));
                }
            }
            else
            {
                if (!Page.IsPostBack)
                {
                    cargarRoles();
                    cargarCiudades();
                    consultar();

                    UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

                    if (persona.Act_Contrasena)
                    {
                        cboAct_Contrasena.SelectedValue = "False";
                        RadNotiMensaje.Animation = NotificationAnimation.Slide;
                        RadNotiMensaje.Title = "Actualizar Datos usuario";
                        RadNotiMensaje.ContentIcon = "warning";
                        RadNotiMensaje.Text = "Debe Actualizar su Contraseña";
                        RadNotiMensaje.Show("Debe Actualizar Datos y/o Contraseña");
                    }
                }
            }
        }

        #region Grilla usuarios
        protected void RadGridUsuarios_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                general = new GeneralDAO();
                RadGridUsuarios.DataSource = general.ListarUsuarios(-1, string.Empty, -1);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error: " + ex.Message, true);
            }
        }

        protected void RadGridUsuarios_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                Session["LlavePersona"] = null;
                switch (e.CommandName)
                {
                    case "InitInsert"://Insercion
                        e.Canceled = true;
                        panelGrilla.Visible = false;
                        panelAgregarUsuario.Visible = false;
                        panelAgregarUsuario.Visible = true;
                        btnAgregarUsuario.Visible = true;
                        btnActualizar.Visible = false;
                        Imbexcel.Visible = false;
                        break;
                    case "Buscar":
                        Hashtable valores = new Hashtable();
                        GridDataItem item = (GridDataItem)e.Item;
                        item.ExtractValues(valores);
                        cargarEmpresas();
                        cargarCiudades();
                        cargarRoles();
                        //cargarTiposIdentificacion();
                        /*Carga la informacion de la persona*/
                        cboTipoIdentificacion.SelectedValue = item.GetDataKeyValue("idTipoIdentificacion").ToString();
                        txtNumeroIdentificacion.Text = item.GetDataKeyValue("numeroIdentificacion").ToString();
                        txtPrimerNombre.Text = item.GetDataKeyValue("primerNombre").ToString();
                        txtSegundoNombre.Text = item.GetDataKeyValue("segundoNombre").ToString();
                        txtPrimerApellido.Text = item.GetDataKeyValue("primerApellido").ToString();
                        txtSegundoApellido.Text = item.GetDataKeyValue("segundoApellido").ToString();
                        cbociudad.SelectedValue = item.GetDataKeyValue("Cod_ciudad").ToString();
                        cboAct_Contrasena.SelectedValue = valores["Act_Contrasena"].ToString();
                        Session["LlavePersona"] = new string[] { txtNumeroIdentificacion.Text.Trim(), cboTipoIdentificacion.SelectedValue.Trim() };
                        cboempresa.SelectedValue = valores["Empresa"].ToString();
                        string fechaNacimiento = valores["fechaNacimiento"].ToString().Split('/')[1] + "/" + valores["fechaNacimiento"].ToString().Split('/')[0] + "/" + valores["fechaNacimiento"].ToString().Split('/')[2];
                        //rdpFechaNacimiento.SelectedDate = Convert.ToDateTime(fechaNacimiento);
                        string strToParse = valores["fechaNacimiento"].ToString();
                        DateTime result;
                        if (!DateTime.TryParse(strToParse, out result))
                        {
                            string error = strToParse + " is not a valid date";
                        }
                        rdpFechaNacimiento.SelectedDate = result;
                        //cboCiudad.SelectedValue = item.GetDataKeyValue("idCiudad").ToString();
                        if (valores["celular"] != null)
                        {
                            txtCelular.Text = valores["celular"].ToString();
                        }
                        //txtCelular.Text = valores["celular"].ToString();
                        txtTelefonoFijo.Text = valores["telefonoFijo"].ToString();
                        txtCorreo.Text = valores["correo"].ToString();
                        /*Carga la informacion del usuario*/
                        general = new GeneralDAO();
                        int tipoID = Convert.ToInt32(item.GetDataKeyValue("idTipoIdentificacion").ToString());
                        PersonaUsuario usuario = general.ListarUsuarios(tipoID, valores["numeroIdentificacion"].ToString(), 1).FirstOrDefault();
                        txtUsuario.Text = usuario.usuario;
                        txtContrasena.Text = usuario.contrasena;
                        //cboEmpresa.SelectedValue = usuario.idEmpresa.ToString();
                        foreach (RolDTO rol in usuario.roles)
                        {
                            foreach (RadComboBoxItem c in cboRol.Items)
                            {
                                if (c.Value.ToString().Equals(rol.idRol.ToString()))
                                {
                                    c.Checked = true;
                                }
                            }
                        }
                        cboEstado.SelectedValue = usuario.estado.ToString();
                        cboempresa.SelectedValue = usuario.Empresa.ToString();
                        /*Hidden FielDS*/
                        hdfIdUsuario.Value = item.GetDataKeyValue("idUsuario").ToString();
                        hdfCreatedBy.Value = usuario.createdBy;
                        hdfCreatedDate.Value = usuario.createdDate.ToString();
                        panelGrilla.Visible = false;
                        panelAgregarUsuario.Visible = true;
                        btnAgregarUsuario.Visible = false;
                        btnActualizar.Visible = true;
                        Imbexcel.Visible = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error: " + ex.Message, true);
            }
        }
        #endregion

        #region Eventos combos
        //protected void cboTipoIdentificacion_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        //{
        //    try
        //    {
        //        cargarTiposIdentificacion();
        //    }
        //    catch (Exception ex)
        //    {
        //        MostrarMensaje("Error: " + ex.Message, true);
        //    }
        //}

        //protected void cboCiudad_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        //{
        //    try
        //    {
        //        cargarCiudades();
        //    }
        //    catch (Exception ex)
        //    {
        //        MostrarMensaje("Error: " + ex.Message, true);
        //    }
        //}

        //protected void cboEmpresa_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        //{
        //    try
        //    {
        //        cargarEmpresas();
        //    }
        //    catch (Exception ex)
        //    {
        //        MostrarMensaje("Error: " + ex.Message, true);
        //    }
        //}

        protected void cargarRoles()
        {
            try
            {
                GeneralDAO genraldat = new GeneralDAO();
                DataSet DS = new DataSet();
                DS = genraldat.ConsultGen("Rol", "nombre,idRol", "ULS");
                cboRol.DataSource = DS;
                cboRol.DataTextField = "nombre";
                cboRol.DataValueField = "idRol";
                cboRol.DataBind();


                //general = new GeneralDAO();
                //IList<Rol> roles = general.ListarRoles();
                //cboRol.DataSource = roles;
                //cboRol.DataTextField = "nombre";
                //cboRol.DataValueField = "idRol";
                //cboRol.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error: " + ex.Message, true);
            }
        }

        //protected void cargarTiposIdentificacion()
        //{
        //    try
        //    {
        //        general = new GeneralDAO();
        //        //IList<sm_TipoIdentificacion> tipoID = adminNegocio.ListarTiposID();*******************************************************************
        //        //cboTipoIdentificacion.DataSource = tipoID;
        //        //cboTipoIdentificacion.DataTextField = "nombre";
        //        //cboTipoIdentificacion.DataValueField = "idTipoIdentificacion";
        //        //cboTipoIdentificacion.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        MostrarMensaje("Error: " + ex.Message, true);
        //    }
        //}

        protected void Imbexcel_Click(object sender, ImageClickEventArgs e)
        {
            RadGridUsuarios.ExportSettings.Excel.Format = (GridExcelExportFormat)Enum.Parse(typeof(GridExcelExportFormat), "Xlsx");
            RadGridUsuarios.ExportSettings.IgnorePaging = true;
            RadGridUsuarios.ExportSettings.ExportOnlyData = true;
            RadGridUsuarios.ExportSettings.OpenInNewWindow = true;
            RadGridUsuarios.MasterTableView.ExportToExcel();
        }
        protected void cargarCiudades()
        {
            try
            {
                GeneralDAO genraldat = new GeneralDAO();
                DataSet DS = new DataSet();
                DS = genraldat.ConsultGen("CIUDAD", "CODIGO,DESCRIPC", "PAIS='COL' AND DESCRIPC <>'' ORDER BY DESCRIPC ", "ULS");
                cbociudad.DataSource = DS;
                cbociudad.DataTextField = "DESCRIPC";
                cbociudad.DataValueField = "CODIGO";
                cbociudad.DataBind();

            }
            catch (Exception ex)
            {
                MostrarMensaje("Error: " + ex.Message, true);
            }
        }

        protected void cargarEmpresas()
        {
            try
            {
                //adminNegocio = new AdministracionNegocio();**********************************************************************************************
                //IList<Empresa> empresas = adminNegocio.ListarEmpresas();
                //Persona persona = (Persona)Session["persona"];
                //IList<RolDTO> roles = persona.roles;
                //if (roles[0].idRol != 1)
                //    empresas = (IList<Empresa>)empresas.Where(r => r.idEmpresa != 1);
                //cboEmpresa.DataSource = empresas;
                //cboEmpresa.DataTextField = "nombre";
                //cboEmpresa.DataValueField = "idEmpresa";
                //cboEmpresa.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error: " + ex.Message, true);
            }
        }
        #endregion

        #region Eventos botones
        protected void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                string campos = verificarCampos();
                if (campos.Equals(string.Empty))
                {
                    general = new GeneralDAO();
                    IList<PersonaUsuario> existeUsuario = general.ListarUsuarios(Convert.ToInt32(cboTipoIdentificacion.SelectedValue),
                        txtNumeroIdentificacion.Text.Trim(), 1);
                    if (existeUsuario.Count == 0)//No existe el usuario
                    {
                        Persona persona = construirPersona(false);
                        UsuarioDTO usuario = construirUsuario(false);
                        general.InsertarPersona(persona);
                        general.InsertarUsuario(usuario);
                        int tipoID = (int)usuario.idTipoIdentificacion;
                        string numID = usuario.numeroIdentificacion;
                        PersonaUsuario nuevoUsuario = general.ListarUsuarios(tipoID, numID, 1).FirstOrDefault();
                        IList<UsuarioRolDTO> roles = construirUsuarioRol(nuevoUsuario.idUsuario);
                        foreach (UsuarioRolDTO ur in roles)
                        {
                            general.InsertarUsuarioRol(ur);
                        }
                        limpiarCampos();
                    }
                    else
                        MostrarMensaje("La persona ya existe", false);
                }
                else
                    MostrarMensaje(campos, false);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error: " + ex.Message, true);
            }
        }



        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                string campos = verificarCampos();
                if (campos.Equals(string.Empty))
                {
                    Persona persona = construirPersona(true);
                    UsuarioDTO usuario = construirUsuario(true);
                    general = new GeneralDAO();
                    general.ActualizarUsuario(persona, usuario);                 
                    int tipoID = (int)usuario.idTipoIdentificacion;
                    string numID = usuario.numeroIdentificacion;
                    PersonaUsuario nuevoUsuario = general.ListarUsuarios(tipoID, numID, 1).FirstOrDefault();
                    /*Eliminar los roles anteriores del usuario*/
                    foreach (RolDTO rol in nuevoUsuario.roles)
                    {
                        general.EliminarRol(nuevoUsuario.idUsuario, rol.idRol);
                    }
                    /*Insertar los roles del usuario*/
                    IList<UsuarioRolDTO> roles = construirUsuarioRol(nuevoUsuario.idUsuario);
                    foreach (UsuarioRolDTO ur in roles)
                    {
                        general.InsertarUsuarioRol(ur);
                    }
                    if (personase.idUsuario == 1)
                    {
                        limpiarCampos();
                    }
                    else
                    {
                        MostrarMensaje("Datos Actualizados", false);
                    }
                }
                else
                    MostrarMensaje(campos, false);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error: " + ex.Message, true);
                MostrarMensaje("Error: " + ex.Message, true);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                limpiarCampos();
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error: " + ex.Message, true);
            }
        }
        #endregion

        #region Manejador de mensajes
        /// <summary>
        /// Controla los mensajes del formulario
        /// </summary>
        /// <param name="mensaje"></param>
        /// <param name="esError"></param>
        private void MostrarMensaje(string mensaje, bool esError)
        {
            string msg = mensaje;
            if (esError)
                msg = "Error: " + mensaje.Replace("'", string.Empty).Replace("\r", string.Empty).Replace("\n", string.Empty);
            RadNotificationMensajes.Show(msg);
        }
        #endregion

        #region Metodos
        /// <summary>
        /// Arma el objeto persona
        /// </summary>
        /// <param name="esActualizacion"></param>
        /// <returns></returns>
        private Persona construirPersona(bool esActualizacion)
        {


            UsuarioDTO personalogin = (UsuarioDTO)Session["persona"];
            Persona persona = new Persona();
            persona.idTipoIdentificacion = Convert.ToInt32(cboTipoIdentificacion.SelectedValue);
            persona.numeroIdentificacion = txtNumeroIdentificacion.Text.Trim();
            persona.primerNombre = txtPrimerNombre.Text.Trim();
            persona.segundoNombre = txtSegundoNombre.Text.Trim();
            persona.primerApellido = txtPrimerApellido.Text.Trim();
            persona.segundoApellido = txtSegundoApellido.Text.Trim();
            persona.fechaNacimiento = Convert.ToDateTime(rdpFechaNacimiento.SelectedDate);
            persona.codciudad = cbociudad.SelectedValue;
            persona.celular = txtCelular.Text.Trim();
            persona.telefonoFijo = txtTelefonoFijo.Text.Trim();
            persona.correo = txtCorreo.Text.Trim();
            persona.createdBy = personalogin.usuario;// Session["login"].ToString();
            persona.createdDate = DateTime.Now;
            if (esActualizacion)
            {
                persona.createdBy = hdfCreatedBy.Value;
                persona.createdDate =  Convert.ToDateTime(hdfCreatedDate.Value);
                persona.updatedBy = personalogin.usuario;// Session["login"].ToString();
                persona.updatedDate = DateTime.Now;
            }
            return persona;
        }

        /// <summary>
        /// Arma el objeto usuario
        /// </summary>
        /// <param name="esActualizacion"></param>
        /// <returns></returns>
        private UsuarioDTO construirUsuario(bool esActualizacion)
        {      
            UsuarioDTO usuario = new UsuarioDTO();
            UsuarioDTO personalogin = (UsuarioDTO)Session["persona"];
            usuario.idTipoIdentificacion = Convert.ToInt32(cboTipoIdentificacion.SelectedValue);
            usuario.numeroIdentificacion = txtNumeroIdentificacion.Text.Trim();
            usuario.usuario = txtUsuario.Text.Trim();
            usuario.cod_ciudad = cbociudad.SelectedValue;
            //usuario.idEmpresa = Convert.ToInt32(cboEmpresa.SelectedValue);
            usuario.contrasena = txtContrasena.Text;
            usuario.Empresa = cboempresa.SelectedValue;
            usuario.createdBy = personalogin.usuario;// Session["login"].ToString();
            usuario.createdDate = DateTime.Now;
            usuario.Act_Contrasena = bool.Parse(cboAct_Contrasena.SelectedValue);
            if (!cboEstado.SelectedValue.Equals("0"))
                usuario.estado = cboEstado.SelectedValue;
            if (esActualizacion)
            {
                usuario.idUsuario = Convert.ToInt32(hdfIdUsuario.Value);
                usuario.createdBy = hdfCreatedBy.Value;
                usuario.createdDate = Convert.ToDateTime(hdfCreatedDate.Value);
                usuario.updatedBy = personalogin.usuario;// Session["login"].ToString();
                usuario.updatedDate = DateTime.Now;
            }
            return usuario;
        }

        /// <summary>
        /// Arma el objeto UsuarioRol
        /// </summary>
        /// <param name="idUsuario"></param>
        /// <returns></returns>
        private IList<UsuarioRolDTO> construirUsuarioRol(int idUsuario)
        {
            IList<UsuarioRolDTO> roles = new List<UsuarioRolDTO>();
            UsuarioRolDTO rol;
            var coleccionRoles = cboRol.CheckedItems;
            foreach (var item in coleccionRoles)
            {
                rol = new UsuarioRolDTO();
                rol.idUsuario = idUsuario;
                rol.rolId = (int)Convert.ToInt32(item.Value.ToString());
                roles.Add(rol);
            }
            return roles;
        }

        /// <summary>
        /// Limpia todos los campos del formulario
        /// </summary>
        private void limpiarCampos()
        {
            txtPrimerNombre.Text = string.Empty;
            txtSegundoNombre.Text = string.Empty;
            txtPrimerApellido.Text = string.Empty;
            txtSegundoApellido.Text = string.Empty;
            cboTipoIdentificacion.SelectedValue = string.Empty;
            cboTipoIdentificacion.Text = string.Empty;
            cboTipoIdentificacion.EmptyMessage = "Digite para buscar...";
            txtNumeroIdentificacion.Text = string.Empty;
            rdpFechaNacimiento.SelectedDate = null;
            //cboCiudad.SelectedValue = string.Empty;
            //cboCiudad.Text = string.Empty;
            //cboCiudad.EmptyMessage = "Digite para buscar...";
            txtCelular.Text = string.Empty;
            txtTelefonoFijo.Text = string.Empty;
            txtCorreo.Text = string.Empty;
            cboTipoIdentificacion.SelectedValue = string.Empty;
            cboTipoIdentificacion.Text = string.Empty;
            cboTipoIdentificacion.EmptyMessage = "Digite para buscar...";
            txtNumeroIdentificacion.Text = string.Empty;
            txtUsuario.Text = string.Empty;
            //cboEmpresa.SelectedValue = string.Empty;
            //cboEmpresa.Text = string.Empty;
            //cboEmpresa.EmptyMessage = "Digite para buscar...";
            txtContrasena.Text = string.Empty;
            cboRol.ClearCheckedItems();
            panelGrilla.Visible = true;
            panelAgregarUsuario.Visible = false;
            RadGridUsuarios.Rebind();
        }

        /// <summary>
        /// Verifica los campos (Todos son obligatorios)
        /// </summary>
        /// <returns></returns>
        private string verificarCampos()
        {
            string camposVacios = "El/Los campo/s ";
            if (cboTipoIdentificacion.SelectedValue.Equals(string.Empty))
                camposVacios += "Tipo identificación ";
            if (txtNumeroIdentificacion.Text.Equals(string.Empty))
                camposVacios += "Numero identificacion ";
            if (txtPrimerNombre.Text.Equals(string.Empty))
                camposVacios += "Primer nombre ";
            //if(txtSegundoNombre.Text.Equals(string.Empty))
            //    camposVacios += "Segundo nombre ";
            if (txtPrimerApellido.Text.Equals(string.Empty))
                camposVacios += "Primer apellido ";
            //if(txtSegundoApellido.Text.Equals(string.Empty))
            //    camposVacios += "Segundo apellido ";
            if (rdpFechaNacimiento.SelectedDate.ToString().Equals(string.Empty))
                camposVacios += "Fecha nacimiento ";
            //if(cboCiudad.SelectedValue.Equals(string.Empty))
            //    camposVacios += "Ciudad ";
            if (txtCelular.Text.Equals(string.Empty))
                camposVacios += "Celular ";
            if (txtTelefonoFijo.Text.Equals(string.Empty))
                camposVacios += "Teléfono fijo ";
            if (txtCorreo.Text.Equals(string.Empty))
                camposVacios += "Correo ";
            if (txtUsuario.Text.Equals(string.Empty))
                camposVacios += "Usuario ";
            //if(cboEmpresa.SelectedValue.Equals(string.Empty))
            //    camposVacios += "Empresa ";
            if (txtContrasena.Text.Equals(string.Empty))
            {
                if (btnAgregarUsuario.Visible == true)
                    camposVacios += "Contraseña ";
            }
            if (cboEstado.SelectedValue.Equals("0"))
                camposVacios += "Estado ";
            if (camposVacios.Length > 15)
                camposVacios += "no puede/n estar vacíos";
            else
            {
                return string.Empty;
            }
            return camposVacios;
        }

        /// <summary>
        /// Control de filtros de los campos ajaxcontroltoolkit para las validaciones y control de tipos de caracteres
        /// </summary>
        /// <param name="controlID"></param>
        /// <param name="longitudMaxima"></param>
        /// <returns></returns>
        private AjaxControlToolkit.FilteredTextBoxExtender ControlFiltroTextBoxExtender(string controlID, int longitudMaxima)
        {
            AjaxControlToolkit.FilteredTextBoxExtender filtroExtender = new AjaxControlToolkit.FilteredTextBoxExtender();
            filtroExtender.TargetControlID = controlID;
            filtroExtender.ID = "masked_" + controlID;
            filtroExtender.FilterType = AjaxControlToolkit.FilterTypes.Numbers;
            return filtroExtender;
        }
        #endregion
       



        void consultar()
        {

            general = new GeneralDAO();
            DataSet ds = new DataSet();               
            ds = general.ConsultGen("Usuario AS usu INNER JOIN  Persona AS per ON usu.numeroIdentificacion = per.numeroIdentificacion", "usu.usuario, usu.contrasena, usu.estado,  usu.cod_ciudad,  per.numeroIdentificacion, per.primerNombre, per.segundoNombre, per.primerApellido, per.segundoApellido, per.fechaNacimiento, per.celular, per.telefonoFijo, per.correo, usu.idTipoIdentificacion,Act_Contrasena,Empresa", "per.numeroIdentificacion='"+personase.numeroIdentificacion+"'", EMPRESA);
            txtPrimerNombre.Text = ds.Tables[0].Rows[0]["primerNombre"].ToString().Trim();
            txtSegundoNombre.Text = ds.Tables[0].Rows[0]["segundoNombre"].ToString().Trim();
            txtPrimerApellido.Text = ds.Tables[0].Rows[0]["primerApellido"].ToString().Trim();
            txtSegundoApellido.Text = ds.Tables[0].Rows[0]["segundoApellido"].ToString().Trim();
            txtNumeroIdentificacion.Text = ds.Tables[0].Rows[0]["numeroIdentificacion"].ToString().Trim();
            txtTelefonoFijo.Text = ds.Tables[0].Rows[0]["telefonoFijo"].ToString().Trim();
            txtUsuario.Text = ds.Tables[0].Rows[0]["usuario"].ToString().Trim();
            txtCelular.Text = ds.Tables[0].Rows[0]["celular"].ToString().Trim();
            txtCorreo.Text = ds.Tables[0].Rows[0]["correo"].ToString().Trim();
            txtContrasena.Text = ds.Tables[0].Rows[0]["contrasena"].ToString().Trim();
            txtTelefonoFijo.Text = ds.Tables[0].Rows[0]["telefonoFijo"].ToString().Trim();
            cbociudad.SelectedValue= ds.Tables[0].Rows[0]["cod_ciudad"].ToString().Trim();
            cboTipoIdentificacion.SelectedValue= ds.Tables[0].Rows[0]["idTipoIdentificacion"].ToString().Trim();
            rdpFechaNacimiento.SelectedDate= DateTime.Parse(ds.Tables[0].Rows[0]["fechaNacimiento"].ToString().Trim());
            cboAct_Contrasena.SelectedValue = ds.Tables[0].Rows[0]["Act_Contrasena"].ToString().Trim();
            cboempresa.SelectedValue = ds.Tables[0].Rows[0]["Empresa"].ToString().Trim();
            PersonaUsuario usuario = general.ListarUsuarios(int.Parse(ds.Tables[0].Rows[0]["idTipoIdentificacion"].ToString().Trim()), ds.Tables[0].Rows[0]["numeroIdentificacion"].ToString().Trim(), 1).FirstOrDefault();

            hdfIdUsuario.Value = personase.idUsuario.ToString();
            hdfCreatedBy.Value = usuario.createdBy;
            hdfCreatedDate.Value = usuario.createdDate.ToString();


            foreach (RolDTO rol in  personase.roles)
            {
                foreach (RadComboBoxItem c in cboRol.Items)
                {
                    if (c.Value.ToString().Equals(rol.idRol.ToString()))
                    {
                        c.Checked = true;
                    }
                }
            }
            cboEstado.SelectedValue = ds.Tables[0].Rows[0]["estado"].ToString().Trim(); ;


            //cboRol.SelectedValue= ds.Tables[0].Rows[0]["cod_ciudad"].ToString().Trim();
            panelGrilla.Visible = false;
            panelAgregarUsuario.Visible = true;
            btnAgregarUsuario.Visible = false;
            btnActualizar.Visible = true;
            Imbexcel.Visible = false;
            txtPrimerNombre.ReadOnly = true;
            txtSegundoNombre.ReadOnly = true;
            txtPrimerApellido.ReadOnly = true;
            txtSegundoApellido.ReadOnly = true;
            txtNumeroIdentificacion.ReadOnly = true;
            //txtTelefonoFijo.ReadOnly = true;
            txtUsuario.ReadOnly = true;
            //txtCelular.ReadOnly = true;
            txtCorreo.ReadOnly = true;
            //txtContrasena.ReadOnly = true;
            //txtTelefonoFijo.ReadOnly = true;
            cbociudad.Enabled = false;
            cboEstado.Enabled = false;
            cboTipoIdentificacion.Enabled = false;
            cboRol.Enabled = false;
            cboAct_Contrasena.Enabled = false;
            cboempresa.Enabled = false;
            btnCancelar.Enabled= false;
        }

        protected void txtGENERAL_TextChanged(object sender, EventArgs e)
        {
            string usua = txtPrimerNombre.Text.Substring(0, 1).ToLower() + txtPrimerApellido.Text.ToLower();
            txtUsuario.Text = usua;
            txtCorreo.Text = txtPrimerNombre.Text.Substring(0, 1) + txtPrimerApellido.Text + "@" + EMPRESA.ToLower() + "cargo.com";

        }
     
    
    }
}