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
using Telerik.ReportViewer.Html5.WebForms;
using ReportesCargo.ModContab;
using System.Web.UI.HtmlControls;
using ClosedXML.Excel;
using ReportesCargo.ModBanco;

namespace GrupoCargo.ModBancos
{
    public partial class frmProgramarPagos : System.Web.UI.Page
    {
        DataTable DtPagosdet = new DataTable();
        string empresa = "";
        GeneralDAO GenDAO = new GeneralDAO();
        
        string ruta = "";
        string rutaAGuardar = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            ruta = System.Configuration.ConfigurationManager.AppSettings["RutaArchivosExcel"];
            rutaAGuardar = System.Configuration.ConfigurationManager.AppSettings["RutaArchivoTransmision"];

            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            if (IsPostBack == false)
            {
                DtPagosdet.Clear();
                RdDetalle.DataSource = null;
                Rdfechaproceso.SelectedDate = DateTime.Now;
              
                //RadButton1.Attributes.Add("onclick", "return confirmar();");
                //RadButton1.Attributes.Add("onclick", "javascript :if(confirmar()== false) return false;");
            }
            else
            {
                if (Session["DtPagosdet"] != null)
                {
                    DtPagosdet = (DataTable)Session["DtPagosdet"];
                }
            }

            CargarPropiedades();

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

            //UcGeneralControl.Cargarlista("MCB_VALOR", "CONVERT(varchar(12), MCB_VALOR) + ' - ' + CONVERT(CHAR(12), MCB_FECHA) as info", "MON_CAMB", cboTASA, " MONEDA = 'TRM' ORDER BY MCB_FECHA DESC", true);
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void RdDetalle_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (DtPagosdet.Rows.Count > 0)
            {
                RdDetalle.DataSource = DtPagosdet;
                //object sumatoria = 0;
                //sumatoria = DtPagosdet.Compute("sum(valor)", "SEL=1");
                //if (sumatoria == null)
                //    sumatoria = 0;
                //else
                //    TotalPagar.Value = Convert.ToDouble(sumatoria);
            }
        }

        //protected void RdDetalle_UpdateCommand(object sender, GridCommandEventArgs e)
        //{
        //    if (Session["DtPagosdet"] != null)
        //    {
        //        DtPagosdet = (DataTable)Session["DtPagosdet"];
        //    }

        //    GridEditableItem editItem = e.Item as GridEditableItem;

        //    Hashtable newValues = new Hashtable();
        //    Hashtable oldValues = new Hashtable();

        //    e.Item.OwnerTableView.ExtractValuesFromItem(newValues, editItem);

        //    string CTasa = newValues["TASA"].ToString();
        //    decimal VTasa = Convert.ToDecimal(CTasa);
        //    string VFactura = newValues["FACTURA"].ToString().Trim();
        //    Decimal VDolares = Convert.ToDecimal(newValues["DOLARES"].ToString());

        //    if (VTasa != 0 && VDolares > 0)

        //    {
        //        DataRow[] rgU;

        //        rgU = DtPagosdet.Select("FACTURA = '" + VFactura + "'", "");

        //        if (rgU.Length > 0)
        //        {
        //            rgU[0]["PESOS"] = Math.Round(VDolares * VTasa, 0);
        //            rgU[0]["TASA"] = VTasa;
        //            newValues["PESOS"] = Math.Round(VDolares * VTasa, 0);
        //        }

        //        //Session["DtPagosdet"] = DtPagosdet;
        //    }

        //}

