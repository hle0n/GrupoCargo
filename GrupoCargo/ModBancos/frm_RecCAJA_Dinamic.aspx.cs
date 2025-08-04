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
using System.Drawing;
using ReportesCargo.ModContab;
using ReportesCargo.ModBanco;

namespace GrupoCargo.ModBancos
{
    public partial class frm_RecCAJA_Dinamic : System.Web.UI.Page
    {
        string empresa = "";

        private GeneralDAO GenDAO = new GeneralDAO();
        DataSet Cartera = new DataSet();
        DataSet DsCausales = new DataSet();
        DataSet Descompone = new DataSet();
        DataTable DTIngitdet = new DataTable();
        DataTable DtDoblePago = new DataTable();
        DataTable Dtcausas = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            Cartera.Tables.Add("OBLIGACION");
            Cartera.Tables["OBLIGACION"].Columns.Add("ID", typeof(Int32));
            Cartera.Tables["OBLIGACION"].Columns.Add("DOCUMENTO", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("VAL_IVA", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("NUM_FAC", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("FECH_FAC", typeof(DateTime));
            Cartera.Tables["OBLIGACION"].Columns.Add("LNA", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("TERCERO", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("NUMERO_OBL", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("TIPO_PAGO", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("VCTO", typeof(DateTime));
            Cartera.Tables["OBLIGACION"].Columns.Add("TER_RAZONS", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("SALDO", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("USD", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("NOMRECARG", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("VALOR", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("TASA_FACT", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("TASA_LNA", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("ABONOUSD", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("ABONOCOP", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("MONEDA", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("COD_CUENTA", typeof(string));
            Cartera.Tables["OBLIGACION"].Columns.Add("PORCRET", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("VALORRET", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("VALORRETIVA", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("PORCRETICA", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("VALORRETICA", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("DIFERCAMBIO", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("OTROCAUSAL", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("VALORPAGADO", typeof(Decimal));
            Cartera.Tables["OBLIGACION"].Columns.Add("DIFERENCIA", typeof(Decimal));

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
            Descompone.Tables["CAUSAL"].Columns.Add("VALOR", typeof(Decimal));
            Descompone.Tables["CAUSAL"].Columns.Add("DESCRIP", typeof(string));

            //********************** Doblepago  *************
            DtDoblePago.Columns.Add("Codigo", typeof(string));
            DtDoblePago.Columns.Add("BL", typeof(string));
            DtDoblePago.Columns.Add("Cntr", typeof(string));
            DtDoblePago.Columns.Add("Documento", typeof(string));
            DtDoblePago.Columns.Add("Numero", typeof(string));
            DtDoblePago.Columns.Add("LNA", typeof(string));
            DtDoblePago.Columns.Add("Valor", typeof(Decimal));


            if (Session["empresa"] != null)
            {
                empresa = ((String)Session["empresa"]);
            }

            if (IsPostBack == true)
            {
                if (Session["Dtcausas"] != null)
                {
                    Dtcausas = (DataTable)Session["Dtcausas"];
                }
            }
            else
            {
                Session["Cartera"] = null;
                Session["DsCausales"] = null;
                Session["Descompone"] = null;
                Session["Dtcausas"] = null;
                Cartera.Clear();
                DsCausales.Clear();
                Descompone.Clear();

                rdpFechaProceso.SelectedDate = DateTime.Now;

                string sqlSelectCommand = "select a.codigo, (rtrim(a.codigo) + '-' + rtrim(a.descrip) + '-' + rtrim(c.cue_tasi_r)) as descrip from cuentas c,causas a where c.cod_cuenta like '135515%' and c.CUE_TERMIN = 'S' and c.cod_cuenta = a.CUENTADB  order by 1";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
                DataTable DTRtefte = new DataTable();
                adapter.Fill(DTRtefte);
                cboRTEFTE.DataSource = DTRtefte;
                cboRTEFTE.DataTextField = "DESCRIP";
                cboRTEFTE.DataValueField = "CODIGO";
                cboRTEFTE.DataBind();

                Dtcausas = GetData("SELECT '' AS CODIGO, ' Seleccione...' AS DESCRIP, '' AS CUENTADB, '' AS CUENTACR UNION select CODIGO, RTRIM(DESCRIP) AS DESCRIP, RTRIM(CUENTADB) AS CUENTADB, RTRIM(CUENTACR) AS CUENTACR from causas ORDER BY DESCRIP");
                Session["Dtcausas"] = Dtcausas;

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

        protected void cbolinea_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "SELECT LNA,NOL,RTRIM(LNA) + ' - ' + RTRIM(NOL) AS NOMBRE FROM LINEAMAR WHERE LNA LIKE '" + e.Text + "%' OR NOL LIKE '%" + e.Text + "%' ORDER BY NOL";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cbolinea.DataSource = DTLinea;
            cbolinea.DataTextField = "NOMBRE";
            cbolinea.DataValueField = "LNA";
            cbolinea.DataBind();
        }

         protected void cboCliente_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT RTRIM(TERCERO) TERCERO,RTRIM(TERCERO) + ' - ' + RTRIM(TER_RAZONS) AS NOMBRE FROM TERCEROS WHERE TERCERO LIKE '%" + e.Text + "%' OR TER_RAZONS LIKE '%" + e.Text + "%' ORDER BY TERCERO ";
            DataTable DTBanco = new DataTable();
            DTBanco = GetData(sqlSelectCommand);
            cboCliente.DataSource = DTBanco;
            cboCliente.DataTextField = "NOMBRE";
            cboCliente.DataValueField = "TERCERO";
            cboCliente.DataBind();
        }

        protected void cbomoneda_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {

            string sqlcomm = "SELECT DISTINCT RTRIM(MONEDA) AS MONEDA  FROM MON_CAMB ORDER BY MONEDA";
            cbomoneda.DataSource = GetData(sqlcomm);
            cbomoneda.DataTextField = "MONEDA";
            cbomoneda.DataValueField = "MONEDA";
            cbomoneda.Font.Size = 8;
            cbomoneda.Font.Name = "Tahoma";
            cbomoneda.DataBind();

        }

        protected void cbomoneda_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cbomoneda.SelectedValue != null && cbomoneda.SelectedValue != "")
            {
                cboTASA.DataSource = null;
                string sqlcomm = "SELECT MCB_VALOR, CONVERT(varchar(12), MCB_VALOR) + ' - ' + CONVERT(CHAR(12), MCB_FECHA) as info FROM MON_CAMB WHERE MONEDA = '" + cbomoneda.SelectedValue.Trim() + "' ORDER BY MCB_FECHA DESC";
                cboTASA.DataSource = GetData(sqlcomm);
                cboTASA.DataTextField = "info";
                cboTASA.DataValueField = "MCB_VALOR";
                cboTASA.Font.Size = 8;
                cboTASA.Font.Name = "Tahoma";
                cboTASA.DataBind();
            }
        }


        protected void cboBanco_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT RTRIM(BCO_CODIGO) + ' - ' + RTRIM(COD_CUENTA) as BCO_CODIGO,RTRIM(BCO_CODIGO) + ' - ' + RTRIM(BCO_NOMBRE) AS NOMBRE, BCO_NOMBRE FROM TAB_BCOS WHERE BCO_CODIGO LIKE '%" + e.Text + "%' OR BCO_NOMBRE LIKE '%" + e.Text + "%' ORDER BY BCO_NOMBRE ";
            DataTable DTBanco = new DataTable();
            DTBanco = GetData(sqlSelectCommand);
            cboBanco.DataSource = DTBanco;
            cboBanco.DataTextField = "NOMBRE";
            cboBanco.DataValueField = "BCO_CODIGO";
            cboBanco.DataBind();
        }

        /// <summary>
        /// Listener de cambio de seleccion del combo banco
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void cboBanco_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            try
            {
                string seleccion = cboBanco.SelectedValue;
                if (seleccion.Equals(string.Empty))
                {
                    RadNotificationMensajes.Show("El banco ingresado no existe");
                    cboBanco.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show("Error: " + ex.Message);
            }
        }

 
        protected void cboCpto_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox cboCpto = (sender as RadComboBox);

            string sqlSelectCommand = "SELECT CIT AS CODIGO,(RTRIM(CIT) + ' - ' + RTRIM(DSC)) AS DESCRIP FROM ITEM_CAB WHERE CIT LIKE '%" + e.Text + "%' OR  DSC LIKE '%" + e.Text + "%'";
            DataTable DtExterna = new DataTable();
            DtExterna = GetData(sqlSelectCommand);

            cboCpto.ClearSelection();
            cboCpto.Items.Clear();
            cboCpto.DataSource = DtExterna;
            cboCpto.DataTextField = "DESCRIP";
            cboCpto.DataValueField = "CODIGO";
            cboCpto.DataBind();
        }

        protected void cboPuerto_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "select rtrim(SUCURSAL) SUCURSAL,DESCRIP from sucursal WHERE DESCRIP LIKE '%" + e.Text + "%' OR  SUCURSAL LIKE '%" + e.Text + "%' ORDER BY DESCRIP ";
            DataTable DtExterna = new DataTable();
            DtExterna = GetData(sqlSelectCommand);

            cboPuerto.ClearSelection();
            cboPuerto.Items.Clear();
            cboPuerto.DataSource = DtExterna;
            cboPuerto.DataTextField = "DESCRIP";
            cboPuerto.DataValueField = "SUCURSAL";
            cboPuerto.DataBind();
        }

        protected void Sel_CheckedChanged(object sender, EventArgs e)
        {
            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
            }

            GridView grid = ((GridView)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer);

            System.Web.UI.WebControls.CheckBox box = (System.Web.UI.WebControls.CheckBox)sender;

            string Dcto = Convert.ToString(grid.DataKeys[row.RowIndex].Values["DOCUMENTO"]);
            string Numfac = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_FAC"]);

            DataRow[] rg = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + Dcto + "' AND NUM_FAC='" + Numfac + "'", "");
            if (rg.Length > 0)
            {

                if (box.Checked == true)
                {
                    rg[0]["ID"] = 1;
                    //row.BackColor = Color.FromArgb(106, 174, 144);
                    //row.ForeColor = Color.White;
                }
                else
                {
                    rg[0]["ID"] = 0;
                    //row.ForeColor = grid.ForeColor;
                    //row.BackColor = grid.BackColor;
                }
                Session["Cartera"] = Cartera;
            }

        }


        protected void btnGrabar_Click(object sender, EventArgs e)
        {
            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
            }

            if (Session["Dtcausas"] != null)
            {
                Dtcausas = (DataTable)Session["Dtcausas"];
            }

            if (Session["DsCausales"] != null)
            {
                DsCausales = (DataSet)Session["DsCausales"];
            }
            int xmes = rdpFechaProceso.SelectedDate.Value.Date.Month;
            int xano = rdpFechaProceso.SelectedDate.Value.Date.Year;
            DTIngitdet.Clear();
            string sqlSelectCommand = "select CERRADO = substring(ACT_PERIOD, " + xmes.ToString() + ", 1) from APL_EST1 where ANO = " + xano.ToString();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
            DataTable DtPerCerrado = new DataTable();
            adapter.Fill(DtPerCerrado);
            DataRow xwr = DtPerCerrado.Rows[0];

            if (xwr["CERRADO"].ToString() == "N")
            {

                if (cboBanco.SelectedValue != "" && cboBanco.SelectedValue != null)
                {
                    string[] codctaBco = cboBanco.SelectedValue.Trim().Split('-');
                    string wdocum = "";
                    string wdocUSD = "";

                    DTIngitdet.Clear();

                    switch (cboPuerto.SelectedValue.Trim())
                    {
                        case "BOG":
                            wdocum = "R1";
                            wdocUSD = "U1";
                            break;
                        case "MED":
                            wdocum = "R2";
                            wdocUSD = "U2";
                            break;
                        case "CTG":
                            wdocum = "R3";
                            wdocUSD = "U3";
                            break;
                        case "BRQ":
                            wdocum = "R4";
                            wdocUSD = "U4";
                            break;
                        case "BAQ":
                            wdocum = "R4";
                            wdocUSD = "U4";
                            break;
                        case "SMA":
                            wdocum = "R5";
                            wdocUSD = "U5";
                            break;
                        case "CAL":
                            wdocum = "R6";
                            wdocUSD = "U6";
                            break;
                        case "BUN":
                            wdocum = "R7";
                            wdocUSD = "U7";
                            break;
                    }

                    string sqlSelectCommand1 = "SELECT * FROM INGITCAB WHERE 1=2 ";
                    adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
                    adapter.SelectCommand.Connection.Open();
                    DataTable DTIngitcab = new DataTable();
                    adapter.Fill(DTIngitcab);

                    sqlSelectCommand1 = "SELECT * FROM INGITDET WHERE 1=2 ";
                    adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
                    adapter.SelectCommand.Connection.Open();
                    adapter.Fill(DTIngitdet);

                    sqlSelectCommand1 = "SELECT CONVERT(INT,DOC_NUMDOC) AS NUMERO  FROM DOCUMENT WHERE DOCUMENTO = '" + wdocum + "'";
                    adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
                    adapter.SelectCommand.Connection.Open();
                    int ConsecG1 = Convert.ToInt32(adapter.SelectCommand.ExecuteScalar());
                    string Numdoc = Convert.ToString(ConsecG1);
                    adapter.SelectCommand.Connection.Close();

                    if (RdCartera.Rows.Count > 0)
                    {
                        int cuenta = 1;
                        int nitem = 1;
                        decimal Subtotal = 0;
                        foreach (GridViewRow row in RdCartera.Rows)
                        {
                            System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("Sel");
                            if (wchkSel.Checked == true)
                            {
                                System.Web.UI.WebControls.TextBox latasa = (System.Web.UI.WebControls.TextBox)row.FindControl("Tasalna");
                                System.Web.UI.WebControls.TextBox wvalusd = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonousd");
                                System.Web.UI.WebControls.TextBox wvalcop = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonocop");
                                System.Web.UI.WebControls.TextBox wvalRetFte = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteFte");
                                System.Web.UI.WebControls.TextBox wDifCambio = (System.Web.UI.WebControls.TextBox)row.FindControl("DifCambio");
                                System.Web.UI.WebControls.TextBox wValRteIVA = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteIVA");
                                System.Web.UI.WebControls.TextBox wValRteICA = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRetICA");
                                System.Web.UI.WebControls.TextBox wValOtrCausal = (System.Web.UI.WebControls.TextBox)row.FindControl("ValOtrCausal");
                                System.Web.UI.WebControls.TextBox wVrPagado = (System.Web.UI.WebControls.TextBox)row.FindControl("VrPagado");
                                System.Web.UI.WebControls.TextBox wDiferencia = (System.Web.UI.WebControls.TextBox)row.FindControl("Diferencia");
                                System.Web.UI.WebControls.DropDownList cboOtrC = (System.Web.UI.WebControls.DropDownList)row.FindControl("drpCausas");

                                decimal valusd = Convert.ToDecimal(wvalusd.Text);
                                decimal valcop = Convert.ToDecimal(wvalcop.Text);
                                decimal valRetFte = Convert.ToDecimal(wvalRetFte.Text);
                                decimal valDifCambio = Convert.ToDecimal(wDifCambio.Text);
                                decimal valRteIVA = Convert.ToDecimal(wValRteIVA.Text);
                                decimal valRteICA = Convert.ToDecimal(wValRteICA.Text);
                                decimal valOtrCausal = Convert.ToDecimal(wValOtrCausal.Text);
                                decimal valVrPagado = Convert.ToDecimal(wVrPagado.Text);
                                decimal wvaltasalna = Convert.ToDecimal(latasa.Text);
                                decimal difer = Convert.ToDecimal(wDiferencia.Text);

                                Subtotal = Subtotal + valVrPagado;
                                string Dcto = Convert.ToString(RdCartera.DataKeys[row.RowIndex].Values["DOCUMENTO"]);
                                string Numfac = Convert.ToString(RdCartera.DataKeys[row.RowIndex].Values["NUM_FAC"]);

                                DataRow[] rg = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + Dcto + "' AND NUM_FAC='" + Numfac + "'", "");
                                if (rg.Length > 0)
                                {
                                    string codcausa = "";
                                    string sCodCta = "";


                                    if (valOtrCausal != 0)
                                    {
                                        codcausa = cboOtrC.SelectedValue.Trim();
                                        DataRow[] rgC = Dtcausas.Select("CODIGO='" + codcausa + "'", "");
                                        sCodCta = Convert.ToString(rgC[0]["CUENTADB"]);

                                        DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                                        Arg["TIPDOC"] = "R1";
                                        Arg["NUMDOC"] = 0;
                                        Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                                        Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                                        Arg["LINEA"] = rg[0]["LNA"];
                                        Arg["CODCAUSA"] = codcausa;
                                        Arg["NUM_ITEM"] = 1;
                                        Arg["DESCRIP"] = cboOtrC.SelectedItem.Text.Trim();
                                        Arg["ANULADO"] = 0;
                                        //Arg["CODCAT"] = sCodCta;
                                        Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                                        Arg["VALOR"] = valOtrCausal;

                                        DsCausales.Tables["CAUSALES"].Rows.Add(Arg);
                                        cuenta++;
                                    }

                                    if (difer != 0)
                                    {
                                        DataRow[] rgC = Dtcausas.Select("CODIGO='001'", "");
                                        string sCodCtaD = Convert.ToString(rgC[0]["CUENTADB"]);
                                        string sCodCtaC = Convert.ToString(rgC[0]["CUENTACR"]);

                                        DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                                        Arg["TIPDOC"] = "R1";
                                        Arg["NUMDOC"] = 0;
                                        Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                                        Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                                        Arg["LINEA"] = rg[0]["LNA"];
                                        Arg["CODCAUSA"] = "001";
                                        Arg["NUM_ITEM"] = 1;
                                        Arg["DESCRIP"] = "CHEQUE MAL GIRADO";
                                        Arg["ANULADO"] = 0;
                                        //Arg["CODCAT"] = difer > 0 ? sCodCtaC : sCodCtaD;
                                        Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                                        Arg["VALOR"] = difer;

                                        DsCausales.Tables["CAUSALES"].Rows.Add(Arg);
                                        cuenta++;
                                    }
                                }

                                DataRow rging = DTIngitdet.NewRow();
                                rging["TIPDOC"] = wdocum;
                                rging["NUMDOC"] = Numdoc;
                                rging["NUM_ITEM"] = nitem;
                                rging["CIT"] = "";
                                rging["DSCI"] = "PAGO OBLIGACION " + Dcto + "-" + Numfac;
                                rging["TRC"] = "";
                                rging["TIPFAC"] = Dcto;
                                rging["NUMFAC"] = Numfac;
                                rging["NEGOCIO"] = "";
                                rging["CNTR"] = "";
                                rging["VALOR"] = valcop;
                                rging["FECHA"] = rdpFechaProceso.SelectedDate;
                                rging["TASA"] = Convert.ToDecimal(rg[0]["TASA_FACT"]);
                                rging["TASA_LNA"] = wvaltasalna;
                                rging["USD"] = valusd;
                                rging["TERCERO"] = cboCliente.SelectedValue.Trim();
                                rging["CODCAT"] = "";
                                rging["LNA"] = rg[0]["LNA"];
                                rging["RCL"] = "";
                                rging["CIUDAD"] = cboPuerto.SelectedValue.Trim();
                                rging["SUCURSAL"] = cboPuerto.SelectedValue.Trim();
                                rging["VALOR_REAL"] = valVrPagado;
                                rging["MONEDA"] = cbomoneda.SelectedValue.Trim();
                                rging["CAUSAS"] = rg[0]["COD_CUENTA"];
                                rging["BL_ORIG"] = "";
                                rging["ANULADO"] = 0;
                                rging["FECHA_TASA"] = rdpFechaProceso.SelectedDate;
                                rging["BLOQUEAR"] = 0;

                                DTIngitdet.Rows.Add(rging);
                                nitem++;

                            }
                        }

                        foreach (DataRow rs in DsCausales.Tables["CAUSALES"].Rows)
                        {
                            rs["NUM_ITEM"] = cuenta;
                            cuenta++;
                        }

                        if (Subtotal == Convert.ToDecimal(txtDeposito.Text))
                        {
                            string lafecha = rdpFechaProceso.SelectedDate.Value.Year.ToString() + rdpFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + rdpFechaProceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
                            string fechaConsigna = RdFechaConsigna.SelectedDate.Value.Year.ToString() + RdFechaConsigna.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + RdFechaConsigna.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

                            if (DTIngitdet.Rows.Count > 0)
                            {
                                if (Convert.ToDecimal(txtDeposito.Text) > 0 && Convert.ToDecimal(txtDiferenciaTotal.Text) == 0)
                                {

                                    string sqlUpdateCommandDET = "INSERT INTO INGITDET(TIPDOC,NUMDOC,NUM_ITEM,CIT,DSCI,TRC,TIPFAC,NUMFAC,NEGOCIO,CNTR,VALOR,FECHA,TASA,TASA_LNA,USD,TERCERO,CODCAT," +
                                                                                        "LNA,RCL,CIUDAD,SUCURSAL,VALOR_REAL,MONEDA,CAUSAS,BL_ORIG,ANULADO,FECHA_TASA,BLOQUEAR) VALUES";
                                    string CadValores = "";

                                    foreach (DataRow RgP in DTIngitdet.Rows)
                                    {
                                        if (CadValores.Length > 0)
                                            CadValores = CadValores + ",";

                                        CadValores = CadValores + "('" + wdocum + "','" + Numdoc + "'," + RgP["NUM_ITEM"].ToString().Trim() + ",'" + RgP["CIT"].ToString().Trim() +
                                            "','PAGO OBLIGACION " + RgP["TIPFAC"] + " " + RgP["NUMFAC"] + "','N','" + RgP["TIPFAC"].ToString().Trim() + "','" + RgP["NUMFAC"].ToString().Trim() +
                                            "','" + RgP["NEGOCIO"].ToString().Trim() + "','" + RgP["CNTR"].ToString().Trim() + "'," + RgP["VALOR"].ToString().Trim() + ",'" + lafecha + "'," +
                                            RgP["TASA"].ToString().Trim() + "," + RgP["TASA_LNA"].ToString().Trim() + "," + RgP["USD"].ToString().Trim() + ",'" + RgP["TERCERO"].ToString().Trim() +
                                            "','" + RgP["CODCAT"].ToString().Trim() + "','" + RgP["LNA"].ToString().Trim() + "','" + RgP["RCL"].ToString().Trim() + "','" + RgP["CIUDAD"].ToString().Trim() +
                                            "','" + RgP["SUCURSAL"].ToString().Trim() + "'," + RgP["VALOR_REAL"].ToString().Trim() + ",'" + RgP["MONEDA"].ToString().Trim() +
                                            "','" + RgP["CAUSAS"].ToString().Trim() + "','" + RgP["BL_ORIG"].ToString().Trim() + "',0,'" + lafecha + "',0)";
                                    }
                                    sqlUpdateCommandDET = sqlUpdateCommandDET + CadValores;                 // INSERTA EN INGITDET

                                    if (DsCausales.Tables["CAUSALES"].Rows.Count > 0)
                                    {
                                        string sqlUpdateCommandaCAU = "INSERT INTO DTCAUSAL (TIPDOC, NUMDOC, TIPFAC, NUMFAC, CODCAUSA, VALOR, NUM_ITEM, DESCRIP, ANULADO, CODCAT, YEAR,FECHA,LINEA) VALUES";
                                        string CadValCausas = "";

                                        int cont = 1;
                                        foreach (DataRow rdr in DsCausales.Tables["CAUSALES"].Rows)
                                        {

                                            if (CadValCausas.Length > 0)
                                                CadValCausas = CadValCausas + ",";

                                            CadValCausas = CadValCausas + "('" + wdocum + "','" + Numdoc + "','" + rdr["TIPFAC"].ToString().Trim() + "','" + rdr["NUMFAC"].ToString().Trim() + "','" +
                                                rdr["CODCAUSA"].ToString().Trim() + "'," + rdr["VALOR"].ToString().Trim() + "," + cont.ToString() + ",'" + rdr["DESCRIP"].ToString().Trim() + "',0,'" +
                                                rdr["CODCAT"].ToString().Trim() + "'," + rdpFechaProceso.SelectedDate.Value.Year.ToString() + ",'" + lafecha + "','" + rdr["LINEA"].ToString().Trim() + "')";

                                            cont++;
                                        }
                                        sqlUpdateCommandaCAU = sqlUpdateCommandaCAU + CadValCausas;

                                        sqlUpdateCommandDET = sqlUpdateCommandDET + " " + sqlUpdateCommandaCAU;
                                    }

                                    string[] codbco = cboBanco.SelectedValue.Trim().Split('-');
                                    string sqlUpdateCommandaIGC = "INSERT INTO INGITCAB(TIPDOC, NUMDOC, FECDOC, AGT, CJA_CODIGO, COD_CUENTA, BCO_CODIGO, COD_CUENTB, BANCO, NO_TRAN, FOR_TRAN, CIUDAD, SUCURSAL, " +
                                        "PREFIJO, CANCELA, ANULADO, CEN_COSTO, SUB_COSTO, FEC_CONSIG, LNA, BLOQUEAR) VALUES";
                                    string CadValIngc = "('" + wdocum + "','" + Numdoc + "','" + lafecha + "','" + cboCliente.SelectedValue.Trim() + "','NA','" + codbco[1].Trim() +
                                        "','" + codbco[0].Trim() + "','NA','NA','NA'," + txtDeposito.Text.Trim() + ",'NA','NA','NA', 'NA', 0, '01', 'NA','" + fechaConsigna + "', '" + cbolinea.SelectedValue.Trim() + "',0)";

                                    sqlUpdateCommandDET = sqlUpdateCommandDET + " " + sqlUpdateCommandaIGC + CadValIngc;
                                    sqlUpdateCommandDET = sqlUpdateCommandDET + " UPDATE DOCUMENT SET DOC_NUMDOC = '" + (Convert.ToInt32(Numdoc) + 1).ToString().Trim() + "' WHERE DOCUMENTO IN('" + wdocum + "','" + wdocUSD + "') SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = '" + wdocum + "'";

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
                                    Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString;
                                    SqlCommand Command = new SqlCommand(sqlTrans, Connection);
                                    Command.CommandTimeout = 60000;
                                    string result = "";

                                    if (Connection.State.Equals(ConnectionState.Closed))
                                        Connection.Open();
                                    Command.CommandText = sqlTrans;
                                    Object resultadoEscalar = Command.ExecuteScalar();

                                    Connection.Close();

                                    if (resultadoEscalar != null)
                                    {

                                        limpiarDatos();

                                        result = resultadoEscalar.ToString();
                                        Numdoc = Convert.ToString(ConsecG1);
                                        //RadNotificationMensajes.Show("El documento se grabo correctamente No. " + Numdoc);
                                        UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

                                        string wfecha = rdpFechaProceso.SelectedDate.Value.Year.ToString() + "/" + rdpFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + "/" + rdpFechaProceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');
                                        var reportContable = new Telerik.ReportViewer.Html5.WebForms.ReportSource();

                                        reportContable.IdentifierType = IdentifierType.TypeReportSource;
                                        reportContable.Identifier = typeof(Rep_DctoContable).AssemblyQualifiedName;

                                        reportContable.Parameters.Add("Dcto", wdocum);
                                        reportContable.Parameters.Add("Numero", Numdoc);
                                        reportContable.Parameters.Add("fecha", wfecha);
                                        reportContable.Parameters.Add("empresa", empresa);
                                        ReportViewer1.ReportSource = reportContable;
                                        ReportViewer1.DataBind();
                                        ReportViewer1.Visible = true;


                                        var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                                        reportSource.IdentifierType = IdentifierType.TypeReportSource;
                                        reportSource.Identifier = typeof(Rp_RecibosCaja).AssemblyQualifiedName;

                                        Telerik.Reporting.Report Reporte1 = new Rp_RecibosCaja();

                                        ReportProcessor reportProcessor = new ReportProcessor();
                                        Telerik.Reporting.InstanceReportSource instanceReportSource = new Telerik.Reporting.InstanceReportSource();
                                        Reporte1.ReportParameters[0].Value = wdocum;
                                        Reporte1.ReportParameters[1].Value = Numdoc;
                                        Reporte1.ReportParameters[2].Value = empresa;
                                        Reporte1.ReportParameters[3].Value = persona.usuario.Trim();

                                        instanceReportSource.ReportDocument = Reporte1;
                                        RenderingResult ReciboPDF = reportProcessor.RenderReport("PDF", instanceReportSource, null);

                                        string fileName = "RCAJA_" + wdocum + "_" + Numdoc + "." + ReciboPDF.Extension;

                                        Response.Clear();
                                        Response.ContentType = ReciboPDF.MimeType;
                                        Response.Cache.SetCacheability(HttpCacheability.Private);
                                        Response.Expires = -1;
                                        Response.Buffer = true;
                                        Response.AddHeader("Content-Disposition", string.Format("{0};FileName=\"{1}\"", "attachment", fileName));
                                        Response.BinaryWrite(ReciboPDF.DocumentBytes);
                                        Response.End();

                                    }
                                    else
                                    {
                                        result = null;
                                    }

                                }
                                else
                                {
                                    RadNotificationMensajes.Show("El valor del pago no corresponde al total de la transaccion o existe una diferencia en los totales del pago  . !!!");
                                }
                            }
                            else
                            {
                                RadNotificationMensajes.Show("No ha seleccionado obligaciones a pagar . !!!");
                            }
                        }
                        else
                        {
                            decimal ladif = Convert.ToDecimal(txtDeposito.Text) - Subtotal;
                            txtDiferenciaTotal.Value = Convert.ToDouble(ladif);
                            RadNotificationMensajes.Show("NO COINCIDE el valor de los conceptos con el Deposito");
                        }
                    }
                }
            }
            else
            {
                RadNotificationMensajes.Show("EL PERIODO ESTA CERRADO . !!!");
            }
        }

        void limpiarDatos()
        {
            DTIngitdet.Clear();
            Cartera.Clear();
            Session["DTIngitdet"] = null;
            RdCartera.DataSource = null;
            RdCartera.DataBind();

            DsCausales.Clear();
            Session["DsCausales"] = null;

            Descompone.Clear();
            Session["RdCartera"] = null;
            RdCartera.DataSource = null;
            RdCartera.DataBind();


        }

        protected void cboCausaled_Init(object sender, EventArgs e)
        {

            RadComboBox combo = (RadComboBox)sender;

            if (Session["Dtcausas"] != null)
            {
                Dtcausas = (DataTable)Session["Dtcausas"];
            }

            combo.DataSource = Dtcausas;
            combo.DataTextField = "DESCRIP";
            combo.DataValueField = "CODIGO";
            combo.Font.Size = 8;
            combo.Font.Name = "Verdana";

            combo.DataBind();

        }

        protected void cboTASA_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboTASA.SelectedValue != null)
            {
                CargarInformacion();
            }
        }

        protected void cboTASA_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlcomm = "SELECT TOP 20 MCB_VALOR, CONVERT(varchar(12), MCB_VALOR) + ' - ' + CONVERT(CHAR(12), MCB_FECHA) as info FROM MON_CAMB WHERE MONEDA = '" + cbomoneda.SelectedValue.Trim() + "' AND CONVERT(VARCHAR(20),MCB_VALOR) LIKE '" + e.Text + "%' ORDER BY MCB_FECHA DESC";
            cboTASA.DataSource = GetData(sqlcomm);
            cboTASA.DataTextField = "info";
            cboTASA.DataValueField = "MCB_VALOR";
            cboTASA.Font.Size = 8;
            cboTASA.Font.Name = "Tahoma";
            cboTASA.DataBind();
        }

        protected void Abonousd_TextChanged(object sender, EventArgs e)
        {
            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
            }

            decimal DiferCmb = 0;

            System.Web.UI.WebControls.TextBox wvalusd = (System.Web.UI.WebControls.TextBox)sender;
            decimal valusd = Convert.ToDecimal(wvalusd.Text);

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            Decimal Vlorgusd = Convert.ToDecimal(row.Cells[5].Text);
            Decimal VltasaFct = Convert.ToDecimal(row.Cells[3].Text);

            int pos = row.RowIndex;
            System.Web.UI.WebControls.TextBox latasa = (System.Web.UI.WebControls.TextBox)row.FindControl("Tasalna");
            System.Web.UI.WebControls.TextBox wvalcop = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonocop");
            //TextBox wPrcRetFte = (TextBox)row.FindControl("PrcRetFte");
            System.Web.UI.WebControls.TextBox wvalRetFte = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteFte");
            System.Web.UI.WebControls.TextBox wvalRetIVA = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteIVA");
            System.Web.UI.WebControls.TextBox wvalRetICA = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRetICA");
            System.Web.UI.WebControls.TextBox wDifCambio = (System.Web.UI.WebControls.TextBox)row.FindControl("DifCambio");
            System.Web.UI.WebControls.TextBox wValOtrCausal = (System.Web.UI.WebControls.TextBox)row.FindControl("ValOtrCausal");
            System.Web.UI.WebControls.TextBox wVrPagado = (System.Web.UI.WebControls.TextBox)row.FindControl("VrPagado");

            decimal valcop = Convert.ToDecimal(wvalcop.Text);
            decimal valRetFte = Convert.ToDecimal(wvalRetFte.Text);
            decimal valDifCambio = Convert.ToDecimal(wDifCambio.Text);
            decimal valRteIVA = Convert.ToDecimal(wvalRetIVA.Text);
            decimal valRteICA = Convert.ToDecimal(wvalRetICA.Text);
            decimal valOtrCausal = Convert.ToDecimal(wValOtrCausal.Text);
            decimal valVrPagado = Convert.ToDecimal(wVrPagado.Text);
            decimal wvaltasalna = Convert.ToDecimal(latasa.Text);

            //string Dcto = Convert.ToString(row["DOCUMENTO"]);
            //decimal tasafct = Convert.ToDecimal(row["TASA_FACT"]);

            decimal valret = 0;

            string Dcto = Convert.ToString(grid.DataKeys[row.RowIndex].Values["DOCUMENTO"]);
            string Numfac = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_FAC"]);

            DataRow[] rg = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + Dcto + "' AND NUM_FAC='" + Numfac + "'", "");

            if (rg.Length > 0)
            {
                if (Session["DsCausales"] != null)
                {
                    DsCausales = (DataSet)Session["DsCausales"];
                }
                string wTasaFac = row.Cells[3].Text;        // Cualquiera de las dos opciones de tasa funciona
                decimal tasaFac = Convert.ToDecimal(rg[0]["TASA_FACT"]);
                decimal valiva = Convert.ToDecimal(rg[0]["VAL_IVA"]);
                decimal xxvalusd = Convert.ToDecimal(rg[0]["USD"]);
                
                decimal wvalpropio = Convert.ToDecimal(rg[0]["VALPROPIO"]);

                if (Vlorgusd == valusd)
                {
                    valcop = Convert.ToDecimal(rg[0]["VALOR"]);
                }
                else
                {
                    valcop = Math.Round(valusd * tasaFac, 0);
                }
                
                wvalcop.Text = valcop.ToString("0.00");

                DiferCmb = valcop - Math.Round((valusd * wvaltasalna), 0);
                wDifCambio.Text = DiferCmb.ToString("0.00");
                valDifCambio = DiferCmb;

                if (DiferCmb != 0)
                {
                    bool ingresar = false;
                    if (DsCausales.Tables["CAUSALES"].Rows.Count == 0)
                    {
                        ingresar = true;
                    }
                    else
                    {
                        DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='010'", "");
                        if (busca.Length == 0)
                        {
                            ingresar = true;
                        }
                    }

                    if (ingresar)
                    {
                        DataRow[] rgC = Dtcausas.Select("CODIGO='010'", "");
                        string sCodCtaD = Convert.ToString(rgC[0]["CUENTADB"]);
                        string sCodCtaC = Convert.ToString(rgC[0]["CUENTACR"]);

                        DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                        Arg["TIPDOC"] = "R1";
                        Arg["NUMDOC"] = 0;
                        Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                        Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                        Arg["LINEA"] = rg[0]["LNA"];
                        Arg["CODCAUSA"] = "010";
                        Arg["NUM_ITEM"] = 1;
                        Arg["DESCRIP"] = "DIFERENCIA EN CAMBIO";
                        Arg["ANULADO"] = 0;
                        //Arg["CODCAT"] = DiferCmb < 0 ? sCodCtaC : sCodCtaD;
                        Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                        Arg["VALOR"] = DiferCmb;

                        DsCausales.Tables["CAUSALES"].Rows.Add(Arg);

                        Session["DsCausales"] = DsCausales;
                    }
                }

                if (cboRTEFTE.Text != "")
                {
                    string[] txtRfte = cboRTEFTE.Text.Split('-');
                    decimal PrcRetfte = Convert.ToDecimal(txtRfte[2]);
                    valret = Math.Round(wvalpropio * (PrcRetfte / 100), 0);
                    wvalRetFte.Text = valret.ToString("0.00");
                    rg[0]["PORCRET"] = PrcRetfte;
                    rg[0]["VALORRET"] = valret;

                    DataRow[] rgC = Dtcausas.Select("CODIGO='" + cboRTEFTE.SelectedValue.Trim() + "'", "");
                    string sCodCta = Convert.ToString(rgC[0]["CUENTADB"]);
                    string codcausa = cboRTEFTE.SelectedValue.Trim();
                    bool ingresar = false;
                    if (DsCausales.Tables["CAUSALES"].Rows.Count == 0)
                    {
                        ingresar = true;
                    }
                    else
                    {
                        DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='" + codcausa + "'", "");
                        if (busca.Length == 0)
                        {
                            ingresar = true;
                        }
                    }

                    if (ingresar)
                    {
                        DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                        Arg["TIPDOC"] = "R1";
                        Arg["NUMDOC"] = 0;
                        Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                        Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                        Arg["LINEA"] = rg[0]["LNA"];
                        Arg["CODCAUSA"] = codcausa;
                        Arg["NUM_ITEM"] = 1;
                        Arg["DESCRIP"] = Convert.ToString(txtRfte[1]);
                        Arg["ANULADO"] = 0;
                        //Arg["CODCAT"] = sCodCta;
                        Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                        Arg["VALOR"] = valret;

                        DsCausales.Tables["CAUSALES"].Rows.Add(Arg);

                        Session["DsCausales"] = DsCausales;
                    }
                }

                decimal valorRt = 0;
                if (RadchkICA.Checked == true)
                {
                    decimal prcICA = 0;
                    string sqlSelectCommand = "select CIUDAD, ACT_ECO, PORCENTA from RET_ICA WHERE CIUDAD = '" + cboPuerto.SelectedValue + "' AND ACT_ECO='304'";
                    DataTable DtExterna = new DataTable();
                    DtExterna = GetData(sqlSelectCommand);
                    prcICA = Math.Round(Convert.ToDecimal(DtExterna.Rows[0]["PORCENTA"]) / 1000, 5);

                    if (DtExterna.Rows.Count > 0)
                    {
                        valorRt = Math.Round(wvalpropio * prcICA, 0);
                        wvalRetICA.Text = valorRt.ToString("0.00");
                        rg[0]["PORCRETICA"] = prcICA;
                        rg[0]["VALORRETICA"] = valorRt;

                        DataRow[] rgC = Dtcausas.Select("CODIGO='007'", "");
                        string sCodCta = Convert.ToString(rgC[0]["CUENTADB"]);
                        string codcausa = "007";
                        bool ingresar = false;
                        if (DsCausales.Tables["CAUSALES"].Rows.Count == 0)
                        {
                            ingresar = true;
                        }
                        else
                        {
                            DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='" + codcausa + "'", "");
                            if (busca.Length == 0)
                            {
                                ingresar = true;
                            }
                        }

                        if (ingresar)
                        {
                            DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                            Arg["TIPDOC"] = "R1";
                            Arg["NUMDOC"] = 0;
                            Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                            Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                            Arg["LINEA"] = rg[0]["LNA"];
                            Arg["CODCAUSA"] = codcausa;
                            Arg["NUM_ITEM"] = 1;
                            Arg["DESCRIP"] = "RETEICA";
                            Arg["ANULADO"] = 0;
                            //Arg["CODCAT"] = sCodCta;
                            Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                            Arg["VALOR"] = valorRt;

                            DsCausales.Tables["CAUSALES"].Rows.Add(Arg);

                            Session["DsCausales"] = DsCausales;
                        }
                    }

                }

                decimal vlRet = 0;
                if (RadchkIVA.Checked == true)
                {
                    decimal Wvaliva = 0;
                    decimal reteiva = 15;

                    Wvaliva = Math.Round(valiva * tasaFac, 0);
                    vlRet = Math.Round((Wvaliva * (reteiva / 100)), 0);
                    wvalRetIVA.Text = vlRet.ToString("0.00");
                    rg[0]["VALORRETIVA"] = vlRet;

                    string codcausa = "012";
                    //switch (empresa + "Connection")
                    //{
                    //    case "ULSConnection":
                    //        codcausa = "022";
                    //        break;

                    //    case "OVERSEConnection":
                    //        codcausa = "014";
                    //        break;

                    //    default:
                    //        codcausa = "022";
                    //        break;
                    //}
                    DataRow[] rgC = Dtcausas.Select("CODIGO='" + codcausa + "'", "");
                    string sCodCta = Convert.ToString(rgC[0]["CUENTADB"]);

                    bool ingresar = false;
                    if (DsCausales.Tables["CAUSALES"].Rows.Count == 0)
                    {
                        ingresar = true;
                    }
                    else
                    {
                        DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='" + codcausa + "'", "");
                        if (busca.Length == 0)
                        {
                            ingresar = true;
                        }
                    }

                    if (ingresar)
                    {
                        DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                        Arg["TIPDOC"] = "R1";
                        Arg["NUMDOC"] = 0;
                        Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                        Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                        Arg["LINEA"] = rg[0]["LNA"];
                        Arg["CODCAUSA"] = codcausa;
                        Arg["NUM_ITEM"] = 1;
                        Arg["DESCRIP"] = "RETEIVA";
                        Arg["ANULADO"] = 0;
                        //Arg["CODCAT"] = sCodCta;
                        Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                        Arg["VALOR"] = vlRet;

                        DsCausales.Tables["CAUSALES"].Rows.Add(Arg);

                        Session["DsCausales"] = DsCausales;
                    }

                }


                decimal Acumulado = 0;
                decimal valpos = valcop + (valDifCambio * -1);        //SI PAGA DE MAS
                decimal valneg = valret + valorRt + vlRet + valOtrCausal;

                valVrPagado = valpos - valneg;
                Acumulado = Acumulado + valVrPagado;
                wVrPagado.Text = valVrPagado.ToString("0.00");

                System.Web.UI.WebControls.CheckBox box = (System.Web.UI.WebControls.CheckBox)row.FindControl("Sel");

                if (box.Checked == true)
                {
                    row.BackColor = Color.FromArgb(106, 174, 144);
                    row.ForeColor = Color.White;
                }
                //ActualizaValoresGrilla(0);
            }
        }

        protected void Abonocop_TextChanged(object sender, EventArgs e)
        {
            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
            }

            if (Session["DsCausales"] != null)
            {
                DsCausales = (DataSet)Session["DsCausales"];
            }

            System.Web.UI.WebControls.TextBox wvalcop = (System.Web.UI.WebControls.TextBox)sender;
            decimal valcop = Convert.ToDecimal(wvalcop.Text);

            decimal DiferCmb = 0;
            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);
            int pos = row.RowIndex;
            System.Web.UI.WebControls.TextBox latasa = (System.Web.UI.WebControls.TextBox)row.FindControl("Tasalna");
            System.Web.UI.WebControls.TextBox wvalusd = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonousd");

            System.Web.UI.WebControls.TextBox wvalRetFte = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteFte");
            System.Web.UI.WebControls.TextBox wvalRetIVA = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteIVA");
            System.Web.UI.WebControls.TextBox wvalRetICA = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRetICA");
            System.Web.UI.WebControls.TextBox wDifCambio = (System.Web.UI.WebControls.TextBox)row.FindControl("DifCambio");
            System.Web.UI.WebControls.TextBox wValOtrCausal = (System.Web.UI.WebControls.TextBox)row.FindControl("ValOtrCausal");
            System.Web.UI.WebControls.TextBox wVrPagado = (System.Web.UI.WebControls.TextBox)row.FindControl("VrPagado");


            decimal valRetFte = Convert.ToDecimal(wvalRetFte.Text);
            decimal valDifCambio = Convert.ToDecimal(wDifCambio.Text);
            decimal valRteIVA = Convert.ToDecimal(wvalRetIVA.Text);
            decimal valRteICA = Convert.ToDecimal(wvalRetICA.Text);
            decimal valOtrCausal = Convert.ToDecimal(wValOtrCausal.Text);
            decimal valVrPagado = Convert.ToDecimal(wVrPagado.Text);

            decimal wusd = Convert.ToDecimal(wvalusd.Text);
            if (wusd == 0)
            {
                string Dcto = Convert.ToString(grid.DataKeys[row.RowIndex].Values["DOCUMENTO"]);
                string Numfac = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_FAC"]);
                wDifCambio.Text = DiferCmb.ToString("0.00");

                DataRow[] rg = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + Dcto + "' AND NUM_FAC='" + Numfac + "'", "");
                if (rg.Length > 0)
                {
                    string wTasaFac = row.Cells[3].Text;        // Cualquiera de las dos opciones de tasa funciona
                    decimal tasaFac = Convert.ToDecimal(rg[0]["TASA_FACT"]);
                    decimal valiva = Convert.ToDecimal(rg[0]["VAL_IVA"]);
                    decimal xxvalusd = Convert.ToDecimal(rg[0]["USD"]);
                    decimal wvaltasalna = Convert.ToDecimal(latasa.Text);
                    decimal wvalpropio = Convert.ToDecimal(rg[0]["VALPROPIO"]);

                    valcop = Convert.ToDecimal(wvalcop.Text);

                    decimal valret = 0;
                    if (cboRTEFTE.Text != "")
                    {
                        string[] txtRfte = cboRTEFTE.Text.Split('-');
                        decimal PrcRetfte = Convert.ToDecimal(txtRfte[2]);
                        valret = Math.Round((wvalpropio) * (PrcRetfte / 100), 0);
                        wvalRetFte.Text = valret.ToString("0,0.00");
                        rg[0]["PORCRET"] = PrcRetfte;
                        rg[0]["VALORRET"] = valret;

                        DataRow[] rgC = Dtcausas.Select("CODIGO='" + cboRTEFTE.SelectedValue.Trim() + "'", "");
                        string sCodCta = Convert.ToString(rgC[0]["CUENTADB"]);
                        string codcausa = cboRTEFTE.SelectedValue.Trim();
                        bool ingresar = false;
                        if (DsCausales.Tables["CAUSALES"].Rows.Count == 0)
                        {
                            ingresar = true;
                        }
                        else
                        {
                            DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='" + codcausa + "'", "");
                            if (busca.Length == 0)
                            {
                                ingresar = true;
                            }
                        }

                        if (ingresar)
                        {
                            DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                            Arg["TIPDOC"] = "R1";
                            Arg["NUMDOC"] = 0;
                            Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                            Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                            Arg["LINEA"] = rg[0]["LNA"];
                            Arg["CODCAUSA"] = codcausa;
                            Arg["NUM_ITEM"] = 1;
                            Arg["DESCRIP"] = Convert.ToString(txtRfte[1]);
                            Arg["ANULADO"] = 0;
                            //Arg["CODCAT"] = sCodCta;
                            Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                            Arg["VALOR"] = valret;

                            DsCausales.Tables["CAUSALES"].Rows.Add(Arg);

                            Session["DsCausales"] = DsCausales;
                        }
                    }

                    decimal valorRt = 0;
                    if (RadchkICA.Checked == true)
                    {
                        decimal prcICA = 0;
                        string sqlSelectCommand = "select CIUDAD, ACT_ECO, PORCENTA from RET_ICA WHERE CIUDAD = '" + cboPuerto.SelectedValue + "' AND ACT_ECO='304'";
                        DataTable DtExterna = new DataTable();
                        DtExterna = GetData(sqlSelectCommand);
                        prcICA = Math.Round(Convert.ToDecimal(DtExterna.Rows[0]["PORCENTA"]) / 1000, 5);

                        if (DtExterna.Rows.Count > 0)
                        {
                            valorRt = Math.Round((wvalpropio) * prcICA, 0);
                            wvalRetICA.Text = valorRt.ToString("0.00");
                            rg[0]["PORCRETICA"] = prcICA;
                            rg[0]["VALORRETICA"] = valorRt;

                            DataRow[] rgC = Dtcausas.Select("CODIGO='007'", "");
                            string sCodCta = Convert.ToString(rgC[0]["CUENTADB"]);
                            string codcausa = "007";
                            bool ingresar = false;
                            if (DsCausales.Tables["CAUSALES"].Rows.Count == 0)
                            {
                                ingresar = true;
                            }
                            else
                            {
                                DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='" + codcausa + "'", "");
                                if (busca.Length == 0)
                                {
                                    ingresar = true;
                                }
                            }

                            if (ingresar)
                            {
                                DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                                Arg["TIPDOC"] = "R1";
                                Arg["NUMDOC"] = 0;
                                Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                                Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                                Arg["LINEA"] = rg[0]["LNA"];
                                Arg["CODCAUSA"] = codcausa;
                                Arg["NUM_ITEM"] = 1;
                                Arg["DESCRIP"] = "RETEICA";
                                Arg["ANULADO"] = 0;
                                //Arg["CODCAT"] = sCodCta;
                                Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                                Arg["VALOR"] = valorRt;

                                DsCausales.Tables["CAUSALES"].Rows.Add(Arg);

                                Session["DsCausales"] = DsCausales;
                            }
                        }
                    }

                    decimal vlRet = 0;
                    if (RadchkIVA.Checked == true)
                    {

                        decimal reteiva = 15;

                        vlRet = Math.Round((valiva * (reteiva / 100)), 0);
                        wvalRetIVA.Text = vlRet.ToString("0.00");
                        rg[0]["VALORRETIVA"] = vlRet;

                        string codcausa = "012";
                        //switch (empresa + "Connection")
                        //{
                        //    case "ULSConnection":
                        //        codcausa = "022";
                        //        break;

                        //    case "OVERSEConnection":
                        //        codcausa = "014";
                        //        break;

                        //    default:
                        //        codcausa = "022";
                        //        break;
                        //}
                        DataRow[] rgC = Dtcausas.Select("CODIGO='" + codcausa + "'", "");
                        string sCodCta = Convert.ToString(rgC[0]["CUENTADB"]);

                        bool ingresar = false;
                        if (DsCausales.Tables["CAUSALES"].Rows.Count == 0)
                        {
                            ingresar = true;
                        }
                        else
                        {
                            DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='" + codcausa + "'", "");
                            if (busca.Length == 0)
                            {
                                ingresar = true;
                            }
                        }

                        if (ingresar)
                        {
                            DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                            Arg["TIPDOC"] = "R1";
                            Arg["NUMDOC"] = 0;
                            Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                            Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                            Arg["LINEA"] = rg[0]["LNA"];
                            Arg["CODCAUSA"] = codcausa;
                            Arg["NUM_ITEM"] = 1;
                            Arg["DESCRIP"] = "RETEIVA";
                            Arg["ANULADO"] = 0;
                            //Arg["CODCAT"] = sCodCta;
                            Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                            Arg["VALOR"] = vlRet;

                            DsCausales.Tables["CAUSALES"].Rows.Add(Arg);

                            Session["DsCausales"] = DsCausales;
                        }

                    }

                    decimal Acumulado = 0;
                    decimal valpos = valcop;        //SI PAGA DE MAS
                    decimal valneg = valret + valorRt + vlRet + valOtrCausal;
                    valVrPagado = valpos - valneg;
                    Acumulado = Acumulado + valVrPagado;
                    wVrPagado.Text = valVrPagado.ToString("0.00");

                    System.Web.UI.WebControls.CheckBox box = (System.Web.UI.WebControls.CheckBox)row.FindControl("Sel");

                    if (box.Checked == true)
                    {
                        row.BackColor = Color.FromArgb(106, 174, 144);
                        row.ForeColor = Color.White;
                    }
                }
            }

            //ActualizaValoresGrilla(0);
        }

        protected void RdCartera_PreRender(object sender, EventArgs e)
        {
            //GridView grd = (GridView)sender;
            //foreach (GridViewRow item in grd.Rows)
            //{
            //    TextBox Cabonocop = (TextBox)item.FindControl("Abonocop");
            //    Decimal valcop = Convert.ToDecimal(Cabonocop.Text);
            //    string cadena = valcop.ToString("0.00");
            //    Cabonocop.Text = cadena;
            //}

        }

        //protected void cboRTEFTE_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    if (cboRTEFTE.SelectedValue != "" && cboRTEFTE.SelectedValue != null)
        //    {
        //        if(RdCartera.Rows.Count > 0)
        //        {
        //            foreach(GridViewRow row in RdCartera.Rows)
        //            {
        //                System.Web.UI.WebControls.TextBox wPrcRetFte = (System.Web.UI.WebControls.TextBox)row.FindControl("PrcRetFte");
        //                System.Web.UI.WebControls.TextBox wvalRetFte = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteFte");
        //                string[] txtRfte = cboRTEFTE.Text.Split('-');
        //                decimal PrcRetfte = Convert.ToDecimal(txtRfte[2]);
        //                decimal valcop = Convert.ToDecimal(row.Cells[6].Text);
        //                decimal valret = Math.Round(valcop * (PrcRetfte / 100), 0);
        //                wvalRetFte.Text = valret.ToString("0.00");
        //            }
        //        }
        //        if (Session["Cartera"] != null)
        //        {
        //            Cartera = (DataSet)Session["Cartera"];
        //            if(Cartera.Tables["OBLIGACION"].Rows.Count > 0)
        //            {
        //                string[] txtRfte = cboRTEFTE.Text.Split('-');
        //                decimal PrcRetfte = Convert.ToDecimal(txtRfte[2]);
        //                foreach (DataRow dr in Cartera.Tables["OBLIGACION"].Rows)
        //                {
        //                    decimal valcop = Convert.ToDecimal(dr["VALOR"]);
        //                    decimal valret = Math.Round(valcop * (PrcRetfte / 100), 0);
        //                    dr["PORCRET"] = PrcRetfte;
        //                    dr["VALORRET"] = valret;
        //                }
        //            }
        //        }

        //        Session["Cartera"] = Cartera;
        //    }
        //}

        protected void CargarInformacion()
        {
            try
            {
                //string camposFaltantes = ValidarCamposObligatorios();
                string camposFaltantes = "";

                if (cboTASA.SelectedValue != "")
                {
                    if (camposFaltantes.Equals(string.Empty))//Si no falta ningun campo procede a realizar la adicion al carrito
                    {
                        if (cboCliente.SelectedValue != null && cboCliente.SelectedValue != null && cboCliente.SelectedValue != "")
                        {
                            Cartera.Clear();

                            string sqlSelectCommand = "EXEC SP_Obligaciones_CXC_Pendientes '" + cboCliente.SelectedValue.Trim() + "'";
                            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa +"Connection"].ConnectionString);
                            DataTable DTOblig = new DataTable();
                            adapter.Fill(Cartera, "OBLIGACION");
                            if (Cartera.Tables["OBLIGACION"].Rows.Count > 0)
                            {
                                foreach (DataRow row in Cartera.Tables["OBLIGACION"].Rows)
                                {
                                    if (RadchkTRM.Checked == true)
                                    {
                                        row["TASA_LNA"] = Convert.ToDecimal(row["TASA_FACT"]);
                                    }
                                    else
                                    {
                                        row["TASA_LNA"] = Convert.ToDecimal(cboTASA.SelectedValue);
                                    }
                                    row["ABONOUSD"] = 0;
                                    row["ABONOCOP"] = 0;
                                    row["PORCRET"] = 0;
                                    row["VALORRET"] = 0;
                                    row["VALORRETIVA"] = 0;
                                    row["PORCRETICA"] = 0;
                                    row["VALORRETICA"] = 0;
                                    row["DIFERCAMBIO"] = 0;
                                    row["OTROCAUSAL"] = 0;
                                    row["VALORPAGADO"] = 0;
                                    row["DIFERENCIA"] = 0;
                                    if(row["VALPROPIO"] == null)
                                    {
                                        row["VALPROPIO"] = 0;
                                    }
                                }

                                RdCartera.DataSource = Cartera.Tables["OBLIGACION"];
                                RdCartera.DataBind();
                                Session["Cartera"] = Cartera;

                            }
                        }

                    }
                    else
                        RadNotificationMensajes.Show("Los siguientes campos son obligatorios: <br>" + camposFaltantes);
                }

                else
                    RadNotificationMensajes.Show("No existe un valor de tasa definido");
            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show("Error: " + ex.Message);
            }
        }

  
        protected void drpCausas_Init(object sender, EventArgs e)
        {
            if (Session["Dtcausas"] != null)
                Dtcausas = ((DataTable)Session["Dtcausas"]);

            DropDownList combo = (DropDownList)sender;

            combo.DataSource = Dtcausas;
            combo.DataTextField = "DESCRIP";
            combo.DataValueField = "CODIGO";
            combo.Font.Size = 8;
            combo.Font.Name = "Verdana";

            combo.DataBind();
        }

 
        protected void ActualizaValoresGrilla(int verif)
        {
            if (RdCartera.Rows.Count > 0)
            {
                decimal Acumulado = 0;
                decimal Diferencia = 0;

                foreach (GridViewRow row in RdCartera.Rows)
                {
                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("Sel");
                    if (wchkSel.Checked == true)
                    {
                        System.Web.UI.WebControls.TextBox latasa = (System.Web.UI.WebControls.TextBox)row.FindControl("Tasalna");
                        System.Web.UI.WebControls.TextBox wvalusd = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonousd");
                        System.Web.UI.WebControls.TextBox wvalcop = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonocop");
                        System.Web.UI.WebControls.TextBox wvalRetFte = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteFte");
                        System.Web.UI.WebControls.TextBox wDifCambio = (System.Web.UI.WebControls.TextBox)row.FindControl("DifCambio");
                        System.Web.UI.WebControls.TextBox wValRteIVA = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteIVA");
                        System.Web.UI.WebControls.TextBox wValRteICA = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRetICA");
                        System.Web.UI.WebControls.TextBox wValOtrCausal = (System.Web.UI.WebControls.TextBox)row.FindControl("ValOtrCausal");
                        System.Web.UI.WebControls.TextBox wVrPagado = (System.Web.UI.WebControls.TextBox)row.FindControl("VrPagado");
                        System.Web.UI.WebControls.TextBox wDiferencia = (System.Web.UI.WebControls.TextBox)row.FindControl("Diferencia");


                        decimal valusd = Convert.ToDecimal(wvalusd.Text);
                        decimal valcop = Convert.ToDecimal(wvalcop.Text);
                        decimal valRetFte = Convert.ToDecimal(wvalRetFte.Text);
                        decimal valDifCambio = Convert.ToDecimal(wDifCambio.Text);
                        decimal valRteIVA = Convert.ToDecimal(wValRteIVA.Text);
                        decimal valRteICA = Convert.ToDecimal(wValRteICA.Text);
                        decimal valOtrCausal = Convert.ToDecimal(wValOtrCausal.Text);
                        decimal valVrPagado = Convert.ToDecimal(wVrPagado.Text);
                        decimal valChqMG = Convert.ToDecimal(wDiferencia.Text);

                        decimal valpos = valcop + (valDifCambio * -1);        //SI PAGA DE MAS
                        decimal valneg = valRetFte + valRteIVA + valRteICA + valOtrCausal;

                        if (verif == 0)
                        {
                            valVrPagado = valpos - valneg + (valChqMG * -1);
                            Acumulado = Acumulado + valVrPagado;
                            wVrPagado.Text = valVrPagado.ToString("0.00");
                        }
                        else
                        {
                            Acumulado = Acumulado + valVrPagado;
                            decimal resultado = (valpos - valneg) - valVrPagado;
                            wDiferencia.Text = resultado.ToString();
                        }
                    }
                }

                decimal deposito = Convert.ToDecimal(txtDeposito.Value);
                Diferencia = deposito - Acumulado;
                txtDiferenciaTotal.Value = Convert.ToDouble(Diferencia);
            }
        }

        protected void VrPagado_TextChanged(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.TextBox wvalVrPagado = (System.Web.UI.WebControls.TextBox)sender;
            decimal valVrPagado = Convert.ToDecimal(wvalVrPagado.Text);

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);
            int pos = row.RowIndex;
            System.Web.UI.WebControls.TextBox latasa = (System.Web.UI.WebControls.TextBox)row.FindControl("Tasalna");
            System.Web.UI.WebControls.TextBox wvalusd = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonousd");
            System.Web.UI.WebControls.TextBox wvalcop = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonocop");
            System.Web.UI.WebControls.TextBox wvalRetFte = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteFte");
            System.Web.UI.WebControls.TextBox wvalRetIVA = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteIVA");
            System.Web.UI.WebControls.TextBox wvalRetICA = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRetICA");
            System.Web.UI.WebControls.TextBox wDifCambio = (System.Web.UI.WebControls.TextBox)row.FindControl("DifCambio");
            System.Web.UI.WebControls.TextBox wValOtrCausal = (System.Web.UI.WebControls.TextBox)row.FindControl("ValOtrCausal");
            System.Web.UI.WebControls.TextBox wDiferencia = (System.Web.UI.WebControls.TextBox)row.FindControl("Diferencia");

            decimal valcop = Convert.ToDecimal(wvalcop.Text);
            decimal valRetFte = Convert.ToDecimal(wvalRetFte.Text);
            decimal valDifCambio = Convert.ToDecimal(wDifCambio.Text);
            decimal valRteIVA = Convert.ToDecimal(wvalRetIVA.Text);
            decimal valRteICA = Convert.ToDecimal(wvalRetICA.Text);
            decimal valOtrCausal = Convert.ToDecimal(wValOtrCausal.Text);
            decimal valusd = Convert.ToDecimal(wvalusd.Text);
            decimal valChqMG = Convert.ToDecimal(wDiferencia.Text);

            decimal valpos = valcop + (valDifCambio * -1);        //SI PAGA DE MAS
            decimal valneg = valRetFte + valRteIVA + valRteICA + valOtrCausal;
            decimal resultado = (valpos - valneg) - valVrPagado;
            wDiferencia.Text = resultado.ToString();

        }

        protected void ValRteFte_TextChanged(object sender, EventArgs e)
        {
            if (Session["DsCausales"] != null)
            {
                DsCausales = (DataSet)Session["DsCausales"];
            }

            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
            }

            System.Web.UI.WebControls.TextBox wvalRetFte = (System.Web.UI.WebControls.TextBox)sender;

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);
            int pos = row.RowIndex;



            string Dcto = Convert.ToString(grid.DataKeys[row.RowIndex].Values["DOCUMENTO"]);
            string Numfac = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_FAC"]);

            DataRow[] rg = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + Dcto + "' AND NUM_FAC='" + Numfac + "'", "");
            if (rg.Length > 0)
            {
                if (cboRTEFTE.Text != "")
                {
                    decimal valret = Convert.ToDecimal(wvalRetFte.Text);
                    wvalRetFte.Text = valret.ToString("0,0.00");

                    rg[0]["VALORRET"] = valret;

                    string codcausa = cboRTEFTE.SelectedValue.Trim();

                    DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='" + codcausa + "'", "");
                    if (busca.Length > 0)
                    {
                        busca[0]["VALOR"] = valret;
                        Session["DsCausales"] = DsCausales;
                        //ActualizaValoresGrilla(0);
                    }

                    Session["Cartera"] = Cartera;
                }
            }
        }

