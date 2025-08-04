using System;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.Reflection;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
//using ClosedXML.Excel;
using System.Net.Mail;
using System.IO;

using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Telerik.ReportViewer.Html5.WebForms;

namespace GrupoCargo.ModBancos
{
    public partial class frnEmiTransferencias : System.Web.UI.Page
    {
        DataTable DtPagosdet = new DataTable();
        DataTable DtPagosMail = new DataTable();
        private NGEmail ngemail = new NGEmail();
        private GeneralDAO GenDAO = new GeneralDAO();
        string NomEnviaMail = "";
        string empresa = "";
        string wAhCte="";
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (IsPostBack == false)
            {
                DtPagosMail.Columns.Add("TERCERO", typeof(string));
                DtPagosMail.Columns.Add("BENEFICIA", typeof(string));
                DtPagosMail.Columns.Add("DESCRIP", typeof(string));
                DtPagosMail.Columns.Add("TIPO_CUENT", typeof(string));
                DtPagosMail.Columns.Add("CUENTA_BAN", typeof(string));
                DtPagosMail.Columns.Add("EMAIL_HJ", typeof(string));
                DtPagosMail.Columns.Add("FACTURAS", typeof(string));
                DtPagosMail.Columns.Add("CODCTABCO", typeof(string));
                DtPagosMail.Columns.Add("VALOR", typeof(Decimal));

                Session["DtPagosMail"] = DtPagosMail;

                RdFechaProceso.SelectedDate = DateTime.Now.Date;
                DtPagosdet.Clear();
                RdDetalle.DataSource = null;
                CargarPropiedades();
            }
            else
            {
                if (Session["DtPagosdet"] != null)
                {
                    DtPagosdet = (DataTable)Session["DtPagosdet"];
                }

                DataSet DS = new DataSet();
                DS = GenDAO.ConsultQuery("SELECT EmailTesoreria FROM EMPRESA WHERE NOMBRE = '" + empresa + "'", "ULS");
                if (DS.Tables[0].Rows.Count > 0)
                {
                    NomEnviaMail = DS.Tables[0].Rows[0]["EmailTesoreria"].ToString().Trim();
                }
            }
        }

