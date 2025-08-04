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

namespace GrupoCargo.ModBancos
{
    public partial class frm_InterCompany : System.Web.UI.Page
    {

        string empresa = "";
        GeneralDAO genraldat = new GeneralDAO();
        DataSet DSRtefte = new DataSet();
        GeneralDAO GenDAO = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (IsPostBack == false)
            {
                empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                DSRtefte = genraldat.ConsultQuery("select rtrim(cod_cuenta) as cod_cuenta, (rtrim(cod_cuenta) + '-' + rtrim(CUE_DESCRI) + '-' + rtrim(cue_tasi_r)) as descrip from cuentas where cod_cuenta like '135515%' and CUE_TERMIN = 'S'  order by CUE_DESCRI", empresa);
                cboRTEFTE.DataSource = DSRtefte;
                cboRTEFTE.DataTextField = "descrip";
                cboRTEFTE.DataValueField = "cod_cuenta";
                cboRTEFTE.DataBind();
            }
            CargarPropiedades();
        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TERCERO", "ACTIVO=1");
            UcGeneralControl.Cargarlistapor("BCO_CODIGO", "BCO_NOMBRE", "TAB_BCOS", cboBANCOORG, "BCO_CODIGO", "");
            UcGeneralControl.Cargarlista("MONEDA", "CURRENCY", "MONEDA", "MON_CAMB", cboCURRENCY);
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "DCTO_INTERCOMPANY", cboOPERACION, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("LNA", "NOL", "LINEAMAR", cboLINEA, "NOL", "");
        }

