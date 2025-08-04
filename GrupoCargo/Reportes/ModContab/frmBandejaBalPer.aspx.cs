#region Información formulario
/* Autor: Carolina Niño Rivera - CNR
 * 
 * Version 1.0
 * 
 * Fecha Creacion: 07 Abril 2017
 * Descripcion: Formulario para realizar el reporte de balance prueba periodo compañía
 */
#endregion

#region Librerías
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Fam.Negocio;
using Fam.Transversales;
using Telerik.Web.UI;
using Fam.Entidades;
using System.Collections;
//using System.Transactions;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
#endregion

namespace Fam.Portal.Reportes.ModConta
{
    public partial class frmBandejaBalPer : System.Web.UI.Page
    {
        AdministracionNegocio adminNegocio = new AdministracionNegocio();
        private RptBalanceDTO RptBalance;
        ContabilidadNegocio ContabilidadNegocio = new ContabilidadNegocio();
        protected void Page_Load(object sender, EventArgs e)
        {
            //lblLeyenda.Text = "CONTABILIDAD / REPORTES / BALANCE DE PRUEBA / PERIODO / COMPAÑÍA";
            //Comun.CambiarIdiomaFilterGridTelerik(radGridBal);
            //DataTable datosTickerGenerales = new DataTable();
            //datosTickerGenerales.Columns.Add("ID");
            //datosTickerGenerales.Columns.Add("Texto");
            //datosTickerGenerales.Rows.Add(new object[] { "1", "1 - Ingrese los datos de fecha de proceso y el rango de documentos" });
            //datosTickerGenerales.Rows.Add(new object[] { "2", "2 - Seleccione el nivel y relación de cuentas y si desea discriminar" });
            //datosTickerGenerales.Rows.Add(new object[] { "3", "3 - Puede exportar el archivo en diferentes formatos, para esto debe dar clic en exportar" });
            //RadTickerRptbal.DataSource = datosTickerGenerales;
            //RadTickerRptbal.DataTextField = "Texto";
            //RadTickerRptbal.DataBind();
            if (!Page.IsPostBack)
            {
                rdpFechaProceso.SelectedDate = DateTime.Now;
                IList<CUENTAS> lst = ContabilidadNegocio.TraerTodasCuentas("1").ToList();
                cboCueIni.Text = lst[0].COD_CUENTA.Trim() + "-" + lst[0].CUE_DESCRI.Trim();
                cboCueIni.SelectedValue = lst[0].COD_CUENTA.Trim();
                hdfcuentaI.Value = lst[0].COD_CUENTA.Trim();
                IList<CUENTAS> lstf = ContabilidadNegocio.TraerTodasCuentas("9999").ToList();
                cboCueFin.Text = lstf[0].COD_CUENTA.Trim() + "-" + lstf[0].CUE_DESCRI.Trim();
                cboCueFin.SelectedValue = lstf[0].COD_CUENTA.Trim();
                hdfcuentaF.Value = lstf[0].COD_CUENTA.Trim();
                IList<CUENTAS> niv = ContabilidadNegocio.TraerNivelCuentas("7");
                cboNivel.Text = Convert.ToString(niv[0].CUE_NIVEL);
                cboNivel.SelectedValue = Convert.ToString(niv[0].CUE_NIVEL);
            }
        }

        #region Controles de seguridad
        /// <summary>
        /// Verifica que el usuario tenga los permisos para realizar consulta, insercción, actualización o eliminación
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_LoadComplete(object sender, EventArgs e)
        {
            //try
            //{
            //    if (!Page.IsPostBack)
            //    {
            //        adminNegocio = new AdministracionNegocio();
            //        GrupoCargo.GeneralEntid. UsuarioDTO persona = (GrupoCargo.GeneralEntid.UsuarioDTO)Session["persona"];
            //        GrupoCargo.GeneralEntid.RolOpcionDTO opcion = adminNegocio.OpcionesRol(persona.roles[0].idRol, Convert.ToInt32(Session["idEmpresa"].ToString()), string.Empty).Where(o => o.URL.Contains("~/Reportes/ModConta/frmBandejaBalPer.aspx")).FirstOrDefault();
            //        Comun.ControlSeguridadPagina(this.Page, Convert.ToBoolean(opcion.crear), Convert.ToBoolean(opcion.actualizar), Convert.ToBoolean(opcion.eliminar), Convert.ToBoolean(opcion.leer), false);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    RadNotificationMensajes.Show(Comun.MostrarMensaje(ex.Message, true));
            //}
        }
        #endregion

