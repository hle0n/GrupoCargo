using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

using GrupoCargo.GenaralDao;
using Telerik.ReportViewer.Html5.WebForms;
using Telerik.Reporting.Processing;
using GrupoCargo.GeneralEntid;
namespace GrupoCargo.ModLogi
{
    public partial class frmDetarifa : System.Web.UI.Page
    {

        GeneralDAO genraldat = new GeneralDAO();
        DataSet DS = new DataSet();
        string empresa = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            CargarPropiedades();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("LNA", "NOL", "LINEAMAR", cboLINEA, "LNA", "");
            UcGeneralControl.Cargarlistapor("CODEISO", "NMB", "PUERTO", cboPUERTO, "CODEISO", "PAIS='CO'");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if(cboPUERTO.SelectedValue != null && cboLINEA.SelectedValue != null && cboPUERTO.SelectedValue != "" && cboLINEA.SelectedValue != "")
            {
                DS.Clear();
                RdDetalle.DataSource = null;

                DS = genraldat.ConsultQuery("SELECT LINEA, TIPOCNTR, NUM_ITEM, LIMINF, LIMSUP, TAMANO, TARIFADIA, DIAS_LIB, EXPOR, PUERTO, DROPOFF, DEPOSITO, DROPUSD,TARIFADIAUSD,BLOQUEAR FROM DETARIFA WHERE LINEA = '" + cboLINEA.SelectedValue.Trim() + "' AND PUERTO='" + cboPUERTO.SelectedValue.Trim() + "'", empresa);
                if(DS.Tables[0] != null)
                {
                    RdDetalle.DataSource = DS.Tables[0];
                    RdDetalle.DataBind();
                    Session["DS"] = DS;
                }
                //if (DS.Tables[0].Rows.Count > 0)
                //{
                //    RdDetalle.DataSource = DS.Tables[0];
                //    RdDetalle.DataBind();
                //}
            }
        }

