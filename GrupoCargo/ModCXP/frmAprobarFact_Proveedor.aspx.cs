using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Collections;
using GrupoCargo.GenaralDao;


namespace GrupoCargo.ModCXP
{
    public partial class frmAprobarFact_Proveedor : System.Web.UI.Page
    {
        DataTable DtFiltro = new DataTable();
        DataTable DtDetalle = new DataTable();
        GeneralDAO gendao = new GeneralDAO();
        string empresa="";
        protected override void Render(HtmlTextWriter writer)
        {
            Page.ClientScript.RegisterForEventValidation(FiltroAprobar.UniqueID);
            base.Render(writer);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
           empresa =gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            FiltroAprobar.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(val);
            RdDetalle.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(val);

            for (int i = 0; i <= FiltroAprobar.Columns.Count-1; i++)
            {
                FiltroAprobar.Columns[i].HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(val);
            }

            for (int i = 0; i <= RdDetalle.Columns.Count-1; i++)
            {
                RdDetalle.Columns[i].HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(val);
            }

            if (IsPostBack == false)
            {
                DtDetalle.Clear();
                RdDetalle.DataSource = null;
                CargarPropiedades();
            }

        }

        private void CargarPropiedades()
        {
           
            string sqlSelectCommand = "SELECT CODIGO,rtrim(NOMBRE) AS NOMBRE  FROM RESPONSAB ORDER BY NOMBRE ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            cboResponsable.DataSource = dataTable;
            cboResponsable.DataTextField = "NOMBRE";
            cboResponsable.DataValueField = "CODIGO";
            cboResponsable.DataBind();
        }

        protected void cboResponsable_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DtFiltro.Clear();
            FiltroAprobar.DataSource = null;

            if (cboResponsable.SelectedValue != null && cboResponsable.SelectedValue.Trim() != "")
            {
                string sqlSelectCommand = "exec Sp_Aprobar_fact_Prov '" + cboResponsable.SelectedValue.Trim() + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa+"Connection"].ConnectionString);

                DtDetalle.Clear();
                RdDetalle.DataSource = null;

                adapter.Fill(DtFiltro);
                FiltroAprobar.DataSource = DtFiltro;

                if (FiltroAprobar.MasterTableView.Items.Count > 20)
                {
                    FiltroAprobar.Height = Unit.Pixel(400);
                }
                else
                {
                    FiltroAprobar.Height = Unit.Percentage(100);
                }
            }

            FiltroAprobar.Rebind();

        }

        
        protected void FiltroAprobar_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {

            //DtFiltro.Clear();
            //FiltroAprobar.DataSource = null;

            //if (cboResponsable.SelectedValue != null && cboResponsable.SelectedValue.Trim() != "")
            //{
            //    string sqlSelectCommand = "exec Sp_Aprobar_fact_Prov '" + cboResponsable.SelectedValue.Trim() + "'";
            //    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);

            //    DtDetalle.Clear();
            //    RdDetalle.DataSource = null;

            //    adapter.Fill(DtFiltro);
            //    FiltroAprobar.DataSource = DtFiltro;
                
            //    if (FiltroAprobar.MasterTableView.Items.Count > 20)
            //    {
            //        FiltroAprobar.Height = Unit.Pixel(400);
            //    }
            //    else
            //    {
            //        FiltroAprobar.Height = Unit.Percentage(100);
            //    }
            //}

        }

        protected void FiltroAprobar_ItemCommand(object sender, GridCommandEventArgs e)
        {
            Telerik.Web.UI.RadCheckBox CheckBox1 = (RadCheckBox)e.Item.FindControl("Sel");
            if (CheckBox1 != null)
            {
                if (CheckBox1.Checked == true)
                {
                    DtDetalle.Clear();
                    RdDetalle.DataSource = null;

                    string wdcto = e.Item.Cells[3].Text;
                    string wNumero = e.Item.Cells[4].Text;

                    string sqlSelectCommand = "exec Sp_Trae_detalle_Causacion '" + wdcto + "','" + wNumero + "'";
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.Fill(DtDetalle);

                    RdDetalle.DataSource = DtDetalle;
                    RdDetalle.DataBind();

                    if (RdDetalle.MasterTableView.Items.Count > 20)
                    {
                        RdDetalle.Height = Unit.Pixel(400);
                    }
                    else
                    {
                        RdDetalle.Height = Unit.Percentage(100);
                    }


                }

            }   //  Fin itemCommand
        }

        protected void FiltroAprobar_BatchEditCommand(object sender, GridBatchEditingEventArgs e)
        {
            string Wdoc = "";
            string Wnum = "";
            string wAPROBADO = "";
            string wOBSERVACIO = "";

            foreach (GridDataItem item in FiltroAprobar.Items)
            {
                Wdoc = item.Cells[3].Text;      // Documento
                Wnum = item.Cells[4].Text;      // Numero

                var ctr = item.FindControl("Aprobado");
                var ctrt = item.FindControl("Observacion");

                if (ctr.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
                {
                    RadComboBox ctrlcbo = (RadComboBox)ctr;
                    RadTextBox ctrlObs = (RadTextBox)ctrt;

                    if (ctrlcbo.SelectedValue != "")
                    {

                        wAPROBADO = ctrlcbo.SelectedValue;
                        wOBSERVACIO = ctrlObs.Text.Trim().ToUpper();

                        if (wAPROBADO.Trim() != "N")
                        {

                            string sqlSelectCommand = "UPDATE CAUGTCAB SET APROBADO = '" + wAPROBADO.Trim() + "', OBSERVACIO = '" + wOBSERVACIO.Trim().ToUpper() + "' WHERE DOCUMENTO = '" + Wdoc + "' AND NUMERO_CPB = '" + Wnum + "'";

                            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa+"Connection"].ConnectionString))

                            {
                                SqlCommand Sqlcommand = new SqlCommand(sqlSelectCommand, connection);
                                Sqlcommand.Connection.Open();
                                Sqlcommand.ExecuteNonQuery();
                                Sqlcommand.Connection.Close();

                            }

                        }
                    }
                }
            }

            string mensaje = "Los datos fueron grabados correctamente !!! ";
            RadNotificationMensajesgrd.Show(mensaje);
            

        }

    }
}