        #region Métodos
        /// <summary>
        /// Carga combobox de cuenta inicial de la tabla CUENTAS
        /// </summary>
        private void CargarCuentaI(string cod_cuenta)
        {
            IList<CUENTAS> lst = ContabilidadNegocio.TraerTodasCuentas(cod_cuenta).ToList();
            foreach (var item in lst)
            {
                item.CUE_DESCRI = item.COD_CUENTA.Trim() + "-" + item.CUE_DESCRI.Trim();
            }
            cboCueIni.DataSource = lst;
            cboCueIni.DataValueField = "COD_CUENTA".Trim();
            cboCueIni.DataTextField = "CUE_DESCRI".Trim();
            cboCueIni.DataBind();
        }
        /// <summary>
        /// Carga combobox de cuenta final de la tabla CUENTAS
        /// </summary>
        private void CargarCuentaF(string cod_cuenta)
        {
            IList<CUENTAS> lst = ContabilidadNegocio.TraerTodasCuentas(cod_cuenta).ToList();
            foreach (var item in lst)
            {
                item.CUE_DESCRI = item.COD_CUENTA.Trim() + "-" + item.CUE_DESCRI.Trim();
            }
            cboCueFin.DataSource = lst;
            cboCueFin.DataValueField = "COD_CUENTA".Trim();
            cboCueFin.DataTextField = "CUE_DESCRI".Trim();
            cboCueFin.DataBind();
        }
        /// <summary>
        /// Método que consulta en la tabla de cuentas los niveles
        /// </summary>
        /// <param name="CUENTAS"></param>
        private void CargarNivel(string CUENTAS)
        {
            ContabilidadNegocio contabilidadNegocio = new ContabilidadNegocio();
            cboNivel.DataSource = contabilidadNegocio.TraerNivelCuentas(CUENTAS);
            cboNivel.DataValueField = "CUE_NIVEL";
            cboNivel.DataTextField = "CUE_NIVEL";
            cboNivel.DataBind();
        }
        #endregion

