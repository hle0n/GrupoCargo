using System;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Collections;
using System.Web.UI;
//using Microsoft.Reporting.WebForms;
using Telerik.ReportViewer;
using Telerik.Reporting.Processing;
using System.Web;
using System.Linq;
using System.IO;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModFact
{
    public partial class frm_Preliquidacion : System.Web.UI.Page
    {
        string empresa = "";
        DataSet DtCargos = new DataSet();
        DataSet DtCarga = new DataSet();
        DataSet DtModifica = new DataSet();
        DataTable DsPreliquida = new DataTable();
        GeneralDAO GENDAO = new GeneralDAO();
        double WIva = 0;
        object objgenerales = (object)Activator.CreateInstance(System.Reflection.Assembly.Load("Parametros").GetType("Parametros.Generales.IMPUESTO"));

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = GENDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            WIva = Convert.ToDouble(objgenerales.GetType().GetProperty("XPIVA").GetValue(objgenerales, null).ToString());

            if (IsPostBack == false)
            {
                DtCargos.Tables.Add("FILEDET");
                DtCargos.Tables["FILEDET"].Columns.Add("CODIGO", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("NOMBRE", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("COST_PRP", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("VENT_PRP", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("MARG_PRP", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("MONEDA", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("COBRO_POR", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("IVA", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("MCIA", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("TASA", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("INGRESO", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("COSTOCOP", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("CMINIMA", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("MINIMA", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("COMENT", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("VENTACOP", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("MARGENCOP", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("COSTOMOD", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("VENTAMOD", typeof(Decimal));
                DtCargos.Tables["FILEDET"].Columns.Add("Bl_orig", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("GuiaAerea", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("CltAereo", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("csgAereo", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("cltMarit", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("Blconsig", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("BlNotify", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("AerOrig", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("AerDest", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("PortOrig", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("PortDest", typeof(string));
                DtCargos.Tables["FILEDET"].Columns.Add("NUM_ITEM", typeof(int));
                DtCargos.Tables["FILEDET"].Columns.Add("ACEPTADO", typeof(string));

                DtModifica.Tables.Add("FILEDET");
                DtModifica.Tables["FILEDET"].Columns.Add("CODIGO", typeof(string));
                DtModifica.Tables["FILEDET"].Columns.Add("NOMBRE", typeof(string));
                DtModifica.Tables["FILEDET"].Columns.Add("COST_PRP", typeof(Decimal));
                DtModifica.Tables["FILEDET"].Columns.Add("VENT_PRP", typeof(Decimal));
                DtModifica.Tables["FILEDET"].Columns.Add("MARG_PRP", typeof(Decimal));
                DtModifica.Tables["FILEDET"].Columns.Add("MONEDA", typeof(string));
                DtModifica.Tables["FILEDET"].Columns.Add("COBRO_POR", typeof(string));
                DtModifica.Tables["FILEDET"].Columns.Add("IVA", typeof(string));
                DtModifica.Tables["FILEDET"].Columns.Add("MCIA", typeof(Decimal));
                DtModifica.Tables["FILEDET"].Columns.Add("TASA", typeof(Decimal));
                DtModifica.Tables["FILEDET"].Columns.Add("INGRESO", typeof(string));
                DtModifica.Tables["FILEDET"].Columns.Add("COSTOCOP", typeof(Decimal));
                DtModifica.Tables["FILEDET"].Columns.Add("VENTACOP", typeof(Decimal));
                DtModifica.Tables["FILEDET"].Columns.Add("MARGENCOP", typeof(Decimal));
                DtModifica.Tables["FILEDET"].Columns.Add("COSTOMOD", typeof(Decimal));
                DtModifica.Tables["FILEDET"].Columns.Add("VENTAMOD", typeof(Decimal));
                DtModifica.Tables["FILEDET"].Columns.Add("NUM_ITEM", typeof(int));

                DtCarga.Tables.Add("DETCARGA");
                DtCarga.Tables["DETCARGA"].Columns.Add("DESCRIP", typeof(string));
                DtCarga.Tables["DETCARGA"].Columns.Add("PQT", typeof(string));
                DtCarga.Tables["DETCARGA"].Columns.Add("PESO", typeof(Decimal));
                DtCarga.Tables["DETCARGA"].Columns.Add("VOLUMEN", typeof(Decimal));
                DtCarga.Tables["DETCARGA"].Columns.Add("ESTC", typeof(string));
                DtCarga.Tables["DETCARGA"].Columns.Add("TIPOCARGA", typeof(string));
                DtCarga.Tables["DETCARGA"].Columns.Add("IMO", typeof(string));
                DtCarga.Tables["DETCARGA"].Columns.Add("EQUIPO", typeof(string));
                DtCarga.Tables["DETCARGA"].Columns.Add("TAMANO", typeof(string));
                DtCarga.Tables["DETCARGA"].Columns.Add("PESONETO", typeof(Decimal));
                DtCarga.Tables["DETCARGA"].Columns.Add("PESO_ORIG", typeof(Decimal));

                string sqlSelectCommand = "SELECT TOP 10 CODIGO,(RTRIM(CODIGO) + ' - ' + RTRIM(COD_CUST)) AS NOMBRE FROM FILECAB ORDER BY NOMBRE ";

                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                DataTable DTFile = new DataTable();
                adapter.Fill(DTFile);
                cboFILE_NUM.DataSource = DTFile;
                cboFILE_NUM.DataTextField = "NOMBRE";
                cboFILE_NUM.DataValueField = "CODIGO";
                cboFILE_NUM.DataBind();

                Session["DtCargos"] = DtCargos;
                Session["DtCarga"] = DtCarga;
                Session["DtModifica"] = DtModifica;

            }
            else
            {

                if (Session["DtCargos"] != null)
                    DtCargos = (DataSet)Session["DtCargos"];
            }
        }

        protected void cboFILE_NUM_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT TOP 10 CODIGO,(RTRIM(CODIGO) + ' - ' + RTRIM(COD_CUST)) AS NOMBRE FROM FILECAB WHERE CODIGO LIKE '" + e.Text + "%' ORDER BY NOMBRE ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTFile = new DataTable();
            adapter.Fill(DTFile);
            cboFILE_NUM.DataSource = DTFile;
            cboFILE_NUM.DataTextField = "NOMBRE";
            cboFILE_NUM.DataValueField = "CODIGO";
            cboFILE_NUM.DataBind();
        }

        protected void cboFILE_NUM_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboFILE_NUM.SelectedValue != null && cboFILE_NUM.SelectedValue != "")
            {
                RtnPesoKG.Value = 0;
                RtnVolM3.Value = 0;
                RtnPesoDiv.Value = 0;
                RtnVolmDiv.Value = 0;

                decimal wCostoUSD = 0;
                decimal wVentaUSD = 0;
                decimal wMargUSD = 0;
                decimal wCostoCOP = 0;
                decimal wVentaCOP = 0;
                decimal wMargCOP = 0;

                decimal wpaqt = 0;
                decimal wpeso = 0;
                decimal wvol = 0;
                int wCantCntr = 0;
                int wCntr40 = 0;
                int wCntr20 = 0;
                decimal wMcia = 0;
                decimal wpesoDiv = 0;
                decimal wvolDiv = 0;
                decimal wvalflete = 0;

                string cadena = cboFILE_NUM.Text.Trim();
                string[] wnit = cadena.Split('-');

                string sqlSelectCommand = "SELECT * FROM PRELIQUIDACION WHERE CODIGO = '" + wnit[0].ToString().Trim().ToUpper() + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                DataTable DsPreliquida = new DataTable();
                adapter.Fill(DsPreliquida);
                if (DsPreliquida.Rows.Count == 0)
                {
                    sqlSelectCommand = "SELECT TERCERO,RTRIM(TER_RAZONS) AS NOMBRE FROM TERCEROS WHERE TERCERO = '" + wnit[1].ToString().Trim() + "'";

                    adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTTercero = new DataTable();
                    adapter.Fill(DTTercero);
                    if (DTTercero.Rows.Count > 0)
                    {
                        DataRow dr = DTTercero.Rows[0];
                        RtxtTercero.Text = Convert.ToString(dr["NOMBRE"]);
                    }

                    DtCargos.Clear();
                    DtCarga.Clear();

                    if (wnit[0].ToString().Trim().Contains("M") || wnit[0].ToString().Trim().Contains("R") || wnit[0].ToString().Trim().Contains("S"))
                        RtxtTransporte.Text = "MARITIMO";

                    if (wnit[0].ToString().Trim().Contains("T"))
                        RtxtTransporte.Text = "TERRESTRE";

                    if (wnit[0].ToString().Trim().Contains("A"))
                        RtxtTransporte.Text = "AEREO";

                    sqlSelectCommand = "EXEC Sp_ConsFile_Preliq_FCLNew '" + wnit[0].ToString().Trim() + "'";
                    adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.Fill(DtCargos, "FILEDET");

                    if(DtCargos.Tables["FILEDET"].Rows.Count ==0)
                    {
                        sqlSelectCommand = "EXEC Sp_ConsultaFile_Preliq '" + wnit[0].ToString().Trim() + "'";
                        adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        adapter.Fill(DtCargos, "FILEDET");
                    }

                    if (DtCargos.Tables["FILEDET"].Rows.Count > 0)
                    {

                        foreach (DataRow wr in DtCargos.Tables["FILEDET"].Rows)
                        {

                            if (wr["COMENT"].ToString().Trim() != null)
                            {
                                if (wr["COMENT"].ToString().ToUpper().Contains("MAS IVA") || wr["COMENT"].ToString().ToUpper().Contains("+ IVA") || wr["COMENT"].ToString().ToUpper().Contains("+IVA"))
                                {
                                    if (wr["IVA"].ToString().ToUpper() != "S")
                                        wr["IVA"] = "S";
                                }
                            }
                        }

                        sqlSelectCommand = "EXEC Sp_TotalizaCarga_Preliq '" + wnit[0].ToString().Trim() + "'";
                        adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        adapter.Fill(DtCarga, "DETCARGA");

                        Session["DtCargos"] = DtCargos;
                        Session["DtCarga"] = DtCarga;
                        Session["DsPreliquida"] = DsPreliquida;

                        //-----actualizo HL 20250306 *************


                        DataRow rg = DtCargos.Tables["FILEDET"].Rows[0];

                        if (wnit[0].ToString().Trim().Contains("M") || wnit[0].ToString().Trim().Contains("R") || wnit[0].ToString().Trim().Contains("S"))
                        {
                            RtxBlGuia.Text = rg["Bl_orig"].ToString().Trim();
                            RtxConsignee.Text = rg["Blconsig"].ToString().Trim();
                            RtxNotify.Text = rg["BlNotify"].ToString().Trim();
                            RtxOrigen.Text = rg["PortOrig"].ToString().Trim();
                            RtxDestino.Text = rg["PortDest"].ToString().Trim();
                        }

                        if (wnit[0].ToString().Trim().Contains("T"))
                            RtxtTransporte.Text = "TERRESTRE";

                        if (wnit[0].ToString().Trim().Contains("A"))
                        {
                            RtxBlGuia.Text = rg["GuiaAerea"].ToString().Trim();
                            RtxConsignee.Text = rg["csgAereo"].ToString().Trim();
                            RtxNotify.Text = "";
                            RtxOrigen.Text = rg["AerOrig"].ToString().Trim();
                            RtxDestino.Text = rg["AerDest"].ToString().Trim();
                        }

                        RtnMercancia.Value = Convert.ToDouble(rg["MCIA"]);
                        wMcia = Convert.ToDecimal(rg["MCIA"]);

                        if (DtCarga.Tables["DETCARGA"].Rows.Count > 0)
                        {

                            foreach (DataRow dr in DtCarga.Tables["DETCARGA"].Rows)
                            {

                                wpaqt = wpaqt + Convert.ToDecimal(dr["PQT"]);
                                wpeso = wpeso + Convert.ToDecimal(dr["PESO"]);
                                wvol = wvol + Convert.ToDecimal(dr["VOLUMEN"]);

                                if (dr["TAMANO"].ToString().Trim() != "")
                                {
                                    wCantCntr++;

                                    switch (dr["TAMANO"].ToString().Trim())
                                    {
                                        case "40":
                                            wCntr40++;
                                            break;
                                        case "3":
                                            wCntr40++;
                                            break;
                                        case "45":
                                            wCntr40++;
                                            break;
                                        case "2":
                                            wCntr40++;
                                            break;
                                        case "20":
                                            wCntr20++;
                                            break;
                                        case "1":
                                            wCntr20++;
                                            break;
                                        default:
                                            wCntr20++;
                                            break;
                                    }
                                }

                            }

                            RtnPaquetes.Value = Convert.ToDouble(wpaqt);
                            RtnPesoKG.Value = Convert.ToDouble(wpeso);
                            RtnVolM3.Value = Convert.ToDouble(wvol);
                            RtnCantCntr.Value = wCantCntr;

                            if (RtnPesoKG.Value > 0)
                            {
                                RtnPesoDiv.Value = Convert.ToDouble(Math.Round(Convert.ToDecimal(RtnPesoKG.Value / 1000), 2));
                                wpesoDiv = Convert.ToDecimal(RtnPesoDiv.Value);
                            }

                            if (RtnVolM3.Value > 0)
                            {
                                RtnVolmDiv.Value = Convert.ToDouble(Math.Round(Convert.ToDecimal(RtnVolM3.Value / 6000), 2));
                                wvolDiv = Convert.ToDecimal(RtnVolmDiv.Value);
                            }
                        }

                        if (DtCargos.Tables["FILEDET"].Compute("SUM(COST_PRP)", "MONEDA='USD'").Equals(System.DBNull.Value))
                            wCostoUSD = 0;
                        else
                            wCostoUSD = Convert.ToDecimal(DtCargos.Tables["FILEDET"].Compute("SUM(COST_PRP)", "MONEDA='USD'"));

                        if (DtCargos.Tables["FILEDET"].Compute("SUM(VENT_PRP)", "MONEDA='USD'").Equals(System.DBNull.Value))
                            wVentaUSD = 0;
                        else
                            wVentaUSD = Convert.ToDecimal(DtCargos.Tables["FILEDET"].Compute("SUM(VENT_PRP)", "MONEDA='USD'"));

                        if (DtCargos.Tables["FILEDET"].Compute("SUM(MARG_PRP)", "MONEDA='USD'").Equals(System.DBNull.Value))
                            wMargUSD = 0;
                        else
                            wMargUSD = Convert.ToDecimal(DtCargos.Tables["FILEDET"].Compute("SUM(MARG_PRP)", "MONEDA='USD'"));


                        if (DtCargos.Tables["FILEDET"].Compute("SUM(COST_PRP)", "MONEDA='COP'").Equals(System.DBNull.Value))
                            wCostoCOP = 0;
                        else
                            wCostoCOP = Convert.ToDecimal(DtCargos.Tables["FILEDET"].Compute("SUM(COST_PRP)", "MONEDA='COP'"));

                        if (DtCargos.Tables["FILEDET"].Compute("SUM(VENT_PRP)", "MONEDA='COP'").Equals(System.DBNull.Value))
                            wVentaCOP = 0;
                        else
                            wVentaCOP = Convert.ToDecimal(DtCargos.Tables["FILEDET"].Compute("SUM(VENT_PRP)", "MONEDA='COP'"));

                        if (DtCargos.Tables["FILEDET"].Compute("SUM(MARG_PRP)", "MONEDA='COP'").Equals(System.DBNull.Value))
                            wMargCOP = 0;
                        else
                            wMargCOP = Convert.ToDecimal(DtCargos.Tables["FILEDET"].Compute("SUM(MARG_PRP)", "MONEDA='COP'"));

                        RtnCostoUSD.Value = Convert.ToDouble(wCostoUSD);
                        RtnVentaUSD.Value = Convert.ToDouble(wVentaUSD);
                        RtnMargenUSD.Value = Convert.ToDouble(wMargUSD);

                        RtnCostoCOP.Value = Convert.ToDouble(wCostoCOP);
                        RtnVentaCOP.Value = Convert.ToDouble(wVentaCOP);
                        RtnMargenCOP.Value = Convert.ToDouble(wMargCOP);

                        RtnMercancia.Value = Convert.ToDouble(rg["MCIA"]);

                        RdDetalle.DataSource = DtCargos.Tables["FILEDET"];
                        RdDetalle.DataBind();

                        RdCarga.DataSource = DtCarga.Tables["DETCARGA"];
                        RdCarga.DataBind();

                        ActualizaCargos();

                    }
                }
                else
                {
                    RadNotification1.Show("ESTE FILE YA SE ENCUENTRA LIQUIDADO  !!");
                }
            }

        }

        protected void cboCodigo_Init(object sender, EventArgs e)
        {
            string sqlSelectCommand = "SELECT TOP 10 CODIGO,(RTRIM(CODIGO) + ' - ' + RTRIM(DESCRIPC)) AS NOMBRE FROM OTR_CONCP ORDER BY NOMBRE ";
            empresa = GENDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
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

        protected void RdDetalle_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (Session["DtCargos"] != null)
                DtCargos = (DataSet)Session["DtCargos"];
            RdDetalle.DataSource = DtCargos.Tables["FILEDET"];
        }

        protected void RdDetalle_PreRender(object sender, EventArgs e)
        {
            RadGrid Rg = (RadGrid)sender;

            if (Session["DtCargos"] != null)
                DtCargos = (DataSet)Session["DtCargos"];
            int cont = 0;
            foreach (GridDataItem item in Rg.Items)
            {
                DataRow dr = DtCargos.Tables["FILEDET"].Rows[cont];

                RadComboBox RcCod = item.FindControl("cboCodigo") as RadComboBox;
                RadTextBox txtCod = item.FindControl("txtCodigo") as RadTextBox;
                RadComboBox RcCobro = item.FindControl("cboCobro") as RadComboBox;
                string wcob = "";
                string wcodigo = Convert.ToString(dr["CODIGO"]);

                if (txtCod != null)
                    txtCod.Text = wcodigo;

                if (RcCod != null)
                {
                    string sqlSelectCommand = "SELECT CODIGO,(RTRIM(CODIGO) + ' - ' + RTRIM(DESCRIPC)) AS NOMBRE FROM OTR_CONCP where CODIGO='" + wcodigo + "'";
                    empresa = GENDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    DataTable DtExterna = new DataTable();

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    RcCod.ClearSelection();
                    RcCod.Items.Clear();
                    adapter.Fill(DtExterna);
                    RcCod.DataSource = DtExterna;
                    RcCod.DataTextField = "NOMBRE";
                    RcCod.DataValueField = "CODIGO";
                    RcCod.DataBind();
                    RcCod.SelectedValue = wcodigo;
                    RcCod.Text = wcodigo;

                }
                if (RcCobro != null)
                {
                    wcob = Convert.ToString(dr["COBRO_POR"]);
                    string sqlSelectCommand = "SELECT UPPER(COBRO_POR) COBRO FROM TIPO_COBROPOR where COBRO_POR ='" + wcob + "'";
                    empresa = GENDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    DataTable DtExtCb = new DataTable();

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    RcCobro.ClearSelection();
                    RcCobro.Items.Clear();
                    adapter.Fill(DtExtCb);
                    RcCobro.DataSource = DtExtCb;
                    RcCobro.DataTextField = "COBRO";
                    RcCobro.DataValueField = "COBRO";
                    RcCobro.DataBind();
                    RcCobro.SelectedValue = wcob;
                    RcCobro.Text = wcob;

                }
                cont++;
            }
        }

        protected void cboCodigo_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT TOP 10 CODIGO,(RTRIM(CODIGO) + ' - ' + RTRIM(DESCRIPC)) AS NOMBRE FROM OTR_CONCP WHERE CODIGO LIKE '" + e.Text + "%' OR DESCRIPC LIKE '%" + e.Text + "%' ORDER BY NOMBRE ";
            empresa = GENDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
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

        protected void cboCodigo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            if (combo.SelectedValue != null && combo.SelectedValue != "")
            {

                var WRadGr = combo.NamingContainer.NamingContainer;
                if (WRadGr.GetType().ToString().Equals("Telerik.Web.UI.RadGrid"))
                {
                    RadGrid RadGridrg = (RadGrid)combo.NamingContainer.NamingContainer;

                    if (RadGridrg.MasterTableView.GetBatchColumnEditor("NOMBRE") != null)
                    {
                        var c = (RadGridrg.MasterTableView.GetBatchColumnEditor("NOMBRE") as GridTemplateColumnEditor).ContainerControl.Controls[1];


                        if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                        {
                            string WNomb = combo.Text.Trim();
                            RadTextBox ctrlTxt = (RadTextBox)c;
                            ctrlTxt.Text = WNomb;
                        }
                    }
                }
            }
        }

        protected void RdDetalle_InsertCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (Session["DtCargos"] != null)
                    DtCargos = (DataSet)Session["DtCargos"];

                int wnumitem = DtCargos.Tables["FILEDET"].Rows.Count + 50;

                GridEditableItem editableItem = e.Item as GridEditableItem;
                RadComboBox RcCod = editableItem.FindControl("cboCodigo") as RadComboBox;
                RadComboBox RcCobro = editableItem.FindControl("cboCobro") as RadComboBox;
                RadTextBox txtProd = editableItem.FindControl("RtxNombreCgoed") as RadTextBox;
                RadNumericTextBox txtCosto = editableItem.FindControl("TxnCostoed") as RadNumericTextBox;
                RadNumericTextBox txtVenta = editableItem.FindControl("TxnVentaed") as RadNumericTextBox;
                RadNumericTextBox txtMarg = editableItem.FindControl("TxnMargened") as RadNumericTextBox;
                RadNumericTextBox txtMinima = editableItem.FindControl("TxnMinimaed") as RadNumericTextBox;
                RadTextBox txtComent = editableItem.FindControl("RtxComented") as RadTextBox;
                //RadNumericTextBox txtCstcop = editableItem.FindControl("TxnCostoCOPed") as RadNumericTextBox;
                //RadNumericTextBox txtVntcop = editableItem.FindControl("TxnVentaCOPed") as RadNumericTextBox;
                //RadNumericTextBox txtMrgcop = editableItem.FindControl("TxnMargenCOPed") as RadNumericTextBox;
                RadNumericTextBox txtTasa = editableItem.FindControl("Txntasaed") as RadNumericTextBox;
                RadTextBox txtMoneda = editableItem.FindControl("RtxMonedaed") as RadTextBox;
                RadTextBox txtCobrop = editableItem.FindControl("RtxCobroPored") as RadTextBox;
                RadTextBox txtIva = editableItem.FindControl("RtxIVAed") as RadTextBox;
                RadTextBox txtIng = editableItem.FindControl("RtxInged") as RadTextBox;

                if (RcCod.SelectedValue != null && RcCod.SelectedValue != "")
                {
                    DataRow wr = DtCargos.Tables["FILEDET"].Rows[0];
                    DataRow wrg = DtCargos.Tables["FILEDET"].NewRow();
                    decimal wtasa = 0;
                    if (txtTasa.Value == null)
                        wtasa = 0;
                    else
                        wtasa = Convert.ToDecimal(txtTasa.Value);

                    wrg["CODIGO"] = RcCod.SelectedValue;
                    wrg["NOMBRE"] = txtProd.Text.Trim();
                    wrg["MCIA"] = 0;
                    wrg["COSTOMOD"] = 0;
                    wrg["VENTAMOD"] = 0;
                    wrg["NUM_ITEM"] = wnumitem;

                    wrg["Bl_orig"] = wr["Bl_orig"];
                    wrg["GuiaAerea"] = wr["GuiaAerea"];
                    wrg["CltAereo"] = wr["CltAereo"];
                    wrg["csgAereo"] = wr["csgAereo"];
                    wrg["cltMarit"] = wr["cltMarit"];
                    wrg["Blconsig"] = wr["Blconsig"];
                    wrg["BlNotify"] = wr["BlNotify"];
                    wrg["AerOrig"] = wr["AerOrig"];
                    wrg["AerDest"] = wr["AerDest"];
                    wrg["PortOrig"] = wr["PortOrig"];
                    wrg["PortDest"] = wr["PortDest"];

                    if (txtIva.Text == null)
                        wrg["IVA"] = "N";
                    else
                        wrg["IVA"] = txtIva.Text.Trim().ToUpper();

                    if (txtMoneda.Text == null)
                        wrg["MONEDA"] = "";
                    else
                        wrg["MONEDA"] = txtMoneda.Text.Trim().ToUpper();

                    if (txtIng.Text == null)
                        wrg["INGRESO"] = "";
                    else
                        wrg["INGRESO"] = txtIng.Text.Trim().ToUpper();

                    if (txtTasa.Value == null)
                        wrg["TASA"] = 0;
                    else
                        wrg["TASA"] = Convert.ToDecimal(txtTasa.Value);

                    if (txtCosto.Value == null)
                        wrg["COST_PRP"] = 0;
                    else
                        wrg["COST_PRP"] = Convert.ToDecimal(txtCosto.Value);

                    if (txtVenta.Value == null)
                        wrg["VENT_PRP"] = 0;
                    else
                        wrg["VENT_PRP"] = Convert.ToDecimal(txtVenta.Value);

                    if (txtMarg.Value == null)
                        wrg["MARG_PRP"] = Convert.ToDecimal(txtVenta.Value) - Convert.ToDecimal(txtCosto.Value);
                    else
                        wrg["MARG_PRP"] = Convert.ToDecimal(txtMarg.Value);

                    if (RcCobro.SelectedValue != null && RcCobro.SelectedValue != "")
                        wrg["COBRO_POR"] = RcCobro.SelectedValue;
                    else
                        wrg["COBRO_POR"] = "";

                    if (txtMinima.Value == null)
                    {
                        wrg["CMINIMA"] = 0;
                        wrg["MINIMA"] = 0;
                    }
                    else
                    {
                        wrg["CMINIMA"] = Convert.ToDecimal(txtCosto.Value);
                        wrg["MINIMA"] = txtMinima.Value;
                    }
                    if (txtComent.Text == null)
                        wrg["COMENT"] = "";
                    else
                        wrg["COMENT"] = txtComent.Text.Trim().ToUpper();

                    if (wrg["MONEDA"].ToString().Trim() == "USD")
                    {
                        wrg["COSTOCOP"] = Math.Round(Convert.ToDecimal(txtCosto.Value) * wtasa, 0);
                        wrg["VENTACOP"] = Math.Round(Convert.ToDecimal(txtVenta.Value) * wtasa, 0);
                        wrg["MARGENCOP"] = Math.Round(Convert.ToDecimal(txtVenta.Value) * wtasa, 0) - Math.Round(Convert.ToDecimal(txtCosto.Value) * wtasa, 0);
                    }
                    else
                    {
                        wrg["COSTOCOP"] = Convert.ToDecimal(txtCosto.Value);
                        wrg["VENTACOP"] = Convert.ToDecimal(txtVenta.Value);
                        wrg["MARGENCOP"] = Convert.ToDecimal(txtVenta.Value) - Convert.ToDecimal(txtCosto.Value);

                        //if (txtCstcop.Value == null)
                        //    wrg["COSTOCOP"] = 0;
                        //else
                        //    wrg["COSTOCOP"] = Convert.ToDecimal(txtCstcop.Value);

                        //if (txtVntcop.Value == null)
                        //    wrg["VENTACOP"] = 0;
                        //else
                        //    wrg["VENTACOP"] = Convert.ToDecimal(txtVntcop.Value);

                        //if (txtMrgcop.Value == null)
                        //    wrg["MARGENCOP"] = 0;
                        //else
                        //    wrg["MARGENCOP"] = Convert.ToDecimal(txtMrgcop.Value);
                    }

                    DtCargos.Tables["FILEDET"].Rows.Add(wrg);
                    Session["DtCargos"] = DtCargos;

                    ActualizaCargos();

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
                if (Session["DtCargos"] != null)
                    DtCargos = (DataSet)Session["DtCargos"];

                GridEditableItem editItem = e.Item as GridEditableItem;

                Hashtable newValues = new Hashtable();
                Hashtable oldValues = new Hashtable();

                e.Item.OwnerTableView.ExtractValuesFromItem(newValues, editItem);

                RadComboBox RcCod = editItem.FindControl("cboCodigo") as RadComboBox;
                RadComboBox RcCobro = editItem.FindControl("cboCobro") as RadComboBox;

                string nombre = "";
                string moneda = "";
                string cobropor = "";
                string iva = "";
                string ingreso = "";
                //decimal mcia = 0;
                string wCod = RcCod.SelectedValue;

                decimal wCosto = 0;
                decimal wVenta = 0;
                decimal wMarg = 0;
                decimal tasa = 0;
                decimal wCostoCOP = 0;
                decimal wVentaCOP = 0;
                decimal wMargCOP = 0;
                int witem = 0;

                if (newValues["NOMBRE"] != null)
                    nombre = newValues["NOMBRE"].ToString().Trim().ToUpper();

                if (newValues["MONEDA"] != null)
                    moneda = newValues["MONEDA"].ToString().Trim().ToUpper();

                if (RcCobro.SelectedValue != null)
                    cobropor = RcCobro.SelectedValue;

                if (newValues["IVA"] != null)
                    iva = newValues["IVA"].ToString().Trim().ToUpper();

                if (newValues["INGRESO"] != null)
                    ingreso = newValues["INGRESO"].ToString().Trim().ToUpper();

                if (newValues["COST_PRP"] != null)
                    wCosto = Convert.ToDecimal(newValues["COST_PRP"].ToString());

                if (newValues["VENT_PRP"] != null)
                    wVenta = Convert.ToDecimal(newValues["VENT_PRP"].ToString());

                if (newValues["MARG_PRP"] != null)
                    wMarg = Convert.ToDecimal(newValues["MARG_PRP"].ToString());

                if (newValues["TASA"] != null)
                    tasa = Convert.ToDecimal(newValues["TASA"].ToString());

                if (newValues["COSTOCOP"] != null)
                    wCostoCOP = Convert.ToDecimal(newValues["COSTOCOP"].ToString());
                if (newValues["VENTACOP"] != null)
                    wVentaCOP = Convert.ToDecimal(newValues["VENTACOP"].ToString());
                if (newValues["MARGENCOP"] != null)
                    wMargCOP = Convert.ToDecimal(newValues["MARGENCOP"].ToString());

                if (newValues["NUM_ITEM"] != null)
                    witem = Convert.ToInt32(newValues["NUM_ITEM"].ToString());

                //decimal wCostoMod = 0;
                //decimal wVentaMod = 0;

                if (moneda == "USD")
                {
                    wCostoCOP = Math.Round(wCosto * tasa, 0);
                    wVentaCOP = Math.Round(wVenta * tasa, 0);
                    wMargCOP = wVentaCOP - wCostoCOP;
                }

                DataRow[] wrg = DtCargos.Tables["FILEDET"].Select("CODIGO = '" + wCod + "' AND NUM_ITEM = " + witem.ToString(), "");
                if (wrg.Length > 0)
                {

                    wrg[0]["NOMBRE"] = nombre;
                    wrg[0]["COSTOMOD"] = 0;
                    wrg[0]["VENTAMOD"] = 0;
                    wrg[0]["MONEDA"] = moneda;
                    wrg[0]["COST_PRP"] = wCosto;
                    wrg[0]["VENT_PRP"] = wVenta;
                    wrg[0]["MARG_PRP"] = wMarg;
                    wrg[0]["IVA"] = iva;
                    wrg[0]["COSTOCOP"] = wCostoCOP;
                    wrg[0]["VENTACOP"] = wVentaCOP;
                    wrg[0]["MARGENCOP"] = wMargCOP;
                    wrg[0]["COBRO_POR"] = cobropor;
                    wrg[0]["INGRESO"] = ingreso;
                    wrg[0]["TASA"] = tasa;

                }

                Session["DtCargos"] = DtCargos;

                ActualizaCargos();


            }
            catch (Exception ex)
            {
                RadNotification1.Show("Verifique los datos " + ex.Message);
            }

        }

        protected void cboCobro_Init(object sender, EventArgs e)
        {
            string sqlSelectCommand = "SELECT UPPER(COBRO_POR) COBRO FROM TIPO_COBROPOR ORDER BY COBRO ";
            empresa = GENDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTCargo = new DataTable();

            RadComboBox combo = (RadComboBox)sender;
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DTCargo);
            combo.DataSource = DTCargo;
            combo.DataTextField = "COBRO";
            combo.DataValueField = "COBRO";
            combo.DataBind();
        }

        protected void cboCobro_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT TOP 10 UPPER(COBRO_POR) COBRO FROM TIPO_COBROPOR WHERE COBRO_POR LIKE '%" + e.Text + "%' ORDER BY COBRO ";
            empresa = GENDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTCargo = new DataTable();

            RadComboBox combo = (RadComboBox)sender;
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DTCargo);
            combo.DataSource = DTCargo;
            combo.DataTextField = "COBRO";
            combo.DataValueField = "COBRO";
            combo.DataBind();

        }

        void ActualizaCargos()
        {

            try
            {
                if (Session["DtCargos"] != null)
                    DtCargos = (DataSet)Session["DtCargos"];

                if (Session["DtCarga"] != null)
                    DtCarga = (DataSet)Session["DtCarga"];

                string cadena = cboFILE_NUM.Text.Trim();
                string[] wnit = cadena.Split('-');

                decimal wpaqt = 0;
                decimal wpeso = 0;
                decimal wvol = 0;
                int wCantCntr = 0;
                int wCntr40 = 0;
                int wCntr20 = 0;
                decimal wMcia = 0;
                decimal wpesoDiv = 0;
                decimal wvolDiv = 0;
                decimal wvalflete = 0;

                if (Session["DtModifica"] != null)
                    DtModifica = (DataSet)Session["DtModifica"];

                DtModifica.Clear();


                //DataRow rg = DtCargos.Tables["FILEDET"].Rows[0];

                //DataRow[] wr = DtCargos.Tables["FILEDET"].Select("CODIGO='428'");           // Codigo de identificacion del flete  428
                //if (wr.Length > 0)
                //{
                //    wvalflete = Convert.ToDecimal(wr[0]["VENT_PRP"]);
                //}

                //if (wnit[0].ToString().Trim().Contains("M") || wnit[0].ToString().Trim().Contains("R") || wnit[0].ToString().Trim().Contains("S"))
                //{
                //    RtxBlGuia.Text = rg["Bl_orig"].ToString().Trim();
                //    RtxConsignee.Text = rg["Blconsig"].ToString().Trim();
                //    RtxNotify.Text = rg["BlNotify"].ToString().Trim();
                //    RtxOrigen.Text = rg["PortOrig"].ToString().Trim();
                //    RtxDestino.Text = rg["PortDest"].ToString().Trim();
                //}

                //if (wnit[0].ToString().Trim().Contains("T"))
                //    RtxtTransporte.Text = "TERRESTRE";

                //if (wnit[0].ToString().Trim().Contains("A"))
                //{
                //    RtxBlGuia.Text = rg["GuiaAerea"].ToString().Trim();
                //    RtxConsignee.Text = rg["csgAereo"].ToString().Trim();
                //    RtxNotify.Text = "";
                //    RtxOrigen.Text = rg["AerOrig"].ToString().Trim();
                //    RtxDestino.Text = rg["AerDest"].ToString().Trim();
                //}

                ////////////////////
                //RtnMercancia.Value = Convert.ToDouble(rg["MCIA"]);
                //wMcia = Convert.ToDecimal(rg["MCIA"]);

                if (DtCarga.Tables["DETCARGA"].Rows.Count > 0)
                {

                    foreach (DataRow dr in DtCarga.Tables["DETCARGA"].Rows)
                    {

                        wpaqt = wpaqt + Convert.ToDecimal(dr["PQT"]);
                        wpeso = wpeso + Convert.ToDecimal(dr["PESO"]);
                        wvol = wvol + Convert.ToDecimal(dr["VOLUMEN"]);

                        if (dr["TAMANO"].ToString().Trim() != "")
                        {
                            wCantCntr++;

                            switch (dr["TAMANO"].ToString().Trim())
                            {
                                case "40":
                                    wCntr40++;
                                    break;
                                case "3":
                                    wCntr40++;
                                    break;
                                case "45":
                                    wCntr40++;
                                    break;
                                case "2":
                                    wCntr40++;
                                    break;
                                case "20":
                                    wCntr20++;
                                    break;
                                case "1":
                                    wCntr20++;
                                    break;
                                default:
                                    wCntr20++;
                                    break;
                            }
                        }

                    }

                    RtnPaquetes.Value = Convert.ToDouble(wpaqt);
                    RtnPesoKG.Value = Convert.ToDouble(wpeso);
                    RtnVolM3.Value = Convert.ToDouble(wvol);
                    RtnCantCntr.Value = wCantCntr;

                    if (RtnPesoKG.Value > 0)
                    {
                        RtnPesoDiv.Value = Convert.ToDouble(Math.Round(Convert.ToDecimal(RtnPesoKG.Value / 1000), 2));
                        wpesoDiv = Convert.ToDecimal(RtnPesoDiv.Value);
                    }

                    if (RtnVolM3.Value > 0)
                    {
                        RtnVolmDiv.Value = Convert.ToDouble(Math.Round(Convert.ToDecimal(RtnVolM3.Value / 6000), 2));
                        wvolDiv = Convert.ToDecimal(RtnVolmDiv.Value);
                    }
                }

                decimal wCostoUSD = 0;
                decimal wVentaUSD = 0;
                decimal wMargUSD = 0;
                decimal wCostoCOP = 0;
                decimal wVentaCOP = 0;
                decimal wMargCOP = 0;
                decimal wCostoMod = 0;
                decimal wVentaMod = 0;
                decimal wCostoPRP = 0;
                decimal wVentaPRP = 0;
                decimal wTCostoMod = 0;
                decimal wTVentaMod = 0;
                decimal cwMinima = 0;
                decimal wMinima = 0;
                decimal wTasa = 0;
                //decimal wCollFee = 0;

                foreach (DataRow dr in DtCargos.Tables["FILEDET"].Rows)
                {
                    if (dr.RowState != DataRowState.Deleted)
                    {
                        wCostoMod = 0;
                        wVentaMod = 0;
                        cwMinima = 0;
                        wMinima = 0;

                        if (string.IsNullOrEmpty(dr["CMINIMA"].ToString()))
                        {
                            cwMinima = 0;
                        }
                        else
                        {
                            cwMinima = Convert.ToDecimal(dr["CMINIMA"]);
                        }
                        if (string.IsNullOrEmpty(dr["MINIMA"].ToString()))
                        {
                            wMinima = 0;
                        }
                        else
                        {
                            wMinima = Convert.ToDecimal(dr["MINIMA"]);
                        }

                        if (string.IsNullOrEmpty(dr["TASA"].ToString()))
                        {
                            wTasa = 0;
                        }
                        else
                        {
                            wTasa = Convert.ToDecimal(dr["TASA"]);
                        }

                        wCostoPRP = Convert.ToDecimal(dr["COST_PRP"]);
                        wVentaPRP = Convert.ToDecimal(dr["VENT_PRP"]);

                        if (dr["MONEDA"].ToString().Trim() == "USD")
                        {
                            wCostoUSD = wCostoUSD + Convert.ToDecimal(dr["COST_PRP"]);
                            wVentaUSD = wVentaUSD + Convert.ToDecimal(dr["VENT_PRP"]);
                            wMargUSD = wMargUSD + Convert.ToDecimal(dr["MARG_PRP"]);

                        }
                        else
                        {
                            wCostoCOP = wCostoCOP + Convert.ToDecimal(dr["COSTOCOP"]);
                            wVentaCOP = wVentaCOP + Convert.ToDecimal(dr["VENTACOP"]);
                            wMargCOP = wMargCOP + Convert.ToDecimal(dr["MARGENCOP"]);
                        }

                        if (wnit[0].ToString().Trim().Contains("M") || wnit[0].ToString().Trim().Contains("R") || wnit[0].ToString().Trim().Contains("S") || wnit[0].ToString().Trim().Contains("F") || wnit[0].ToString().Trim().Contains("T") || wnit[0].ToString().Trim().Contains("B"))
                        {
                            string wcobro = dr["COBRO_POR"].ToString().Trim().ToUpper();

                            //if (dr["CODIGO"].ToString().Trim() == "412")
                            //{
                            //    wCollFee = wvalflete * (Math.Round(Convert.ToDecimal(2) / Convert.ToDecimal(100), 2));
                            //    wVentaMod = wCollFee;
                            //    wTCostoMod = 0;
                            //    wTVentaMod = wTVentaMod + wVentaMod;
                            //}

                            if (wcobro.Contains("CNTR"))
                            {
                                if (wcobro.Contains("20"))
                                {
                                    wCostoMod = wCostoPRP * wCntr20;
                                    wVentaMod = wVentaPRP * wCntr20;
                                }
                                else
                                {
                                    if (wcobro.Contains("40"))
                                    {
                                        wCostoMod = wCostoPRP * wCntr40;
                                        wVentaMod = wVentaPRP * wCntr40;
                                    }
                                    else
                                    {
                                        wCostoMod = wCostoPRP * wCantCntr;
                                        wVentaMod = wVentaPRP * wCantCntr;
                                    }
                                }


                                if (dr["IVA"].ToString().Trim() == "S" && dr["INGRESO"].ToString().Trim() == "T")
                                {
                                    wCostoMod = wCostoMod * (1 + Math.Round(Convert.ToDecimal(WIva) / Convert.ToDecimal(100), 2));
                                    wVentaMod = wVentaMod * (1 + Math.Round(Convert.ToDecimal(WIva) / Convert.ToDecimal(100), 2));
                                }
                                wTCostoMod = wTCostoMod + wCostoMod;
                                wTVentaMod = wTVentaMod + wVentaMod;
                            }

                            //if (wcobro.Contains("MCIA"))          // YA SE VALIDA DESDE EL PROCEDIMIENTO ALMACENADO
                            //{
                                
                            //    if (wTasa > 0)
                            //    {
                            //        //wVentaMod = Math.Round((wMcia * Convert.ToDecimal(0.0028)) / wTasa, 2);
                            //        //wVentaMod = Math.Round((wMcia * Convert.ToDecimal(0.0028)), 2);
                            //        //if (wMinima > wVentaMod)
                            //        //{
                            //        //    wVentaMod = wMinima;
                            //        //    wCostoMod = Math.Round(wMcia * (wCostoUSD/100), 2);

                            //        //}

                            //        wVentaMod = Math.Round((wMcia * Convert.ToDecimal(0.0028)), 2);
                            //        wCostoMod = Math.Round(wMcia * (wCostoUSD / 100), 2);
                            //        if (wMinima > wVentaMod)
                            //        {
                            //            wVentaMod = wMinima;

                            //        }

                            //    }
                            //    else
                            //        wVentaMod = 0;

                            //    if (dr["IVA"].ToString().Trim() == "S" && dr["INGRESO"].ToString().Trim() == "T")
                            //    {
                            //        wCostoMod = wCostoMod * (1 + Math.Round(Convert.ToDecimal(WIva) / Convert.ToDecimal(100), 2));
                            //        wVentaMod = wVentaMod * (1 + Math.Round(Convert.ToDecimal(WIva) / Convert.ToDecimal(100), 2));
                            //    }
                            //    wTCostoMod = wTCostoMod + wCostoMod;
                            //    wTVentaMod = wTVentaMod + wVentaMod;
                            //}

                            if (wcobro.Contains("W/M") || wcobro.Contains("KG"))
                            {
                                if (wvol > wpesoDiv)
                                {
                                    wCostoMod = wCostoPRP * wvol;
                                    wVentaMod = wVentaPRP * wvol;
                                }
                                else
                                {
                                    //wCostoMod = wCostoPRP * wpeso;
                                    //wVentaMod = wVentaPRP * wpeso;
                                    wCostoMod = wCostoPRP * wpesoDiv;
                                    wVentaMod = wVentaPRP * wpesoDiv;
                                }

                                if (wCostoMod < cwMinima)        //  Validar si el valor por peso volumen es menor a la minima en las tarifas
                                {
                                    if(dr["INGRESO"].ToString().Trim() == "P")
                                    {
                                        wCostoMod = 0;
                                    }
                                    else
                                    {
                                        wCostoMod = cwMinima;
                                    }
                                    
                                }

                                if (wVentaMod < wMinima)        //  Validar si el valor por peso volumen es menor a la minima en las tarifas
                                {
                                    wVentaMod = wMinima;
                                }
                                if (dr["IVA"].ToString().Trim() == "S" && dr["INGRESO"].ToString().Trim() == "T")
                                {
                                    decimal wvaliva = Math.Round(Convert.ToDecimal(WIva) / Convert.ToDecimal(100), 2);
                                    wvaliva = wvaliva + 1;
                                    wCostoMod = wCostoMod * wvaliva;
                                    wVentaMod = wVentaMod * wvaliva;
                                }
                                wTCostoMod = wTCostoMod + wCostoMod;
                                wTVentaMod = wTVentaMod + wVentaMod;
                            }

                        }

                        if (wnit[0].ToString().Trim().Contains("A"))
                        {

                            if (dr["COBRO_POR"].ToString().Trim().ToUpper().Contains("W/M"))
                            {
                                if (wvolDiv > wpeso)
                                {
                                    wCostoMod = wCostoPRP * wvolDiv;
                                    wVentaMod = wVentaPRP * wvolDiv;
                                }
                                else
                                {
                                    wCostoMod = wCostoPRP * wpeso;
                                    wVentaMod = wVentaPRP * wpeso;
                                }

                                if (wCostoMod < cwMinima)        //  Validar si el valor por peso volumen es menor a la minima en las tarifas
                                {
                                    wCostoMod = cwMinima;
                                }

                                if (wVentaMod < wMinima)        //  Validar si el valor por peso volumen es menor a la minima en las tarifas
                                {
                                    wVentaMod = wMinima;
                                }

                                if (dr["IVA"].ToString().Trim() == "S" && dr["INGRESO"].ToString().Trim() == "T")
                                {
                                    wCostoMod = wCostoMod * (1 + Math.Round(Convert.ToDecimal(WIva) / Convert.ToDecimal(100), 2));
                                    wVentaMod = wVentaMod * (1 + Math.Round(Convert.ToDecimal(WIva) / Convert.ToDecimal(100), 2));
                                }
                                wTCostoMod = wTCostoMod + wCostoMod;
                                wTVentaMod = wTVentaMod + wVentaMod;
                            }
                        }


                        if (wCostoMod == 0 && wVentaMod == 0)
                        {
                            if (dr["IVA"].ToString().Trim() == "S" && dr["INGRESO"].ToString().Trim() == "T")
                            {
                                decimal wvaliva = Math.Round(Convert.ToDecimal(WIva) / Convert.ToDecimal(100), 2);
                                wvaliva = wvaliva + 1;
                                wCostoMod = wCostoPRP * wvaliva;
                                wVentaMod = wVentaPRP * wvaliva;
                            }
                            wTCostoMod = wTCostoMod + wCostoMod;
                            wTVentaMod = wTVentaMod + wVentaMod;
                        }

                        dr["COSTOMOD"] = wCostoMod;
                        dr["VENTAMOD"] = wVentaMod;

                        if (wCostoMod > 0 || wVentaMod > 0)
                        {
                            pnCambio.Visible = true;

                            DataRow wrg = DtModifica.Tables["FILEDET"].NewRow();
                            decimal wtasa = 0;
                            wtasa = Convert.ToDecimal(dr["TASA"]);

                            wrg["CODIGO"] = dr["CODIGO"];
                            wrg["NOMBRE"] = dr["NOMBRE"];
                            wrg["COST_PRP"] = dr["COSTOMOD"];
                            wrg["VENT_PRP"] = dr["VENTAMOD"];
                            wrg["MARG_PRP"] = wVentaMod - wCostoMod;
                            wrg["MONEDA"] = dr["MONEDA"];
                            wrg["COBRO_POR"] = dr["COBRO_POR"];
                            wrg["IVA"] = dr["IVA"];
                            wrg["MCIA"] = dr["MCIA"];
                            wrg["TASA"] = dr["TASA"];
                            wrg["INGRESO"] = dr["INGRESO"];
                            if (wrg["MONEDA"].ToString().Trim() == "USD")
                            {
                                if (wrg["IVA"].ToString().Trim() == "S" && wrg["INGRESO"].ToString().Trim() == "T")
                                {
                                    wrg["COSTOCOP"] = Math.Round(wCostoMod * wtasa, 0);
                                    wrg["VENTACOP"] = Math.Round(wVentaMod * wtasa, 0);
                                    wrg["MARGENCOP"] = Math.Round(wVentaMod * wtasa, 0) - Math.Round(wCostoMod * wtasa, 0);
                                }
                                else
                                {
                                    wrg["COSTOCOP"] = Math.Round(wCostoMod * wtasa, 0);
                                    wrg["VENTACOP"] = Math.Round(wVentaMod * wtasa, 0);
                                    wrg["MARGENCOP"] = Math.Round(wVentaMod * wtasa, 0) - Math.Round(wCostoMod * wtasa, 0);
                                }

                            }
                            else
                            {
                                wrg["COSTOCOP"] = dr["COSTOCOP"];
                                wrg["VENTACOP"] = dr["VENTACOP"];
                                wrg["MARGENCOP"] = dr["MARGENCOP"];
                            }

                            wrg["COSTOMOD"] = dr["COSTOMOD"];
                            wrg["VENTAMOD"] = dr["VENTAMOD"];
                            wrg["NUM_ITEM"] = dr["NUM_ITEM"];

                            DtModifica.Tables["FILEDET"].Rows.Add(wrg);
                        }
                    }
                }

                Session["DtCargos"] = DtCargos;
                Session["DtCarga"] = DtCarga;
                Session["DtModifica"] = DtModifica;

                RdDetalle.DataSource = DtCargos.Tables["FILEDET"];
                RdDetalle.DataBind();
                RdCarga.DataSource = DtCarga.Tables["DETCARGA"];
                RdCarga.DataBind();
                RdModifica.DataSource = DtModifica.Tables["FILEDET"];
                RdModifica.DataBind();

                RtnCostoUSD.Value = Convert.ToDouble(wCostoUSD);
                RtnVentaUSD.Value = Convert.ToDouble(wVentaUSD);
                RtnMargenUSD.Value = Convert.ToDouble(wMargUSD);

                RtnCostoCOP.Value = Convert.ToDouble(wCostoCOP);
                RtnVentaCOP.Value = Convert.ToDouble(wVentaCOP);
                RtnMargenCOP.Value = Convert.ToDouble(wMargCOP);

                RtnCostoModif.Value = Convert.ToDouble(wTCostoMod);
                RtnVentaModif.Value = Convert.ToDouble(wTVentaMod);

            }
            catch (Exception ex)
            {
                RadNotification1.Show("Verifique los datos " + ex.Message);
            }
        }

        protected void RbSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["DtCargos"] != null)
                    DtCargos = (DataSet)Session["DtCargos"];

                if (Session["DtModifica"] != null)
                    DtModifica = (DataSet)Session["DtModifica"];

                if (Session["DsPreliquida"] != null)
                    DsPreliquida = (DataTable)Session["DsPreliquida"];


                if (DtCargos.Tables["FILEDET"].Rows.Count > 0)
                {
                    string cadena = cboFILE_NUM.Text.Trim();
                    string[] wnit = cadena.Split('-');

                    DataTable DsFileCab = new DataTable();

                    string sqlSelectCommand = "SELECT * FROM FILECAB WHERE CODIGO = '" + wnit[0].ToString().Trim() + "'";
                    empresa = GENDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.Fill(DsFileCab);

                    DataRow rgcab = DsFileCab.Rows[0];
                    sqlSelectCommand = "SELECT * FROM FILEDET WHERE 1=2";
                    adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DsFiledet = new DataTable();
                    adapter.Fill(DsFiledet);
                    int cons = 1;
                    foreach (DataRow dr in DtCargos.Tables["FILEDET"].Rows)
                    {
                        if (dr.RowState != DataRowState.Deleted)
                        {
                            DataRow rgn = DsFiledet.NewRow();

                            rgn["DOCUMEN"] = rgcab["DOCUMEN"];
                            rgn["NUMERO"] = rgcab["NUMERO"];
                            rgn["CGO"] = dr["CODIGO"].ToString().Trim();
                            rgn["DESCRIP"] = dr["NOMBRE"].ToString().Trim().ToUpper();
                            rgn["COBRO_POR"] = dr["COBRO_POR"].ToString().Trim().ToUpper();
                            rgn["RATE_PER"] = dr["COBRO_POR"].ToString().Trim().ToUpper();
                            rgn["MONEDA"] = dr["MONEDA"].ToString().Trim().ToUpper();
                            rgn["FACTURA"] = "";
                            rgn["TIPOACT"] = "";
                            rgn["TERCERO2"] = "";
                            rgn["COMENTARIO"] = "";
                            rgn["FACTURADO"] = 0;
                            rgn["COMISION"] = 0;
                            rgn["NETO"] = 0;
                            rgn["NUM_ITEM"] = cons;
                            rgn["COST_COLL"] = 0;
                            rgn["VENT_COLL"] = 0;
                            rgn["MARG_COLL"] = 0;
                            rgn["RATE"] = dr["VENT_PRP"];
                            rgn["COST_PRP"] = dr["COST_PRP"];
                            rgn["VENT_PRP"] = dr["VENT_PRP"];
                            rgn["MARG_PRP"] = dr["MARG_PRP"];
                            rgn["BLOQUEAR"] = false;
                            rgn["INGRESO"] = dr["INGRESO"].ToString().Trim().ToUpper();
                            rgn["IVA"] = dr["IVA"].ToString().Trim().ToUpper();
                            rgn["ACEPTADO"] = dr["ACEPTADO"].ToString().Trim().ToUpper();

                            DataRow rgpr = DsPreliquida.NewRow();
                            rgpr["CODIGO"] = wnit[0].ToString().Trim();
                            rgpr["CGO"] = dr["CODIGO"].ToString().Trim();
                            rgpr["DESCRIP"] = dr["NOMBRE"].ToString().Trim().ToUpper();
                            rgpr["DESCRIPNEW"] = "";

                            rgpr["COSTO"] = dr["COST_PRP"];
                            rgpr["COSTONEW"] = dr["COSTOMOD"];
                            rgpr["VENTA"] = dr["VENT_PRP"];
                            rgpr["VENTANEW"] = dr["VENTAMOD"];
                            rgpr["IVA"] = dr["IVA"];
                            rgpr["IVANEW"] = dr["IVA"];

                            rgpr["COBROPOR"] = dr["COBRO_POR"];
                            rgpr["COBROPORNEW"] = dr["COBRO_POR"];
                            rgpr["MONEDA"] = dr["MONEDA"];
                            rgpr["MONEDANEW"] = dr["MONEDA"];
                            rgpr["MODIFICO"] = 1;
                            rgpr["PESO"] = 0;
                            rgpr["VOLUMEN"] = 0;
                            rgpr["PESODIV"] = 0;
                            rgpr["VOLUMENDIV"] = 0;
                            rgpr["PESOMOD"] = 0;
                            rgpr["VOLUMENMOD"] = 0;
                            rgpr["COMENTARIO"] = dr["COMENT"];
                            rgpr["CMINIMA"] = dr["CMINIMA"];
                            rgpr["MINIMA"] = dr["MINIMA"];
                            rgpr["FECHA_CREA"] = DateTime.Today;
                            rgpr["Bl_orig"] = dr["Bl_orig"];
                            rgpr["GuiaAerea"] = dr["GuiaAerea"];
                            rgpr["CltAereo"] = dr["CltAereo"];
                            rgpr["csgAereo"] = dr["csgAereo"];
                            rgpr["cltMarit"] = dr["cltMarit"];
                            rgpr["Blconsig"] = dr["Blconsig"];
                            rgpr["BlNotify"] = dr["BlNotify"];
                            rgpr["AerOrig"] = dr["AerOrig"];
                            rgpr["AerDest"] = dr["AerDest"];
                            rgpr["PortOrig"] = dr["PortOrig"];
                            rgpr["PortDest"] = dr["PortDest"];
                            rgpr["TotCostoUSD"] = 0;
                            rgpr["TotVentaUSD"] = 0;
                            rgpr["TotCostoCOP"] = 0;
                            rgpr["TotVentaCOP"] = 0;
                            rgpr["NUM_ITEM"] = cons;
                            rgpr["TASA"] = dr["TASA"];
                            rgpr["INGRESO"] = dr["INGRESO"];
                            rgpr["ACEPTADO"] = dr["ACEPTADO"].ToString().Trim().ToUpper();

                            if (DtModifica.Tables["FILEDET"].Rows.Count > 0)
                            {

                                DataRow[] wwr = DtModifica.Tables["FILEDET"].Select("NUM_ITEM ='" + dr["NUM_ITEM"].ToString() + "' AND COBRO_POR ='" + dr["COBRO_POR"].ToString().Trim() + "'", "");

                                if (wwr.Length > 0)
                                {
                                    
                                    rgn["RATE"] = wwr[0]["VENT_PRP"];
                                    rgn["COST_PRP"] = wwr[0]["COST_PRP"];
                                    rgn["VENT_PRP"] = wwr[0]["VENT_PRP"];
                                    rgn["MARG_PRP"] = wwr[0]["MARG_PRP"];
                                    rgn["BLOQUEAR"] = false;

                                    ///////////////////    registro preliquidacion

                                    rgpr["COSTO"] = dr["COST_PRP"];
                                    rgpr["COSTONEW"] = wwr[0]["COST_PRP"];
                                    rgpr["VENTA"] = dr["VENT_PRP"];
                                    rgpr["VENTANEW"] = wwr[0]["VENT_PRP"];
                                    rgpr["IVA"] = dr["IVA"];
                                    rgpr["IVANEW"] = wwr[0]["IVA"];
 
                                    ////////////////////
                                }
                            }

                            DsFiledet.Rows.Add(rgn);

                            DsPreliquida.Rows.Add(rgpr);

                            cons++;
                        }

                    }
                    //*******************************  cambio grabacion


                    decimal TotCostoUSD = 0;
                    decimal TotVentaUSD = 0;
                    decimal TotCostoCOP = 0;
                    decimal TotVentaCOP = 0;

                    foreach (DataRow rgs in DsPreliquida.Rows)
                    {

                        if (rgs["MONEDA"].ToString().Trim() == "USD")
                        {
                            if (Convert.ToDecimal(rgs["COSTONEW"]) > 0)
                                TotCostoUSD = TotCostoUSD + Convert.ToDecimal(rgs["COSTONEW"]);
                            else
                                TotCostoUSD = TotCostoUSD + Convert.ToDecimal(rgs["COSTO"]);

                            if (Convert.ToDecimal(rgs["VENTANEW"]) > 0)
                                TotVentaUSD = TotVentaUSD + Convert.ToDecimal(rgs["VENTANEW"]);
                            else
                                TotVentaUSD = TotVentaUSD + Convert.ToDecimal(rgs["VENTA"]);

                        }
                        else
                        {
                            if (Convert.ToDecimal(rgs["COSTONEW"]) > 0)
                                TotCostoCOP = TotCostoCOP + Convert.ToDecimal(rgs["COSTONEW"]);
                            else
                                TotCostoCOP = TotCostoCOP + Convert.ToDecimal(rgs["COSTO"]);

                            if (Convert.ToDecimal(rgs["VENTANEW"]) > 0)
                                TotVentaCOP = TotVentaCOP + Convert.ToDecimal(rgs["VENTANEW"]);
                            else
                                TotVentaCOP = TotVentaCOP + Convert.ToDecimal(rgs["VENTA"]);
                        }
                    }

                    int cuenta = 1;
                    foreach (DataRow rgs in DsPreliquida.Rows)
                    {
                        rgs["NUM_ITEM"] = cuenta;
                        rgs["TotCostoUSD"] = TotCostoUSD;
                        rgs["TotVentaUSD"] = TotVentaUSD;
                        rgs["TotCostoCOP"] = TotCostoCOP;
                        rgs["TotVentaCOP"] = TotVentaCOP;
                        cuenta++;
                    }

                    cuenta = 1;
                    foreach (DataRow rgs in DsFiledet.Rows)
                    {
                        rgs["NUM_ITEM"] = cuenta;
                        cuenta++;
                    }

                    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
                    {
                        connection.Open();
                        using (SqlTransaction tr = connection.BeginTransaction(IsolationLevel.Serializable))
                        {

                            try
                            {
                                string sqlUpdateCommand = "DELETE FROM FILEDET WHERE NUMERO = '" + rgcab["NUMERO"] + "'";
                                SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                                Sqlcommand.Transaction = tr;
                                Sqlcommand.ExecuteNonQuery();

                                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                {
                                    bulkCopy.DestinationTableName = "FILEDET";
                                    bulkCopy.WriteToServer(DsFiledet);
                                    bulkCopy.DestinationTableName = "PRELIQUIDACION";
                                    bulkCopy.WriteToServer(DsPreliquida);
                                }

                                tr.Commit();
                                connection.Close();

                                RdCarga.DataSource = null;
                                RdDetalle.DataSource = null;
                                RdCarga.DataBind();
                                RdDetalle.DataBind();
                                DtCargos.Clear();
                                DtCarga.Clear();
                                DtModifica.Clear();
                                cboFILE_NUM.ClearSelection();
                                DsFiledet.Clear();
                                DsPreliquida.Clear();

                                RadNotification1.Show("PRELIQUIDACION GRABADA CORRECTAMENTE !!! ");

                                sqlSelectCommand = "EXEC Sp_Rep_Preliquidacion '" + wnit[0].ToString().Trim() + "'";
                                empresa = GENDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                                adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                DataTable DtRpPrelq = new DataTable();
                                adapter.Fill(DtRpPrelq);

                                Telerik.Reporting.Report Reporte1 = new ReportesCargo.ModFact.Rp_Preliquidacion();

                                ReportProcessor reportProcessor = new ReportProcessor();
                                Telerik.Reporting.InstanceReportSource instanceReportSource = new Telerik.Reporting.InstanceReportSource();
                                Reporte1.DataSource = DtRpPrelq;
                                Reporte1.ReportParameters[0].Value = wnit[0].ToString().Trim();
                                instanceReportSource.ReportDocument = Reporte1;
                                RenderingResult result = reportProcessor.RenderReport("PDF", instanceReportSource, null);

                                string fileName = "Preliquida_" + wnit[0].ToString().Trim().Trim() + "." + result.Extension;

                                Response.Clear();
                                Response.ContentType = result.MimeType;
                                Response.Cache.SetCacheability(HttpCacheability.Private);
                                Response.Expires = -1;
                                Response.Buffer = true;

                                Response.AddHeader("Content-Disposition", string.Format("{0};FileName=\"{1}\"", "attachment", fileName));

                                Response.BinaryWrite(result.DocumentBytes);
                                // Response.End();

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
            }
            catch (Exception ex)
            {
                RadNotification1.Show("Verifique los datos " + ex.Message);
            }
        }

        protected void RdDetalle_ItemCommand(object sender, GridCommandEventArgs e)
        {
            try
            {
                if (Session["DtCargos"] != null)
                    DtCargos = (DataSet)Session["DtCargos"];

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

                        DataRow[] Dr = DtCargos.Tables["FILEDET"].Select("" + campos, "");
                        if (Dr.Length > 0)
                        {
                            Dr[0].Delete();
                            DtCargos.Tables["FILEDET"].AcceptChanges();
                            DtCargos.AcceptChanges();
                            Session["DtCargos"] = DtCargos;
                            RdDetalle.DataSource = DtCargos.Tables["FILEDET"];
                            RdDetalle.DataBind();
                            ActualizaCargos();
                        }

                        //connection.Open();

                        //string sqlcomm = "DELETE FROM DICC_CAMPOS WHERE " + campos;
                        //SqlCommand Comando = new SqlCommand(sqlcomm, connection);
                        //Comando.ExecuteNonQuery();
                        //connection.Close();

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
    }
}