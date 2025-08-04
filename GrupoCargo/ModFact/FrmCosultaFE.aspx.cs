using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.Web.UI;
using System.Data;
using System.Configuration;
using System.Text;
using System.Xml;
using System.IO;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Net;

namespace GrupoCargo.ModFact
{
    public partial class FrmCosultaFE : System.Web.UI.Page
    {
        string wruta = ConfigurationManager.AppSettings["rutafacelectro"];
        List<string> arrayAr = new List<string>();
        private GeneralDAO genraldat;
        string empresa = "";
        private NGEmail ngemail = new NGEmail();

        public List<string> arrayArch
        {
            get { return arrayAr; }
            set { arrayAr = value; }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            string val = ConfigurationManager.AppSettings[empresa];
            RGFactElectr.MasterTableView.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(val);

            panelcabezagen.Style.Add("background-color", val);

            Page.Title = empresa;

            if (IsPostBack == false)
            {
                RGFactElectr.MasterTableView.FilterExpression = "[ESTADO] LIKE \'%Fallo%\'";
                GridColumn column = RGFactElectr.MasterTableView.GetColumnSafe("ESTADO");
                column.CurrentFilterFunction = GridKnownFunction.Contains;
                column.CurrentFilterValue = "FalloEnvio";

                RGFactElectr.Rebind();
                RGDocumentos.Rebind();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            string estado = "";

            for (int i = 0; i < RGFactElectr.MasterTableView.Items.Count; i++)
            {
                GridDataItem dataItem = RGFactElectr.MasterTableView.Items[i];
                DataRowView dt = (DataRowView)dataItem.DataItem;
                if (dt != null)
                {
                    for (int j = 0; j < dt.DataView.Table.Columns.Count; j++)
                    {
                        string nomColumna = dt.DataView.Table.Columns[j].ColumnName;
                        string dato = dt[j].ToString();
                        if (nomColumna == "ESTADO")
                        {
                            estado = dato;
                        }
                        //if (nomColumna == "ACTIVAR")
                        //{
                        //    activar = dato;
                        //}

                    }
                    RadCheckBox ChekedSelect = (RadCheckBox)RGFactElectr.MasterTableView.Items[i].Cells[0].FindControl("CheckBox1");
                    if (estado == "EXITOSA" || estado == "")
                    {
                        ChekedSelect.Checked = true;
                        ChekedSelect.Enabled = false;
                    }
                    else
                    {
                        ChekedSelect.Checked = false;
                        ChekedSelect.Enabled = true;
                    }
                }
                else
                {
                    
                }
            }
        }

        protected void cboDocumento_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            //DataSet DS = new DataSet();
            //DS = genraldat.ConsultGen("DOCUMENT", "top(10) DOCUMENTO, DOC_DESCRI", empresa);
            //cboDocumento.DataSource = DS;
            //cboDocumento.DataTextField = "DOC_DESCRI";
            //cboDocumento.DataValueField = "DOCUMENTO";
            //cboDocumento.DataBind();
        }

        protected void ActualizarCorreo(string factura, string documento)
        {
            try
            {
                string filtro = $"NUM_FAC='{ factura}' and DOCUMENTO='{documento}'";
                genraldat.ActualizaDatosFile("FACB_ELECTR", "CORREO_ENVIADO=0,PDF_FAC=NULL", filtro, empresa);
                RadNotiMsj.Show("Correo actualizado exitosamente");

            }
            catch (Exception e)
            {
                RadNotiMsj.Show("Correo actualizado exitosamente");
            }
        }

        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            RadCheckBox chkbx = (RadCheckBox)sender;
            GridDataItem item = (GridDataItem)chkbx.NamingContainer;
            int prueba = 1;
            double conversion = prueba;
            string factura = (string)item.GetDataKeyValue("NUM_FAC");
            string documento = (string)item.GetDataKeyValue("DOCUMENTO");
            // to get the CheckBox value 
            bool? checkValue = chkbx.Checked;
            string condicion = "NUM_FAC=" + factura + " and DOCUMENTO='" + documento + "'";
            genraldat.ActualizaDatos("FACB_ELECTR", "ccufe='',CtextoQR='',cEstadoDoc='',NOMBRE_FACE = NULL,FECH_FAC=GETDATE(),Nenviada=0, PDF_FAC=NULL, CORREO_ENVIADO=0", condicion, empresa);
            CargarGrilla();
        }