        #region Combos
        /// <summary>
        /// Comprueba que la cuenta seleccionada exista además guarda en un campo oculto el valor del código de la cuenta
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void cboCueIni_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            string seleccion = cboCueIni.SelectedValue;
            if (!seleccion.Equals(string.Empty))
            {
                hdfcuentaI.Value = seleccion.Trim();
                CargarCuentaI(hdfcuentaI.Value);
            }
            else
            {
                RadNotificationMensajes.Show("La cuenta ingresada no existe");
                cboCueIni.Text = string.Empty;
            }
        }
        /// <summary>
        /// Filtra las opciones a medida que el usuario va ingresando tanto el código o el nombre de la cuenta 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void cboCueIni_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarCuentaI(e.Text);
        }
        /// <summary>
        /// Comprueba que la cuenta seleccionada exista además guarda en un campo oculto el valor del código de la cuenta
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void cboCueFin_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            string seleccion = cboCueFin.SelectedValue;
            if (!seleccion.Equals(string.Empty))
            {
                hdfcuentaF.Value = seleccion.Trim();
                CargarCuentaF(hdfcuentaF.Value);
            }
            else
            {
                RadNotificationMensajes.Show("La cuenta ingresada no existe");
                cboCueFin.Text = string.Empty;
            }
        }
        /// <summary>
        /// Filtra las opciones a medida que el usuario va ingresando tanto el código o el nombre de la cuenta 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void cboCueFin_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarCuentaF(e.Text);
        }
        /// <summary>
        /// Método que permite cargar y filtrar la lista de niveles de las cuentas
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void cboNivel_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarNivel(e.Text);
        }
        #endregion

        #region Consulta
        /// <summary>
        /// Método para validar que la información del formulario se encuentra bien dilegenciada
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnConsulta_Click(object sender, EventArgs e)
        {
            if (Page.IsPostBack && !rdpFechaProceso.IsEmpty && cboCueIni.Text != string.Empty && cboCueFin.Text != string.Empty && cboNivel.Text != string.Empty)
            {
                hdfboton.Value = "True";
                radGridBal.Rebind();
            }
            else
            {
                hdfboton.Value = string.Empty;
                RadNotificationMensajes.Show("El reporte con los datos buscados no se encuentra en la base de datos");
            }
        }
        #endregion

        #region Cargar Grilla
        /// <summary>
        /// Método para cargar la información de la consulta y cargarla en la grilla detalle
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void radGridBal_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            try
            {
                if (Page.IsPostBack && !rdpFechaProceso.IsEmpty && cboCueIni.Text != string.Empty && cboCueFin.Text != string.Empty && cboNivel.Text != string.Empty &&
                    hdfboton.Value == "True")
                {
                    RptBalance = new RptBalanceDTO();
                    RptBalance.Feproceso = Convert.ToDateTime(rdpFechaProceso.SelectedDate);
                    RptBalance.anio = Convert.ToInt32(ConfigurationManager.AppSettings["YEAR_CONTBILIDAD"].ToString());
                    int meses = Convert.ToDateTime(rdpFechaProceso.SelectedDate).Month;
                    RptBalance.mes = meses;
                    hdfmes.Value = Convert.ToString(RptBalance.mes);
                    RptBalance.cuentaIni = hdfcuentaI.Value.Trim();
                    RptBalance.cuentaFin = hdfcuentaF.Value.Trim();
                    if (rbtaju.Checked == true)
                        RptBalance.activa = "S";
                    if(rbtajuste.Checked == true)
                        RptBalance.activa = string.Empty;
                    hdfrelacion.Value = RptBalance.activa;
                    RptBalance.Nivel = Convert.ToInt32(cboNivel.Text.Trim());
                    RptBalance.agrupa = string.Empty;
                    if (chbCU.Checked == true)
                        RptBalance.agrupa = "CU";
                    if (chbSU.Checked == true)
                    {
                        if (RptBalance.agrupa != string.Empty)
                            RptBalance.agrupa += ",SU";
                        else
                            RptBalance.agrupa = "SU";
                    }
                    if (chbCenCosto.Checked == true)
                    {
                        if (RptBalance.agrupa != string.Empty)
                            RptBalance.agrupa += ",CC";
                        else
                            RptBalance.agrupa = "CC";
                    }
                    if (chbSubCosto.Checked == true)
                    {
                        if (RptBalance.agrupa != string.Empty)
                            RptBalance.agrupa += ",SC";
                        else
                            RptBalance.agrupa = "SC";
                    }
                    if (chbTercero.Checked == true)
                    {
                        if (RptBalance.agrupa != string.Empty)
                            RptBalance.agrupa += ",TE";
                        else
                            RptBalance.agrupa = "TE";
                    }
                    hdfdiscriminacion.Value = RptBalance.agrupa;
                    EmpresaDTO empresadto = (EmpresaDTO)Session["EmpresaDTO"];
                    RptBalance.EMPRESA = empresadto.nombreBD;
                    IList<RptBalanceDTO> reporte = ContabilidadNegocio.TraeBalancePeriodo(RptBalance);
                    if (reporte.Count > 0)
                    {
                        radGridBal.DataSource = reporte;
                        btnExportar.Enabled = true;
                        btnExportar.Visible = true;
                    }
                    else
                    {
                        RadNotificationMensajes.Show("El reporte con los datos buscados no se encuentra en la base de datos");
                        radGridBal.DataSource = string.Empty;
                        btnExportar.Enabled = false;
                        btnExportar.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show("Reporte no encontrado" + Comun.MostrarMensaje(ex.Message, true));
                throw;
            }
        }
        #endregion
    }
}