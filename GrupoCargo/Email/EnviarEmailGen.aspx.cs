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
namespace GrupoCargo.Email
{
    public partial class EnviarEmailGen : System.Web.UI.Page
    {
        private NGEmail ngemail = new NGEmail();
        GeneralDAO gendao = new GeneralDAO();
        FilemailDTO filemail = new FilemailDTO();
        List<string> arrayAr = new List<string>();

        RadTextBox Rtxtpara = new RadTextBox();
        RadTextBox Rtxtcopia = new RadTextBox();

        string empresa = "";
        string valuecolor = "";


        public List<string> arrayArch
        {
            get { return arrayAr; }
            set { arrayAr = value; }
        }



        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Persona"] == null)
            {
                RLblMensaje.ForeColor = System.Drawing.Color.Red;
                RLblMensaje.Text = "";
                Imgcompleta.Visible = false;
                RadNotificationMensajesgrd.ContentIcon = "warning";
                RadNotificationMensajesgrd.Text = "Su Sesión a caducado han pasado más de 2 Horas de inactividad por seguridad vuelva a ingresar";
                RadNotificationMensajesgrd.Show();

                return;
            }
            else
            {
                empresa= Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));
                valuecolor = ConfigurationManager.AppSettings[empresa];
                var valskin = ConfigurationManager.AppSettings[empresa + "Menu"];

                string skin = "Default";
                if (valskin != null)
                {
                    skin = ConfigurationManager.AppSettings[empresa + "Menu"];
                }

                REditmensaje.Skin = skin;
                h3cabeza.Style.Add("background-color", valuecolor);

