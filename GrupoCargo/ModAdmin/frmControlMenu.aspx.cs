#region Imports
using System;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System.Collections;
using Telerik.Web.UI;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Linq;
using System.Data;
#endregion

/***
 * Descripción: Formulario que permite administrar los permisos a las opciones de un rol
 * Fecha creacion: 3 Noviembre 2016
 * Creado por: Andres Felipe Silva Pascuas - afsp
 * Modificacion: 
 * 
 * 
 * 
 * */

namespace GrupoCargo.ModAdmin
{
    public partial class frmControlMenu : System.Web.UI.Page
    {
        private GeneralDAO general;
        protected void Page_Load(object sender, EventArgs e)
        {
            general = new GeneralDAO();
            if (!Page.IsPostBack)
            {
                try
                {
                    general = new GeneralDAO();
                    DataSet dts = new DataSet();
                    dts = general.ConsultaInfo("Rol ORDER BY nombre", "ULS");
                    //IList<Rol> roles = general.ListarRoles();
                    cboRoles.DataSource = dts;
                    cboRoles.DataTextField = "nombre";
                    cboRoles.DataValueField = "idRol";
                    cboRoles.DataBind();
                    IList<EmpresaDTO> empresas = general.ListarEmpresas();
                    cboEmpresa.DataSource = empresas;
                    cboEmpresa.DataTextField = "nombre";
                    cboEmpresa.DataValueField = "nombreConexion";
                    cboEmpresa.DataBind();
                }
                catch (Exception ex)
                {
                    RadNotificationMensajes.Show("Error: " + ex.Message);
                }
            }
        }

        #region Metodos
        /// <summary>
        /// Carga la informacion del TreeView
        /// </summary>
        private void BindingInfo()
        {
            tvMenuCompleto.Nodes.Clear();
            TreeNode item;
            IList<Opcion> opciones = general.ListarOpciones();
            IList<RolOpcionDTO> rolOpciones = general.OpcionesRol(cboRoles.SelectedValue, cboEmpresa.SelectedItem.Text.Split(';')[0], string.Empty);
            foreach (Opcion opcion in opciones.Where(op => op.IdOpcionPadre == 1).OrderBy(op2 => op2.Orden))
            {
                item = llenarOpcionesSelecciones(opcion, opciones.Where(o => o.IdOpcionPadre == opcion.IdOpcion).ToList(), rolOpciones, opciones);
                tvMenuCompleto.Nodes.Add(item);
            }
            tvMenuCompleto.DataBind();
        }

        /// <summary>
        /// Metodo recursivo para recorrer todos los hijos de cada opcion
        /// </summary>
        /// <param name="opcion"></param>
        /// <param name="hijos"></param>
        /// <param name="rolOpciones"></param>
        /// <param name="opciones"></param>
        /// <returns></returns>
        private TreeNode llenarOpcionesSelecciones(Opcion opcion, IList<Opcion> hijos, IList<RolOpcionDTO> rolOpciones, IList<Opcion> opciones)
        {
            TreeNode node = new TreeNode(), item = new TreeNode();
            //string query = "../ManejarRegistroMenu.aspx?tabla=Opcion&idOpcion=IdOpcion&value=" + opcion.IdOpcion;
            //node.Text = "<a href='" + query + "'>" + opcion.NombreOpcion + "</a>";
            node.Text = opcion.NombreOpcion;
            node.Value = opcion.IdOpcion.ToString();
            if (opcion.Descripcion != null && !opcion.Descripcion.Equals(string.Empty))
                node.ToolTip = opcion.Descripcion;
            else
                node.ToolTip = opcion.NombreOpcion;
            node.SelectAction = TreeNodeSelectAction.None;
            if (rolOpciones.Where(ro => ro.idOpcion == opcion.IdOpcion).ToList().Count > 0)
                node.Checked = true;
            else
                node.Checked = false;
            if (hijos.Count > 0)
            {
                foreach (Opcion opcion2 in hijos)
                {
                    item = llenarOpcionesSelecciones(opcion2, opciones.Where(o => o.IdOpcionPadre == opcion2.IdOpcion).ToList(), rolOpciones, opciones);
                    if (item != null)
                        node.ChildNodes.Add(item);
                }
                return node;
            }
            else
            {
                if (node != null)
                    return node;
                else
                    return null;
            }
        }

        /// <summary>
        /// Funcion recursiva que recorre todos los niveles del arbol
        /// </summary>
        /// <param name="nodo"></param>
        /// <param name="idRol"></param>
        public void RecorrerNodos(TreeNode nodo, int idRol)
        {
            if (nodo.Checked)
            {
                UsuarioDTO personalogin = (UsuarioDTO)Session["persona"];
                RolOpcionDTO nuevaopcion = new RolOpcionDTO();
                nuevaopcion.idRol = idRol;
                nuevaopcion.idEmpresa = Convert.ToInt32(cboEmpresa.SelectedValue.Split(';')[0]);
                nuevaopcion.idOpcion = Convert.ToInt32(nodo.Value);
                nuevaopcion.leer = true;
                nuevaopcion.eliminar = true;
                nuevaopcion.actualizar = true;
                nuevaopcion.crear = true;
                nuevaopcion.CreatedBy = personalogin.usuario;//Session["login"].ToString();
                nuevaopcion.CreatedDate = DateTime.Now;
                general.InsertarPermisosMenu(nuevaopcion);
            }
            // Inicia la recursion por todos los nodos
            foreach (TreeNode subNodo in nodo.ChildNodes)
            {
                RecorrerNodos(subNodo, idRol);
            }
        }
        #endregion

        #region Eventos TreeView
        /// <summary>
        /// Listener del evento click de cada nodo del TreeView
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void tvMenuCompleto_TreeNodeCheckChanged(object sender, System.Web.UI.WebControls.TreeNodeEventArgs e)
        {
            try
            {
                //TODO:Implementar la grilla para los permisos CRUD de cada opcion
            }
            catch (Exception)
            {
                RadNotificationMensajes.Show("Esta opcion no se encuentra disponible actualmente");
            }
        }
        #endregion

        #region Eventos botones
        /// <summary>
        /// Listener del evento click del boton de guardar los cambios
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnUpdate_Click(object sender, System.EventArgs e)
        {
            int idRol = Convert.ToInt32(cboRoles.SelectedValue);
            int idEmpresa = Convert.ToInt32(cboEmpresa.SelectedValue.Split(';')[0]);
            try
            {
                general.BorrarPermisosMenu(idRol, idEmpresa);
                foreach (TreeNode nodo in tvMenuCompleto.Nodes)
                {
                    RecorrerNodos(nodo, idRol);
                }
                RadNotificationMensajes.Show("Las opciones se han actualizado exitosamente.");
            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show(ex.Message);
            }
        }
        #endregion

        #region Eventos combos
        /// <summary>
        /// Listener de cambio de seleccion del combo de roles
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void cboRoles_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (!cboRoles.SelectedValue.Equals(string.Empty) && !cboEmpresa.SelectedItem.Text.Equals("Seleccione"))
                BindingInfo();
        }
        #endregion
    }
}