        protected void RGFactElectr_ItemCommand(object sender, GridCommandEventArgs e)
        {

            string XML_FACa = "";

            if (e.CommandName == "PDF")
            {
                GridDataItem item = (GridDataItem)e.Item;
                string Estado = item["ESTADO"].Text;
                string wDcto = item["DOCUMENTO"].Text;

                LinkButton link = item.FindControl("LinkButton1") as LinkButton;

                if (link != null && Estado==string.Empty)
                {
                    Estado = link.Text; 
                                               
                }

                if (Estado == "EXITOSA")
                {
                    //string filename = string.Format("{0}.{1}", "FACTURA" + item.GetDataKeyValue("FACTURA").ToString().Trim(), "pdf");
                    //byte[] PDF = (byte[])item.GetDataKeyValue("PDF_FAC");
                    //Response.Buffer = true;
                    //Response.Charset = "";
                    //Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    //Response.ContentType = "application/pdf";
                    //Response.AddHeader("content-disposition", "attachment;filename=" + filename);

                    //Response.BinaryWrite(PDF);
                    //// Response.End();
                    try
                    {
                        string filename = string.Format("{0}.{1}", "FACTURA" + item.GetDataKeyValue("FACTURA").ToString().Trim(), "pdf");
                        //byte[] PDF = (byte[])item.GetDataKeyValue("PDF_FAC");
                        //string numeroFactura = (string)item.GetDataKeyValue("NUM_FAC");
                        //string wdoc = item["DOCUMENTO"].Text;
                        string wnum = item.GetDataKeyValue("FACTURA").ToString().Trim();
                        string wpath = wruta + empresa + @"\Generados\";

                        byte[] PDF;

                        if (wDcto == "CU" || wDcto == "NC" || wDcto == "DU" || wDcto == "ND")
                        {
                            PDF = GetCrearBinaty(wpath + wDcto + wnum + ".pdf");
                        }
                        else
                        {
                            PDF = GetCrearBinaty(wpath + wnum + ".pdf");
                        }

                        if (PDF != null)
                        {
                            Response.Buffer = true;
                            Response.Charset = "";
                            Response.Cache.SetCacheability(HttpCacheability.NoCache);
                            Response.ContentType = "application/pdf";
                            Response.AddHeader("content-disposition", "attachment;filename=" + filename);
                            Response.BinaryWrite(PDF);
                        }
                        else
                            RadNotiMsj.Show("No se encuentra la factura");
                    }
                    catch (Exception ex)
                    {
                        RadNotiMsj.Show("Error al descargar la factura: " + ex.Message);
                    }

                }
            }
            else if (e.CommandName== "SelectRow")
            {
                GridDataItem item = (GridDataItem)e.Item;
                string Estado = item["ESTADO"].Text;
                string wDcto = item["DOCUMENTO"].Text;
                string numeroFactura = (string)item.GetDataKeyValue("NUM_FAC");
                string nombreArchivo = "resultado" + numeroFactura.Trim() + ".xml";
                string wpath = wruta + empresa + @"\Generados\";
                string FileFactura = wpath + nombreArchivo;
                XmlDocument XmlFact = new XmlDocument();
                XmlFact.Load(FileFactura);
                string Error = XmlFact.GetElementsByTagName("b:ErrorMessage").Item(0).InnerText;
                string statusDescription = XmlFact.GetElementsByTagName("b:StatusDescription").Item(0).InnerText;
                RadNotiMsj.Show($"Error: {Error} StatusDescription:{statusDescription}");
            }
            else if (e.CommandName == "XML")
            {
                GridDataItem item = (GridDataItem)e.Item;
                string Estado = item["ESTADO"].Text;
                string wDcto = item["DOCUMENTO"].Text;

                string filename = string.Format("{0}.{1}", "FACTURAXML" + item.GetDataKeyValue("NOMBRE_FACE").ToString().Trim(), "xml");
                string wnombrearchivo = item.GetDataKeyValue("NOMBRE_FACE").ToString().Trim();
                string wpath = wruta + empresa + @"\Generados\";
                byte[] XML = GetCrearBinaty(wpath + wnombrearchivo + ".xml");
                XML_FACa = Encoding.ASCII.GetString(XML);
                Response.Buffer = true;
                Response.Charset = "";

                Response.ContentType = "text / xml";
                Response.ContentEncoding = Encoding.UTF8;
                Response.ContentEncoding = Encoding.UTF32;
                Response.ContentType = "text / xml; charset = utf-8";
                Response.ContentType = "text / xml; charset = utf-32";

                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                // Response.ContentType = "application/xml";
                Response.AddHeader("content-disposition", "attachment;filename=" + filename);
                Response.BinaryWrite(XML);
                Response.End();
            }

            else if (e.CommandName == "RESULTADO")
            {
                GridDataItem item = (GridDataItem)e.Item;
                string Estado = item["ESTADO"].Text;
                string wDcto = item["DOCUMENTO"].Text;

                string numeroFactura = (string)item.GetDataKeyValue("NUM_FAC");
                string nombreArchivo = "resultado" + numeroFactura.Trim() + ".xml";
                string wpath = wruta + empresa + @"\Generados\";
                string FileFactura = wpath + nombreArchivo;
                XmlDocument XmlFact = new XmlDocument();
                try
                {
                    XmlFact.Load(FileFactura);
                    string Error = XmlFact.GetElementsByTagName("b:ErrorMessage").Item(0).InnerText;
                    string statusDescription = XmlFact.GetElementsByTagName("b:StatusDescription").Item(0).InnerText;
                    string statusMessage = XmlFact.GetElementsByTagName("b:StatusMessage").Item(0).InnerText;

                    if (Error != "")
                    {                
                        RadNotiMsj.Show($"Error:{Error} StatusDescription:{statusDescription} StatusMessage:{statusMessage}");
                    }
                }
                catch (Exception ex)
                {
                    RadNotiMsj.Show($"Error al abrir el archivo: {ex.Message}");
                }

            }

            else if (e.CommandName == "RESULTADO_DS")
            {
                GridDataItem item = (GridDataItem)e.Item;
                string Estado = item["ESTADO"].Text;
                string wDcto = item["DOCUMENTO"].Text;

                string numeroFactura = (string)item.GetDataKeyValue("NUM_FAC");
                string nombreArchivo = "resultado_Ds" + numeroFactura.Trim() + ".xml";
                string wpath = wruta + empresa + @"\Generados\";
                string FileFactura = wpath + nombreArchivo;
                XmlDocument XmlFact = new XmlDocument();
                try
                {
                    XmlFact.Load(FileFactura);
                    string Error = XmlFact.GetElementsByTagName("b:ErrorMessage").Item(0).InnerText;
                    string statusDescription = XmlFact.GetElementsByTagName("b:StatusDescription").Item(0).InnerText;
                    string statusMessage = XmlFact.GetElementsByTagName("b:StatusMessage").Item(0).InnerText;
                    if (Error != "")
                    {
                        RadNotiMsj.Show($"Error:{Error} StatusDescription:{statusDescription} StatusMessage:{statusMessage}");                        
                    }
                }
                catch (Exception)
                {
                    RadNotiMsj.Show("No se encuentra el archivo");
                }
            }
            else if (e.CommandName == "ENVIAR")
            {

                GridDataItem item = (GridDataItem)e.Item;
                //string Estado = item["ESTADO"].Text;
                string factura = item["FACTURA"].Text;
                string wDcto = item["DOCUMENTO"].Text;

                ActualizarCorreo(factura, wDcto);
            
            }
        }
     