        protected void cbotipocntr_Init(object sender, EventArgs e)
        {
            string sqlSelectCommand = "SELECT CODIGO,NOMBRE FROM TIPOCNTR ORDER BY CODIGO ";
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTCargo = new DataTable();

            RadComboBox combo = (RadComboBox)sender;
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DTCargo);
            combo.DataSource = DTCargo;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "CODIGO";
            combo.DataBind();
        }

        protected void cbotipocntr_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT CODIGO,NOMBRE FROM TIPOCNTR WHERE CODIGO LIKE '%" + e.Text + "%' OR NOMBRE LIKE '%" + e.Text +"%' ORDER BY CODIGO ";
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTCargo = new DataTable();

            RadComboBox combo = (RadComboBox)sender;
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DTCargo);
            combo.DataSource = DTCargo;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "CODIGO";
            combo.DataBind();
        }

        protected void cbotamano_Init(object sender, EventArgs e)
        {
            string sqlSelectCommand = "SELECT CODIGO,DESCRIP FROM TAMCNTR ORDER BY CODIGO ";
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTCargo = new DataTable();

            RadComboBox combo = (RadComboBox)sender;
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DTCargo);
            combo.DataSource = DTCargo;
            combo.DataTextField = "DESCRIP";
            combo.DataValueField = "CODIGO";
            combo.DataBind();

        }

        protected void cbotamano_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT CODIGO,DESCRIP FROM TAMCNTR WHERE CODIGO LIKE '%" + e.Text + "%' OR DESCRIP LIKE '%" + e.Text + "%' ORDER BY CODIGO ";
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTCargo = new DataTable();

            RadComboBox combo = (RadComboBox)sender;
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DTCargo);
            combo.DataSource = DTCargo;
            combo.DataTextField = "DESCRIP";
            combo.DataValueField = "CODIGO";
            combo.DataBind();
        }

        protected void cboexpor_Init(object sender, EventArgs e)
        {
            string sqlSelectCommand = "SELECT CODIGO,DESCRIP FROM TIPIMPOEXPO ORDER BY CODIGO ";
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTCargo = new DataTable();

            RadComboBox combo = (RadComboBox)sender;
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DTCargo);
            combo.DataSource = DTCargo;
            combo.DataTextField = "DESCRIP";
            combo.DataValueField = "CODIGO";
            combo.DataBind();

        }

        protected void cboexpor_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT CODIGO,DESCRIP FROM TIPIMPOEXPO WHERE CODIGO LIKE '%" + e.Text + "%' OR DESCRIP LIKE '%" + e.Text + "%' ORDER BY CODIGO ";
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTCargo = new DataTable();

            RadComboBox combo = (RadComboBox)sender;
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DTCargo);
            combo.DataSource = DTCargo;
            combo.DataTextField = "DESCRIP";
            combo.DataValueField = "CODIGO";
            combo.DataBind();
        }

        //protected void RdDetalle_PreRender(object sender, EventArgs e)
        //{
        //    RadGrid Rg = (RadGrid)sender;

        //    if (Session["DS"] != null)
        //    {
        //        DS = (DataSet)Session["DS"];
        //    }

        //    int cont = 0;
        //    foreach (GridDataItem item in Rg.Items)
        //    {
        //        DataRow dr = DS.Tables[0].Rows[cont];

        //        RadComboBox Rctipo = item.FindControl("cbotipocntr") as RadComboBox;
        //        RadComboBox Rctam = item.FindControl("cbotamano") as RadComboBox;
        //        RadComboBox RcExp = item.FindControl("cboexpor") as RadComboBox;

        //        string wcob = "";
        //        string wtip = Convert.ToString(dr["TIPOCNTR"]);
        //        string wtam = Convert.ToString(dr["TAMANO"]);
        //        string wexp = Convert.ToString(dr["EXPOR"]);


        //        if (wtip != null)
        //        {
        //            string sqlSelectCommand = "SELECT CODIGO,NOMBRE FROM TIPOCNTR WHERE CODIGO ='" + wtip + "'";
        //            empresa = adminNegocio.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        //            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //            DataTable DTCargo = new DataTable();

        //            Rctipo.ClearSelection();
        //            Rctipo.Items.Clear();
        //            adapter.Fill(DTCargo);
        //            Rctipo.DataSource = DTCargo;
        //            Rctipo.DataTextField = "NOMBRE";
        //            Rctipo.DataValueField = "CODIGO";
        //            Rctipo.DataBind();

        //        }
        //        if (wtam != null)
        //        {
        //            string sqlSelectCommand = "SELECT CODIGO,DESCRIP FROM TAMCNTR WHERE CODIGO ='" + wtam + "'";
        //            empresa = adminNegocio.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        //            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //            DataTable DTCargo = new DataTable();

        //            Rctam.ClearSelection();
        //            Rctam.Items.Clear();
        //            adapter.Fill(DTCargo);
        //            Rctam.DataSource = DTCargo;
        //            Rctam.DataTextField = "DESCRIP";
        //            Rctam.DataValueField = "CODIGO";
        //            Rctam.DataBind();

        //        }

        //        if (wexp != null)
        //        {
        //            string sqlSelectCommand = "SELECT CODIGO,DESCRIP FROM TIPIMPOEXPO WHERE CODIGO ='" + wexp + "'";
        //            empresa = adminNegocio.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        //            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
        //            DataTable DTCargo = new DataTable();

        //            RcExp.ClearSelection();
        //            RcExp.Items.Clear();
        //            adapter.Fill(DTCargo);
        //            RcExp.DataSource = DTCargo;
        //            RcExp.DataTextField = "DESCRIP";
        //            RcExp.DataValueField = "CODIGO";
        //            RcExp.DataBind();

        //        }
        //        cont++;
        //    }
        //}

        protected void RdDetalle_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (Session["DS"] != null)
            {
                DS = (DataSet)Session["DS"];
                RdDetalle.DataSource = DS.Tables[0];
            }
        }

        protected void RdDetalle_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (Session["DS"] != null)
                {
                    DS = (DataSet)Session["DS"];
                }

                    switch (e.CommandName)
                {
                    //case "Selected":

                    //    break;
                    //case "Edit":
                    //    GridEditableItem item = (GridEditableItem)e.Item;
                    //    Hashtable llave = new Hashtable();
                    //    foreach (string i in RadGridAutomatica.MasterTableView.DataKeyNames)
                    //    {
                    //        llave.Add(i, item.GetDataKeyValue(i).ToString());
                    //    }
                    //    Session["llave"] = llave;
                    //    Session["tabla"] = cboListaTablas.SelectedValue;
                    //    Response.Redirect("~/ModAdmin/frmControlDinamico.aspx");
                    //    break;
                    case "Eliminar":

                        //string Nomtabla = RcbTablas.SelectedValue.Trim();

                        GridEditableItem itemD = (GridEditableItem)e.Item;
                        string campos = string.Empty, value = string.Empty;
                        foreach (string i in RdDetalle.MasterTableView.DataKeyNames)
                        {
                            if (!campos.Equals(string.Empty))
                                campos += " and ";
                            if (itemD.GetDataKeyValue(i).GetType().ToString().Equals("System.DateTime"))
                                campos += "(DATEADD(ms, -DATEPART(ms," + i + "), " + i + ")) = ";
                            else
                                campos += i + " = ";
                            value = itemD.GetDataKeyValue(i).GetType().ToString();
                            switch (value)
                            {
                                case "System.DateTime":
                                case "System.String":
                                    campos += "'" + itemD.GetDataKeyValue(i).ToString().Trim() + "'";
                                    break;
                                case "System.Int32":
                                    campos += itemD.GetDataKeyValue(i).ToString().Trim();
                                    break;
                                default:
                                    campos += "'" + itemD.GetDataKeyValue(i).ToString().Trim() + "'";
                                    break;
                            }
                        }

                        DataRow[] wrg = DS.Tables[0].Select("" + campos, "");
                        if (wrg.Length > 0)
                        {
                            wrg[0].Delete();
                            //DS.Tables[0].AcceptChanges();
                            //DS.AcceptChanges();
                            Session["DS"] = DS;
                            RdDetalle.DataSource = DS.Tables[0];
                            RdDetalle.DataBind();
                        }

                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void RdDetalle_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (Session["DS"] != null)
                {
                    DS = (DataSet)Session["DS"];
                }

                GridEditableItem editableItem = e.Item as GridEditableItem;
                RadComboBox Rctipo = editableItem.FindControl("cbotipocntr") as RadComboBox;
                RadComboBox Rctam = editableItem.FindControl("cbotamano") as RadComboBox;
                RadComboBox RcExp = editableItem.FindControl("cboexpor") as RadComboBox;
                RadNumericTextBox txttarifa = editableItem.FindControl("TxnTARIFADIAED") as RadNumericTextBox;
                RadNumericTextBox txttarifaUSD = editableItem.FindControl("TxnTARIFADIAUSDED") as RadNumericTextBox;
                RadNumericTextBox txtdias = editableItem.FindControl("TxnDIAS_LIBED") as RadNumericTextBox;
                RadNumericTextBox txtdrop = editableItem.FindControl("TxnDROPOFFED") as RadNumericTextBox;
                RadNumericTextBox txtdropUSD = editableItem.FindControl("TxnDROPUSDED") as RadNumericTextBox;
                RadNumericTextBox txtdepst = editableItem.FindControl("TxnDEPOSITOED") as RadNumericTextBox;

                if (Rctipo.SelectedValue != null && Rctipo.SelectedValue != "")
                {
                    
                    DataRow wrg = DS.Tables[0].NewRow();

                    wrg["LINEA"] = cboLINEA.SelectedValue.Trim();
                    wrg["TIPOCNTR"] = Rctipo.SelectedValue.Trim();
                    wrg["NUM_ITEM"] = 0;
                    wrg["LIMINF"] = 0;
                    wrg["LIMSUP"] = 0;
                    wrg["TAMANO"] = Rctam.SelectedValue.Trim();
                    wrg["TARIFADIA"] = Convert.ToDecimal(txttarifa.Value);
                    wrg["DIAS_LIB"] = Convert.ToDecimal(txtdias.Value);
                    wrg["EXPOR"] = RcExp.SelectedValue.Trim();
                    wrg["PUERTO"] =cboPUERTO.SelectedValue.Trim();
                    wrg["DROPOFF"] = Convert.ToDecimal(txtdrop.Value);
                    wrg["DEPOSITO"] = Convert.ToDecimal(txtdepst.Value);

                    wrg["DROPUSD"] = Convert.ToDecimal(txtdropUSD.Value);
                    wrg["TARIFADIAUSD"] = Convert.ToDecimal(txttarifaUSD.Value);

                    wrg["BLOQUEAR"] =0;

                    DS.Tables[0].Rows.Add(wrg);
                    Session["DS"] = DS;
                    
                }
            }
            catch (Exception ex)
            {
                RadNotification1.Show("Verifique los datos " + ex.Message);
            }
        }

        protected void RdDetalle_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (Session["DS"] != null)
                {
                    DS = (DataSet)Session["DS"];
                }

                GridEditableItem editItem = e.Item as GridEditableItem;

                Hashtable newValues = new Hashtable();
                Hashtable oldValues = new Hashtable();

                e.Item.OwnerTableView.ExtractValuesFromItem(newValues, editItem);

                RadComboBox Rctipo = editItem.FindControl("cbotipocntr") as RadComboBox;
                RadComboBox Rctamo = editItem.FindControl("cbotamano") as RadComboBox;
                RadComboBox RctExp = editItem.FindControl("cboexpor") as RadComboBox;

                string wRctam = Rctamo.SelectedValue;
                string wRcExp = RctExp.SelectedValue;
                string wRctipo = Rctipo.SelectedValue;

                decimal txttarifa = 0;
                decimal txtdias = 0;
                decimal txtdrop = 0;
                decimal txtdepst = 0;
                decimal txtdropUSD = 0;
                decimal txttarifaUSD = 0;

                if (newValues["TARIFADIA"] != null)
                {
                    txttarifa = Convert.ToDecimal(newValues["TARIFADIA"]);
                }

                if (newValues["TARIFADIAUSD"] != null)
                {
                    txttarifaUSD = Convert.ToDecimal(newValues["TARIFADIAUSD"]);
                }

                if (newValues["DIAS_LIB"] != null)
                {
                    txtdias = Convert.ToDecimal(newValues["DIAS_LIB"]);
                }

                if (newValues["DROPOFF"] != null)
                {
                    txtdrop = Convert.ToDecimal(newValues["DROPOFF"]);
                }

                if (newValues["DROPUSD"] != null)
                {
                    txtdropUSD = Convert.ToDecimal(newValues["DROPUSD"]);
                }

                if (newValues["DEPOSITO"] != null)
                {
                    txtdepst = Convert.ToDecimal(newValues["DEPOSITO"]);
                }

                DataRow[] wrg = DS.Tables[0].Select("TIPOCNTR = '" + wRctipo + "' AND LINEA = '" + cboLINEA.SelectedValue + "' AND PUERTO = '" + cboPUERTO.SelectedValue + "' AND TAMANO='" + wRctam + "'", "");
                if (wrg.Length > 0)
                {

                    wrg[0]["TIPOCNTR"] = wRctipo.Trim();
                    wrg[0]["TAMANO"] = wRctam.Trim();
                    wrg[0]["TARIFADIA"] = txttarifa;
                    wrg[0]["DIAS_LIB"] = txtdias;
                    wrg[0]["EXPOR"] = wRcExp.Trim();
                    wrg[0]["DROPOFF"] = txtdrop;
                    wrg[0]["DEPOSITO"] = txtdepst;

                    wrg[0]["DROPUSD"] = txtdropUSD;
                    wrg[0]["TARIFADIAUSD"] = txttarifaUSD;


                }

                Session["DS"] = DS;

            }
            catch (Exception ex)
            {
                RadNotification1.Show("Verifique los datos " + ex.Message);
            }
        }

        protected void RbSalvar_Click(object sender, EventArgs e)
        {

            if (Session["DS"] != null)
            {
                DS = (DataSet)Session["DS"];
            }

            int nitem = 1;
            foreach(DataRow rg in DS.Tables[0].Rows)
            {
              if(rg.RowState != DataRowState.Deleted)
                {
                    rg["NUM_ITEM"] = nitem;
                    nitem++;
                }
            }
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
            {
                connection.Open();
                using (SqlTransaction tr = connection.BeginTransaction(IsolationLevel.Serializable))
                {

                    try
                    {
                        string sqlUpdateCommand = "DELETE FROM DETARIFA WHERE LINEA = '" +cboLINEA.SelectedValue + "' AND PUERTO='" + cboPUERTO.SelectedValue + "'";
                        SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                        Sqlcommand.Transaction = tr;
                        Sqlcommand.ExecuteNonQuery();

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                        {
                            bulkCopy.DestinationTableName = "DETARIFA";
                            bulkCopy.WriteToServer(DS.Tables[0]);
                            tr.Commit();
                            connection.Close();

                            RadNotification1.Show("Informacion grabada correctamente !! ");
                        }
                    }
                    catch (Exception ex)
                    {
                        string error = ex.Message;
                        tr.Rollback();
                        connection.Close();
                        RadNotification1.Show("Verifique los datos " + ex.Message);
                    }
                }
            }
        }

        protected void RdDetalle_PreRender(object sender, EventArgs e)
        {
            RadGrid Rg = (RadGrid)sender;

            if (Session["DS"] != null)
            {
                DS = (DataSet)Session["DS"];
            }

            int cont = 0;
            foreach (GridDataItem item in Rg.Items)
            {
                DataRow dr = DS.Tables[0].Rows[cont];
                RadComboBox Rctipo = new RadComboBox();
                RadComboBox Rctam = new RadComboBox();
                RadComboBox RcExp = new RadComboBox();

                RadComboBox cbtipo = new RadComboBox();
                RadComboBox cbtam = new RadComboBox();

                Rctipo =  item.FindControl("cbotipocntr") as RadComboBox;
                Rctam = item.FindControl("cbotamano") as RadComboBox;
                RcExp = item.FindControl("cboexpor") as RadComboBox;

                cbtipo = item.FindControl("cbotipocnt") as RadComboBox;
                cbtam = item.FindControl("cbotam") as RadComboBox;

                string wtip = Convert.ToString(dr["TIPOCNTR"]);
                string wtam = Convert.ToString(dr["TAMANO"]);
                string wexp = Convert.ToString(dr["EXPOR"]);


                if (Rctipo != null)
                {
                    string sqlSelectCommand = "SELECT CODIGO,NOMBRE FROM TIPOCNTR WHERE CODIGO ='" + wtip + "'";
                    empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTCargo = new DataTable();

                    Rctipo.ClearSelection();
                    Rctipo.Items.Clear();
                    adapter.Fill(DTCargo);
                    Rctipo.DataSource = DTCargo;
                    Rctipo.DataTextField = "NOMBRE";
                    Rctipo.DataValueField = "CODIGO";
                    Rctipo.SelectedValue = DTCargo.Rows[0]["CODIGO"].ToString();
                    Rctipo.Text = DTCargo.Rows[0]["NOMBRE"].ToString();
                    Rctipo.DataBind();

                }
                if (Rctam != null)
                {
                    string sqlSelectCommand = "SELECT CODIGO,DESCRIP FROM TAMCNTR WHERE CODIGO ='" + wtam + "'";
                    empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTCargo = new DataTable();

                    Rctam.ClearSelection();
                    Rctam.Items.Clear();
                    adapter.Fill(DTCargo);
                    Rctam.DataSource = DTCargo;
                    Rctam.DataTextField = "DESCRIP";
                    Rctam.DataValueField = "CODIGO";
                    Rctam.SelectedValue = DTCargo.Rows[0]["CODIGO"].ToString();
                    Rctam.Text = DTCargo.Rows[0]["DESCRIP"].ToString();
                    Rctam.DataBind();

                }

                if (RcExp != null)
                {
                    string sqlSelectCommand = "SELECT CODIGO,DESCRIP FROM TIPIMPOEXPO WHERE CODIGO ='" + wexp + "'";
                    empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTCargo = new DataTable();

                    RcExp.ClearSelection();
                    RcExp.Items.Clear();
                    adapter.Fill(DTCargo);
                    RcExp.DataSource = DTCargo;
                    RcExp.DataTextField = "DESCRIP";
                    RcExp.DataValueField = "CODIGO";
                    RcExp.SelectedValue = DTCargo.Rows[0]["CODIGO"].ToString();
                    RcExp.Text = DTCargo.Rows[0]["DESCRIP"].ToString();
                    RcExp.DataBind();

                }

                if (cbtipo != null)
                {
                    string sqlSelectCommand = "SELECT CODIGO,NOMBRE FROM TIPOCNTR WHERE CODIGO ='" + wtip + "'";
                    empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTCargo = new DataTable();

                    cbtipo.ClearSelection();
                    cbtipo.Items.Clear();
                    adapter.Fill(DTCargo);
                    cbtipo.DataSource = DTCargo;
                    cbtipo.DataTextField = "NOMBRE";
                    cbtipo.DataValueField = "CODIGO";
                    cbtipo.SelectedValue = DTCargo.Rows[0]["CODIGO"].ToString();
                    cbtipo.Text = DTCargo.Rows[0]["NOMBRE"].ToString();
                    cbtipo.DataBind();

                }
                if (cbtam != null)
                {
                    string sqlSelectCommand = "SELECT CODIGO,DESCRIP FROM TAMCNTR WHERE CODIGO ='" + wtam + "'";
                    empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTCargo = new DataTable();

                    cbtam.ClearSelection();
                    cbtam.Items.Clear();
                    adapter.Fill(DTCargo);
                    cbtam.DataSource = DTCargo;
                    cbtam.DataTextField = "DESCRIP";
                    cbtam.DataValueField = "CODIGO";
                    cbtam.SelectedValue = DTCargo.Rows[0]["CODIGO"].ToString();
                    cbtam.Text = DTCargo.Rows[0]["DESCRIP"].ToString();
                    cbtam.DataBind();

                }

                cont++;
            }
        }

    }
}