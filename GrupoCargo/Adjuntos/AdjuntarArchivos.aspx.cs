using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.Web.UI;
using System.IO;
using System.Collections;
using System.Data.SqlClient;
using Telerik.Web.UI.Notification;
using GrupoCargo.GeneralDao;

namespace GrupoCargo.Adjuntos
{
    public partial class AdjuntarArchivos : System.Web.UI.Page
    {

        string empresa = "";
        string valuecolor = "";
        GeneralDAO genraldat = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {            
            if (Request.QueryString["nombreruta"] == "RecFactProveedor")
            {
                TipoDoc.Visible = false;
                Label17.Visible = false;
            }
            if (Session["Persona"] == null)
            {
                Uri uri = new Uri(HttpContext.Current.Request.Url.AbsoluteUri);
                string baseUrl = uri.GetLeftPart(UriPartial.Authority);
                Response.Redirect(baseUrl);
            }
            else
            {
                empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));
                valuecolor = ConfigurationManager.AppSettings[empresa];
                var valskin = ConfigurationManager.AppSettings[empresa + "Menu"];
                string skin = "Default";
                if (valskin != null)
                {
                    skin = ConfigurationManager.AppSettings[empresa + "Menu"];
                }                                
                h3cabeza.Style.Add("background-color", valuecolor);   
                if (!IsPostBack)
                {
                   
                } 
            } 

        }
       
        protected void RadGrvconsulta_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is Telerik.Web.UI.GridDataItem)
            {
                Telerik.Web.UI.GridDataItem item = (Telerik.Web.UI.GridDataItem)e.Item;
                item.Height = Unit.Pixel(10);
            }
        }      
        
        protected bool ValidarPlanilla(string tipoDoc, string numPlanilla, string empresa)
        {
            if(!empresa.Equals("LCH"))
                return true;

            if(!tipoDoc.Equals("103") && !tipoDoc.Equals("104") && !tipoDoc.Equals("106"))
                return true;

            if(!numPlanilla.Equals(string.Empty) && !numPlanilla.Equals(null))
                return true;

            return false;
        }


        protected void BtnAdjuntar_Click(object sender, EventArgs e)
        {          
            if (Request.QueryString["nombreruta"] == "RecFactProveedor")
            {
                List<string> arry = new List<string>();        
                string NombreRuta = ConfigurationManager.AppSettings["RutaFacturasProveedor"];
                string ruta = NombreRuta + @"\" + empresa + @"\";
                String rootPath = Server.MapPath("~");
                if (FileUploadControl.HasFile)
                {
                    string nombreFactura = Convert.ToString(Request.QueryString["nombrefactura"]);
                    string filename = Path.GetFileName(FileUploadControl.FileName);
                    string extension = Path.GetExtension(FileUploadControl.FileName);
                    filename = nombreFactura+extension;           
                    string sourcePath = @"C:\windows\temp";
                    string targetPath = ruta;// ConfigurationManager.AppSettings[CargaArchivo];                   
                    targetPath = rootPath + targetPath;
                    string sourceFile = System.IO.Path.Combine(sourcePath, FileUploadControl.FileName);
                    string destFile = System.IO.Path.Combine(targetPath , filename);
                    if (!System.IO.Directory.Exists(targetPath))
                    {
                        System.IO.Directory.CreateDirectory(targetPath);
                    }
                    FileUploadControl.SaveAs(destFile);
                    arry.Add(destFile);
                    TipoDoc.SelectedValue = "";
                    string script = "window.close();";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "closewindows", script, true);
                    notificacion("Archivo adjunto correctamente!!", "Ok", "ok");
                }
            }
            else
            {
                string sql;
                string cod = Convert.ToString(Request.QueryString["CODIGO"]);
                int ifs;
                empresa = Convert.ToString(Request.QueryString["EMPRESA"]);
                string numero = Convert.ToString(Request.QueryString["NUMERO"]);
                if (!string.IsNullOrEmpty(numero))
                {
                    numero = numero.Replace("'", "");
                    DataSet DSwbl = new DataSet();   
                    sql = "SELECT CODIGO,BL_HIJO FROM FILECAB WHERE NUMERO = '" + numero + "'";
                    DSwbl = genraldat.ConsultQuery(sql, empresa);
                    string ruta = "";
                    string NombreRuta = ConfigurationManager.AppSettings["RutaArchivosFile"];
                    ruta = "DATOS" + empresa + @"\" + NombreRuta + @"\";
                    List<string> arry = new List<string>();
                    String rootPath = Server.MapPath("~");
                    int validar = DSwbl.Tables[0].Rows.Count;
                    if (TipoDoc.SelectedValue != "")
                    {
                        string codigo = TipoDoc.SelectedValue;
                        string planilla = rtxtPlanilla.Text == null ? "" : rtxtPlanilla.Text;
                        if (ValidarPlanilla(codigo, planilla, empresa))
                        {
                            if (validar > 0)
                            {
                                if (FileUploadControl.HasFile)
                                {
                                    string nombre = TipoDoc.Text;
                                    string filename = Path.GetFileName(FileUploadControl.FileName);
                                    cod = DSwbl.Tables[0].Rows[0]["CODIGO"].ToString().Trim().Replace("'", "");
                                    string blHijo = DSwbl.Tables[0].Rows[0]["BL_HIJO"].ToString().Trim().Replace("'", "");
                                    genraldat.ActualizarAdjuntos(numero, empresa);
                                    sql = "SELECT IFS FROM FILECAB WHERE NUMERO = '" + numero + "'";
                                    DSwbl = genraldat.ConsultQuery(sql, empresa);
                                    validar = DSwbl.Tables[0].Rows.Count;
                                    if (validar > 0)
                                    {
                                        ifs = Convert.ToInt32(DSwbl.Tables[0].Rows[0]["IFS"].ToString().Trim());
                                        if (ifs == 1)
                                        {                                          
                                            string fechaNombre = DateTime.Now.ToString("dd-MM-yy hh:mm:ss").Replace(":", "");
                                            filename = codigo + " " + nombre + " " + fechaNombre + " " + filename;
                                            string sourcePath = @"C:\windows\temp";
                                            string targetPath = ruta;// ConfigurationManager.AppSettings[CargaArchivo];
                                            string ncarpeta = cod.Trim();//Convert.ToString(Request.QueryString["CODIGO"]).Replace("'", "");
                                            if (empresa.Equals("LCH") || empresa.Equals("KNN"))
                                                ncarpeta = ncarpeta + @"\" + blHijo;
                                            targetPath = rootPath + targetPath;
                                            string sourceFile = System.IO.Path.Combine(sourcePath, FileUploadControl.FileName);
                                            string destFile = System.IO.Path.Combine(targetPath + ncarpeta, filename);
                                            string base64 = Convert.ToBase64String(FileUploadControl.FileBytes);


                                            ARCHIVOS_FILE archivo = new ARCHIVOS_FILE
                                            {
                                                RutaArchivo = destFile.Trim(),
                                                NombreArchivo = filename.Trim(),
                                                NombreCopia = planilla.Trim(),
                                                Codigo = codigo.Trim(),
                                                File = cod.Trim(),
                                                Hbl = blHijo.Trim(),
                                                Extension = Path.GetExtension(destFile),
                                                FechaCargue = DateTime.Now,
                                                FechaCopia = Convert.ToDateTime("1900-01-01"),
                                                Copiado = false,
                                                Base64 = base64
                                            };

                                            if (!Directory.Exists(targetPath + ncarpeta))
                                            {
                                                Directory.CreateDirectory(targetPath + ncarpeta);
                                            }

                                            FileUploadControl.SaveAs(destFile);
                                            arry.Add(destFile);
                                            genraldat.InsGeneralObj(archivo, "SP_InsertarArchivoFile");
                                            archivo = null;
                                            TipoDoc.SelectedValue = "";
                                            string script = "window.close();";
                                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "closewindows", script, true);
                                            notificacion("Archivo adjunto correctamente!!", "Ok", "ok");
                                        }
                                        else
                                        {
                                            notificacion("El archivo no se adjuntó!!", "Validar datos", "warning");
                                        }
                                    }
                                    else
                                    {
                                        notificacion("No se encuentra información del FILE!!", "Validar datos", "warning");
                                    }
                                }
                            }
                            else
                            {
                                notificacion("No se encuentra información del FILE!!", "Validar datos", "warning");
                            }
                        }
                        else
                        {
                            notificacion("Debe ingresar el número de planilla", "Validar datos", "warning");
                        }
                    }
                    else
                    {
                        notificacion("Debe elegir el tipo de documento!!", "Validar datos", "warning");
                    }
                }
                else
                {
                    notificacion("No se encuentra información del FILE!!", "Validar datos", "warning");
                }
            }
        }
        public void Cargalista(string Campoid, string Camponombre, string ntabla, RadComboBox rcombo, string where)
        {
            string sqlSelectCommand = "";

            sqlSelectCommand = "SELECT  " + Campoid + "," + Camponombre + "  from [" + ntabla + "] ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            rcombo.Items.Clear();
            foreach (DataRow dataRow in dataTable.Rows)
            {
                RadComboBoxItem item = new RadComboBoxItem();
                item.Text = (string)dataRow[Camponombre];
                item.Value = dataRow[Campoid].ToString().Trim();
                rcombo.Items.Add(item);
                item.DataBind();
            }
        }       
      
        protected void ItemsRequested(object sender, EventArgs e)
        {
            Cargalista("Codigo", "Documento", "Tipos_Documentos_file", TipoDoc, "");
        }

        protected void RadAsyncUpload1_FileUploaded(object sender, EventArgs e)
        {
            //RadAsyncUpadjun1.Visible = false;
        }

        protected void notificacion(string mensaje,string titulo,string contentIcon)
        {
            RadNotificationMensajesgrd.Animation = NotificationAnimation.Slide;
            RadNotificationMensajesgrd.Title = titulo;
            RadNotificationMensajesgrd.ContentIcon = contentIcon;
            RadNotificationMensajesgrd.Text = mensaje;
            RadNotificationMensajesgrd.Show(mensaje);
        }


   
       

    }
}