        private static byte[] GetCrearBinaty(string filePath)
        {
            if (File.Exists(filePath))
            {
                FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                BinaryReader reader = new BinaryReader(stream);

                byte[] Binary = reader.ReadBytes((int)stream.Length);

                reader.Close();
                stream.Close();

                return Binary;
            }
            else
            {
                return null;
            }
        }

        protected void rd_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.ID == "rd_facElectr")
            {
                rd_docSoporte.Checked = false;
                RGFactElectr.Visible = true;
                RGDocumentos.Visible = false;
            }
            else
            {
                rd_facElectr.Checked = false;
                RGFactElectr.Visible = false;
                RGDocumentos.Visible = true;
            }

        }

        protected string DesEncriptar(string cadenaAdesencriptar)
        {
            string result = string.Empty;
            byte[] decryted = Convert.FromBase64String(cadenaAdesencriptar);

            //result = System.Text.Encoding.Unicode.GetString(decryted, 0, decryted.ToArray().Length);
            result = System.Text.Encoding.Unicode.GetString(decryted);
            return result;
        }


        protected void Page_Init(object sender, EventArgs e)
        {
            RdteFECH_FACI.SelectedDate = DateTime.Now.AddMonths(-1);
            RdteFECH_FACF.SelectedDate = DateTime.Now;
        }

        protected void RGFactElectr_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            DateTime FECHAI = RdteFECH_FACI.SelectedDate.Value;
            DateTime FECHAF = RdteFECH_FACF.SelectedDate.Value;



            string enviado = "";
            if (RchkEnviado.Checked == true)
            {
                enviado = "AND  (ESTADO='EXITOSA')";
            }

            DataSet DS = new DataSet();
            DataSet DS2 = new DataSet();
            genraldat = new GeneralDAO();
            //string FROM = @"(SELECT fe.NOMBRE_FACE, DOC_DESCRI AS DESCRIPCION,FE.DOCUMENTO,FE.PREFIJO, NUM_FAC AS FACTURA, FECH_FAC AS FECHA, cEstadoDoc AS ESTADO, CASE WHEN(RECHAZO = 0)THEN 'SI' WHEN(RECHAZO = 1) THEN 'NO' ELSE 'SIN VALIDAR' END AS ACEPTADA, '' AS PDF, PDF_FAC, XML_FAC FROM[dbo].[FACB_ELECTR] FE INNER JOIN DOCUMENT DC ON FE.DOCUMENTO = DC.DOCUMENTO) FELECTR
            //             INNER JOIN(select ter.TER_RAZONS RAZONSOCIAL, ter.TERCERO + ter.TER_RAZONS AS TERCERO, NUM_FAC, CASE WHEN ( SUBSTRING (DOCUMENTO,1,1))='D' THEN  TOT_EQUIV+VAL_IVA ELSE  TOT_PESOS+VAL_IVA END AS TOTAL,(select EMAIL from HOJACLIE HC  where HC.TERCERO =ter.TERCERO and SUCURSAL=FC.SUCUR_CLIE)AS CORREOCLI from FACTCAB fc inner join TERCEROS ter on ter.TERCERO = fc.TERCERO) AS DD ON FELECTR.FACTURA = DD.NUM_FAC ";
            ////DS = genraldat.ConsultGen("[dbo].[FACB_ELECTR] FE INNER JOIN DOCUMENT DC ON FE.DOCUMENTO=DC.DOCUMENTO", "DOC_DESCRI AS DESCRIPCION, NUM_FAC AS FACTURA, FECH_FAC AS FECHA,  cEstadoDoc AS ESTADO,CASE WHEN (RECHAZO=0)THEN 'SI' WHEN(RECHAZO=1) THEN 'NO' ELSE 'SIN VALIDAR' END AS ACEPTADA ,'' AS PDF,PDF_FAC,XML_FAC", "(FECH_FAC >= '" + FECHAI.ToString("yyyy/MM/dd") + "' AND   FECH_FAC <=  '" + FECHAF.ToString("yyyy/MM/dd") + "') AND  (Nenviada='" + enviado.ToString() + "') ORDER BY FECH_FAC DESC ", empresa);
            //DS = genraldat.ConsultGen(FROM, "NOMBRE_FACE,RAZONSOCIAL,CORREOCLI,DESCRIPCION,DOCUMENTO,FACTURA as NUM_FAC,PREFIJO+FACTURA AS FACTURA,FECHA,ESTADO,ACEPTADA,PDF, PDF_FAC, XML_FAC,TERCERO, NUM_FAC, TOTAL,(SELECT TOP(1)compania+'|'+EmailServicioClt  FROM uls.dbo.EMPRESA WHERE nombre='" + empresa+"') AS EMPRESA", "(FELECTR.FECHA >= '" + FECHAI.ToString("yyyy/MM/dd") + "' AND   FELECTR.FECHA <=  '" + FECHAF.ToString("yyyy/MM/dd") + "') " + enviado + " ORDER BY FELECTR.FECHA DESC ", empresa);
            //RGFactElectr.DataSource = DS;

            string wfechaini = FECHAI.Date.Year.ToString() + FECHAI.Date.Month.ToString().PadLeft(2, '0') + FECHAI.Date.Day.ToString().PadLeft(2, '0');
            string wfechafin = FECHAF.Date.Year.ToString() + FECHAF.Date.Month.ToString().PadLeft(2, '0') + FECHAF.Date.Day.ToString().PadLeft(2, '0');

            DS = genraldat.Consulval("exec Sp_Consulta_FactElectronica '" + empresa + "','" + wfechaini + "','" + wfechafin + "','RGFactElectr'", empresa);
            DS2 = genraldat.Consulval("exec Sp_Consulta_FactElectronica '" + empresa + "','" + wfechaini + "','" + wfechafin + "','RGDocumentos'", empresa);

            RGFactElectr.DataSource = DS;
            RGDocumentos.DataSource = DS2;
        }

        protected void CargarGrilla()
        {
            DateTime FECHAI = RdteFECH_FACI.SelectedDate.Value;
            DateTime FECHAF = RdteFECH_FACF.SelectedDate.Value;
            string enviado = "";
            if (RchkEnviado.Checked == true)
            {
                enviado = "AND  (ESTADO='EXITOSA')";
            }

            DataSet DS = new DataSet();
            genraldat = new GeneralDAO();

            string wfechaini = FECHAI.Date.Year.ToString() + FECHAI.Date.Month.ToString().PadLeft(2, '0') + FECHAI.Date.Day.ToString().PadLeft(2, '0');
            string wfechafin = FECHAF.Date.Year.ToString() + FECHAF.Date.Month.ToString().PadLeft(2, '0') + FECHAF.Date.Day.ToString().PadLeft(2, '0');

            if (FECHAI > FECHAF)
            {
                string mensaje = "La fecha inicial no puede ser mayor a la fecha final";
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + mensaje + "');", true);
            }
            else
            {
                DS = genraldat.Consulval("exec Sp_Consulta_FactElectronica '" + empresa + "','" + wfechaini + "','" + wfechafin + "','" + RGFactElectr.ID.ToString().Trim() + "'", empresa);

                RGFactElectr.DataSource = DS;
                RGFactElectr.Rebind();
            }
        }

        public string SendMailSmtp(string sender, string recipient, string addressesCC, string subject, string body, List<string> attachments, string smtpServer, string contasena)
        {
            string mensaje = string.Empty;
            string[] recipients = null;
            string[] recipientsCC = null;
            char splitter = ';';
            string valrecimien = "";
            try
            {

                string fileName = null;
                string NoSent = string.Empty;
                MailMessage mail = new MailMessage();
                SmtpClient smtpClient = new SmtpClient("smtp.famcargo.com", 587);


                mail.From = new MailAddress(sender);
                //mail.To.Add(recipient);


                recipients = recipient.Split(splitter);

                foreach (string tempRecipient in recipients)
                {
                    valrecimien = tempRecipient;
                    mail.To.Add(tempRecipient);
                    valrecimien = "";
                }



                mail.Subject = subject;
                if (!addressesCC.Equals(string.Empty))
                    mail.CC.Add(addressesCC);
                mail.Body = body;
                mail.IsBodyHtml = true;

                if ((attachments != null))
                {
                    foreach (string fileName_loopVariable in attachments)
                    {
                        fileName = fileName_loopVariable;
                        Attachment attachment = new Attachment(fileName);
                        mail.Attachments.Add(attachment);
                    }
                }

                smtpClient.EnableSsl = false;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential("tracking@ulscargo.com", "ULS..8049%%//");

                smtpClient.Send(mail);

                mensaje = NoSent;

            }
            catch (Exception ex)
            {
                mensaje = ex.Message;
            }

            return mensaje;

        }

        public string sendMailHtmlexchage(string sender, string recipient, string addressesCC, string subject, string body, List<string> attachments, string smtpServer, string contasena)
        {

            Microsoft.Exchange.WebServices.Data.ExchangeService service = new Microsoft.Exchange.WebServices.Data.ExchangeService(Microsoft.Exchange.WebServices.Data.ExchangeVersion.Exchange2013);
            service.Credentials = new Microsoft.Exchange.WebServices.Data.WebCredentials(sender, contasena);
            string serviceUrl = "https://outlook.office365.com/ews/exchange.asmx";
            service.Url = new Uri(serviceUrl);
            Microsoft.Exchange.WebServices.Data.EmailMessage emailMessage = new Microsoft.Exchange.WebServices.Data.EmailMessage(service);
            //emailMessage.Subject = "es una prueba webservice exchange...luis";
            //emailMessage.Body = new Microsoft.Exchange.WebServices.Data.MessageBody("es una prueba webservice exchange...luis");
            //emailMessage.ToRecipients.Add("luised139@gmail.com");
            //emailMessage.Attachments.AddFileAttachment()
            // emailMessage.SendAndSaveCopy();

            string mensenvio = "";
            string fileName = null;
            Microsoft.Exchange.WebServices.Data.EmailMessage message = new Microsoft.Exchange.WebServices.Data.EmailMessage(service);
            //string imageView = null;
            string[] recipients = null;
            string[] recipientsCC = null;
            char[] splitter = { ',' };
            string valrecimien = "";
            try
            {

                if (!string.IsNullOrEmpty(addressesCC))
                {
                    recipientsCC = addressesCC.Split(splitter);
                    foreach (string address in recipientsCC)
                    {
                        valrecimien = address;
                        message.CcRecipients.Add(address);
                        valrecimien = "";
                    }
                }

                //Ingresar la información general del mensaje.
                //message.From = new MailAddress(sender);

                recipients = recipient.Split(splitter);

                foreach (string tempRecipient in recipients)
                {
                    valrecimien = tempRecipient;
                    message.ToRecipients.Add(tempRecipient);
                    valrecimien = "";
                }

                message.Subject = subject;
                //message.Body = body

                //SmtpClient smpt = new SmtpClient();
                //smpt.Host = "smtp.office365.com";
                //smpt.UseDefaultCredentials = false;
                //smpt.Credentials = new System.Net.NetworkCredential("lcarbonell@famcargo.com", "06072013Peyton");
                //smpt.Port = 587;
                //smpt.EnableSsl = true;





                //Adicionar los archivos adjuntos al mensaje.

                if ((attachments != null))
                {
                    foreach (string fileName_loopVariable in attachments)
                    {
                        fileName = fileName_loopVariable;
                        message.Attachments.AddFileAttachment(fileName);
                    }
                }

                //AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, Encoding.UTF8, MediaTypeNames.Text.Html);


                message.Body = new Microsoft.Exchange.WebServices.Data.MessageBody(body);
                //message.AlternateViews.Add(htmlView);

                //message.IsBodyHtml = true;

                //smpt.Credentials = new System.Net.NetworkCredential("lcarbonell@famcargo.com", "06072013Anny");

                // Credentials are necessary if the server requires the client 
                // to authenticate before it will send e-mail on the client's behalf.

                //smpt.UseDefaultCredentials = true;
                //smpt.EnableSsl = true;

                message.SendAndSaveCopy();
                //smpt.Send(message);

                //Liberar recursos.
                message.Attachments.Clear();
                message = null;
                mensenvio = "";
            }
            catch (Exception ex)
            {
                //throw ex;
                if (valrecimien != "")
                {
                    mensenvio = "Correo no Valido: " + valrecimien;
                }
                else
                {
                    mensenvio = ex.Message;
                }
            }


            //String userName = "user@domain.com";
            //String password = "your password";
            //MailMessage msg = new MailMessage();
            //msg.To.Add(new MailAddress("ToAddress"));
            //msg.From = new MailAddress(userName);
            //msg.Subject = "Test Office 365 Account";
            //msg.Body = "Testing email using Office 365 account.";
            //msg.IsBodyHtml = true;
            //SmtpClient client = new SmtpClient();
            //client.Host = "smtp.office365.com";
            //client.Credentials = new System.Net.NetworkCredential(userName, password);
            //client.Port = 587;
            //client.EnableSsl = true;
            //client.Send(msg);


            return mensenvio;
        }
    }
}