using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Collections;
using System.Net;
using System.Net.Mime;
using System.Security.Cryptography;
//using Microsoft.Exchange.WebServices.Data;




namespace GrupoCargo

{
    public class NGEmail
    {

        public string sendMailHtml(string sender, string recipient, string addressesCC, string subject, string body, List<string> attachments, string smtpServer)
        {

            string mensenvio = "";
            string fileName = null;
            MailMessage message = new MailMessage();
            //string imageView = null;
            string[] recipients = null;
            char[] splitter = { ',' };
            string valrecimien = "";
            try
            {


                if (!string.IsNullOrEmpty(addressesCC))
                {
                    foreach (string address in addressesCC.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        valrecimien = address;
                        message.CC.Add(address);
                        valrecimien = "";
                    }
                }

                //Ingresar la información general del mensaje.
                message.From = new MailAddress(sender);

                recipients = recipient.Split(splitter);

                foreach (string tempRecipient in recipients)
                {
                    valrecimien = tempRecipient;
                    message.To.Add(tempRecipient);
                    valrecimien = "";
                }

                message.Subject = subject;
                //message.Body = body

                SmtpClient smpt = new SmtpClient();
                smpt.Host = "smtp.office365.com";
                smpt.UseDefaultCredentials = false;
                smpt.Credentials = new System.Net.NetworkCredential(sender, "");
                smpt.Port = 587;
                smpt.EnableSsl = true;



                //Adicionar los archivos adjuntos al mensaje.

                if ((attachments != null))
                {
                    foreach (string fileName_loopVariable in attachments)
                    {
                        fileName = fileName_loopVariable;
                        message.Attachments.Add(new Attachment(fileName));
                    }
                }

                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(body, Encoding.UTF8, MediaTypeNames.Text.Html);


                message.Body = body;
                message.AlternateViews.Add(htmlView);

                message.IsBodyHtml = true;

                //smpt.Credentials = new System.Net.NetworkCredential("lcarbonell@famcargo.com", "06072013Anny");

                // Credentials are necessary if the server requires the client 
                // to authenticate before it will send e-mail on the client's behalf.

                //smpt.UseDefaultCredentials = true;
                //smpt.EnableSsl = true;


                smpt.Send(message);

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

        public string SendMailSmtp(string sender, List<string> recipient, string addressesCC, string subject, string body, List<string> attachments, string smtpServer, string contasena)
        {
            string mensaje = string.Empty;
            try
            {
                
                string fileName = null;
                string NoSent = string.Empty;
                MailMessage mail = new MailMessage();
                SmtpClient smtpClient = new SmtpClient("smtp.famcargo.com",587);
         
            
                mail.From = new MailAddress(sender);
                //mail.To.Add(recipient);
                if (recipient.Count > 0)
                {
                    foreach(string correo in recipient)
                    {
                        try
                        {
                            mail.To.Add(correo);
                        }
                        catch(Exception ex)
                        {
                            NoSent += $"{correo};";
                        }
                    }
                }
                if (!NoSent.Equals(string.Empty))
                {          
                    NoSent = $"Correos no enviados: {NoSent.Remove(NoSent.Length - 1).Trim()}";
                }
            
                mail.Subject = subject;
                if(!addressesCC.Equals(string.Empty))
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
     
       public string sendMailHtmlexchage(string sender, string recipient, string addressesCC, string subject, string body, List<string> attachments, string smtpServer,string contasena)
        {
            System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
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

               message .SendAndSaveCopy();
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