        protected void ValRteIVA_TextChanged(object sender, EventArgs e)
        {
            if (Session["DsCausales"] != null)
            {
                DsCausales = (DataSet)Session["DsCausales"];
            }

            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
            }

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);
            int pos = row.RowIndex;

            System.Web.UI.WebControls.TextBox wvalRetFte = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteIVA");

            if (wvalRetFte.GetType() == null)
                wvalRetFte.Text = "0";

            string Dcto = Convert.ToString(grid.DataKeys[row.RowIndex].Values["DOCUMENTO"]);
            string Numfac = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_FAC"]);
            string codcausa = "012";
            //switch (empresa + "Connection")
            //{
            //    case "ULSConnection":
            //        codcausa = "022";
            //        break;

            //    case "OVERSEConnection":
            //        codcausa = "014";
            //        break;

            //    default:
            //        codcausa = "022";
            //        break;
            //}

            DataRow[] rg = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + Dcto + "' AND NUM_FAC='" + Numfac + "'", "");
            if (rg.Length > 0)
            {

                decimal valret = Convert.ToDecimal(wvalRetFte.Text);
                rg[0]["VALORRETIVA"] = valret;
                wvalRetFte.Text = valret.ToString("0,0.00");

                DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='" + codcausa + "'", "");
                if (busca.Length > 0)
                {
                    busca[0]["VALOR"] = valret;
                    Session["DsCausales"] = DsCausales;
                    //ActualizaValoresGrilla(0);
                }

                Session["Cartera"] = Cartera;

            }
            else
            {
                decimal valret = Convert.ToDecimal(wvalRetFte.Text);
                DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                Arg["TIPDOC"] = "R1";
                Arg["NUMDOC"] = 0;
                Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                Arg["LINEA"] = rg[0]["LNA"];
                Arg["CODCAUSA"] = codcausa;
                Arg["NUM_ITEM"] = 1;
                Arg["DESCRIP"] = "RETEIVA";
                Arg["ANULADO"] = 0;
                Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                Arg["VALOR"] = valret;

                DsCausales.Tables["CAUSALES"].Rows.Add(Arg);

                Session["DsCausales"] = DsCausales;

            }

        }

        protected void ValRetICA_TextChanged(object sender, EventArgs e)
        {
            if (Session["DsCausales"] != null)
            {
                DsCausales = (DataSet)Session["DsCausales"];
            }

            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
            }

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);
            int pos = row.RowIndex;

            System.Web.UI.WebControls.TextBox wvalRetFte = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRetICA");

            if (wvalRetFte.GetType() == null)
                wvalRetFte.Text = "0";

            string Dcto = Convert.ToString(grid.DataKeys[row.RowIndex].Values["DOCUMENTO"]);
            string Numfac = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_FAC"]);

            string codcausa = "007";

            DataRow[] rg = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + Dcto + "' AND NUM_FAC='" + Numfac + "'", "");
            if (rg.Length > 0)
            {

                decimal valret = Convert.ToDecimal(wvalRetFte.Text);
                rg[0]["VALORRETICA"] = valret;
                wvalRetFte.Text = valret.ToString("0,0.00");

                DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='" + codcausa + "'", "");
                if (busca.Length > 0)
                {
                    busca[0]["VALOR"] = valret;
                    Session["DsCausales"] = DsCausales;
                    //ActualizaValoresGrilla(0);
                }

                Session["Cartera"] = Cartera;
            }
            else
            {
                decimal valret = Convert.ToDecimal(wvalRetFte.Text);
                DataRow Arg = DsCausales.Tables["CAUSALES"].NewRow();
                Arg["TIPDOC"] = "R1";
                Arg["NUMDOC"] = 0;
                Arg["TIPFAC"] = Dcto.Trim().ToUpper();
                Arg["NUMFAC"] = Numfac.Trim().ToUpper();
                Arg["LINEA"] = rg[0]["LNA"];
                Arg["CODCAUSA"] = codcausa;
                Arg["NUM_ITEM"] = 1;
                Arg["DESCRIP"] = "RETEICA";
                Arg["ANULADO"] = 0;
                Arg["CODCAT"] = rg[0]["COD_CUENTA"].ToString();
                Arg["VALOR"] = valret;

                DsCausales.Tables["CAUSALES"].Rows.Add(Arg);

                Session["DsCausales"] = DsCausales;

            }
        }

        protected void ValOtrCausal_TextChanged(object sender, EventArgs e)
        {
            //if (Session["DsCausales"] != null)
            //{
            //    DsCausales = (DataSet)Session["DsCausales"];
            //}

            //if (Session["Cartera"] != null)
            //{
            //    Cartera = (DataSet)Session["Cartera"];
            //}

            //GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            //GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);
            //int pos = row.RowIndex;

            //System.Web.UI.WebControls.TextBox wvalotrC = (System.Web.UI.WebControls.TextBox)row.FindControl("ValOtrCausal");

            //string Dcto = Convert.ToString(grid.DataKeys[row.RowIndex].Values["DOCUMENTO"]);
            //string Numfac = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_FAC"]);

            //DataRow[] rg = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + Dcto + "' AND NUM_FAC='" + Numfac + "'", "");
            //if (rg.Length > 0)
            //{
            //    string codcausa = "007";
            //    decimal valret = Convert.ToDecimal(wvalotrC.Text);
            //    rg[0]["VALORRETEICA"] = valret;
            //    wvalotrC.Text = valret.ToString("0,0.00");

            //    DataRow[] busca = DsCausales.Tables["CAUSALES"].Select("TIPFAC='" + Dcto.Trim() + "' AND NUMFAC='" + Numfac.Trim() + "' AND CODCAUSA='" + codcausa + "'", "");
            //    if (busca.Length == 0)
            //    {
            //        busca[0]["VALOR"] = valret;
            //        Session["DsCausales"] = DsCausales;
            //        //ActualizaValoresGrilla(0);
            //    }
            //}
        }

        //protected void Tasalna_TextChanged(object sender, EventArgs e)
        //{
        //    if (Session["Cartera"] != null)
        //    {
        //        Cartera = (DataSet)Session["Cartera"];
        //    }

        //    decimal DiferCmb = 0;

        //    System.Web.UI.WebControls.TextBox latasa = (System.Web.UI.WebControls.TextBox)sender;

        //    GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
        //    GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);
        //    int pos = row.RowIndex;
        //    System.Web.UI.WebControls.TextBox wvalusd = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonousd");
        //    System.Web.UI.WebControls.TextBox wvalcop = (System.Web.UI.WebControls.TextBox)row.FindControl("Abonocop");
        //    System.Web.UI.WebControls.TextBox wvalRetFte = (System.Web.UI.WebControls.TextBox)row.FindControl("ValRteFte");
        //    System.Web.UI.WebControls.TextBox wDifCambio = (System.Web.UI.WebControls.TextBox)row.FindControl("DifCambio");

        //    string Dcto = Convert.ToString(grid.DataKeys[row.RowIndex].Values["DOCUMENTO"]);
        //    string Numfac = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_FAC"]);

        //    DataRow[] rg = Cartera.Tables["OBLIGACION"].Select("DOCUMENTO='" + Dcto + "' AND NUM_FAC='" + Numfac + "'", "");
        //    if (rg.Length > 0)
        //    {
        //        decimal valusd = Convert.ToDecimal(wvalusd.Text);
        //        string wTasaFac = row.Cells[3].Text;        // Cualquiera de las dos opciones de tasa funciona
        //        decimal tasaFac = Convert.ToDecimal(rg[0]["TASA_FACT"]);
        //        decimal wvaltasalna = Convert.ToDecimal(latasa.Text);

        //        decimal valcop = Math.Round(valusd * tasaFac, 0);
        //        wvalcop.Text = valcop.ToString("0.00");

        //        DiferCmb = Math.Round((valusd * wvaltasalna), 0) - Math.Round((valusd * tasaFac), 0);
        //        wDifCambio.Text = DiferCmb.ToString("0.00");
        //        //ActualizaValoresGrilla(0);
        //    }
        //}

        protected void btnVerifica_Click(object sender, EventArgs e)
        {
            ActualizaValoresGrilla(0);
        }

        protected void btnFiltro_Click(object sender, EventArgs e)
        {
            if (Session["Cartera"] != null)
            {
                Cartera = (DataSet)Session["Cartera"];
            }

            DataRow[] Rgf = Cartera.Tables["OBLIGACION"].Select("ID=1");
            if (Rgf.Length > 0)
            {
                DataTable DtFiltro = new DataTable();
                DtFiltro.Columns.Add("ID", typeof(Int32));
                DtFiltro.Columns.Add("DOCUMENTO", typeof(string));
                DtFiltro.Columns.Add("VAL_IVA", typeof(Decimal));
                DtFiltro.Columns.Add("NUM_FAC", typeof(string));
                DtFiltro.Columns.Add("FECH_FAC", typeof(DateTime));
                DtFiltro.Columns.Add("LNA", typeof(string));
                DtFiltro.Columns.Add("TERCERO", typeof(string));
                DtFiltro.Columns.Add("NUMERO_OBL", typeof(string));
                DtFiltro.Columns.Add("TIPO_PAGO", typeof(string));
                DtFiltro.Columns.Add("VCTO", typeof(DateTime));
                DtFiltro.Columns.Add("TER_RAZONS", typeof(string));
                DtFiltro.Columns.Add("SALDO", typeof(Decimal));
                DtFiltro.Columns.Add("USD", typeof(Decimal));
                DtFiltro.Columns.Add("NOMRECARG", typeof(string));
                DtFiltro.Columns.Add("VALOR", typeof(Decimal));
                DtFiltro.Columns.Add("TASA_FACT", typeof(Decimal));
                DtFiltro.Columns.Add("TASA_LNA", typeof(Decimal));
                DtFiltro.Columns.Add("ABONOUSD", typeof(Decimal));
                DtFiltro.Columns.Add("ABONOCOP", typeof(Decimal));
                DtFiltro.Columns.Add("MONEDA", typeof(string));
                DtFiltro.Columns.Add("COD_CUENTA", typeof(string));
                DtFiltro.Columns.Add("PORCRET", typeof(Decimal));
                DtFiltro.Columns.Add("VALORRET", typeof(Decimal));
                DtFiltro.Columns.Add("VALORRETIVA", typeof(Decimal));
                DtFiltro.Columns.Add("PORCRETICA", typeof(Decimal));
                DtFiltro.Columns.Add("VALORRETICA", typeof(Decimal));
                DtFiltro.Columns.Add("DIFERCAMBIO", typeof(Decimal));
                DtFiltro.Columns.Add("OTROCAUSAL", typeof(Decimal));
                DtFiltro.Columns.Add("VALORPAGADO", typeof(Decimal));
                DtFiltro.Columns.Add("DIFERENCIA", typeof(Decimal));
                DtFiltro.Columns.Add("VALPROPIO", typeof(Decimal));

                foreach (DataRow rw in Rgf)
                {
                    DataRow copia = DtFiltro.NewRow();
                    copia["ID"] = rw["ID"];
                    copia["DOCUMENTO"] = rw["DOCUMENTO"];
                    copia["VAL_IVA"] = rw["VAL_IVA"];
                    copia["NUM_FAC"] = rw["NUM_FAC"];
                    copia["FECH_FAC"] = rw["FECH_FAC"];
                    copia["LNA"] = rw["LNA"];
                    copia["TERCERO"] = rw["TERCERO"];
                    copia["NUMERO_OBL"] = rw["NUMERO_OBL"];
                    copia["TIPO_PAGO"] = rw["TIPO_PAGO"];
                    copia["VCTO"] = rw["VCTO"];
                    copia["TER_RAZONS"] = rw["TER_RAZONS"];
                    copia["SALDO"] = rw["SALDO"];
                    copia["USD"] = rw["USD"];
                    copia["NOMRECARG"] = rw["NOMRECARG"];
                    copia["VALOR"] = rw["VALOR"];
                    copia["TASA_FACT"] = rw["TASA_FACT"];
                    copia["TASA_LNA"] = rw["TASA_LNA"];
                    copia["ABONOUSD"] = rw["ABONOUSD"];
                    copia["ABONOCOP"] = rw["ABONOCOP"];
                    copia["MONEDA"] = rw["MONEDA"];
                    copia["COD_CUENTA"] = rw["COD_CUENTA"];
                    copia["PORCRET"] = rw["PORCRET"];
                    copia["VALORRET"] = rw["VALORRET"];
                    copia["VALORRETIVA"] = rw["VALORRETIVA"];
                    copia["PORCRETICA"] = rw["PORCRETICA"];
                    copia["VALORRETICA"] = rw["VALORRETICA"];
                    copia["DIFERCAMBIO"] = rw["DIFERCAMBIO"];
                    copia["OTROCAUSAL"] = rw["OTROCAUSAL"];
                    copia["VALORPAGADO"] = rw["VALORPAGADO"];
                    copia["DIFERENCIA"] = rw["DIFERENCIA"];
                    copia["VALPROPIO"] = rw["VALPROPIO"];

                    DtFiltro.Rows.Add(copia);
                }
                Cartera.Tables["OBLIGACION"].Clear();
                foreach (DataRow rw in DtFiltro.Rows)
                {
                    DataRow copia = Cartera.Tables["OBLIGACION"].NewRow();
                    copia["ID"] = rw["ID"];
                    copia["DOCUMENTO"] = rw["DOCUMENTO"];
                    copia["VAL_IVA"] = rw["VAL_IVA"];
                    copia["NUM_FAC"] = rw["NUM_FAC"];
                    copia["FECH_FAC"] = rw["FECH_FAC"];
                    copia["LNA"] = rw["LNA"];
                    copia["TERCERO"] = rw["TERCERO"];
                    copia["NUMERO_OBL"] = rw["NUMERO_OBL"];
                    copia["TIPO_PAGO"] = rw["TIPO_PAGO"];
                    copia["VCTO"] = rw["VCTO"];
                    copia["TER_RAZONS"] = rw["TER_RAZONS"];
                    copia["SALDO"] = rw["SALDO"];
                    copia["USD"] = rw["USD"];
                    copia["NOMRECARG"] = rw["NOMRECARG"];
                    copia["VALOR"] = rw["VALOR"];
                    copia["TASA_FACT"] = rw["TASA_FACT"];
                    copia["TASA_LNA"] = rw["TASA_LNA"];
                    copia["ABONOUSD"] = rw["ABONOUSD"];
                    copia["ABONOCOP"] = rw["ABONOCOP"];
                    copia["MONEDA"] = rw["MONEDA"];
                    copia["COD_CUENTA"] = rw["COD_CUENTA"];
                    copia["PORCRET"] = rw["PORCRET"];
                    copia["VALORRET"] = rw["VALORRET"];
                    copia["VALORRETIVA"] = rw["VALORRETIVA"];
                    copia["PORCRETICA"] = rw["PORCRETICA"];
                    copia["VALORRETICA"] = rw["VALORRETICA"];
                    copia["DIFERCAMBIO"] = rw["DIFERCAMBIO"];
                    copia["OTROCAUSAL"] = rw["OTROCAUSAL"];
                    copia["VALORPAGADO"] = rw["VALORPAGADO"];
                    copia["DIFERENCIA"] = rw["DIFERENCIA"];
                    copia["VALPROPIO"] = rw["VALPROPIO"];

                    Cartera.Tables["OBLIGACION"].Rows.Add(copia);
                }
                RdCartera.DataSource = null;
                RdCartera.DataBind();
                Session["Cartera"] = Cartera;

                RdCartera.DataSource = Cartera.Tables["OBLIGACION"];
                RdCartera.DataBind();
                foreach (GridViewRow row in RdCartera.Rows)
                {
                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("Sel");
                    wchkSel.Checked = true;
                }
            }
        }
    }
}