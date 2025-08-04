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
using ReportesCargo.ModBanco;

namespace GrupoCargo.ModBancos
{
    public partial class frm_AnticipoEsquema : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        DataTable DtDoblePago = new DataTable();
        DataTable DTIngitdet = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            if (IsPostBack == false)
            {
                laEmpresa.Value = empresa;
                rdpFechaProceso.SelectedDate = DateTime.Now;

                DtDoblePago.Columns.Add("CIT", typeof(string));
                DtDoblePago.Columns.Add("FILE_NUM", typeof(string));
                DtDoblePago.Columns.Add("VALOR", typeof(Decimal));
                DtDoblePago.Columns.Add("NUM_ITEM", typeof(Int32));

                Session["DtDoblePago"]= DtDoblePago;

                AdicionaRegistro();

            }
            else
            {
                if (Session["DtDoblePago"] != null)
                {
                    DtDoblePago = (DataTable)Session["DtDoblePago"];
                    RdCartera.DataSource = DtDoblePago;
                }
            }
            //********************** Doblepago  *************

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
            string sqlSelectCommandC = "SELECT LNA,NOL,RTRIM(LNA) + ' - ' + RTRIM(NOL) AS NOMBRE FROM LINEAMAR WHERE LNA LIKE '%" + e.Text + "%' OR NOL LIKE '%" + e.Text + "%' ORDER BY NOL";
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


        void AdicionaRegistro()
        {

            if (Session["DtDoblePago"] != null)
            {

                DtDoblePago = (DataTable)Session["DtDoblePago"];

                int numit = 0;
                if (DtDoblePago.Rows.Count == 0)
                {
                    numit = 1;
                }


                DataRow dr = DtDoblePago.NewRow();
                dr["CIT"] = string.Empty;
                dr["FILE_NUM"] = string.Empty;
                dr["VALOR"] = 0;
                dr["NUM_ITEM"] = numit;

                DtDoblePago.Rows.Add(dr);
                Session["DtDoblePago"] = DtDoblePago;
                RdCartera.DataSource = DtDoblePago;
                RdCartera.DataBind();
            }
        }