                BtnEnviar.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);
                BtnActualizarContr.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);



                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                if (persona.contrasenacorreo == null)
                {
                    RadNotificationMensajesgrd.ContentIcon = "warning";
                    RadNotificationMensajesgrd.Text = "Primero debe registrar su contraseña de Outlook para poder enviar Correos";
                    RadNotificationMensajesgrd.Show();
                    BtnActualizarContr.Text = "Registrar Contraseña Outlook";
                    BtnEnviar.Visible = false;
                    Btnguardacontasen.Focus();
                }


                string[] imagepath = { "~/Images" };
                REditmensaje.ImageManager.UploadPaths = imagepath;
                REditmensaje.ImageManager.ViewPaths = imagepath;
                REditmensaje.ImageManager.DeletePaths = imagepath;

                RadGrvconsulta.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml("#00869E");// Color.CadetBlue;

                if (!IsPostBack)
                {
                    if (!string.IsNullOrEmpty(Request.QueryString["DOCUMEN"]) || !string.IsNullOrEmpty(Request.QueryString["DOCUMEN"]))
                    {
                        Cargagrilla();
                    }
                }
                if (RadGrvconsulta.Items.Count == 0)
                {
                    RadGrvconsulta.Visible = false;
                }

                RadGrvconsulta.AlternatingItemStyle.Height = Unit.Pixel(10);
                Rtxtpara.Text = "";

                GeneralDAO genraldat = new GeneralDAO();
                DataSet DS = new DataSet();
                string query = "select   NombreContacto +' '+ Apellido+' < '+Email+' >' as Nombre ,EMail from contacto where  Email<>''";
                DS = genraldat.ConsulvalCRM(query, empresa);
                RacPara.DataSource = DS;
                Raccopia.DataSource = DS;
            }
        }


        protected void BtnEnviar_Click(object sender, EventArgs e)
        {

            if (Session["Persona"] == null)
            {
                RLblMensaje.ForeColor = System.Drawing.Color.Red;
                RLblMensaje.Text = "";
                Imgcompleta.Visible = false;
                RadNotificationMensajesgrd.ContentIcon = "warning";
                RadNotificationMensajesgrd.Text = "Su Sesión a caducado han pasado más de 2 Horas de inactividad por su seguridad vuelva a ingresar";
                RadNotificationMensajesgrd.Show();
                return;
            }
            else
            {

                string para = "";
                List<string> correos = new List<string>();
                string copia = "";
                string separ = "";

                //Organiza los correros principales
                if (RacPara.Entries.Count > 0)
                {
                    
                    foreach (AutoCompleteBoxEntry val in RacPara.Entries)
                    {
                        if (val.Value == "")
                        {
                            int iniindex = val.Text.IndexOf("<");
                            int finindex = val.Text.LastIndexOf(">");
                            int iniciar = finindex - iniindex;
                            string email = "";
                            if (iniciar > 0)
                            {
                                email = val.Text.Substring(iniindex + 1, iniciar - 1);
                            }
                            else
                            {
                                email = val.Text.Trim();
                            }

                            correos.Add(email.Trim());

                            para += separ + email.Trim();
                        }
                        else
                        {
                            int iniindex = val.Value.IndexOf("<");
                            int finindex = val.Value.LastIndexOf(">");
                            int iniciar = finindex - iniindex;
                            string email = "";
                            if (iniciar > 0)
                            {
                                email = val.Value.Substring(iniindex + 1, iniciar - 1);
                            }
                            else
                            {
                                email = val.Value.Trim();
                            }

                            correos.Add(val.Value.Trim());
                            para += separ + val.Value.Trim();
                        }

                        separ = ",";
                    }
                }
                separ = "";


                //Organiza los correros a copiar
                if (Raccopia.Entries.Count > 0)
                {
                    foreach (AutoCompleteBoxEntry val in Raccopia.Entries)
                    {
                        if (val.Value == "")
                        {
                            int iniindex = val.Text.IndexOf("<");
                            int finindex = val.Text.LastIndexOf(">");
                            int iniciar = finindex - iniindex;
                            string email = "";
                            if (iniciar > 0)
                            {
                                email = val.Text.Substring(iniindex + 1, iniciar - 1);
                            }
                            else
                            {
                                email = val.Text.Trim();
                            }

                            copia += separ + email.Trim();
                        }
                        else
                        {
                            int iniindex = val.Value.IndexOf("<");
                            int finindex = val.Value.LastIndexOf(">");
                            int iniciar = finindex - iniindex;
                            string email = "";
                            if (iniciar > 0)
                            {
                                email = val.Value.Substring(iniindex + 1, iniciar - 1);
                            }
                            else
                            {
                                email = val.Value.Trim();
                            }
                            copia += separ + email.Trim();
                        }
                        separ = ",";
                    }
                }
                string mensajenvio = "";
            

                //enviar correos
                try
                {
                    arrayArch = cargararchivo();
                    UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                    List<string> attac = new List<string>();
                    string suject = Rtxtasunto.Text;
                    string serverIp = ConfigurationManager.AppSettings["mailServer"];

                    string mensaje = REditmensaje.Content.Replace("/Images/", "http://ulsnet.ulscargo.com/Images/");
                    string contrasena = DesEncriptar(persona.contrasenacorreo);
                    System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
                    copia = copia != "" ? copia + "," + persona.usuarioCorreo.Trim() : persona.usuarioCorreo.Trim();
                    //mensajenvio = ngemail.sendMailHtmlexchage(persona.usuarioCorreo.Trim(), para, copia, suject.Trim(), mensaje, arrayArch, serverIp, contrasena.Substring(8));
                    mensajenvio = ngemail.SendMailSmtp(persona.usuarioCorreo.Trim(), correos, copia, suject.Trim(), mensaje, arrayArch, serverIp, contrasena.Substring(8));


                    if (mensajenvio.Equals(string.Empty) || mensajenvio.Contains("Correos no enviados, verificar"))
                    {

                        if (!string.IsNullOrEmpty(Request.QueryString["DOCUMEN"]) || !string.IsNullOrEmpty(Request.QueryString["DOCUMEN"]))
                        {
                            DateTime now = DateTime.Now;

                            //empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));

                            filemail.DOCUMEN = Convert.ToString(Request.QueryString["DOCUMEN"].Replace("'", ""));
                            filemail.NUMERO = Convert.ToString(Request.QueryString["NUMERO"].Replace("'", ""));
                            filemail.NUM_ITEM = 0;
                            filemail.PARA = para;
                            filemail.COPIA = copia;
                            filemail.MENSAJE = REditmensaje.Content;
                            filemail.OBSERVA = Rtxtobservacion.Text;
                            filemail.ASUNTO = suject;
                            filemail.FECHA = DateTime.Now;
                            filemail.BLOQUEAR = 0;
                            filemail.MENS_HTM = REditmensaje.Content;
                            filemail.EMPRESA = empresa;

                            gendao.InsertEmailFile(filemail);

                        }
                        Cargagrilla();

                        RLblMensaje.ForeColor = System.Drawing.ColorTranslator.FromHtml("#339933");
                        RLblMensaje.Text = $"El Correo fue enviado con Exito! \n {mensajenvio}";
                        Imgcompleta.Visible = true;
                    }
                    else
                    {
                        RLblMensaje.ForeColor = System.Drawing.Color.Red;
                        RLblMensaje.Text = "No fue posible enviar el/los Correos al destinatario, revise la información! " + mensajenvio;
                        Imgcompleta.Visible = false;
                    }
                }
                catch
                {
                    RLblMensaje.ForeColor = System.Drawing.Color.Red;
                    RLblMensaje.Text = "No fue posible guardar la información por favor revise los datos ingresados!";
                    Imgcompleta.Visible = false;
                }

            }
        }

        protected void RadGrvconsulta_SelectedIndexChanged(object sender, EventArgs e)
        {
            var dataItem = RadGrvconsulta.SelectedItems[0] as Telerik.Web.UI.GridDataItem;
            if (dataItem != null)
            {
                var seppara = dataItem["PARA"].Text.Trim().Split(',');
                foreach (string i in seppara)
                {
                    RacPara.Entries.Add(new AutoCompleteBoxEntry(i, i));
                }

                var sepcopia = dataItem["COPIA"].Text.Trim().Split(',');
                foreach (string i in sepcopia)
                {
                    Raccopia.Entries.Add(new AutoCompleteBoxEntry(i, i));
                }

                Rtxtobservacion.Text = dataItem["OBSERVA"].Text;
                Rtxtasunto.Text = dataItem["ASUNTO"].Text;
                RadTextBox txtmensaj = (RadTextBox)dataItem.FindControl("RadTxtMensaje");
                REditmensaje.Content = txtmensaj.Text;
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

        void Cargagrilla()
        {
            string docu = Request.QueryString["DOCUMEN"];
            string num = Request.QueryString["NUMERO"];
            string empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));
            if (docu != null && num != null)
            {
                GeneralDAO genraldat = new GeneralDAO();
                DataSet DS = new DataSet();
                DS = genraldat.Consulval("SELECT  NUM_ITEM, PARA, COPIA,MENSAJE, OBSERVA, ASUNTO, FECHA FROM FILEMAIL" + " WHERE  DOCUMEN=" + Convert.ToString(Request.QueryString["DOCUMEN"]) + " AND " + " NUMERO=" + Convert.ToString(Request.QueryString["NUMERO"]), empresa);
                RadGrvconsulta.DataSource = DS;
                RadGrvconsulta.DataBind();
            }
        }

        protected List<string> cargararchivo()
        {
            var cod = Request.QueryString["CODIGO"];

            List<string> arry = new List<string>();
            String rootPath = Server.MapPath("~");
            var files = RadAsyncUpadjun.UploadedFiles;
            if (cod != null)
            {
                foreach (UploadedFile file in files)
                {
                    try
                    {
                        string sourcePath = @"C:\windows\Temp";
                        //string sourcePath = System.Configuration.ConfigurationManager.AppSettings["RutaArchivosExcel"];
                        string targetPath = "";
                        switch (empresa)
                        {
                            case "ULS":
                                targetPath = ConfigurationManager.AppSettings["RutaDocFileULS"];
                                break;
                            case "BVL":
                                targetPath = ConfigurationManager.AppSettings["RutaDocFileBVL"];
                                break;
                            case "OVS":
                                targetPath = ConfigurationManager.AppSettings["RutaDocFileOVS"];
                                break;
                            case "KEY":
                                targetPath = ConfigurationManager.AppSettings["RutaDocFileKEY"];
                                break;
                        }

                        string ncarpeta = Convert.ToString(Request.QueryString["CODIGO"]).Replace("'", "");
                        targetPath = rootPath + targetPath;
                        string sourceFile = System.IO.Path.Combine(sourcePath, file.FileName);
                        string destFile = System.IO.Path.Combine(targetPath + ncarpeta, file.FileName);

                        
                        //FileStream tmpFile = (FileStream)file.InputStream;

                        if (!System.IO.Directory.Exists(targetPath + ncarpeta))
                        {
                            System.IO.Directory.CreateDirectory(targetPath + ncarpeta);
                        }

                        //System.IO.File.Copy(tmpFile.Name, destFile, true);
                        //tmpFile.Close();
                        file.SaveAs(destFile);
                        arry.Add(destFile);
                    }
                    catch(Exception ex)
                    {
                        RadNotificationMensajesgrd.Show(ex.Message);
                    }
                }
            }
            else
            {
                foreach (UploadedFile file in files)
                {
                    FileStream tmpFile = (FileStream)file.InputStream;
                    arry.Add(tmpFile.Name);
                }
            }
            return arry;
        }


        protected string Encriptar(string cadenaAencriptar)
        {
            string result = string.Empty;
            byte[] encryted = System.Text.Encoding.Unicode.GetBytes(cadenaAencriptar);
            result = Convert.ToBase64String(encryted);
            return result;
        }


        /// Esta función desencripta la cadena que le envíamos en el parámentro de entrada.
        protected string DesEncriptar(string cadenaAdesencriptar)
        {
            string result = string.Empty;
            byte[] decryted = Convert.FromBase64String(cadenaAdesencriptar);

            //result = System.Text.Encoding.Unicode.GetString(decryted, 0, decryted.ToArray().Length);
            result = System.Text.Encoding.Unicode.GetString(decryted);
            return result;
        }

        protected void Btnguardacontasen_Click(object sender, EventArgs e)
        {
            if (Rtxtcotrasena.Text != "")
            {
                string contraseña = Encriptar("ulscargo" + Rtxtcotrasena.Text);            
                GeneralDAO genraldat = new GeneralDAO();

                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

                object result = genraldat.ActualizaDatos("usuario", "contrasenacorreo='" + contraseña + "'", "numeroIdentificacion='" + persona.numeroIdentificacion.Trim() + "'", "ULS");


                if (result != null)
                {
                    RLblMensaje.Text = "";
                    //se debe volver a carga la infoamacion
                    UsuarioDTO personalg = new UsuarioDTO();
                    personalg.contrasena = persona.contrasena;
                    personalg.contrasenacorreo = result.ToString();
                    personalg.idTipoIdentificacion = persona.idTipoIdentificacion;
                    personalg.idUsuario = personalg.idUsuario;
                    personalg.numeroIdentificacion = persona.numeroIdentificacion;
                    personalg.usuario = persona.usuario;
                    personalg.usuarioCorreo = persona.usuarioCorreo;
                    personalg.estado = persona.estado;
                    personalg.intentos = persona.intentos;
                    Session["Persona"] = personalg;


                    RadNotificationMensajesgrd.ContentIcon = "ok";
                    RadNotificationMensajesgrd.AutoCloseDelay = 1200;
                    RadNotificationMensajesgrd.Text = "Informacion Registrada con Exito";
                    RadNotificationMensajesgrd.Show();
                    BtnActualizarContr.Text = "Actualizar Contraseña Outlook";
                    BtnEnviar.Visible = true;
                    string scrptclose = @"function closeRadWindow() {
                    var radwindow = $find('<%=RWActualiza.ClientID %>');
                    radwindow.close;

                }";

                    Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "closeRadWindow()", scrptclose, true);
                }
            }
        }

        protected void RadGrvconsulta_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            string docu = Request.QueryString["DOCUMEN"];
            string num = Request.QueryString["NUMERO"];
            string empresa = Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", ""));
            if (docu != null && num != null)
            {
                GeneralDAO genraldat = new GeneralDAO();
                DataSet DS = new DataSet();
                DS = genraldat.Consulval("SELECT  NUM_ITEM, PARA, COPIA,MENSAJE, OBSERVA, ASUNTO, FECHA FROM FILEMAIL" + " WHERE  DOCUMEN=" + Convert.ToString(Request.QueryString["DOCUMEN"]) + " AND " + " NUMERO=" + Convert.ToString(Request.QueryString["NUMERO"]), empresa);
                RadGrvconsulta.DataSource = DS;
            }
        }
    }
}