        protected DataTable GetData(string query)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.SelectCommand.CommandTimeout = 1000;
            adapter.Fill(DtConsulta);
            return DtConsulta;
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboORIGEN_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "EXEC Sp_ConsultaEmpresa ";
            DtExterna.Clear();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings["ULSConnection"].ConnectionString);
            cboORIGEN.ClearSelection();
            cboORIGEN.Items.Clear();
            adapter.Fill(DtExterna);
            cboORIGEN.DataSource = DtExterna;
            cboORIGEN.DataTextField = "NOMBRE";
            cboORIGEN.DataValueField = "NOMBREBD";
            cboORIGEN.Font.Size = 8;
            cboORIGEN.Font.Name = "Verdana";

            cboORIGEN.DataBind();
        }

        protected void cboDESTINO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "EXEC Sp_ConsultaEmpresa ";
            DtExterna.Clear();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings["ULSConnection"].ConnectionString);
            cboDESTINO.ClearSelection();
            cboDESTINO.Items.Clear();
            adapter.Fill(DtExterna);
            cboDESTINO.DataSource = DtExterna;
            cboDESTINO.DataTextField = "NOMBRE";
            cboDESTINO.DataValueField = "NOMBREBD";
            cboDESTINO.Font.Size = 8;
            cboDESTINO.Font.Name = "Verdana";

            cboDESTINO.DataBind();
        }

        protected void cboOPERACION_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if(cboOPERACION.SelectedValue!= "" && cboOPERACION.SelectedValue != null)
            {
                string opcion= cboOPERACION.SelectedValue.Trim();
                switch (opcion)
                {
                    case "TC":

                        RtxnDIFERENCIA.Enabled = false;
                        RtxnTASACUMPLIMIENTO.Enabled = false;
                        RtxnTASANEGOCIACION.Enabled = false;
                        cboCURRENCY.Enabled = false;
                        RtxnUSD.Enabled = false;
                        cboDESTINO.Enabled = true;
                        cboORIGEN.Enabled = true;
                        cboBANCODEST.Enabled = true;
                        RtxnTASACUMPLIMIENTO.Enabled = false;
                        RtxnTASANEGOCIACION.Enabled = false;
                        cboDolar.Enabled = false;
                        cboRTEFTE.Enabled = false;

                        break;

                    case "FO":

                        RtxnDIFERENCIA.Enabled = true;
                        RtxnTASACUMPLIMIENTO.Enabled = true;
                        RtxnTASANEGOCIACION.Enabled = true;
                        cboCURRENCY.Enabled = true;
                        RtxnUSD.Enabled = true;
                        cboDESTINO.Enabled = false;
                        cboORIGEN.Enabled = false;
                        cboBANCODEST.Enabled = false;
                        cboRTEFTE.Enabled = true;

                        break;

                    case "PR":

                        RtxnDIFERENCIA.Enabled = false;
                        RtxnTASACUMPLIMIENTO.Enabled = false;
                        RtxnTASANEGOCIACION.Enabled = false;
                        cboCURRENCY.Enabled = false;
                        RtxnUSD.Enabled = false;
                        cboDESTINO.Enabled = false;
                        cboORIGEN.Enabled = false;
                        cboBANCODEST.Enabled = false;
                        break;
                }
            }
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {

        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            if (cboOPERACION.SelectedValue != "" && cboOPERACION.SelectedValue != null)
            {
                string[] WTER = cboORIGEN.Text.Trim().Split('-');
                string wcodterORG = WTER[1].Trim();
                WTER = cboDESTINO.Text.Trim().Split('-');
                string wcodter = WTER[1].Trim();
                string wlinkSrv = System.Configuration.ConfigurationManager.AppSettings["LinkserverFAM"];
                string sqlSelectCommand = "select COD_CUENTA from TAB_BCOS where BCO_CODIGO = '" + cboBANCOORG.SelectedValue.Trim() + "'";

                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                DataTable DTNomtabla = new DataTable();
                adapter.Fill(DTNomtabla);

                if (DTNomtabla.Rows.Count > 0)
                {
                    DataRow RgBanco = DTNomtabla.Rows[0];

                    string sqlSelectCommand1 = "SELECT * FROM INGITCAB WHERE 1=2 ";

                    adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.SelectCommand.Connection.Open();
                    DataTable DTIngitcab = new DataTable();
                    adapter.Fill(DTIngitcab);

                    sqlSelectCommand1 = "SELECT * FROM INGITDET WHERE 1=2 ";

                    adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.SelectCommand.Connection.Open();
                    DataTable DTIngitdet = new DataTable();
                    adapter.Fill(DTIngitdet);

                    sqlSelectCommand1 = "SELECT CONVERT(INT,DOC_NUMDOC) AS NUMERO  FROM DOCUMENT WHERE DOCUMENTO = '" + cboOPERACION.SelectedValue.Trim() + "'";
                    adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.SelectCommand.Connection.Open();
                    int ConsecG1 = Convert.ToInt32(adapter.SelectCommand.ExecuteScalar());
                    string Numdoc = Convert.ToString(ConsecG1);
                    adapter.SelectCommand.Connection.Close();

                    string nombase = cboDESTINO.SelectedValue.Trim() + ".DBO.";

                    string CadValores = "";
                    string sqlUpdateCommandDET = "";
                    CadValores = "";
                    string lafecha = Rdfechaproceso.SelectedDate.Value.Year.ToString() + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
                    string NumE1 = "";

                    if (cboOPERACION.SelectedValue.Trim() == "TC" && cboORIGEN.SelectedValue != null && cboORIGEN.SelectedValue != "")
                    {
                        sqlUpdateCommandDET = "EXEC Sp_Grabar_INTERCOMPANY '" + cboOPERACION.SelectedValue.Trim() + "','" + Numdoc + "','" + wcodterORG + "','" + wcodter + "','" + cboBANCOORG.SelectedValue.Trim() + "','" +
                                            cboBANCODEST.SelectedValue.Trim() + "','" + lafecha + "'," + RtxnPESOS.Value.ToString().Trim() + ",'" + cboOPERACION.Text.Trim() + "','" + cboDESTINO.SelectedValue.Trim() + "'";
                    }

                    CadValores = "";

                    if (cboOPERACION.SelectedValue.Trim() == "PR")
                    {

                        string sqlUpdateCommandaIGC = "INSERT INTO INGITCAB(TIPDOC, NUMDOC, FECDOC, AGT, CJA_CODIGO, COD_CUENTA, BCO_CODIGO, COD_CUENTB, BANCO, NO_TRAN, FOR_TRAN, CIUDAD, SUCURSAL, " +
                             "PREFIJO, CANCELA, ANULADO, CEN_COSTO, SUB_COSTO, TASA, CURRENCY, FEC_CONSIG, LNA, BLOQUEAR) VALUES";

                        string CadValIngc = "('" + cboOPERACION.SelectedValue.Trim() + "','" + Numdoc + "','" + lafecha + "','" + cboTERCERO.SelectedValue.Trim() + "','NA','" + RgBanco["COD_CUENTA"].ToString().Trim() +
                            "','" + cboBANCOORG.SelectedValue.Trim() + "','NA','NA','NA'," + RtxnPESOS.Value.ToString().Trim() + ",'NA','NA','NA', 'NA', 0, 'NA', 'NA', 0, 'NA','" + lafecha + "', 'NA',0)";
                        sqlUpdateCommandDET = sqlUpdateCommandaIGC + CadValIngc;

                        wcodter = cboTERCERO.SelectedValue.Trim();
                        sqlUpdateCommandDET = sqlUpdateCommandDET + " INSERT INTO INGITDET(TIPDOC, NUMDOC, NUM_ITEM, CIT, DSCI, TRC, TIPFAC, NUMFAC, NEGOCIO, CNTR, VALOR, FECHA, TASA, USD, TERCERO," +
                            "LNA, RCL, CIUDAD, SUCURSAL, VALOR_REAL, MONEDA, CAUSAS, BL_ORIG, ANULADO, CODCAT, BL, FECHA_TASA, TASA_LNA, ESQ, BLOQUEAR) VALUES";

                        CadValores = CadValores + "('" + cboOPERACION.SelectedValue.Trim() + "','" + Numdoc + "',1,'','" + cboOPERACION.Text.Trim() + "','N',''" +
                                    ",'','','NA'," + RtxnPESOS.Value.ToString().Trim() + ",'" + lafecha + "',0,0,'" + wcodter + "','" + cboLINEA.SelectedValue.Trim() + "','NA','NA','NA'," +
                                    RtxnPESOS.Value.ToString().Trim() + ",'TRM','NA','NA',0,'NA','NA','" + lafecha + "',0,'NA',0)";

                        sqlUpdateCommandDET += CadValores;

                        sqlSelectCommand1 = "SELECT * FROM DCTO_INTERCOMPANY WHERE CODIGO=' " + cboOPERACION.SelectedValue.Trim() + "'";
                        adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        adapter.SelectCommand.Connection.Open();
                        DataTable DTCompany = new DataTable();
                        adapter.Fill(DTCompany);

                        string wcuenta = RgBanco["COD_CUENTA"].ToString().Trim();

                        string wcomando = " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                            "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                            "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                            "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, '" + cboOPERACION.Text.Trim() +
                            "', '', '',1, 'D'," + RtxnPESOS.Value.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                            cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                        wcuenta = DTCompany.Rows[0]["CTA_CREDITO"].ToString().Trim();

                        wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                            "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                            "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                            "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, '" + cboOPERACION.Text.Trim() +
                            "', '', '',2, 'C'," + RtxnPESOS.Value.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                            cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                        string wcommvg = " INSERT INTO MOVG" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO, NUMERO_CPB, MGE_CONCPB, APLICA_CRE, FECHA_CREA ," +
                            "OPER_CREA, FECHA_UACT, OPER_UACT, MGE_LOTE, FRAUDE, CHEQUE ,MES ,TERCERO, BCO_CODIGO ,ANULADO, LINEA,  DCTO_REF,BLOQUEAR,YEAR) VALUES('" +
                            cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', 'PAGO ELECTRONICO USD', 0, '" + lafecha + "', 'WEBRC', '" + lafecha + "', 'WEBRC', 0, '', '', '" +
                            Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "','" + wcodter + "','" + cboBANCOORG.SelectedValue.Trim() + "',0,'ULS','',0,'" +
                            Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                        sqlUpdateCommandDET += wcommvg;

                        sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + (Convert.ToInt32(Numdoc) + 1).ToString().Trim() + "' WHERE DOCUMENTO IN('" + cboOPERACION.SelectedValue.Trim() + "') SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + cboOPERACION.SelectedValue.Trim() + "'";


                    }

                    CadValores = "";

                    if (cboOPERACION.SelectedValue.Trim() == "FO")
                    {
                        //RtxnDIFERENCIA.Value = RtxnTASANEGOCIACION.Value - RtxnTASACUMPLIMIENTO.Value;
                        double wdifer = Math.Abs(Convert.ToDouble(RtxnDIFERENCIA.Value));
                        wcodter = cboTERCERO.SelectedValue.Trim();

                        string sqlUpdateCommandaIGC = "INSERT INTO INGITCAB(TIPDOC, NUMDOC, FECDOC, AGT, CJA_CODIGO, COD_CUENTA, BCO_CODIGO, COD_CUENTB, BANCO, NO_TRAN, FOR_TRAN, CIUDAD, SUCURSAL, " +
                            "PREFIJO, CANCELA, ANULADO, CEN_COSTO, SUB_COSTO, TASA, CURRENCY, FEC_CONSIG, LNA, BLOQUEAR) VALUES";

                        string CadValIngc = "('" + cboOPERACION.SelectedValue.Trim() + "','" + Numdoc + "','" + lafecha + "','" + cboTERCERO.SelectedValue.Trim() + "','NA','" + RgBanco["COD_CUENTA"].ToString().Trim() +
                            "','" + cboBANCOORG.SelectedValue.Trim() + "','NA','NA','NA'," + wdifer.ToString() + ",'NA','NA','NA', 'NA', 0, 'NA', 'NA', 0, 'NA','" + lafecha + "', 'NA',0)";
                        sqlUpdateCommandDET = sqlUpdateCommandaIGC + CadValIngc;

                        sqlUpdateCommandDET = sqlUpdateCommandDET + " INSERT INTO INGITDET(TIPDOC, NUMDOC, NUM_ITEM, CIT, DSCI, TRC, TIPFAC, NUMFAC, NEGOCIO, CNTR, VALOR, FECHA, TASA, USD, TERCERO," +
                            "LNA, RCL, CIUDAD, SUCURSAL, VALOR_REAL, MONEDA, CAUSAS, BL_ORIG, ANULADO, CODCAT, BL, FECHA_TASA, TASA_LNA, ESQ, BLOQUEAR) VALUES";

                        CadValores = CadValores + "('" + cboOPERACION.SelectedValue.Trim() + "','" + Numdoc + "',1,'','" + cboOPERACION.Text.Trim() + "','N',''" +
                                    ",'','','NA'," + wdifer.ToString() + ",'" + lafecha + "',0,0,'" + wcodter + "','" + cboLINEA.SelectedValue.Trim() + "','NA','NA','NA'," +
                                    RtxnDIFERENCIA.Value.ToString().Trim() + ",'TRM','NA','NA',0,'NA','NA','" + lafecha + "',0,'NA',0)";

                        sqlUpdateCommandDET += CadValores;

                        sqlSelectCommand1 = "SELECT * FROM DCTO_INTERCOMPANY WHERE CODIGO='" + cboOPERACION.SelectedValue.Trim() + "'";
                        adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        adapter.SelectCommand.Connection.Open();
                        DataTable DTCompany = new DataTable();
                        adapter.Fill(DTCompany);

                        int nrg = 1;
                        string wcuenta = "";
                        string wcomando = "";
                        double rtefte = 0;
                        string mov = "";      //  Para sabe la naturaleza del registro del banco

                        if (cboDolar.SelectedValue == "VU")
                        {
                            mov = RtxnDIFERENCIA.Value > 0 ? "D" : "C";      //  Para sabe la naturaleza del registro del banco

                            if (RtxnDIFERENCIA.Value > 0)
                            {
                                wcuenta = DTCompany.Rows[0]["CTA_CREDITO"].ToString().Trim();

                                wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                    "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                    "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                    "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, '" + cboOPERACION.Text.Trim() +
                                    "', '', ''," + nrg.ToString() + ", 'C'," + wdifer.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                    cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                                nrg++;
                                wcuenta = DTCompany.Rows[0]["AUTORENTA_CR"].ToString().Trim();
                                double valauto = Math.Round(wdifer * 0.008, 0);

                                wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                    "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                    "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                    "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, 'AUTORENTA CR', '', ''," + nrg.ToString() + ", 'C'," +
                                    valauto.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                    cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                                nrg++;
                                wcuenta = DTCompany.Rows[0]["AUTORENTA_DB"].ToString().Trim();

                                wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                    "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                    "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                    "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, 'AUTORENTA DB', '', ''," + nrg.ToString() + ", 'D'," +
                                    valauto.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                    cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";
                            }
                            else            //  Si es perdida
                            {
                                wcuenta = DTCompany.Rows[0]["CTA_DEBITO"].ToString().Trim();

                                wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                    "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                    "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                    "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, '" + cboOPERACION.Text.Trim() +
                                    "', '', ''," + nrg.ToString() + ", 'D'," + wdifer.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                    cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";
                            }

                            if (cboRTEFTE.SelectedValue != null && cboRTEFTE.SelectedValue != "")
                            {
                                string[] cadrte = cboRTEFTE.Text.Split('-');
                                wcuenta = cadrte[0];
                                double prcrte = Convert.ToDouble(cadrte[2]);
                                rtefte = Math.Round(wdifer * (prcrte / 100), 2);

                                nrg++;
                                wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                    "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                    "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                    "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, '" + cadrte[1].Trim() +
                                    "', '', ''," + nrg.ToString() + ", 'D'," + rtefte.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                    cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";
                            }

                            nrg++;
                            wcuenta = RgBanco["COD_CUENTA"].ToString().Trim();
                            wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, '" + cboOPERACION.Text.Trim() +
                                "', '', ''," + nrg.ToString() + ", '" + mov + "'," + (wdifer - rtefte).ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                            sqlUpdateCommandDET += wcomando;
                        }

                        if (cboDolar.SelectedValue == "CU")
                        {
                            mov = RtxnDIFERENCIA.Value > 0 ? "C" : "D";      //  Para sabe la naturaleza del registro del banco
                            if (RtxnDIFERENCIA.Value > 0)
                            {
                                wcuenta = DTCompany.Rows[0]["CTA_DEBITO"].ToString().Trim();

                                wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                    "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                    "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                    "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, '" + cboOPERACION.Text.Trim() +
                                    "', '', ''," + nrg.ToString() + ", 'D'," + wdifer.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                    cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                                nrg++;
                            }
                            else            //  Si es perdida
                            {
                                wcuenta = DTCompany.Rows[0]["CTA_CREDITO"].ToString().Trim();

                                wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                    "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                    "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                    "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, '" + cboOPERACION.Text.Trim() +
                                    "', '', ''," + nrg.ToString() + ", 'D'," + wdifer.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                    cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";
                                nrg++;

                                wcuenta = DTCompany.Rows[0]["AUTORENTA_CR"].ToString().Trim();
                                double valauto = Math.Round(wdifer * (8 / 1000), 0);
                                
                                wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                    "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                    "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                    "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, 'AUTORENTA CR', '', ''," + nrg.ToString() + ", 'C'," +
                                    valauto.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                    cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                                nrg++;
                                wcuenta = DTCompany.Rows[0]["AUTORENTA_DB"].ToString().Trim();

                                wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                    "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                    "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                    "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, 'AUTORENTA DB', '', ''," + nrg.ToString() + ", 'D'," +
                                    wdifer.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                    cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                            }

                            if (cboRTEFTE.SelectedValue != null && cboRTEFTE.SelectedValue != "")
                            {
                                string[] cadrte = cboRTEFTE.Text.Split('-');
                                wcuenta = cadrte[0];
                                double prcrte = Convert.ToDouble(cadrte[2]);
                                rtefte = Math.Round(wdifer * (prcrte / 100), 2);

                                nrg++;
                                wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                    "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                    "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                    "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, '" + cadrte[1].Trim() +
                                    "', '', ''," + nrg.ToString() + ", 'D'," + rtefte.ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                    cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";
                            }

                            nrg++;
                            wcuenta = RgBanco["COD_CUENTA"].ToString().Trim();
                            wcomando = wcomando + " INSERT INTO MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO," +
                                "SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE,IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR," +
                                "ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,	EXP_IMP,CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR)	VALUES(" +
                                "'" + cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', '" + lafecha + "', '" + cboLINEA.SelectedValue.Trim() + "', '', '01', '', '" + wcodter + "', '" + wcuenta + "', 0, '" + cboOPERACION.Text.Trim() +
                                "', '', ''," + nrg.ToString() + ", '" + mov + "'," + (wdifer - rtefte).ToString().Trim() + ",'" + Numdoc + "','" + cboOPERACION.SelectedValue.Trim() + "','','','" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "',0,0,'" +
                                cboLINEA.SelectedValue.Trim() + "','','','101',0,'',0,'','','','OTR','O','','BOG','N','','',0,'" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                            sqlUpdateCommandDET += wcomando;
                        }

                        string wcommvg = " INSERT INTO MOVG" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " (DOCUMENTO, NUMERO_CPB, MGE_CONCPB, APLICA_CRE, FECHA_CREA ," +
                            "OPER_CREA, FECHA_UACT, OPER_UACT, MGE_LOTE, FRAUDE, CHEQUE ,MES ,TERCERO, BCO_CODIGO ,ANULADO, LINEA,  DCTO_REF,BLOQUEAR,YEAR) VALUES('" +
                            cboOPERACION.SelectedValue.Trim() + "', '" + Numdoc + "', 'PAGO ELECTRONICO USD', 0, '" + lafecha + "', 'WEBRC', '" + lafecha + "', 'WEBRC', 0, '', '', '" +
                            Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "','" + wcodter + "','" + cboBANCOORG.SelectedValue.Trim() + "',0,'ULS','',0,'" +
                            Rdfechaproceso.SelectedDate.Value.Year.ToString() + "')";

                        sqlUpdateCommandDET += wcommvg;

                        sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + (Convert.ToInt32(Numdoc) + 1).ToString().Trim() + "' WHERE DOCUMENTO IN('" + cboOPERACION.SelectedValue.Trim() + "') SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + cboOPERACION.SelectedValue.Trim() + "'";

                    }

                    string sqlTrans = sqlUpdateCommandDET;
                    SqlConnection Connection = new SqlConnection();
                    Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                    SqlCommand Command = new SqlCommand(sqlTrans, Connection);
                    Command.CommandTimeout = 5000;

                    if (Connection.State.Equals(ConnectionState.Closed))
                        Connection.Open();
                    Command.CommandText = sqlTrans;
                    Object resultadoEscalar = Command.ExecuteScalar();
                    Connection.Close();

                    if (resultadoEscalar != null)
                    {
                        lafecha = Rdfechaproceso.SelectedDate.Value.Year.ToString() + "/" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

                        ReportViewer1.Attributes.Clear();
                        ReportViewer1.Parameters = null;

                        var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                        reportSource.IdentifierType = IdentifierType.TypeReportSource;
                        reportSource.Identifier = "ReportesCargo.ModContab.Rep_DctoContable" + ", ReportesCargo";
                        reportSource.Parameters.Add("Dcto", cboOPERACION.SelectedValue.Trim());
                        reportSource.Parameters.Add("Numero", Numdoc);
                        reportSource.Parameters.Add("Fecha", lafecha);
                        reportSource.Parameters.Add("empresa", empresa);

                        ReportViewer1.ReportSource = reportSource;
                        ReportViewer1.DataBind();
                        ReportViewer1.Visible = true;

                    }
                }
            }
        }

        protected void RtxnUSD_TextChanged(object sender, EventArgs e)
        {
            if(RtxnUSD.Value > 0 && RtxnTASANEGOCIACION.Value > 0 && RtxnTASACUMPLIMIENTO.Value > 0)
            {
                if (cboOPERACION.SelectedValue.Trim() == "FO")
                {
                    double difere = Convert.ToDouble(RtxnTASACUMPLIMIENTO.Value - RtxnTASANEGOCIACION.Value);
                    RtxnPESOS.Value = RtxnTASANEGOCIACION.Value * RtxnUSD.Value;
                    RtxnDIFERENCIA.Value = difere * RtxnUSD.Value;
                }
            }
        }

        protected void cboBANCODEST_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            if (cboDESTINO.SelectedValue != null && cboDESTINO.SelectedValue != "")
            {
                string nombase = cboDESTINO.SelectedValue.Trim() + ".DBO.";
                string sqlSelectCommand = "SELECT rtrim(BCO_CODIGO) AS CODIGO,(rtrim(BCO_CODIGO)+'-'+rtrim(BCO_NOMBRE)) AS NOMBRE FROM " + nombase + "TAB_BCOS WHERE BCO_CODIGO LIKE '" + e.Text + "%' OR BCO_NOMBRE LIKE '" + e.Text + "%' ORDER BY NOMBRE";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                DataTable DTBcoDst = new DataTable();
                adapter.Fill(DTBcoDst);
                if (DTBcoDst.Rows.Count > 0)
                {
                    cboBANCODEST.ClearSelection();
                    cboBANCODEST.Items.Clear();
                    cboBANCODEST.DataSource = DTBcoDst;
                    cboBANCODEST.DataTextField = "NOMBRE";
                    cboBANCODEST.DataValueField = "CODIGO";
                    cboBANCODEST.Font.Size = 8;
                    cboBANCODEST.Font.Name = "Verdana";
                    cboBANCODEST.DataBind();
                }
            }
        }

        protected void cboDESTINO_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboDESTINO.SelectedValue != null && cboDESTINO.SelectedValue != "")
            {
                string nombase = cboDESTINO.SelectedValue.Trim() + ".DBO.";
                if (cboDESTINO.SelectedValue.Contains("AMC") || cboDESTINO.SelectedValue.Contains("AGEPOR") || cboDESTINO.SelectedValue.Contains("ANDINA") || cboDESTINO.SelectedValue.Contains("ZOMAC") || cboDESTINO.SelectedValue.Contains("INVEST"))
                {
                    string wlinkSrv = System.Configuration.ConfigurationManager.AppSettings["LinkserverFAM"];
                    nombase = wlinkSrv + "." + nombase;
                }
                string sqlSelectCommand = "SELECT top 20 rtrim(BCO_CODIGO) AS CODIGO,(rtrim(BCO_CODIGO)+'-'+rtrim(BCO_NOMBRE)) AS NOMBRE FROM " + nombase + "TAB_BCOS ORDER BY NOMBRE";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                DataTable DTBcoDst = new DataTable();
                adapter.Fill(DTBcoDst);
                if (DTBcoDst.Rows.Count > 0)
                {
                    cboBANCODEST.ClearSelection();
                    cboBANCODEST.Items.Clear();
                    cboBANCODEST.DataSource = DTBcoDst;
                    cboBANCODEST.DataTextField = "NOMBRE";
                    cboBANCODEST.DataValueField = "CODIGO";
                    cboBANCODEST.Font.Size = 8;
                    cboBANCODEST.Font.Name = "Verdana";
                    cboBANCODEST.DataBind();
                }
            }
        }
    }
}