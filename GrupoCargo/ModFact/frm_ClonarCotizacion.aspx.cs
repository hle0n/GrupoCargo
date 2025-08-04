using GrupoCargo.GenaralDao;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace GrupoCargo.ModFact
{
    public partial class frm_ClonarCotizacion : System.Web.UI.Page
    {
        string empresa = "";
        DataTable DtContacto = new DataTable();
        GeneralDAO gendao = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        }
        protected void BtnBuscar_Click(object sender, EventArgs e)
        {
            DataTable DTBuscar = new DataTable();
            string comando = "";
            string numecot = txtNumero.Text;
            string modal = "";
            comando = "select BLS, TOM, TER_FACT from COTIZABO where tdc='QN' AND bls = '" + numecot + "'";
            string tercero = "";
            DataTable Dtcotiza = new DataTable();
            Dtcotiza = GetData(comando);
            if (Dtcotiza.Rows.Count > 0)
            {
                tercero = Dtcotiza.Rows[0]["TER_FACT"].ToString().Trim();
                modal = Dtcotiza.Rows[0]["TOM"].ToString().Trim();
                ReportViewer1.Width = 1000;
                ReportViewer1.Height = 600;
                ReportViewer1.ProcessingMode = ProcessingMode.Remote;
                IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("sqlreports", "Famteam..2020..", "famcargo");
                ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                //ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://famcloudx.famcargo.com/Reports2019/");
                ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                switch (modal)
                {
                    case "FCL":
                        ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_Fcl";
                        ReportParameter[] parameters = new ReportParameter[2];
                        parameters[0] = new ReportParameter("No_cotiza", numecot);
                        parameters[1] = new ReportParameter("TERCERO", tercero);
                        ReportViewer1.ServerReport.SetParameters(parameters);
                        ReportViewer1.ServerReport.Refresh();
                        break;

                    case "LCL":
                        ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_lcl";
                        ReportParameter[] wparameters = new ReportParameter[2];
                        wparameters[0] = new ReportParameter("No_cotiza", numecot);
                        wparameters[1] = new ReportParameter("Tercero", tercero);
                        ReportViewer1.ServerReport.SetParameters(wparameters);
                        ReportViewer1.ServerReport.Refresh();
                        break;

                    case "AE": case "AIR":
                        ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_Aer";
                        ReportParameter[] xparameters = new ReportParameter[2];
                        xparameters[0] = new ReportParameter("No_cotiza", numecot);
                        xparameters[1] = new ReportParameter("Tercero", tercero);
                        ReportViewer1.ServerReport.SetParameters(xparameters);
                        ReportViewer1.ServerReport.Refresh();
                        break;
                }


            }
            else
            {
                RadNotificationMensajes.Show("El numero de Cotizacion no existe o esta errado");
            }
        }

        protected void cboCuentaCrm_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "exec ULS.DBO.Sp_Consulta_ContactoCotiza '" + e.Text + "'";
            DtContacto.Clear();
            DtContacto = GetData(sqlSelectCommandC);
            cboCuentaCrm.DataSource = DtContacto;
            cboCuentaCrm.DataTextField = "NOMBRE";
            cboCuentaCrm.DataValueField = "NIT";
            cboCuentaCrm.DataBind();
            Session["DtContacto"] = DtContacto;
        }

        protected void cboCuentaCrm_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            if (cboCuentaCrm.SelectedValue != "" && cboCuentaCrm.SelectedValue != null)
            {
                if (Session["DtContacto"] != null)
                {
                    DtContacto = (DataTable)Session["DtContacto"];
                    DataRow[] Dr = DtContacto.Select("NIT='" + cboCuentaCrm.SelectedValue.Trim() + "'", "");
                    txtEmailCli.Text = Dr[0]["EMAIL"].ToString().Trim();
                    txtContacto.Text = Dr[0]["NOMBRECONTACTO"].ToString().Trim();

                    //string wmod = "";
                    //if (Session["DtSeleccionFCL"] != null)
                    //{
                    //    DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                    //    wmod = "FCL";
                    //}

                    //if (Session["DtSeleccionLCL"] != null)
                    //{
                    //    DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                    //    wmod = "LCL";
                    //}

                    //if (Session["DtSeleccionAE"] != null)
                    //{
                    //    DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                    //    wmod = "AE";
                    //}

                }

            }
        }
        protected DataTable GetData(string query)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.Fill(DtConsulta);
            return DtConsulta;
        }

        protected void btnClonar_Click(object sender, EventArgs e)
        {
            if(cboCuentaCrm.SelectedValue != null && cboCuentaCrm.SelectedValue != "")
            {
                string sqlSelectCommand = "EXEC Clonar_Cotizacion 'QN','" + txtNumero.Text.Trim() + "','" + cboCuentaCrm.SelectedValue + "','" + cboCuentaCrm.Text.Trim().ToUpper() + "','" + txtContacto.Text.Trim() + "'";
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                conn.Open();
                SqlCommand sqlcomando = new SqlCommand(sqlSelectCommand, conn);
                object nuevoqt = sqlcomando.ExecuteScalar();
                conn.Close();

                string numecot = nuevoqt.ToString();
                string tercero = cboCuentaCrm.SelectedValue.Trim();

                sqlSelectCommand = "select BLS, TOM, TER_FACT from COTIZABO where tdc='QN' AND bls = '" + numecot + "'";

                DataTable Dtcotiza = new DataTable();
                Dtcotiza = GetData(sqlSelectCommand);
                if (Dtcotiza.Rows.Count > 0)
                {
                    string modal = Dtcotiza.Rows[0]["TOM"].ToString().Trim();
                    ReportViewer1.Width = 1000;
                    ReportViewer1.Height = 600;
                    ReportViewer1.ProcessingMode = ProcessingMode.Remote;
                    IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("sqlreports", "Famteam..2020..", "famcargo");
                    ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                    //ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://famcloudx.famcargo.com/Reports2019/");
                    ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                    switch (modal)
                    {
                        case "FCL":
                            ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_Fcl";
                            ReportParameter[] parameters = new ReportParameter[2];
                            parameters[0] = new ReportParameter("No_cotiza", numecot);
                            parameters[1] = new ReportParameter("TERCERO", tercero);
                            ReportViewer1.ServerReport.SetParameters(parameters);
                            ReportViewer1.ServerReport.Refresh();
                            break;

                        case "LCL":
                            ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_lcl";
                            ReportParameter[] wparameters = new ReportParameter[2];
                            wparameters[0] = new ReportParameter("No_cotiza", numecot);
                            wparameters[1] = new ReportParameter("Tercero", tercero);
                            ReportViewer1.ServerReport.SetParameters(wparameters);
                            ReportViewer1.ServerReport.Refresh();
                            break;

                        case "AE": case "AIR":
                            ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_Aer";
                            ReportParameter[] xparameters = new ReportParameter[2];
                            xparameters[0] = new ReportParameter("No_cotiza", numecot);
                            xparameters[1] = new ReportParameter("Tercero", tercero);
                            ReportViewer1.ServerReport.SetParameters(xparameters);
                            ReportViewer1.ServerReport.Refresh();
                            break;
                    }


                }
                else
                {
                    RadNotificationMensajes.Show("Error procesando la clonacion, verifique con el Adminitrador ");
                }
            }
        }
    }
}