using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using GrupoCargo.GenaralDao;
using System.Configuration;
using System.IO;

using Telerik.Web.UI;

namespace GrupoCargo.ModDocu
{
    public partial class frmActualMasivaActividad : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO genraldat = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            BtnGuardar.Style.Add("background-color", val);

                      

            if (!IsPostBack)
            {
                if (Request.QueryString["VIAJE"] != null)
                {
                    string VIAJE = Convert.ToString(Request.QueryString["VIAJE"].Replace("'", ""));
                    string BUQUE = Convert.ToString(Request.QueryString["BUQUE"].Replace("'", ""));
                    if (!string.IsNullOrEmpty(VIAJE))
                    {
                        RadMenu menu = (RadMenu)Master.FindControl("menu");
                        System.Web.UI.HtmlControls.HtmlGenericControl nav = (System.Web.UI.HtmlControls.HtmlGenericControl)Master.FindControl("navcabeza");
                        menu.Visible = false;
                        nav.Visible = false;
                        DataSet DS = new DataSet();
                        cboFile.Items.Clear();
                        DS = genraldat.ConsultGen("FILECAB", "RTRIM(CODIGO)+' - '+ RTRIM(BL_HIJO) as  CODIGO,NUMERO", "VOYAGE= '" + VIAJE.Trim() + "'" + "", empresa);

                        foreach (DataRow dataRow in DS.Tables[0].Rows)
                        {
                            RadComboBoxItem item = new RadComboBoxItem();
                            item.Text = dataRow["CODIGO"].ToString();
                            item.Value = dataRow["NUMERO"].ToString();
                            item.Checked = true;
                            cboFile.Items.Add(item);
                            item.DataBind();
                        }
                        cboVIAJE.Text = VIAJE;
                        cboVIAJE.SelectedValue = VIAJE;
                        cboBUQUE.Text = BUQUE;
                        cboBUQUE.SelectedValue = BUQUE;
                    }
                }
            }
        }


        protected void cboActividad_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT  DISTINCT DESCRIP,CODIGO from FILEFECH ORDER BY CODIGO";
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.SelectCommand.Parameters.AddWithValue("@text", e.Text);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            cboActividad.Items.Clear();

            RadComboBoxItem itemI = new RadComboBoxItem();
            itemI.Text = "ADJUNTAR ARCHIVO";
            itemI.Value = "0";
            itemI.BackColor = System.Drawing.ColorTranslator.FromHtml("#00FF80");
            //itemI.ForeColor = System.Drawing.ColorTranslator.FromHtml("#08088A");
            cboActividad.Items.Add(itemI);
            itemI.DataBind();
            foreach (DataRow dataRow in dataTable.Rows)
            {
                RadComboBoxItem item = new RadComboBoxItem();
                item.Text = dataRow["DESCRIP"].ToString();
                item.Value = dataRow["CODIGO"].ToString();
                cboActividad.Items.Add(item);
                item.DataBind();
            }
        }

        protected void cboActividad_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboActividad.SelectedValue != "0")
            {
                divDATE_REAL.Visible = true;
                divRadAsyncUpadjun.Visible = false;
                divBtnGuardar.Visible = true;
            }
            else
            {
                divRadAsyncUpadjun.Visible = true;
                divDATE_REAL.Visible = false;
                divBtnGuardar.Visible = true;
            }
        }


        protected void BtGuardar_Click(object sender, EventArgs e)
        {

            string sep = "";
            if (cboActividad.SelectedValue != "0")
            {
                string ValFile = "";
                for (int i = 0; i < cboFile.Items.Count; i++)
                {
             
                 
                    if (cboFile.Items[i].Checked == true)
                    {
                        ValFile += sep + cboFile.Items[i].Value.Trim();
                        sep = ",";
                    }
                }

                if (ValFile!="")
                {
                    string actualiza = "UPDATE FILEFECH SET REAL = '" + RdteDATE_REAL.SelectedDate + "' where NUMERO in (" + ValFile + ")  and CODIGO = '" + cboActividad.SelectedValue + "'";
                    string result  = genraldat.ActualizaDatos(actualiza, empresa);

                    //if (result!=null)
                    //{
                        //RadNotificationMensaje.Title = "Ok";
                        //RadNotificationMensaje.ContentIcon = "ok";
                        RadNotificationMensaje.Text = result;// mensaje;
                        RadNotificationMensaje.Show();
                    //}
                    //else
                    //{
                    //    RadNotificationMensaje.Animation = NotificationAnimation.Slide;
                    //    RadNotificationMensaje.Title = "Validar datos";
                    //    RadNotificationMensaje.ContentIcon = "warning";
                    //    RadNotificationMensaje.Text = "Error al cargar la Información";
                    //    RadNotificationMensaje.Show();
                    //}

                }
                else
                {

                    RadNotificationMensaje.Animation = NotificationAnimation.Slide;
                    RadNotificationMensaje.Title = "Validar datos";
                    RadNotificationMensaje.ContentIcon = "warning";
                    RadNotificationMensaje.Text = "Debe seleccionar como minimo un File";
                    RadNotificationMensaje.Show();

                }

            }
            else
            {
                foreach (RadComboBoxItem Item in cboFile.Items)
                {

                    if (Item.Checked)
                    {
                        string ruta = "";
                        string NombreRuta = ConfigurationManager.AppSettings["RutaArchivosFile"];//Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
                        ruta = "DATOS" + empresa + @"\" + NombreRuta + @"\";
                        //cod = resultCab.Trim().Trim();// Request.QueryString["CODIGO"];
                        DataSet dataSet=new DataSet();                        
                        string cod = Item.Value.Trim();
                        string consulta = "select codigo from filecab where numero='" + cod + "'";
                        dataSet = genraldat.ConsultQuery(consulta, empresa);
                        int validar = dataSet.Tables[0].Rows.Count;
                        if (validar > 0)
                        {
                            string codigo = dataSet.Tables[0].Rows[0]["CODIGO"].ToString().Trim();
                            List<string> arry = new List<string>();
                            String rootPath = Server.MapPath("~");
                            var files = RadAsyncUpadjun.UploadedFiles;
                            if (!string.IsNullOrEmpty(cod))
                            {

                                string targetPath = "";
                                string ncarpeta = "";
                                foreach (UploadedFile file in files)
                                {                                
                                    string sourcePath = @"C:\windows\temp";
                                    targetPath = ruta;// ConfigurationManager.AppSettings[CargaArchivo];
                                    ncarpeta = codigo;//Convert.ToString(Request.QueryString["CODIGO"]).Replace("'", "");
                                    targetPath = rootPath + targetPath;
                                    string sourceFile = System.IO.Path.Combine(sourcePath, file.FileName);
                                    string destFile = System.IO.Path.Combine(targetPath + ncarpeta, file.FileName);
                                    var prueba = file.InputStream;
                                    FileStream tmpFile = (FileStream)file.InputStream;
                                    if (!System.IO.Directory.Exists(targetPath + ncarpeta))
                                    {
                                        System.IO.Directory.CreateDirectory(targetPath + ncarpeta);
                                    }
                                    System.IO.File.Copy(tmpFile.Name, destFile, true);
                                    arry.Add(destFile);
                                }

                                if (files.Count > 0)
                                {
                                    if (System.IO.Directory.Exists(targetPath + ncarpeta))
                                    {
                                        RadNotificationMensaje.Title = "Ok";
                                        RadNotificationMensaje.ContentIcon = "ok";
                                        RadNotificationMensaje.Text = "Los Archivos fueron Cargados con Exito";
                                        RadNotificationMensaje.Show();
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        protected void cboVIAJE_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataSet DS = new DataSet();
            DS = genraldat.ConsultGen("FILECAB", "DISTINCT VOYAGE", "VOYAGE LIKE '%" + e.Text + "%'" + "", empresa);
            cboVIAJE.DataTextField = "VOYAGE";
            cboVIAJE.DataValueField = "VOYAGE";
            cboVIAJE.DataSource = DS;
            cboVIAJE.DataBind();
        }

        protected void cboVIAJE_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            string VIAJE = e.Text;

            if (!string.IsNullOrEmpty(VIAJE))
            {
                //RadMenu menu = (RadMenu)Master.FindControl("menu");
                //System.Web.UI.HtmlControls.HtmlGenericControl nav = (System.Web.UI.HtmlControls.HtmlGenericControl)Master.FindControl("navcabeza");
                //menu.Visible = false;
                //nav.Visible = false;
                DataSet DS = new DataSet();
                cboFile.Items.Clear();
                DS = genraldat.consultTerc(VIAJE.Trim(),1, empresa);

                    foreach (DataRow dataRow in DS.Tables[0].Rows)
                    {
                        RadComboBoxItem item = new RadComboBoxItem();
                        item.Text = dataRow["CODIGO"].ToString();
                        item.Value = dataRow["NUMERO"].ToString();
                        item.Checked = true;
                        cboFile.Items.Add(item);
                        item.DataBind();
                    }

                if (DS.Tables[0].Rows.Count > 0)
                {
                    cboBUQUE.Text = DS.Tables[0].Rows[0]["VESSEL"].ToString();
                    cboBUQUE.SelectedValue = DS.Tables[0].Rows[0]["VESSEL"].ToString();
                }
                else
                {
                    DS = genraldat.ConsultGen("FILECAB", "RTRIM(CODIGO) +' - '+ RTRIM(BL_HIJO) +' - '+ COD_CUST as CODIGO,NUMERO,VESSEL", "VOYAGE= '" + VIAJE.Trim() + "'", empresa);

                    foreach (DataRow dataRow in DS.Tables[0].Rows)
                    {
                        RadComboBoxItem item = new RadComboBoxItem();
                        item.Text = dataRow["CODIGO"].ToString();
                        item.Value = dataRow["NUMERO"].ToString();
                        item.Checked = true;
                        cboFile.Items.Add(item);
                        item.DataBind();
                    }
                    if (DS.Tables[0].Rows.Count > 0)
                    {
                        cboBUQUE.Text = DS.Tables[0].Rows[0]["VESSEL"].ToString();
                        cboBUQUE.SelectedValue = DS.Tables[0].Rows[0]["VESSEL"].ToString();
                    }
                }
            }
        }
        protected void cboBUQUE_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataSet DS = new DataSet();
            cboFile.Items.Clear();
            DS = genraldat.ConsultGen("FILECAB", " DISTINCT VESSEL", "VESSEL LIKE '%" + e.Text + "%'" + "", empresa);
            cboBUQUE.DataSource = DS;
            cboBUQUE.DataTextField = "VESSEL";
            cboBUQUE.DataValueField = "VESSEL";
            cboBUQUE.DataBind();
        }

        protected void cboBUQUE_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            string BUQUE = e.Text;

            if (!string.IsNullOrEmpty(BUQUE))
            {
                //RadMenu menu = (RadMenu)Master.FindControl("menu");
                //System.Web.UI.HtmlControls.HtmlGenericControl nav = (System.Web.UI.HtmlControls.HtmlGenericControl)Master.FindControl("navcabeza");
                //menu.Visible = false;
                //nav.Visible = false;
                DataSet DS = new DataSet();
                cboFile.Items.Clear();
                DS = genraldat.consultTerc(BUQUE, 2, empresa);

                foreach (DataRow dataRow in DS.Tables[0].Rows)
                {
                    RadComboBoxItem item = new RadComboBoxItem();
                    item.Text = dataRow["CODIGO"].ToString();
                    item.Value = dataRow["NUMERO"].ToString();
                    item.Checked = true;
                    cboFile.Items.Add(item);
                    item.DataBind();
                }

                if (DS.Tables[0].Rows.Count > 0)
                {
                    cboVIAJE.Text = DS.Tables[0].Rows[0]["VOYAGE"].ToString();
                    cboVIAJE.SelectedValue = DS.Tables[0].Rows[0]["VOYAGE"].ToString();
                }
                else
                {
                    DS = genraldat.ConsultGen("FILECAB", "RTRIM(CODIGO)+' - '+ RTRIM(BL_HIJO) +' - '+ COD_CUST  as  CODIGO,NUMERO,VOYAGE", "VESSEL = '" + BUQUE.Trim() + "' ", empresa);

                    foreach (DataRow dataRow in DS.Tables[0].Rows)
                    {
                        RadComboBoxItem item = new RadComboBoxItem();
                        item.Text = dataRow["CODIGO"].ToString();
                        item.Value = dataRow["NUMERO"].ToString();
                        item.Checked = true;
                        cboFile.Items.Add(item);
                        item.DataBind();
                    }

                    if (DS.Tables[0].Rows.Count>0)
                    {
                        cboVIAJE.Text = DS.Tables[0].Rows[0]["VOYAGE"].ToString();
                        cboVIAJE.SelectedValue = DS.Tables[0].Rows[0]["VOYAGE"].ToString();
                    }
                }
            }

        }

    }
}