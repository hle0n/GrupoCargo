using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Collections;
using Microsoft.Reporting.WebForms;
using System.IO;
using System.Net.Mail;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModCXC
{
    public partial class frmGestionCobro : System.Web.UI.Page
    {

        DataTable DtFiltro = new DataTable();
        DataTable DtCartera = new DataTable();
        string wTercero = "";
        string empresa = "";
        private NGEmail ngemail = new NGEmail();

        private GeneralDAO adminNegocio;

        protected override void Render(HtmlTextWriter writer)
        {
            Page.ClientScript.RegisterForEventValidation(RdCartera.UniqueID);
            base.Render(writer);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            adminNegocio = new GeneralDAO();
            empresa = adminNegocio.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
          


            if (IsPostBack == false)
            {
                CargarPropiedades();
            }
            else
            {
                if (Session["DtCartera"] != null)
                {
                    DtCartera = Session["DtCartera"] as DataTable;
                    RdCartera.DataSource = DtCartera;
                }

            }
        }

        private void CargarPropiedades()
        {
            string sqlSelectCommand = "SELECT SUCURSAL,rtrim(DESCRIP) AS DESCRIP  FROM SUCURSAL ORDER BY DESCRIP ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            cboSUCURSAL.DataSource = dataTable;
            cboSUCURSAL.DataTextField = "DESCRIP";
            cboSUCURSAL.DataValueField = "SUCURSAL";
            cboSUCURSAL.DataBind();
        }

        protected void cboSUCURSAL_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DtFiltro.Clear();
            FiltroCliente.DataSource = null;

            if (cboSUCURSAL.SelectedValue != null && cboSUCURSAL.SelectedValue.Trim() != "")
            {
                string sqlSelectCommand = "exec Gestion_Cobro_Ciudad '" + cboSUCURSAL.SelectedValue.Trim() + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);

                DtCartera.Clear();
                RdCartera.DataSource = null;

                adapter.Fill(DtFiltro);
                FiltroCliente.DataSource = DtFiltro;
                FiltroCliente.DataBind();
                if (FiltroCliente.MasterTableView.Items.Count > 20)
                {
                    FiltroCliente.Height = Unit.Pixel(400);
                }
                else
                {
                    FiltroCliente.Height = Unit.Percentage(100);
                }
            }
        }

        protected void FiltroCliente_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            //if (cboSUCURSAL.SelectedValue != null && cboSUCURSAL.SelectedValue.Trim() != "")
            //{

            //    string sqlSelectCommand = "exec Gestion_Cobro_Ciudad '" + cboSUCURSAL.SelectedValue.Trim() + "'";
            //    Label2.Text = "exec Gestion_Cobro_Ciudad '" + cboSUCURSAL.SelectedValue.Trim() + "'";
            //    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
            //    adapter.Fill(DtFiltro);
            //    FiltroCliente.DataSource = DtFiltro;
            //}
            
        }

        protected void FiltroCliente_ItemCommand(object sender, GridCommandEventArgs e)
        {
            Telerik.Web.UI.RadCheckBox CheckBox1 = (RadCheckBox)e.Item.FindControl("Sel");
            if (CheckBox1 != null )
            {
                if (CheckBox1.Checked == true)
                {
                    DtCartera.Clear();
                    RdCartera.DataSource = null;

                    wTercero = e.Item.Cells[3].Text;

                    string sqlSelectCommand = "exec Cartera_GestionCobro '" + wTercero + "'";
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
                    adapter.Fill(DtCartera);

                    RdCartera.DataSource = DtCartera;
                    RdCartera.DataBind();

                    if (RdCartera.MasterTableView.Items.Count > 20)
                    {
                        RdCartera.Height = Unit.Pixel(400);
                    }
                    else
                    {
                        RdCartera.Height = Unit.Percentage(100);
                    }

                    Session["DtCartera"] = DtCartera;
                    Session["wTercero"] = wTercero;
                }

            }   //  Fin itemCommand
        }

        //protected void RdCartera_UpdateCommand(object sender, GridCommandEventArgs e)
        //{
        //    Hashtable valores = new Hashtable();
        //    GridEditableItem item = (GridEditableItem)e.Item;
        //    item.ExtractValues(valores);
        //    string cadena = valores["MENSAJE"].ToString();
        //    DataRow rg =  DtCartera.Rows[e.Item.ItemIndex];
        //    rg["MENSAJE"] = cadena;
        //}

        protected void RdCartera_BatchEditCommand(object sender, GridBatchEditingEventArgs e)
        {
            foreach (GridBatchEditingCommand command in e.Commands)
            {
                if (command.Type == GridBatchEditingCommandType.Update)
                {
                    Hashtable newValues = command.NewValues;
                    Hashtable oldValues = command.OldValues;
                    string wMENSAJE = newValues["MENSAJE"].ToString();
                    DataRow[] rg = DtCartera.Select("NUMERO_OBL='" + newValues["NUMERO_OBL"].ToString().Trim()+"'", "");
                    rg[0]["MENSAJE"] = wMENSAJE;

                    if (Session["wTercero"] != null)
                    {
                        wTercero = Session["wTercero"] as string;
                        string sqlSelectCommand = "UPDATE HJCXC2016 SET MENSAJE = '" + wMENSAJE + "' WHERE tercero = '" + wTercero + "' and DOCUMENTO = '" + rg[0]["DOCUMENTO"] + "' AND NUMERO_OBL = '" + newValues["NUMERO_OBL"].ToString().Trim() + "'";
                        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString))
                        {
                            SqlCommand Sqlcommand = new SqlCommand(sqlSelectCommand, connection);
                            Sqlcommand.Connection.Open();
                            Sqlcommand.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        protected void btnEnviaCorreo_Click(object sender, EventArgs e)
        {
            foreach (GridDataItem wItem in FiltroCliente.Items)
            {
                Telerik.Web.UI.RadCheckBox CheckBox1 = (RadCheckBox)wItem.FindControl("Envia");
                if (CheckBox1 != null)
                {
                    if (CheckBox1.Checked == true)
                    {
                        string wEmail = wItem.Cells[6].Text;
                        string wTercero = wItem.Cells[3].Text.Trim();
                        string wNombreCliente = wItem.Cells[4].Text.Trim();
                        List<string> attac = new List<string>();
                        string serverIp = ConfigurationManager.AppSettings["mailServer"];

                        Warning[] warnings;
                        string[] streamIds;
                        string mimeType;
                        string encoding;
                        string extension;

                        ReportViewer ReportViewer1 = new ReportViewer();
                        IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("edgarleon", "El..0928", "famcargo");
                        ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                        ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                        ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Consulta_CXC_Pendiente";
                        ReportViewer1.ServerReport.Refresh();
                        ReportParameter[] parameters = new ReportParameter[1];
                        parameters[0] = new ReportParameter("nit", wTercero);       //Este nombre de parametro se debe llamar igual como se definio en el ReportingServices
                        ReportViewer1.ServerReport.SetParameters(parameters);
                        byte[] bytes = ReportViewer1.ServerReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamIds, out warnings);
                        //Response.OutputStream.Write(bytes, 0, bytes.Length); // Crea el archivo y lo muestra en pantalla  HL, no se necesita

                        MemoryStream ArchivoTmp = new MemoryStream(bytes);
                        ArchivoTmp.Seek(0, SeekOrigin.Begin);
                        Attachment wfile = new Attachment(ArchivoTmp, "Cartera-" + wTercero + ".pdf");
                        string contenido = "Buen dia estimado Cliente " + wNombreCliente + ", estamos adjuntando su estado de cartera a la fecha, cualquier inquietud por favor comunicarse con el area de Cartera Ext.348.  Gracias por su atencion y colaboracion.";
                        MailMessage message = new MailMessage(wEmail, "hleon@famcargo.com","Circularizacion de Cartera!", contenido);
                        message.Attachments.Add(wfile);
                        SmtpClient client = new SmtpClient(serverIp);
                        client.Send(message);

                        //ngemail.sendMailCalendario(correoUsuario, ListaEmail, EmailEnviar, suject, serverIp, FechaInicio, fechaFinal, RCmbCuenta.Text, RTxtObjetivo.Text);
                        //ngemail.sendMailHtml("scardenas@ulscargo.com", "para", "copia", suject, "contenido", attac, serverIp);
                        //ngemail.sendMailHtml("scardenas@ulscargo.com", "hleon@famcargo.com", "hleon@famcargo.com", "Pruebas", "contenido", attac, serverIp);
                    }
                }
            }
        }
    }
}