        protected void txtValor_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtDoblePago"] != null)
            {
                DtDoblePago = (DataTable)Session["DtDoblePago"];

                System.Web.UI.WebControls.TextBox wvaor = (System.Web.UI.WebControls.TextBox)sender;
                GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
                GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

                int posi = 0;
                string nume = Convert.ToString(grid.DataKeys[row.RowIndex].Values["NUM_ITEM"]);
                posi = Convert.ToInt32(nume);
                DataRow[] rg = DtDoblePago.Select("NUM_ITEM=" + nume + "", "");

                Actualiza_Registro(row, posi);

            }
        }

        protected void btnGrabar_Click(object sender, EventArgs e)
        {
            if (Session["DtDoblePago"] != null)
            {
                DtDoblePago = (DataTable)Session["DtDoblePago"];
            }

            int xmes = rdpFechaProceso.SelectedDate.Value.Date.Month;
            int xano = rdpFechaProceso.SelectedDate.Value.Date.Year;
            DTIngitdet.Clear();
            string sqlSelectCommand = "select CERRADO = substring(ACT_PERIOD, " + xmes.ToString() + ", 1) from APL_EST1 where ANO = " + xano.ToString();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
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
                    DataTable DTIngitcab = new DataTable();
                    DTIngitcab = GetData(sqlSelectCommand1);

                    sqlSelectCommand1 = "SELECT * FROM INGITDET WHERE 1=2 ";
                    DTIngitdet = GetData(sqlSelectCommand1);

                    sqlSelectCommand1 = "SELECT CONVERT(INT,DOC_NUMDOC) AS NUMERO  FROM DOCUMENT WHERE DOCUMENTO = '" + wdocum + "'";
                    adapter = new SqlDataAdapter(sqlSelectCommand1, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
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
                            System.Web.UI.WebControls.TextBox wcit = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCIT");
                            if (wcit.Text != "")
                            {

                                sqlSelectCommand1 = "SELECT * FROM ITEM_CAB WHERE CIT='" + wcit.Text.Trim() + "'";
                                DataTable ITEMCAB = new DataTable();
                                ITEMCAB = GetData(sqlSelectCommand1);

                                System.Web.UI.WebControls.TextBox wfile = (System.Web.UI.WebControls.TextBox)row.FindControl("txtFile");
                                System.Web.UI.WebControls.TextBox wvalcop = (System.Web.UI.WebControls.TextBox)row.FindControl("txtValor");

                                string descripcion = "";
                                if(wcit.Text.Contains('-'))
                                {
                                    string[] wdesc = wcit.Text.Split('-');
                                    descripcion = wdesc[1];
                                }

                                decimal valcop = Convert.ToDecimal(wvalcop.Text);

                                DataRow rging = DTIngitdet.NewRow();
                                rging["TIPDOC"] = wdocum;
                                rging["NUMDOC"] = Numdoc;
                                rging["NUM_ITEM"] = nitem;
                                rging["CIT"] = wcit.Text;
                                rging["DSCI"] = ITEMCAB.Rows[0]["DSC"].ToString().Trim();
                                rging["TIPFAC"] = "";
                                rging["NUMFAC"] = "";
                                rging["NEGOCIO"] = wfile.Text.Trim();
                                rging["CNTR"] = "";
                                rging["VALOR"] = valcop;
                                rging["FECHA"] = rdpFechaProceso.SelectedDate;
                                rging["TASA"] = Convert.ToDecimal(cboTASA.SelectedValue);
                                rging["TASA_LNA"] = Convert.ToDecimal(cboTASA.SelectedValue);
                                rging["USD"] = 0;
                                rging["TERCERO"] = cboCliente.SelectedValue.Trim();
                                rging["CODCAT"] = "";
                                rging["LNA"] = cbolinea.SelectedValue.Trim();
                                rging["RCL"] = "";
                                rging["CIUDAD"] = cboPuerto.SelectedValue.Trim();
                                rging["SUCURSAL"] = cboPuerto.SelectedValue.Trim();
                                rging["VALOR_REAL"] = valcop;
                                rging["MONEDA"] = cbomoneda.SelectedValue.Trim();
                                rging["CAUSAS"] = "";
                                rging["BL_ORIG"] = "";
                                rging["ANULADO"] = 0;
                                rging["FECHA_TASA"] = rdpFechaProceso.SelectedDate;
                                rging["BLOQUEAR"] = 0;

                                DTIngitdet.Rows.Add(rging);
                                nitem++;

                                Subtotal = Subtotal + valcop;
                            }
                        }


                        if (Subtotal == Convert.ToDecimal(txtDeposito.Text))
                        {
                            string lafecha = rdpFechaProceso.SelectedDate.Value.Year.ToString() + rdpFechaProceso.SelectedDate.Value.Month.ToString().PadLeft(2, '0') + rdpFechaProceso.SelectedDate.Value.Day.ToString().PadLeft(2, '0');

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


                                    string[] codbco = cboBanco.SelectedValue.Trim().Split('-');
                                    string sqlUpdateCommandaIGC = "INSERT INTO INGITCAB(TIPDOC, NUMDOC, FECDOC, AGT, CJA_CODIGO, COD_CUENTA, BCO_CODIGO, COD_CUENTB, BANCO, NO_TRAN, FOR_TRAN, CIUDAD, SUCURSAL, " +
                                        "PREFIJO, CANCELA, ANULADO, CEN_COSTO, SUB_COSTO, FEC_CONSIG, LNA, BLOQUEAR) VALUES";
                                    string CadValIngc = "('" + wdocum + "','" + Numdoc + "','" + lafecha + "','" + cboCliente.SelectedValue.Trim() + "','NA','" + codbco[1].Trim() +
                                        "','" + codbco[0].Trim() + "','" + codbco[1].Trim() + "','NA','NA'," + txtDeposito.Text.Trim() + ",'NA','NA','NA', 'NA', 0, '01', 'NA','" + lafecha + "', '" + cbolinea.SelectedValue.Trim() + "',0)";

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
                                    Connection.ConnectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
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
                                        //var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();

                                        //reportSource.IdentifierType = IdentifierType.TypeReportSource;
                                        //reportSource.Identifier = typeof(Rep_DctoContable).AssemblyQualifiedName;

                                        //reportSource.Parameters.Add("Dcto", wdocum);
                                        //reportSource.Parameters.Add("Numero", Numdoc);
                                        //reportSource.Parameters.Add("fecha", wfecha);
                                        //reportSource.Parameters.Add("empresa", empresa);
                                        //ReportViewer1.ReportSource = reportSource;
                                        //ReportViewer1.DataBind();
                                        //ReportViewer1.Visible = true;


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
            DtDoblePago.Clear();
            Session["DtDoblePago"] = DtDoblePago;
            RdCartera.DataSource = null;
            RdCartera.DataBind();
        }

        private void Actualiza_Registro(GridViewRow reg, int nume)
        {
            if (Session["DtDoblePago"] != null)
            {
                DtDoblePago = (DataTable)Session["DtDoblePago"];
                DataRow[] rg = DtDoblePago.Select("NUM_ITEM=" + nume + "", "");

                if (rg.Length > 0)
                {
                    bool nuevo = false;
                    if (rg[0]["CIT"].ToString() == "")
                    {
                        nuevo = true;
                    }
                    string cuenta = "", concep = "", terc = "", lna = "", costo = "", scosto = "", cit = "", wfile = "", ref1 = "", ref2 = "", dc = "", ciud = "BOG";
                    decimal valor = 0;
                    string[] cad;
                    System.Web.UI.WebControls.TextBox wcit = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtCIT");
                    cad = wcit.Text.Trim().Split('-');
                    cit = cad[0];
                    System.Web.UI.WebControls.TextBox wConcepto = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtFile");
                    wfile = wConcepto.Text.Trim().ToUpper();

                    System.Web.UI.WebControls.TextBox wvalor = (System.Web.UI.WebControls.TextBox)reg.FindControl("txtValor");
                    valor = Convert.ToDecimal(wvalor.Text);

                    switch (costo)
                    {
                        case "01":
                            ciud = "BOG";
                            break;
                        case "02":
                            ciud = "MED";
                            break;
                        case "03":
                            ciud = "CTG";
                            break;
                        case "04":
                            ciud = "BRQ";
                            break;
                        case "05":
                            ciud = "CAL";
                            break;
                        case "06":
                            ciud = "SMA";
                            break;
                        case "07":
                            ciud = "BUN";
                            break;
                    }

                    rg[0]["VALOR"] = valor;
                    rg[0]["FILE_NUM"] = wfile;
                    rg[0]["CIT"] = cit;

                    Session["DtDoblePago"] = DtDoblePago;
                    RdCartera.DataSource = DtDoblePago;
                    RdCartera.DataBind();

                    double Debitos = 0;

                    Debitos = Convert.ToDouble(DtDoblePago.Compute("SUM(VALOR)", ""));

                    if(txtDeposito.Value != Debitos)
                    {
                        txtDiferenciaTotal.Value = txtDeposito.Value - Debitos;
                    }

                    if (nuevo)
                    {
                        AdicionaRegistro();

                    }
                }
            }
        }

        protected void AdicReg_Click(object sender, EventArgs e)
        {
            if (Session["DtDoblePago"] != null)
            {
                DtDoblePago = (DataTable)Session["DtDoblePago"];
                AdicionaRegistro();
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarDatos();
        }
    }
}