        protected void RadButton1_Click(object sender, EventArgs e)         //  BOTON GRABAR
        {
            if (Session["DtPagosdet"] != null)
            {
                DtPagosdet = (DataTable)Session["DtPagosdet"];
            }

            int NroItem = 1;
            string WCBanco = cboBanco.SelectedValue.Trim();
            string WCLinea = cboLinea.SelectedValue.Trim();
            string NomCab = "MOVG" + Rdfechaproceso.SelectedDate.Value.Year.ToString().Trim();
            string NomDet = "MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString().Trim();

            Label6.Text = "";

            //**************************
            foreach (GridDataItem item in RdDetalle.Items)
            {
                string WFact = Convert.ToString(item["FACTURA"].Text).Trim();
                string tercero = Convert.ToString(item["TERCERO"].Text).Trim();
                string wCTAXPAG = Convert.ToString(item["CTAXPAG"].Text).Trim();

                DataRow[] rgU;
                rgU = DtPagosdet.Select("FACTURA = '" + WFact + "' AND TERCERO = '" + tercero + "' AND CTAXPAG='" + wCTAXPAG + "'", "");

                RadCheckBox box = (RadCheckBox)item.FindControl("Sel");
                if (box.Checked == true)
                {
                    RadNumericTextBox Valtasa = (RadNumericTextBox)item.FindControl("Tasa");
                    RadNumericTextBox Valpesos = (RadNumericTextBox)item.FindControl("ValorPesos");
                    if (rgU.Length > 0)
                    {
                        rgU[0]["PESOS"] = Valpesos.Value;
                        rgU[0]["TASA"] = Valtasa.Value;
                        rgU[0]["SEL"] = 1;
                    }
                }
                else
                {
                    rgU[0]["PESOS"] = 0;
                    rgU[0]["TASA"] = 0;
                    rgU[0]["SEL"] = 0;
                }
            }

            var TotalPES = DtPagosdet.Compute("SUM(VALOR)", "SEL =1 AND TASA = 0");      // SINO HAY SELECCIONADOS NO GRABA NADA
            var TotalUSD = DtPagosdet.Compute("SUM(PESOS)", "SEL =1 AND TASA > 0");
            var WTotalUSD = DtPagosdet.Compute("SUM(DOLARES)", "SEL =1");
            var TipoDato = TotalPES.GetType();

            if (Convert.ToString(TipoDato) != "System.Decimal")
            {
                TotalPES = 0;
            }

            TipoDato = TotalUSD.GetType();

            if (Convert.ToString(TipoDato) != "System.Decimal")
            {
                TotalUSD = 0;
            }

            TipoDato = WTotalUSD.GetType();

            if (Convert.ToString(TipoDato) != "System.Decimal")
            {
                WTotalUSD = 0;
            }
            TotalPagar.Value = Convert.ToDouble(TotalPES) + Convert.ToDouble(TotalUSD);
            RTotalUSD.Value = Convert.ToDouble(WTotalUSD);

            //**************************
            //string sqlSelectCommand = "SELECT CODIGO,PESTRUC,TAB_ENCAB FROM ENCA_GRILLA WHERE CODIGO = '025' ";

            ////SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
            //SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings["ULSConnection"].ConnectionString);
            //DataTable DTNomtabla = new DataTable();
            //adapter.Fill(DTNomtabla);
            //if (DTNomtabla.Rows.Count > 0)
            //{
            //    DataRow WrgTabGraba = DTNomtabla.Rows[0];
            //    NomCab = Convert.ToString(WrgTabGraba["TAB_ENCAB"]).Trim();
            //    NomDet = Convert.ToString(WrgTabGraba["PESTRUC"]).Trim();
            //}

            //sqlSelectCommand = "DELETE FROM PROG_PAG WHERE BANCO_GI = '" + WCBanco + "' AND LNA = '" + WCLinea + "' AND GIRADO <> 'S'";
            string sqlSelectCommand = "DELETE FROM PROG_PAG WHERE BANCO_GI = '" + WCBanco + "' AND GIRADO <> 'S'";
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString))
            {
                SqlCommand Sqlcommand = new SqlCommand(sqlSelectCommand, connection);

                Sqlcommand.Connection.Open();
                Sqlcommand.ExecuteNonQuery();
                Sqlcommand.Connection.Close();
            }

            string sqlSelectCommand1 = "SELECT * FROM PROG_PAG WHERE 1=2 ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
            adapter.SelectCommand.Connection.Open();
            DataTable DTProgPag = new DataTable();
            adapter.Fill(DTProgPag);

            decimal Wdolares = 0;

            DataRow[] drSel = DtPagosdet.Select("SEL = 1 ", "TERCERO");      // SINO HAY SELECCIONADOS NO GRABA NADA
            

            if (drSel.Length > 0)
            {
                foreach (DataRow item in drSel)
                {

                    DataRow rgP = DTProgPag.NewRow();

                    rgP["TIPO"] = "2";
                    rgP["MODELO"] = Convert.ToString(item["MODELO"]).Trim();
                    rgP["TERCERO"] = Convert.ToString(item["TERCERO"]).Trim();
                    rgP["FACTURA"] = Convert.ToString(item["FACTURA"]).Trim();
                    rgP["FECHA_CPB"] = DateTime.Now.Date;

                    if (Convert.ToDecimal(item["PESOS"]) > 0)
                    {
                        rgP["VALOR"] = Convert.ToDecimal(item["PESOS"]);
                    }
                    else
                    {
                        rgP["VALOR"] = Convert.ToDecimal(item["VALOR"]);
                    }

                    if (Convert.ToDecimal(item["PESOS"]) > 0)
                    {
                        rgP["VAL_RETE"] = Convert.ToDecimal(item["PESOS"]);
                    }
                    else
                    {
                        rgP["VAL_RETE"] = Convert.ToDecimal(0);
                    }
                    if (Convert.ToDecimal(item["DOLARES"]) > 0)
                    {
                        rgP["VAL_DESC"] = Convert.ToDecimal(item["DOLARES"]);
                    }
                    else
                    {
                        rgP["VAL_DESC"] = Convert.ToDecimal(0);
                    }
                    rgP["VAL_IVA"] = Convert.ToDecimal(0);
                    rgP["NUME_CPB"] = "";
                    rgP["BANCO_GI"] = WCBanco.Trim();
                    rgP["NUM_CHEQ"] = "";
                    if (Convert.ToDecimal(item["TASA"]) > 0)
                    {
                        rgP["RENTABILID"] = Convert.ToDecimal(item["TASA"]);
                    }
                    else
                    {
                        rgP["RENTABILID"] = Convert.ToDecimal(0);
                    }

                    rgP["GIRADO"] = "";
                    rgP["OPER_GEN"] = "";
                    rgP["FECH_GEN"] = DateTime.Now.Date;
                    rgP["HORA_GEN"] = DateTime.Now.Date.TimeOfDay.Hours.ToString().Trim() + ":" + DateTime.Now.Date.TimeOfDay.Minutes.ToString().Trim();
                    rgP["GIRO"] = "S";
                    rgP["BENEFICIA"] = Convert.ToString(item["BENEFICIA"]).Trim();
                    rgP["CEN_UTILID"] = Convert.ToString(item["LNA"]).Trim();
                    rgP["SUB_UTILID"] = "";
                    rgP["CEN_COSTO"] = "01";
                    rgP["SUB_COSTO"] = "";
                    rgP["FECHA_GI"] = DateTime.Now.Date;
                    rgP["CIUDAD"] = Convert.ToString(item["CIUDAD"]).Trim();
                    rgP["CTAXPAG"] = Convert.ToString(item["CTAXPAG"]).Trim();
                    rgP["NUM_ITEM"] = NroItem;
                    rgP["FECHA_VEN"] = DateTime.Now.Date;
                    rgP["DIAS_VEN"] = Convert.ToInt32(0);
                    rgP["LNA"] = Convert.ToString(item["LNA"]).Trim();
                    rgP["CIT"] = " ";
                    rgP["BLOQUEAR"] = Convert.ToInt32(0);

                    DTProgPag.Rows.Add(rgP);

                    NroItem++;

                }
            }

            string lafecha = Rdfechaproceso.SelectedDate.Value.Year.ToString() + "/" + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
            {
                connection.Open();
                SqlBulkCopy sbc = new SqlBulkCopy(connection);
                sbc.DestinationTableName = "PROG_PAG";
                sbc.WriteToServer(DTProgPag);
                sbc.Close();
                connection.Close();

                drSel = DtPagosdet.Select("SEL = 1 ", "TERCERO");      // SINO HAY SELECCIONADOS NO GRABA NADA
                Wdolares = Convert.ToDecimal(DtPagosdet.Compute("SUM(DOLARES)", "SEL = 1 "));
                if (drSel.Length > 0)
                {
                    if (Wdolares > 0)
                        {
                        //if (ChkPagoD.Checked.Equals(true))
                        //{

                            sqlSelectCommand1 = "SELECT * FROM " + NomCab + " WHERE 1=2 ";

                            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                            adapter.SelectCommand.Connection.Open();
                            DataTable DTMovgen = new DataTable();
                            adapter.Fill(DTMovgen);

                            sqlSelectCommand1 = "SELECT * FROM " + NomDet + " WHERE 1=2 ";

                            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                            adapter.SelectCommand.Connection.Open();
                            DataTable DTMovd = new DataTable();
                            adapter.Fill(DTMovd);

                            sqlSelectCommand1 = "SELECT CONVERT(INT,DOC_NUMDOC) AS NUMERO  FROM DOCUMENT WHERE DOCUMENTO = 'AT'";

                            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                            adapter.SelectCommand.Connection.Open();
                            string Numdoc = Convert.ToString(adapter.SelectCommand.ExecuteScalar());
                            DataTable DTDocum = new DataTable();
                            adapter.Fill(DTDocum);

                            DataRow rdc = DTDocum.NewRow();

                            DataRow rMg = DTMovgen.NewRow();

                            rMg["DOCUMENTO"] = "AT";
                            rMg["NUMERO_CPB"] = Numdoc;
                            rMg["MGE_CONCPB"] = "AJUSTE TRASNFERENCIA USD";
                            rMg["APLICA_CRE"] = 2;
                            rMg["FECHA_CREA"] = Rdfechaproceso.SelectedDate.Value.Date;
                            rMg["OPER_CREA"] = "ULSWB";
                            rMg["FECHA_UACT"] = Rdfechaproceso.SelectedDate.Value.Date;
                            rMg["OPER_UACT"] = "ULSWB";
                            rMg["MGE_LOTE"] = 0;
                            rMg["FRAUDE"] = "";
                            rMg["CHEQUE"] = "";
                            rMg["MES"] = Rdfechaproceso.SelectedDate.Value.Date.Month.ToString().PadLeft(2, '0');
                            rMg["TERCERO"] = "";
                            rMg["BCO_CODIGO"] = WCBanco;
                            rMg["ANULADO"] = 0;
                            rMg["LINEA"] = WCLinea;
                            rMg["DCTO_REF"] = "";
                            rMg["BLOQUEAR"] = 0;
                            rMg["YEAR"] = Rdfechaproceso.SelectedDate.Value.Date.Year.ToString();

                            DTMovgen.Rows.Add(rMg);  //  agrega el registro

                            //**************** AQUI VALIDAMOS LA DIFERENCIA PARA REPARTIRLA EN LOS FILES

                            int nitem = 1;
                        foreach (DataRow drp in drSel)
                        {
                            decimal diferencia = 0;

                            DataSet DSObls = new DataSet();

                            //if (Convert.ToInt32(drp["NUM"]) > 1)
                            //{
                            DSObls = GenDAO.ConsultQuery("EXEC Sp_Devuelve_OblXlinea '" + Convert.ToString(drp["FACTURA"]).Trim() + "','" + drp["TERCERO"].ToString().Trim() + "','" + drp["CTAXPAG"].ToString().Trim() + "'", empresa);
                            //}

                            if (Convert.ToDecimal(drp["TASA"]) > 0 && Convert.ToDecimal(drp["DOLARES"]) > 0)
                            {

                                decimal valorXfile = 0;
                                int cuenta = 1;
                                int cuantos = DSObls.Tables[0].Rows.Count;

                                diferencia = Convert.ToDecimal(drp["PESOS"]) - Convert.ToDecimal(drp["VALOR"]);
                                decimal Valordiferencia = Math.Abs(diferencia);

                                if (DSObls.Tables[0].Rows.Count > 1)          // Validar si la obligacion tiene diferente cuenta o linea
                                {
                                    //*******************

                                    foreach (DataRow rgObl in DSObls.Tables[0].Rows)
                                    {

                                        if (Valordiferencia > 0)
                                        {
                                            DataSet DS = new DataSet();
                                            DS = GenDAO.ConsultQuery("EXEC Devuelve_TotalFile '" + drp["TERCERO"].ToString().Trim() + "','" + Convert.ToString(drp["FACTURA"]).Trim() + "','" + rgObl["LNA"].ToString().Trim() + "'", empresa);
                                            int numhijos = 1;
                                            foreach (DataRow drFiles in DS.Tables[0].Rows)
                                            {
                                                //diferencia = Convert.ToDecimal(drp["PESOS"]) - Convert.ToDecimal(drp["VALOR"]);
                                                decimal wusd = 0;
                                                decimal valCausa = 0;
                                                if (Convert.ToDecimal(drFiles["TASA"]) > 0 && Convert.ToDecimal(drFiles["DOLARES"]) > 0)
                                                {
                                                    wusd = Math.Round(Convert.ToDecimal(rgObl["SALDO"]) / Convert.ToDecimal(drFiles["TASA"]), 2);
                                                    valorXfile = Math.Round(Convert.ToDecimal(drp["TASA"]) * wusd) - Convert.ToDecimal(rgObl["SALDO"]);
                                                    valCausa = Math.Round(Convert.ToDecimal(drp["TASA"]) * Convert.ToDecimal(drFiles["DOLARES"]), 0) - Convert.ToDecimal(drFiles["PESOS"]);
                                                    if(valorXfile >=valCausa)
                                                    {
                                                        valorXfile = valCausa;
                                                    }
                                                }
                                                else
                                                {
                                                    valorXfile = Math.Round(Convert.ToDecimal(drp["TASA"]) * Convert.ToDecimal(drFiles["DOLARES"]), 0) - Convert.ToDecimal(drFiles["PESOS"]);
                                                }


                                                //if (cuantos == DS.Tables[0].Rows.Count)
                                                //{
                                                //    valorXfile = Valordiferencia;
                                                //}
                                                //else
                                                //{
                                                if (cuantos == cuenta && numhijos == DS.Tables[0].Rows.Count)
                                                {
                                                    if (Math.Abs(valorXfile) != Valordiferencia)
                                                    {
                                                        valorXfile = Valordiferencia;
                                                        Valordiferencia = 0;
                                                    }
                                                }
                                                else
                                                {
                                                    if (Valordiferencia >= Math.Abs(valorXfile))
                                                    {
                                                        Valordiferencia = Valordiferencia - Math.Abs(valorXfile);
                                                    }
                                                    else
                                                    {
                                                        valorXfile = Math.Abs(Valordiferencia);
                                                        Valordiferencia = 0;
                                                    }
                                                }

                                                DataRow rMd = DTMovd.NewRow();
                                                rMd["DOCUMENTO"] = "AT";
                                                rMd["NUMERO_CPB"] = Numdoc;
                                                rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate;
                                                rMd["CEN_UTILID"] = rgObl["LNA"];
                                                rMd["SUB_UTILID"] = "";
                                                rMd["CEN_COSTO"] = drp["CEN_COSTO"];
                                                rMd["SUB_COSTO"] = "";
                                                rMd["TERCERO"] = drp["TERCERO"];
                                                rMd["COD_CUENTA"] = drp["CTAXPAG"];
                                                rMd["MDE_BASE"] = 0;
                                                rMd["MDE_CONCEP"] = "AJUSTE DIFER CAMBIO USD";
                                                rMd["IND_AJUSTE"] = "";
                                                rMd["IND_MAYOR"] = "";
                                                rMd["NUM_ITEM"] = nitem;

                                                if (diferencia >= 0)
                                                {
                                                    rMd["MDE_TMVTO"] = "C";
                                                }
                                                else
                                                {
                                                    rMd["MDE_TMVTO"] = "D";
                                                }

                                                rMd["MDE_VALOR"] = Math.Abs(valorXfile);
                                                rMd["MDE_DOCRE1"] = Convert.ToString(drp["FACTURA"]).Trim();
                                                rMd["MDE_DOCRE2"] = "";
                                                rMd["COD_FLUJO"] = "";
                                                rMd["FACTVEND"] = "";
                                                rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                                rMd["DESCRIPTOR"] = "";
                                                rMd["ANULADO"] = 0;
                                                rMd["LNA"] = rgObl["LNA"];
                                                rMd["RCL"] = "";
                                                rMd["TERCERO2"] = "";
                                                rMd["CIT"] = "";
                                                rMd["MDE_VAL_MD"] = 0;
                                                rMd["MONEDA"] = "TRM";
                                                rMd["TASA"] = Convert.ToDecimal(drp["TASA"]);
                                                rMd["TDC"] = "";
                                                rMd["BL"] = "";
                                                rMd["CNTR"] = "";
                                                rMd["CATCXC"] = "";
                                                rMd["GRPCXC"] = "";
                                                rMd["EXP_IMP"] = "";
                                                rMd["CIUDAD"] = Convert.ToString(drp["CIUDAD"]).Trim();
                                                rMd["CREA_OBL"] = "N";
                                                rMd["FILE_NUM"] = Convert.ToString(drFiles["FILE_NUM"]).Trim();
                                                rMd["COD_PRE"] = "";
                                                rMd["BLOQUEAR"] = 0;
                                                rMd["YEAR"] = Rdfechaproceso.SelectedDate.Value.Year.ToString();

                                                DTMovd.Rows.Add(rMd);  //  agrega el registro

                                                nitem++;

                                                rMd = DTMovd.NewRow();
                                                rMd["DOCUMENTO"] = "AT";
                                                rMd["NUMERO_CPB"] = Numdoc;
                                                rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate;
                                                rMd["CEN_UTILID"] = rgObl["LNA"];
                                                rMd["SUB_UTILID"] = "";
                                                rMd["CEN_COSTO"] = drp["CEN_COSTO"];
                                                rMd["SUB_COSTO"] = "";
                                                rMd["TERCERO"] = drp["TERCERO"];

                                                if (diferencia >= 0)
                                                    rMd["COD_CUENTA"] = "530525";
                                                else
                                                    rMd["COD_CUENTA"] = "421020";

                                                rMd["MDE_BASE"] = 0;
                                                rMd["MDE_CONCEP"] = "AJUSTE DIFER CAMBIO USD";
                                                rMd["IND_AJUSTE"] = "";
                                                rMd["IND_MAYOR"] = "";
                                                rMd["NUM_ITEM"] = nitem;

                                                if (diferencia >= 0)
                                                    rMd["MDE_TMVTO"] = "D";
                                                else
                                                    rMd["MDE_TMVTO"] = "C";

                                                rMd["MDE_VALOR"] = Math.Abs(valorXfile);
                                                rMd["MDE_DOCRE1"] = drp["FACTURA"];
                                                rMd["MDE_DOCRE2"] = "";
                                                rMd["COD_FLUJO"] = "";
                                                rMd["FACTVEND"] = "";
                                                rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                                rMd["DESCRIPTOR"] = "";
                                                rMd["ANULADO"] = 0;
                                                rMd["LNA"] = rgObl["LNA"];
                                                rMd["RCL"] = "";
                                                rMd["TERCERO2"] = "";
                                                rMd["CIT"] = "";
                                                rMd["MDE_VAL_MD"] = 0;
                                                rMd["MONEDA"] = "TRM";
                                                rMd["TASA"] = Convert.ToDecimal(drp["TASA"]);
                                                rMd["TDC"] = "";
                                                rMd["BL"] = "";
                                                rMd["CNTR"] = "";
                                                rMd["CATCXC"] = "";
                                                rMd["GRPCXC"] = "";
                                                rMd["EXP_IMP"] = "";
                                                rMd["CIUDAD"] = Convert.ToString(drp["CIUDAD"]).Trim();
                                                rMd["CREA_OBL"] = "N";
                                                rMd["FILE_NUM"] = Convert.ToString(drFiles["FILE_NUM"]).Trim();
                                                rMd["COD_PRE"] = "";
                                                rMd["BLOQUEAR"] = 0;
                                                rMd["YEAR"] = Rdfechaproceso.SelectedDate.Value.Year.ToString();

                                                DTMovd.Rows.Add(rMd);  //  agrega el registro

                                                nitem++;
                                                numhijos++;
                                                //***********************

                                            }

                                            cuenta++;
                                        }       //  fin si todavia queda valor de diferencia.
                                    }
                                }
                                else
                                {
                                    DataRow rglna = DSObls.Tables[0].Rows[0];
                                    decimal Valordiferencia2 = Math.Abs(diferencia);
                                    if (Valordiferencia2 != 0)
                                    {
                                        DataSet DS = new DataSet();
                                        DS = GenDAO.ConsultQuery("EXEC Devuelve_TotalFile '" + drp["TERCERO"].ToString().Trim() + "','" + Convert.ToString(drp["FACTURA"]).Trim() + "','" + DSObls.Tables[0].Rows[0]["LNA"].ToString().Trim() + "'", empresa);
                                        cuantos = DS.Tables[0].Rows.Count;
                                        if (cuantos == 0 )
                                        {
                                            cuenta++;

                                            DataRow rMd = DTMovd.NewRow();
                                            rMd["DOCUMENTO"] = "AT";
                                            rMd["NUMERO_CPB"] = Numdoc;
                                            rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate;
                                            rMd["CEN_UTILID"] = rglna["LNA"];
                                            rMd["SUB_UTILID"] = "";
                                            rMd["CEN_COSTO"] = drp["CEN_COSTO"];
                                            rMd["SUB_COSTO"] = "";
                                            rMd["TERCERO"] = drp["TERCERO"];
                                            rMd["COD_CUENTA"] = drp["CTAXPAG"];
                                            rMd["MDE_BASE"] = 0;
                                            rMd["MDE_CONCEP"] = "AJUSTE DIFER CAMBIO USD";
                                            rMd["IND_AJUSTE"] = "";
                                            rMd["IND_MAYOR"] = "";
                                            rMd["NUM_ITEM"] = nitem;

                                            if (diferencia >= 0)
                                            {
                                                rMd["MDE_TMVTO"] = "C";
                                            }
                                            else
                                            {
                                                rMd["MDE_TMVTO"] = "D";
                                            }

                                            rMd["MDE_VALOR"] = Valordiferencia2;
                                            rMd["MDE_DOCRE1"] = Convert.ToString(drp["FACTURA"]).Trim();
                                            rMd["MDE_DOCRE2"] = "";
                                            rMd["COD_FLUJO"] = "";
                                            rMd["FACTVEND"] = "";
                                            rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                            rMd["DESCRIPTOR"] = "";
                                            rMd["ANULADO"] = 0;
                                            rMd["LNA"] = rglna["LNA"];
                                            rMd["RCL"] = "";
                                            rMd["TERCERO2"] = "";
                                            rMd["CIT"] = "";
                                            rMd["MDE_VAL_MD"] = 0;
                                            rMd["MONEDA"] = "TRM";
                                            rMd["TASA"] = Convert.ToDecimal(drp["TASA"]);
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
                                            rMd["YEAR"] = Rdfechaproceso.SelectedDate.Value.Year.ToString();

                                            DTMovd.Rows.Add(rMd);  //  agrega el registro

                                            nitem++;

                                            rMd = DTMovd.NewRow();
                                            rMd["DOCUMENTO"] = "AT";
                                            rMd["NUMERO_CPB"] = Numdoc;
                                            rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate;
                                            rMd["CEN_UTILID"] = rglna["LNA"];
                                            rMd["SUB_UTILID"] = "";
                                            rMd["CEN_COSTO"] = drp["CEN_COSTO"];
                                            rMd["SUB_COSTO"] = "";
                                            rMd["TERCERO"] = drp["TERCERO"];

                                            if (diferencia >= 0)
                                                rMd["COD_CUENTA"] = "530525";
                                            else
                                                rMd["COD_CUENTA"] = "421020";

                                            rMd["MDE_BASE"] = 0;
                                            rMd["MDE_CONCEP"] = "AJUSTE DIFER CAMBIO USD";
                                            rMd["IND_AJUSTE"] = "";
                                            rMd["IND_MAYOR"] = "";
                                            rMd["NUM_ITEM"] = nitem;

                                            if (diferencia >= 0)
                                                rMd["MDE_TMVTO"] = "D";
                                            else
                                                rMd["MDE_TMVTO"] = "C";

                                            rMd["MDE_VALOR"] = Valordiferencia2;
                                            rMd["MDE_DOCRE1"] = drp["FACTURA"];
                                            rMd["MDE_DOCRE2"] = "";
                                            rMd["COD_FLUJO"] = "";
                                            rMd["FACTVEND"] = "";
                                            rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                            rMd["DESCRIPTOR"] = "";
                                            rMd["ANULADO"] = 0;
                                            rMd["LNA"] = rglna["LNA"];
                                            rMd["RCL"] = "";
                                            rMd["TERCERO2"] = "";
                                            rMd["CIT"] = "";
                                            rMd["MDE_VAL_MD"] = 0;
                                            rMd["MONEDA"] = "TRM";
                                            rMd["TASA"] = Convert.ToDecimal(drp["TASA"]);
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
                                            rMd["YEAR"] = Rdfechaproceso.SelectedDate.Value.Year.ToString();

                                            DTMovd.Rows.Add(rMd);  //  agrega el registro

                                            nitem++;
                                        }
                                        else
                                        {
                                            foreach (DataRow drFiles in DS.Tables[0].Rows)
                                            {
                                                valorXfile = Math.Round(Convert.ToDecimal(drp["TASA"]) * Convert.ToDecimal(drFiles["DOLARES"]), 0) - Convert.ToDecimal(drFiles["PESOS"]);
                                                if (cuantos == 1)
                                                {
                                                    valorXfile = Valordiferencia2;
                                                }
                                                else
                                                {

                                                    if (cuantos == cuenta)
                                                    {
                                                        if (Math.Abs(valorXfile) != Valordiferencia2)
                                                        {
                                                            valorXfile = Valordiferencia2;
                                                        }
                                                    }

                                                }

                                                if (Valordiferencia2 >= Math.Abs(valorXfile))
                                                {
                                                    Valordiferencia2 = Valordiferencia2 - Math.Abs(valorXfile);
                                                }
                                                else
                                                {
                                                    Valordiferencia2 = Math.Abs(valorXfile);
                                                }

                                                cuenta++;

                                                DataRow rMd = DTMovd.NewRow();
                                                rMd["DOCUMENTO"] = "AT";
                                                rMd["NUMERO_CPB"] = Numdoc;
                                                rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate;
                                                rMd["CEN_UTILID"] = rglna["LNA"];
                                                rMd["SUB_UTILID"] = "";
                                                rMd["CEN_COSTO"] = drp["CEN_COSTO"];
                                                rMd["SUB_COSTO"] = "";
                                                rMd["TERCERO"] = drp["TERCERO"];
                                                rMd["COD_CUENTA"] = drp["CTAXPAG"];
                                                rMd["MDE_BASE"] = 0;
                                                rMd["MDE_CONCEP"] = "AJUSTE DIFER CAMBIO USD";
                                                rMd["IND_AJUSTE"] = "";
                                                rMd["IND_MAYOR"] = "";
                                                rMd["NUM_ITEM"] = nitem;

                                                if (diferencia >= 0)
                                                {
                                                    rMd["MDE_TMVTO"] = "C";
                                                }
                                                else
                                                {
                                                    rMd["MDE_TMVTO"] = "D";
                                                }

                                                rMd["MDE_VALOR"] = Math.Abs(valorXfile);
                                                rMd["MDE_DOCRE1"] = Convert.ToString(drp["FACTURA"]).Trim();
                                                rMd["MDE_DOCRE2"] = "";
                                                rMd["COD_FLUJO"] = "";
                                                rMd["FACTVEND"] = "";
                                                rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                                rMd["DESCRIPTOR"] = "";
                                                rMd["ANULADO"] = 0;
                                                rMd["LNA"] = rglna["LNA"];
                                                rMd["RCL"] = "";
                                                rMd["TERCERO2"] = "";
                                                rMd["CIT"] = "";
                                                rMd["MDE_VAL_MD"] = 0;
                                                rMd["MONEDA"] = "TRM";
                                                rMd["TASA"] = Convert.ToDecimal(drp["TASA"]);
                                                rMd["TDC"] = "";
                                                rMd["BL"] = "";
                                                rMd["CNTR"] = "";
                                                rMd["CATCXC"] = "";
                                                rMd["GRPCXC"] = "";
                                                rMd["EXP_IMP"] = "";
                                                rMd["CIUDAD"] = Convert.ToString(drp["CIUDAD"]).Trim();
                                                rMd["CREA_OBL"] = "N";
                                                rMd["FILE_NUM"] = Convert.ToString(drFiles["FILE_NUM"]).Trim();
                                                rMd["COD_PRE"] = "";
                                                rMd["BLOQUEAR"] = 0;
                                                rMd["YEAR"] = Rdfechaproceso.SelectedDate.Value.Year.ToString();

                                                DTMovd.Rows.Add(rMd);  //  agrega el registro

                                                nitem++;

                                                rMd = DTMovd.NewRow();
                                                rMd["DOCUMENTO"] = "AT";
                                                rMd["NUMERO_CPB"] = Numdoc;
                                                rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate;
                                                rMd["CEN_UTILID"] = rglna["LNA"];
                                                rMd["SUB_UTILID"] = "";
                                                rMd["CEN_COSTO"] = drp["CEN_COSTO"];
                                                rMd["SUB_COSTO"] = "";
                                                rMd["TERCERO"] = drp["TERCERO"];

                                                if (diferencia >= 0)
                                                    rMd["COD_CUENTA"] = "530525";
                                                else
                                                    rMd["COD_CUENTA"] = "421020";

                                                rMd["MDE_BASE"] = 0;
                                                rMd["MDE_CONCEP"] = "AJUSTE DIFER CAMBIO USD";
                                                rMd["IND_AJUSTE"] = "";
                                                rMd["IND_MAYOR"] = "";
                                                rMd["NUM_ITEM"] = nitem;

                                                if (diferencia >= 0)
                                                    rMd["MDE_TMVTO"] = "D";
                                                else
                                                    rMd["MDE_TMVTO"] = "C";

                                                rMd["MDE_VALOR"] = Math.Abs(valorXfile);
                                                rMd["MDE_DOCRE1"] = drp["FACTURA"];
                                                rMd["MDE_DOCRE2"] = "";
                                                rMd["COD_FLUJO"] = "";
                                                rMd["FACTVEND"] = "";
                                                rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                                                rMd["DESCRIPTOR"] = "";
                                                rMd["ANULADO"] = 0;
                                                rMd["LNA"] = rglna["LNA"];
                                                rMd["RCL"] = "";
                                                rMd["TERCERO2"] = "";
                                                rMd["CIT"] = "";
                                                rMd["MDE_VAL_MD"] = 0;
                                                rMd["MONEDA"] = "TRM";
                                                rMd["TASA"] = Convert.ToDecimal(drp["TASA"]);
                                                rMd["TDC"] = "";
                                                rMd["BL"] = "";
                                                rMd["CNTR"] = "";
                                                rMd["CATCXC"] = "";
                                                rMd["GRPCXC"] = "";
                                                rMd["EXP_IMP"] = "";
                                                rMd["CIUDAD"] = Convert.ToString(drp["CIUDAD"]).Trim();
                                                rMd["CREA_OBL"] = "N";
                                                rMd["FILE_NUM"] = Convert.ToString(drFiles["FILE_NUM"]).Trim();
                                                rMd["COD_PRE"] = "";
                                                rMd["BLOQUEAR"] = 0;
                                                rMd["YEAR"] = Rdfechaproceso.SelectedDate.Value.Year.ToString();

                                                DTMovd.Rows.Add(rMd);  //  agrega el registro

                                                nitem++;

                                                //}
                                            }
                                        }
                                    }
                                }
                            }       //  FIN FOREACH ITEMS SELECCIONADOS
                        }

                        object sumAutort = 0;
                        sumAutort = DTMovd.Compute("sum(MDE_VALOR)", "COD_CUENTA LIKE '4%'");
                        if (sumAutort.GetType().ToString().Equals("System.DBNull") || sumAutort == null)
                        {
                            sumAutort = 0;
                        }
                        else
                        {
                            decimal VlAutort = Convert.ToDecimal(sumAutort);
                            decimal VlAutReal = Math.Round(VlAutort * Convert.ToDecimal(1.10 / 100), 0);
                            TotalPagar.Value = Convert.ToDouble(sumAutort);

                            sqlSelectCommand1 = "SELECT NOMBRE,NIT FROM ULS.DBO.EMPRESA WHERE NOMBRE='" + empresa + "'";

                            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                            adapter.SelectCommand.Connection.Open();
                            DataTable DtEmpresa = new DataTable();
                            adapter.Fill(DtEmpresa);
                            string wnit = DtEmpresa.Rows[0]["NIT"].ToString().Trim();
                            //*************************************  APLICA AUTORENTA  *********************
                            DataRow rMd = DTMovd.NewRow();
                            rMd["DOCUMENTO"] = "AT";
                            rMd["NUMERO_CPB"] = Numdoc;
                            rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate;
                            rMd["CEN_UTILID"] = "";
                            rMd["SUB_UTILID"] = "";
                            rMd["CEN_COSTO"] = "01";
                            rMd["SUB_COSTO"] = "";
                            rMd["TERCERO"] = wnit;
                            rMd["COD_CUENTA"] = "1355152007";
                            rMd["MDE_BASE"] = 0;
                            rMd["MDE_CONCEP"] = "AUTORETENCION RENTA";
                            rMd["IND_AJUSTE"] = "";
                            rMd["IND_MAYOR"] = "";
                            rMd["NUM_ITEM"] = nitem;
                            rMd["MDE_TMVTO"] = "D";
                            rMd["MDE_VALOR"] = VlAutReal;
                            rMd["MDE_DOCRE1"] = Numdoc;
                            rMd["MDE_DOCRE2"] = "";
                            rMd["COD_FLUJO"] = "";
                            rMd["FACTVEND"] = "";
                            rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                            rMd["DESCRIPTOR"] = "";
                            rMd["ANULADO"] = 0;
                            rMd["LNA"] = "";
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
                            rMd["CIUDAD"] = "";
                            rMd["CREA_OBL"] = "N";
                            rMd["FILE_NUM"] = "";
                            rMd["COD_PRE"] = "";
                            rMd["BLOQUEAR"] = 0;
                            rMd["YEAR"] = Rdfechaproceso.SelectedDate.Value.Year.ToString();

                            DTMovd.Rows.Add(rMd);  //  agrega el registro

                            nitem++;

                            rMd = DTMovd.NewRow();
                            rMd["DOCUMENTO"] = "AT";
                            rMd["NUMERO_CPB"] = Numdoc;
                            rMd["MDE_FEHCPB"] = Rdfechaproceso.SelectedDate;
                            rMd["CEN_UTILID"] = "";
                            rMd["SUB_UTILID"] = "";
                            rMd["CEN_COSTO"] = "01";
                            rMd["SUB_COSTO"] = "";
                            rMd["TERCERO"] = wnit;
                            rMd["COD_CUENTA"] = "2365750107";
                            rMd["MDE_BASE"] = 0;
                            rMd["MDE_CONCEP"] = "AUTORETENCION RENTA";
                            rMd["IND_AJUSTE"] = "";
                            rMd["IND_MAYOR"] = "";
                            rMd["NUM_ITEM"] = nitem;
                            rMd["MDE_TMVTO"] = "C";
                            rMd["MDE_VALOR"] = VlAutReal;
                            rMd["MDE_DOCRE1"] = Numdoc;
                            rMd["MDE_DOCRE2"] = "";
                            rMd["COD_FLUJO"] = "";
                            rMd["FACTVEND"] = "";
                            rMd["MES"] = Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0');
                            rMd["DESCRIPTOR"] = "";
                            rMd["ANULADO"] = 0;
                            rMd["LNA"] = "";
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
                            rMd["CIUDAD"] = "";
                            rMd["CREA_OBL"] = "N";
                            rMd["FILE_NUM"] = "";
                            rMd["COD_PRE"] = "";
                            rMd["BLOQUEAR"] = 0;
                            rMd["YEAR"] = Rdfechaproceso.SelectedDate.Value.Year.ToString();

                            DTMovd.Rows.Add(rMd);  //  agrega el registro

                            nitem++;
                            //**************************** FIN APLICA AUTORENTA ****************************
                        }

                        if (DTMovd.Rows.Count > 0)      // VERIFICA SI HAY REGISTROS DEL AT
                        {

                            int cont = 1;


                            string sqlUpdateCommandDET = "";
                            string CadValores = "";

                            foreach (DataRow RgP in DTMovd.Rows)
                            {
                                if (Convert.ToDecimal(RgP["MDE_VALOR"]) > 0)
                                {
                                    sqlUpdateCommandDET = sqlUpdateCommandDET + "INSERT INTO " + NomDet + "(DOCUMENTO,NUMERO_CPB,MDE_FEHCPB,CEN_UTILID,SUB_UTILID,CEN_COSTO,SUB_COSTO,TERCERO,COD_CUENTA,MDE_BASE,MDE_CONCEP,IND_AJUSTE," +
                                    "IND_MAYOR,NUM_ITEM,MDE_TMVTO,MDE_VALOR,MDE_DOCRE1,MDE_DOCRE2,COD_FLUJO,FACTVEND,MES,DESCRIPTOR,ANULADO,LNA,RCL,TERCERO2,CIT,MDE_VAL_MD,MONEDA,TASA,TDC,BL,CNTR,CATCXC,GRPCXC,EXP_IMP," +
                                    "CIUDAD,CREA_OBL,FILE_NUM,COD_PRE,BLOQUEAR,YEAR) VALUES";

                                    CadValores = "";
                                    //if (CadValores.Length > 0)
                                    //{
                                    //    CadValores = CadValores + ",";
                                    //}

                                    string wfecha = Rdfechaproceso.SelectedDate.Value.Year.ToString() + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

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
                            }

                            sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + (Convert.ToInt32(Numdoc) + 1).ToString() + "' WHERE DOCUMENTO = 'AT'";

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

                                        tr.Commit();

                                        connection.Close();

                                        tr.Dispose();
                                        Label6.ForeColor = System.Drawing.Color.Green;
                                        Label6.Text = "Documento generado.. AT - " + Convert.ToInt32(Numdoc).ToString() ;
                                        Label6.Visible = true;
                                        Label6.DataBind();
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

                            ReportSource reportSource1 = new Telerik.ReportViewer.Html5.WebForms.ReportSource();

                            reportSource1.IdentifierType = IdentifierType.TypeReportSource;
                            reportSource1.Identifier = typeof(Rep_DctoContable).AssemblyQualifiedName;

                            reportSource1.Parameters.Add("Dcto", "AT");
                            reportSource1.Parameters.Add("Numero", Convert.ToInt32(Numdoc).ToString());
                            reportSource1.Parameters.Add("fecha", lafecha);
                            reportSource1.Parameters.Add("empresa", empresa);
                            ReportViewer2.ReportSource = reportSource1;
                            ReportViewer2.DataBind();
                            ReportViewer2.Visible = true;

                        }                                   // FIN VERIFICA SI HAY REGISTROS DEL AT

                        //}
                    }       // FIN ENCONTRO ITEMS
                }

                LLenaExcel();

                var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                reportSource.IdentifierType = IdentifierType.TypeReportSource;
                reportSource.Identifier = typeof(Rep_ProgPagos).AssemblyQualifiedName;  
                reportSource.Parameters.Add("Bancogi", WCBanco);
                reportSource.Parameters.Add("lna", "");
                reportSource.Parameters.Add("Fecha", lafecha);
                reportSource.Parameters.Add("empresa", empresa);
                reportSource.Parameters.Add("cajaMenor", 0);

                ReportViewer1.ReportSource = reportSource;
                ReportViewer1.Visible = true;
                ReportViewer1.DataBind();

                //RadNotificationMensajesgrd.Show("La programacion de pagos se grabo correctamente");

            }   // FIN USING

            // FIN PROGRAMACION DEFINITIVA    

            //else
            //{
            //    // *************** ENVIAR PROGRAMACION A PDF

            //    Telerik.Reporting.Report Reporte1 = new ReportesCargo.ModBanco.Rep_ProgPagos();

            //    ReportProcessor reportProcessor = new ReportProcessor();
            //    Telerik.Reporting.InstanceReportSource instanceReportSource = new Telerik.Reporting.InstanceReportSource();
            //    Reporte1.ReportParameters[0].Value = WCBanco;
            //    Reporte1.ReportParameters[1].Value = WCLinea;
            //    Reporte1.ReportParameters[2].Value = Rdfechaproceso.SelectedDate.ToString();
            //    Reporte1.ReportParameters[3].Value = empresa;
            //    instanceReportSource.ReportDocument = Reporte1;
            //    RenderingResult result = reportProcessor.RenderReport("PDF", instanceReportSource, null);

            //    string fileName = "ProgPagos_" + WCBanco.Trim() + "." + result.Extension;

            //    Response.Clear();
            //    Response.ContentType = result.MimeType;
            //    Response.Cache.SetCacheability(HttpCacheability.Private);
            //    Response.Expires = -1;
            //    Response.Buffer = true;

            //    Response.AddHeader("Content-Disposition", string.Format("{0};FileName=\"{1}\"", "attachment", fileName));

            //    Response.BinaryWrite(result.DocumentBytes);
            //    Response.End();

            //}

        }


        void LLenaExcel()
        {

            if (Session["DtPagosdet"] != null)
            {
                DtPagosdet = (DataTable)Session["DtPagosdet"];
            }

            String rPath = Server.MapPath("~");

            @ruta = rPath + @ruta;
            
            XLWorkbook workbook = new XLWorkbook(@ruta + "ProgramarPagos.xlsx");
            IXLWorksheet NwSheet = workbook.Worksheet(1);

            NwSheet.Cell(12, 1).Value = DateTime.Now.Date.Year.ToString();
            NwSheet.Cell(12, 2).Value = DateTime.Now.Date.Month.ToString().PadLeft(2,'0');
            NwSheet.Cell(12, 3).Value = DateTime.Now.Date.Day.ToString().PadLeft(2, '0');

            var distinctTercero = (from row in DtPagosdet.AsEnumerable()
                                   select row.Field<string>("TERCERO")).Distinct();               // Agrupa y filtra por tercero la tabla

            int Cnum = 0;
            int Rnum = 21;

            foreach (var name in distinctTercero)
            {
                Cnum = 2;
                var TotalPES = DtPagosdet.Compute("SUM(VALOR)", "TERCERO = '" + name.Trim() + "' AND SEL =1 AND TASA = 0");      // SINO HAY SELECCIONADOS NO GRABA NADA
                var TotalUSD = DtPagosdet.Compute("SUM(PESOS)", "TERCERO = '" + name.Trim() + "' AND SEL =1 AND TASA > 0");      // SINO HAY SELECCIONADOS NO GRABA NADA

                var TipoDato = TotalPES.GetType();

                if(TipoDato==null)
                {
                    TotalPES = 0;
                }
                if (Convert.ToString(TipoDato) != "System.Decimal" && Convert.ToString(TipoDato) != "System.Int64")
                {
                    TotalPES = 0;
                }

                TipoDato = TotalUSD.GetType();

                if (TipoDato == null)
                {
                    TotalUSD = 0;
                }

                if (Convert.ToString(TipoDato) != "System.Decimal" && Convert.ToString(TipoDato) != "System.Int64")
                {
                    TotalUSD = 0;
                }

                decimal Total = Convert.ToDecimal(TotalPES) + Convert.ToDecimal(TotalUSD);

                if (Total > 0)
                {
                    Decimal totTercero = Total;

                    DataRow[] drTercero = DtPagosdet.Select("TERCERO = '" + name.Trim() + "'", "");      // SINO HAY SELECCIONADOS NO GRABA NADA

                    if (drTercero.Length > 0)
                    {
                        DataRow Dr = drTercero[0];

                        NwSheet.Cell(Rnum, Cnum).Value = DateTime.Now.Date.Year.ToString();
                        Cnum++;
                        NwSheet.Cell(Rnum, Cnum).Value = DateTime.Now.Date.Month.ToString();
                        Cnum++;
                        NwSheet.Cell(Rnum, Cnum).Value = DateTime.Now.Date.Day.ToString();
                        Cnum++;
                        NwSheet.Cell(Rnum, Cnum).Value = Convert.ToString(Dr["BENEFICIA"]).Trim();
                        Cnum++;
                        NwSheet.Cell(Rnum, Cnum).Value = Convert.ToString(Dr["TERCERO"]).Trim();
                        Cnum++;
                        NwSheet.Cell(Rnum, Cnum).Value = DateTime.Now.Date.Year.ToString();
                        Cnum++;
                        if (Convert.ToString(Dr["COD_BANCO"]).Trim() == "23")
                            NwSheet.Cell(Rnum, Cnum).Value = 2;
                        else
                            NwSheet.Cell(Rnum, Cnum).Value = 3;
                        Cnum++;
                        NwSheet.Cell(Rnum, Cnum).Value = totTercero;
                        Cnum++;
                        NwSheet.Cell(Rnum, Cnum).Value = "PAGO A PROVEEDORES";
                        Cnum++;

                        if (Convert.ToString(Dr["COD_BANCO"]).Trim() == null || Convert.ToString(Dr["COD_BANCO"]).Trim().Length == 0)
                        {
                            NwSheet.Cell(Rnum, Cnum).Value = "";
                        }
                        else
                        {
                            NwSheet.Cell(Rnum, Cnum).Value = Convert.ToString(Dr["COD_BANCO"]).Trim();
                        }

                        Cnum++;
                        if (Convert.ToString(Dr["CUENTA_BAN"]).Trim() == null || Convert.ToString(Dr["CUENTA_BAN"]).Trim().Length == 0)
                        {
                            NwSheet.Cell(Rnum, Cnum).Value = "";
                        }
                        else
                        {
                            NwSheet.Cell(Rnum, Cnum).DataType.ToString();
                            NwSheet.Cell(Rnum, Cnum).Value = "'" + Convert.ToString(Dr["CUENTA_BAN"]).Trim();
                        }
                        Cnum++;
                        if (Convert.ToString(Dr["TIPO_CUENT"]).Trim() == null || Convert.ToString(Dr["TIPO_CUENT"]).Trim().Length == 0)
                        {
                            NwSheet.Cell(Rnum, Cnum).Value = "";
                        }
                        else
                        {
                            NwSheet.Cell(Rnum, Cnum).Value = Convert.ToString(Dr["TIPO_CUENT"]).Trim();
                        }
                    }

                    Rnum++;
                }     
            }

            string destino = @"ProgPagos_" + empresa.Substring(0, 3) + @"_" + DateTime.Now.Date.Year.ToString() + DateTime.Now.Date.Month.ToString() + DateTime.Now.Date.Day.ToString() + DateTime.Now.TimeOfDay.Hours.ToString() + DateTime.Now.TimeOfDay.Minutes.ToString() + ".xlsx";

            ruta = rutaAGuardar + destino;
            lkbtnDescargaFile.Text = "Descargar Archivo - " + destino;
            lkbtnDescargaFile.Visible = true;
            lkbtnDescargaFile.DataBind();
            //Response.Clear();
            //Response.Buffer = true;
            //Response.Charset = "";
            //Response.Cache.SetCacheability(HttpCacheability.Private);
            //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            workbook.SaveAs(ruta);
            //String prueba;
            //HttpContext.Current.Response.Clear();
            //HttpContext.Current.Response.ContentType = "xlsx";
            //prueba = Path.GetFileName(destino).ToString();
            //HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment; filename=" + prueba);
            //HttpContext.Current.Response.TransmitFile(ruta);
            //HttpContext.Current.Response.End();

            //File.Delete(ruta);
        }

        protected void RchPonerTasa_CheckedChanged(object sender, EventArgs e)
        {
            //**************************

            if (RtxnTASA.Value != null && RtxnTASA.Value > 0)
            {
                if (RchPonerTasa.Checked == true)
                {
                    if (Session["DtPagosdet"] != null)
                    {
                        DtPagosdet = (DataTable)Session["DtPagosdet"];
                    }

                    foreach (GridDataItem item in RdDetalle.Items)
                    {

                        RadCheckBox box = (RadCheckBox)item.FindControl("Sel");
                        DataRow[] rgU;

                        string factura = Convert.ToString(item["FACTURA"].Text).Trim();
                        string tercero = Convert.ToString(item["TERCERO"].Text).Trim();
                        string wCTAXPAG = Convert.ToString(item["CTAXPAG"].Text).Trim(); 
                        rgU = DtPagosdet.Select("FACTURA = '" + factura + "' AND TERCERO = '" + tercero + "' AND CTAXPAG='" + wCTAXPAG + "'", "");
                        decimal wusd = Convert.ToDecimal(rgU[0]["DOLARES"]);

                        if (box.Checked == true && wusd > 0)
                        {
                            RadNumericTextBox Valtasa = (RadNumericTextBox)item.FindControl("Tasa");
                            RadNumericTextBox Valpesos = (RadNumericTextBox)item.FindControl("ValorPesos");
                            RadNumericTextBox wValDolar = (RadNumericTextBox)item.FindControl("Dolares");
                            double wdolares = Convert.ToDouble(wValDolar.Value);
                            Valtasa.Value = Convert.ToDouble(RtxnTASA.Value);

                            double wTotP = Convert.ToDouble(Math.Round(Convert.ToDecimal(wdolares * Valtasa.Value), 0));
                            Valpesos.Value = wTotP;

                            if (rgU.Length > 0)
                            {
                                rgU[0]["PESOS"] = Valpesos.Value;
                                rgU[0]["TASA"] = Valtasa.Value;

                                if (box.Checked == true)
                                {
                                    rgU[0]["SEL"] = 1;
                                }
                            }
                        }
                        else
                        {
                            rgU[0]["SEL"] = 0;
                            rgU[0]["PESOS"] = 0;
                            rgU[0]["TASA"] = 0;
                        }
                    }

                    var TotalPES = DtPagosdet.Compute("SUM(VALOR)", "SEL =1 AND TASA = 0");      // SINO HAY SELECCIONADOS NO GRABA NADA
                    var TotalUSD = DtPagosdet.Compute("SUM(PESOS)", "SEL =1 AND TASA > 0");
                    var WTotalUSD = DtPagosdet.Compute("SUM(DOLARES)", "SEL =1");
                    var TipoDato = TotalPES.GetType();

                    if (Convert.ToString(TipoDato) != "System.Decimal" && Convert.ToString(TipoDato) != "System.Int64")
                    {
                        TotalPES = 0;
                    }

                    TipoDato = TotalUSD.GetType();

                    if (Convert.ToString(TipoDato) != "System.Decimal" && Convert.ToString(TipoDato) != "System.Int64")
                    {
                        TotalUSD = 0;
                    }

                    TipoDato = WTotalUSD.GetType();

                    if (Convert.ToString(TipoDato) != "System.Decimal" && Convert.ToString(TipoDato) != "System.Int64")
                    {
                        WTotalUSD = 0;
                    }

                    TotalPagar.Value = Convert.ToDouble(TotalPES) + Convert.ToDouble(TotalUSD);
                    RTotalUSD.Value = Convert.ToDouble(WTotalUSD);

                    TotalPagar.DataBind();
                    RTotalUSD.DataBind();
                    Session["DtPagosdet"] = DtPagosdet;
                }
            }

            //**************************
        }

        void actualiza_check(GridDataItem item, RadCheckBox box)
        {

            if (Session["DtPagosdet"] != null)
            {
                DtPagosdet = (DataTable)Session["DtPagosdet"];
            }

            DataRow[] rgU;

            string factura = Convert.ToString(item["FACTURA"].Text).Trim();
            string tercero = Convert.ToString(item["TERCERO"].Text).Trim();
            string wCTAXPAG = Convert.ToString(item["CTAXPAG"].Text).Trim();
            rgU = DtPagosdet.Select("FACTURA = '" + factura + "' AND TERCERO = '" + tercero + "' AND CTAXPAG='" + wCTAXPAG + "'", "");

            if (rgU.Length > 0)
            {
                if (box.Checked == true)
                {
                    rgU[0]["SEL"] = 1;
                }
                else
                {
                    rgU[0]["SEL"] = 0;
                }
            }

            Session["DtPagosdet"] = DtPagosdet;
        }

        protected void btnConsulta_Click(object sender, EventArgs e)
        {
            string Wfiltro = "";

            if (RbOption.Items[0].Selected == true)     //  Pagos periodicos
            {
                Wfiltro = "1";
                //Wfiltro = "CTAXPAG like '2335%'";
            }

            if (RbOption.Items[1].Selected == true)     //  Obligaciones por vencer
            {
                Wfiltro = "2";
                //Wfiltro = "CTAXPAG like '2335%'";
            }
            if (RbOption.Items[2].Selected == true)     //  Descuentos financieros
            {
                Wfiltro = "3";
            }
            if (RbOption.Items[3].Selected == true)     //  Depositos por reintegrar
            {
                Wfiltro = "4";
                //Wfiltro = "CTAXPAG like '238005%'";
            }
            if (RbOption.Items[4].Selected == true)     //  Devolucion por doble pago
            {
                Wfiltro = "5";
                //Wfiltro = "CTAXPAG like '23050202'";
            }
            if (RbOption.Items[5].Selected == true)     //  Obligaciones de nomina
            {
                Wfiltro = "6";
                //Wfiltro = "(CTAXPAG like  '2370%' or CTAXPAG like '238030%')";
            }
            if (RbOption.Items[6].Selected == true)     //  Pagos PSE
            {
                Wfiltro = "7";
            }
            if (RbOption.Items[7].Selected == true)     //  Pagos PSE
            {
                Wfiltro = "8";
            }

            DtPagosdet.Clear();
            RdDetalle.DataSource = null;
            Label6.Text = "";
            string sqlSelectCommand = "";
            if (cboLinea.SelectedValue != null && cboLinea.SelectedValue != "")
            {
                sqlSelectCommand = "exec Sp_Programar_Pagos " + Wfiltro + ",'" + cboLinea.SelectedValue.Trim() + "','" + cboBanco.SelectedValue.Trim() + "','" + empresa + "'";
            }
            else
            {
                sqlSelectCommand = "exec Sp_Programar_Pagos " + Wfiltro + ",'','" + cboBanco.SelectedValue.Trim() + "','" + empresa + "'";
            }

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.Fill(DtPagosdet);

            //int altura = DtPagosdet.Rows.Count * 25;
            //RdDetalle.Height = Unit.Pixel(altura);

            RdDetalle.DataSource = DtPagosdet;
            RdDetalle.DataBind();

            Session["DtPagosdet"] = DtPagosdet;

        }

        protected void lkbtnDescargaFile_Click(object sender, EventArgs e)
        {
            string[] NameFile = lkbtnDescargaFile.Text.Split('-');
            string laruta = rutaAGuardar + NameFile[1].Trim();

            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.Cache.SetCacheability(HttpCacheability.Private);
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            String prueba;
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ContentType = "xlsx";
            prueba = Path.GetFileName(laruta).ToString();
            HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment; filename=" + NameFile[1].Trim());
            HttpContext.Current.Response.TransmitFile(laruta);
            HttpContext.Current.Response.End();
        }
    }
}
