using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.Web.UI;
using System.Data;
using Telerik.ReportViewer.Html5.WebForms;

namespace GrupoCargo.ModActFijos
{
    public partial class FrmRegisActivFijos : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        string empresa = "";
        int cont = 0;
        protected void Page_Load(object sender, EventArgs e)
        {



            empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));


            if (!IsPostBack)
            {
                DataSet DS = new DataSet();
                genraldat = new GeneralDAO();
                DS = genraldat.ConsultGen("Empresa", "nombre,nombre", "activa='A'", empresa);
                cboempresas.DataSource = DS;
                cboempresas.DataTextField = "nombre";
                cboempresas.DataValueField = "nombre";
                cboempresas.DataBind();

                cboEmpresActivofijo.DataSource = DS;
                cboEmpresActivofijo.DataTextField = "nombre";
                cboEmpresActivofijo.DataValueField = "nombre";
                cboEmpresActivofijo.DataBind();


                DS = new DataSet();
                genraldat = new GeneralDAO();
                DS = genraldat.ConsultGen("TABREFERinventarioUser", "REF_DESCRI,RTRIM(REFERENCIA) AS REFERENCIA", "FAM");
                cboTipoActivofijo.DataSource = DS;
                cboTipoActivofijo.DataTextField = "REF_DESCRI";
                cboTipoActivofijo.DataValueField = "REFERENCIA";
                cboTipoActivofijo.DataBind();
            }
        }

        protected void cboactivofijo_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            genraldat = new GeneralDAO();
            DataSet DS = new DataSet();
            DS = genraldat.ConsultGen("MAEACFIJ", "TOP(10) rtrim(CODIGO2)+'|'+ rtrim(SERIAL)+'|'+ rtrim(MARCA)+'|'+ rtrim(MODELO)+'|'+ rtrim(ACT_DESCRI) as DESCRIPCION,IDENTIFICA AS VALUE", "rtrim(CODIGO2)+'|'+ rtrim(ACT_DESCRI)+'|'+ rtrim(MARCA)+'|'+ rtrim(MODELO) LIKE '%" + e.Text + "%'", cboEmpresActivofijo.SelectedValue);
            cboactivofijo.DataSource = DS;
            cboactivofijo.DataTextField = "DESCRIPCION";
            cboactivofijo.DataValueField = "VALUE";
            cboactivofijo.DataBind();
        }

        protected void BtnAgregar_Click(object sender, EventArgs e)
        {
            ListItem lstitem = new ListItem();
            cont += int.Parse(Lstbactivofij.Items.Count.ToString()) + 1;
            lstitem.Value = "00000000";
            lstitem.Text = cboactivofijo.Text.Trim() + "|" + RtxtSerial.Text.Trim() + "|" + RtxtMarca.Text + "|" + RtxtModelo.Text.Trim() + "|" + RtxtDescripcion.Text.Trim() + '|' + cboTipoActivofijo.SelectedValue.ToString();
            Lstbactivofij.Items.Add(lstitem);
            cboactivofijo.Items.Clear();
            cboactivofijo.ClearSelection();
            cboactivofijo.Text = string.Empty;
            RtxtSerial.ReadOnly = true; RtxtSerial.Text = "";
            RtxtModelo.ReadOnly = true; RtxtModelo.Text = "";
            RtxtMarca.ReadOnly = true; RtxtMarca.Text = "";
            RtxtDescripcion.ReadOnly = true; RtxtDescripcion.Text = "";
            BtnAgregar.Visible = false;
        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (cboUsuario.SelectedValue != "")
            {
                //string identifica = "";
                string VALUES = "";
                string separa = "";
                for (int i = 0; i < Lstbactivofij.Items.Count; i++)
                {
                    var Datos = Lstbactivofij.Items[i].Text.Split('|');

                    VALUES += separa + "('" + Lstbactivofij.Items[i].Value.ToString() + "','" + Datos[4].ToString() + "','" + cboUsuario.SelectedValue.Trim() + "','" + Datos[0].ToString() + "','" + Datos[2].ToString() + "','" + Datos[3].ToString() + "','" + Datos[1].ToString() + "','" + DateTime.Now.ToString("MM-dd-yyyy HH:mm") + "','" + cboEmpresActivofijo.SelectedValue + "','" + Datos[5].ToString() + "')";
                    //identifica += separa + Lstbactivofij.Items[i].Value.Trim().ToString();
                    separa = ",";
                }
                genraldat = new GeneralDAO();

                string mensaje = genraldat.ActualizaDatos("INSERT INTO MAEACFIJinventarioUser (IDENTIFICA, ACT_DESCRI, RESPONSABL, CODIGO2, MARCA, MODELO, SERIAL, FECHA_CREA,EMPRESA,TIPO_ACTFIJ) VALUES " + VALUES, "FAM");
                // string mensaje = genraldat.ActualizaDatos("update MAEACFIJ set RESPONSABL=72727639 where IDENTIFICA IN(" + identifica + ")", cboempresas.SelectedValue);
                RadNotificationMensajes.Text = mensaje;
                RadNotificationMensajes.Show();
                cboactivofijo.ClearSelection();
                cboactivofijo.Items.Clear();
                cboactivofijo.Text = string.Empty;
                Lstbactivofij.ClearSelection();
                Lstbactivofij.Items.Clear();
                Lstbactivofij.Text = string.Empty;
            }
            else
            {
                RadNotificationMensajes.Text = "Debe ingresar su identificación para poder continuar";
                RadNotificationMensajes.Show();
            }
        }

        protected void btnquitar_Click(object sender, EventArgs e)
        {
            if (Lstbactivofij.SelectedItem != null)
            {
                ListItem lstitem = new ListItem();
                lstitem.Value = Lstbactivofij.SelectedItem.Value;
                lstitem.Text = Lstbactivofij.SelectedItem.Text;
                Lstbactivofij.Items.Remove(lstitem);
            }
            else
            {
                RadNotificationMensajes.Text = "Debe seleccionar un activo fijo para quitarlo de la lista";
                RadNotificationMensajes.Show();
            }
        }

        protected void cboactivofijo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboTipoActivofijo.SelectedValue != "")
            {
                if (cboactivofijo.SelectedValue.Trim() != "")
                {
                    ListItem lstitem = new ListItem();
                    lstitem.Value = cboactivofijo.SelectedValue.ToString();
                    lstitem.Text = cboactivofijo.Text.ToString() + '|' + cboTipoActivofijo.SelectedValue.ToString();
                    Lstbactivofij.Items.Add(lstitem);
                    cboactivofijo.Items.Clear();
                    cboactivofijo.ClearSelection();
                    cboactivofijo.Items.Clear();
                    cboactivofijo.Text = string.Empty;
                    RtxtSerial.ReadOnly = true;
                    RtxtModelo.ReadOnly = true;
                    RtxtMarca.ReadOnly = true;
                    RtxtDescripcion.ReadOnly = true;
                    BtnAgregar.Visible = false;
                }
                else
                {
                    BtnAgregar.Visible = true;
                    RtxtSerial.ReadOnly = false;
                    RtxtModelo.ReadOnly = false;
                    RtxtMarca.ReadOnly = false;
                    RtxtDescripcion.ReadOnly = false;
                    RtxtSerial.Focus();
                }

            }
            else
            {
                RadNotificationMensajes.Text = "Debe seleccionar un tipo de activo para poder continuar";
                RadNotificationMensajes.Show();
            }
        }

        protected void cboUsuario_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            if (e.Text != "")
            {
                genraldat = new GeneralDAO();
                DataSet DS = new DataSet();
                DS = genraldat.ConsultGen("TERCEROS", "TOP(1) rtrim(TERCERO)+'|'+ rtrim(TER_RAZONS) as DESCRIPCION,RTRIM(tercero) AS VALUE", "rtrim(TERCERO)+'|'+ rtrim(TER_RAZONS) LIKE '%" + e.Text + "%'", cboempresas.SelectedValue);
                cboUsuario.DataSource = DS;
                cboUsuario.DataTextField = "DESCRIPCION";
                cboUsuario.DataValueField = "VALUE";
                cboUsuario.DataBind();
            }
        }

        protected void BtnActualizar_Click(object sender, EventArgs e)
        {

            if (Lstbactivofij.SelectedItem != null)
            {
                string cadena = Lstbactivofij.SelectedItem.Text.Trim();


                var Datos = cadena.Split('|');

                Session["Placa"] = Datos[0];
                cboactivofijo.Text = Datos[0];
                RtxtSerial.Text = Datos[1];
                RtxtMarca.Text = Datos[2];
                RtxtModelo.Text = Datos[3];
                RtxtDescripcion.Text = Datos[4];
                cboTipoActivofijo.SelectedValue = Datos[5].ToString();


                ListItem lstitem = new ListItem();
                lstitem.Value = Lstbactivofij.SelectedItem.Value;
                lstitem.Text = Lstbactivofij.SelectedItem.Text;
                Lstbactivofij.Items.Remove(lstitem);


                BtnAgregar.Visible = true;
                RtxtSerial.ReadOnly = false;
                RtxtModelo.ReadOnly = false;
                RtxtMarca.ReadOnly = false;
                RtxtDescripcion.ReadOnly = false;
                RtxtSerial.Focus();

            }
            else
            {
                RadNotificationMensajes.Text = "Debe seleccionar un activo fijo de la lista para editarlo";
                RadNotificationMensajes.Show();
            }
        }

        protected void cboUsuario_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Lstbactivofij.DataSource = genraldat.ConsultGen("select RTRIM(SERIAL)+ '|' +RTRIM(MARCA)+ '|' +RTRIM(MODELO)+ '|' +RTRIM(ACT_DESCRI)+ '|' +RTRIM(TIPO_ACTFIJ) AS DESCRIPCION, from MAEACFIJinventarioUser");

            Lstbactivofij.DataTextField = "DESCRIPCION";
            Lstbactivofij.DataValueField = "VALUE";
            Lstbactivofij.DataBind();
        }
    }
}