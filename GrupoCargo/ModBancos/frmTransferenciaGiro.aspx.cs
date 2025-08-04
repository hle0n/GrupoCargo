using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Text;
using System.Collections;
using GrupoCargo.GenaralDao;
using Telerik.ReportViewer.Html5.WebForms;
using ReportesCargo.ModContab;

namespace GrupoCargo.ModBancos
{
    public partial class frmTransferenciaGiro : System.Web.UI.Page
    {

        DataSet Traslados = new DataSet();
        GeneralDAO gendao = new GeneralDAO();
        DataTable DtIngPago = new DataTable();
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            Traslados.Tables.Add("INGITDET");
            Traslados.Tables["INGITDET"].Columns.Add("TIPFAC", typeof(string));
            Traslados.Tables["INGITDET"].Columns.Add("NUMFAC", typeof(string));
            Traslados.Tables["INGITDET"].Columns.Add("VALOR", typeof(Decimal));
            Traslados.Tables["INGITDET"].Columns.Add("ESQ", typeof(string));
            Traslados.Tables["INGITDET"].Columns.Add("TIPDOC", typeof(string));
            Traslados.Tables["INGITDET"].Columns.Add("NUMDOC", typeof(string));
            Traslados.Tables["INGITDET"].Columns.Add("NUM_ITEM", typeof(int));
            Traslados.Tables["INGITDET"].Columns.Add("VALOR_REAL", typeof(Decimal));
            Traslados.Tables["INGITDET"].Columns.Add("USD", typeof(Decimal));
            Traslados.Tables["INGITDET"].Columns.Add("BL_ORIG", typeof(string));
            Traslados.Tables["INGITDET"].Columns.Add("SUCURSAL", typeof(string));
            Traslados.Tables["INGITDET"].Columns.Add("NEGOCIO", typeof(string));
            Traslados.Tables["INGITDET"].Columns.Add("LNA", typeof(string));
            Traslados.Tables["INGITDET"].Columns.Add("TASA", typeof(Decimal));
            Traslados.Tables["INGITDET"].Columns.Add("TERCERO", typeof(string));
            Traslados.Tables["INGITDET"].Columns.Add("CIUDAD", typeof(string));

            DtIngPago.Columns.Add(new DataColumn("COD_BANCO", typeof(string)));
            DtIngPago.Columns.Add(new DataColumn("NUMERO", typeof(string)));
            DtIngPago.Columns.Add(new DataColumn("VALOR", typeof(Decimal)));

            CargarPropiedades();