        private void CargarPropiedades()
        {
            string sqlSelectCommand = "SELECT BCO_CODIGO,RTRIM(BCO_CODIGO) + ' - ' + RTRIM(BCO_NOMBRE) AS NOMBRE, BCO_NOMBRE, RTRIM(COD_CUENTA) AS CUENTA FROM TAB_BCOS ORDER BY BCO_NOMBRE ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
            DataTable DTBanco = new DataTable();
            adapter.Fill(DTBanco);
            cboBanco.DataSource = DTBanco;
            cboBanco.DataTextField = "NOMBRE";
            cboBanco.DataValueField = "BCO_CODIGO";
            cboBanco.DataBind();

            string sqlSelectCommandC = "SELECT LNA,NOL,RTRIM(LNA) + ' - ' + RTRIM(NOL) AS NOMBRE FROM LINEAMAR WHERE PAIS = 'CO' ORDER BY NOL";

            SqlDataAdapter adapterC = new SqlDataAdapter(sqlSelectCommandC, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
            DataTable DTLinea = new DataTable();
            adapterC.Fill(DTLinea);
            cboLinea.DataSource = DTLinea;
            cboLinea.DataTextField = "NOMBRE";
            cboLinea.DataValueField = "LNA";
            cboLinea.DataBind();
        }
        protected void cboLinea_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {

            DtPagosdet.Clear();
            RdDetalle.DataSource = null;

            string sqlSelectCommand = "exec Sp_RepProgPagos '" + cboBanco.SelectedValue.Trim() + "','" + cboLinea.SelectedValue.Trim() + "','','" + empresa + "'" ;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
            adapter.Fill(DtPagosdet);
            
            //int altura = DtPagosdet.Rows.Count * 28;
            //RdDetalle.Height = Unit.Pixel(altura);
            if (DtPagosdet.Rows.Count > 0)
            {
                var TotalPES = DtPagosdet.Compute("SUM(VALOR)", "");
                var TipoDato = TotalPES.GetType();

                if (Convert.ToString(TipoDato) != "System.Decimal")
                {
                    TotalPES = 0;
                }
                TotalPagar.Value = Convert.ToDouble(TotalPES);
                TotalPagar.DataBind();
            }
            RdDetalle.DataSource = DtPagosdet;
            RdDetalle.DataBind();

            Session["DtPagosdet"] = DtPagosdet;

            RdDetalle.Rebind();

        }
        protected void RdDetalle_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {

        }


        protected void BtnGrabar_Click(object sender, EventArgs e)
        {

            int xmes = RdFechaProceso.SelectedDate.Value.Date.Month;
            int xano = RdFechaProceso.SelectedDate.Value.Date.Year;

            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
            object objempresa = (object)Activator.CreateInstance(System.Reflection.Assembly.Load("Parametros").GetType("Parametros.Empresa.Linea"));
            string wlinea = "";
            wlinea = objempresa.GetType().GetProperty(empresa).GetValue(objempresa, null).ToString(); ;

            string sqlSelectCommand = "select CERRADO = substring(ACT_PERIOD, " + xmes.ToString() + ", 1) from APL_EST1 where ANO = " + xano.ToString();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtPerCerrado = new DataTable();
            adapter.Fill(DtPerCerrado);
            DataRow xwr = DtPerCerrado.Rows[0];

            if (xwr["CERRADO"].ToString() == "N")
            {
                string Wfiltro = "";

                if (RbOption.Items[1].Selected == true)     //  Obligaciones por vencer
                {
                    Wfiltro = "2";
                    Genera_DctoNomina();
                }
                else
                {

                    if (ChkPagoD.Checked.Equals(true))
                    {
                        string WCBanco = cboBanco.SelectedValue.Trim();
                        string WCLinea = cboLinea.SelectedValue.Trim() =="" ? wlinea : cboLinea.SelectedValue.Trim();
                        string NomCab = "";
                        string NomDet = "";

                        DtPagosMail.Clear();

                        var distinctNames = (from row in DtPagosdet.AsEnumerable()
                                             select row.Field<string>("TERCERO")).Distinct();               // Agrupa y filtra por tercero la tabla

                        if (distinctNames != null)
                        {

                            if (Session["DtPagosMail"] != null)
                            {
                                DtPagosMail = (DataTable)Session["DtPagosMail"];
                            }

                            adapter = new SqlDataAdapter();

                            NomCab = "MOVG" + RdFechaProceso.SelectedDate.Value.Year.ToString();
                            NomDet = "MOVD" + RdFechaProceso.SelectedDate.Value.Year.ToString();

                            string sqlSelectCommand1 = "SELECT * FROM " + NomCab + " WHERE 1=2 ";

                            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                            adapter.SelectCommand.Connection.Open();
                            DataTable DTMovgen = new DataTable();
                            adapter.Fill(DTMovgen);

                            sqlSelectCommand1 = "SELECT * FROM " + NomDet + " WHERE 1=2 ";

                            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                            adapter.SelectCommand.Connection.Open();
                            DataTable DTMovd = new DataTable();
                            adapter.Fill(DTMovd);

                            sqlSelectCommand1 = "SELECT CONVERT(INT,DOC_NUMDOC) AS NUMERO  FROM DOCUMENT WHERE DOCUMENTO = 'G1'";
                            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                            adapter.SelectCommand.Connection.Open();
                            int ConsecG1 = Convert.ToInt32(adapter.SelectCommand.ExecuteScalar());
                            string Numdoc = Convert.ToString(ConsecG1);

                            foreach (var name in distinctNames)
                            {

                                var Total = DtPagosdet.Compute("SUM(VALOR)", "TERCERO = '" + name.Trim() + "'");
                                Decimal totTercero = Convert.ToDecimal(Total);

                                DataRow[] drSel = DtPagosdet.Select("TERCERO = '" + name.Trim() + "'", "");

                                if (drSel.Length > 0)
                                {
                                    string CadOblg = "";
                                    DataRow DrMail = DtPagosMail.NewRow();
                                    DrMail["TERCERO"] = Convert.ToString(drSel[0]["TERCERO"]).Trim();
                                    DrMail["BENEFICIA"] = Convert.ToString(drSel[0]["BENEFICIA"]).Trim();
                                    DrMail["DESCRIP"] = Convert.ToString(drSel[0]["DESCRIP"]).Trim();
                                    DrMail["TIPO_CUENT"] = Convert.ToString(drSel[0]["TIPO_CUENT"]).Trim();
                                    DrMail["VALOR"] = totTercero;
                                    DrMail["CUENTA_BAN"] = Convert.ToString(drSel[0]["CUENTA_BAN"]).Trim();
                                    DrMail["CODCTABCO"] = Convert.ToString(drSel[0]["CTACONBCO"]).Trim();
                                    DrMail["EMAIL_HJ"] = Convert.ToString(drSel[0]["EMAIL_HJ"]).Trim();

                                    foreach (DataRow drp in drSel)
                                    {
                                        CadOblg = CadOblg + Convert.ToString(drp["FACTURA"]).Trim() + ",";
                                    }

                                    DrMail["FACTURAS"] = CadOblg;

                                    DtPagosMail.Rows.Add(DrMail);
                                }
                            }

                            DataRow rMg = DTMovgen.NewRow();
                            rMg["DOCUMENTO"] = "G1";
                            rMg["NUMERO_CPB"] = Convert.ToString(ConsecG1);
                            rMg["MGE_CONCPB"] = "TRANSFERENCIA ELECTRONICA";
                            rMg["APLICA_CRE"] = 2;
                            rMg["FECHA_CREA"] = RdFechaProceso.SelectedDate.Value;
                            rMg["OPER_CREA"] = persona.usuario;
                            rMg["FECHA_UACT"] = RdFechaProceso.SelectedDate.Value;
                            rMg["OPER_UACT"] = persona.usuario;
                            rMg["MGE_LOTE"] = 0;
                            rMg["FRAUDE"] = "";
                            rMg["CHEQUE"] = "";
                            rMg["MES"] = RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                            rMg["TERCERO"] = "";
                            rMg["BCO_CODIGO"] = WCBanco;
                            rMg["ANULADO"] = 0;
                            rMg["LINEA"] = WCLinea;
                            rMg["DCTO_REF"] = "";
                            rMg["BLOQUEAR"] = 0;
                            rMg["YEAR"] = DateTime.Now.Date.Year.ToString();

                            DTMovgen.Rows.Add(rMg);  //  agrega el registro

                            int nitem = 1;

                            foreach (DataRow drp in DtPagosdet.Rows)
                            {

                                DataSet DSObls = new DataSet();

                                DSObls = GenDAO.ConsultQuery("EXEC Sp_Devuelve_OblXlinea '" + Convert.ToString(drp["FACTURA"]).Trim() + "','" + drp["TERCERO"].ToString().Trim() + "','" + drp["CTAXPAG"].ToString().Trim() + "'", empresa);

                                if (DSObls.Tables[0].Rows.Count > 1)
                                {
                                    foreach (DataRow rgObl in DSObls.Tables[0].Rows)
                                    {
                                        DataRow rMd = DTMovd.NewRow();
                                        rMd["DOCUMENTO"] = "G1";
                                        rMd["NUMERO_CPB"] = Convert.ToString(ConsecG1);
                                        rMd["MDE_FEHCPB"] = RdFechaProceso.SelectedDate.Value;
                                        rMd["CEN_UTILID"] = rgObl["LNA"];
                                        rMd["SUB_UTILID"] = "";
                                        rMd["CEN_COSTO"] = drp["CEN_COSTO"];
                                        rMd["SUB_COSTO"] = "";
                                        rMd["TERCERO"] = drp["TERCERO"];
                                        rMd["COD_CUENTA"] = drp["CTAXPAG"];
                                        rMd["MDE_BASE"] = 0;
                                        rMd["MDE_CONCEP"] = "TRANSFER. ELECTRONICA FACT-" + Convert.ToString(drp["FACTURA"]).Trim();
                                        rMd["IND_AJUSTE"] = "";
                                        rMd["IND_MAYOR"] = "";
                                        rMd["NUM_ITEM"] = nitem;
                                        rMd["MDE_TMVTO"] = "D";
                                        rMd["MDE_VALOR"] = rgObl["Saldo"];
                                        rMd["MDE_DOCRE1"] = Convert.ToString(drp["FACTURA"]).Trim();
                                        rMd["MDE_DOCRE2"] = "";
                                        rMd["COD_FLUJO"] = "";
                                        rMd["FACTVEND"] = "";
                                        rMd["MES"] = RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                        rMd["DESCRIPTOR"] = "";
                                        rMd["ANULADO"] = 0;
                                        rMd["LNA"] = rgObl["LNA"];
                                        rMd["RCL"] = "";
                                        rMd["TERCERO2"] = "";
                                        rMd["CIT"] = "";
                                        rMd["MDE_VAL_MD"] = 0;
                                        rMd["MONEDA"] = "TRM";
                                        rMd["TASA"] = Convert.ToDecimal(drp["RENTABILID"]);
                                        rMd["TDC"] = "";
                                        rMd["BL"] = "";
                                        rMd["CNTR"] = "";
                                        rMd["CATCXC"] = "";
                                        rMd["GRPCXC"] = "";
                                        rMd["EXP_IMP"] = "";
                                        rMd["CIUDAD"] = Convert.ToString(drp["CIUDAD"]).Trim();
                                        rMd["CREA_OBL"] = "N";
                                        rMd["FILE_NUM"] = "";
                                        rMd["COD_PRE"] = "";
                                        rMd["BLOQUEAR"] = 0;
                                        rMd["YEAR"] = DateTime.Now.Date.Year.ToString();

                                        DTMovd.Rows.Add(rMd);  //  agrega el registro

                                        nitem++;

                                        //rMd = DTMovd.NewRow();          // Adicionar registro contrapartida del BANCO
                                        //rMd["DOCUMENTO"] = "G1";
                                        //rMd["NUMERO_CPB"] = Convert.ToString(ConsecG1); ;
                                        //rMd["MDE_FEHCPB"] = RdFechaProceso.SelectedDate.Value;
                                        //rMd["CEN_UTILID"] = rgObl["LNA"];
                                        //rMd["SUB_UTILID"] = "";
                                        //rMd["CEN_COSTO"] = drp["CEN_COSTO"];
                                        //rMd["SUB_COSTO"] = "";
                                        //rMd["TERCERO"] = drp["TERCERO"];
                                        //rMd["COD_CUENTA"] = drp["CTACONBCO"];
                                        //rMd["MDE_BASE"] = 0;
                                        //rMd["MDE_CONCEP"] = "TRANSFERERENCIA ELECTRONICA " + WCBanco;
                                        //rMd["IND_AJUSTE"] = "";
                                        //rMd["IND_MAYOR"] = "";
                                        //rMd["NUM_ITEM"] = nitem;
                                        //rMd["MDE_TMVTO"] = "C";
                                        //rMd["MDE_VALOR"] = rgObl["Saldo"];
                                        //rMd["MDE_DOCRE1"] = Convert.ToString(drp["FACTURA"]).Trim();
                                        //rMd["MDE_DOCRE2"] = "";
                                        //rMd["COD_FLUJO"] = "";
                                        //rMd["FACTVEND"] = "";
                                        //rMd["MES"] = RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                        //rMd["DESCRIPTOR"] = "";
                                        //rMd["ANULADO"] = 0;
                                        //rMd["LNA"] = rgObl["LNA"];
                                        //rMd["RCL"] = "";
                                        //rMd["TERCERO2"] = "";
                                        //rMd["CIT"] = "";
                                        //rMd["MDE_VAL_MD"] = 0;
                                        //rMd["MONEDA"] = "TRM";
                                        //rMd["TASA"] = Convert.ToDecimal(drp["RENTABILID"]);
                                        //rMd["TDC"] = "";
                                        //rMd["BL"] = "";
                                        //rMd["CNTR"] = "";
                                        //rMd["CATCXC"] = "";
                                        //rMd["GRPCXC"] = "";
                                        //rMd["EXP_IMP"] = "";
                                        //rMd["CIUDAD"] = Convert.ToString(drp["CIUDAD"]).Trim();
                                        //rMd["CREA_OBL"] = "N";
                                        //rMd["FILE_NUM"] = "";
                                        //rMd["COD_PRE"] = "";
                                        //rMd["BLOQUEAR"] = 0;
                                        //rMd["YEAR"] = RdFechaProceso.SelectedDate.Value.Year.ToString();

                                        //DTMovd.Rows.Add(rMd);  //  agrega el registro

                                        //nitem++;
                                    }
                                }
                                else
                                {
                                    DataRow rMd = DTMovd.NewRow();
                                    rMd["DOCUMENTO"] = "G1";
                                    rMd["NUMERO_CPB"] = Convert.ToString(ConsecG1);
                                    rMd["MDE_FEHCPB"] = RdFechaProceso.SelectedDate.Value;
                                    rMd["CEN_UTILID"] = Convert.ToString(drp["LNA"]).Trim();
                                    rMd["SUB_UTILID"] = "";
                                    rMd["CEN_COSTO"] = drp["CEN_COSTO"];
                                    rMd["SUB_COSTO"] = "";
                                    rMd["TERCERO"] = drp["TERCERO"];
                                    rMd["COD_CUENTA"] = drp["CTAXPAG"];
                                    rMd["MDE_BASE"] = 0;
                                    rMd["MDE_CONCEP"] = "TRANSFER. ELECTRONICA FACT-" + Convert.ToString(drp["FACTURA"]).Trim();
                                    rMd["IND_AJUSTE"] = "";
                                    rMd["IND_MAYOR"] = "";
                                    rMd["NUM_ITEM"] = nitem;
                                    rMd["MDE_TMVTO"] = "D";
                                    rMd["MDE_VALOR"] = drp["VALOR"];
                                    rMd["MDE_DOCRE1"] = Convert.ToString(drp["FACTURA"]).Trim();
                                    rMd["MDE_DOCRE2"] = "";
                                    rMd["COD_FLUJO"] = "";
                                    rMd["FACTVEND"] = "";
                                    rMd["MES"] = RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                    rMd["DESCRIPTOR"] = "";
                                    rMd["ANULADO"] = 0;
                                    rMd["LNA"] = Convert.ToString(drp["LNA"]).Trim();
                                    rMd["RCL"] = "";
                                    rMd["TERCERO2"] = "";
                                    rMd["CIT"] = "";
                                    rMd["MDE_VAL_MD"] = 0;
                                    rMd["MONEDA"] = "TRM";
                                    rMd["TASA"] = Convert.ToDecimal(drp["RENTABILID"]);
                                    rMd["TDC"] = "";
                                    rMd["BL"] = "";
                                    rMd["CNTR"] = "";
                                    rMd["CATCXC"] = "";
                                    rMd["GRPCXC"] = "";
                                    rMd["EXP_IMP"] = "";
                                    rMd["CIUDAD"] = Convert.ToString(drp["CIUDAD"]).Trim();
                                    rMd["CREA_OBL"] = "N";
                                    rMd["FILE_NUM"] = "";
                                    rMd["COD_PRE"] = "";
                                    rMd["BLOQUEAR"] = 0;
                                    rMd["YEAR"] = DateTime.Now.Date.Year.ToString();

                                    DTMovd.Rows.Add(rMd);  //  agrega el registro

                                    nitem++;

                                    //rMd = DTMovd.NewRow();          // Adicionar registro contrapartida del BANCO
                                    //rMd["DOCUMENTO"] = "G1";
                                    //rMd["NUMERO_CPB"] = Convert.ToString(ConsecG1); ;
                                    //rMd["MDE_FEHCPB"] = RdFechaProceso.SelectedDate.Value;
                                    //rMd["CEN_UTILID"] = Convert.ToString(drp["LNA"]).Trim();
                                    //rMd["SUB_UTILID"] = "";
                                    //rMd["CEN_COSTO"] = drp["CEN_COSTO"];
                                    //rMd["SUB_COSTO"] = "";
                                    //rMd["TERCERO"] = drp["TERCERO"];
                                    //rMd["COD_CUENTA"] = drp["CTACONBCO"];
                                    //rMd["MDE_BASE"] = 0;
                                    //rMd["MDE_CONCEP"] = "TRANSFERERENCIA ELECTRONICA " + WCBanco;
                                    //rMd["IND_AJUSTE"] = "";
                                    //rMd["IND_MAYOR"] = "";
                                    //rMd["NUM_ITEM"] = nitem;
                                    //rMd["MDE_TMVTO"] = "C";
                                    //rMd["MDE_VALOR"] = drp["VALOR"];
                                    //rMd["MDE_DOCRE1"] = Convert.ToString(drp["FACTURA"]).Trim();
                                    //rMd["MDE_DOCRE2"] = "";
                                    //rMd["COD_FLUJO"] = "";
                                    //rMd["FACTVEND"] = "";
                                    //rMd["MES"] = RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                    //rMd["DESCRIPTOR"] = "";
                                    //rMd["ANULADO"] = 0;
                                    //rMd["LNA"] = Convert.ToString(drp["LNA"]).Trim();
                                    //rMd["RCL"] = "";
                                    //rMd["TERCERO2"] = "";
                                    //rMd["CIT"] = "";
                                    //rMd["MDE_VAL_MD"] = 0;
                                    //rMd["MONEDA"] = "TRM";
                                    //rMd["TASA"] = Convert.ToDecimal(drp["RENTABILID"]);
                                    //rMd["TDC"] = "";
                                    //rMd["BL"] = "";
                                    //rMd["CNTR"] = "";
                                    //rMd["CATCXC"] = "";
                                    //rMd["GRPCXC"] = "";
                                    //rMd["EXP_IMP"] = "";
                                    //rMd["CIUDAD"] = Convert.ToString(drp["CIUDAD"]).Trim();
                                    //rMd["CREA_OBL"] = "N";
                                    //rMd["FILE_NUM"] = "";
                                    //rMd["COD_PRE"] = "";
                                    //rMd["BLOQUEAR"] = 0;
                                    //rMd["YEAR"] = RdFechaProceso.SelectedDate.Value.Year.ToString();

                                    //DTMovd.Rows.Add(rMd);  //  agrega el registro

                                    //nitem++;

                                }
                            }       // fin recorre filtro por tercero

                            foreach (DataRow rgbco in DtPagosMail.Rows)
                            {

                                DataRow rMd = DTMovd.NewRow();

                                rMd = DTMovd.NewRow();          // Adicionar registro contrapartida del BANCO
                                rMd["DOCUMENTO"] = "G1";
                                rMd["NUMERO_CPB"] = Convert.ToString(ConsecG1);
                                rMd["MDE_FEHCPB"] = RdFechaProceso.SelectedDate.Value;
                                rMd["CEN_UTILID"] = wlinea;
                                rMd["SUB_UTILID"] = "";
                                rMd["CEN_COSTO"] = "";
                                rMd["SUB_COSTO"] = "";
                                rMd["TERCERO"] = rgbco["TERCERO"];
                                rMd["COD_CUENTA"] = rgbco["CODCTABCO"];
                                rMd["MDE_BASE"] = 0;
                                rMd["MDE_CONCEP"] = "TRANSFERERENCIA ELECTRONICA ";
                                rMd["IND_AJUSTE"] = "";
                                rMd["IND_MAYOR"] = "";
                                rMd["NUM_ITEM"] = nitem;
                                rMd["MDE_TMVTO"] = "C";
                                rMd["MDE_VALOR"] = rgbco["VALOR"];
                                rMd["MDE_DOCRE1"] = Convert.ToString(ConsecG1);
                                rMd["MDE_DOCRE2"] = "";
                                rMd["COD_FLUJO"] = "";
                                rMd["FACTVEND"] = "";
                                rMd["MES"] = RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                rMd["DESCRIPTOR"] = "";
                                rMd["ANULADO"] = 0;
                                rMd["LNA"] = wlinea;
                                rMd["RCL"] = "";
                                rMd["TERCERO2"] = "";
                                rMd["CIT"] = "";
                                rMd["MDE_VAL_MD"] = 0;
                                rMd["MONEDA"] = "TRM";
                                rMd["TASA"] = 0;
                                rMd["TDC"] = "";
                                rMd["BL"] = "";
                                rMd["CNTR"] = "";
                                rMd["CATCXC"] = "";
                                rMd["GRPCXC"] = "";
                                rMd["EXP_IMP"] = "";
                                rMd["CIUDAD"] = "BOG";
                                rMd["CREA_OBL"] = "N";
                                rMd["FILE_NUM"] = "";
                                rMd["COD_PRE"] = "";
                                rMd["BLOQUEAR"] = 0;
                                rMd["YEAR"] = RdFechaProceso.SelectedDate.Value.Year.ToString();

                                DTMovd.Rows.Add(rMd);

                                nitem++;
                            }

                            ConsecG1++;     // Consecutivo del docuemnto G1



                            if (DTMovd.Rows.Count > 0)      // VERIFICA SI HAY REGISTROS DEL AT
                            {

                                int cont = 1;
                                var TotCrd = DTMovd.Compute("SUM(MDE_VALOR)", "mde_tmvto = 'C'");
                                var TotDeb = DTMovd.Compute("SUM(MDE_VALOR)", "mde_tmvto = 'D'");
                                decimal TotCredito = Convert.ToDecimal(TotCrd);
                                decimal TotDebito = Convert.ToDecimal(TotDeb);

                                if (TotCredito == TotDebito)
                                {
                                    string sqlUpdateCommandDET = "";
                                    string CadValores = "";

                                    foreach (DataRow RgP in DTMovd.Rows)
                                    {

                                        sqlUpdateCommandDET = sqlUpdateCommandDET + "INSERT INTO " + NomDet + "(DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO,SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE," +
                                        "IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR,ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,EXP_IMP," +
                                        "CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR) VALUES";

                                        CadValores = "";
                                        //if (CadValores.Length > 0)
                                        //{
                                        //    CadValores = CadValores + ",";
                                        //}

                                        string wfecha = RdFechaProceso.SelectedDate.Value.Year.ToString() + RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + RdFechaProceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

                                        CadValores = CadValores + "('" + RgP["DOCUMENTO"].ToString().Trim() + "','" + RgP["NUMERO_CPB"].ToString().Trim() + "','" + wfecha + "','" + RgP["CEN_UTILID"].ToString().Trim() + "','" +
                                        RgP["SUB_UTILID"].ToString().Trim() + "','" + RgP["CEN_COSTO"].ToString().Trim() + "','" + RgP["SUB_COSTO"].ToString().Trim() + "','" + RgP["TERCERO"].ToString().Trim() + "','" +
                                        RgP["COD_CUENTA"].ToString().Trim() + "'," + RgP["MDE_BASE"].ToString().Trim() + ",'" + RgP["MDE_CONCEP"].ToString().Trim() + "','" + RgP["IND_AJUSTE"].ToString().Trim() + "','" +
                                        RgP["IND_MAYOR"].ToString().Trim() + "'," + RgP["NUM_ITEM"].ToString().Trim() + ",'" + RgP["MDE_TMVTO"].ToString().Trim() + "'," + RgP["MDE_VALOR"].ToString().Trim() + ",'" +
                                        RgP["MDE_DOCRE1"].ToString().Trim() + "','" + RgP["MDE_DOCRE2"].ToString().Trim() + "','" + RgP["COD_FLUJO"].ToString().Trim() + "','" + RgP["FACTVEND"].ToString().Trim() + "','" +
                                        RgP["MES"].ToString().Trim() + "','" + RgP["DESCRIPTOR"].ToString().Trim() + "',0,'" + RgP["LNA"].ToString().Trim() + "','" + RgP["RCL"].ToString().Trim() + "','" +
                                        RgP["TERCERO2"].ToString().Trim() + "','" + RgP["CIT"].ToString().Trim() + "'," + RgP["MDE_VAL_MD"].ToString().Trim() + ",'" + RgP["MONEDA"].ToString().Trim() + "'," +
                                        RgP["TASA"].ToString().Trim() + ",'" + RgP["TDC"].ToString().Trim() + "','" + RgP["BL"].ToString().Trim() + "','" + RgP["CNTR"].ToString().Trim() + "','" + RgP["CATCXC"].ToString().Trim() + "','" +
                                        RgP["GRPCXC"].ToString().Trim() + "','" + RgP["EXP_IMP"].ToString().Trim() + "','" + RgP["CIUDAD"].ToString().Trim() + "','" + RgP["CREA_OBL"].ToString().Trim() + "','" +
                                        RgP["FILE_NUM"].ToString().Trim() + "','" + RgP["COD_PRE"].ToString().Trim() + "'," + RgP["BLOQUEAR"].ToString().Trim() + ",'" + RgP["YEAR"].ToString().Trim() + "') ";

                                        cont++;

                                        sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;
                                    }


                                    sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + (Convert.ToInt32(Numdoc) + 1).ToString() + "' WHERE DOCUMENTO = 'G1'";


                                    SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                    connection.Open();


                                    using (SqlTransaction tr = connection.BeginTransaction())
                                    {

                                        try
                                        {
                                            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                            {
                                                bulkCopy.DestinationTableName = NomCab;
                                                bulkCopy.WriteToServer(DTMovgen);

                                                string sqlUpdateCommand = sqlUpdateCommandDET;
                                                SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                                                Sqlcommand.Transaction = tr;
                                                Sqlcommand.ExecuteNonQuery();

                                                string sqlUpdateCommand1 = "UPDATE PROG_PAG SET GIRADO = 'S',NUME_CPB='" + Numdoc.ToString() + "' WHERE BANCO_GI = '" + cboBanco.SelectedValue.Trim() + "' AND GIRADO = ''";
                                                SqlCommand Sqlcommand1 = new SqlCommand(sqlUpdateCommand1, connection);
                                                Sqlcommand1.Transaction = tr;
                                                Sqlcommand1.ExecuteNonQuery();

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

                                    string mensaje = "Programacion de pagos contabilizada correctamente !!! " + " -- G1 " + Numdoc;

                                    RadNotificationMensajesgrd.Show(mensaje);

                                    if(RbOption.Items[0].Selected)
                                    {
                                        EnviaCorreo();
                                    }

                                    Session["DtPagosdet"] = null;
                                    RdDetalle.DataSource = null;
                                    RdDetalle.DataBind();

                                    string lafecha = RdFechaProceso.SelectedDate.Value.Year.ToString() + "/" + RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + RdFechaProceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
                                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                                    reportSource.Identifier = "ReportesCargo.ModContab.Rep_DctoContable" + ", ReportesCargo";
                                    reportSource.Parameters.Add("Dcto", "G1");
                                    reportSource.Parameters.Add("Numero", Numdoc);
                                    reportSource.Parameters.Add("Fecha", lafecha);
                                    reportSource.Parameters.Add("empresa", empresa);

                                    ReportViewer1.ReportSource = reportSource;
                                    ReportViewer1.DataBind();
                                    ReportViewer1.Visible = true;
                                }
                                else
                                {
                                    string mensaje = "Documento Descuadrado...";

                                    RadNotificationMensajesgrd.Show(mensaje);
                                }
                            }

                        }       // fin si agrupo por tercero
                    }
                }
            }
            else
            {
                  RadNotificationMensajesgrd.Show("EL PERIODO ESTA CERRADO ... !!!");
            }
        }


        void EnviaCorreo()
        {
            
            foreach (DataRow DrMail in DtPagosMail.Rows)
            {
                string wTercero = Convert.ToString(DrMail["TERCERO"]).Trim();
                string wEmail = Convert.ToString(DrMail["EMAIL_HJ"]).Trim().Replace(",", ";") ;
                string wNombreCliente = Convert.ToString(DrMail["BENEFICIA"]).Trim();
                string wFacturas = Convert.ToString(DrMail["FACTURAS"]).Trim();
                string wNomBanco = Convert.ToString(DrMail["DESCRIP"]).Trim();
                string wTpoCta = Convert.ToString(DrMail["TIPO_CUENT"]).Trim();
                string wNroCta = Convert.ToString(DrMail["CUENTA_BAN"]).Trim();
                Decimal wValor = Convert.ToDecimal(DrMail["VALOR"]);

                
                if (wEmail != null && wEmail != "")
                {
                    wAhCte = "";

                    if (wTpoCta.Equals("A"))
                    {
                        wAhCte = "de ahorros";
                    }
                    else
                    {
                        wAhCte = "Corriente";
                    }
                    UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                    List<string> attac = new List<string>();
                    string serverIp = ConfigurationManager.AppSettings["mailServer"];
                    
                    string contrasena = DesEncriptar(persona.contrasenacorreo);
                    //int ultpos = contrasena.LastIndexOf("Cargo");
                    //string elim = contrasena.Substring(0, ultpos);
                    //contrasena = contrasena.Replace(elim, "");
                    //contrasena = contrasena.Replace(empresa.ToLower() + "cargo","");
                    
                    //contrasena = contrasena.Replace("ulscargo", "");

                    //string contenido = ArmaCorreo_HTML(wTercero, Convert.ToDouble(wValor));

                    //string wcorreo = ngemail.sendMailHtmlexchage(persona.correo.Trim(), wEmail, "", "TRANSFERENCIA ELECTRONICA " + empresa, contenido, attac, serverIp, contrasena);

                    string contenido = ArmaCorreo_HTML(wTercero, Convert.ToDouble(wValor));

                    string sqlUpdateCommand1 = "SET QUOTED_IDENTIFIER OFF EXEC Sp_envioCorreo_PROGPAGOS \"" + contenido + "\",'" + wEmail + "','" + empresa + "'";
                    SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    connection.Open();
                    SqlCommand Sqlcommand1 = new SqlCommand(sqlUpdateCommand1, connection);
                    Sqlcommand1.ExecuteNonQuery();
                    connection.Close();
                }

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
        private string ArmaCorreo_HTML(string tercero,double ValorPago)
        {
            string CodHTML = "";

            DataRow[] wrow = DtPagosdet.Select("TERCERO='" + tercero + "'", "");
            string wNomBanco = wrow[0]["DESCRIP"].ToString();
            string wTpoCta = wrow[0]["TIPO_CUENT"].ToString();
            string wNroCta = wrow[0]["CUENTA_BAN"].ToString();

            string wAhCte = "";

            if (wTpoCta.Equals("A"))
                wAhCte = "de ahorros";
            else
                wAhCte = "Corriente";

            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

            string wAhCte_html = wAhCte;

            CodHTML = CodHTML + "<html> ";
            CodHTML = CodHTML + "<head> ";
            CodHTML = CodHTML + "</head> ";
            CodHTML = CodHTML + "<body> ";
            CodHTML = CodHTML + "<P>Bogota D.C," + String.Format("{0:MMMM d, yyyy}", DateTime.Today.Date) + " <br /> <br /> <br />";
            CodHTML = CodHTML + "Señores  <br />";
            CodHTML = CodHTML + "<b>" + wrow[0]["BENEFICIA"].ToString() + "</b> <br />";
            CodHTML = CodHTML + "Ciudad  <br /> <br />";
            CodHTML = CodHTML + "Buen día estimado proveedor, a continuación encontrara la información relacionada con el pago realizado por " + empresa.ToUpper() + ", a la entidad bancaria " + wNomBanco + " y cuenta " + wAhCte_html + " numero: " + wNroCta + " por valor de " + String.Format("{0:C}", ValorPago) + " de las siguientes obligaciones: <br /> <br /> </P>";

            CodHTML = CodHTML + "<table>";

            CodHTML = CodHTML + "<tr style='border: 1px solid #000000'>";

            CodHTML = CodHTML + "<td style='border-style: solid; border-width: 1px; color: #FFFFFF; font-family: verdana; font-size: small; background-color: #00869E;'>Obligacion </td>";
            CodHTML = CodHTML + "<td style='border-style: solid; border-width: 1px; color: #FFFFFF; font-family: verdana; font-size: small; background-color: #00869E;'>Valor</td>";
            CodHTML = CodHTML + "<td style='border-style: solid; border-width: 1px; color: #FFFFFF; font-family: verdana; font-size: small; background-color: #00869E;'>Tasa Ref</td>";
            CodHTML = CodHTML + "</tr>";

            foreach (DataRow reg in wrow)
            {
                CodHTML = CodHTML + "<tr>";
                CodHTML = CodHTML + "<td style='border-style: solid; border-width: 1px; font-family: verdana; font-size: small; background-color: #FFFFFF;'>" + reg["FACTURA"].ToString().Trim() + "</td>";
                CodHTML = CodHTML + "<td style='border-style: solid; border-width: 1px; font-family: verdana; font-size: small; background-color: #FFFFFF;'>" + String.Format("{0:C}", reg["VALOR"]) + "</td>";
                CodHTML = CodHTML + "<td style='border-style: solid; border-width: 1px; font-family: verdana; font-size: small; background-color: #FFFFFF;'>" + String.Format("{0:C}", reg["RENTABILID"]) + "</td>";
                CodHTML = CodHTML + "</tr>";
            }

            CodHTML = CodHTML + "</table>";
            CodHTML = CodHTML + " <br /> <br />";

            CodHTML = CodHTML + "Cualquier inquietud no dude en consultarnos. <br /> </p>";

            CodHTML = CodHTML + "Gracias por confiar en nuetros servicios. <br /> <br /> </P>";


            CodHTML = CodHTML + "<div> ";

            CodHTML = CodHTML + "<p class='MsoNormal'><span style='color:#1F497D'><o:p>&nbsp;</o:p></span></p>";

            CodHTML = CodHTML + "<p class='MsoNormal' style='line - height:12.0pt; text - autospace:none'><b><i><span lang='EN - US' style='color: black'>Best regards/ Cordialmente;";

            CodHTML = CodHTML + "<o:p></o:p></span></i></b></p>";

            CodHTML = CodHTML + "<p class='MsoNormal' style='line - height:12.0pt; background: white'><span lang='EN-US' style='color: black'>__________________________<o:p></o:p></span></p>";

            CodHTML = CodHTML + "<p class='MsoNormal><b><span lang='EN - US' style='color:#1F497D'>DEPARTAMENTO DE TESORERIA.<o:p></o:p></span></b></p>";

            CodHTML = CodHTML + "<p class='MsoNormal'><span style='color:#1F497D'>Cra 7 No. 80 -49 OFC 902<o:p></o:p></span></p>";

            CodHTML = CodHTML + "<p class='MsoNormal'><span style='color:#1F497D'>Bogota, Colombia<o:p></o:p></span></p>";

            CodHTML = CodHTML + "<p class='MsoNormal'><span style='color:#1F497D'>PH: &#43; 571 - 6050700 EXT 314 - 318<o:p></o:p></span></p>";

            CodHTML = CodHTML + "<p class='MsoNormal'><span style='color:#1F497D'><a href='mailto:lgarcia@famcargo.com'>lgarcia@famcargo.com</a><o:p></o:p></span></p>";

            CodHTML = CodHTML + "<p class='MsoNormal'><span style='color:#1F497D'><a href='http://www.overseas.com.co/'>www.agpagencia.com</a><o:p></o:p></span></p>";

            CodHTML = CodHTML + "<p class='MsoNormal'><span style='color:#1F497D'><img border='0' width='273' height='179' id='_x0000_i1032' src='cid:image005.png@01D07CDF.E26E6020' alt=''><o:p></o:p></span></p>";

            CodHTML = CodHTML + "<p class='MsoNormal'><span style='color:#1F497D'><o:p>&nbsp;</o:p></span></p>";

            CodHTML = CodHTML + "</div";


            CodHTML = CodHTML + "</body> </html>";
            return CodHTML;
        }

        protected void cboBanco_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DtPagosdet.Clear();
            RdDetalle.DataSource = null;
            string lafecha = RdFechaProceso.SelectedDate.Value.Year.ToString() + "/" + RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + RdFechaProceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

            if (RbOption.Items[1].Selected == true)     //  Obligaciones por vencer
            {
                string sqlSelectCommand = "exec Sp_PagosObligaciones_Nomina '" + cboBanco.SelectedValue.Trim() + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                adapter.Fill(DtPagosdet);
            }
            if (RbOption.Items[0].Selected == true)     //  Obligaciones por vencer
            {
                string sqlSelectCommand = "exec Sp_RepProgPagos '" + cboBanco.SelectedValue.Trim() + "','','" + lafecha + "','" + empresa + "',0";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                adapter.Fill(DtPagosdet);

            }
            if (RbOption.Items[2].Selected == true)     //  Obligaciones por vencer
            {
                string sqlSelectCommand = "exec Sp_RepProgPagos '" + cboBanco.SelectedValue.Trim() + "','','" + lafecha + "','" + empresa + "',1";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                adapter.Fill(DtPagosdet);

            }
            //int altura = DtPagosdet.Rows.Count * 28;
            //RdDetalle.Height = Unit.Pixel(altura);
            if (DtPagosdet.Rows.Count > 0)
            {
                var TotalPES = DtPagosdet.Compute("SUM(VALOR)", "");
                var TipoDato = TotalPES.GetType();

                if (Convert.ToString(TipoDato) != "System.Decimal")
                {
                    TotalPES = 0;
                }
                TotalPagar.Value = Convert.ToDouble(TotalPES);
                TotalPagar.DataBind();
            }
            
            RdDetalle.DataSource = DtPagosdet;
            RdDetalle.DataBind();

            Session["DtPagosdet"] = DtPagosdet;

            RdDetalle.Rebind();
        }

        void Genera_DctoNomina()
        {

            SqlDataAdapter adapter = new SqlDataAdapter();

            string NomCab = "MOVG" + RdFechaProceso.SelectedDate.Value.Year.ToString();
            string NomDet = "MOVD" + RdFechaProceso.SelectedDate.Value.Year.ToString();

            string sqlSelectCommand1 = "SELECT * FROM " + NomCab + " WHERE 1=2 ";

            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.SelectCommand.Connection.Open();
            DataTable DTMovgen = new DataTable();
            adapter.Fill(DTMovgen);

            sqlSelectCommand1 = "SELECT * FROM " + NomDet + " WHERE 1=2 ";

            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.SelectCommand.Connection.Open();
            DataTable DTMovd = new DataTable();
            adapter.Fill(DTMovd);

            sqlSelectCommand1 = "SELECT CONVERT(INT,DOC_NUMDOC) AS NUMERO  FROM DOCUMENT WHERE DOCUMENTO = 'G1'";
            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.SelectCommand.Connection.Open();
            int ConsecG1 = Convert.ToInt32(adapter.SelectCommand.ExecuteScalar());
            string Numdoc = Convert.ToString(ConsecG1);

            DataSet DS = new DataSet();
            string wnit = "";
            //DataRow rg = DtPagosdet.Rows[0];

            //DS = GenDAO.ConsultQuery("SELECT nit FROM EMPRESA WHERE NOMBRE = '" + empresa + "'", "ULS");
            //if (DS.Tables[0].Rows.Count > 0)
            //{
            //    wnit = DS.Tables[0].Rows[0]["nit"].ToString().Trim();
            //}
            //else
            //{
            //    wnit = "";
            //}

            decimal totpago = Convert.ToDecimal(TotalPagar.Value);

            DataRow rMg = DTMovgen.NewRow();
            rMg["DOCUMENTO"] = "G1";
            rMg["NUMERO_CPB"] = Convert.ToString(ConsecG1);
            rMg["MGE_CONCPB"] = "CRUCE OBLIGACION NOMINA";
            rMg["APLICA_CRE"] = 2;
            rMg["FECHA_CREA"] = RdFechaProceso.SelectedDate.Value;
            rMg["OPER_CREA"] = "ULSWB";
            rMg["FECHA_UACT"] = RdFechaProceso.SelectedDate.Value;
            rMg["OPER_UACT"] = "ULSWB";
            rMg["MGE_LOTE"] = 0;
            rMg["FRAUDE"] = "";
            rMg["CHEQUE"] = "";
            rMg["MES"] = RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
            rMg["TERCERO"] = "";
            rMg["BCO_CODIGO"] = cboBanco.SelectedValue.Trim();
            rMg["ANULADO"] = 0;
            rMg["LINEA"] = "";
            rMg["DCTO_REF"] = "";
            rMg["BLOQUEAR"] = 0;
            rMg["YEAR"] = DateTime.Now.Date.Year.ToString();

            DTMovgen.Rows.Add(rMg);  //  agrega el registro

            int nitem = 1;
            DataRow rMd;

            foreach (DataRow drp in DtPagosdet.Rows)
            {
                
                rMd = DTMovd.NewRow();

                rMd["DOCUMENTO"] = "G1";
                rMd["NUMERO_CPB"] = Convert.ToString(ConsecG1);
                rMd["MDE_FEHCPB"] = RdFechaProceso.SelectedDate.Value;
                rMd["CEN_UTILID"] = drp["LNA"];
                rMd["SUB_UTILID"] = "";
                rMd["CEN_COSTO"] = "01";
                rMd["SUB_COSTO"] = "000";
                rMd["TERCERO"] = drp["TERCERO"];
                rMd["COD_CUENTA"] = drp["CTAXPAG"];
                rMd["MDE_BASE"] = 0;
                rMd["MDE_CONCEP"] = "CANCELA OBLIG.NOMINA " + Convert.ToString(drp["FACTURA"]).Trim();
                rMd["IND_AJUSTE"] = "";
                rMd["IND_MAYOR"] = "";
                rMd["NUM_ITEM"] = nitem;
                rMd["MDE_TMVTO"] = "D";
                rMd["MDE_VALOR"] = drp["VALOR"];
                rMd["MDE_DOCRE1"] = Convert.ToString(drp["FACTURA"]).Trim();
                rMd["MDE_DOCRE2"] = "";
                rMd["COD_FLUJO"] = "";
                rMd["FACTVEND"] = "";
                rMd["MES"] = RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                rMd["DESCRIPTOR"] = "";
                rMd["ANULADO"] = 0;
                rMd["LNA"] = drp["LNA"];
                rMd["RCL"] = "";
                rMd["TERCERO2"] = "";
                rMd["CIT"] = "";
                rMd["MDE_VAL_MD"] = 0;
                rMd["MONEDA"] = "TRM";
                rMd["TASA"] = 0;
                rMd["TDC"] = "";
                rMd["BL"] = "";
                rMd["CNTR"] = "";
                rMd["CATCXC"] = "";
                rMd["GRPCXC"] = "";
                rMd["EXP_IMP"] = "";
                rMd["CIUDAD"] = Convert.ToString(drp["CIUDAD"]).Trim();
                rMd["CREA_OBL"] = "N";
                rMd["FILE_NUM"] = "";
                rMd["COD_PRE"] = "";
                rMd["BLOQUEAR"] = 0;
                rMd["YEAR"] = DateTime.Now.Date.Year.ToString();

                DTMovd.Rows.Add(rMd);  //  agrega el registro

                nitem++;

                //****   Registro del Banco  ***************

                rMd = DTMovd.NewRow();
                rMd["DOCUMENTO"] = "G1";
                rMd["NUMERO_CPB"] = Convert.ToString(ConsecG1);
                rMd["MDE_FEHCPB"] = RdFechaProceso.SelectedDate.Value;
                rMd["CEN_UTILID"] = drp["LNA"];
                rMd["SUB_UTILID"] = "";
                rMd["CEN_COSTO"] = "01";
                rMd["SUB_COSTO"] = "000";
                rMd["TERCERO"] = drp["TERCERO"];
                rMd["COD_CUENTA"] = drp["CTACONBCO"];
                rMd["MDE_BASE"] = 0;
                rMd["MDE_CONCEP"] = "PAGO CXP NOMINA ";
                rMd["IND_AJUSTE"] = "";
                rMd["IND_MAYOR"] = "";
                rMd["NUM_ITEM"] = nitem;
                rMd["MDE_TMVTO"] = "C";
                rMd["MDE_VALOR"] = drp["VALOR"];
                rMd["MDE_DOCRE1"] = Convert.ToString(drp["FACTURA"]).Trim();
                rMd["MDE_DOCRE2"] = "";
                rMd["COD_FLUJO"] = "";
                rMd["FACTVEND"] = "";
                rMd["MES"] = RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                rMd["DESCRIPTOR"] = "";
                rMd["ANULADO"] = 0;
                rMd["LNA"] = drp["LNA"];
                rMd["RCL"] = "";
                rMd["TERCERO2"] = "";
                rMd["CIT"] = "";
                rMd["MDE_VAL_MD"] = 0;
                rMd["MONEDA"] = "TRM";
                rMd["TASA"] = 0;
                rMd["TDC"] = "";
                rMd["BL"] = "";
                rMd["CNTR"] = "";
                rMd["CATCXC"] = "";
                rMd["GRPCXC"] = "";
                rMd["EXP_IMP"] = "";
                rMd["CIUDAD"] = "BOG";
                rMd["CREA_OBL"] = "N";
                rMd["FILE_NUM"] = "";
                rMd["COD_PRE"] = "";
                rMd["BLOQUEAR"] = 0;
                rMd["YEAR"] = DateTime.Now.Date.Year.ToString();

                DTMovd.Rows.Add(rMd);  //  agrega el registro

                nitem++;

            }


           


            if (DTMovd.Rows.Count > 0)      // VERIFICA SI HAY REGISTROS DEL AT
            {

                int cont = 1;
                var TotCrd = DTMovd.Compute("SUM(MDE_VALOR)", "mde_tmvto = 'C'");
                var TotDeb = DTMovd.Compute("SUM(MDE_VALOR)", "mde_tmvto = 'D'");
                decimal TotCredito = Convert.ToDecimal(TotCrd);
                decimal TotDebito = Convert.ToDecimal(TotDeb);

                if (TotCredito == TotDebito)
                {
                    string sqlUpdateCommandDET = "";
                    string CadValores = "";

                    foreach (DataRow RgP in DTMovd.Rows)
                    {

                        sqlUpdateCommandDET = sqlUpdateCommandDET + "INSERT INTO " + NomDet + "(DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO,SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE," +
                        "IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR,ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,EXP_IMP," +
                        "CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR) VALUES";

                        CadValores = "";
                        //if (CadValores.Length > 0)
                        //{
                        //    CadValores = CadValores + ",";
                        //}

                        string wfecha = RdFechaProceso.SelectedDate.Value.Year.ToString() + RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + RdFechaProceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

                        CadValores = CadValores + "('" + RgP["DOCUMENTO"].ToString().Trim() + "','" + RgP["NUMERO_CPB"].ToString().Trim() + "','" + wfecha + "','" + RgP["CEN_UTILID"].ToString().Trim() + "','" +
                        RgP["SUB_UTILID"].ToString().Trim() + "','" + RgP["CEN_COSTO"].ToString().Trim() + "','" + RgP["SUB_COSTO"].ToString().Trim() + "','" + RgP["TERCERO"].ToString().Trim() + "','" +
                        RgP["COD_CUENTA"].ToString().Trim() + "'," + RgP["MDE_BASE"].ToString().Trim() + ",'" + RgP["MDE_CONCEP"].ToString().Trim() + "','" + RgP["IND_AJUSTE"].ToString().Trim() + "','" +
                        RgP["IND_MAYOR"].ToString().Trim() + "'," + RgP["NUM_ITEM"].ToString().Trim() + ",'" + RgP["MDE_TMVTO"].ToString().Trim() + "'," + RgP["MDE_VALOR"].ToString().Trim() + ",'" +
                        RgP["MDE_DOCRE1"].ToString().Trim() + "','" + RgP["MDE_DOCRE2"].ToString().Trim() + "','" + RgP["COD_FLUJO"].ToString().Trim() + "','" + RgP["FACTVEND"].ToString().Trim() + "','" +
                        RgP["MES"].ToString().Trim() + "','" + RgP["DESCRIPTOR"].ToString().Trim() + "',0,'" + RgP["LNA"].ToString().Trim() + "','" + RgP["RCL"].ToString().Trim() + "','" +
                        RgP["TERCERO2"].ToString().Trim() + "','" + RgP["CIT"].ToString().Trim() + "'," + RgP["MDE_VAL_MD"].ToString().Trim() + ",'" + RgP["MONEDA"].ToString().Trim() + "'," +
                        RgP["TASA"].ToString().Trim() + ",'" + RgP["TDC"].ToString().Trim() + "','" + RgP["BL"].ToString().Trim() + "','" + RgP["CNTR"].ToString().Trim() + "','" + RgP["CATCXC"].ToString().Trim() + "','" +
                        RgP["GRPCXC"].ToString().Trim() + "','" + RgP["EXP_IMP"].ToString().Trim() + "','" + RgP["CIUDAD"].ToString().Trim() + "','" + RgP["CREA_OBL"].ToString().Trim() + "','" +
                        RgP["FILE_NUM"].ToString().Trim() + "','" + RgP["COD_PRE"].ToString().Trim() + "'," + RgP["BLOQUEAR"].ToString().Trim() + ",'" + RgP["YEAR"].ToString().Trim() + "') ";

                        cont++;

                        sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;
                    }


                    sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + (Convert.ToInt32(Numdoc) + 1).ToString() + "' WHERE DOCUMENTO = 'G1'";


                    SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    connection.Open();


                    using (SqlTransaction tr = connection.BeginTransaction())
                    {

                        try
                        {
                            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                            {
                                bulkCopy.DestinationTableName = NomCab;
                                bulkCopy.WriteToServer(DTMovgen);

                                string sqlUpdateCommand = sqlUpdateCommandDET;
                                SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                                Sqlcommand.Transaction = tr;
                                Sqlcommand.ExecuteNonQuery();

                                string sqlUpdateCommand1 = "UPDATE PROG_PAG SET GIRADO = 'S',NUME_CPB='" + Numdoc.ToString() + "' WHERE BANCO_GI = '" + cboBanco.SelectedValue.Trim() + "' AND GIRADO = ''";
                                SqlCommand Sqlcommand1 = new SqlCommand(sqlUpdateCommand1, connection);
                                Sqlcommand1.Transaction = tr;
                                Sqlcommand1.ExecuteNonQuery();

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

                    string mensaje = "Pago obligaciones de nomina contabilizados correctamente !!! " + " -- G1 " + Numdoc;

                    RadNotificationMensajesgrd.Show(mensaje);

                    //EnviaCorreo();

                    Session["DtPagosdet"] = null;
                    RdDetalle.DataSource = null;
                    RdDetalle.DataBind();

                    string lafecha = RdFechaProceso.SelectedDate.Value.Year.ToString() + "/" + RdFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + RdFechaProceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
                    var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                    reportSource.IdentifierType = IdentifierType.TypeReportSource;
                    reportSource.Identifier = "ReportesCargo.ModContab.Rep_DctoContable" + ", ReportesCargo";
                    reportSource.Parameters.Add("Dcto", "G1");
                    reportSource.Parameters.Add("Numero", Numdoc);
                    reportSource.Parameters.Add("Fecha", lafecha);
                    reportSource.Parameters.Add("empresa", empresa);

                    ReportViewer1.ReportSource = reportSource;
                    ReportViewer1.DataBind();
                    ReportViewer1.Visible = true;
                }
                else
                {
                    string mensaje = "Documento Descuadrado...";

                    RadNotificationMensajesgrd.Show(mensaje);
                }

            }
        }
    }

}