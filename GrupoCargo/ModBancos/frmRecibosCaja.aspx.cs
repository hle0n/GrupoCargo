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
    public partial class frmRecibosCaja : System.Web.UI.Page
    {
        GeneralDAO genraldat = new GeneralDAO();
        DataSet Cartera = new DataSet();
        DataSet DsCausales = new DataSet();
        DataSet Descompone = new DataSet();
        string empresa = "";

        DataSet DSRtefte = new DataSet();

        protected void Page_Load(object sender, EventArgs e)
        {

            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            Cartera.Tables.Add("OBLIGACION");
            Cartera.Tables["OBLIGACION"].Columns.Add("ID", typeof(Int32));
            Cartera.Tables["OBLIGACION"].Columns.Add("DOCUMENTO", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("NUM_FAC", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("FILE_NUM", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("LNA", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("TERCERO", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("TER_RAZONS", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("NOMRECARG", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("TIPO_PAGO", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("FECH_FAC", typeof(DateTime));
            Cartera.Tables["OBLIGACION"].Columns.Add("VCTO", typeof(DateTime));
            Cartera.Tables["OBLIGACION"].Columns.Add("VAL_IVA", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("SALDO_PROPIO", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("SALDO_TERCERO", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("SALDO", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("USD", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("VALOR", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("TASA_FACT", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("TASA_ULS", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("ABONOUSD", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("ABONOCOP", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("MONEDA", typeof(string));

            DsCausales.Tables.Add("CAUSALES");

            DsCausales.Tables["CAUSALES"].Columns.Add("TIPDOC", typeof(string));
            DsCausales.Tables["CAUSALES"].Columns.Add("NUMDOC", typeof(string));
            DsCausales.Tables["CAUSALES"].Columns.Add("TIPFAC", typeof(string));
            DsCausales.Tables["CAUSALES"].Columns.Add("NUMFAC", typeof(string));
            DsCausales.Tables["CAUSALES"].Columns.Add("CODCAUSA", typeof(string));
            DsCausales.Tables["CAUSALES"].Columns.Add("VALOR", typeof(Decimal));
            DsCausales.Tables["CAUSALES"].Columns.Add("NUM_ITEM", typeof(Int32));
            DsCausales.Tables["CAUSALES"].Columns.Add("DESCRIP", typeof(string));
            DsCausales.Tables["CAUSALES"].Columns.Add("ANULADO", typeof(Int32));
            DsCausales.Tables["CAUSALES"].Columns.Add("CODCAT", typeof(string));
            DsCausales.Tables["CAUSALES"].Columns.Add("LINEA", typeof(string));


            Descompone.Tables.Add("CAUSAL");

            Descompone.Tables["CAUSAL"].Columns.Add("CODCAUSA", typeof(string));
            Descompone.Tables["CAUSAL"].Columns.Add("VALPROPIO", typeof(Decimal));
            Descompone.Tables["CAUSAL"].Columns.Add("VALOR", typeof(Decimal));
            Descompone.Tables["CAUSAL"].Columns.Add("DESCRIP", typeof(string));

            //llenarcomboxmanu();

            CargarPropiedades();

            if (IsPostBack == true)
            {
                if (Session["Descompone"] != null)
                {
                    Descompone = (DataSet)Session["Descompone"];
                }
            }
            else
            {
                Session["Cartera"] = null;
                Session["DsCausales"] = null;
                Session["Descompone"] = null;
                Cartera.Clear();
                DsCausales.Clear();
                Descompone.Clear();
                Rdfechaproceso.SelectedDate = DateTime.Now;

                DSRtefte = genraldat.ConsultQuery("select a.codigo, (rtrim(a.codigo) + '-' + rtrim(a.descrip) + '-' + rtrim(c.cue_tasi_r)) as descrip from cuentas c,causas a where c.cod_cuenta like '1355150%' and c.CUE_TERMIN = 'S' and c.cod_cuenta = a.CUENTADB  order by 1", empresa);
                cboRTEFTE.DataSource = DSRtefte;
                cboRTEFTE.DataTextField = "DESCRIP";
                cboRTEFTE.DataValueField = "CODIGO";
                cboRTEFTE.DataBind();
            }
        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TERCERO","ACTIVO=1 AND TERCERO IN(SELECT DISTINCT H.TERCERO FROM HOJACLIE H)");
            UcGeneralControl.Cargarlista("DOCUMENTO", "DOCUMENTO + '-'+RTRIM(DOC_DESCRI) as info", "DOCUMENT", cboDOCUMENTO, "DOCUMENTO like 'R%' ORDER BY DOC_DESCRI", true);
            UcGeneralControl.Cargarlistapor("BCO_CODIGO", "BCO_NOMBRE", "TAB_BCOS", cboBANCO, "BCO_CODIGO", "");
            UcGeneralControl.Cargarlista("MONEDA", "CURRENCY", "MONEDA", "MON_CAMB", cboCURRENCY);
            UcGeneralControl.Cargarlista("MCB_VALOR", "CONVERT(varchar(12), MCB_VALOR) + ' - ' + CONVERT(CHAR(12), MCB_FECHA) as info", "MON_CAMB", cboTASA, " MONEDA = '" + cboCURRENCY.SelectedValue.Trim() + "' ORDER BY MCB_FECHA DESC", true);

        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            UcGeneralControl.CargarDatosSelect(e.Value, ((Telerik.Web.UI.RadComboBox)(sender)));
        }


        protected void cboTERCERO_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboTERCERO.SelectedValue != null && cboTERCERO.SelectedValue != null && cboTERCERO.SelectedValue != "")
            {
                Cartera.Clear();
                string sqlSelectCommand = "EXEC Sp_CxC_CarroCompras '" + cboTERCERO.SelectedValue.Trim() + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                DataTable DTOblig = new DataTable();
                adapter.Fill(Cartera, "OBLIGACION");
                if (Cartera.Tables["OBLIGACION"].Rows.Count > 0)
                {
                    RdCartera.DataSource = Cartera.Tables["OBLIGACION"];
                    RdCartera.DataBind();
                    Session["Cartera"] = Cartera;

                }
            }
        }

        //protected void cboCURRENCY_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    string empresa = "";
        //    empresa = adminNegocio.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        //    DataSet DS = new DataSet();
        //    genraldat = new GeneralDAO();
        //    cboTASA.DataSource = null;
        //    DS = genraldat.ConsultGen("MON_CAMB", "TOP 60  CONVERT(CHAR(12),MCB_VALOR) + ' - ' +CONVERT(CHAR(12),MCB_FECHA) AS VFECHA ,CONVERT(numeric(12,2), MCB_VALOR) as MCB_VALOR", "MONEDA='" + cboCURRENCY.SelectedValue.Trim() + "' ORDER BY MCB_FECHA DESC", empresa);
        //    UcGeneralControl.Cargarlista("MCB_VALOR", "CONVERT(varchar(12), MCB_VALOR) + ' - ' + CONVERT(CHAR(12), MCB_FECHA) as info", "MON_CAMB", cboTASA, " MONEDA = 'TRM' ORDER BY MCB_FECHA DESC", true);
        //    cboTASA.DataSource = DS;
        //    cboTASA.DataTextField = "VFECHA";
        //    cboTASA.DataValueField = "MCB_VALOR";
        //    cboTASA.DataBind();

        //}

        protected void RdCartera_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
                RdCartera.DataSource = Cartera.Tables["OBLIGACION"];
            }
        }

        protected void Descomponer_CheckedChanged(object sender, EventArgs e)
        {

            RadCheckBox box = (RadCheckBox)sender;
            GridDataItem item = (GridDataItem)box.NamingContainer;

            RadLabel sDcto = (RadLabel)item.FindControl("TxtDocumento");
            RadLabel sFact = (RadLabel)item.FindControl("TxtNumfac");
            RadLabel sLinea = (RadLabel)item.FindControl("Linea");
            RadLabel ValAbn = (RadLabel)item.FindControl("Abonocop");
            RadLabel Valoblg = (RadLabel)item.FindControl("valObliga");
            RadLabel ValAbonousd = (RadLabel)item.FindControl("Abonousd");
            RadLabel ValtasaULS = (RadLabel)item.FindControl("ValtasaULS");
            RadLabel ValUSD = (RadLabel)item.FindControl("USD");
            RadLabel Valtasafct = (RadLabel)item.FindControl("TasaFact");
            RadLabel ValSaldoPrp = (RadLabel)item.FindControl("SALDO_PROPIO");

            if (sDcto != null)
            {
                string rgDOCUMENTO = sDcto.Text.Trim();
                string RGNUM_FAC = sFact.Text.Trim();
                string RGLINEA = sLinea.Text.Trim();

                bool entra = false;
                if (ValAbn.Text.Any(x => char.IsNumber(x)))
                {
                    entra = true;
                }
                if (entra == true)
                {
                    double RGVALPRP = 0;
                    double RGVALUSD = 0;
                    double RGVALTASA = 0;
                    double RGVOBLUSD = 0;
                    double RGTASAFCT = 0;

                    if (item.Cells[11].Text.Any(x => char.IsNumber(x)))
                    {
                        RGVALPRP = Convert.ToDouble(ValSaldoPrp.Text);
                    }
                    if (ValAbonousd.Text.Any(x => char.IsNumber(x)))
                    {
                        RGVALUSD = Convert.ToDouble(ValAbonousd.Text);
                        RGVOBLUSD = Convert.ToDouble(ValUSD.Text);
                        RGTASAFCT = Convert.ToDouble(Valtasafct.Text);
                        RGVALTASA = Convert.ToDouble(ValtasaULS.Text);
                    }

                    double RGVALOBL = Convert.ToDouble(Valoblg.Text);
                    double RGVALPGO = Convert.ToDouble(ValAbn.Text);

                    //double RGVALPGO = Convert.ToDouble(item.Cells[15].Text);

                    Descompone.Clear();

                    if (box.Checked == true)
                    {
                        TxtDcto.Text = rgDOCUMENTO;
                        TxtFactura.Text = RGNUM_FAC;
                        txtLinea.Text = RGLINEA;
                        txnValPropio.Value = RGVALPRP;
                        txnValOblg.Value = RGVALOBL;
                        txnValAbono.Value = RGVALPGO;
                        txnValtasauls.Value = RGVALTASA;
                        WtxnValorUSD.Value = RGVALUSD;
                        WtxnOblUSD.Value = RGVOBLUSD;
                        txnFcttasa.Value = RGTASAFCT;

                        RdDescompone.DataSource = Descompone.Tables["CAUSAL"];
                        RdDescompone.DataBind();
                        Session["Descompone"] = Descompone;

                        if (Session["DsCausales"] != null)
                        {
                            DsCausales = (DataSet)Session["DsCausales"];

                            if (DsCausales.Tables["CAUSALES"].Rows.Count > 0)
                            {
                                DataRow[] rgbusca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + rgDOCUMENTO.Trim() + "' AND NUMFAC='" + RGNUM_FAC.Trim() + "' AND LINEA='" + RGLINEA.Trim() + "'", "");
                                if (rgbusca.Length > 0)
                                {
                                    foreach (DataRow rb in rgbusca)
                                    {
                                        rb.Delete();
                                    }
                                    DsCausales.Tables["CAUSALES"].AcceptChanges();
                                    Session["DsCausales"] = DsCausales;
                                }
                            }
                        }
                        RadWdCXC.VisibleOnPageLoad = true;

                        //string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

                    }
                }

            }

        }

        protected void RdDescompone_PreRender(object sender, EventArgs e)
        {
            RadGrid Rg = (RadGrid)sender;

            if (Session["Descompone"] != null)
                Descompone = (DataSet)Session["Descompone"];

            int cont = 0;
            foreach (GridDataItem item in Rg.Items)
            {
                DataRow dr = Descompone.Tables["CAUSAL"].Rows[cont];

                RadComboBox RcCod = item.FindControl("cboCausal") as RadComboBox;
                string wcodigo = Convert.ToString(dr["CODCAUSA"]);

                if (RcCod != null)
                {
                    string sqlSelectCommand = "SELECT CODIGO,(RTRIM(CODIGO) + ' - ' + RTRIM(DESCRIP)) AS DESCRIP FROM CAUSAS WHERE CODIGO = '" + wcodigo + "'";

                    DataTable DtExterna = new DataTable();

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    RcCod.ClearSelection();
                    RcCod.Items.Clear();
                    adapter.Fill(DtExterna);
                    RcCod.DataSource = DtExterna;
                    DataRow rg = DtExterna.Rows[0];
                    RcCod.DataTextField = "DESCRIP";
                    RcCod.DataValueField = "CODIGO";
                    RcCod.DataBind();
                    RcCod.SelectedValue = wcodigo;
                    RcCod.Text = rg["DESCRIP"].ToString().Trim();

                }
                cont++;
            }
        }

        protected void cboCausaled_Init(object sender, EventArgs e)
        {
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT CODIGO,(RTRIM(CODIGO) + ' - ' + RTRIM(DESCRIP)) AS DESCRIP FROM CAUSAS ORDER BY CODIGO ";
            DtExterna.Clear();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
            combo.DataSource = DtExterna;
            combo.DataTextField = "DESCRIP";
            combo.DataValueField = "CODIGO";
            combo.Font.Size = 8;
            combo.Font.Name = "Verdana";

            combo.DataBind();

        }

        protected void RdDescompone_InsertCommand(object sender, GridCommandEventArgs e)
        {
            GridEditableItem editableItem = e.Item as GridEditableItem;

            RadComboBox RcCod = editableItem.FindControl("cboCausaled") as RadComboBox;
            RadNumericTextBox txtValC = editableItem.FindControl("EdValCau") as RadNumericTextBox;

            decimal txtValPrp = 0;
            decimal diferencia = Convert.ToDecimal(txnValAbono.Value) - Convert.ToDecimal(txnValOblg.Value)  ;
            string wcodigo = RcCod.SelectedValue;
            //-----------------------
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT* FROM CAUSAS WHERE CODIGO = '" + wcodigo.Trim() + "'";
            DtExterna.Clear();
            decimal valcd = Convert.ToDecimal(txtValC.Value);
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.Fill(DtExterna);
            if(DtExterna.Rows.Count > 0)
            {
                decimal wtope = Convert.ToDecimal(DtExterna.Rows[0]["TOPE"]);
                if (valcd > wtope && wtope > 0)
                {
                    RadNotification1.Show("El valor supera el tope permitido !!");
                }
                else
                {
                    //----------------------
                    if (Session["Descompone"] != null)
                        Descompone = (DataSet)Session["Descompone"];

                    DataRow Dr = Descompone.Tables["CAUSAL"].NewRow();

                    Dr["CODCAUSA"] = wcodigo;
                    Dr["VALPROPIO"] = 0;
                    Dr["DESCRIP"] = RcCod.Text.Trim();
                    Dr["VALOR"] = Convert.ToDecimal(txtValC.Value);

                    Descompone.Tables["CAUSAL"].Rows.Add(Dr);
                    Session["Descompone"] = Descompone;

                    DataRow[] rsum = Descompone.Tables["CAUSAL"].Select("CODCAUSA<>'010' AND CODCAUSA<>'001'", "");
                    DataRow[] rtot = Descompone.Tables["CAUSAL"].Select("CODCAUSA='010'", "");
                    DataRow[] rtotCMG = Descompone.Tables["CAUSAL"].Select("CODCAUSA='001'", "");

                    double subtot = 0;
                    double subDif = 0;
                    double Totchmg = 0;

                    if (rsum.Length > 0)
                    {
                        subtot = Convert.ToDouble(Descompone.Tables["CAUSAL"].Compute("SUM(VALOR)", "CODCAUSA<>'010' and CODCAUSA<>'001'"));
                    }

                    if (rtot.Length > 0)
                    {
                        subDif = Convert.ToDouble(Descompone.Tables["CAUSAL"].Compute("SUM(VALOR)", "CODCAUSA='010'"));
                    }

                    if (rtotCMG.Length > 0)
                    {
                        Totchmg = Convert.ToDouble(Descompone.Tables["CAUSAL"].Compute("SUM(VALOR)", "CODCAUSA='001'"));
                    }

                    if (WtxnOblUSD.Value > 0)
                    {
                        decimal xTocm = Math.Round(Convert.ToDecimal(WtxnValorUSD.Value) * Convert.ToDecimal(txnValtasauls.Value), 0);
                        decimal xvalOblg = Math.Round(Convert.ToDecimal(WtxnValorUSD.Value) * Convert.ToDecimal(txnFcttasa.Value), 0);

                        if(xTocm > xvalOblg)
                        {
                            
                            txtValPrp = xvalOblg + ((xTocm - xvalOblg) - Convert.ToDecimal(subtot)) - Convert.ToDecimal(txnValAbono.Value);
                        }
                        else
                        {
                            txtValPrp = xvalOblg - ((xvalOblg - xTocm) + Convert.ToDecimal(subtot)) - Convert.ToDecimal(txnValAbono.Value);
                        }

                        //if (WtxnOblUSD.Value > WtxnValorUSD.Value)
                        //{
                        //    txtValPrp = (((Math.Round(Convert.ToDecimal(WtxnValorUSD.Value) * Convert.ToDecimal(txnFcttasa.Value), 0) + Convert.ToDecimal(subDif)) - Convert.ToDecimal(subtot)) - Convert.ToDecimal(txnValAbono.Value));
                        //}
                        //else
                        //{
                        //    txtValPrp = Convert.ToDecimal(((txnValOblg.Value + subDif) - subtot) - txnValAbono.Value);
                        //}

                    }
                    else
                    {
                        if (txnValOblg.Value > txnValAbono.Value)
                        {
                            txtValPrp = Convert.ToDecimal(((txnValAbono.Value + subDif) + subtot) - txnValOblg.Value);
                        }
                    }

                    if (Totchmg < 0)
                    {
                        txtValPrp = txtValPrp + Convert.ToDecimal(Math.Abs(Totchmg));
                    }
                    else
                    {
                        txtValPrp = txtValPrp - Convert.ToDecimal(Totchmg);
                    }

                    foreach (DataRow wr in Descompone.Tables["CAUSAL"].Rows)
                    {
                        wr["VALPROPIO"] = txtValPrp;
                    }

                    RdDescompone.DataSource = Descompone.Tables["CAUSAL"];
                    RdDescompone.Rebind();
                    Session["Descompone"] = Descompone;
                }
            }

        }

        protected void RdDescompone_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            GridEditableItem editItem = e.Item as GridEditableItem;

            Hashtable newValues = new Hashtable();
            Hashtable oldValues = new Hashtable();

            e.Item.OwnerTableView.ExtractValuesFromItem(newValues, editItem);

            RadComboBox RcCod = editItem.FindControl("cboCausaled") as RadComboBox;

            string wCod = editItem.GetDataKeyValue("CODCAUSA").ToString();

            //decimal txtCodigo = Convert.ToDecimal(newValues["CODCAUSA"].ToString());
            //decimal txtValPrp = Convert.ToDecimal(newValues["VALPROPIO"].ToString());
            decimal txtval = Convert.ToDecimal(newValues["VALOR"].ToString());
            decimal txtValPrp = 0;
            string wcodigo = wCod;

            //-----------------------
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT* FROM CAUSAS WHERE CODIGO = '" + wcodigo.Trim() + "'";
            DtExterna.Clear();
            decimal valcd = txtval;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.Fill(DtExterna);
            if (DtExterna.Rows.Count > 0)
            {
                decimal wtope = Convert.ToDecimal(DtExterna.Rows[0]["TOPE"]);
                if (valcd > wtope && wtope > 0)
                {
                    RadNotification1.Show("El valor supera el tope permitido !!");
                }
                else
                {
                    if (Session["Descompone"] != null)
                        Descompone = (DataSet)Session["Descompone"];

                    DataRow[] Dr = Descompone.Tables["CAUSAL"].Select("CODCAUSA='" + wCod + "'", "");
                    if (Dr.Length > 0)
                    {
                        Dr[0]["VALOR"] = txtval;
                    }

                    DataRow[] rsum = Descompone.Tables["CAUSAL"].Select("CODCAUSA<>'010'", "");
                    DataRow[] rtot = Descompone.Tables["CAUSAL"].Select("CODCAUSA='010'", "");
                    DataRow[] rtotCMG = Descompone.Tables["CAUSAL"].Select("CODCAUSA='001'", "");

                    double subtot = 0;
                    double subDif = 0;
                    double Totchmg = 0;

                    if (rsum.Length > 0)
                        subtot = Convert.ToDouble(Descompone.Tables["CAUSAL"].Compute("SUM(VALOR)", "CODCAUSA<>'010'"));

                    if (rtot.Length > 0)
                        subDif = Convert.ToDouble(Descompone.Tables["CAUSAL"].Compute("SUM(VALOR)", "CODCAUSA='010'"));

                    if (rtotCMG.Length > 0)
                        Totchmg = Convert.ToDouble(Descompone.Tables["CAUSAL"].Compute("SUM(VALOR)", "CODCAUSA='001'"));

                    txtValPrp = Convert.ToDecimal(((txnValOblg.Value + subDif) - subtot) - txnValAbono.Value);

                    if (Totchmg < 0)
                        txtValPrp = txtValPrp + Convert.ToDecimal(Math.Abs(Totchmg));
                    else
                        txtValPrp = txtValPrp - Convert.ToDecimal(Totchmg);

                    foreach (DataRow wr in Descompone.Tables["CAUSAL"].Rows)
                    {
                        wr["VALPROPIO"] = txtValPrp;
                    }

                    RdDescompone.DataSource = Descompone.Tables["CAUSAL"];
                    RdDescompone.Rebind();
                    Session["Descompone"] = Descompone;
                }
            }

        }

        protected void RdDescompone_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            RdDescompone.DataSource = Descompone.Tables["CAUSAL"];
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            if (Session["DsCausales"] != null)
            {
                DsCausales = (DataSet)Session["DsCausales"];
            }

            if (Session["Descompone"] != null)
                Descompone = (DataSet)Session["Descompone"];

            int cuenta = Descompone.Tables["CAUSAL"].Rows.Count + 1;

            foreach (DataRow wr in Descompone.Tables["CAUSAL"].Rows)
            {
                DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                Arg["TIPDOC"] = cboDOCUMENTO.SelectedValue.Trim();
                Arg["NUMDOC"] = 0;
                Arg["TIPFAC"] = TxtDcto.Text.Trim().ToUpper();
                Arg["NUMFAC"] = TxtFactura.Text.Trim().ToUpper();
                Arg["CODCAUSA"] = wr["CODCAUSA"];
                Arg["VALOR"] = wr["VALOR"];
                Arg["NUM_ITEM"] = cuenta;
                Arg["DESCRIP"] = wr["DESCRIP"];
                Arg["ANULADO"] = 0;
                Arg["CODCAT"] = "";
                Arg["LINEA"] = txtLinea.Text.Trim(); ;

                DsCausales.Tables["CAUSALES"].Rows.Add(Arg);
                cuenta++;
            }

            Session["DsCausales"] = DsCausales;
            Session["Descompone"] = null;
            Descompone.Clear();
            RdDescompone.DataSource = Descompone.Tables["CAUSAL"];
            RdDescompone.DataBind();
            RdCausas.DataSource = DsCausales.Tables["CAUSALES"];
            RdCausas.DataBind();

            RadWdCXC.VisibleOnPageLoad = false;
        }

        protected void RadAjaxManager1_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            if (e.Argument == "Rebind")
            {
                RdDescompone.MasterTableView.SortExpressions.Clear();
                RdDescompone.MasterTableView.GroupByExpressions.Clear();
                RdDescompone.Rebind();
            }
        }

        protected void RdCartera_UpdateCommand(object sender, GridCommandEventArgs e)
        {
            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
                RdCartera.DataSource = Cartera.Tables["OBLIGACION"];
            }

            GridEditableItem editItem = e.Item as GridEditableItem;

            Hashtable newValues = new Hashtable();
            Hashtable oldValues = new Hashtable();

            e.Item.OwnerTableView.ExtractValuesFromItem(oldValues, editItem);
            e.Item.OwnerTableView.ExtractValuesFromItem(newValues, editItem);

            string sDcto = oldValues["DOCUMENTO"].ToString().Trim();
            string sFact = oldValues["NUM_FAC"].ToString().Trim();
            string sLinea = oldValues["LNA"].ToString().Trim();
            decimal txttasa = Convert.ToDecimal(newValues["TASA_ULS"].ToString());
            decimal txtAUSD = Convert.ToDecimal(newValues["ABONOUSD"].ToString());
            decimal txtACOP = Convert.ToDecimal(newValues["ABONOCOP"].ToString());

            DataRow[] Dr = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + sDcto + "' AND NUM_FAC='" + sFact + "' AND LNA='" + sLinea + "'", "");
            if (Dr.Length > 0)
            {
                Dr[0]["TASA_ULS"] = txttasa;
                Dr[0]["ABONOUSD"] = txtAUSD;
                Dr[0]["ABONOCOP"] = txtACOP;
            }
            decimal total = 0;

            DataRow[] wDr = Cartera.Tables["OBLIGACION"].Select("ABONOCOP <> 0", "");
            if (wDr.Length > 0)
            {
                total = Convert.ToDecimal(Cartera.Tables["OBLIGACION"].Compute("SUM(ABONOCOP)", "ABONOCOP <> 0"));
                RtxnSubtotal.Value = Convert.ToDouble(total);
                RtxnDiferencia.Value = RtxnValor.Value - RtxnSubtotal.Value;
                Session["Cartera"] = Cartera;
            }
            //if(sDcto != "E1" && sDcto != "AJ")
            //{
            //    cargaCausales(newValues, editItem);
            //}
            cargaCausales(newValues, editItem);

        }

        private void cargaCausales(Hashtable wwValores, GridEditableItem editItem)
        {
            Session["Descompone"] = null;

            RadLabel RcCod = editItem.FindControl("valObliga") as RadLabel;
            RadLabel RcTasa = editItem.FindControl("TasaFact") as RadLabel;
            RadLabel Rcusd = editItem.FindControl("USD") as RadLabel;
            RadLabel RcValPrp = editItem.FindControl("SALDO_PROPIO") as RadLabel;

            string sDcto = wwValores["DOCUMENTO"].ToString();
            string sFact = wwValores["NUM_FAC"].ToString();
            string sLinea = wwValores["LNA"].ToString();
            decimal ValAbn = Convert.ToDecimal(wwValores["ABONOCOP"].ToString()); 
            decimal Valoblg = Convert.ToDecimal(RcCod.Text.ToString());
            decimal ValAbonousd = Convert.ToDecimal(wwValores["ABONOUSD"].ToString());
            decimal ValtasaULS = Convert.ToDecimal(wwValores["TASA_ULS"].ToString());
            decimal ValUSD = Convert.ToDecimal(Rcusd.Text.ToString());
            decimal Valtasafct = Convert.ToDecimal(RcTasa.Text.ToString());
            decimal ValPropio = Convert.ToDecimal(RcValPrp.Text.ToString());
            bool esabono = false;

            decimal xTocm = 0;
            decimal xvalOblg = 0;

            //decimal R_Abonousd = 0;
            decimal R_AbonoOblgcop = 0;

            decimal DifCambio = 0;
            //decimal txtValPrp = 0;
            object objgenerales = (object)Activator.CreateInstance(System.Reflection.Assembly.Load("Parametros").GetType("Parametros.Generales.IMPUESTO"));

            if (Session["DsCausales"] != null)
            {
                DsCausales = (DataSet)Session["DsCausales"];
            }

            DataRow[] rgbusca;

            int regs = DsCausales.Tables["CAUSALES"].Rows.Count;
            int witm = 0;
            if (regs > 0)
            {
                rgbusca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + sDcto.Trim() + "' AND NUMFAC='" + sFact.Trim() + "' AND LINEA='" + sLinea.Trim() + "'", "");
                witm = rgbusca.Length;
            }

            if (regs == 0 || witm == 0)
            {
                if (ValUSD != 0)
                {
                    xTocm = Math.Round(ValAbonousd * ValtasaULS, 0);
                    //xvalOblg = Math.Round(ValAbonousd * Valtasafct, 0);     // Comentariar este porque no siempre dda exacto los dolares * tasa al Valor de la Obligacion
                    xvalOblg = Valoblg;
                    DifCambio = 0;
                    //if (xTocm > xvalOblg)
                    //{
                    //    DifCambio = xvalOblg - xTocm;
                    //}
                    //else
                    //{
                    //    DifCambio = xTocm - xvalOblg;
                    //}

                    DifCambio = xvalOblg - xTocm;          //  Si la tasa de pago es menor a la factura, no validar solicto JULIETH

                    if (ValUSD != ValAbonousd)
                    {
                        esabono = true;
                        DifCambio = (Math.Round((ValAbonousd * Valtasafct), 0))- Math.Round((ValAbonousd * ValtasaULS), 0);
                        R_AbonoOblgcop = Math.Round((ValAbonousd * Valtasafct), 0);
                    }

                    if(DifCambio != 0)
                    {
                        //DifCambio = DifCambio * -1;

                        DataRow Dr = Descompone.Tables["CAUSAL"].NewRow();

                        Dr["CODCAUSA"] = "010";
                        Dr["VALPROPIO"] = 0;
                        Dr["VALOR"] = DifCambio;
                        Dr["DESCRIP"] = "DIFERENCIA EN CAMBIO";

                        Descompone.Tables["CAUSAL"].Rows.Add(Dr);
                    }
                }

                if (cboRTEFTE.SelectedValue != null && cboRTEFTE.SelectedValue != "" && ValPropio > 0)
                {
                    string[] wretenc = cboRTEFTE.Text.Split('-');
                    string wcodCausa = cboRTEFTE.SelectedValue.Trim();
                    decimal Porcret = Math.Round(Convert.ToDecimal(wretenc[2].ToString()) / 100, 2);
                    decimal valRet = 0;
                    if (ValPropio > 0)
                    {
                        valRet = Math.Round((ValPropio * Porcret), 0);

                        DataRow Dr = Descompone.Tables["CAUSAL"].NewRow();

                        Dr["CODCAUSA"] = wretenc[0].ToString();
                        Dr["VALPROPIO"] = 0;
                        Dr["VALOR"] = valRet;
                        Dr["DESCRIP"] = wretenc[1].ToString();

                        Descompone.Tables["CAUSAL"].Rows.Add(Dr);
                    }
                    else
                    {
                        valRet = Math.Round((Valoblg * Porcret), 0);

                        DataRow Dr = Descompone.Tables["CAUSAL"].NewRow();

                        Dr["CODCAUSA"] = wretenc[0].ToString();
                        Dr["VALPROPIO"] = 0;
                        Dr["VALOR"] = valRet;
                        Dr["DESCRIP"] = wretenc[1].ToString();

                        Descompone.Tables["CAUSAL"].Rows.Add(Dr);
                        
                    }
                }

                if (RadchkICA.Checked == true && ValPropio > 0)
                {


                    //string reteica = objgenerales.GetType().GetProperty("XPRETEICA" + persona.cod_ciudad).GetValue(objgenerales, null).ToString();
                    double reteica = Convert.ToDouble(objgenerales.GetType().GetProperty("XPRETEICABOG").GetValue(objgenerales, null).ToString());
                    double Porcret = reteica;
                    decimal valRet = 0;
                    if (ValPropio > 0)
                    {
                        valRet = Math.Round(Convert.ToDecimal(Convert.ToDouble(ValPropio) * Porcret), 0);

                        DataRow Dr = Descompone.Tables["CAUSAL"].NewRow();

                        Dr["CODCAUSA"] = "007";
                        Dr["VALPROPIO"] = 0;
                        Dr["VALOR"] = valRet;
                        Dr["DESCRIP"] = "RETEICA";

                        Descompone.Tables["CAUSAL"].Rows.Add(Dr);
                    }
                    else
                    {
                        valRet = Math.Round(Convert.ToDecimal(Convert.ToDouble(Valoblg) * Porcret), 0);

                        DataRow Dr = Descompone.Tables["CAUSAL"].NewRow();

                        Dr["CODCAUSA"] = "007";
                        Dr["VALPROPIO"] = 0;
                        Dr["VALOR"] = valRet;
                        Dr["DESCRIP"] = "RETEICA";

                        Descompone.Tables["CAUSAL"].Rows.Add(Dr);
                    }
                }

                if (RadchkIVA.Checked == true && ValPropio > 0)
                {
                    decimal WIva = Convert.ToDecimal(objgenerales.GetType().GetProperty("XPIVA").GetValue(objgenerales, null).ToString());
                    decimal reteiva = Convert.ToDecimal(objgenerales.GetType().GetProperty("XPRETEIVABOG").GetValue(objgenerales, null).ToString());
                    decimal valRet = 0;
                    decimal valIVA = 0;

                    if (ValPropio > 0)
                    {
                        valIVA = Math.Round((ValPropio * (WIva / 100)), 0);
                        valRet = Math.Round((valIVA * (reteiva / 100)), 0);

                        DataRow Dr = Descompone.Tables["CAUSAL"].NewRow();

                        Dr["CODCAUSA"] = "012";
                        Dr["VALPROPIO"] = 0;
                        Dr["VALOR"] = valRet;
                        Dr["DESCRIP"] = valRet;

                        Descompone.Tables["CAUSAL"].Rows.Add(Dr);
                    }
                    else
                    {
                        valIVA = Math.Round((Valoblg * (WIva / 100)), 0);
                        valRet = Math.Round((valIVA * (reteiva / 100)), 0);

                        DataRow Dr = Descompone.Tables["CAUSAL"].NewRow();

                        Dr["CODCAUSA"] = "012";
                        Dr["VALPROPIO"] = 0;
                        Dr["VALOR"] = valRet;
                        Dr["DESCRIP"] = valRet;

                        Descompone.Tables["CAUSAL"].Rows.Add(Dr);
                    }
                }

                DataRow[] rsum = Descompone.Tables["CAUSAL"].Select("CODCAUSA<>'010' AND CODCAUSA<>'001'", "");
                DataRow[] rtot = Descompone.Tables["CAUSAL"].Select("CODCAUSA='010'", "");
                DataRow[] rtotCMG = Descompone.Tables["CAUSAL"].Select("CODCAUSA='001'", "");

                decimal subtot = 0;
                decimal subDif = 0;
                decimal Totchmg = Math.Round(ValtasaULS * ValAbonousd,0);    // el valor de los dolares abonados por la tasa del dia
                //decimal Totchmg = ValAbn;
                decimal valdifer = 0;

                if (rsum.Length > 0)
                {
                    subtot = Convert.ToDecimal(Descompone.Tables["CAUSAL"].Compute("SUM(VALOR)", "CODCAUSA<>'010' and CODCAUSA<>'001'"));
                }

                if (rtot.Length > 0)
                {
                    subDif = Convert.ToDecimal(Descompone.Tables["CAUSAL"].Compute("SUM(VALOR)", "CODCAUSA='010'"));
                }

                if (ValUSD != 0)
                {
                    if(ValAbn != (Totchmg - subtot))
                    {
                        if(xTocm > 0)
                        {
                            valdifer = ValAbn - (xTocm - subtot);
                        }
                       else
                        {
                            valdifer = ValAbn - subtot;
                        }
                        valdifer = (valdifer * -1);
                    }
                    else if (Valoblg > ValAbn+ DifCambio)
                    {
                        valdifer = Valoblg - (ValAbn + subtot);
                    }
                    //else
                    //{
                    //    valdifer = (ValAbn + subtot) - Valoblg;
                    //}

                }
                else
                {
                    //if (Valoblg > ValAbn)
                    //{
                    //    valdifer = Valoblg - (ValAbn + subtot);
                    //}
                    //else
                    //{
                    //    valdifer = (ValAbn + subtot) - Valoblg;
                    //}
                    valdifer = Valoblg - (ValAbn + subtot);
                }

                decimal wwdif = Math.Abs(valdifer);

                //valdifer = (valdifer * -1);     // Multiplicar por -1 porque si es mayor la diferencia debe ser credito

                if (wwdif <= 20000 && wwdif > 0)
                {
                    DataRow Dr = Descompone.Tables["CAUSAL"].NewRow();

                    Dr["CODCAUSA"] = "001";
                    Dr["VALPROPIO"] = 0;
                    Dr["VALOR"] = valdifer;
                    Dr["DESCRIP"] = "CHEQUE MAL GIRADO";

                    Descompone.Tables["CAUSAL"].Rows.Add(Dr);
                    wwdif = 0;
                }

                int cuenta = Descompone.Tables["CAUSAL"].Rows.Count + 1;

                foreach (DataRow wr in Descompone.Tables["CAUSAL"].Rows)
                {
                    DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                    Arg["TIPDOC"] = cboDOCUMENTO.SelectedValue.Trim();
                    Arg["NUMDOC"] = 0;
                    Arg["TIPFAC"] = sDcto.Trim().ToUpper();
                    Arg["NUMFAC"] = sFact.Trim().ToUpper();
                    Arg["LINEA"] = sLinea.Trim().ToUpper();
                    Arg["CODCAUSA"] = wr["CODCAUSA"];
                    Arg["VALOR"] = wr["VALOR"];
                    Arg["NUM_ITEM"] = cuenta;
                    Arg["DESCRIP"] = wr["DESCRIP"];
                    Arg["ANULADO"] = 0;
                    if (wwdif != 0)
                    {
                        Arg["CODCAT"] = "DSC";
                    }
                    else
                    {
                        Arg["CODCAT"] = "";
                    }

                    DsCausales.Tables["CAUSALES"].Rows.Add(Arg);
                    cuenta++;
                }

                decimal total = 0;
                //decimal wdiferen = 0;
                total = Convert.ToDecimal(Cartera.Tables["OBLIGACION"].Compute("SUM(ABONOCOP)", "ABONOCOP <> 0"));
                //if(DsCausales.Tables[0].Rows.Count > 0)
                //{
                //    wdiferen = Convert.ToDecimal(DsCausales.Tables[0].Compute("SUM(VALOR)", "VALOR <> 0"));
                //}
                
                RtxnSubtotal.Value = Convert.ToDouble(total);
                RtxnDiferencia.Value = RtxnValor.Value - RtxnSubtotal.Value;
                Session["Cartera"] = Cartera;

                Session["DsCausales"] = DsCausales;
                
                Descompone.Clear();

                RdCausas.DataSource = DsCausales.Tables["CAUSALES"];
                RdCausas.DataBind();
                
            }

        }

        protected void RdCartera_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
            }

            if (e.Item is GridDataItem)
            {
                DataRow[] rgU;
                GridDataItem item = e.Item as GridDataItem;
                RadCheckBox box = (RadCheckBox)item.FindControl("Sel");
                RadLabel sDcto = (RadLabel)item.FindControl("TxtDocumento");
                RadLabel sFact = (RadLabel)item.FindControl("TxtNumfac");
                RadLabel sLinea = (RadLabel)item.FindControl("Linea");

                if (sDcto != null)
                {
                    rgU = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + sDcto.Text.Trim() + "' AND NUM_FAC='" + sFact.Text.Trim() + "' AND LNA='" + sLinea.Text.Trim() + "'", "");

                    if (rgU.Length > 0)
                    {
                        if (rgU[0]["ID"].Equals(1))
                        {
                            box.Checked = true;
                            item.BackColor = System.Drawing.Color.WhiteSmoke;
                        }
                        else
                        {
                            box.Checked = false;
                            item.BackColor = System.Drawing.Color.White;
                        }
                    }
                }
            }
        }

        protected void Sel_CheckedChanged(object sender, EventArgs e)
        {
            RadCheckBox box = (RadCheckBox)sender;
            GridDataItem item = (GridDataItem)box.NamingContainer;

            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
            }

            DataRow[] rgU;

            //string factura = Convert.ToString(item["FACTURA"].Text).Trim();
            //string tercero = Convert.ToString(item["TERCERO"].Text).Trim();

            RadLabel sDcto = (RadLabel)item.FindControl("TxtDocumento");
            RadLabel sFact = (RadLabel)item.FindControl("TxtNumfac");
            RadLabel sLinea = (RadLabel)item.FindControl("Linea");

            if (sDcto != null)
            {
                rgU = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + sDcto.Text.Trim() + "' AND NUM_FAC='" + sFact.Text.Trim() + "' AND LNA='" + sLinea.Text.Trim()+"'", "");

                if (rgU.Length > 0)
                {
                    if (box.Checked == true)
                    {
                        rgU[0]["ID"] = 1;
                    }
                    else
                    {
                        rgU[0]["ID"] = 0;
                    }
                }

                Session["Cartera"] = Cartera;
            }
        }
        protected void cboMonedaed_Init(object sender, EventArgs e)
        {

            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "select DISTINCT MONEDA from MON_CAMB ORDER BY 1 DESC";
            DtExterna.Clear();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
            combo.DataSource = DtExterna;
            combo.DataTextField = "MONEDA";
            combo.DataValueField = "MONEDA";
            combo.Font.Size = 8;
            combo.Font.Name = "Verdana";

            combo.DataBind();
        }

        protected void RdCartera_PreRender(object sender, EventArgs e)
        {
            RadGrid Rg = (RadGrid)sender;

            if (Session["Cartera"] != null)
                Cartera = (DataSet)Session["Cartera"];

            int cont = 0;
            foreach (GridDataItem item in Rg.Items)
            {
                DataRow dr = Cartera.Tables["OBLIGACION"].Rows[cont];

                RadComboBox RcCod = item.FindControl("cboMoneda") as RadComboBox;
                string wcodigo = Convert.ToString(dr["MONEDA"]);

                if (RcCod != null)
                {
                    string sqlSelectCommand = "select DISTINCT MONEDA from MON_CAMB WHERE MONEDA = '" + wcodigo + "'";

                    DataTable DtExterna = new DataTable();

                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    RcCod.ClearSelection();
                    RcCod.Items.Clear();
                    adapter.Fill(DtExterna);
                    RcCod.DataSource = DtExterna;
                    DataRow rg = DtExterna.Rows[0];
                    RcCod.DataTextField = "MONEDA";
                    RcCod.DataValueField = "MONEDA";
                    RcCod.DataBind();
                    RcCod.SelectedValue = wcodigo;
                    RcCod.Text = rg["MONEDA"].ToString().Trim();

                }
                cont++;
            }
        }

        protected void RadSalvarInfo_Click(object sender, EventArgs e)
        {
            int xmes = Rdfechaproceso.SelectedDate.Value.Date.Month;
            int xano = Rdfechaproceso.SelectedDate.Value.Date.Year;

            string wnumdoc = cboDOCUMENTO.SelectedValue.Trim().Substring(1, 1);
            string sqlSelectCommand = "select CERRADO = substring(ACT_PERIOD, " + xmes.ToString() + ", 1) from APL_EST1 where ANO = " + xano.ToString() ;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtPerCerrado = new DataTable();
            adapter.Fill(DtPerCerrado);
            DataRow xwr = DtPerCerrado.Rows[0];

            if (xwr["CERRADO"].ToString() == "N")
            {
                sqlSelectCommand = "select COD_CUENTA from TAB_BCOS where BCO_CODIGO = '" + cboBANCO.SelectedValue.Trim() + "'";

                adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                DataTable DTNomtabla = new DataTable();
                adapter.Fill(DTNomtabla);

                if (DTNomtabla.Rows.Count > 0)
                {
                    string NomDet = "";
                    DataRow RgBanco = DTNomtabla.Rows[0];
                    //NomDet = "DTCAU" + Rdfechaproceso.SelectedDate.Value.Year.ToString();
                    NomDet = "DTCAUSAL";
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

                    if (Session["Cartera"] != null)
                    {
                        Cartera = (DataSet)Session["Cartera"];
                    }

                    if (Session["DsCausales"] != null)
                    {
                        DsCausales = (DataSet)Session["DsCausales"];
                    }

                    DataRow[] Pagos = Cartera.Tables["OBLIGACION"].Select("ID = 1", "");
                    if (Pagos.Length > 0)
                    {
                        if (RtxnValor.Value > 0 && RtxnDiferencia.Value == 0)
                        {


                            sqlSelectCommand1 = "SELECT CONVERT(INT,DOC_NUMDOC) AS NUMERO  FROM DOCUMENT WHERE DOCUMENTO = '" + cboDOCUMENTO.SelectedValue.Trim() + "'";
                            adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                            adapter.SelectCommand.Connection.Open();
                            int ConsecG1 = Convert.ToInt32(adapter.SelectCommand.ExecuteScalar());
                            string Numdoc = Convert.ToString(ConsecG1);
                            adapter.SelectCommand.Connection.Close();
                            int cont = 1;
                            string lafecha = Rdfechaproceso.SelectedDate.Value.Year.ToString() + Rdfechaproceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + Rdfechaproceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

                            string sqlUpdateCommandDET = "INSERT INTO INGITDET(TIPDOC, NUMDOC, NUM_ITEM, CIT, DSCI, TRC, TIPFAC, NUMFAC, NEGOCIO, CNTR, VALOR, FECHA, TASA, USD, TERCERO," +
                                "LNA, RCL, CIUDAD, SUCURSAL, VALOR_REAL, MONEDA, CAUSAS, BL_ORIG, ANULADO, CODCAT, BL, FECHA_TASA, TASA_LNA, ESQ, BLOQUEAR) VALUES";
                            string CadValores = "";

                            foreach (DataRow RgP in Pagos)
                            {


                                if (CadValores.Length > 0)
                                    CadValores = CadValores + ",";

                                CadValores = CadValores + "('" + cboDOCUMENTO.SelectedValue.Trim() + "','" + Numdoc + "'," + cont.ToString() + ",'','PAGO OBLIGACION " + RgP["DOCUMENTO"] + " " + RgP["NUM_FAC"] + "','N','" +
                                    RgP["DOCUMENTO"].ToString().Trim() + "','" + RgP["NUM_FAC"].ToString().Trim() + "','" + RgP["FILE_NUM"].ToString().Trim() + "','NA'," + RgP["VALOR"].ToString().Trim() + ",'" + lafecha + "'," +
                                    RgP["TASA_ULS"].ToString().Trim() + "," + RgP["ABONOUSD"].ToString().Trim() + ",'" + cboTERCERO.SelectedValue.Trim() + "','" + RgP["LNA"].ToString().Trim() + "','NA','NA','NA'," +
                                    RgP["ABONOCOP"].ToString().Trim() + ",'" + RgP["MONEDA"].ToString().Trim() + "','NA','NA',0,'NA','NA','" + lafecha + "'," + RgP["TASA_FACT"].ToString().Trim() + ",'NA',0)";

                                cont++;
                            }
                            sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;                 // INSERTA EN INGITDET

                            if (DsCausales.Tables["CAUSALES"].Rows.Count > 0)
                            {
                                string sqlUpdateCommandaCAU = "INSERT INTO DTCAUSAL (TIPDOC, NUMDOC, TIPFAC, NUMFAC, CODCAUSA, VALOR, NUM_ITEM, DESCRIP, ANULADO, CODCAT, YEAR,FECHA,LINEA) VALUES";
                                string CadValCausas = "";

                                cont = 1;
                                foreach (DataRow rdr in DsCausales.Tables["CAUSALES"].Rows)
                                {

                                    if (CadValCausas.Length > 0)
                                        CadValCausas = CadValCausas + ",";

                                    CadValCausas = CadValCausas + "('" + cboDOCUMENTO.SelectedValue.Trim() + "','" + Numdoc + "','" + rdr["TIPFAC"].ToString().Trim() + "','" + rdr["NUMFAC"].ToString().Trim() + "','" +
                                        rdr["CODCAUSA"].ToString().Trim() + "'," + rdr["VALOR"].ToString().Trim() + "," + cont.ToString() + ",'" + rdr["DESCRIP"].ToString().Trim() + "',0,'NA'," + Rdfechaproceso.SelectedDate.Value.Year.ToString() + ",'" + lafecha + "','" + rdr["LINEA"].ToString().Trim() + "')";

                                    cont++;
                                }
                                sqlUpdateCommandaCAU = sqlUpdateCommandaCAU + CadValCausas;

                                sqlUpdateCommandDET = sqlUpdateCommandDET + " " + sqlUpdateCommandaCAU;
                            }

                            string sqlUpdateCommandaIGC = "INSERT INTO INGITCAB(TIPDOC, NUMDOC, FECDOC, AGT, CJA_CODIGO, COD_CUENTA, BCO_CODIGO, COD_CUENTB, BANCO, NO_TRAN, FOR_TRAN, CIUDAD, SUCURSAL, " +
                                "PREFIJO, CANCELA, ANULADO, CEN_COSTO, SUB_COSTO, TASA, CURRENCY, FEC_CONSIG, LNA, BLOQUEAR) VALUES";

                            string CadValIngc = "('" + cboDOCUMENTO.SelectedValue.Trim() + "','" + Numdoc + "','" + lafecha + "','" + cboTERCERO.SelectedValue.Trim() + "','NA','" + RgBanco["COD_CUENTA"].ToString().Trim() +
                                "','" + cboBANCO.SelectedValue.Trim() + "','NA','NA','NA'," + RtxnValor.Value.ToString().Trim() + ",'NA','NA','NA', 'NA', 0, 'NA', 'NA', 0, 'NA','" + lafecha + "', 'NA',0)";

                            sqlUpdateCommandDET = sqlUpdateCommandDET + " " + sqlUpdateCommandaIGC + CadValIngc;
                            sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + (Convert.ToInt32(Numdoc) + 1).ToString().Trim() + "' WHERE DOCUMENTO IN('R" + wnumdoc + "','U" + wnumdoc + "') SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = 'R1'";

                            string sqlTrans = @"BEGIN TRANSACTION
                        SET NOCOUNT off
                        BEGIN TRY  
                                " + sqlUpdateCommandDET + @"             
            			              COMMIT TRANSACTION
                            END TRY  
                        BEGIN CATCH 
                                           ROLLBACK TRANSACTION
                                SELECT ERROR_MESSAGE() AS ErrorNumber;
                        END CATCH ";

                            SqlConnection Connection = new SqlConnection();
                            Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                            SqlCommand Command = new SqlCommand(sqlTrans, Connection);
                            Command.CommandTimeout = 10;
                            string result = "";

                            if (Connection.State.Equals(ConnectionState.Closed))
                                Connection.Open();
                            Command.CommandText = sqlTrans;
                            Object resultadoEscalar = Command.ExecuteScalar();

                            if (resultadoEscalar != null)
                            {
                                result = resultadoEscalar.ToString();
                                Numdoc = Convert.ToString(ConsecG1);
                                RadNotification1.Show("El documento se grabo correctamente No. " + Numdoc);
                                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                                //ruta = ConfigurationManager.AppSettings["rutaserver"].ToString() + "/Reportes/ReportGen.aspx" + QueryStringparam + separam + "NReport=ModBanco.RpComrpobanteCheque";
                                Telerik.Reporting.Report Reporte1 = new ReportesCargo.ModBanco.Rp_RecibosCaja();

                                ReportProcessor reportProcessor = new ReportProcessor();
                                Telerik.Reporting.InstanceReportSource instanceReportSource = new Telerik.Reporting.InstanceReportSource();
                                Reporte1.ReportParameters[0].Value = cboDOCUMENTO.SelectedValue.Trim();
                                Reporte1.ReportParameters[1].Value = Numdoc;
                                Reporte1.ReportParameters[2].Value = empresa;
                                Reporte1.ReportParameters[3].Value = persona.usuario.Trim();

                                //Reporte1.ReportParameters[0].Value = empresa;
                                //Reporte1.ReportParameters[1].Value = persona.usuario.Trim();
                                //Reporte1.ReportParameters[2].Value = cboDOCUMENTO.SelectedValue.Trim();
                                //Reporte1.ReportParameters[3].Value = Numdoc;

                                instanceReportSource.ReportDocument = Reporte1;
                                RenderingResult ReciboPDF = reportProcessor.RenderReport("PDF", instanceReportSource, null);


                                string fileName = "RCAJA_" + cboDOCUMENTO.SelectedValue.Trim() + "_" + Numdoc + "." + ReciboPDF.Extension;

                                Response.Clear();
                                Response.ContentType = ReciboPDF.MimeType;
                                Response.Cache.SetCacheability(HttpCacheability.Private);
                                Response.Expires = -1;
                                Response.Buffer = true;

                                Response.AddHeader("Content-Disposition", string.Format("{0};FileName=\"{1}\"", "attachment", fileName));

                                Response.BinaryWrite(ReciboPDF.DocumentBytes);
                                Response.End();

                                limpiarDatos();
                            }
                            else
                            {
                                result = null;
                            }
                            Connection.Close();
                        }
                        else
                        {
                            RadNotification1.Show("El valor del pago no corresponde al total de la transaccion o existe una diferencia en los totales del pago  . !!!");
                        }
                    }
                    else
                    {
                        RadNotification1.Show("No ha seleccionado obligaciones a pagar . !!!");
                    }
                }
            }
            else
            {
                RadNotification1.Show("EL PERIODO ESTA CERRADO . !!!");
            }
        }



        protected void  cboCausaled_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;
            GridDataItem item = (GridDataItem)combo.NamingContainer;
            RadNumericTextBox wval = (RadNumericTextBox)item.FindControl("EdValCau");
            
            if (combo.SelectedValue != null)
            {
                if (WtxnValorUSD.Value > 0 && combo.SelectedValue == "010")
                {
                    if (combo.SelectedValue == "010")
                    {
                        decimal xTocm = Math.Round(Convert.ToDecimal(WtxnValorUSD.Value) * Convert.ToDecimal(txnValtasauls.Value),0);
                        decimal xvalOblg = Math.Round(Convert.ToDecimal(WtxnValorUSD.Value) * Convert.ToDecimal(txnFcttasa.Value), 0);
                        if (xTocm > xvalOblg)
                        {
                            wval.Value = Convert.ToDouble(xvalOblg - xTocm);
                        }
                        else
                        {
                            wval.Value = Convert.ToDouble(xTocm -xvalOblg);
                        }
                    }

                    //if (WtxnOblUSD.Value > WtxnValorUSD.Value)
                    //    wval.Value = Convert.ToDouble((Math.Round(Convert.ToDecimal(WtxnValorUSD.Value) * Convert.ToDecimal(txnValtasauls.Value), 0)) - (Math.Round(Convert.ToDecimal(WtxnValorUSD.Value) * Convert.ToDecimal(txnFcttasa.Value), 0)));
                    //else
                    //    wval.Value = Convert.ToDouble(Math.Round(Convert.ToDecimal(WtxnValorUSD.Value) * Convert.ToDecimal(txnValtasauls.Value), 0) - Convert.ToDecimal(txnValOblg.Value));
                }
            }
        }

        void limpiarDatos()
        {
            Cartera.Clear();
            Session["Cartera"] = null;
            RdCartera.DataSource = null;
            RdCartera.DataBind();
            DsCausales.Clear();
            Session["DsCausales"] = null;

            Descompone.Clear();
            Session["Descompone"] = null;

            RdCausas.DataSource = null;
            RdCausas.DataBind();
        }

        protected void cboTASA_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboTASA.SelectedValue != null)
            {
                if (Session["Cartera"] != null)
                {
                    Cartera = (DataSet)Session["Cartera"];
                    foreach (DataRow dr in Cartera.Tables[0].Rows)
                    {
                        dr["TASA_ULS"] = Convert.ToDecimal(cboTASA.SelectedValue.Trim());
                    }
                    Session["Cartera"]= Cartera;
                    RdCartera.DataSource = Cartera.Tables["OBLIGACION"];
                    RdCartera.DataBind();
                }
            }
        }


        //protected void RdCartera_PreRender(object sender, EventArgs e)
        //{
        //    RadAjaxManager manager = new RadAjaxManager();
        //    manager = RadAjaxManager.GetCurrent(Page);
        //    manager.AjaxSettings.Clear();

        //    RadGrid Rg = (RadGrid)sender;

        //    foreach (GridDataItem item in Rg.Items)
        //    {
        //        RadCheckBox RcCod = item.FindControl("Descomponer") as RadCheckBox;
        //        manager.AjaxSettings.AddAjaxSetting(RdCartera.MasterTableView, RcCod);
        //    }
        //}
    }
}