            if (IsPostBack == false)
            {
                Session["DtIngPago"] = null;
                Session["DtIngPago"] = DtIngPago;
                Rdfechaproceso.SelectedDate = DateTime.Now;
            }
            else
            {
                if (Session["DtIngPago"] != null)
                {
                    DtIngPago = (DataTable)Session["DtIngPago"];
                    RdIngPago.DataSource = DtIngPago;
                }
            }
        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboAGT, "TERCERO", "");
            UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboTIPDOC, "DOCUMENTO", "");
            UcGeneralControl.Cargarlistapor("BCO_CODIGO", "BCO_NOMBRE", "TAB_BCOS", cboBCO_CODIGO, "BCO_CODIGO", "");
            UcGeneralControl.Cargarlistapor("LNA", "NOL", "LINEAMAR", cboLNA__LNA, "LNA", "");
            UcGeneralControl.Cargarlista("SUCURSAL", "DESCRIP", "SUCURSAL", cboCIUDAD);
            UcGeneralControl.Cargarlistapor("CEN_COSTO", "CCO_DESCRI", "TABCCOST", cboCEN_COSTO, "CEN_COSTO", "SUB_COSTO=''");

            //UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            UcGeneralControl.CargarDatosSelect(e.Value, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void RdbCXC_Click(object sender, EventArgs e)
        {
            try
            {

                if (cboLNA__LNA.SelectedValue != null && cboLNA__LNA.SelectedValue != "" && cboAGT.SelectedValue != null && cboAGT.SelectedValue != "")
                {

                    //string condic1 = "EXEC Sp_ConsTraslados_GirosCXC '" + NcboAGT.SelectedValue.Trim() + "',''";
                    string sqlSelectCommand = "EXEC Sp_ConsTraslados_GirosCXC '" + cboAGT.SelectedValue.Trim() + "'";

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTObligCXC = new DataTable();
                    adapter.Fill(DTObligCXC);
                    RdQueryCXC.DataSource = null;
                    RdQueryCXC.DataSource = DTObligCXC;
                    RdQueryCXC.DataBind();

                    sqlSelectCommand = "EXEC Sp_ConsTraslados_GirosCXP '" + cboAGT.SelectedValue.Trim() + "'";

                    adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTOblig = new DataTable();
                    adapter.Fill(DTOblig);
                    RdQueryCXP.DataSource = null;
                    RdQueryCXP.DataSource = DTOblig;
                    RdQueryCXP.DataBind();

                    string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                }
                else
                {
                    RadNotification1.Show("Los datos del tercero y linea son obligatorios !!");
                }
            }
            catch (Exception ex)
            {
                RadNotification1.Show("Se presento un error : " + ex.Message);
            }
        }


        protected void RadgvGeneralGrid_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {

            RadGrid rgv = new RadGrid();
            rgv = ((Telerik.Web.UI.RadGrid)(sender));
            rgv.DataSource = Traslados;
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            try
            {

                string cadOblcxp = "";
                string cadOblcxc = "";
                double Subtotalcxc = 0;
                double Subtotalcxp = 0;
                XRtxnTOTCXC.Value = 0;
                XRtxnTOTCXP.Value = 0;
                if (RdQueryCXP.Items.Count > 0)
                {
                    string sep = "";
                    Traslados.Tables["INGITDET"].Clear();

                    foreach (GridItem Dr in RdQueryCXP.Items)
                    {

                        RadCheckBox RcTab = Dr.FindControl("SEL") as RadCheckBox;
                        if (RcTab.Checked == true)
                        {
                            DataRow DrT;
                            DrT = Traslados.Tables["INGITDET"].NewRow();
                            double Valcxc = 0;
                            RadTextBox RdNum = Dr.FindControl("OBLIGACION") as RadTextBox;
                            RadNumericTextBox RdVal = Dr.FindControl("VALOR") as RadNumericTextBox;
                            RadTextBox Rdtipfac = Dr.FindControl("DCTO") as RadTextBox;
                            RadNumericTextBox Rdusd = Dr.FindControl("USD") as RadNumericTextBox;
                            RadTextBox Rdbl = Dr.FindControl("COD_CUENTA") as RadTextBox;
                            RadTextBox RdNg = Dr.FindControl("FILE") as RadTextBox;

                            Valcxc = Convert.ToDouble(RdVal.Value);
                            Subtotalcxp = Subtotalcxp + Valcxc;
                            cadOblcxp = cadOblcxp + sep + "'" + RdNum.Text.Trim() + "'";
                            sep = ",";

                            DrT["TIPFAC"] = Convert.ToString(Rdtipfac.Text).Trim();
                            DrT["NUMFAC"] = Convert.ToString(RdNum.Text).Trim();
                            if (Rdusd.Value != 0)
                            {
                                DrT["VALOR"] = Convert.ToDouble(Rdusd.Value) * Convert.ToDouble(RtxnTASA.Value);
                                DrT["USD"] = Convert.ToDouble(Rdusd.Value);
                            }
                            else
                            {
                                DrT["VALOR"] = Convert.ToDouble(RdVal.Value);
                                DrT["USD"] = 0;
                            }

                            DrT["ESQ"] = "REIN_RMI";
                            DrT["TIPDOC"] = "TG";
                            DrT["NUMDOC"] = "";
                            DrT["NUM_ITEM"] = 1;
                            DrT["VALOR_REAL"] = Convert.ToDouble(XRtxnTOTAL.Value);
                            DrT["BL_ORIG"] = Convert.ToString(Rdbl.Text).Trim();
                            DrT["SUCURSAL"] = "CXP";
                            if (RdNg.Text != null)
                                DrT["NEGOCIO"] = Convert.ToString(RdNg.Text).Trim();
                            else
                                DrT["NEGOCIO"] = "";

                            DrT["LNA"] = cboLNA__LNA.SelectedValue.Trim();
                            DrT["TASA"] = RtxnTASA.Value;
                            DrT["TERCERO"] = cboAGT.SelectedValue.Trim();
                            DrT["CIUDAD"] = cboCIUDAD.SelectedValue.Trim();

                            Traslados.Tables["INGITDET"].Rows.Add(DrT);
                        }
                    }

                    XRtxnTOTCXP.Value = Subtotalcxp;
                }
                if (cadOblcxp == "")
                    cadOblcxp = "''";

                if (RdQueryCXC.Items.Count > 0)
                {

                    string sep = "";
                    foreach (GridItem Dr in RdQueryCXC.Items)
                    {
                        RadCheckBox RcTab = Dr.FindControl("SEL") as RadCheckBox;
                        if (RcTab.Checked == true)
                        {
                            DataRow DrT;
                            DrT = Traslados.Tables["INGITDET"].NewRow();
                            double Valcxc = 0;
                            RadTextBox RdNum = Dr.FindControl("OBLIGACION") as RadTextBox;
                            RadNumericTextBox RdVal = Dr.FindControl("VALOR") as RadNumericTextBox;
                            Valcxc = Convert.ToDouble(RdVal.Value);
                            Subtotalcxc = Subtotalcxc + Valcxc;
                            cadOblcxc = cadOblcxc + sep + "'" + RdNum.Text.Trim() + "'";
                            sep = ",";

                            RadTextBox Rdtipfac = Dr.FindControl("DCTO") as RadTextBox;
                            RadNumericTextBox Rdusd = Dr.FindControl("USD") as RadNumericTextBox;
                            RadTextBox Rdbl = Dr.FindControl("COD_CUENTA") as RadTextBox;
                            RadTextBox RdNg = Dr.FindControl("FILE") as RadTextBox;

                            DrT["TIPFAC"] = Convert.ToString(Rdtipfac.Text).Trim();
                            DrT["NUMFAC"] = Convert.ToString(RdNum.Text).Trim();
                            if (Rdusd.Value != 0)
                            {
                                DrT["VALOR"] = Convert.ToDouble(Rdusd.Value) * Convert.ToDouble(RtxnTASA.Value);
                                DrT["USD"] = Convert.ToDouble(Rdusd.Value);
                            }
                            else
                            {
                                DrT["VALOR"] = Convert.ToDouble(RdVal.Value);
                                DrT["USD"] = 0;
                            }

                            DrT["ESQ"] = "REIN_RMI";
                            DrT["TIPDOC"] = "TG";
                            DrT["NUMDOC"] = "";
                            DrT["NUM_ITEM"] = 1;
                            DrT["VALOR_REAL"] = Convert.ToDouble(XRtxnTOTAL.Value);
                            DrT["BL_ORIG"] = Convert.ToString(Rdbl.Text).Trim();
                            DrT["SUCURSAL"] = "CXP";
                            if (RdNg.Text != null)
                                DrT["NEGOCIO"] = Convert.ToString(RdNg.Text).Trim();
                            else
                                DrT["NEGOCIO"] = "";

                            DrT["LNA"] = cboLNA__LNA.SelectedValue.Trim();
                            DrT["TASA"] = RtxnTASA.Value;
                            DrT["TERCERO"] = cboAGT.SelectedValue.Trim();
                            DrT["CIUDAD"] = cboCIUDAD.SelectedValue.Trim();

                            Traslados.Tables["INGITDET"].Rows.Add(DrT);
                        }
                    }

                    XRtxnTOTCXC.Value = Subtotalcxc;
                }

                if (cadOblcxc == "")
                    cadOblcxc = "''";


                //if (cadOblcxc != "''" || cadOblcxp != "''")
                //{
                //    var cntUser = UcGeneralGrid;
                //    RadGrid rgv = (RadGrid)UcGeneralGrid.FindControl("rgvINGITDET");
                //    rgv.NeedDataSource += new GridNeedDataSourceEventHandler(this.RadgvGeneralGrid_NeedDataSource);
                //    rgv.MasterTableView.DataSource = Traslados.Tables[0];
                //    Session["TabGrillNoSQL"] = Traslados.Tables["INGITDET"];
                //    rgv.DataBind();

                //}

                string scrptbatch = @"function closeRadWindow() {
                    var radwindow = $find('<%=RadWdCXC.ClientID %>');
                    radwindow.close();

                }";

                Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "closeRadWindow()", scrptbatch, true);
            }
            catch (Exception ex)
            {
                RadNotification1.Show("Se presento un error : " + ex.Message);
            }

        }

        //protected void XRtxnTASANEGOCIA_TextChanged(object sender, EventArgs e)
        //{
        //    XRtxnTOTAL.Value = XRtxnVALORREAL.Value * XRtxnTASANEGOCIA.Value;
        //}

        protected void XRtxnTASAIVA_TextChanged(object sender, EventArgs e)
        {
            XRtxnTOTAL.Value = XRtxnVALORREAL.Value * RtxnTASA.Value;

            double valr = Convert.ToDouble(XRtxnTOTAL.Value);
            double vliva = Convert.ToDouble(XRtxnVALORREAL.Value) * Convert.ToDouble(XRtxnTASAIVA.Value);
            XRtxnDIFERENCIA.Value = valr - vliva;
        }

        protected void drpBanco_Init(object sender, EventArgs e)
        {
            DropDownList drpBancos = (DropDownList)sender;
            DataTable DtExterna = new DataTable();

            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string sqlSelectCommand = "select '' AS CODIGO, ' Selecciones...' AS NOMBRE UNION select RTRIM(BCO_CODIGO) AS CODIGO,(RTRIM(BCO_CODIGO) + '*' + RTRIM(BCO_NOMBRE) + '*' + RTRIM(COD_CUENTA) + '*' + RTRIM(BCO_CTVO)) AS NOMBRE from TAB_BCOS ORDER BY NOMBRE";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            drpBancos.ClearSelection();
            drpBancos.Items.Clear();
            drpBancos.DataSource = GetData(sqlSelectCommand);
            drpBancos.DataTextField = "NOMBRE";
            drpBancos.DataValueField = "CODIGO";
            drpBancos.Font.Size = 8;
            drpBancos.Font.Name = "Tahoma";
            drpBancos.DataBind();
        }

        protected void AdicReg_Click(object sender, EventArgs e)
        {
            if (Session["DtIngPago"] != null)
            {
                DtIngPago = (DataTable)Session["DtIngPago"];

                DataRow dr = DtIngPago.NewRow();
                dr["COD_BANCO"] = string.Empty;
                dr["NUMERO"] = string.Empty;
                dr["VALOR"] = 0;

                DtIngPago.Rows.Add(dr);
                RdIngPago.DataSource = DtIngPago;
                RdIngPago.DataBind();
                Session["DtIngPago"] = DtIngPago;
            }
        }


        protected void btnGrabar_Click(object sender, EventArgs e)
        {
            bool grabar = true;
            DataTable DsMovdet = new DataTable();
            DataTable DTIngitcab = new DataTable();
            DataTable Ingitpago = new DataTable();
            string Dcto = cboTIPDOC.SelectedValue.Trim();
            string numero = RtxtNUMDOC.Text.Trim();

            string sqlSelectCommand1 = "SELECT * FROM INGITCAB WHERE 1=2 ";
            DTIngitcab = GetData(sqlSelectCommand1);

            DataRow rc = DTIngitcab.NewRow();
            rc["TIPDOC"] = Dcto;
            rc["NUMDOC"] = numero;
            rc["FECDOC"] = Rdfechaproceso.SelectedDate.Value;
            rc["AGT"] = cboAGT.SelectedValue.Trim();
            rc["CJA_CODIGO"] = "";
            rc["COD_CUENTA"] = RtxtCOD_CUENTB__COD_CUENTA.Text;
            rc["BCO_CODIGO"] = cboBCO_CODIGO.SelectedValue.Trim();
            rc["COD_CUENTB"] = RtxtCOD_CUENTB__COD_CUENTA.Text;
            rc["BANCO"] = "";
            rc["NO_TRAN"] = "";
            rc["FOR_TRAN"] = XRtxnVALORREAL.Value;
            rc["CIUDAD"] = "BOG";
            rc["SUCURSAL"] = "BOG";
            rc["PREFIJO"] = "";
            rc["CANCELA"] = 0;
            rc["ANULADO"] = 0;
            rc["CEN_COSTO"] = "01";
            rc["SUB_COSTO"] = "000";
            rc["TASA"] = 0;
            rc["CURRENCY"] = "COP";
            rc["FEC_CONSIG"] = Rdfechaproceso.SelectedDate.Value;
            rc["LNA"] = cboLNA__LNA.SelectedValue.Trim();
            rc["BLOQUEAR"] = 0;

            DTIngitcab.Rows.Add(rc);

            string sqlSelectCommand = "SELECT DOCUMENTO, NUMERO_CPB, COD_CUENTA, MDE_CONCEP, TERCERO, LNA, CEN_COSTO, SUB_COSTO, CIUDAD, MDE_TMVTO, MDE_VALOR, MDE_DOCRE1, MDE_DOCRE2, FILE_NUM, CIT, COD_PRE, NUM_ITEM FROM MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " WHERE 1=2";
            DsMovdet = GetData(sqlSelectCommand);

            if (Session["DtIngPago"] != null)
            {
                DtIngPago = (DataTable)Session["DtIngPago"];

                if (DtIngPago.Rows.Count > 0)
                {
                    sqlSelectCommand1 = "SELECT * FROM INGITPAGO WHERE 1=2 ";
                    Ingitpago = GetData(sqlSelectCommand1);

                    Double subtotal = Convert.ToDouble(DtIngPago.Compute("SUM(VALOR)", ""));
                    XRtxnDIFERENCIA.Value = XRtxnVALORREAL.Value - subtotal;
                    if (XRtxnDIFERENCIA.Value != 0)
                    {
                        grabar = false;
                    }
                    else
                    {
                        int reg = 1;
                        foreach (GridViewRow row in RdIngPago.Rows)
                        {
                            System.Web.UI.WebControls.TextBox ctaban = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCtaBanco");
                            System.Web.UI.WebControls.DropDownList CodBco = (System.Web.UI.WebControls.DropDownList)row.FindControl("drpBanco");
                            System.Web.UI.WebControls.TextBox valor = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonocop");

                            string codBanco = CodBco.SelectedValue.Trim();
                            string cuenta = ctaban.Text.Trim();
                            decimal wvalor = Convert.ToDecimal(valor.Text);
                            string[] nombco = CodBco.SelectedItem.Text.Split('*');

                            DataRow rg = Ingitpago.NewRow();
                            rg["TIPDOC"] = Dcto;
                            rg["NUMDOC"] = numero;
                            rg["NUM_ITEM"] = reg;
                            rg["MEDIO_PAG"] = "TRNSF";
                            rg["COD_BANCO"] = codBanco;
                            rg["NUMERO"] = cuenta;
                            rg["VALOR"] = wvalor;
                            rg["ANULADO"] = 0;
                            rg["DES_BAN"] = nombco[1].ToString();
                            rg["LNA"] = 0;
                            rg["BLOQUEAR"] = 0;

                            Ingitpago.Rows.Add(rg);

                            DataRow rgd = DsMovdet.NewRow();

                            rgd["DOCUMENTO"] = Dcto;
                            rgd["NUMERO_CPB"] = numero;
                            rgd["COD_CUENTA"] = cuenta;
                            rgd["MDE_CONCEP"] = "TRANSFERENCIA A " + codBanco;
                            rgd["TERCERO"] = cboAGT.SelectedValue.Trim();
                            rgd["LNA"] = cboLNA__LNA.SelectedValue.Trim();
                            rgd["CEN_COSTO"] = "01";
                            rgd["SUB_COSTO"] = "000";
                            rgd["CIUDAD"] = "BOG";
                            rgd["MDE_TMVTO"] = "D";
                            rgd["MDE_VALOR"] = wvalor;
                            rgd["MDE_DOCRE1"] = numero;
                            rgd["MDE_DOCRE2"] = Dcto;
                            rgd["FILE_NUM"] = "";
                            rgd["CIT"] = "";
                            rgd["COD_PRE"] = "";
                            rgd["NUM_ITEM"] = reg;

                            DsMovdet.Rows.Add(rgd);
                            reg++;
                        }

                        DataRow Wrgd = DsMovdet.NewRow();

                        Wrgd["DOCUMENTO"] = Dcto;
                        Wrgd["NUMERO_CPB"] = numero;
                        Wrgd["COD_CUENTA"] = RtxtCOD_CUENTB__COD_CUENTA.Text.Trim();
                        Wrgd["MDE_CONCEP"] = "TRANSFERENCIA DESDE " + cboBCO_CODIGO.SelectedValue;
                        Wrgd["TERCERO"] = cboAGT.SelectedValue.Trim();
                        Wrgd["LNA"] = cboLNA__LNA.SelectedValue.Trim();
                        Wrgd["CEN_COSTO"] = "01";
                        Wrgd["SUB_COSTO"] = "000";
                        Wrgd["CIUDAD"] = "BOG";
                        Wrgd["MDE_TMVTO"] = "C";
                        Wrgd["MDE_VALOR"] = XRtxnVALORREAL.Value;
                        Wrgd["MDE_DOCRE1"] = numero;
                        Wrgd["MDE_DOCRE2"] = Dcto;
                        Wrgd["FILE_NUM"] = "";
                        Wrgd["CIT"] = "";
                        Wrgd["COD_PRE"] = "";
                        Wrgd["NUM_ITEM"] = reg;

                        DsMovdet.Rows.Add(Wrgd);
                        reg++;
                    }

                }
            }

            if (grabar)
            {
                string NomGen = "MOVG" + Rdfechaproceso.SelectedDate.Value.Year.ToString();
                string NomDet = "MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString();

                string fecha = Rdfechaproceso.SelectedDate.Value.Year + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
                string wmes = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                int cont = 1;

                string sqlInserMovgT = "INSERT INTO " + NomGen + "(DOCUMENTO,NUMERO_CPB,MGE_CONCPB,APLICA_CRE,FECHA_CREA,OPER_CREA,FECHA_UACT,OPER_UACT,MGE_LOTE,FRAUDE,CHEQUE,MES,TERCERO,BCO_CODIGO,ANULADO,LINEA,DCTO_REF,BLOQUEAR,YEAR)";
                sqlInserMovgT = sqlInserMovgT + " VALUES('" + Dcto + "','" + numero + "', 'TRANSFERENCIAS Y GIROS',2,'" + fecha + "','TGGOL','" + fecha + "','TGGOL',0,'',''" +
                    ",'" + wmes + "','" + cboAGT.SelectedValue.Trim() + "','',0,'','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "'); ";

                string CadValores = "";
                string sqlUpdateCommandDET = "";

                foreach (DataRow RgP in DsMovdet.Rows)
                {
                    if (Convert.ToDecimal(RgP["MDE_VALOR"]) > 0)
                    {
                        sqlUpdateCommandDET = sqlUpdateCommandDET + "INSERT INTO " + NomDet + "(DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO,SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE," +
                        "IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR,ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,EXP_IMP," +
                        "CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR) VALUES";

                        CadValores = "";

                        CadValores = CadValores + "('" + Dcto + "','" + numero + "', '" + fecha + "','" + RgP["LNA"].ToString().Trim() + "','','" + RgP["CEN_COSTO"].ToString().Trim() + "','" + RgP["SUB_COSTO"].ToString().Trim() + "','" +
                            RgP["TERCERO"].ToString() + "','" + RgP["COD_CUENTA"].ToString().Trim() + "',0" + ",'" + RgP["MDE_CONCEP"].ToString().Trim() + "','',''," + cont.ToString().Trim() + ",'" +
                            RgP["MDE_TMVTO"].ToString().Trim() + "'," + RgP["MDE_VALOR"].ToString().Trim() + ",'" + RgP["MDE_DOCRE1"].ToString().Trim() + "','" + RgP["MDE_DOCRE2"].ToString().Trim() + "','','','" +
                            wmes + "','',0,'" + RgP["LNA"].ToString().Trim() + "','','" + "','" + RgP["CIT"].ToString().Trim() + "',0,'',0,'','','','','','','" + RgP["CIUDAD"].ToString().Trim() + "','','" +
                            RgP["FILE_NUM"].ToString().Trim() + "','" + RgP["COD_PRE"].ToString().Trim() + "',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "') ";

                        cont++;

                        sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;
                    }
                }

                sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + numero + "' + 1 WHERE DOCUMENTO = '" + Dcto + "'";

                SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                connection.Open();


                using (SqlTransaction tr = connection.BeginTransaction())
                {

                    try
                    {
                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                        {
                            bulkCopy.DestinationTableName = "INGITCAB";
                            bulkCopy.WriteToServer(DTIngitcab);

                            if (Session["DtIngPago"] != null)
                            {
                                bulkCopy.DestinationTableName = "INGITPAGO";
                                bulkCopy.WriteToServer(Ingitpago);
                            }

                            SqlCommand Sqlcommand = new SqlCommand(sqlInserMovgT, connection);
                            Sqlcommand.Transaction = tr;
                            Sqlcommand.ExecuteNonQuery();

                            Sqlcommand = new SqlCommand(sqlUpdateCommandDET, connection);
                            Sqlcommand.Transaction = tr;
                            Sqlcommand.ExecuteNonQuery();

                            tr.Commit();
                            connection.Close();

                            tr.Dispose();

                        }
                    }

                    catch (Exception ex)
                    {
                        string error = ex.Message;
                        tr.Rollback();
                        connection.Close();
                        tr.Dispose();
                    }
                }

                string mensaje = "Transferencia contabilizada correctamente !!! " + " -- " + Dcto + "-" + numero;

                var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                reportSource.IdentifierType = IdentifierType.TypeReportSource;
                reportSource.Identifier = typeof(Rep_DctoContable).AssemblyQualifiedName;

                reportSource.Parameters.Add("Dcto", Dcto);
                reportSource.Parameters.Add("Numero", numero);
                reportSource.Parameters.Add("fecha", fecha);
                reportSource.Parameters.Add("empresa", empresa);

                ReportViewer1.ReportSource = reportSource;
                ReportViewer1.DataBind();
                ReportViewer1.Visible = true;
            }
            else
            {
                RadNotification1.Show("Documento NO SE GRABO, por favor verifique los datos");
            }
        }


        protected DataTable GetData(string query)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.Fill(DtConsulta);
            return DtConsulta;

        }

        protected void cboTIPDOC_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboTIPDOC.SelectedValue != null && cboTIPDOC.SelectedValue != "")
            {
                DataTable DtDcto = new DataTable();
                string sqlSelectCommand1 = "SELECT * FROM DOCUMENT WHERE DOCUMENTO = '" + cboTIPDOC.SelectedValue.Trim() + "'" ;
                DtDcto = GetData(sqlSelectCommand1);
                if(DtDcto.Rows.Count > 0)
                {
                    RtxtNUMDOC.Text = DtDcto.Rows[0]["DOC_NUMDOC"].ToString();
                }

                if (Session["DtIngPago"] != null && cboTIPDOC.SelectedValue.Trim() == "TG")
                {
                    DtIngPago = (DataTable)Session["DtIngPago"];
                    RdIngPago.DataSource = DtIngPago;
                    RdIngPago.DataBind();
                    Session["DtIngPago"] = DtIngPago;
                }
            }
        }

        protected void drpBanco_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList drpBancos = (DropDownList)sender;
            if(drpBancos.SelectedValue != null && drpBancos.SelectedValue != "")
            {
                string [] ctaban = drpBancos.SelectedItem.Text.Trim().Split('*');
                GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.DropDownList)sender).NamingContainer);
                int pos = row.RowIndex;
                System.Web.UI.WebControls.TextBox wctaban = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCtaBanco");
                wctaban.Text = ctaban[2].Trim();
                DataRow[] dr = DtIngPago.Select("COD_BANCO=''", "");
                if (dr.Length > 0)
                {
                    dr[0]["COD_BANCO"] = drpBancos.SelectedValue.Trim();
                    dr[0]["NUMERO"] = ctaban[2].Trim();
                }
            }
        }

        protected void Abonocop_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtIngPago"] != null)
            {
                TextBox valor = (TextBox)sender;
                GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
                GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);
                System.Web.UI.WebControls.TextBox ctaban = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCtaBanco");
                System.Web.UI.WebControls.DropDownList CodBco = (System.Web.UI.WebControls.DropDownList)row.FindControl("drpBanco");

                string codBanco = CodBco.SelectedValue.Trim();
                DtIngPago = (DataTable)Session["DtIngPago"];
                DataRow[] dr = DtIngPago.Select("COD_BANCO='" + codBanco + "'", "");
                if(dr.Length > 0)
                {
                    dr[0]["COD_BANCO"] = codBanco;
                    dr[0]["NUMERO"] = ctaban.Text;
                    dr[0]["VALOR"] = Convert.ToDecimal(valor.Text);
                }

                Double subtotal = Convert.ToDouble(DtIngPago.Compute("SUM(VALOR)", ""));

                XRtxnDIFERENCIA.Value = XRtxnVALORREAL.Value - subtotal;

                Session["DtIngPago"] = DtIngPago;
                RdIngPago.DataSource = DtIngPago;
                RdIngPago.DataBind();
            }
        }

        protected void RdIngPago_PreRender(object sender, EventArgs e)
        {
            if (Session["DtIngPago"] != null)
            {
                DtIngPago = (DataTable)Session["DtIngPago"];
                GridView Rg = (GridView)sender;

                foreach (GridViewRow row in Rg.Rows)
                {

                    string codBanco = Convert.ToString(Rg.DataKeys[row.RowIndex].Values["COD_BANCO"]);
                    DropDownList RcCod = row.FindControl("drpBanco") as DropDownList;
                    if(RcCod != null && codBanco != "")
                    {
                        RcCod.SelectedValue = codBanco;
                        DataTable DtExterna = new DataTable();
                        string sqlSelectCommand = "select RTRIM(BCO_CODIGO) AS CODIGO,(RTRIM(BCO_CODIGO) + '*' + RTRIM(BCO_NOMBRE) + '*' + RTRIM(COD_CUENTA) + '*' + RTRIM(BCO_CTVO)) AS NOMBRE from TAB_BCOS where BCO_CODIGO ='" + codBanco.Trim() + "'";
                        RcCod.DataSource = GetData(sqlSelectCommand);
                        RcCod.DataTextField = "NOMBRE";
                        RcCod.DataValueField = "CODIGO";
                        RcCod.Font.Size = 8;
                        RcCod.Font.Name = "Tahoma";
                        RcCod.SelectedValue = codBanco.Trim();
                        RcCod.DataBind();
                    }

                }
            }
        }
    }
}    
