using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.ReportViewer.Html5.WebForms;
using GrupoCargo.Reportes.ModFact;
using System.Web.UI.HtmlControls;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Telerik.Web.UI.Map;


namespace GrupoCargo.ModFact
{
    public partial class frm_Cotizador : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        DataTable DtValor_AT = new DataTable();
        DataTable DtValor_MT = new DataTable();
        DataTable DtValor_TT = new DataTable();
        DataTable DtTarifaLCL = new DataTable();
        DataTable DtCargosORGDES_fijo = new DataTable();
        DataTable DtCargosORGDES_Opc = new DataTable();
        DataTable DtSeleccionFCL = new DataTable();
        DataTable DtSeleccionLCL = new DataTable();
        DataTable DtSeleccionAE = new DataTable();
        DataTable DtAdicionalesFCLFIJOS = new DataTable();  //  FCL
        DataTable DtAdicionalesFCLFOPC = new DataTable();   //  FCL
        DataTable DtAdicionalesLCLFIJOS = new DataTable();  //  LCL
        DataTable DtAdicionalesLCLFOPC = new DataTable();   //  LCL
        DataTable DtAdicionalesAEFIJOS = new DataTable();  //  AE
        DataTable DtAdicionalesAEOPC = new DataTable();   //  AE
        DataTable DtRecargoALLin = new DataTable();
        DataTable DtRecargoALLinLCL = new DataTable();
        DataTable DtRecargoALLinAE = new DataTable();
        DataTable DtSeguro = new DataTable();
        DataTable DtAduana = new DataTable();
        DataTable DtAdicionalesADUFIJOS = new DataTable();  //  Aduana FIJO
        DataTable DtAdicionalesADUFOPC = new DataTable();   //  Aduana OPCIONALES
        DataTable DtContacto = new DataTable();
        DataTable DtAdicionalesTRTFIJOS = new DataTable();  //  Terrestre FIJO
        DataTable DtAdicionalesTRTFOPC = new DataTable();   //  Terrestre OPCIONALES
        DataTable DtULSHandling = new DataTable();
        DataTable DtSeleccionCargosORGDES = new DataTable();
        DataTable DtSeleccionCargosZIPCODE = new DataTable();
        DataTable DtCargosORGZpc_fijo = new DataTable();
        DataTable DtCargosORGZpc_Opc = new DataTable();

        string nro_cotizacion = "";
        string tipoCotizacion = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (IsPostBack == false)
            {
                //string commSQL = "EXEC Sp_ConsultaDcto_QT";
                //DataTable DtExterna = new DataTable();
                //DtExterna = GetData(commSQL);
                //if (DtExterna.Rows.Count > 0)
                //{
                //    nro_cotizacion = DtExterna.Rows[0]["NUMERO"].ToString().Trim();
                //    Session["nro_cotizacion"] = nro_cotizacion;
                //    string cadena = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                //    SqlConnection connection = new SqlConnection(cadena);
                //    connection.Open();
                //    string sqlUpdateCommand = " UPDATE DOCUMENT SET DOC_NUMDOC = (SELECT MAX(CONVERT(INT, BLS) + 1) FROM COTIZABO WHERE TDC = 'QN') WHERE DOCUMENTO = 'QN'";
                //    SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                //    Sqlcommand.ExecuteNonQuery();
                //    connection.Close();
                //}

                DtSeleccionAE.Clear();
                DtSeleccionLCL.Clear();
                DtSeleccionFCL.Clear();

                DtTarifaLCL = GetData("SELECT * FROM TARIFAS_LCL WHERE 1=2");
                DtValor_AT = GetData("SELECT * FROM VALOR_AT WHERE 1=2");
                DtValor_TT = GetData("SELECT * FROM VALOR_TT WHERE 1=2");

                DtValor_MT.Columns.Add("MONEDA", typeof(string));
                DtValor_MT.Columns.Add("NOMBRE", typeof(string));
                DtValor_MT.Columns.Add("AGENTE", typeof(string));
                DtValor_MT.Columns.Add("NUMERO_CT", typeof(string));
                DtValor_MT.Columns.Add("OBSERVA", typeof(string));
                DtValor_MT.Columns.Add("VALOR", typeof(Decimal));
                DtValor_MT.Columns.Add("CODIGOGP", typeof(string));
                DtValor_MT.Columns.Add("CONTRATO", typeof(string));
                DtValor_MT.Columns.Add("COMODITY", typeof(string));
                DtValor_MT.Columns.Add("COBRO", typeof(string));
                DtValor_MT.Columns.Add("FRECU", typeof(string));
                DtValor_MT.Columns.Add("DIASTRA", typeof(string));
                DtValor_MT.Columns.Add("LINEA", typeof(string));
                DtValor_MT.Columns.Add("PTO_ORI", typeof(string));
                DtValor_MT.Columns.Add("CODIGO", typeof(string));
                DtValor_MT.Columns.Add("FECHAV", typeof(DateTime));
                DtValor_MT.Columns.Add("COSTO1", typeof(Decimal));
                DtValor_MT.Columns.Add("CMINIMA", typeof(Decimal));
                DtValor_MT.Columns.Add("MINIMA", typeof(Decimal));
                DtValor_MT.Columns.Add("PTO_DES", typeof(string));
                DtValor_MT.Columns.Add("SELEC1", typeof(Decimal));
                DtValor_MT.Columns.Add("MARGEN_UT", typeof(Decimal));
                DtValor_MT.Columns.Add("PROFIT_AGT", typeof(Decimal));
                DtValor_MT.Columns.Add("TIPOCNTR", typeof(string));
                DtValor_MT.Columns.Add("DIAS_LIBRES_20", typeof(Int32));
                DtValor_MT.Columns.Add("DIAS_LIBRES_40", typeof(Int32));
                DtValor_MT.Columns.Add("NUM_ITEM", typeof(Int32));
                DtValor_MT.Columns.Add("FECHA", typeof(DateTime));
                DtValor_MT.Columns.Add("BL", typeof(Decimal));
                DtValor_MT.Columns.Add("CARGO_FIJO", typeof(Int32));
                DtValor_MT.Columns.Add("COMENTARIOS", typeof(string));
                DtValor_MT.Columns.Add("NUMERO_CONTRATO", typeof(string));
                DtValor_MT.Columns.Add("VIA_PASAPOR", typeof(string));
                DtValor_MT.Columns.Add("DOOR", typeof(string));
                DtValor_MT.Columns.Add("DELIVERY", typeof(string));
                DtValor_MT.Columns.Add("ZIPCODE", typeof(string));
                DtValor_MT.Columns.Add("DLIBRES_VENTA", typeof(Int32));

                Session["DtValor_AT"] = DtValor_AT;
                Session["DtValor_MT"] = DtValor_MT;
                Session["DtValor_TT"] = DtValor_TT;
                Session["DtTarifaLCL"] = DtTarifaLCL;

                Session["DtSeleccionFCL"] = null;
                Session["DtSeleccionLCL"] = null;
                Session["DtSeleccionAE"] = null;
                Session["DtAdicionalesFCLFIJOS"] = null;
                Session["DtAdicionalesLCLFIJOS"] = null;
                Session["DtAdicionalesADUFIJOS"] = null;
                Session["DtAdicionalesADUFOPC"] = null;
                Session["DtAdicionalesAEFIJOS"] = null;
                Session["DtAdicionalesAEOPC"] = null;
                Session["DtAdicionalesFCLFOPC"] = null;
                Session["DtAdicionalesLCLFOPC"] = null;
                Session["DtAdicionalesTRTFIJOS"] = null;
                Session["DtAdicionalesTRTFOPC"] = null;
                Session["DtCargosORGDES_fijo"] = null;
                Session["DtCargosORGDES_Opc"] = null;
                Session["DtCargosORGZpc_fijo"] = null;
                Session["DtCargosORGZpc_Opc"] = null;
            }
            else
            {
                if (Session["DtValor_MT"] != null)
                {
                    DtValor_MT = (DataTable)Session["DtValor_MT"];
                    GrdValorMT.DataSource = DtValor_MT;
                }
                if (Session["DtValor_AT"] != null)
                {
                    DtValor_AT = (DataTable)Session["DtValor_AT"];
                }
                if (Session["DtTarifaLCL"] != null)
                {
                    DtValor_AT = (DataTable)Session["DtTarifaLCL"];
                }
                if (Session["DtValor_TT"] != null)
                {
                    DtValor_TT = (DataTable)Session["DtValor_TT"];
                    GrdValorTT.DataSource = DtValor_TT;
                }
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

        #region  ****************  Tarifas Maritimas  ***************

        protected void cboPtoOrigen_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+','+RTRIM(PAIS)) AS NOMBRE FROM PUERTO WHERE PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%' ORDER BY NMB";
            DtExterna = GetData(sqlSelectCommand);
            cboPtoOrigen.ClearSelection();
            cboPtoOrigen.Items.Clear();
            cboPtoOrigen.DataSource = DtExterna;
            cboPtoOrigen.DataTextField = "NOMBRE";
            cboPtoOrigen.DataValueField = "CODIGO";
            cboPtoOrigen.Font.Size = 8;
            cboPtoOrigen.Font.Name = "Tahoma";
            cboPtoOrigen.DataBind();
        }

        protected void cboPtoDestino_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+','+RTRIM(PAIS)) AS NOMBRE FROM PUERTO WHERE PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%' ORDER BY NMB";
            DtExterna = GetData(sqlSelectCommand);
            cboPtoDestino.ClearSelection();
            cboPtoDestino.Items.Clear();
            cboPtoDestino.DataSource = DtExterna;
            cboPtoDestino.DataTextField = "NOMBRE";
            cboPtoDestino.DataValueField = "CODIGO";
            cboPtoDestino.Font.Size = 8;
            cboPtoDestino.Font.Name = "Tahoma";
            cboPtoDestino.DataBind();
        }

        protected void cboLinea_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "SELECT LNA,NOL,RTRIM(LNA) + ' - ' + RTRIM(NOL) AS NOMBRE FROM LINEAMAR WHERE LNA LIKE '%" + e.Text + "%' OR NOL LIKE '" + e.Text + "%' ORDER BY NOL";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboLinea.DataSource = DTLinea;
            cboLinea.DataTextField = "NOMBRE";
            cboLinea.DataValueField = "LNA";
            cboLinea.DataBind();
        }

        protected void cboComodity_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "SELECT DISTINCT TOP 20 LTRIM(RTRIM(COMODITY)) AS NOMBRE FROM VALOR_MT_NEW WHERE COMODITY<> '' AND COMODITY IS NOT NULL AND COMODITY LIKE '" + e.Text + "%' ORDER BY NOMBRE";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboComodity.DataSource = DTLinea;
            cboComodity.DataTextField = "NOMBRE";
            cboComodity.DataValueField = "NOMBRE";
            cboComodity.DataBind();

        }


        protected void btnDetalleCargos_Click(object sender, EventArgs e)
        {
            Session["DtSeleccionFCL"] = null;

            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
            }
            if (Session["DtValor_MT"] != null)
            {
                DtValor_MT = (DataTable)Session["DtValor_MT"];
            }
            if (DtSeleccionFCL.Rows.Count > 0)
            {
                //ActualizaGrillaFCL(0);
            }
            else
            {
                DtValor_MT.Clear();
                GrdValorMT.DataSource = null;
            }

            bool encontro = false;
            foreach (RadComboBoxItem rcbItem in cboTamano.Items)
            {
                if (rcbItem.Checked == true)
                {
                    if (rcbItem.Value == "NOR")
                        encontro = true;
                    foreach (RadComboBoxItem TcItem in cbotipoCntr.Items)
                    {
                        if (TcItem.Checked == true)
                        {
                            encontro = true;
                        }
                    }
                }
            }

            if (cboInbound.SelectedValue != null && cboInbound.SelectedValue != "" && encontro)
            {
                string strSQL = "", ImpExp = "", tam = "", lna = "", pod = "", pol = "";
                int Cuenta = 1;
                ImpExp = cboInbound.SelectedValue.Trim();
                tam = cboTamano.SelectedValue.Trim() != "" ? cboTamano.SelectedValue.Trim() : "";
                lna = cboLinea.SelectedValue.Trim() != "" ? cboLinea.SelectedValue.Trim() : "";
                pod = cboPtoDestino.SelectedValue.Trim() != "" ? cboPtoDestino.SelectedValue.Trim() : "";
                pol = cboPtoOrigen.SelectedValue.Trim() != "" ? cboPtoOrigen.SelectedValue.Trim() : "";
                string tipocnt = "";
                //***********  selecciona valores en el seguro ******************
                //cboTipoModalidadSeg.SelectedValue = "FCL";
                //cboImpoExpoSeguro.SelectedValue = cboInbound.SelectedValue;
                //************************************************************

                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                {
                    if (rcbItem.Checked == true)
                    {
                        if (rcbItem.Value == "NOR")
                        {
                            tipocnt = "";
                            tam = rcbItem.Value.Trim();
                            DataTable DtCargos = new DataTable();
                            strSQL = "Exec sp_Busca_Valor_MT '01'," + ImpExp + ",'" + tam + "','" + pol + "','" + pod + "','" + lna + "','FCL','','" + txtCodgoTarifa.Text.Trim() + "','" + tipocnt + "'";
                            DtCargos = GetData(strSQL);
                            if (DtCargos.Rows.Count > 0)
                            {
                                AgregarCargos(DtCargos, Cuenta);
                            }
                        }
                        else
                        {
                            foreach (RadComboBoxItem TcItem in cbotipoCntr.Items)
                            {
                                if (TcItem.Checked == true)
                                {
                                    tipocnt = TcItem.Value.Trim();
                                    tam = rcbItem.Value.Trim();
                                    DataTable DtCargos = new DataTable();
                                    strSQL = "Exec sp_Busca_Valor_MT '01'," + ImpExp + ",'" + tam + "','" + pol + "','" + pod + "','" + lna + "','FCL','','" + txtCodgoTarifa.Text.Trim() + "','" + tipocnt + "'";
                                    DtCargos = GetData(strSQL);
                                    if (DtCargos.Rows.Count > 0)
                                    {
                                        AgregarCargos(DtCargos, Cuenta);
                                    }
                                }
                            }
                        }
                    }
                }

                DtValor_MT = (DataTable)Session["DtValor_MT"];
                GrdValorMT.DataSource = DtValor_MT;
                GrdValorMT.DataBind();

                DtULSHandling.Clear();
                ImpExp = "1";
                strSQL = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'FCL','"+ pod + "'";

                DtULSHandling = GetData(strSQL);
                if (DtULSHandling.Rows.Count > 0)
                {
                    GrvULSh.DataSource = DtULSHandling;
                    GrvULSh.DataBind();

                    if (GrvULSh.Rows.Count > 0)
                    {
                        foreach (GridViewRow wrow in GrvULSh.Rows)
                        {
                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                            System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                            System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                            if (wvalor == 0)
                            {
                                CMINIMA.ReadOnly = true;
                            }

                            if (cNombre.Text.Trim() == "COLLECT FEE")
                            {
                                wdrop.Items.Add(new ListItem("PORCENTAJE"));
                            }
                            else
                            {
                                wdrop.Items.Add(new ListItem("BL"));
                                wdrop.Items.Add(new ListItem("CNTR"));
                                wdrop.Items.Add(new ListItem("EMBARQUE"));
                            }
                        }
                    }
                    Session["DtULSHandling"] = DtULSHandling;
                }

                ActualizaSeleccionFCL();
            }
            else
            {
                RadNotificationMensajes.Show("El tamaño y el tipo de tipo de contenedor SON OBLIGATORIOS !! " );
            }
            
        }

        protected void GrdValorMT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                DataRow[] Dr;

                //ActualizaGrillaFCL(0);

                if (Session["DtValor_MT"] != null)
                {
                    DtValor_MT = (DataTable)Session["DtValor_MT"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = GrdValorMT.Rows[index];

                            KeyValor = GrdValorMT.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtValor_MT.Select("NUMERO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                Dr[0].AcceptChanges();

                                Session["DtValor_MT"] = DtValor_MT;
                                GrdValorMT.DataSource = DtValor_MT;
                                GrdValorMT.DataBind();
                            }

                            break;
                        case "Seleccionar":

                            int indice = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemA = GrdValorMT.Rows[indice];

                            KeyValor = GrdValorMT.DataKeys[indice].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;
                            string tipocnt = "";
                            string ImpExp = cboInbound.SelectedValue.Trim();

                            Dr = DtValor_MT.Select("NUMERO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {
                                //txtCodigoAllin.Text = "";
                                //txtNombreAllin.Text = "";
                                //txtMonedaAllin.Text = "";
                                //txtTarifaAllin.Text = "";
                                //txtMargenAllin.Text = "0";
                                //txtFechaAllin.Text = "";
                                //txtCobroPorAllin.Text = "";

                                CodOrg.Value = Dr[0]["PTO_ORI"].ToString().Trim();
                                CodDest.Value = Dr[0]["PTO_DES"].ToString().Trim();
                                Codagt.Value = Dr[0]["AGENTE"].ToString().Trim();
                                Codlna.Value = Dr[0]["LINEA"].ToString().Trim();
                                Codcnt.Value = Dr[0]["TIPOCNTR"].ToString().Trim();

                                string tam = Dr[0]["TIPOCNTR"].ToString().Trim();
                                string lna = Dr[0]["LINEA"].ToString().Trim();

                                DtValor_MT = (DataTable)Session["DtValor_MT"];
                                //DtRecargoALLin = DtValor_MT.Copy();
                                DtRecargoALLin = GetData("EXEC sp_busca_TarifaALLIN '','','', 1,''");
                                //DtRecargoALLin.Clear();

                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        if (rcbItem.Value == "NOR")
                                        {
                                            tipocnt = "";
                                            tam = rcbItem.Value.Trim();
                                            DataTable DtCargos = new DataTable();
                                            if (CodDest.Value.Contains("CTG") || CodDest.Value.Contains("CARTAGENA") || CodDest.Value.Contains("BUN") || CodDest.Value.Contains("BUENAVENTURA"))
                                            {
                                                DtCargos = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                                            }
                                            else
                                            {
                                                DtCargos = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 1,'','" + tipocnt + "'");
                                            }

                                            if (DtCargos.Rows.Count > 0)
                                            {
                                                foreach (DataRow rg in DtCargos.Rows)
                                                {
                                                    DtRecargoALLin.Rows.Add(rg.ItemArray);
                                                }
                                            }
                                        }
                                        else 
                                        { 
                                            foreach (RadComboBoxItem TcItem in cbotipoCntr.Items)
                                            {
                                                if (TcItem.Checked == true)
                                                {
                                                    tipocnt = TcItem.Value.Trim();
                                                    tam = rcbItem.Value.Trim();
                                                    DataTable DtCargos = new DataTable();
                                                    if (CodDest.Value.Contains("CTG") || CodDest.Value.Contains("CARTAGENA") || CodDest.Value.Contains("BUN") || CodDest.Value.Contains("BUENAVENTURA"))
                                                    {
                                                        DtCargos = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                                                    }
                                                    else
                                                    {
                                                        DtCargos = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 1,'','" + tipocnt + "'");
                                                    }

                                                    if (DtCargos.Rows.Count > 0)
                                                    {
                                                        foreach (DataRow rg in DtCargos.Rows)
                                                        {
                                                            DtRecargoALLin.Rows.Add(rg.ItemArray);
                                                        }
                                                    }
                                                }
                                            }
                                        }

                                    }
                                }
                                
                                if (DtRecargoALLin.Rows.Count > 0)
                                {
                                    GrvAllinFCL.DataSource = DtRecargoALLin;
                                    GrvAllinFCL.DataBind();
                                    Session["DtRecargoALLin"] = DtRecargoALLin;
                                }

                                //DtAdicionalesFCLFIJOS = DtValor_MT.Copy();
                                DtAdicionalesFCLFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_FCL '','','', 0, 1,''");   //  Inicializar el Datatable para agregar item automatico 'DtRecargoALLin.Rows.Add(rg.ItemArray)'
                                DtAdicionalesFCLFIJOS.Clear();
                                
                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        if (rcbItem.Value == "NOR")
                                        {
                                            tipocnt = "";
                                            DataTable DtCargos = new DataTable();
                                            tam = rcbItem.Value.Trim();
                                            if (CodDest.Value.Contains("CTG") || CodDest.Value.Contains("CARTAGENA") || CodDest.Value.Contains("BUN") || CodDest.Value.Contains("BUENAVENTURA"))
                                            {
                                                DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                                            }
                                            else
                                            {
                                                DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 1,'','" + tipocnt + "'");
                                            }

                                            if (DtCargos.Rows.Count > 0)
                                            {
                                                foreach (DataRow rg in DtCargos.Rows)
                                                {
                                                    DtAdicionalesFCLFIJOS.Rows.Add(rg.ItemArray);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            foreach (RadComboBoxItem TcItem in cbotipoCntr.Items)
                                            {
                                                if (TcItem.Checked == true)
                                                {
                                                    tipocnt = TcItem.Value.Trim();
                                                    DataTable DtCargos = new DataTable();
                                                    tam = rcbItem.Value.Trim();
                                                    if (CodDest.Value.Contains("CTG") || CodDest.Value.Contains("CARTAGENA") || CodDest.Value.Contains("BUN") || CodDest.Value.Contains("BUENAVENTURA"))
                                                    {
                                                        DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                                                    }
                                                    else
                                                    {
                                                        DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 1,'','" + tipocnt + "'");
                                                    }

                                                    if (DtCargos.Rows.Count > 0)
                                                    {
                                                        foreach (DataRow rg in DtCargos.Rows)
                                                        {
                                                            DtAdicionalesFCLFIJOS.Rows.Add(rg.ItemArray);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }


                                if (DtAdicionalesFCLFIJOS.Rows.Count > 0)
                                {
                                    foreach (DataRow dr in DtAdicionalesFCLFIJOS.Rows)
                                    {
                                        dr["PTO_ORI"] = Dr[0]["PTO_ORI"].ToString().Trim();
                                        dr["PTO_DES"] = Dr[0]["PTO_DES"].ToString().Trim();
                                        dr["AGENTE"] = Dr[0]["AGENTE"].ToString().Trim();
                                        dr["LINEA"] = Dr[0]["LINEA"].ToString().Trim();
                                        //dr["TIPOCNTR"] = Dr[0]["TIPOCNTR"].ToString().Trim();
                                    }
                                }

                                grdAdicionalFCLFIJOS.DataSource = DtAdicionalesFCLFIJOS;
                                grdAdicionalFCLFIJOS.DataBind();
                                chkAll.Checked = false;

                                Session["DtAdicionalesFCLFIJOS"] = DtAdicionalesFCLFIJOS;

                                //***** OPCIONALES ***
                                DtAdicionalesFCLFOPC = GetData("EXEC sp_busca_TarifaAdicionales_FCL '','','', 0, 1,''");   //  Inicializar el Datatable para agregar item automatico 'DtRecargoALLin.Rows.Add(rg.ItemArray)'
                                DtAdicionalesFCLFOPC.Clear();

                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        if (rcbItem.Value == "NOR")
                                        {
                                            tipocnt = "";
                                            DataTable DtCargos = new DataTable();
                                            tam = rcbItem.Value.Trim();
                                            if (CodDest.Value.Contains("CTG") || CodDest.Value.Contains("CARTAGENA") || CodDest.Value.Contains("BUN") || CodDest.Value.Contains("BUENAVENTURA"))
                                            {
                                                DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                                            }
                                            else
                                            {
                                                DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 1,'','" + tipocnt + "'");
                                            }

                                            if (DtCargos.Rows.Count > 0)
                                            {
                                                foreach (DataRow rg in DtCargos.Rows)
                                                {
                                                    DtAdicionalesFCLFOPC.Rows.Add(rg.ItemArray);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            foreach (RadComboBoxItem TcItem in cbotipoCntr.Items)
                                            {
                                                if (TcItem.Checked == true)
                                                {
                                                    tipocnt = TcItem.Value.Trim();
                                                    DataTable DtCargos = new DataTable();
                                                    tam = rcbItem.Value.Trim();
                                                    if (CodDest.Value.Contains("CTG") || CodDest.Value.Contains("CARTAGENA") || CodDest.Value.Contains("BUN") || CodDest.Value.Contains("BUENAVENTURA"))
                                                    {
                                                        DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                                                    }
                                                    else
                                                    {
                                                        DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 1,'','" + tipocnt + "'");
                                                    }

                                                    if (DtCargos.Rows.Count > 0)
                                                    {
                                                        foreach (DataRow rg in DtCargos.Rows)
                                                        {
                                                            DtAdicionalesFCLFOPC.Rows.Add(rg.ItemArray);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                                if (DtAdicionalesFCLFOPC.Rows.Count > 0)
                                {
                                    foreach (DataRow dr in DtAdicionalesFCLFOPC.Rows)
                                    {
                                        dr["PTO_ORI"] = Dr[0]["PTO_ORI"].ToString().Trim();
                                        dr["PTO_DES"] = Dr[0]["PTO_DES"].ToString().Trim();
                                        dr["AGENTE"] = Dr[0]["AGENTE"].ToString().Trim();
                                        dr["LINEA"] = Dr[0]["LINEA"].ToString().Trim();
                                        //dr["TIPOCNTR"] = Dr[0]["TIPOCNTR"].ToString().Trim();
                                    }
                                }
                                grdAdicionOpc.DataSource = DtAdicionalesFCLFOPC;
                                grdAdicionOpc.DataBind();

                                Session["DtAdicionalesFCLFOPC"] = DtAdicionalesFCLFOPC;
                                //*****************
                                string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

                                //GrdValorMT.DataSource = DtValor_MT;
                                //GrdValorMT.DataBind();
                                //ActualizaSeleccionFCL();

                                if (Session["DtSeleccionFCL"] != null)
                                {
                                    DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                                    grdSeleccion.DataSource = DtSeleccionFCL;
                                    grdSeleccion.DataBind();
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void btnGuardarCot_Click(object sender, EventArgs e)
        {

            string commSQL = "EXEC Sp_ConsultaDcto_QT";
            DataTable DtExterna = new DataTable();
            DtExterna = GetData(commSQL);
            if (DtExterna.Rows.Count > 0)
            {
                nro_cotizacion = DtExterna.Rows[0]["NUMERO"].ToString().Trim();
                Session["nro_cotizacion"] = nro_cotizacion;
                string cadena = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                SqlConnection connection = new SqlConnection(cadena);
                connection.Open();
                string sqlUpdateCommand = " UPDATE DOCUMENT SET DOC_NUMDOC = (SELECT MAX(CONVERT(INT, BLS) + 1) FROM COTIZABO WHERE TDC = 'QN') WHERE DOCUMENTO = 'QN'";
                SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                Sqlcommand.ExecuteNonQuery();
                connection.Close();
            }

            string strSQL = "", Numero_cotiza = "", modalidad = "", pod = "", pol = "", Exp_Imp = "", ciuorg = "", ciuddest = "", aerori="", aerdest="", vendedor="";
            int tienSeg = 0, tieneAdu = 0, tieneTer = 0;

            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
            vendedor = persona.usuario;

            DataRow[] Dtr;

            try
            {
                if (Session["DtSeleccionAE"] != null)
                {
                    DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                    Dtr = DtSeleccionAE.Select("CODIGOGP='06'", "");
                    if(Dtr.Length>0)
                    {
                        tienSeg = 1;
                    }
                    Dtr = DtSeleccionAE.Select("CODIGOGP='08'", "");
                    if (Dtr.Length > 0)
                    {
                        tieneAdu = 1;
                    }
                    Dtr = DtSeleccionAE.Select("CODIGOGP='07'", "");
                    if (Dtr.Length > 0)
                    {
                        tieneTer = 1;
                    }
                    
                }

                if (Session["DtSeleccionFCL"] != null)
                {
                    DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                    Dtr = DtSeleccionFCL.Select("CODIGOGP='06'", "");
                    if (Dtr.Length > 0)
                    {
                        tienSeg = 1;
                    }
                    Dtr = DtSeleccionFCL.Select("CODIGOGP='08'", "");
                    if (Dtr.Length > 0)
                    {
                        tieneAdu = 1;
                    }
                    Dtr = DtSeleccionFCL.Select("CODIGOGP='07'", "");
                    if (Dtr.Length > 0)
                    {
                        tieneTer = 1;
                    }
                }

                if (Session["DtSeleccionLCL"] != null)
                {
                    DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                    Dtr = DtSeleccionLCL.Select("CODIGOGP='06'", "");
                    if (Dtr.Length > 0)
                    {
                        tienSeg = 1;
                    }
                    Dtr = DtSeleccionLCL.Select("CODIGOGP='08'", "");
                    if (Dtr.Length > 0)
                    {
                        tieneAdu = 1;
                    }
                    Dtr = DtSeleccionLCL.Select("CODIGOGP='07'", "");
                    if (Dtr.Length > 0)
                    {
                        tieneTer = 1;
                    }
                }

                if (Session["tipoCotizacion"] != null)
                {
                    tipoCotizacion = (string)Session["tipoCotizacion"];
                }

                nro_cotizacion = (string)Session["nro_cotizacion"];

                //DataTable DtExterna = new DataTable();
                DataTable DtCotiza = new DataTable();
                DataTable DtCargosQT = new DataTable();
                DataTable DtCargaQT = new DataTable();
                DataTable DtCotizacion = new DataTable();

                string wCliente = "";
                if (cboCuentaCrm.SelectedValue != null && cboCuentaCrm.SelectedValue != "")
                    wCliente = cboCuentaCrm.Text.Trim();

                if (cboInbOutAereo.SelectedValue != null && cboInbOutAereo.SelectedValue != "")
                {
                    Exp_Imp = cboInbOutAereo.SelectedValue.Trim() == "1" ? "I" : "E";
                }

                if (cboInbound.SelectedValue != null && cboInbound.SelectedValue != "")
                {
                    Exp_Imp = cboInbound.SelectedValue.Trim() == "1" ? "I" : "E";
                }

                if (cboImpoExpoLCL.SelectedValue != null && cboImpoExpoLCL.SelectedValue != "")
                {
                    Exp_Imp = cboImpoExpoLCL.SelectedValue.Trim() == "1" ? "I" : "E";
                }

                Exp_Imp= Exp_Imp == "" ? "I" : Exp_Imp;

                if (DtSeleccionFCL.Rows.Count > 0)
                {
                    modalidad = "FCL";
                    DtCotizacion = GetData("SELECT * FROM COTIZACION_TARIF_FCL WHERE COTIZACION_NRO = '00' AND TERCERO = '" + cboCuentaCrm.SelectedValue.Trim() + "'");
                }
                if (DtSeleccionLCL.Rows.Count > 0)
                {
                    modalidad = "LCL";
                    DtCotizacion = GetData("SELECT * FROM COTIZACION_TARIF_LCL WHERE COTIZACION_NRO = '00' AND TERCERO = '" + cboCuentaCrm.SelectedValue.Trim() + "'");
                }
                if (DtSeleccionAE.Rows.Count > 0)
                {
                    modalidad = "AIR";
                    DtCotizacion = GetData("SELECT * FROM COTIZACION_TARIF_AE WHERE COTIZACION_NRO = '00' AND TERCERO = '" + cboCuentaCrm.SelectedValue.Trim() + "'");
                }

                if (cboModalidadT.SelectedValue != null && cboModalidadT.SelectedValue != "")
                {
                    if(DtSeleccionAE.Rows.Count == 0  && DtSeleccionFCL.Rows.Count == 0 && DtSeleccionLCL.Rows.Count == 0)
                        modalidad = "FCL";
                }

                if (cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "")
                {
                    pol = cboPtoOrigen.SelectedValue.Trim();
                }
                if (cboPtoOrigLCL.SelectedValue != null && cboPtoOrigLCL.SelectedValue != "")
                {
                    pol = cboPtoOrigLCL.SelectedValue.Trim();
                }
                if (cboCiuOrigen.SelectedValue != null && cboCiuOrigen.SelectedValue != "")
                {
                    aerori = cboCiuOrigen.SelectedValue.Trim();
                }
                if (cboOrigenT.SelectedValue != null && cboOrigenT.SelectedValue != "")
                {
                    ciuorg = cboOrigenT.SelectedValue.Trim();
                }
                if (cboPtoDestino.SelectedValue != null && cboPtoDestino.SelectedValue != "")
                {
                    pod = cboPtoDestino.SelectedValue.Trim();
                }
                if (cboPtoDestLCL.SelectedValue != null && cboPtoDestLCL.SelectedValue != "")
                {
                    pod = cboPtoDestLCL.SelectedValue.Trim();
                }
                if (cboCiuDestino.SelectedValue != null && cboCiuDestino.SelectedValue != "")
                {
                    aerdest = cboCiuDestino.SelectedValue.Trim();
                }
                if (cboDestinoT.SelectedValue != null && cboDestinoT.SelectedValue != "")
                {
                    ciuddest = cboDestinoT.SelectedValue.Trim();
                }

                //strSQL = "EXEC Sp_ConsultaDcto_QT";
                //DtExterna = GetData(strSQL);

                if (nro_cotizacion != "")
                {
                    //Numero_cotiza = DtExterna.Rows[0]["NUMERO"].ToString().Trim();
                    Numero_cotiza = nro_cotizacion;
                    strSQL = "SELECT * FROM COTIZABO WHERE 1=2";
                    DtCotiza = GetData(strSQL);
                    strSQL = "SELECT * FROM DETCARGOC WHERE 1=2";
                    DtCargosQT = GetData(strSQL);
                    strSQL = "SELECT * FROM DETCARGAC WHERE 1=2";
                    DtCargaQT = GetData(strSQL);

                    DataRow rgCtC = DtCotiza.NewRow();

                    rgCtC["TDC"] = "QN";
                    rgCtC["BLS"] = Numero_cotiza.Trim();
                    rgCtC["CLT"] = wCliente;
                    rgCtC["POF"] = "";
                    rgCtC["POV"] = "";
                    rgCtC["TOM"] = modalidad;
                    rgCtC["FCB"] = Convert.ToDateTime(DateTime.Today);
                    rgCtC["LGE"] = ciuddest;
                    rgCtC["PUNTORIG"] = ciuorg;
                    rgCtC["TOTF"] = 0;
                    rgCtC["DISCH"] = pod.Trim();
                    rgCtC["DESCRT"] = tipoCotizacion;
                    rgCtC["EXP_IMP"] = Exp_Imp.Trim();
                    rgCtC["FACTURA"] = 0;
                    rgCtC["CERRADO"] = 0;
                    rgCtC["COMISGENER"] = txtContacto.Text.Trim();
                    rgCtC["TER_FACT"] = cboCuentaCrm.SelectedValue;
                    rgCtC["SUCUR_CLIE"] = "";
                    rgCtC["ORIGCARGA"] = pol == "" ? aerori.Trim() : pol.Trim();
                    rgCtC["PUNTORIG"] = "";
                    rgCtC["PRT"] = pol;
                    rgCtC["COMENTARIO"] = "";
                    rgCtC["AIRPORIG"] = aerori.Trim();
                    rgCtC["AIRPDEST"] = aerdest.Trim();
                    rgCtC["COD_VEND"] = vendedor;
                    rgCtC["TRANSITO"] = 0;
                    rgCtC["FRECUENCIA"] = "";
                    
                    //switch(tipoCotizacion)
                    //{
                    //    case "M":
                    //        rgCtC["SEGURO"] = 0;
                    //        rgCtC["AGENCIAM"] = 0;
                    //        rgCtC["AEREO"] = 0;
                    //        rgCtC["MARITIMO"] = 1 ;
                    //        rgCtC["TERRESTRE"] = 0;
                    //        rgCtC["INCOTER"] = "";
                    //        rgCtC["BLOQUEAR"] = 0;
                    //        break;
                    //}

                    rgCtC["SEGURO"] = tienSeg;
                    rgCtC["AGENCIAM"] = tieneAdu;
                    rgCtC["AEREO"] = aerori != "" ? 1 : 0;
                    rgCtC["MARITIMO"] = pol != "" ? 1 : 0;
                    rgCtC["TERRESTRE"] = tieneTer;
                    rgCtC["INCOTER"] = "";
                    rgCtC["BLOQUEAR"] = 0;

                    DtCotiza.Rows.Add(rgCtC);

                    //   detcargac  ***************  ///
                    DataRow rgDga = DtCargaQT.NewRow();

                    rgDga["TDC"] = "QN";
                    rgDga["BLS"] = Numero_cotiza.Trim();
                    rgDga["TIPO_MERCA"] = "";
                    rgDga["NUM_ITEM"] = 1;
                    rgDga["PQT"] = 1;
                    rgDga["GRW"] = 0;
                    rgDga["MSM"] = 0;
                    rgDga["ESTC"] = "";
                    rgDga["IDEN"] = "";
                    if (cboTamano.SelectedValue != "" && cboTamano.SelectedValue != null)
                    {
                        rgDga["TYPO"] = cboTamano.SelectedValue.Trim().Substring(2, 2);
                        rgDga["CNTR_SIZE"] = cboTamano.SelectedValue.Trim().Substring(0, 2);
                    }
                    else
                    {
                        rgDga["TYPO"] = "";
                        rgDga["CNTR_SIZE"] = "";
                    }
                    rgDga["DESCRIP"] = "";
                    rgDga["TIPOCARGA"] = "";
                    rgDga["UNDPESO"] = "";
                    rgDga["UNDMEDID"] = "";
                    rgDga["CANT_CNTR"] = 1;
                    rgDga["REGLAS"] = "";
                    rgDga["ALTO"] = 0;
                    rgDga["LARGO"] = 0;
                    rgDga["ANCHO"] = 0;
                    rgDga["DES_LCL"] = 1;
                    rgDga["BLOQUEAR"] = 0;

                    DtCargaQT.Rows.Add(rgDga);

                    //   detcargoc  ***************  ///

                    int nitem = 1;
                    object Valorfijo;
                    decimal defini_PT = 0;
                    if (DtSeleccionFCL.Rows.Count > 0)
                    {
                        //Valorfijo = DtSeleccionFCL.Compute("SUM(MARGEN_UT)", "CARGO_FIJO=1");
                        //defini_PT = Convert.IsDBNull(Valorfijo) ? 0 : Convert.ToDecimal(Valorfijo);

                        foreach (DataRow RgC in DtCotizacion.Rows)
                        {
                            decimal xmargen = Convert.ToDecimal(RgC["MARGEN_SUGERIDO"]);
                            //decimal xprofit = Convert.ToDecimal(RgC["PROFIT_AGT"]);
                            //decimal xminima = Convert.ToDecimal(RgC["MINIMA"]);
                            decimal xvalor = Convert.ToDecimal(RgC["VALOR"]);
                            decimal xdifer = xvalor - xmargen;

                            DataRow rgDgo = DtCargosQT.NewRow();
                            rgDgo["TDC"] = "QN";
                            rgDgo["BLS"] = Numero_cotiza.Trim();
                            rgDgo["NUM_ITEM"] = nitem;
                            rgDgo["CGO"] = RgC["CODIGO"].ToString().Trim();
                            rgDgo["COST_COLL"] = 0;
                            rgDgo["COST_PRP"] = xdifer;
                            rgDgo["DESCR"] = RgC["NOMBRE_CGO"].ToString().Trim();
                            rgDgo["RATE"] = 0;
                            rgDgo["RATE_PER"] = RgC["COBRO_POR"].ToString().Trim();
                            rgDgo["PAGA"] = "";
                            rgDgo["ITEM_NO"] = RgC["CODIGO_CT"].ToString().Trim();
                            rgDgo["COBRO_POR"] = RgC["COBRO_POR"].ToString().Trim();
                            rgDgo["VENT_COLL"] = 0;
                            rgDgo["VENT_PRP"] = Convert.ToDecimal(RgC["VALOR"]);
                            rgDgo["MARG_PRP"] = Convert.ToDecimal(RgC["MARGEN_SUGERIDO"]); 
                            rgDgo["MARG_COLL"] = 0;
                            rgDgo["MONEDA"] = RgC["MONEDA"].ToString().Trim();
                            rgDgo["TIPOACT"] = "COLOMBIA";
                            rgDgo["COMENT"] = RgC["COMENTARIO"].ToString().Trim();
                            rgDgo["ORDEN"] = 0;
                            rgDgo["BLOQUEAR"] = 0;
                            rgDgo["INGRESO"] = RgC["INGRESO_PT"].ToString().Trim();
                            rgDgo["IVA"] = RgC["IVA"].ToString().Trim();

                            DtCargosQT.Rows.Add(rgDgo);
                            nitem = nitem + 1;
                        }
                    }

                    if (DtSeleccionLCL.Rows.Count > 0)
                    {
                        //Valorfijo = DtSeleccionLCL.Compute("SUM(MARGEN_SUGERIDO)", "CARGO_FIJO=1");
                        //defini_PT = Convert.IsDBNull(Valorfijo) ? 0 : Convert.ToDecimal(Valorfijo);

                        foreach (DataRow RgC in DtCotizacion.Rows)
                        {

                            decimal xminima = Convert.ToDecimal(RgC["MINIMA"]);
                            decimal xvalor = Convert.ToDecimal(RgC["VALOR"]);
                            decimal AeValor = Convert.ToDecimal(RgC["RECARGO_AGENTE"]);
                            decimal mrgAdic = Convert.ToDecimal(RgC["MARGEN_SUGERIDO"]);
                            decimal Margen = Convert.ToDecimal(RgC["MRGW5_TON8"]);

                            decimal xdifer = xvalor - Margen;

                            if (RgC["CODIGO"].ToString().Trim() != "201" && AeValor > 0)
                            {
                                xvalor = AeValor;
                                xdifer = xvalor - mrgAdic;
                                Margen = mrgAdic;
                            }

                            DataRow rgDgo = DtCargosQT.NewRow();
                            rgDgo["TDC"] = "QN";
                            rgDgo["BLS"] = Numero_cotiza.Trim();
                            rgDgo["NUM_ITEM"] = nitem;
                            rgDgo["CGO"] = RgC["CODIGO"].ToString().Trim();
                            rgDgo["COST_COLL"] = 0;
                            rgDgo["COST_PRP"] = xdifer;
                            rgDgo["DESCR"] = RgC["NOMBRE_CGO"].ToString().Trim();
                            rgDgo["RATE"] = 0;
                            rgDgo["RATE_PER"] = RgC["COBRO_POR"].ToString().Trim();
                            rgDgo["PAGA"] = "";
                            rgDgo["ITEM_NO"] = RgC["CODIGO_CT"].ToString().Trim();
                            rgDgo["COBRO_POR"] = RgC["COBRO_POR"].ToString().Trim();
                            rgDgo["VENT_COLL"] = 0;
                            rgDgo["VENT_PRP"] = xvalor;
                            rgDgo["MARG_PRP"] = Margen;
                            rgDgo["MARG_COLL"] = 0;
                            rgDgo["MONEDA"] = RgC["MONEDA"].ToString().Trim();
                            rgDgo["TIPOACT"] = "COLOMBIA";
                            rgDgo["COMENT"] = RgC["COMENTARIO"].ToString().Trim();
                            rgDgo["ORDEN"] = 0;
                            rgDgo["BLOQUEAR"] = 0;
                            rgDgo["INGRESO"] = RgC["INGRESO_PT"].ToString().Trim();
                            rgDgo["IVA"] = RgC["IVA"].ToString().Trim();

                            DtCargosQT.Rows.Add(rgDgo);
                            nitem = nitem + 1;
                        }
                    }

                    if (DtSeleccionAE.Rows.Count > 0)
                    {

                        foreach (DataRow RgC in DtCotizacion.Rows)
                        {

                            decimal xminima = Convert.ToDecimal(RgC["MINIMA"]);
                            decimal xvalor = Convert.ToDecimal(RgC["VALOR"]);
                            decimal AeValor = Convert.ToDecimal(RgC["RECARGO_AGENTE"]);
                            decimal mrgAdic = Convert.ToDecimal(RgC["MARGEN_SUGERIDO"]);
                            decimal Margen = Convert.ToDecimal(RgC["MRGKG45"]);

                            decimal xdifer = xvalor - Margen;

                            if (RgC["CODIGO"].ToString().Trim() != "201" && AeValor > 0)
                            {
                                xvalor = AeValor;
                                xdifer = xvalor - mrgAdic;
                                Margen = mrgAdic;
                            }

                            DataRow rgDgo = DtCargosQT.NewRow();
                            rgDgo["TDC"] = "QN";
                            rgDgo["BLS"] = Numero_cotiza.Trim();
                            rgDgo["NUM_ITEM"] = nitem;
                            rgDgo["CGO"] = RgC["CODIGO"].ToString().Trim();
                            rgDgo["COST_COLL"] = 0;
                            rgDgo["COST_PRP"] = xdifer;
                            rgDgo["DESCR"] = RgC["NOMBRE_CGO"].ToString().Trim();
                            rgDgo["RATE"] = 0;
                            rgDgo["RATE_PER"] = RgC["COBRO_POR"].ToString().Trim();
                            rgDgo["PAGA"] = "";
                            rgDgo["ITEM_NO"] = RgC["CODIGO_CT"].ToString().Trim();
                            rgDgo["COBRO_POR"] = RgC["COBRO_POR"].ToString().Trim();
                            rgDgo["VENT_COLL"] = 0;
                            rgDgo["VENT_PRP"] = xvalor;
                            rgDgo["MARG_PRP"] = Margen;
                            rgDgo["MARG_COLL"] = 0;
                            rgDgo["MONEDA"] = RgC["MONEDA"].ToString().Trim();
                            rgDgo["TIPOACT"] = "COLOMBIA";
                            rgDgo["COMENT"] = RgC["COMENTARIO"].ToString().Trim();
                            rgDgo["ORDEN"] = 0;
                            rgDgo["BLOQUEAR"] = 0;
                            rgDgo["INGRESO"] = RgC["INGRESO_PT"].ToString().Trim();
                            rgDgo["IVA"] = RgC["IVA"].ToString().Trim();

                            DtCargosQT.Rows.Add(rgDgo);
                            nitem = nitem + 1;
                        }
                    }
                    string cadena = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

                    using (SqlConnection connection = new SqlConnection(cadena))
                    {
                        connection.Open();
                        using (SqlTransaction tr = connection.BeginTransaction(System.Data.IsolationLevel.Serializable))
                        {

                            try
                            {
                                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                {

                                    if (DtCargosQT.Rows.Count > 0)
                                    {
                                        bulkCopy.DestinationTableName = "DETCARGOC";
                                        bulkCopy.WriteToServer(DtCargosQT);
                                    }

                                    if (DtCargaQT.Rows.Count > 0)
                                    {
                                        bulkCopy.DestinationTableName = "DETCARGAC";
                                        bulkCopy.WriteToServer(DtCargaQT);
                                    }

                                    if (DtCotiza.Rows.Count > 0)
                                    {
                                        bulkCopy.DestinationTableName = "COTIZABO";
                                        bulkCopy.WriteToServer(DtCotiza);
                                    }
                                }

                                string sqlUpdateCommand = " UPDATE DOCUMENT SET DOC_NUMDOC = '" + (Numero_cotiza+ 1).ToString() + "' WHERE DOCUMENTO = 'QN'";
                                SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                                Sqlcommand.Transaction = tr;
                                Sqlcommand.ExecuteNonQuery();

                                switch (modalidad)
                                {
                                    case "FCL":
                                        sqlUpdateCommand = " UPDATE COTIZACION_TARIF_FCL SET COTIZACION_NRO = '" + Numero_cotiza.Trim() + "' WHERE COTIZACION_NRO = '00' AND TERCERO = '" + cboCuentaCrm.SelectedValue.Trim() + "'";
                                        break;
                                    case "LCL":
                                        sqlUpdateCommand = " UPDATE COTIZACION_TARIF_LCL SET COTIZACION_NRO = '" + Numero_cotiza.Trim() + "' WHERE COTIZACION_NRO = '00' AND TERCERO = '" + cboCuentaCrm.SelectedValue.Trim() + "'";
                                        break;
                                    case "AIR":
                                        sqlUpdateCommand = " UPDATE COTIZACION_TARIF_AE SET COTIZACION_NRO = '" + Numero_cotiza.Trim() + "' WHERE COTIZACION_NRO = '00' AND TERCERO = '" + cboCuentaCrm.SelectedValue.Trim() + "'";
                                        break;
                                }

                                Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                                Sqlcommand.Transaction = tr;
                                Sqlcommand.ExecuteNonQuery();

                                tr.Commit();
                                connection.Close();

                                nro_cotizacion = (string)Session["nro_cotizacion"];
                                ImprimeCotizacion(Numero_cotiza, modalidad);

                                Session["nro_cotizacion"] = null;

                            }
                            catch (Exception ex)
                            {
                                string error = ex.Message;
                                tr.Rollback();
                                connection.Close();
                            }
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show("No pudo generar el reporte, por favor revise " + ex.Message);
            }

        }

        protected void btnEnviaMail_Click(object sender, EventArgs e)
        {

        }

        protected void btnVisualizar_Click(object sender, EventArgs e)
        {
            string numecot = "00";

            if (txtNumeroCotiza.Text != "")
            {

                numecot = txtNumeroCotiza.Text;
                txtNumeroCotiza.Text = "";
                string modal = "";
                string comando = "select BLS, TOM, TER_FACT from COTIZABO where TDC='QN' AND bls = '" + numecot + "'";
                string tercero = "";
                DataTable Dtcotiza = new DataTable();
                Dtcotiza = GetData(comando);
                if (Dtcotiza.Rows.Count > 0)
                {
                    tercero = Dtcotiza.Rows[0]["TER_FACT"].ToString().Trim();
                    modal = Dtcotiza.Rows[0]["TOM"].ToString().Trim();
                    ReportViewer1.Width = 1000;
                    ReportViewer1.Height = 600;
                    ReportViewer1.ProcessingMode = ProcessingMode.Remote;
                    IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("sqlreports", "Famteam..2020..", "famcargo");
                    ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                    //ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://famcloudx.famcargo.com/Reports2019/");
                    ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                    switch (modal)
                    {
                        case "FCL":
                            ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_Fcl";
                            ReportParameter[] parameters = new ReportParameter[2];
                            parameters[0] = new ReportParameter("No_cotiza", numecot);
                            parameters[1] = new ReportParameter("TERCERO", tercero);
                            ReportViewer1.ServerReport.SetParameters(parameters);
                            ReportViewer1.ServerReport.Refresh();
                            break;

                        case "LCL":
                            ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_lcl";
                            ReportParameter[] wparameters = new ReportParameter[2];
                            wparameters[0] = new ReportParameter("No_cotiza", numecot);
                            wparameters[1] = new ReportParameter("Tercero", tercero);
                            ReportViewer1.ServerReport.SetParameters(wparameters);
                            ReportViewer1.ServerReport.Refresh();
                            break;

                        case "AE": case "AIR":
                            ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_Aer";
                            ReportParameter[] xparameters = new ReportParameter[2];
                            xparameters[0] = new ReportParameter("No_cotiza", numecot);
                            xparameters[1] = new ReportParameter("Tercero", tercero);
                            ReportViewer1.ServerReport.SetParameters(xparameters);
                            ReportViewer1.ServerReport.Refresh();
                            break;
                    }


                }
                else
                {
                    RadNotificationMensajes.Show("El numero de Cotizacion no existe o esta errado");
                }
            }
            else
            {
                //nro_cotizacion = (string)Session["nro_cotizacion"];
                //ImprimeCotizacion(nro_cotizacion, XXModal.Value);
                ImprimeCotizacion("00", XXModal.Value);
            }
        }

        protected void RadTabStrip1_TabClick(object sender, RadTabStripEventArgs e)
        {
            int tabpos = RadTabStrip1.SelectedIndex;
            switch (tabpos)
            {
                case 0:
                    RadTabStrip1.Tabs[0].Selected = true;
                    break;
                case 1:
                    RadTabStrip1.Tabs[1].Selected = true;
                    break;
                case 2:
                    RadTabStrip1.Tabs[2].Selected = true;
                    break;
                case 3:
                    RadTabStrip1.Tabs[3].Selected = true;
                    break;
                case 4:
                    RadTabStrip1.Tabs[4].Selected = true;
                    break;
                case 8:
                    RadTabStrip1.Tabs[8].Selected = true;
                    break;
            }
        }

         protected void btnCargosT_Click(object sender, EventArgs e)
        {
            DtValor_TT.Clear();
            GrdValorTT.DataSource = null;

            if (cboOrigenT.SelectedValue != null && cboOrigenT.SelectedValue != "" && cboProvTerrt.SelectedValue != null && cboProvTerrt.SelectedValue != "")
            {
                string strSQL = "", tipo = "", tam = "", peso = "", pod = "", pol = "", modo = "", wtam = "", proveedor="";

                peso = "0";
                pod = cboDestinoT.Text.Trim() != "" ? cboDestinoT.SelectedValue.Trim() : "";
                pol = cboOrigenT.SelectedValue.Trim() != "" ? cboOrigenT.SelectedValue.Trim() : "";
                modo = cboModalidadT.SelectedValue.Trim();
                string wpuerto = pol;
                //if(pol.Contains("BUN") || pod.Contains("BUN"))
                //{
                //    wpuerto = "COBUN";
                //}

                //if (pol.Contains("CTG") || pod.Contains("CTG"))
                //{
                //    wpuerto = "COCTG";
                //}

                //if (pol.Contains("BOG"))
                //{
                //    wpuerto = "COBOG";
                //}
                string tipocnt = "";

                proveedor = cboProvTerrt.SelectedValue;


                string provee = "";
                if (cboProvTerrt.SelectedValue != "" && cboProvTerrt.SelectedValue != null)
                    provee = cboProvTerrt.SelectedValue.Trim();

                DataTable DtCargos = new DataTable();

                if (cboTCntrTerr.SelectedValue != "LTL")
                {
                    foreach (RadComboBoxItem rcbItem in cboTamCntr.Items)
                    {
                        if (rcbItem.Checked == true)
                        {
                            if (cboTCntrTerr.SelectedValue != "" && cboTCntrTerr.SelectedValue != null)
                            {
                                tipocnt = cboTCntrTerr.SelectedValue;
                                tam = rcbItem.Value.Trim() + tipocnt;
                                DtCargos = new DataTable();
                                strSQL = "EXEC Sp_busca_valor_tt '" + pol + "','" + pod + "','" + tipo + "','" + tam + "','" + provee + "','" + peso + "','" + modo + "'";
                                DtCargos = GetData(strSQL);
                                if (DtCargos.Rows.Count > 0)
                                {
                                    if (DtValor_TT.Rows.Count == 0)
                                        DtValor_TT = DtCargos.Copy();
                                    else
                                    {
                                        foreach (DataRow rg in DtCargos.Rows)
                                        {
                                            DtValor_TT.Rows.Add(rg.ItemArray);
                                        }
                                    }
                                    // ********************  Cargar adicionales Terrestres
                                    if (DtValor_TT.Rows.Count > 0)
                                    {
                                        GrdValorTT.DataSource = DtValor_TT;
                                        GrdValorTT.DataBind();
                                        Session["DtValor_TT"] = DtValor_TT;

                                        DtAdicionalesTRTFIJOS = DtValor_MT.Copy();
                                        DtAdicionalesTRTFIJOS.Clear();
                                        DtAdicionalesTRTFOPC = DtValor_MT.Copy();
                                        DtAdicionalesTRTFOPC.Clear();

                                        DtAdicionalesTRTFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_TT '" + tam + "','" + provee + "','" + modo + "', 1,'" + wpuerto + "'");
                                        DtAdicionalesTRTFOPC = GetData("EXEC sp_busca_TarifaAdicionales_TT '" + tam + "','" + provee + "','" + modo + "', 0,'" + wpuerto + "'");
                                        if (DtAdicionalesTRTFIJOS.Rows.Count > 0)
                                        {
                                            foreach (DataRow rp in DtAdicionalesTRTFIJOS.Rows)
                                            {
                                                rp["PTO_ORI"] = cboOrigenT.Text.Trim();
                                                rp["PTO_DES"] = cboDestinoT.Text.Trim();
                                            }

                                            lblCrgFijoTT.Visible = true;
                                            GrdTerrestreFijo.DataSource = DtAdicionalesTRTFIJOS;
                                            GrdTerrestreFijo.DataBind();
                                        }
                                        if (DtAdicionalesTRTFOPC.Rows.Count > 0)
                                        {
                                            foreach (DataRow rp in DtAdicionalesTRTFOPC.Rows)
                                            {
                                                rp["PTO_ORI"] = cboOrigenT.Text.Trim();
                                                rp["PTO_DES"] = cboDestinoT.Text.Trim();
                                            }
                                            lblCrgOpcTT.Visible = true;
                                            GrdTerrestreOpc.DataSource = DtAdicionalesTRTFOPC;
                                            GrdTerrestreOpc.DataBind();
                                        }


                                        Session["DtAdicionalesTRTFIJOS"] = DtAdicionalesTRTFIJOS;
                                        Session["DtAdicionalesTRTFOPC"] = DtAdicionalesTRTFOPC;
                                    }
                                    else
                                    {
                                        RadNotificationMensajes.Show("No se encontraron tarifas con estos requerimientos");
                                    }
                                }
                            }

                        }
                    }
                }
                else
                {
                    tam = "LTL";
                    DtCargos = new DataTable();
                    strSQL = "EXEC Sp_busca_valor_tt '" + pol + "','" + pod + "','" + tipo + "','" + tam + "','" + provee + "','" + peso + "','" + modo + "'";
                    DtCargos = GetData(strSQL);
                    if (DtCargos.Rows.Count > 0)
                    {
                        if (DtValor_TT.Rows.Count == 0)
                            DtValor_TT = DtCargos.Copy();
                        else
                        {
                            foreach (DataRow rg in DtCargos.Rows)
                            {
                                DtValor_TT.Rows.Add(rg.ItemArray);
                            }
                        }
                        // ********************  Cargar adicionales Terrestres
                        if (DtValor_TT.Rows.Count > 0)
                        {
                            GrdValorTT.DataSource = DtValor_TT;
                            GrdValorTT.DataBind();
                            Session["DtValor_TT"] = DtValor_TT;

                            DtAdicionalesTRTFIJOS = DtValor_MT.Copy();
                            DtAdicionalesTRTFIJOS.Clear();
                            DtAdicionalesTRTFOPC = DtValor_MT.Copy();
                            DtAdicionalesTRTFOPC.Clear();

                            DtAdicionalesTRTFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_TT '" + tam + "','" + provee + "','" + modo + "', 1,'" + wpuerto + "'");
                            DtAdicionalesTRTFOPC = GetData("EXEC sp_busca_TarifaAdicionales_TT '" + tam + "','" + provee + "','" + modo + "', 0,'" + wpuerto + "'");
                            if (DtAdicionalesTRTFIJOS.Rows.Count > 0)
                            {
                                foreach (DataRow rp in DtAdicionalesTRTFIJOS.Rows)
                                {
                                    rp["PTO_ORI"] = cboOrigenT.Text.Trim();
                                    rp["PTO_DES"] = cboDestinoT.Text.Trim();
                                }

                                lblCrgFijoTT.Visible = true;
                                GrdTerrestreFijo.DataSource = DtAdicionalesTRTFIJOS;
                                GrdTerrestreFijo.DataBind();
                            }
                            if (DtAdicionalesTRTFOPC.Rows.Count > 0)
                            {
                                foreach (DataRow rp in DtAdicionalesTRTFOPC.Rows)
                                {
                                    rp["PTO_ORI"] = cboOrigenT.Text.Trim();
                                    rp["PTO_DES"] = cboDestinoT.Text.Trim();
                                }
                                lblCrgOpcTT.Visible = true;
                                GrdTerrestreOpc.DataSource = DtAdicionalesTRTFOPC;
                                GrdTerrestreOpc.DataBind();
                            }


                            Session["DtAdicionalesTRTFIJOS"] = DtAdicionalesTRTFIJOS;
                            Session["DtAdicionalesTRTFOPC"] = DtAdicionalesTRTFOPC;
                        }
                        else
                        {
                            RadNotificationMensajes.Show("No se encontraron tarifas con estos requerimientos");
                        }
                    }
                }

            }
            else
            {
                RadNotificationMensajes.Show("Los datos de Origen, Destino y Proveedor son olbigatorios, por favor verifique !!");
            }
        }

        protected void cboOrigenT_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "SELECT TOP 20 rtrim(codigo) AS CODIGO, RTRIM(DESCRIPC)+','+RTRIM(PAIS) AS NOMBRE FROM CIUDAD WHERE CODIGO LIKE '%" + e.Text + "%' OR DESCRIPC LIKE '" + e.Text + "%' ORDER BY NOMBRE";
            DataTable DTExterna = new DataTable();
            DTExterna = GetData(sqlSelectCommandC);
            cboOrigenT.DataSource = DTExterna;
            cboOrigenT.DataTextField = "NOMBRE";
            cboOrigenT.DataValueField = "CODIGO";
            cboOrigenT.DataBind();
        }

        protected void cboDestinoT_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "SELECT TOP 20 rtrim(codigo) AS CODIGO, RTRIM(DESCRIPC)+','+RTRIM(PAIS) AS NOMBRE FROM CIUDAD WHERE CODIGO LIKE '%" + e.Text + "%' OR DESCRIPC LIKE '" + e.Text + "%' ORDER BY NOMBRE";
            DataTable DTExterna = new DataTable();
            DTExterna = GetData(sqlSelectCommandC);
            cboDestinoT.DataSource = DTExterna;
            cboDestinoT.DataTextField = "NOMBRE";
            cboDestinoT.DataValueField = "CODIGO";
            cboDestinoT.DataBind();
        }

        protected void cboCuentaCrm_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "exec ULS.DBO.Sp_Consulta_ContactoCotiza '" + e.Text + "'";
            DtContacto.Clear();
            DtContacto = GetData(sqlSelectCommandC);
            cboCuentaCrm.DataSource = DtContacto;
            cboCuentaCrm.DataTextField = "NOMBRE";
            cboCuentaCrm.DataValueField = "NIT";
            cboCuentaCrm.DataBind();
            Session["DtContacto"] = DtContacto;
        }

        protected void cboCuentaCrm_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            if (cboCuentaCrm.SelectedValue != "" && cboCuentaCrm.SelectedValue != null)
            {
                if (Session["DtContacto"] != null)
                {
                    DtContacto = (DataTable)Session["DtContacto"];
                    DataRow[] Dr = DtContacto.Select("NIT='" + cboCuentaCrm.SelectedValue.Trim() + "'", "");
                    txtEmailCli.Text = Dr[0]["EMAIL"].ToString().Trim() ;
                    txtContacto.Text = Dr[0]["NOMBRECONTACTO"].ToString().Trim();

                    string wmod = "";
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        wmod = "FCL";
                    }

                    if (Session["DtSeleccionLCL"] != null)
                    {
                        DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                        wmod = "LCL";
                    }

                    if (Session["DtSeleccionAE"] != null)
                    {
                        DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                        wmod = "AE";
                    }

                    //nro_cotizacion = (string)Session["nro_cotizacion"];
                    //ImprimeCotizacion(nro_cotizacion, wmod);
                    ImprimeCotizacion("00", wmod);
                }

            }
        }

        protected void ImprimeCotizacion(string NCotiza, string modal)
        {
            try
            {

                DataTable DtCotizaRep = new DataTable();
                DataRow dr;
                UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
                string cntr = "", pol = "", pod = "", modalidad = "", Cliente = "", contacto = "", vendedor = "", ciudad = "", numeroqt = "", ciuVended = "", expimp = "", comentario = "", tercero = "";
                int nitem = 1;
                decimal defini_PT = 0;
                Object Valorfijo;

                if (cboCuentaCrm.SelectedValue == "" || cboCuentaCrm.SelectedValue == null)
                {
                    RadNotificationMensajes.Show("EL CLIENTE ES OBLIGATORIO...!! " );
                }
                else
                {
                    tercero = cboCuentaCrm.SelectedValue.Trim();


                    string wCliente = "";
                    if (cboCuentaCrm.SelectedValue != null && cboCuentaCrm.SelectedValue != "")
                        wCliente = cboCuentaCrm.Text.Trim();

                    Cliente = wCliente;
                    contacto = txtContacto.Text.Trim().ToUpper();
                    vendedor = persona.usuario.Trim();
                    ciudad = "BOGOTA";
                    numeroqt = NCotiza;
                    ciuVended = "BOGOTA";

                    DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                    DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                    DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                    //DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                    DtValor_TT = (DataTable)Session["DtValor_TT"];
                    switch (modal)
                    {
                        case "FCL":

                            DtCotizaRep = GetData("SELECT * FROM COTIZACION_TARIF_FCL WHERE 1=2");
                            Valorfijo = DtSeleccionFCL.Compute("SUM(MARGEN_UT)", "CARGO_FIJO=1");
                            defini_PT = Convert.IsDBNull(Valorfijo) ? 0 : Convert.ToDecimal(Valorfijo);

                            foreach (DataRow rgFcl in DtSeleccionFCL.Rows)
                            {
                                string wcod = rgFcl["CODIGOGP"].ToString().Trim();
                                string wcobropor = "";
                                int impexp = 0;

                                if (cbo_zipCode.SelectedValue != "" && cbo_zipCode.SelectedValue != null)
                                    impexp = Convert.ToInt32(cboInbOutZipcode.SelectedValue);
                                else
                                {
                                    if (cboInbound.SelectedValue != "" && cboInbound.SelectedValue != null)
                                        impexp = Convert.ToInt32(cboInbound.SelectedValue);
                                    else
                                        impexp = 1;
                                }
                                int dlibresV = 0;

                                int dlibresC = Convert.ToInt32(rgFcl["DIAS_LIBRES_20"]);

                                if(DBNull.Value.Equals(rgFcl["DLIBRES_VENTA"]) || Convert.ToInt32(rgFcl["DLIBRES_VENTA"])==0)
                                    dlibresV = dlibresC;
                                else
                                    dlibresV = Convert.ToInt32(rgFcl["DLIBRES_VENTA"]);

                                if (rgFcl["COBRO"].ToString().Contains("CNTR"))
                                    if(rgFcl["TIPOCNTR"].ToString() != "")
                                        wcobropor = rgFcl["COBRO"].ToString().Trim() + rgFcl["TIPOCNTR"].ToString().Trim().Substring(0, 2);
                                else
                                    wcobropor = rgFcl["COBRO"].ToString().Trim();

                                dr = DtCotizaRep.NewRow();
                                dr["COTIZACION_NRO"] = NCotiza;
                                dr["CODIGOGP"] = rgFcl["CODIGOGP"].ToString().Trim();
                                dr["CODIGO"] = rgFcl["CODIGO"].ToString().Trim();
                                dr["LINEA"] = rgFcl["LINEA"].ToString().Trim();
                                dr["AGENTE"] = rgFcl["AGENTE"].ToString().Trim();
                                dr["OBSERVA"] = rgFcl["OBSERVA"].ToString().Trim();
                                dr["ORIGEN"] = rgFcl["PTO_ORI"].ToString().Trim();
                                dr["DESTINO"] = rgFcl["PTO_DES"].ToString().Trim();
                                dr["COMENTARIO"] = rgFcl["COMENTARIOS"].ToString().Trim();
                                dr["VALOR"] = Convert.ToDecimal(rgFcl["VALOR"]);
                                dr["TERCERO"] = tercero;
                                dr["NOMBRE_CLI"] = Cliente.Trim().ToUpper();
                                dr["CONTACTO_CLI"] = txtContacto.Text.Trim().ToUpper();
                                dr["NOMBRE_CGO"] = rgFcl["NOMBRE"].ToString().Trim();
                                dr["TIPOCNTR"] = rgFcl["TIPOCNTR"].ToString().Trim();
                                dr["FCL"] = 1;
                                dr["LCL"] = 0;
                                dr["BB"] = 0;
                                dr["AE"] = 0;
                                dr["NOR"] = 0;
                                dr["COMODITY"] = rgFcl["COMODITY"].ToString().Trim();
                                dr["MONEDA"] = rgFcl["MONEDA"].ToString().Trim();
                                dr["FRECU"] = rgFcl["FRECU"].ToString().Trim();
                                dr["DIASTRA"] = Convert.ToInt32(rgFcl["DIASTRA"]);
                                dr["CONTRATO"] = rgFcl["CONTRATO"].ToString().Trim();
                                dr["TRANSBOR"] = 0;
                                dr["F_VALIDA"] = Convert.ToDateTime(rgFcl["FECHAV"]);
                                dr["FECHA"] = Convert.ToDateTime(rgFcl["FECHA"]);
                                dr["IB"] = impexp;
                                dr["COBRO_POR"] = wcobropor;
                                dr["MARGEN_SUGERIDO"] = Convert.ToDecimal(rgFcl["MARGEN_UT"]);
                                dr["RECARGO_AGENTE"] = Convert.ToDecimal(rgFcl["PROFIT_AGT"]);
                                dr["DIAS_LIBRES_20"] = Convert.ToInt32(rgFcl["DIAS_LIBRES_20"]);
                                dr["DIAS_LIBRES_40"] = Convert.ToInt32(rgFcl["DIAS_LIBRES_40"]);
                                dr["CODIGO_CT"] = rgFcl["NUMERO_CT"].ToString().Trim();
                                dr["BL"] = Convert.ToDecimal(rgFcl["BL"]);
                                dr["RELEASE"] = 0;
                                dr["CARGO_FIJO"] = Convert.ToInt32(rgFcl["CARGO_FIJO"]);
                                dr["FACTURADO_FILE"] = 0;
                                dr["FILE_NUM"] = rgFcl["NUMERO_CONTRATO"].ToString().Trim();
                                dr["VENDEDOR"] = vendedor;
                                dr["MINIMA"] = Convert.ToDecimal(rgFcl["MINIMA"]);
                                dr["MARGEN_MINIMA"] = Convert.ToDecimal(rgFcl["CMINIMA"]);
                                dr["NUM_ITEM"] = nitem;
                                dr["FECHA_CREA"] = DateTime.Now;
                                dr["ESTADO"] = "ABIERTA";
                                dr["ITEM_APROBADO"] = 0;
                                dr["FECHA_ACEPTACION"] = Convert.ToDateTime("1900-01-01");
                                dr["ZIPCODE"] = rgFcl["ZIPCODE"].ToString().Trim();
                                dr["DOOR"] = rgFcl["DOOR"].ToString().Trim();
                                dr["DELIVERY"] = rgFcl["DELIVERY"].ToString().Trim();
                                dr["DIAS_LIBRES_VENTA"] = dlibresV;


                                if (rgFcl["CODIGOGP"].ToString().Trim() == "15" || rgFcl["CODIGOGP"].ToString().Trim() == "18")
                                {
                                    dr["INGRESO_PT"] = "T";
                                    dr["IVA"] = "N";
                                }
                                else
                                {
                                    if (Convert.ToInt32(rgFcl["CARGO_FIJO"]) == 0)
                                    {
                                        if (Convert.ToDecimal(rgFcl["MARGEN_UT"]) == 0)
                                        {
                                            dr["INGRESO_PT"] = "T";
                                            dr["IVA"] = "N";
                                        }
                                        else
                                        {
                                            dr["INGRESO_PT"] = "P";
                                            dr["IVA"] = "S";
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(rgFcl["CARGO_FIJO"]) == 1)
                                        {
                                            if (defini_PT == 0)
                                            {
                                                dr["INGRESO_PT"] = "T";
                                                dr["IVA"] = "N";
                                            }
                                            else
                                            {
                                                dr["INGRESO_PT"] = "P";
                                                dr["IVA"] = "S";
                                            }
                                        }

                                    }
                                }

                                if (rgFcl["CODIGO"].ToString().Trim() == "318")     // GASTOS ALL IN
                                {
                                    dr["INGRESO_PT"] = "P";
                                    dr["IVA"] = "S";
                                }


                                if (Convert.ToInt32(rgFcl["CARGO_FIJO"]) == 2)      // TRANSPORTE NO LLEVA IVA
                                {
                                    if (rgFcl["CODIGOGP"].ToString().Trim() == "07" )
                                    {
                                        if (Convert.ToDecimal(rgFcl["MARGEN_UT"]) > 0)
                                        {
                                            dr["INGRESO_PT"] = "P";
                                            dr["IVA"] = "N";
                                        }
                                        else
                                        {
                                            dr["IVA"] = "N";
                                            dr["INGRESO_PT"] = "T";
                                        }
                                    }

                                    else
                                    {
                                        if (rgFcl["CODIGOGP"].ToString().Trim() == "01" || rgFcl["CODIGOGP"].ToString().Trim() == "15")
                                        {
                                            dr["IVA"] = "N";
                                            dr["INGRESO_PT"] = "T";
                                        }
                                        else
                                        {
                                            if (Convert.ToDecimal(rgFcl["MARGEN_UT"]) > 0)
                                            {
                                                dr["INGRESO_PT"] = "P";
                                                dr["IVA"] = "S";
                                            }
                                            else
                                            {
                                                dr["IVA"] = "N";
                                                dr["INGRESO_PT"] = "T";
                                            }
                                        }
                                    }
                                }

                                if (rgFcl["CODIGOGP"].ToString().Trim() == "07" && Convert.ToInt32(rgFcl["CARGO_FIJO"]) < 2)       // TRANSPORTE TERRESTRE
                                {
                                    if (Convert.ToDecimal(rgFcl["MARGEN_UT"]) > 0)
                                    {
                                        dr["INGRESO_PT"] = "P";
                                        dr["IVA"] = "S";
                                    }

                                    else
                                    {
                                        dr["INGRESO_PT"] = "T";
                                        dr["IVA"] = "N";
                                    }
                                }


                                DtCotizaRep.Rows.Add(dr);
                                nitem++;

                            }
                            break;
                        case "LCL":

                            DtCotizaRep = GetData("SELECT * FROM COTIZACION_TARIF_LCL WHERE 1=2");
                            Valorfijo = DtSeleccionLCL.Compute("SUM(MARGEN_SUGERIDO)", "CARGO_FIJO=1");
                            defini_PT = Convert.IsDBNull(Valorfijo) ? 0 : Convert.ToDecimal(Valorfijo);

                            foreach (DataRow rgFcl in DtSeleccionLCL.Rows)
                            {
                                dr = DtCotizaRep.NewRow();
                                dr["COTIZACION_NRO"] = NCotiza;
                                dr["CODIGOGP"] = rgFcl["CODIGOGP"].ToString().Trim();
                                dr["CODIGO"] = rgFcl["CODIGO"].ToString().Trim();
                                dr["LINEA"] = rgFcl["LINEA"].ToString().Trim();
                                dr["AGENTE"] = rgFcl["AGENTE"].ToString().Trim();
                                dr["OBSERVA"] = rgFcl["OBSERVA"].ToString().Trim();
                                dr["ORIGEN"] = rgFcl["PTO_ORI"].ToString().Trim();
                                dr["DESTINO"] = rgFcl["PTO_DES"].ToString().Trim();
                                dr["COMENTARIO"] = rgFcl["COMENTARIOS"].ToString().Trim();
                                if (Convert.ToDecimal(rgFcl["RECARGO_AGENTE"]) > 0 && Convert.ToInt32(rgFcl["CARGO_FIJO"]) < 2)
                                {
                                    dr["VALOR"] = Convert.ToDecimal(rgFcl["RECARGO_AGENTE"]);
                                }
                                else
                                {
                                    dr["VALOR"] = Convert.ToDecimal(rgFcl["W5_TON8"]);
                                }
                                dr["TERCERO"] = tercero;
                                dr["NOMBRE_CLI"] = Cliente.Trim().ToUpper();
                                dr["CONTACTO_CLI"] = txtContacto.Text.Trim().ToUpper();
                                dr["NOMBRE_CGO"] = rgFcl["NOMBRE"].ToString().Trim();
                                dr["TIPOCNTR"] = "";
                                dr["COMODITY"] = rgFcl["COMODITY"].ToString().Trim();
                                dr["MONEDA"] = rgFcl["MONEDA"].ToString().Trim();
                                dr["FRECU"] = rgFcl["FRECU"].ToString().Trim();
                                dr["DIASTRA"] = Convert.ToInt32(rgFcl["DIASTRA"]);
                                dr["CONTRATO"] = rgFcl["CONTRATO"].ToString().Trim();
                                dr["TRANSBOR"] = 0;
                                dr["F_VALIDA"] = Convert.ToDateTime(rgFcl["F_VALIDA"]);
                                dr["FECHA"] = Convert.ToDateTime(rgFcl["FECHA"]);
                                dr["IB"] = Convert.ToInt32(rgFcl["IB"]);
                                dr["COBRO_POR"] = rgFcl["COBRO_POR"].ToString().Trim();
                                dr["MARGEN_SUGERIDO"] = Convert.ToDecimal(rgFcl["MARGEN_SUGERIDO"]);
                                dr["RECARGO_AGENTE"] = Convert.ToDecimal(rgFcl["RECARGO_AGENTE"]);
                                dr["DIAS_LIBRES_20"] = 0;
                                dr["DIAS_LIBRES_40"] = 0;
                                dr["CODIGO_CT"] = rgFcl["NUMERO_CT"].ToString().Trim();
                                dr["BL"] = Convert.ToDecimal(rgFcl["BL"]);
                                dr["RELEASE"] = 0;
                                dr["CARGO_FIJO"] = Convert.ToInt32(rgFcl["CARGO_FIJO"]);
                                dr["FACTURADO_FILE"] = 0;
                                dr["FILE_NUM"] = "";
                                dr["VENDEDOR"] = vendedor;
                                dr["MINIMA"] = Convert.ToDecimal(rgFcl["MINIMA"]);
                                dr["W5_TON8"] = Convert.ToDecimal(rgFcl["W5_TON8"]);
                                dr["W6_TON14"] = Convert.ToDecimal(rgFcl["W6_TON14"]);
                                dr["WT_MAYOR_14"] = Convert.ToDecimal(rgFcl["WT_MAYOR_14"]);

                                dr["MRGW5_TON8"] = Convert.ToDecimal(rgFcl["CT_MINIMA_58"]);
                                dr["MRGW6_TON14"] = Convert.ToDecimal(rgFcl["CT_MINIMA_614"]);
                                dr["MRGWT_MAYOR_14"] = Convert.ToDecimal(rgFcl["CT_MINIMA_MY614"]);

                                dr["IMO_VALOR"] = Convert.ToDecimal(rgFcl["IMO_VALOR"]);
                                dr["NUM_ITEM"] = nitem;
                                dr["FECHA_CREA"] = DateTime.Now;
                                dr["ESTADO"] = "ABIERTA";
                                dr["ITEM_APROBADO"] = 0;
                                dr["MARGEN_MINIMA"] = Convert.ToDecimal(rgFcl["CMINIMA"]);
                                dr["FECHA_ACEPTACION"] = Convert.ToDateTime("1900-01-01");

                                if (rgFcl["CODIGOGP"].ToString().Trim() == "15" || rgFcl["CODIGOGP"].ToString().Trim() == "18")
                                {
                                    dr["INGRESO_PT"] = "T";
                                    dr["IVA"] = "N";
                                }
                                else
                                {
                                    if (Convert.ToInt32(rgFcl["CARGO_FIJO"]) == 0)
                                    {
                                        if (Convert.ToDecimal(rgFcl["MARGEN_SUGERIDO"]) == 0)
                                        {
                                            dr["INGRESO_PT"] = "T";
                                            dr["IVA"] = "N";
                                        }
                                        else
                                        {
                                            dr["INGRESO_PT"] = "P";
                                            dr["IVA"] = "S";
                                        }

                                        if(dr["NOMBRE_CGO"].ToString()== "EMISION DE BL" && Convert.ToInt32(dr["IB"])== 1 )
                                        {
                                            dr["INGRESO_PT"] = "P";
                                            dr["IVA"] = "S";
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(rgFcl["CARGO_FIJO"]) == 1)
                                        {
                                            if (defini_PT == 0)
                                            {
                                                dr["INGRESO_PT"] = "T";
                                                dr["IVA"] = "N";
                                            }
                                            else
                                            {
                                                dr["INGRESO_PT"] = "P";
                                                dr["IVA"] = "S";
                                            }
                                        }

                                    }
                                }

                                if (rgFcl["CODIGO"].ToString().Trim() == "318")     // GASTOS ALL IN
                                {
                                    dr["INGRESO_PT"] = "P";
                                    dr["IVA"] = "S";
                                }

                                if (Convert.ToInt32(rgFcl["CARGO_FIJO"]) == 2)      // TRANSPORTE NO LLEVA IVA
                                {
                                    if (rgFcl["CODIGOGP"].ToString().Trim() == "07")
                                    {
                                        if (Convert.ToDecimal(rgFcl["MARGEN_SUGERIDO"]) > 0)
                                        {
                                            dr["INGRESO_PT"] = "P";
                                            dr["IVA"] = "N";
                                        }
                                        else
                                        {
                                            dr["IVA"] = "N";
                                            dr["INGRESO_PT"] = "T";
                                        }
                                    }

                                    else
                                    {
                                        if (rgFcl["CODIGOGP"].ToString().Trim() == "01")
                                        {
                                            dr["IVA"] = "N";
                                            dr["INGRESO_PT"] = "T";
                                        }
                                        else
                                        {
                                            if (Convert.ToDecimal(rgFcl["MARGEN_SUGERIDO"]) > 0)
                                            {
                                                dr["INGRESO_PT"] = "P";
                                                dr["IVA"] = "S";
                                            }
                                            else
                                            {
                                                dr["IVA"] = "N";
                                                dr["INGRESO_PT"] = "T";
                                            }
                                        }
                                    }
                                }

                                if (rgFcl["CODIGOGP"].ToString().Trim() == "07" && Convert.ToInt32(rgFcl["CARGO_FIJO"]) < 2)       // TRANSPORTE TERRESTRE
                                {
                                    if (Convert.ToDecimal(rgFcl["MARGEN_SUGERIDO"]) > 0)
                                    {
                                        dr["INGRESO_PT"] = "P";
                                        dr["IVA"] = "S";
                                    }

                                    else
                                    {
                                        dr["INGRESO_PT"] = "T";
                                        dr["IVA"] = "N";
                                    }
                                }

                                DtCotizaRep.Rows.Add(dr);
                                nitem++;

                            }
                            break;
                        case "AE": case "AIR":
                            DtCotizaRep = GetData("SELECT * FROM COTIZACION_TARIF_AE WHERE 1=2");
                            Valorfijo = DtSeleccionAE.Compute("SUM(MARGEN_SUGERIDO)", "CARGO_FIJO=1");
                            defini_PT = Convert.IsDBNull(Valorfijo) ? 0 : Convert.ToDecimal(Valorfijo);

                            foreach (DataRow rgFcl in DtSeleccionAE.Rows)
                            {
                                dr = DtCotizaRep.NewRow();
                                dr["COTIZACION_NRO"] = NCotiza;
                                dr["CODIGOGP"] = rgFcl["CODIGOGP"].ToString().Trim();
                                dr["CODIGO"] = rgFcl["CODIGO"].ToString().Trim();
                                dr["AEROLINEA"] = rgFcl["AERO"].ToString().Trim();
                                dr["AGENTE"] = rgFcl["AGENTE"].ToString().Trim();
                                dr["OBSERVA"] = rgFcl["OBSERVA"].ToString().Trim();
                                dr["ORIGEN"] = rgFcl["AER_ORI"].ToString().Trim();
                                dr["DESTINO"] = rgFcl["AER_DES"].ToString().Trim();
                                dr["COMENTARIO"] = rgFcl["COMENTARIO"].ToString().Trim();

                                if (Convert.ToDecimal(rgFcl["RECARGO_AGENTE"]) > 0)
                                {
                                    dr["VALOR"] = Convert.ToDecimal(rgFcl["RECARGO_AGENTE"]) ;
                                }
                                else
                                {
                                    dr["VALOR"] = Convert.ToDecimal(rgFcl["KG45"]);
                                }

                                if (rgFcl["CODIGOGP"].ToString() == "02" || rgFcl["CODIGOGP"].ToString() == "08" || rgFcl["CODIGOGP"].ToString() == "10" || rgFcl["CODIGOGP"].ToString() == "06")
                                {
                                    dr["VALOR"] = Convert.ToDecimal(rgFcl["VENTA_VR"]);
                                }

                                dr["TERCERO"] = tercero;
                                dr["NOMBRE_CLI"] = Cliente.Trim().ToUpper();
                                dr["CONTACTO_CLI"] = txtContacto.Text.Trim().ToUpper();
                                dr["NOMBRE_CGO"] = rgFcl["NOMBRE"].ToString().Trim();
                                dr["COMODITY"] = rgFcl["COMODITY"].ToString().Trim();
                                dr["MONEDA"] = rgFcl["MONEDA"].ToString().Trim();
                                dr["FRECU"] = rgFcl["FRECU"].ToString();
                                dr["DIASTRA"] = Convert.ToInt32(rgFcl["DIASTRA"]);
                                dr["CONTRATO"] = rgFcl["CONTRATO"].ToString().Trim();
                                dr["F_VALIDA"] = Convert.ToDateTime(rgFcl["F_VALIDA"]);
                                dr["FECHA"] = Convert.ToDateTime(rgFcl["FECHA"]);
                                dr["IB"] = Convert.ToInt32(rgFcl["IB"]);
                                dr["COBRO_POR"] = rgFcl["COBRO_POR"].ToString().Trim();
                                dr["MARGEN_SUGERIDO"] = Convert.ToDecimal(rgFcl["MARGEN_SUGERIDO"]);
                                dr["RECARGO_AGENTE"] = Convert.ToDecimal(rgFcl["RECARGO_AGENTE"]);
                                dr["CODIGO_CT"] = rgFcl["NUMERO_CT"].ToString().Trim();
                                dr["CARGO_FIJO"] = Convert.ToInt32(rgFcl["CARGO_FIJO"]);
                                dr["FACTURADO_FILE"] = 0;
                                dr["FILE_NUM"] = "";
                                dr["VENDEDOR"] = vendedor;
                                dr["KG45"] = Convert.ToDecimal(rgFcl["KG45"]);
                                dr["KG100"] = Convert.ToDecimal(rgFcl["KG100"]);
                                dr["KG500"] = Convert.ToDecimal(rgFcl["KG500"]);
                                dr["KG1000"] = Convert.ToDecimal(rgFcl["KG1000"]);
                                dr["KG300"] = Convert.ToDecimal(rgFcl["KG300"]);
                                dr["MINIMA"] = Convert.ToDecimal(rgFcl["MINIMA"]);

                                dr["MRGKG45"] = Convert.ToDecimal(rgFcl["CKG45"]);
                                dr["MRGKG100"] = Convert.ToDecimal(rgFcl["CKG100"]);
                                dr["MRGKG500"] = Convert.ToDecimal(rgFcl["CKG500"]);
                                dr["MRGKG1000"] = Convert.ToDecimal(rgFcl["CKG1000"]);
                                dr["MRGKG300"] = Convert.ToDecimal(rgFcl["CKG300"]);

                                dr["NUM_ITEM"] = nitem;
                                dr["FECHA_CREA"] = DateTime.Now;
                                dr["ESTADO"] = "ABIERTA";
                                dr["ITEM_APROBADO"] = 0;
                                dr["MARGEN_MINIMA"] = Convert.ToDecimal(rgFcl["CMINIMA"]);
                                dr["FECHA_ACEPTACION"] = Convert.ToDateTime("1900-01-01");

                                if (rgFcl["CODIGOGP"].ToString().Trim() == "15" || rgFcl["CODIGOGP"].ToString().Trim() == "18")
                                {
                                    dr["INGRESO_PT"] = "T";
                                    dr["IVA"] = "N";
                                }
                                else
                                {
                                    if (Convert.ToInt32(rgFcl["CARGO_FIJO"]) == 0)
                                    {
                                        if (Convert.ToDecimal(rgFcl["MARGEN_SUGERIDO"]) == 0)
                                        {
                                            dr["INGRESO_PT"] = "T";
                                            dr["IVA"] = "N";
                                        }
                                        else
                                        {
                                            dr["INGRESO_PT"] = "P";
                                            dr["IVA"] = "S";
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(rgFcl["CARGO_FIJO"]) == 1)
                                        {
                                            if (defini_PT == 0)
                                            {
                                                dr["INGRESO_PT"] = "T";
                                                dr["IVA"] = "N";
                                            }
                                            else
                                            {
                                                dr["INGRESO_PT"] = "P";
                                                dr["IVA"] = "S";
                                            }
                                        }

                                    }
                                }

                                if (rgFcl["CODIGO"].ToString().Trim() == "318")     // GASTOS ALL IN
                                {
                                    dr["INGRESO_PT"] = "P";
                                    dr["IVA"] = "S";
                                }

                                if (Convert.ToInt32(rgFcl["CARGO_FIJO"]) == 2)      // TRANSPORTE NO LLEVA IVA
                                {
                                    if (rgFcl["CODIGOGP"].ToString().Trim() == "07")
                                    {
                                        if (Convert.ToDecimal(rgFcl["MARGEN_SUGERIDO"]) > 0)
                                        {
                                            dr["INGRESO_PT"] = "P";
                                            dr["IVA"] = "N";
                                        }
                                        else
                                        {
                                            dr["IVA"] = "N";
                                            dr["INGRESO_PT"] = "T";
                                        }
                                    }

                                    else
                                    {
                                        if (rgFcl["CODIGOGP"].ToString().Trim() == "01")
                                        {
                                            dr["IVA"] = "N";
                                            dr["INGRESO_PT"] = "T";
                                        }
                                        else
                                        {
                                            if (Convert.ToDecimal(rgFcl["MARGEN_SUGERIDO"]) > 0)
                                            {
                                                dr["INGRESO_PT"] = "P";
                                                dr["IVA"] = "S";
                                            }
                                            else
                                            {
                                                dr["IVA"] = "N";
                                                dr["INGRESO_PT"] = "T";
                                            }
                                        }
                                    }
                                }

                                if (rgFcl["CODIGOGP"].ToString().Trim() == "07" && Convert.ToInt32(rgFcl["CARGO_FIJO"]) < 2)       // TRANSPORTE TERRESTRE
                                {
                                    if (Convert.ToDecimal(rgFcl["MARGEN_SUGERIDO"]) > 0)
                                    {
                                        dr["INGRESO_PT"] = "P";
                                        dr["IVA"] = "S";
                                    }

                                    else
                                    {
                                        dr["INGRESO_PT"] = "T";
                                        dr["IVA"] = "N";
                                    }
                                }

                                DtCotizaRep.Rows.Add(dr);
                                nitem++;
                            }
                            break;
                        case "TT":
                            break;
                        case "BB":
                            break;
                    }

                    SqlCommand Command;
                    Object resultadoEscalar;

                    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
                    {
                        connection.Open();
                        using (SqlTransaction tr = connection.BeginTransaction(IsolationLevel.Serializable))
                        {

                            try
                            {

                                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                {
                                    if (DtCotizaRep.Rows.Count > 0)
                                    {
                                        switch (modal)
                                        {
                                            case "FCL":
                                                Command = new SqlCommand("DELETE FROM COTIZACION_TARIF_FCL WHERE COTIZACION_NRO='" + NCotiza + "' AND TERCERO='" + tercero + "'", connection);
                                                Command.CommandTimeout = 10;
                                                Command.Transaction = tr;
                                                resultadoEscalar = Command.ExecuteNonQuery();

                                                bulkCopy.DestinationTableName = "COTIZACION_TARIF_FCL";
                                                bulkCopy.WriteToServer(DtCotizaRep);
                                                break;

                                            case "LCL":
                                                Command = new SqlCommand("DELETE FROM COTIZACION_TARIF_LCL WHERE COTIZACION_NRO='" + NCotiza + "' AND TERCERO='" + tercero + "'", connection);
                                                Command.CommandTimeout = 10;
                                                Command.Transaction = tr;
                                                resultadoEscalar = Command.ExecuteNonQuery();

                                                bulkCopy.DestinationTableName = "COTIZACION_TARIF_LCL";
                                                bulkCopy.WriteToServer(DtCotizaRep);
                                                break;

                                            case "AE":
                                            case "AIR":
                                                Command = new SqlCommand("DELETE FROM COTIZACION_TARIF_AE WHERE COTIZACION_NRO='" + NCotiza + "' AND TERCERO='" + tercero + "'", connection);
                                                Command.CommandTimeout = 10;
                                                Command.Transaction = tr;
                                                resultadoEscalar = Command.ExecuteNonQuery();

                                                bulkCopy.DestinationTableName = "COTIZACION_TARIF_AE";
                                                bulkCopy.WriteToServer(DtCotizaRep);
                                                break;
                                        }

                                    }

                                }

                                tr.Commit();
                                connection.Close();
                            }
                            catch (Exception ex)
                            {
                                string error = ex.Message;
                                tr.Rollback();
                                connection.Close();
                            }
                        }
                    }

                    //var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                    //reportSource.IdentifierType = IdentifierType.TypeReportSource;

                    //switch (modal)
                    //{
                    //    case "FCL":
                    //        reportSource.Identifier = typeof(Rep_CotizaFCL).AssemblyQualifiedName;
                    //        break;
                    //    case "LCL":
                    //        reportSource.Identifier = typeof(Rp_CotizaLCL).AssemblyQualifiedName;
                    //        break;
                    //    case "AE":
                    //        reportSource.Identifier = typeof(Rep_CotizaAE).AssemblyQualifiedName;
                    //        break;
                    //}

                    //reportSource.Parameters.Add("NUMERO", NCotiza);
                    //reportSource.Parameters.Add("TERCERO", tercero);
                    //reportSource.Parameters.Add("empresa", empresa);
                    //reportSource.Parameters.Add("MODALIDAD", modal);

                    //ReportViewer2.ReportSource = reportSource;
                    //ReportViewer2.DataBind();
                    //ReportViewer2.Visible = true;


                    ReportViewer1.Width = 1000;
                    ReportViewer1.Height = 600;
                    ReportViewer1.ProcessingMode = ProcessingMode.Remote;
                    IReportServerCredentials irsc = new GrupoCargo.Report_Credenciales.CustomReportCredentials("sqlreports", "Famteam..2020..", "famcargo");
                    ReportViewer1.ServerReport.ReportServerCredentials = irsc;
                    ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://192.168.40.10/ReportServer_sql2012/");
                    switch (modal)
                    {
                        case "FCL":
                            ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_Fcl";
                            ReportParameter[] parameters = new ReportParameter[2];
                            parameters[0] = new ReportParameter("No_cotiza", NCotiza);
                            parameters[1] = new ReportParameter("TERCERO", tercero);
                            ReportViewer1.ServerReport.SetParameters(parameters);
                            ReportViewer1.ServerReport.Refresh();
                            break;

                        case "LCL":
                            ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_lcl";
                            ReportParameter[] wparameters = new ReportParameter[2];
                            wparameters[0] = new ReportParameter("No_cotiza", NCotiza);
                            wparameters[1] = new ReportParameter("Tercero", tercero);
                            ReportViewer1.ServerReport.SetParameters(wparameters);
                            ReportViewer1.ServerReport.Refresh();
                            break;

                        case "AE": case "AIR":
                            ReportViewer1.ServerReport.ReportPath = "/Uls Reportes/Cotizacion_Aer";
                            ReportParameter[] xparameters = new ReportParameter[2];
                            xparameters[0] = new ReportParameter("No_cotiza", NCotiza);
                            xparameters[1] = new ReportParameter("Tercero", tercero);
                            ReportViewer1.ServerReport.SetParameters(xparameters);
                            ReportViewer1.ServerReport.Refresh();
                            break;
                    }



                }
            }
            catch (Exception ex)
            {

                RadNotificationMensajes.Show("No pudo generar el reporte, por favor revise " + ex.Message);

            }

        }

        protected void ActualizaGrillaFCL(int proceso, GridViewRow row)   // 0 = remove items no checked,  1 no borra los items   
        {
            DtValor_MT = (DataTable)Session["DtValor_MT"];
            DtValor_AT = (DataTable)Session["DtValor_AT"];
            DtValor_TT = (DataTable)Session["DtValor_TT"];

            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
            }

            if (DtValor_MT.Rows.Count > 0)
            {
                if (DtSeleccionFCL.Rows.Count == 0)
                {
                    DtSeleccionFCL = DtValor_MT.Copy();
                    DtSeleccionFCL.Clear();
                }
                else
                {
                    System.Web.UI.WebControls.TextBox diflinea = (System.Web.UI.WebControls.TextBox)row.FindControl("txtLINEA");
                    DataRow[] diferente = DtSeleccionFCL.Select("LINEA <> '" + diflinea.Text.Trim() + "'", "");
                    if(diferente.Length > 0)
                    {
                        RadNotificationMensajes.Show("No puede seleccionar Lineas Maritimas o Agente Originador diferentes para cotizar !!");
                        return;
                    }
                }

                string Nitem = Convert.ToString(GrdValorMT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

                DataRow[] rg = DtValor_MT.Select("NUMERO_CT='" + Nitem + "'", "");
                DataRow[] wrg = DtSeleccionFCL.Select("NUMERO_CT='" + Nitem + "'", "");
                if (wrg.Length > 0)
                {
                    wrg[0].Delete();
                    DtSeleccionFCL.AcceptChanges();
                }

                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("Sel");
                if (wchkSel.Checked == true)
                {
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                    System.Web.UI.WebControls.TextBox nombre = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNOMBRE");
                    System.Web.UI.WebControls.TextBox agente = (System.Web.UI.WebControls.TextBox)row.FindControl("txtAGENTE");
                    System.Web.UI.WebControls.TextBox valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                    System.Web.UI.WebControls.TextBox bl = (System.Web.UI.WebControls.TextBox)row.FindControl("txtBL");
                    System.Web.UI.WebControls.TextBox moneda = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMONEDA");
                    System.Web.UI.WebControls.TextBox cobro = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCOBRO");
                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                    System.Web.UI.WebControls.TextBox margUt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                    System.Web.UI.WebControls.TextBox profit = (System.Web.UI.WebControls.TextBox)row.FindControl("txtPROFIT_AGT");
                    System.Web.UI.WebControls.TextBox diastra = (System.Web.UI.WebControls.TextBox)row.FindControl("txtDIASTRA");
                    System.Web.UI.WebControls.TextBox linea = (System.Web.UI.WebControls.TextBox)row.FindControl("txtLINEA");
                    System.Web.UI.WebControls.TextBox fechav = (System.Web.UI.WebControls.TextBox)row.FindControl("txtFECHAV");
                    System.Web.UI.WebControls.TextBox DiasLibres = (System.Web.UI.WebControls.TextBox)row.FindControl("txtDLIBRESVENTA");
                    

                    decimal wmargUt = Convert.ToDecimal(margUt.Text);
                    decimal wprofit = Convert.ToDecimal(profit.Text);
                    decimal wbl = Convert.ToDecimal(bl.Text);
                    string comenta = observa.Text;

                    int wdLibres = 0;

                    if(DiasLibres.Text != "")
                        wdLibres = Convert.ToInt32(DiasLibres.Text);

                    rg[0]["DLIBRES_VENTA"] = wdLibres;

                    if (rg.Length > 0)
                    {
                        decimal valcop = Convert.ToDecimal(rg[0]["VALOR"]);
                        decimal wmargen = Convert.ToDecimal(rg[0]["MARGEN_UT"]);
                        string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                        if (wmargen < wmargUt)
                        {
                            rg[0]["MARGEN_UT"] = wmargUt;
                        }

                        if (wmargUt > 0)
                        {
                            valcop = valcop + wmargUt;
                            //rg[0]["VALOR"] = valcop;
                        }
                        if (wprofit > 0)
                        {
                            valcop = valcop + wprofit;
                            //rg[0]["VALOR"] = valcop;
                        }
                        if (wcomenta != comenta)
                        {
                            rg[0]["OBSERVA"] = comenta;
                        }

                        DataRow RSel = DtSeleccionFCL.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = "FLETE FCL";
                        RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                        RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                        RSel["VALOR"] = valcop;              //rg[0]["VALOR"].ToString().Trim();
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["TIPOCNTR"] = rg[0]["TIPOCNTR"].ToString().Trim();
                        RSel["NUM_ITEM"] = rg[0]["NUM_ITEM"].ToString().Trim();
                        RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                        RSel["FECHAV"] = rg[0]["FECHAV"].ToString().Trim();
                        RSel["DIAS_LIBRES_20"] = rg[0]["DIAS_LIBRES_20"].ToString().Trim();
                        RSel["DIAS_LIBRES_40"] = rg[0]["DIAS_LIBRES_40"].ToString().Trim();
                        RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                        RSel["COMENTARIOS"] = observa.Text.Trim();
                        RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                        RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                        RSel["COMODITY"] = rg[0]["COMODITY"].ToString().Trim();
                        RSel["COBRO"] = rg[0]["COBRO"].ToString().Trim();
                        RSel["FRECU"] = rg[0]["FRECU"].ToString().Trim();
                        RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["COSTO1"] = Convert.ToDecimal(rg[0]["COSTO1"]);
                        RSel["CMINIMA"] = 0;
                        RSel["MINIMA"] = 0;
                        RSel["SELEC1"] = Convert.ToDecimal(rg[0]["SELEC1"]);
                        RSel["MARGEN_UT"] = Convert.ToDecimal(rg[0]["MARGEN_UT"]);
                        RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                        RSel["BL"] = wbl;
                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                        RSel["DLIBRES_VENTA"] = wdLibres;
                        

                        DtSeleccionFCL.Rows.Add(RSel);
                        Session["DtSeleccionFCL"] = DtSeleccionFCL;

                    }
                }
                else
                {
                    if (rg.Length > 0)
                    {
                        if (proceso == 0)
                        {
                            DtValor_MT.Rows.Remove(rg[0]);
                            Session["DtValor_MT"] = DtValor_MT;
                        }
                    }
                }

            }


            Session["DtValor_MT"] = DtValor_MT;
            GrdValorMT.DataSource = DtValor_MT;
            GrdValorMT.DataBind();

            ActualizaSeleccionFCL();
        }

        protected void txtMARGEN_UT_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtValor_MT"] != null)
            {
                DtValor_MT = (DataTable)Session["DtValor_MT"];
            }

            System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
            decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            string Nitem = Convert.ToString(GrdValorMT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

            DataRow[] rg = DtValor_MT.Select("NUMERO_CT='" + Nitem + "'", "");

            if (rg.Length > 0)
            {
                decimal valorg = Convert.ToDecimal(rg[0]["SELEC1"]);
                decimal valtrforg = Convert.ToDecimal(rg[0]["MINIMA"]);         //  Valor original de la tarifa
                if (valmarg < valorg)
                {
                    wvalmargen.Text = valorg.ToString().Trim();
                    RadNotificationMensajes.Show("El Margen no puede ser menor al establecido !!!");
                }
                else
                {
                    //ActualizaGrillaFCL(1, row);
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        if (DtSeleccionFCL.Rows.Count > 0)
                        {
                            DataRow[] wrg = DtSeleccionFCL.Select("NUMERO_CT='" + Nitem + "'", "");
                            if (wrg.Length > 0)
                            {
                                decimal wprofit = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                                decimal wValBL = Convert.ToDecimal(rg[0]["BL"]);

                                wrg[0]["VALOR"] = valtrforg + valmarg + wprofit + wValBL;
                                wrg[0]["MARGEN_UT"] = valmarg;
                                Session["DtSeleccionFCL"] = DtSeleccionFCL;
                            }
                        }
                        grdSeleccion.DataSource = DtSeleccionFCL;
                        grdSeleccion.DataBind();
                    }
                }
            }
        }


        protected void ActualizaSeleccionFCL()
        {
            if (DtSeleccionFCL.Rows.Count > 0)
            {
                foreach (GridViewRow row in GrdValorMT.Rows)
                {
                    string Nitem = Convert.ToString(GrdValorMT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("Sel");
                    DataRow[] rs = DtSeleccionFCL.Select("NUMERO_CT='" + Nitem + "'", "");
                    if (rs.Length > 0)
                    {
                        wchkSel.Checked = true;
                    }
                }
            }
        }

        protected void AgregarCargos(DataTable DtCargos, int nitem)
        {
            int nrg = 1;
            if (Session["DtValor_MT"] != null)
            {
                DtValor_MT = (DataTable)Session["DtValor_MT"];
                foreach (DataRow wr in DtValor_MT.Rows)
                {
                    wr["NUM_ITEM"] = nrg;
                    nrg++;
                }
            }

            nitem = nrg;

            if (DtCargos.Rows.Count > 0)
            {

                foreach (DataRow rg in DtCargos.Rows)
                {
                    DataRow wrg = DtValor_MT.NewRow();

                    wrg["MONEDA"] = rg["MONEDA"].ToString().Trim();
                    wrg["NOMBRE"] = rg["NOMBRE"].ToString().Trim();
                    wrg["AGENTE"] = rg["AGENTE"].ToString().Trim();
                    wrg["NUMERO_CT"] = rg["NUMERO_CT"].ToString().Trim();
                    wrg["OBSERVA"] = rg["OBSERVA"].ToString().Trim();
                    wrg["VALOR"] = Convert.ToDecimal(rg["VALOR"]);
                    wrg["CODIGOGP"] = rg["CODIGOGP"].ToString().Trim();
                    wrg["CONTRATO"] = rg["CONTRATO"].ToString().Trim();
                    wrg["COMODITY"] = rg["COMODITY"].ToString().Trim();
                    wrg["COBRO"] = rg["COBRO"].ToString().Trim();
                    wrg["FRECU"] = rg["FRECU"].ToString().Trim();
                    wrg["DIASTRA"] = rg["DIASTRA"].ToString().Trim();
                    wrg["LINEA"] = rg["LINEA"].ToString().Trim();
                    wrg["PTO_ORI"] = rg["PTO_ORI"].ToString().Trim();
                    wrg["CODIGO"] = rg["CODIGO"].ToString().Trim();
                    wrg["FECHAV"] = rg["FECHAV"].ToString().Trim();
                    wrg["COSTO1"] = Convert.ToDecimal(rg["COSTO1"]);
                    wrg["CMINIMA"] = Convert.ToDecimal(rg["CMINIMA"]);
                    wrg["FECHA"] = Convert.ToDateTime(rg["FECHA"]);
                    wrg["MINIMA"] = Convert.ToDecimal(rg["VALOR"]);         //Para guardar el valor inicial
                    wrg["PTO_DES"] = rg["PTO_DES"].ToString().Trim();
                    wrg["SELEC1"] = Convert.ToDecimal(rg["MARGEN_UT"]);
                    wrg["MARGEN_UT"] = Convert.ToDecimal(rg["MARGEN_UT"]);
                    wrg["PROFIT_AGT"] = Convert.ToDecimal(rg["PROFIT_AGT"]);
                    wrg["TIPOCNTR"] = rg["TIPOCNTR"].ToString().Trim();
                    wrg["NUM_ITEM"] = nitem;
                    wrg["DIAS_LIBRES_20"] = Convert.ToInt32(rg["DIAS_LIBRES_20"]);
                    wrg["DIAS_LIBRES_40"] = Convert.ToInt32(rg["DIAS_LIBRES_40"]);
                    wrg["BL"] = Convert.ToDecimal(rg["BL"]);
                    wrg["CARGO_FIJO"] = Convert.ToInt32(rg["CARGO_FIJO"]);
                    wrg["COMENTARIOS"] = rg["COMENTARIOS"].ToString().Trim();
                    wrg["NUMERO_CONTRATO"] = rg["NUMERO_CONTRATO"].ToString().Trim();
                    wrg["VIA_PASAPOR"] = rg["VIA_PASAPOR"].ToString().Trim();
                    wrg["DLIBRES_VENTA"] = rg["DLIBRES_VENTA"].ToString().Trim();

                    string coditem = rg["CODIGOGP"].ToString().Trim();

                    DtValor_MT.Rows.Add(wrg);
                    nitem++;
                }
                Session["DtValor_MT"] = DtValor_MT;
            }
        }

        protected void AgregarCargos_ZIPCODE(DataTable DtCargos, int nitem)
        {
            int nrg = 1;
            if (Session["DtValor_MT"] != null)
            {
                DtValor_MT = (DataTable)Session["DtValor_MT"];
                foreach (DataRow wr in DtValor_MT.Rows)
                {
                    wr["NUM_ITEM"] = nrg;
                    nrg++;
                }
            }

            nitem = nrg;

            if (DtCargos.Rows.Count > 0)
            {

                foreach (DataRow rg in DtCargos.Rows)
                {
                    DataRow wrg = DtValor_MT.NewRow();

                    wrg["MONEDA"] = rg["MONEDA"].ToString().Trim();
                    wrg["NOMBRE"] = rg["NOMBRE"].ToString().Trim();
                    wrg["AGENTE"] = rg["AGENTE"].ToString().Trim();
                    wrg["NUMERO_CT"] = rg["NUMERO_CT"].ToString().Trim();
                    wrg["OBSERVA"] = rg["OBSERVA"].ToString().Trim();
                    wrg["VALOR"] = Convert.ToDecimal(rg["VALOR"]);
                    wrg["CODIGOGP"] = rg["CODIGOGP"].ToString().Trim();
                    wrg["CONTRATO"] = rg["CONTRATO"].ToString().Trim();
                    wrg["COMODITY"] = rg["COMODITY"].ToString().Trim();
                    wrg["COBRO"] = rg["COBRO"].ToString().Trim();
                    wrg["FRECU"] = rg["FRECU"].ToString().Trim();
                    wrg["DIASTRA"] = rg["DIASTRA"].ToString().Trim();
                    wrg["LINEA"] = rg["LINEA"].ToString().Trim();
                    wrg["PTO_ORI"] = rg["PTO_ORI"].ToString().Trim();
                    wrg["CODIGO"] = rg["CODIGO"].ToString().Trim();
                    wrg["FECHAV"] = Convert.ToDateTime(rg["FECHAV"]);
                    wrg["COSTO1"] = Convert.ToDecimal(rg["COSTO1"]);
                    wrg["CMINIMA"] = Convert.ToDecimal(rg["CMINIMA"]);
                    wrg["FECHA"] = Convert.ToDateTime(rg["FECHA"]);
                    wrg["MINIMA"] = Convert.ToDecimal(rg["VALOR"]);         //Para guardar el valor inicial
                    wrg["PTO_DES"] = rg["PTO_DES"].ToString().Trim();
                    wrg["SELEC1"] = Convert.ToDecimal(rg["MARGEN_UT"]);
                    wrg["MARGEN_UT"] = Convert.ToDecimal(rg["MARGEN_UT"]);
                    wrg["PROFIT_AGT"] = Convert.ToDecimal(rg["PROFIT_AGT"]);
                    wrg["TIPOCNTR"] = rg["TIPOCNTR"].ToString().Trim();
                    wrg["NUM_ITEM"] = nitem;
                    wrg["DIAS_LIBRES_20"] = Convert.ToInt32(rg["DIAS_LIBRES_20"]);
                    wrg["DIAS_LIBRES_40"] = Convert.ToInt32(rg["DIAS_LIBRES_40"]);
                    wrg["BL"] = Convert.ToDecimal(rg["BL"]);
                    wrg["CARGO_FIJO"] = Convert.ToInt32(rg["CARGO_FIJO"]);
                    wrg["COMENTARIOS"] = rg["COMENTARIOS"].ToString().Trim();
                    wrg["NUMERO_CONTRATO"] = rg["NUMERO_CONTRATO"].ToString().Trim();
                    wrg["VIA_PASAPOR"] = rg["VIA_PASAPOR"].ToString().Trim();
                    wrg["DOOR"] = rg["DOOR"].ToString().Trim();
                    wrg["DELIVERY"] = rg["DELIVERY"].ToString().Trim();
                    wrg["ZIPCODE"] = rg["ZIPCODE"].ToString().Trim();

                    DtValor_MT.Rows.Add(wrg);
                    nitem++;
                }
                Session["DtValor_MT"] = DtValor_MT;

            }

        }
        protected void Sel_CheckedChanged(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.CheckBox wvalmargen = (System.Web.UI.WebControls.CheckBox)sender;

            GridView grid = ((GridView)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer);

            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                string Nitem = Convert.ToString(GrdValorMT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                DataRow[] rg = DtSeleccionFCL.Select("NUMERO_CT='" + Nitem + "'", "");
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("Sel");
                if (wchkSel.Checked == false)
                {
                    if (rg.Length > 0)
                    {
                        rg[0].Delete();
                        DtSeleccionFCL.AcceptChanges();
                        Session["DtSeleccionFCL"] = DtSeleccionFCL;
                        grdSeleccion.DataSource = DtSeleccionFCL;
                        grdSeleccion.DataBind();
                        pnlSeleccion.Visible = true;
                    }
                }
                else
                {
                    ActualizaGrillaFCL(1, row);
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        grdSeleccion.DataSource = DtSeleccionFCL;
                        grdSeleccion.DataBind();
                        pnlSeleccion.Visible = true;
                    }
                }
            }
            else
            {
                ActualizaGrillaFCL(1, row);
                if (Session["DtSeleccionFCL"] != null)
                {
                    DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                    grdSeleccion.DataSource = DtSeleccionFCL;
                    grdSeleccion.DataBind();
                    pnlSeleccion.Visible = true;
                }
            }
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            bool esZipcode = false;
            if (Session["DtAdicionalesFCLFIJOS"] != null)
            {
                DtAdicionalesFCLFIJOS = (DataTable)Session["DtAdicionalesFCLFIJOS"];
            }
            if (Session["DtAdicionalesFCLFOPC"] != null)
            {
                DtAdicionalesFCLFOPC = (DataTable)Session["DtAdicionalesFCLFOPC"];
            }

            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                DataRow[] rz = DtSeleccionFCL.Select("ZIPCODE<>''", "");
                if (rz.Length > 0)
                    esZipcode = true;
            }
            else
            {
                if (DtSeleccionFCL.Rows.Count == 0)
                {
                    DtSeleccionFCL = DtValor_MT.Copy();
                    DtSeleccionFCL.Clear();
                }
            }

            

            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                if (DtSeleccionFCL != null && DtSeleccionFCL.Rows.Count > 0)
                {
                    if (DtAdicionalesFCLFIJOS.Rows.Count > 0)
                    {
                        foreach (DataRow rd in DtAdicionalesFCLFIJOS.Rows)
                        {
                            DataRow[] rb = DtSeleccionFCL.Select("NUMERO_CT='" + rd["NUMERO_CT"].ToString() + "'", "");
                            if (rb.Length > 0)
                            {
                                DtSeleccionFCL.Rows.Remove(rb[0]);
                            }
                        }
                    }
                    if (DtAdicionalesFCLFOPC.Rows.Count > 0)
                    {
                        foreach (DataRow rd in DtAdicionalesFCLFOPC.Rows)
                        {
                            DataRow[] rb = DtSeleccionFCL.Select("NUMERO_CT='" + rd["NUMERO_CT"].ToString() + "'", "");
                            if (rb.Length > 0)
                            {
                                DtSeleccionFCL.Rows.Remove(rb[0]);
                            }
                        }
                    }
                }
            }

            if (Session["DtRecargoALLin"] != null)
            {
                DtRecargoALLin = (DataTable)Session["DtRecargoALLin"];
            }

            if (chkAll.Checked == true)
            {
                
                foreach (GridViewRow row in GrvAllinFCL.Rows)
                {
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                    System.Web.UI.WebControls.TextBox valMrg = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTFCL");
                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");

                    decimal wvalmrg = Convert.ToDecimal(valMrg.Text);

                    DataRow[] rg = DtRecargoALLin.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                    DataRow[] wrg = DtSeleccionFCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                    if (wrg.Length > 0)
                    {
                        wrg[0].Delete();
                        DtSeleccionFCL.AcceptChanges();
                    }
                    if (rg.Length > 0)
                    {
                        DataRow RSel = DtSeleccionFCL.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                        RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                        RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                        RSel["VALOR"] = Convert.ToDecimal(rg[0]["VALOR"]) + wvalmrg;                                
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["TIPOCNTR"] = rg[0]["TIPOCNTR"].ToString().Trim();
                        RSel["NUM_ITEM"] = 1;
                        RSel["FECHAV"] = rg[0]["FECHAV"].ToString().Trim();
                        RSel["DIAS_LIBRES_20"] = rg[0]["DIAS_LIBRES_20"].ToString().Trim();
                        RSel["DIAS_LIBRES_40"] = rg[0]["DIAS_LIBRES_40"].ToString().Trim();
                        RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                        RSel["COMENTARIOS"] = observa.Text.Trim();
                        RSel["CODIGOGP"] = "01";
                        RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                        RSel["COMODITY"] = rg[0]["COMODITY"].ToString().Trim();
                        RSel["COBRO"] = rg[0]["COBRO"].ToString().Trim();
                        RSel["FRECU"] = "0";
                        RSel["BL"] = 0;
                        RSel["DIASTRA"] = Convert.ToInt32(0);
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["COSTO1"] = Convert.ToDecimal(rg[0]["COSTO1"]);
                        RSel["CMINIMA"] = Convert.ToDecimal(rg[0]["CMINIMA"]);
                        RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]);
                        RSel["SELEC1"] = Convert.ToDecimal(rg[0]["SELEC1"]);
                        RSel["MARGEN_UT"] = wvalmrg;
                        RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                        RSel["CARGO_FIJO"] = 1;
                        RSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                        RSel["DLIBRES_VENTA"] = 0;

                        DtSeleccionFCL.Rows.Add(RSel);
                        Session["DtSeleccionFCL"] = DtSeleccionFCL;

                    }
                }
            }
            else
            {
                bool continua = true;
                //foreach (GridViewRow row in grdAdicionalFCLFIJOS.Rows)
                //{
                //    //string Nitem = Convert.ToString(grdAdicionalFCLFIJOS.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                //    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                //    System.Web.UI.WebControls.TextBox valMrg = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTFCL");
                //    //if (valMrg.Text == "" || valMrg.Text == "0.00" || valMrg.Text == "0")
                //    //{
                //    //    continua = false;
                //    //}
                //}

                if (continua==true)
                {
                    foreach (GridViewRow row in grdAdicionalFCLFIJOS.Rows)
                    {

                        //string Nitem = Convert.ToString(grdAdicionalFCLFIJOS.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                        System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                        System.Web.UI.WebControls.TextBox valMrg = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTFCL");
                        System.Web.UI.WebControls.TextBox tipocnt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtTIPOCNTR");
                        System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");

                        decimal wvalmrg = Convert.ToDecimal(valMrg.Text);

                        DataRow[] rg = DtAdicionalesFCLFIJOS.Select("NUMERO_CT='" + numct.Text.Trim() + "' AND TIPOCNTR='" + tipocnt.Text + "'", "");

                        if (rg[0]["ZIPCODE"].ToString() != "")
                            esZipcode = true;

                        if (rg.Length > 0)
                        {
                            DataRow RSel = DtSeleccionFCL.NewRow();
                            RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                            RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                            RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                            RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                            RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                            RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                            RSel["VALOR"] = Convert.ToDecimal(rg[0]["VALOR"]) + wvalmrg;                                // rg[0]["VALOR"].ToString().Trim();
                            RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                            RSel["TIPOCNTR"] = rg[0]["TIPOCNTR"].ToString().Trim();

                            RSel["NUM_ITEM"] = 1;
                            RSel["FECHAV"] = rg[0]["FECHAV"].ToString().Trim();
                            RSel["DIAS_LIBRES_20"] = rg[0]["DIAS_LIBRES_20"].ToString().Trim();
                            RSel["DIAS_LIBRES_40"] = rg[0]["DIAS_LIBRES_40"].ToString().Trim();
                            RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                            RSel["COMENTARIOS"] = observa.Text.Trim();
                            RSel["CODIGOGP"] = esZipcode ? "15" : "01";
                            RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                            RSel["COMODITY"] = rg[0]["COMODITY"].ToString().Trim();
                            RSel["COBRO"] = rg[0]["COBRO"].ToString().Trim();
                            //RSel["FRECU"] = rg[0]["FRECU"].ToString().Trim();
                            //RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                            RSel["FRECU"] = "0";
                            RSel["BL"] = 0;
                            RSel["DIASTRA"] = Convert.ToInt32(0);
                            RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                            RSel["COSTO1"] = Convert.ToDecimal(rg[0]["COSTO1"]);
                            RSel["CMINIMA"] = Convert.ToDecimal(rg[0]["CMINIMA"]);
                            RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]);
                            RSel["SELEC1"] = Convert.ToDecimal(rg[0]["SELEC1"]);
                            RSel["MARGEN_UT"] = wvalmrg;
                            RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                            RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                            RSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                            RSel["DLIBRES_VENTA"] = 0;

                            DtSeleccionFCL.Rows.Add(RSel);
                            Session["DtSeleccionFCL"] = DtSeleccionFCL;

                        }
                    }
                }
                //else
                //{
                //    RadNotificationMensajes.Show("TODOS los cargos fijos deben tener margen sugerido");
                //}
            }

            ActualizaGrilla_AdicionalesFCL(1);
            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];

                if (esZipcode == false)
                {
                    pnlSeleccion.Visible = true;
                    grdSeleccion.Visible = true;
                    grdSeleccion.DataSource = DtSeleccionFCL;
                    grdSeleccion.DataBind();
                }
                else
                {
                    GrdSeleccionZP.DataSource = DtSeleccionFCL;
                    GrdSeleccionZP.DataBind();
                }
            }

            CodOrg.Value = ""; CodDest.Value = ""; Codagt.Value = ""; Codlna.Value = ""; Codcnt.Value = "";

            string scrptbatch = @"function closeRadWindow() {
                    var radwindow = $find('<%=RadAdicionFCL.ClientID %>');
                    radwindow.close();
                    }";

            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "closeRadWindow()", scrptbatch, true);
        }


        //protected void txtMARGEN_UTFCL_TextChanged(object sender, EventArgs e)
        //{
        //    if (Session["DtAdicionalesFCLFIJOS"] != null)
        //    {
        //        DtAdicionalesFCLFIJOS = (DataTable)Session["DtAdicionalesFCLFIJOS"];
        //    }

        //    System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
        //    decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

        //    GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
        //    GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

        //    System.Web.UI.WebControls.TextBox valortr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
        //    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
        //    decimal wvalor = Convert.ToDecimal(valortr.Text);

        //    DataRow[] rg = DtAdicionalesFCLFIJOS.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");

        //    if (rg.Length > 0)
        //    {
        //        decimal valorg = Convert.ToDecimal(rg[0]["COSTO1"]);
        //        if (valmarg < valorg)
        //        {
        //            wvalmargen.Text = valorg.ToString().Trim();
        //            RadNotificationMensajes.Show("El Margen no puede ser menor al establecido !!!");
        //        }
        //    }
        //}

        protected void ActualizaGrilla_AdicionalesFCL(int proceso)   // 0 = remove items no checked,  1 no borra los items   
        {
            bool esZipcode = false;

            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                DataRow[] rz = DtSeleccionFCL.Select("ZIPCODE<>''", "");
                if (rz.Length > 0)
                    esZipcode = true;
            }

            DtAdicionalesFCLFOPC = (DataTable)Session["DtAdicionalesFCLFOPC"];
            
            if (DtAdicionalesFCLFOPC.Rows.Count > 0)
            {

                foreach (GridViewRow row in grdAdicionOpc.Rows)
                {
                    //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                    System.Web.UI.WebControls.TextBox tipocnt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtTIPOCNTR");

                    DataRow[] rg = DtAdicionalesFCLFOPC.Select("NUMERO_CT='" + numct.Text.Trim() + "' AND TIPOCNTR='" + tipocnt.Text + "'", "");

                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelFCL");
                    //if (wchkSel.Checked == true)
                    //{
                    System.Web.UI.WebControls.TextBox nombre = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNOMBRE");
                    System.Web.UI.WebControls.TextBox valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                    System.Web.UI.WebControls.TextBox moneda = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMONEDA");
                    System.Web.UI.WebControls.TextBox cobro = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCOBRO");
                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                    System.Web.UI.WebControls.TextBox margUt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTFCLopc");
                    System.Web.UI.WebControls.TextBox linea = (System.Web.UI.WebControls.TextBox)row.FindControl("txtLINEA");
                    System.Web.UI.WebControls.TextBox fechav = (System.Web.UI.WebControls.TextBox)row.FindControl("txtFECHAV");
                    

                    decimal wmargUt = Convert.ToDecimal(margUt.Text);

                        //decimal valcop = Convert.ToDecimal(valor.Text);
                        string comenta = observa.Text;

                    if (rg.Length > 0)
                    {
                        decimal wvalor = Convert.ToDecimal(rg[0]["VALOR"]);
                        decimal valcop = Convert.ToDecimal(rg[0]["MINIMA"]);

                        //decimal wmargen = Convert.ToDecimal(rg[0]["MARGEN_UT"]);
                        string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                        if (wcomenta != comenta)
                        {
                            rg[0]["OBSERVA"] = comenta;
                        }

                        DataRow RSel = DtSeleccionFCL.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                        RSel["CODIGOGP"] = esZipcode ? "15" : "01";
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                        RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                        RSel["COBRO"] = rg[0]["COBRO"].ToString().Trim();
                        RSel["COMENTARIOS"] = observa.Text.Trim();
                        RSel["VALOR"] = wvalor + wmargUt;
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["TIPOCNTR"] = rg[0]["TIPOCNTR"].ToString().Trim();
                        RSel["FECHAV"] = rg[0]["FECHAV"].ToString().Trim();
                        RSel["FRECU"] = "0";
                        RSel["BL"] = 0;
                        RSel["DIASTRA"] = 0;
                        RSel["COSTO1"] = 0;
                        RSel["MINIMA"] = 0;
                        RSel["CMINIMA"] = 0;
                        RSel["CMINIMA"] = 0;
                        RSel["MARGEN_UT"] = wmargUt;
                        RSel["PROFIT_AGT"] = 0;
                        RSel["DIAS_LIBRES_20"] = 0;
                        RSel["DIAS_LIBRES_40"] = 0;
                        RSel["NUM_ITEM"] = 1;
                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                        RSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                        RSel["DLIBRES_VENTA"] = 0;

                        DtSeleccionFCL.Rows.Add(RSel);
                        Session["DtSeleccionFCL"] = DtSeleccionFCL;
                    }

                    //}
                    //else
                    //{
                    //    if (rg.Length > 0)
                    //    {
                    //        if (proceso == 0)
                    //        {
                    //            DtValor_MT.Rows.Remove(rg[0]);
                    //            Session["DtValor_MT"] = DtValor_MT;
                    //        }
                    //    }
                    //}
                }
            }

            Session["DtAdicionalesFCLFOPC"] = DtAdicionalesFCLFOPC;
            if (esZipcode == false)
            {
                grdSeleccion.DataSource = DtSeleccionFCL;
                grdSeleccion.DataBind();
            }
            else
            {
                GrdSeleccionZP.DataSource = DtSeleccionFCL;
                GrdSeleccionZP.DataBind();
            }
        }

        protected void chkAll_CheckedChanged(object sender, EventArgs e)        //  para poner visible o no los cargos fijos si marcaron ALL IN
        {
            if (Session["DtValor_MT"] != null)
            {
                DtValor_MT = (DataTable)Session["DtValor_MT"];
                if (chkAll.Checked == true)
                {
                    grdAdicionalFCLFIJOS.Visible = false;
                    titulofijo.Visible = false;
                    //foreach (GridViewRow row in grdAdicionalFCLFIJOS.Rows)
                    //{
                    //    System.Web.UI.WebControls.TextBox wcontr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTFCL");
                    //    wcontr.ReadOnly = true;
                    //}

                }
                else
                {
                    grdAdicionalFCLFIJOS.Visible = true;
                    titulofijo.Visible = true;
                    foreach (GridViewRow row in grdAdicionalFCLFIJOS.Rows)
                    {
                        System.Web.UI.WebControls.TextBox wcontr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTFCL");
                        wcontr.ReadOnly = false;
                    }
                }
            }
        }

        //protected void txtMargenAllin_TextChanged(object sender, EventArgs e)       // vALIDA QUE EL VALOR DEL MARGEN NO SEA INFERIOR A LA TARIFA
        //{
        //    decimal valor = 0, margen = 0;
        //    valor = Convert.ToDecimal(txtTarifaAllin.Text);
        //    margen = Convert.ToDecimal(txtMargenAllin.Text);

        //    if (valor > margen)
        //    {
        //        RadNotificationMensajes.Show("El valor del Margen no puede ser inferior a la Tarifa");
        //        txtMargenAllin.Text = valor.ToString("0.00");
        //    }
        //}

        //protected void txtMARGEN_UTFCLopc_TextChanged(object sender, EventArgs e)
        //{
        //    if (Session["DtAdicionalesFCLFIJOS"] != null)
        //    {
        //        DtAdicionalesFCLFOPC = (DataTable)Session["DtAdicionalesFCLFOPC"];
        //    }

        //    System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
        //    decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

        //    GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
        //    GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

        //    System.Web.UI.WebControls.TextBox valortr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
        //    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
        //    decimal wvalor = Convert.ToDecimal(valortr.Text);

        //    //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

        //    DataRow[] rg = DtAdicionalesFCLFOPC.Select("NUMERO_CT='" + numct.Text + "'", "");

        //    if (rg.Length > 0)
        //    {
        //        //decimal valorg = Convert.ToDecimal(rg[0]["SELEC1"]);
        //        if (valmarg < wvalor)
        //        {
        //            wvalmargen.Text = wvalor.ToString().Trim();
        //            RadNotificationMensajes.Show("El Margen no puede ser menor al establecido !!!");
        //        }
        //    }
        //}

        protected void btnVistaPrevia_Click(object sender, EventArgs e)
        {
            XXModal.Value = "FCL";
            tipoCotizacion = "M";
            Session["tipoCotizacion"] = tipoCotizacion;

            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                if(DtSeleccionFCL.Rows.Count > 0)
                {
                    DataRow[] rg = DtSeleccionFCL.Select("CODIGOGP='02'", "");
                    if(rg.Length>0)
                    {
                        //if (Session["nro_cotizacion"] != null)
                        //{
                        //    nro_cotizacion = (string)Session["nro_cotizacion"];
                        //}
                        //else
                        //{
                        //    nro_cotizacion = "00";
                        //}
                        //ImprimeCotizacion(nro_cotizacion, "FCL");
                        ImprimeCotizacion("00", "FCL");
                        RadTabStrip1.Tabs[8].Selected = true;
                        RadMultiPage1.SelectedIndex = 8;
                        RadTabStrip1.Tabs[8].Visible = true;
                    }
                    else
                    {
                        RadTabStrip1.Tabs[6].Selected = true;
                        RadMultiPage1.SelectedIndex = 6;
                        RadTabStrip1.Tabs[6].Visible = true;
                    }
                }
            }
        }
        #endregion


        #region  *************** Tarifas Maritimas LCL ********************


        protected void btnConsultaLCL_Click(object sender, EventArgs e)
        {
            DtTarifaLCL.Clear();
            GrdLCL.DataSource = null;
            Session["DtTarifaLCL"] = null;

            if (cboImpoExpoLCL.SelectedValue != null && cboImpoExpoLCL.SelectedValue != "")
            {
                string strSQL = "", ImpExp = "", tam = "", lna = "", pod = "", pol = "";

                ImpExp = cboImpoExpoLCL.SelectedValue.Trim();
                lna = cboLineaLCL.SelectedValue.Trim() != "" ? cboLineaLCL.SelectedValue.Trim() : "";
                pod = cboPtoDestLCL.SelectedValue.Trim() != "" ? cboPtoDestLCL.SelectedValue.Trim() : "";
                pol = cboPtoOrigLCL.SelectedValue.Trim() != "" ? cboPtoOrigLCL.SelectedValue.Trim() : "";

                strSQL = "Exec sp_busca_valor_LCL '01'," + ImpExp + ",'" + pol + "','" + pod + "','" + lna + "','" + txtCodTarifaLCL.Text.Trim() + "',''";
                DtTarifaLCL = GetData(strSQL);
                if(DtTarifaLCL.Rows.Count > 0)
                {
                    GrdLCL.DataSource = DtTarifaLCL;
                    GrdLCL.DataBind();
                    Session["DtTarifaLCL"] = DtTarifaLCL;

                    DtULSHandling.Clear();
                    strSQL = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'LCL','" + pod + "'";
                    DtULSHandling = GetData(strSQL);


                    DtULSHandling = GetData(strSQL);
                    if (DtULSHandling.Rows.Count > 0)
                    {
                        GrvULSh.DataSource = DtULSHandling;
                        GrvULSh.DataBind();
                        if (GrvULSh.Rows.Count > 0)
                        {
                            foreach (GridViewRow wrow in GrvULSh.Rows)
                            {
                                System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                                System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                                decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                if (wvalor == 0)
                                {
                                    CMINIMA.ReadOnly = true;
                                }

                                if (cNombre.Text.Trim() == "COLLECT FEE")
                                {
                                    wdrop.Items.Add(new ListItem("PORCENTAJE"));
                                }
                                else
                                {
                                    wdrop.Items.Add(new ListItem("EMBARQUE"));
                                }
                            }
                        }
                        Session["DtULSHandling"] = DtULSHandling;
                    }

                }
                else
                {
                    RadNotificationMensajes.Show("No se encontraron tarifas con estos requerimientos");
                }
            }

        }

        protected void cboPtoOrigLCL_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+','+RTRIM(PAIS)) AS NOMBRE FROM PUERTO WHERE PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%' ORDER BY NMB";
            DtExterna = GetData(sqlSelectCommand);
            cboPtoOrigLCL.ClearSelection();
            cboPtoOrigLCL.Items.Clear();
            cboPtoOrigLCL.DataSource = DtExterna;
            cboPtoOrigLCL.DataTextField = "NOMBRE";
            cboPtoOrigLCL.DataValueField = "CODIGO";
            cboPtoOrigLCL.Font.Size = 8;
            cboPtoOrigLCL.Font.Name = "Tahoma";
            cboPtoOrigLCL.DataBind();
        }

        protected void cboPtoDestLCL_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+','+RTRIM(PAIS)) AS NOMBRE FROM PUERTO WHERE PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%' ORDER BY NMB";
            DtExterna = GetData(sqlSelectCommand);
            cboPtoDestLCL.ClearSelection();
            cboPtoDestLCL.Items.Clear();
            cboPtoDestLCL.DataSource = DtExterna;
            cboPtoDestLCL.DataTextField = "NOMBRE";
            cboPtoDestLCL.DataValueField = "CODIGO";
            cboPtoDestLCL.Font.Size = 8;
            cboPtoDestLCL.Font.Name = "Tahoma";
            cboPtoDestLCL.DataBind();
        }

        protected void cboLineaLCL_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "SELECT LNA,NOL,RTRIM(LNA) + ' - ' + RTRIM(NOL) AS NOMBRE FROM LINEAMAR WHERE LNA LIKE '%" + e.Text + "%' OR NOL LIKE '" + e.Text + "%' ORDER BY NOL";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboLineaLCL.DataSource = DTLinea;
            cboLineaLCL.DataTextField = "NOMBRE";
            cboLineaLCL.DataValueField = "LNA";
            cboLineaLCL.DataBind();
        }

        protected void ActualizaGrillaLCL(int proceso, GridViewRow row)   // 0 = remove items no checked,  1 no borra los items   
        {
            DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];

            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
            }

            if (DtTarifaLCL.Rows.Count > 0)
            {
                if (DtSeleccionLCL.Rows.Count == 0)
                {
                    DtSeleccionLCL = DtTarifaLCL.Copy();
                    DtSeleccionLCL.Clear();
                }

                string Nitem = "";
                Nitem = Convert.ToString(GrdLCL.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

                DataRow[] rg = DtTarifaLCL.Select("NUMERO_CT='" + Nitem + "'", "");

                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelLCL");
                if (wchkSel.Checked == true)
                {
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                    System.Web.UI.WebControls.TextBox nombre = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNOMBRE");
                    System.Web.UI.WebControls.TextBox agente = (System.Web.UI.WebControls.TextBox)row.FindControl("txtAGENTE");
                    //System.Web.UI.WebControls.TextBox valor58 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtW5_TON8");
                    //System.Web.UI.WebControls.TextBox valor614 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtW6_TON14");
                    //System.Web.UI.WebControls.TextBox valorMY614 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtWT_MAYOR_14");
                    //System.Web.UI.WebControls.TextBox valIMO = (System.Web.UI.WebControls.TextBox)row.FindControl("txtIMO_VALOR");
                    System.Web.UI.WebControls.TextBox moneda = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMONEDA");
                    System.Web.UI.WebControls.TextBox cobro = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCOBRO");
                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                    //System.Web.UI.WebControls.TextBox margUt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_SUGERIDOLCL");
                    System.Web.UI.WebControls.TextBox diastra = (System.Web.UI.WebControls.TextBox)row.FindControl("txtDIASTRA");
                    System.Web.UI.WebControls.TextBox linea = (System.Web.UI.WebControls.TextBox)row.FindControl("txtLINEA");
                    System.Web.UI.WebControls.TextBox fechav = (System.Web.UI.WebControls.TextBox)row.FindControl("txtFECHAV");

                    //decimal wmargUt = Convert.ToDecimal(margUt.Text);
                    //decimal valcop = Convert.ToDecimal(valor.Text);
                    //string comenta = observa.Text;

                    //if (rg.Length > 0)
                    //{

                    //    decimal valbl = Convert.ToDecimal(rg[0]["BL"]);
                    //    decimal wmargen = Convert.ToDecimal(rg[0]["MARGEN_SUGERIDO"]);
                    //    string wcomenta = rg[0]["OBSERVA"].ToString().Trim();
                    //    decimal incremento = 0;

                    //    if (wmargen < wmargUt)
                    //    {
                    //        rg[0]["MARGEN_SUGERIDO"] = wmargUt;
                    //    }

                    //    if (wmargUt > 0)
                    //    {
                    //        incremento = valbl + wmargUt;
                    //    }
                    //    if (wcomenta != comenta)
                    //    {
                    //        rg[0]["OBSERVA"] = comenta;
                    //    }

                    DataRow[] Wrd = DtSeleccionLCL.Select("NUMERO_CT='" + Nitem + "'", "");
                    if (Wrd.Length == 0)
                    {
                        DataRow RSel = DtSeleccionLCL.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                        RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                        RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) ;
                        RSel["W5_TON8"] = Convert.ToDecimal(rg[0]["W5_TON8"]);
                        RSel["W6_TON14"] = Convert.ToDecimal(rg[0]["W6_TON14"]) ;
                        RSel["WT_MAYOR_14"] = Convert.ToDecimal(rg[0]["WT_MAYOR_14"]) ;
                        RSel["IMO_VALOR"] = Convert.ToDecimal(rg[0]["IMO_VALOR"]) ;
                        RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                        RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]) ;
                        RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                        RSel["MARGEN_SUGERIDO"] = 0;
                        RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                        RSel["COMENTARIOS"] = observa.Text.Trim();
                        RSel["CMINIMA"] = 0;
                        RSel["CT_MINIMA_58"] = 0;
                        RSel["CT_MINIMA_614"] = 0;
                        RSel["CT_MINIMA_MY614"] = 0;
                        RSel["IMO_MINIMA"] = 0;
                        RSel["BL"] = 0;
                        RSel["COMODITY"] = "";
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["FRECU"] = 0;
                        RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                        RSel["CONTRATO"] = "";
                        RSel["F_VALIDA"] = rg[0]["F_VALIDA"].ToString().Trim();
                        RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                        RSel["IB"] = rg[0]["IB"].ToString().Trim();
                        RSel["NUM_ITEM"] = 1;
                        RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                        DtSeleccionLCL.Rows.Add(RSel);
                        Session["DtSeleccionLCL"] = DtSeleccionLCL;

                    }
                }

            }

            Session["DtTarifaLCL"] = DtTarifaLCL;
            GrdLCL.DataSource = DtTarifaLCL;
            GrdLCL.DataBind();

            ActualizaSeleccionLCL();

        }

        protected void GrdLCL_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                DataRow[] Dr;

                if (Session["DtTarifaLCL"] != null)
                {
                    DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = GrdLCL.Rows[index];

                            KeyValor = GrdLCL.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtTarifaLCL.Select("NUMERO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                //Dr[0].Delete();         // Solo marca el registro como eliminado
                                //Dr[0].AcceptChanges();
                                DtTarifaLCL.Rows.Remove(Dr[0]);
                                Session["DtTarifaLCL"] = DtTarifaLCL;
                                //GrdLCL.DataSource = DtTarifaLCL;
                                //GrdLCL.DataBind();
                            }

                            break;
                        case "Seleccionar":

                            int indice = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemA = GrdLCL.Rows[indice];

                            KeyValor = GrdLCL.DataKeys[indice].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            string ImpExp = cboImpoExpoLCL.SelectedValue.Trim();

                            Dr = DtTarifaLCL.Select("NUMERO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {
                                CodOrg.Value = Dr[0]["PTO_ORI"].ToString().Trim();
                                CodDest.Value = Dr[0]["PTO_DES"].ToString().Trim();
                                Codagt.Value = Dr[0]["AGENTE"].ToString().Trim();
                                Codlna.Value = Dr[0]["LINEA"].ToString().Trim();

                                string tam = "";
                                string lna = Dr[0]["LINEA"].ToString().Trim();

                                //DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];
                                //DtRecargoALLinLCL = DtTarifaLCL.Copy();
                                //DtRecargoALLinLCL.Clear();
                                //DtRecargoALLinLCL = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 0");
                                //if (DtRecargoALLin.Rows.Count > 0)
                                //{
                                //    txtCodigoAllinLCL.Text = DtRecargoALLinLCL.Rows[0]["NUMERO_CT"].ToString().Trim();
                                //    txtNombreAllinLCL.Text = DtRecargoALLinLCL.Rows[0]["NOMBRE"].ToString().Trim();
                                //    txtMonedaAllinLCL.Text = DtRecargoALLinLCL.Rows[0]["MONEDA"].ToString().Trim();
                                //    txtTarifaAllinLCL.Text = DtRecargoALLinLCL.Rows[0]["VALOR"].ToString().Trim();
                                //    txtMargenAllinLCL.Text = DtRecargoALLinLCL.Rows[0]["VALOR"].ToString().Trim();
                                //}

                                DtAdicionalesLCLFIJOS = DtTarifaLCL.Copy();
                                DtAdicionalesLCLFIJOS.Clear();
                                DtAdicionalesLCLFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_LCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 0");
                                if (DtAdicionalesLCLFIJOS.Rows.Count > 0)
                                {
                                    foreach (DataRow dr in DtAdicionalesLCLFIJOS.Rows)
                                    {
                                        dr["PTO_ORI"] = Dr[0]["PTO_ORI"].ToString().Trim();
                                        dr["PTO_DES"] = Dr[0]["PTO_DES"].ToString().Trim();
                                        dr["AGENTE"] = Dr[0]["AGENTE"].ToString().Trim();
                                        dr["LINEA"] = Dr[0]["LINEA"].ToString().Trim();
                                        dr["TIPOCNTR"] = "";
                                    }

                                    grdAdicionalLCLFIJOS.DataSource = DtAdicionalesLCLFIJOS;
                                    grdAdicionalLCLFIJOS.DataBind();

                                    if (grdAdicionalLCLFIJOS.Rows.Count > 0)
                                    {
                                        foreach (GridViewRow wrow in grdAdicionalLCLFIJOS.Rows)
                                        {
                                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                            if (wvalor == 0)
                                            {
                                                CMINIMA.ReadOnly = true;
                                            }
                                        }
                                    }
                                }

                                chkAll.Checked = false;

                                Session["DtAdicionalesLCLFIJOS"] = DtAdicionalesLCLFIJOS;

                                //***** OPCIONALES ***
                                DtAdicionalesLCLFOPC = DtTarifaLCL.Copy();
                                DtAdicionalesLCLFOPC.Clear();
                                DtAdicionalesLCLFOPC = GetData("EXEC sp_busca_TarifaAdicionales_LCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 0");
                                if (DtAdicionalesLCLFOPC.Rows.Count > 0)
                                {
                                    foreach (DataRow dr in DtAdicionalesLCLFOPC.Rows)
                                    {
                                        dr["PTO_ORI"] = Dr[0]["PTO_ORI"].ToString().Trim();
                                        dr["PTO_DES"] = Dr[0]["PTO_DES"].ToString().Trim();
                                        dr["AGENTE"] = Dr[0]["AGENTE"].ToString().Trim();
                                        dr["LINEA"] = Dr[0]["LINEA"].ToString().Trim();
                                        dr["TIPOCNTR"] = "";
                                    }

                                    grdAdicionOpcLCL.DataSource = DtAdicionalesLCLFOPC;
                                    grdAdicionOpcLCL.DataBind();

                                    if (grdAdicionOpcLCL.Rows.Count > 0)
                                    {
                                        foreach (GridViewRow wrow in grdAdicionOpcLCL.Rows)
                                        {
                                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                            if (wvalor == 0)
                                            {
                                                CMINIMA.ReadOnly = true;
                                            }
                                        }
                                    }
                                }

                                Session["DtAdicionalesLCLFOPC"] = DtAdicionalesLCLFOPC;
                                //*****************
                                string script = "function f(){openRadWindowLCL(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

                                //ActualizaSeleccionLCL();

                                if (Session["DtSeleccionLCL"] != null)
                                {
                                    DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                                    //grdSeleccionLCL.DataSource = DtSeleccionLCL;
                                    //grdSeleccionLCL.DataBind();
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void SelLCL_CheckedChanged(object sender, EventArgs e)
        {
            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
            }
            System.Web.UI.WebControls.CheckBox Chkm = (System.Web.UI.WebControls.CheckBox)sender;

            GridView grid = ((GridView)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer);

            System.Web.UI.WebControls.TextBox wnum = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
            //string Nitem = Convert.ToString(GrdValorMT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
            if (Chkm.Checked == false)
            {
                if (DtSeleccionLCL.Rows.Count > 0)
                {
                    DataRow[] rg = DtSeleccionLCL.Select("NUMERO_CT='" + wnum.Text + "'", "");
                    if (rg.Length > 0)
                    {
                        DtSeleccionLCL.Rows.Remove(rg[0]);
                        Session["DtSeleccionLCL"] = DtSeleccionLCL;
                    }
                }
            }
            else
            {
                ActualizaGrillaLCL(1, row);
                if (Session["DtSeleccionLCL"] != null)
                {
                    DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                    //grdSeleccionLCL.DataSource = DtSeleccionLCL;
                    //grdSeleccionLCL.DataBind();
                    //pnlSeleccionLCL.Visible = true;
                }
            }
        }

        protected void grdSeleccionLCL_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                DataRow[] Dr;

                if (Session["DtSeleccionLCL"] != null)
                {
                    DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = grdSeleccionLCL.Rows[index];

                            KeyValor = grdSeleccionLCL.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtSeleccionLCL.Select("NUMERO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                DtSeleccionLCL.AcceptChanges();

                                Session["grdSeleccionLCL"] = DtSeleccionLCL;
                                grdSeleccionLCL.DataSource = DtSeleccionLCL;
                                grdSeleccionLCL.DataBind();
                            }

                            break;

                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void chkAllLCL_CheckedChanged(object sender, EventArgs e)
        {
            if (Session["DtTarifaLCL"] != null)
            {
                DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];
 
                grdAdicionalLCLFIJOS.Visible = true;
                titulofijo.Visible = true;
                foreach (GridViewRow row in grdAdicionalLCLFIJOS.Rows)
                {
                    System.Web.UI.WebControls.TextBox wcontr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTLCL");
                    wcontr.ReadOnly = false;
                }
            }
        }

        //protected void txtMARGEN_UTLCL_TextChanged(object sender, EventArgs e)
        //{
        //    if (Session["DtAdicionalesLCLFOPC"] != null)
        //    {
        //        DtAdicionalesLCLFOPC = (DataTable)Session["DtAdicionalesLCLFOPC"];
        //    }

        //    System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
        //    decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

        //    GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
        //    GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

        //    System.Web.UI.WebControls.TextBox valortr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
        //    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
        //    decimal wvalor = Convert.ToDecimal(valortr.Text);

        //    DataRow[] rg = DtAdicionalesLCLFOPC.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");

        //    if (rg.Length > 0)
        //    {
        //        decimal valorg = Convert.ToDecimal(rg[0]["SELEC1"]);
        //        if (valmarg < valorg)
        //        {
        //            wvalmargen.Text = valorg.ToString().Trim();
        //            RadNotificationMensajes.Show("El Margen no puede ser menor al establecido !!!");
        //        }
        //    }
        //}

        //protected void txtMargenAllinLCL_TextChanged(object sender, EventArgs e)
        //{
        //    decimal valor = 0, margen = 0;
        //    valor = Convert.ToDecimal(txtTarifaAllinLCL.Text);
        //    margen = Convert.ToDecimal(txtMargenAllinLCL.Text);

        //    if (valor > margen)
        //    {
        //        RadNotificationMensajes.Show("El valor del Margen no puede ser inferior a la Tarifa");
        //        txtMargenAllinLCL.Text = valor.ToString("0.00");
        //    }
        //}

        //protected void txtMARGEN_UTLCLopc_TextChanged(object sender, EventArgs e)
        //{
        //    if (Session["DtAdicionalesLCLFOPC"] != null)
        //    {
        //        DtAdicionalesLCLFOPC = (DataTable)Session["DtAdicionalesLCLFOPC"];
        //    }

        //    System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
        //    decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

        //    GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
        //    GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

        //    System.Web.UI.WebControls.TextBox valortr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
        //    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
        //    decimal wvalor = Convert.ToDecimal(valortr.Text);

        //    //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

        //    DataRow[] rg = DtAdicionalesLCLFOPC.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");

        //    if (rg.Length > 0)
        //    {
        //        //decimal valorg = Convert.ToDecimal(rg[0]["SELEC1"]);
        //        if (valmarg < wvalor)
        //        {
        //            wvalmargen.Text = wvalor.ToString().Trim();
        //            RadNotificationMensajes.Show("El Margen no puede ser menor al establecido !!!");
        //        }
        //    }
        //}

        protected void btnSalirLCL_Click(object sender, EventArgs e)
        {
            int inbound = Convert.ToInt32(cboImpoExpoLCL.SelectedValue.Trim());
            if (Session["DtTarifaLCL"] != null)
            {
                DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];
            }
            if (Session["DtAdicionalesLCLFIJOS"] != null)
            {
                DtAdicionalesLCLFIJOS = (DataTable)Session["DtAdicionalesLCLFIJOS"];
            }
            if (Session["DtAdicionalesLCLFOPC"] != null)
            {
                DtAdicionalesLCLFOPC = (DataTable)Session["DtAdicionalesLCLFOPC"];
            }

            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
            }

            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
            }
            else
            {
                if (DtSeleccionLCL.Rows.Count == 0)
                {
                    DtSeleccionLCL = DtTarifaLCL.Copy();
                    DtSeleccionLCL.Clear();
                }
            }

            foreach (GridViewRow row in grdAdicionalLCLFIJOS.Rows)
            {

                //string Nitem = Convert.ToString(grdAdicionalFCLFIJOS.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                System.Web.UI.WebControls.TextBox valMrg = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTLCL");
                System.Web.UI.WebControls.TextBox valMrgMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");
                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");

                decimal wvalmrg = Convert.ToDecimal(valMrg.Text);
                decimal wvalmrgMIn = Convert.ToDecimal(valMrgMin.Text);

                DataRow[] rg = DtAdicionalesLCLFIJOS.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                DataRow[] wrg = DtSeleccionLCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                if (wrg.Length > 0)
                {
                    wrg[0].Delete();
                    DtSeleccionLCL.AcceptChanges();
                }
                if (rg.Length > 0)
                {
                    DataRow RSel = DtSeleccionLCL.NewRow();
                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                    RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                    RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                    RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                    RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["VALOR"]) + wvalmrg;
                    RSel["MARGEN_SUGERIDO"] = wvalmrg;
                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                    RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wvalmrgMIn;
                    RSel["CMINIMA"] = wvalmrgMIn;
                    RSel["W5_TON8"] = 0;
                    RSel["W6_TON14"] = 0;
                    RSel["WT_MAYOR_14"] = 0;
                    RSel["IMO_VALOR"] = 0;
                    RSel["CONTRATO"] = "";
                    RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                    RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["FECHAV"]);
                    RSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                    RSel["OBSERVA"] = rg[0]["CODIGO"].ToString().Trim();
                    RSel["COMENTARIOS"] = observa.Text.Trim();
                    RSel["CT_MINIMA_58"] = 0;
                    RSel["CT_MINIMA_614"] = 0;
                    RSel["CT_MINIMA_MY614"] = 0;
                    RSel["IMO_MINIMA"] = 0;
                    RSel["BL"] = 0;
                    RSel["COMODITY"] = "";
                    RSel["FRECU"] = 0;
                    RSel["DIASTRA"] = 0;
                    RSel["CONTRATO"] = "";
                    RSel["IB"] = rg[0]["IB"].ToString().Trim();
                    RSel["NUM_ITEM"] = 1;
                    RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                    DtSeleccionLCL.Rows.Add(RSel);
                    Session["DtSeleccionLCL"] = DtSeleccionLCL;

                }
            }


            ActualizaGrilla_AdicionalesLCL(1);
            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                grdSeleccionLCL.DataSource = DtSeleccionLCL;
                grdSeleccionLCL.DataBind();
            }

            CodOrg.Value = ""; CodDest.Value = ""; Codagt.Value = ""; Codlna.Value = ""; Codcnt.Value = "";

            string scrptbatch = @"function closeRadWindowLCL() {
                    var radwindowLCL = $find('<%=RadAdicionLCL.ClientID %>');
                    radwindowLCL.close();
                    }";

            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "closeRadWindowLCL()", scrptbatch, true);
        }
        protected void ActualizaSeleccionLCL()
        {
            if (DtSeleccionLCL.Rows.Count > 0)
            {
                foreach (GridViewRow row in GrdLCL.Rows)
                {
                    string Nitem = Convert.ToString(GrdLCL.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelLCL");
                    DataRow[] rs = DtSeleccionLCL.Select("NUMERO_CT='" + Nitem + "'", "");
                    if (rs.Length > 0)
                    {
                        wchkSel.Checked = true;
                    }
                }
            }
        }

        protected void ActualizaGrilla_AdicionalesLCL(int proceso)   // 0 = remove items no checked,  1 no borra los items   
        {
            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
            }
            if (Session["DtTarifaLCL"] != null)
            {
                DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];
            }
            DtAdicionalesLCLFOPC = (DataTable)Session["DtAdicionalesLCLFOPC"];

            if (DtAdicionalesLCLFOPC.Rows.Count > 0)
            {

                foreach (GridViewRow row in grdAdicionOpcLCL.Rows)
                {
                    //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");

                    DataRow[] rg = DtAdicionalesLCLFOPC.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");

                    DataRow[] wrg = DtSeleccionLCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                    if (wrg.Length > 0)
                    {
                        wrg[0].Delete();
                        DtSeleccionLCL.AcceptChanges();
                    }

                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelOPLCL");
                    //if (wchkSel.Checked == true)
                    //{
                        System.Web.UI.WebControls.TextBox nombre = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNOMBRE");
                        System.Web.UI.WebControls.TextBox valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                        System.Web.UI.WebControls.TextBox moneda = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMONEDA");
                        System.Web.UI.WebControls.TextBox cobro = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCOBRO");
                        System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                        System.Web.UI.WebControls.TextBox margUt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTLCLopc");
                        System.Web.UI.WebControls.TextBox linea = (System.Web.UI.WebControls.TextBox)row.FindControl("txtLINEA");
                        System.Web.UI.WebControls.TextBox fechav = (System.Web.UI.WebControls.TextBox)row.FindControl("txtFECHAV");
                        System.Web.UI.WebControls.TextBox valMrgMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");

                        decimal wvalmrgMIn = Convert.ToDecimal(valMrgMin.Text);
                        decimal wmargUt = Convert.ToDecimal(margUt.Text);

                        //decimal valcop = Convert.ToDecimal(valor.Text);
                        string comenta = observa.Text;

                        if (rg.Length > 0)
                        {
                            decimal wvalor = Convert.ToDecimal(rg[0]["VALOR"]);
                            decimal valcop = Convert.ToDecimal(rg[0]["MINIMA"]);
                            //decimal wmargen = Convert.ToDecimal(rg[0]["MARGEN_UT"]);
                            string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                            if (wcomenta != comenta)
                            {
                                rg[0]["OBSERVA"] = comenta;
                            }

                            DataRow RSel = DtSeleccionLCL.NewRow();
                            //RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                            //RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                            //RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                            //RSel["CODIGOGP"] = "01";
                            //RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                            //RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                            //RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                            //RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                            //RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                            //RSel["MINIMA"] = 0;
                            //RSel["W5_TON8"] = 0;
                            //RSel["W6_TON14"] = 0;
                            //RSel["WT_MAYOR_14"] = 0;
                            //RSel["IMO_VALOR"] = 0;
                            //RSel["RECARGO_AGENTE"] = wvalor + wmargUt;
                            //RSel["MARGEN_SUGERIDO"] = wmargUt ;
                            //RSel["F_VALIDA"] = rg[0]["FECHAV"].ToString().Trim();
                            //RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                            //RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                            //RSel["NUM_ITEM"] = 1;
                            //RSel["BL"] = 0;
                            //RSel["COMODITY"] = "";
                            //RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                            //RSel["FRECU"] = 0;
                            //RSel["DIASTRA"] = 0;
                            //RSel["CONTRATO"] = "";
                            //RSel["IB"] = Convert.ToInt32(rg[0]["IB"]);
                            //RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                            //RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                            RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                            RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                            RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                            RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                            RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                            RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                            RSel["COMENTARIOS"] = observa.Text.Trim();
                            RSel["RECARGO_AGENTE"] = wvalor + wmargUt;
                            RSel["MARGEN_SUGERIDO"] = wmargUt;
                            RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                            RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wvalmrgMIn;
                            RSel["CMINIMA"] = wvalmrgMIn;
                            RSel["W5_TON8"] = 0;
                            RSel["W6_TON14"] = 0;
                            RSel["WT_MAYOR_14"] = 0;
                            RSel["IMO_VALOR"] = 0;
                            RSel["CONTRATO"] = "";
                            RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                            RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["FECHAV"]);
                            RSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                            RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                            RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                            RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                            RSel["CT_MINIMA_58"] = 0;
                            RSel["CT_MINIMA_614"] = 0;
                            RSel["CT_MINIMA_MY614"] = 0;
                            RSel["IMO_MINIMA"] = 0;
                            RSel["BL"] = 0;
                            RSel["COMODITY"] = "";
                            RSel["FRECU"] = 0;
                            RSel["DIASTRA"] = 0;
                            RSel["CONTRATO"] = "";
                            RSel["IB"] = rg[0]["IB"].ToString().Trim();
                            RSel["NUM_ITEM"] = 1;
                            RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                            RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                            DtSeleccionLCL.Rows.Add(RSel);
                            Session["DtSeleccionLCL"] = DtSeleccionLCL;

                        }
                    //}
                    //else
                    //{
                    //    if (rg.Length > 0)
                    //    {
                    //        if (proceso == 0)
                    //        {
                    //            DtTarifaLCL.Rows.Remove(rg[0]);
                    //            Session["DtTarifaLCL"] = DtTarifaLCL;
                    //        }
                    //    }
                    //}
                }
            }

            Session["DtAdicionalesLCLFOPC"] = DtAdicionalesLCLFOPC;
            grdSeleccionLCL.DataSource = DtSeleccionLCL;
            grdSeleccionLCL.DataBind();

        }

        protected void txtMARGEN_SUGERIDOLCL_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtTarifaLCL"] != null)
            {
                DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];
            }

            System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
            decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            string Nitem = "";
            Nitem = Convert.ToString(GrdLCL.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

            DataRow[] rg = DtTarifaLCL.Select("NUMERO_CT='" + Nitem + "'", "");

            if (rg.Length > 0)
            {
                decimal valorg = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                decimal incremento = 0;
                if (valmarg < valorg)
                {
                    wvalmargen.Text = valorg.ToString().Trim();
                    RadNotificationMensajes.Show("El Margen no puede ser menor al establecido !!!");
                }
                else
                {

                    if (Session["DtSeleccionLCL"] != null)
                    {
                        DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                        if (DtSeleccionLCL.Rows.Count > 0)
                        {
                            DataRow[] wrg = DtSeleccionLCL.Select("NUMERO_CT='" + Nitem + "'", "");
                            if (wrg.Length > 0)
                            {
                                incremento = valmarg - valorg;
                                wrg[0]["W5_TON8"] = Convert.ToDecimal(rg[0]["W5_TON8"]) + valmarg;
                                wrg[0]["W6_TON14"] = Convert.ToDecimal(rg[0]["W6_TON14"]) + valmarg;
                                wrg[0]["WT_MAYOR_14"] = Convert.ToDecimal(rg[0]["WT_MAYOR_14"]) + valmarg;
                                wrg[0]["CT_W5_TON8"] = valmarg;
                                wrg[0]["CT_W6_TON14"] = valmarg;
                                wrg[0]["CT_WT_MAYOR_14"] = valmarg;
                                wrg[0]["IMO_VALOR"] = Convert.ToDecimal(rg[0]["IMO_VALOR"]) + valmarg;

                                Session["DtSeleccionLCL"] = DtSeleccionLCL;
                            }
                        }
                        grdSeleccionLCL.DataSource = DtSeleccionLCL;
                        grdSeleccionLCL.DataBind();
                    }
                }
            }
        }

        protected void btnVPreviaLCL_Click(object sender, EventArgs e)
        {
            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                if (DtSeleccionLCL.Rows.Count > 0)
                {
                    XXModal.Value = "LCL";
                    tipoCotizacion = "M";
                    Session["tipoCotizacion"] = tipoCotizacion;

                    //ImprimeCotizacion(nro_cotizacion, "LCL");
                    ImprimeCotizacion("00", "LCL");
                    RadTabStrip1.Tabs[8].Selected = true;
                    RadMultiPage1.SelectedIndex = 8;
                    RadTabStrip1.Tabs[8].Visible = true;
                    //DataRow[] rAt = DtSeleccionLCL.Select("CODIGOGP='01' AND CARGO_FIJO=2", "");
                    //if (rAt.Length > 0)
                    //{
                    //    decimal cminima = Convert.ToDecimal(rAt[0]["CMINIMA"]);
                    //    decimal CT_MINIMA_58 = Convert.ToDecimal(rAt[0]["CT_MINIMA_58"]);
                    //    decimal CT_MINIMA_614 = Convert.ToDecimal(rAt[0]["CT_MINIMA_614"]);
                    //    decimal CT_MINIMA_MY614 = Convert.ToDecimal(rAt[0]["CT_MINIMA_MY614"]);

                    //    //if (cminima == 0 || CT_MINIMA_58 == 0 || CT_MINIMA_614 == 0 || CT_MINIMA_MY614 == 0)
                    //    //{
                    //    //    RadNotificationMensajes.Show("Todos los valores de Margen deben estar diligenciados");
                    //    //}
                    //    //else
                    //    //{
                    //        DataRow[] rg = DtSeleccionLCL.Select("CODIGOGP='02'", "");
                    //        if (rg.Length > 0)
                    //        {
                    //            //if (Session["nro_cotizacion"] != null)
                    //            //{
                    //            //    nro_cotizacion = (string)Session["nro_cotizacion"];
                    //            //}
                    //            //else
                    //            //{
                    //            //    nro_cotizacion = "00";
                    //            //}

                    //            XXModal.Value = "LCL";
                    //            tipoCotizacion = "M";
                    //            Session["tipoCotizacion"] = tipoCotizacion;

                    //            //ImprimeCotizacion(nro_cotizacion, "LCL");
                    //            ImprimeCotizacion("00", "LCL");
                    //            RadTabStrip1.Tabs[8].Selected = true;
                    //            RadMultiPage1.SelectedIndex = 8;
                    //            RadTabStrip1.Tabs[8].Visible = true;
                    //    }
                    //        else
                    //        {
                    //            RadTabStrip1.Tabs[6].Selected = true;
                    //            RadMultiPage1.SelectedIndex = 6;
                    //            RadTabStrip1.Tabs[6].Visible = true;
                    //        }
                    //    //}
                    //}
                }
            }
        }

        private void txtTextoCambio_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtAdicionalesLCLFOPC"] != null)
            {
                DtAdicionalesLCLFOPC = (DataTable)Session["DtAdicionalesLCLFOPC"];
            }

            System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
            decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            System.Web.UI.WebControls.TextBox valortr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
            System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
            decimal wvalor = Convert.ToDecimal(valortr.Text);

            //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

            DataRow[] rg = DtAdicionalesLCLFOPC.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");

            if (rg.Length > 0)
            {
                //decimal valorg = Convert.ToDecimal(rg[0]["SELEC1"]);
                if (valmarg < wvalor)
                {
                    wvalmargen.Text = wvalor.ToString().Trim();
                    RadNotificationMensajes.Show("El Margen no puede ser menor al establecido !!!");
                }
            }
        }

        public void CargosAdicionales_LCL(string IDControl)
        {
            frm_Cotizador frmw = new frm_Cotizador();
            string KeyValor = IDControl;

            DataRow[] Dr;

            string ImpExp = frmw.cboImpoExpoLCL.SelectedValue.Trim();

            if (Session["DtTarifaLCL"] != null)
            {
                DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];

                Dr = DtTarifaLCL.Select("NUMERO_CT='" + KeyValor+ "'");
                if (Dr.Length > 0)
                {
                    frmw.CodOrg.Value = Dr[0]["PTO_ORI"].ToString().Trim();
                    frmw.CodDest.Value = Dr[0]["PTO_DES"].ToString().Trim();
                    frmw.Codagt.Value = Dr[0]["AGENTE"].ToString().Trim();
                    frmw.Codlna.Value = Dr[0]["LINEA"].ToString().Trim();

                    string tam = "";
                    string lna = Dr[0]["LINEA"].ToString().Trim();

                    DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];

                    DtAdicionalesLCLFIJOS = DtTarifaLCL.Copy();
                    DtAdicionalesLCLFIJOS.Clear();
                    DtAdicionalesLCLFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_LCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 0");
                    frmw.grdAdicionalLCLFIJOS.DataSource = DtAdicionalesLCLFIJOS;
                    frmw.grdAdicionalLCLFIJOS.DataBind();
                    chkAll.Checked = false;

                    Session["DtAdicionalesLCLFIJOS"] = DtAdicionalesLCLFIJOS;

                    //***** OPCIONALES ***
                    DtAdicionalesLCLFOPC = DtTarifaLCL.Copy();
                    DtAdicionalesLCLFOPC.Clear();
                    DtAdicionalesLCLFOPC = GetData("EXEC sp_busca_TarifaAdicionales_LCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 0");
                    if (DtAdicionalesLCLFOPC.Rows.Count > 0)
                    {
                        foreach (DataRow dr in DtAdicionalesLCLFOPC.Rows)
                        {
                            dr["PTO_ORI"] = Dr[0]["PTO_ORI"].ToString().Trim();
                            dr["PTO_DES"] = Dr[0]["PTO_DES"].ToString().Trim();
                            dr["AGENTE"] = Dr[0]["AGENTE"].ToString().Trim();
                            dr["LINEA"] = Dr[0]["LINEA"].ToString().Trim();
                            dr["TIPOCNTR"] = "";
                        }
                    }
                    grdAdicionOpcLCL.DataSource = DtAdicionalesLCLFOPC;
                    grdAdicionOpcLCL.DataBind();

                    Session["DtAdicionalesLCLFOPC"] = DtAdicionalesLCLFOPC;
                    //*****************
                    string script = "function f(){openRadWindowLCL(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);


                    //GrdValorMT.DataSource = DtValor_MT;
                    //GrdValorMT.DataBind();
                    //ActualizaSeleccionLCL();

                    if (Session["DtSeleccionLCL"] != null)
                    {
                        DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                        grdSeleccionLCL.DataSource = DtSeleccionLCL;
                        grdSeleccionLCL.DataBind();
                    }
                }
            }
        }

        void BindGridDetalles_LCL(string idPago, GridView tarifas)
        {
            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
            }
            if (Session["DtTarifaLCL"] != null)
            {
                DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];
            }
            DataRow[] rg = DtTarifaLCL.Select("NUMERO_CT='" + idPago + "'");
            DataTable DetTarifa = new DataTable();
            DetTarifa = DtTarifaLCL.Copy();
            DetTarifa.Clear();
            if (rg.Length > 0)
            {
                DataRow RSel = DetTarifa.NewRow();
     
                RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                RSel["MARGEN_SUGERIDO"] = 0;
                RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                RSel["COMODITY"] = "";
                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                RSel["FRECU"] = 0;
                RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                RSel["CONTRATO"] = "";
                RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                RSel["IB"] = rg[0]["IB"].ToString().Trim();
                RSel["NUM_ITEM"] = 1;
                RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                RSel["CT_MINIMA_58"] = 0;
                RSel["W5_TON8"] = Convert.ToDecimal(rg[0]["W5_TON8"]);
                RSel["CT_MINIMA_614"] = 0;
                RSel["W6_TON14"] = Convert.ToDecimal(rg[0]["W6_TON14"]);
                RSel["CT_MINIMA_MY614"] = 0;
                RSel["WT_MAYOR_14"] = Convert.ToDecimal(rg[0]["WT_MAYOR_14"]);
                RSel["IMO_MINIMA"] = 0;
                RSel["IMO_VALOR"] = Convert.ToDecimal(rg[0]["IMO_VALOR"]);
                RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]);
                RSel["CMINIMA"] = 0;

                DetTarifa.Rows.Add(RSel);
                tarifas.DataSource = DetTarifa;
                tarifas.DataBind();
            }
        }

        protected void GrdLCL_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string idPago = Convert.ToString(GrdLCL.DataKeys[e.Row.RowIndex].Values["NUMERO_CT"]);
                codigoLCL.Value = idPago;
                var grdDetalles = (GridView)e.Row.FindControl("GridViewDetallesLCL");
                BindGridDetalles_LCL(idPago, grdDetalles);
                if(grdDetalles.Rows.Count > 0)
                {
                    foreach(GridViewRow wrow in grdDetalles.Rows)
                    {
                        System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                        System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtCMINIMA");
                        decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                        if (wvalor == 0)
                        {
                            CMINIMA.ReadOnly = true;
                        }
                    }
                }
            }
        }

        protected void txtCMARGENLCL_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
            }
            if (Session["DtTarifaLCL"] != null)
            {
                DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];

                TextBox wcontrol = (TextBox)sender;
                GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)wcontrol).NamingContainer);
                decimal Valmargen = Convert.ToDecimal(wcontrol.Text);
                string Nitem = Convert.ToString(GrdLCL.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCODIGOCT");
                System.Web.UI.WebControls.TextBox CT_MINIMA_58 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCT_MINIMA_58");
                System.Web.UI.WebControls.TextBox CT_MINIMA_614 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCT_MINIMA_614");
                System.Web.UI.WebControls.TextBox CT_MINIMA_MY614 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCT_MINIMA_MY614");
                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCMINIMA");

                decimal wCT_MINIMA_58 = Convert.ToDecimal(CT_MINIMA_58.Text);
                decimal wCT_MINIMA_614 = Convert.ToDecimal(CT_MINIMA_614.Text);
                decimal wCT_MINIMA_MY614 = Convert.ToDecimal(CT_MINIMA_MY614.Text);
                decimal wCMINIMA = Convert.ToDecimal(CMINIMA.Text);

                DataRow[] rg = DtTarifaLCL.Select("NUMERO_CT='" + numct.Text + "'", "");
                if (rg.Length > 0)
                {
                    if (DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] Wrd = DtSeleccionLCL.Select("NUMERO_CT='" + numct.Text + "'", "");
                        if (Wrd.Length == 0)
                        {
                            DataRow RSel = DtSeleccionLCL.NewRow();
                            RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                            RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                            RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                            RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                            RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                            RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                            RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                            RSel["W5_TON8"] = Convert.ToDecimal(rg[0]["W5_TON8"]);
                            RSel["W6_TON14"] = Convert.ToDecimal(rg[0]["W6_TON14"]);
                            RSel["WT_MAYOR_14"] = Convert.ToDecimal(rg[0]["WT_MAYOR_14"]);
                            RSel["IMO_VALOR"] = Convert.ToDecimal(rg[0]["IMO_VALOR"]);
                            RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                            RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                            RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                            RSel["MARGEN_SUGERIDO"] = 0;
                            RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                            RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                            RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                            RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]);
                            RSel["CMINIMA"] = Convert.ToDecimal(rg[0]["CMINIMA"]);
                            RSel["CT_MINIMA_58"] = 0;
                            RSel["CT_MINIMA_614"] = 0;
                            RSel["CT_MINIMA_MY614"] = 0;
                            RSel["IMO_MINIMA"] = 0;
                            RSel["BL"] = 0;
                            RSel["COMODITY"] = "";
                            RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                            RSel["FRECU"] = 0;
                            RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                            RSel["CONTRATO"] = "";
                            RSel["F_VALIDA"] = rg[0]["F_VALIDA"].ToString().Trim();
                            RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                            RSel["IB"] = rg[0]["IB"].ToString().Trim();
                            RSel["NUM_ITEM"] = 1;
                            RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                            RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                            RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                            if (wcontrol.ID.Contains("MINIMA"))
                            {
                                RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wCMINIMA;
                                RSel["CMINIMA"] = wCMINIMA;
                            }
                            if (wcontrol.ID.Contains("MINIMA_58"))
                            {
                                RSel["W5_TON8"] = Convert.ToDecimal(rg[0]["W5_TON8"]) + wCT_MINIMA_58;
                                RSel["CT_MINIMA_58"] = wCT_MINIMA_58;
                            }
                            if (wcontrol.ID.Contains("MINIMA_614"))
                            {
                                RSel["W6_TON14"] = Convert.ToDecimal(rg[0]["W6_TON14"]) + wCT_MINIMA_614;
                                RSel["CT_MINIMA_614"] = wCT_MINIMA_614;
                            }
                            if (wcontrol.ID.Contains("MINIMA_MY614"))
                            {
                                RSel["WT_MAYOR_14"] = Convert.ToDecimal(rg[0]["WT_MAYOR_14"]) + wCT_MINIMA_MY614;
                                RSel["CT_MINIMA_MY614"] = wCT_MINIMA_MY614;
                            }
                            //if (wcontrol.ID.Contains("IMO_VALOR"))
                            //{
                            //    RSel["IMO_VALOR"] = Convert.ToDecimal(rg[0]["IMO_VALOR"]) + wIMO_MINIMA;
                            //    RSel["IMO_MINIMA"] = wIMO_MINIMA;
                            //}

                            DtSeleccionLCL.Rows.Add(RSel);
                            Session["DtSeleccionLCL"] = DtSeleccionLCL;
                            grdSeleccionLCL.DataSource = DtSeleccionLCL;
                            grdSeleccionLCL.DataBind();
                        }
                        else
                        {

                            if (wcontrol.ID.Contains("MINIMA"))
                            {
                                Wrd[0]["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wCMINIMA;
                                Wrd[0]["CMINIMA"] = wCMINIMA;
                            }
                            if (wcontrol.ID.Contains("MINIMA_58"))
                            {
                                Wrd[0]["W5_TON8"] = Convert.ToDecimal(rg[0]["W5_TON8"]) + wCT_MINIMA_58;
                                Wrd[0]["CT_MINIMA_58"] = wCT_MINIMA_58;
                            }
                            if (wcontrol.ID.Contains("MINIMA_614"))
                            {
                                Wrd[0]["W6_TON14"] = Convert.ToDecimal(rg[0]["W6_TON14"]) + wCT_MINIMA_614;
                                Wrd[0]["CT_MINIMA_614"] = wCT_MINIMA_614;
                            }
                            if (wcontrol.ID.Contains("MINIMA_MY614"))
                            {
                                Wrd[0]["WT_MAYOR_14"] = Convert.ToDecimal(rg[0]["WT_MAYOR_14"]) + wCT_MINIMA_MY614;
                                Wrd[0]["CT_MINIMA_MY614"] = wCT_MINIMA_MY614;
                            }
                            //if (wcontrol.ID.Contains("IMO_VALOR"))
                            //{
                            //     rg[0]["IMO_VALOR"] = Convert.ToDecimal(rg[0]["IMO_VALOR"]) + wIMO_MINIMA;
                            //     rg[0]["IMO_MINIMA"] = wIMO_MINIMA;
                            //}

                            Session["DtSeleccionLCL"] = DtSeleccionLCL;
                            grdSeleccionLCL.DataSource = DtSeleccionLCL;
                            grdSeleccionLCL.DataBind();
                        }
                    }
                    else
                    {
                        DtSeleccionLCL = DtTarifaLCL.Copy();
                        DtSeleccionLCL.Clear();
                        DataRow RSel = DtSeleccionLCL.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                        RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                        RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["W5_TON8"] = Convert.ToDecimal(rg[0]["W5_TON8"]);
                        RSel["W6_TON14"] = Convert.ToDecimal(rg[0]["W6_TON14"]);
                        RSel["WT_MAYOR_14"] = Convert.ToDecimal(rg[0]["WT_MAYOR_14"]);
                        RSel["IMO_VALOR"] = Convert.ToDecimal(rg[0]["IMO_VALOR"]);
                        RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                        RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                        RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                        RSel["MARGEN_SUGERIDO"] = 0;
                        RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                        RSel["CT_MINIMA_58"] = 0;
                        RSel["CT_MINIMA_614"] = 0;
                        RSel["CT_MINIMA_MY614"] = 0;
                        RSel["IMO_MINIMA"] = 0;
                        RSel["BL"] = 0;
                        RSel["COMODITY"] = "";
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["FRECU"] = 0;
                        RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                        RSel["CONTRATO"] = "";
                        RSel["F_VALIDA"] = rg[0]["F_VALIDA"].ToString().Trim();
                        RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                        RSel["IB"] = rg[0]["IB"].ToString().Trim();
                        RSel["NUM_ITEM"] = 1;
                        RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                        if (wcontrol.ID.Contains("MINIMA"))
                        {
                            RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wCMINIMA;
                            RSel["CMINIMA"] = wCMINIMA;
                        }
                        if (wcontrol.ID.Contains("MINIMA_58"))
                        {
                            RSel["W5_TON8"] = Convert.ToDecimal(rg[0]["W5_TON8"]) + wCT_MINIMA_58;
                            RSel["CT_MINIMA_58"] = wCT_MINIMA_58;
                        }
                        if (wcontrol.ID.Contains("MINIMA_614"))
                        {
                            RSel["W6_TON14"] = Convert.ToDecimal(rg[0]["W6_TON14"]) + wCT_MINIMA_614;
                            RSel["CT_MINIMA_614"] = wCT_MINIMA_614;
                        }
                        if (wcontrol.ID.Contains("MINIMA_MY614"))
                        {
                            RSel["WT_MAYOR_14"] = Convert.ToDecimal(rg[0]["WT_MAYOR_14"]) + wCT_MINIMA_MY614;
                            RSel["CT_MINIMA_MY614"] = wCT_MINIMA_MY614;
                        }
                        //if (wcontrol.ID.Contains("IMO_VALOR"))
                        //{
                        //    RSel["IMO_VALOR"] = Convert.ToDecimal(rg[0]["IMO_VALOR"]) + wIMO_MINIMA;
                        //    RSel["IMO_MINIMA"] = wIMO_MINIMA;
                        //}

                        DtSeleccionLCL.Rows.Add(RSel);
                        Session["DtSeleccionLCL"] = DtSeleccionLCL;
                        grdSeleccionLCL.DataSource = DtSeleccionLCL;
                        grdSeleccionLCL.DataBind();

                    }

                    ActualizaSeleccionLCL();
                }
            }

        }
            #endregion

            #region  *************** Tarifas aereas ********************

            protected void cboCiuOrigen_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            //string sqlSelectCommandC = "SELECT TOP 20 rtrim(codigo) AS CODIGO, RTRIM(DESCRIPC) AS NOMBRE FROM CIUDAD WHERE CODIGO LIKE '%" + e.Text + "%' OR DESCRIPC LIKE '" + e.Text + "%' ORDER BY NOMBRE";
            string sqlSelectCommandC = "select top 20 RTRIM(CODIGO) AS CODIGO, RTRIM(CODIGO)+'-'+RTRIM(NOMBRE)+'-'+RTRIM(CIUDAD) AS WNOMBRE from AIRPORT  where NOMBRE like '%" + e.Text + "%' OR CIUDAD like '%" + e.Text + "%' ORDER BY NOMBRE";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboCiuOrigen.DataSource = DTLinea;
            cboCiuOrigen.DataTextField = "WNOMBRE";
            cboCiuOrigen.DataValueField = "CODIGO";
            cboCiuOrigen.DataBind();
        }       //Aeropuertos

        protected void cboCiuDestino_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            //string sqlSelectCommandC = "SELECT TOP 20 rtrim(codigo) AS CODIGO, RTRIM(DESCRIPC) AS NOMBRE FROM CIUDAD WHERE CODIGO LIKE '%" + e.Text + "%' OR DESCRIPC LIKE '" + e.Text + "%' ORDER BY NOMBRE";
            string sqlSelectCommandC = "select top 20 RTRIM(CODIGO) AS CODIGO, RTRIM(CODIGO)+'-'+RTRIM(NOMBRE)+'-'+RTRIM(CIUDAD) AS WNOMBRE from AIRPORT  where NOMBRE like '%" + e.Text + "%' OR CIUDAD like '%" + e.Text + "%' ORDER BY NOMBRE";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboCiuDestino.DataSource = DTLinea;
            cboCiuDestino.DataTextField = "WNOMBRE";
            cboCiuDestino.DataValueField = "CODIGO";
            cboCiuDestino.DataBind();
        }       //Aeropuertos

        protected void GrdValorAT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string KeyValor = "";
            string campos = "";
            string value = "";
            DataRow[] Dr;
            try
            {
                //ActualizaGrillaFCL(0);

                if (Session["DtValor_AT"] != null)
                {
                    DtValor_AT = (DataTable)Session["DtValor_AT"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            //int index = Convert.ToInt32(e.CommandArgument);
                            //GridViewRow itemD = GrdValorAT.Rows[index];

                            //KeyValor = GrdValorAT.DataKeys[index].Value.ToString().Trim();
                            //campos = string.Empty, 
                            //value = string.Empty;

                            //DataRow[] Dr = DtValor_AT.Select("NUM_ITEM='" + KeyValor + "'");
                            //if (Dr.Length > 0)
                            //{

                            //    //Dr[0].Delete();         // Solo marca el registro como eliminado
                            //    //Dr[0].AcceptChanges();
                            //    DtValor_AT.Rows.Remove(Dr[0]);
                            //    Session["DtValor_AW"] = DtValor_AT;
                            //    GrdValorAT.DataSource = DtValor_AT;
                            //    GrdValorAT.DataBind();
                            //}

                            break;
                        case "Seleccionar":

                            int indice = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemA = GrdValorAT.Rows[indice];

                            KeyValor = GrdValorAT.DataKeys[indice].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            string ImpExp = cboInbOutAereo.SelectedValue.Trim();
                            string lna = "";
                            Dr = DtValor_AT.Select("NUMERO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {
                                CodOrg.Value = Dr[0]["AER_ORI"].ToString().Trim();
                                CodDest.Value = Dr[0]["AER_DES"].ToString().Trim();
                                Codagt.Value = Dr[0]["AGENTE"].ToString().Trim();
                                Codlna.Value = Dr[0]["AERO"].ToString().Trim();

                                lna = Dr[0]["AERO"].ToString().Trim();
                            }
                            else
                            {
                                CodOrg.Value = cboCiuOrigen.SelectedValue.Trim();
                                CodDest.Value = cboCiuDestino.SelectedValue.Trim();
                                Codagt.Value = "";
                                Codlna.Value = cboAerolinea.SelectedValue.Trim();
                                lna = cboAerolinea.SelectedValue.Trim();
                            }
                            string tam = "";
                            

                            DtValor_AT = (DataTable)Session["DtValor_AT"];

                            DtRecargoALLinAE = GetData("exec sp_busca_TarifaALLIN_AE '1','',''");
                            DataTable DtCargos = new DataTable();
                            DtCargos = GetData("exec sp_busca_TarifaALLIN_AE '" + ImpExp + "','','" + lna + "'");
                            if (DtCargos.Rows.Count > 0)
                            {
                                foreach (DataRow rg in DtCargos.Rows)
                                {
                                    DtRecargoALLinAE.Rows.Add(rg.ItemArray);
                                }
                                GrdAllInAE.DataSource = DtRecargoALLinAE;
                                GrdAllInAE.DataBind();
                                Session["DtRecargoALLinAE"] = DtRecargoALLinAE;
                            }


                            DtAdicionalesAEFIJOS = DtValor_AT.Copy();
                            DtAdicionalesAEFIJOS.Clear();
                            DtAdicionalesAEFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_AE '" + ImpExp + "','" + tam + "','" + lna + "', 1");
                            if (DtAdicionalesAEFIJOS.Rows.Count > 0)
                            {
                                foreach (DataRow dr in DtAdicionalesAEFIJOS.Rows)
                                {
                                    dr["AER_ORI"] = Dr[0]["AER_ORI"].ToString().Trim();
                                    dr["AER_DES"] = Dr[0]["AER_DES"].ToString().Trim();
                                    dr["AGENTE"] = Dr[0]["AGENTE"].ToString().Trim();
                                    dr["AERO"] = Dr[0]["AERO"].ToString().Trim();

                                }

                                grdAdicionalATFIJOS.DataSource = DtAdicionalesAEFIJOS;
                                grdAdicionalATFIJOS.DataBind();

                                if (grdAdicionalATFIJOS.Rows.Count > 0)
                                {
                                    foreach (GridViewRow wrow in grdAdicionalATFIJOS.Rows)
                                    {
                                        System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                        System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                        decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                        if (wvalor == 0)
                                        {
                                            CMINIMA.ReadOnly = true;
                                        }
                                    }
                                }
   
                                Session["DtAdicionalesAEFIJOS"] = DtAdicionalesAEFIJOS;

                                //***** OPCIONALES ***
                                DtAdicionalesAEOPC = DtValor_AT.Copy();
                                DtAdicionalesAEOPC.Clear();
                                DtAdicionalesAEOPC = GetData("EXEC sp_busca_TarifaAdicionales_AE '" + ImpExp + "','" + tam + "','" + lna + "', 0");
                                if (DtAdicionalesAEOPC.Rows.Count > 0)
                                {
                                    foreach (DataRow dr in DtAdicionalesAEOPC.Rows)
                                    {
                                        dr["AER_ORI"] = Dr[0]["AER_ORI"].ToString().Trim();
                                        dr["AER_DES"] = Dr[0]["AER_DES"].ToString().Trim();
                                        dr["AGENTE"] = Dr[0]["AGENTE"].ToString().Trim();
                                        dr["AERO"] = Dr[0]["AERO"].ToString().Trim();

                                    }

                                    grdAdicionOpcAT.DataSource = DtAdicionalesAEOPC;
                                    grdAdicionOpcAT.DataBind();

                                    if (grdAdicionOpcAT.Rows.Count > 0)
                                    {
                                        foreach (GridViewRow wrow in grdAdicionOpcAT.Rows)
                                        {
                                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                            if (wvalor == 0)
                                            {
                                                CMINIMA.ReadOnly = true;
                                            }
                                        }
                                    }
                                }


                                Session["DtAdicionalesAEOPC"] = DtAdicionalesAEOPC;
                                //*****************
                                string script = "function f(){openRadWindowAT(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

                                //GrdValorMT.DataSource = DtValor_MT;
                                //GrdValorMT.DataBind();
                                //ActualizaSeleccionLCL();

                                if (Session["DtSeleccionAE"] != null)
                                {
                                    DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                                    grdSeleccionAT.DataSource = DtSeleccionAE;
                                    grdSeleccionAT.DataBind();
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void cboAerolinea_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "SELECT TOP 20 rtrim(codigo) AS CODIGO, RTRIM(NOMBRE) AS NOMBRE FROM AIRLINE WHERE CODIGO LIKE '%" + e.Text + "%' OR NOMBRE LIKE '" + e.Text + "%' ORDER BY NOMBRE";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboAerolinea.DataSource = DTLinea;
            cboAerolinea.DataTextField = "NOMBRE";
            cboAerolinea.DataValueField = "CODIGO";
            cboAerolinea.DataBind();
        }


        protected void cboInbOutAereo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboInbOutAereo.SelectedValue.Trim() != null && cboInbOutAereo.SelectedValue.Trim() != "")
            {

                string strSQL = "";
                string InOut = cboInbOutAereo.SelectedValue.Trim();

                strSQL = "select * from grupo_mt aa where AEREO=1  and exists(select * from dbo.DET_GRUPO bb where aa.CODIGOGP=bb.CODIGOGP and ";
                strSQL = InOut == "1" ? strSQL + " BB.IB=1 " : strSQL + " BB.OB=1 ";
                strSQL = strSQL + ") order by CODIGOGP";

                DataTable DtExterna = new DataTable();
                DtExterna = GetData(strSQL);
                if (DtExterna.Rows.Count > 0)
                {
                    foreach (DataRow rd in DtExterna.Rows)
                    {
                        ButtonListItem wbox = new ButtonListItem();
                        wbox.Text = rd["CODIGOGP"].ToString().Trim() + " " + rd["NOMBREGP"].ToString().Trim();
                        wbox.Value = rd["CODIGOGP"].ToString().Trim();

                        if (rd["CODIGOGP"].ToString().Trim() == "12" || rd["CODIGOGP"].ToString().Trim() == "13" || rd["CODIGOGP"].ToString().Trim() == "15" || rd["CODIGOGP"].ToString().Trim() == "16" || rd["CODIGOGP"].ToString().Trim() == "22")
                        {
                            wbox.Selected = true;
                        }


                    }
                }
            }
        }

        protected void btnCargosAereos_Click(object sender, EventArgs e)
        {
            DtValor_AT.Clear();
            GrdValorAT.DataSource = null;
            Session["DtValor_AT"] = null;

            if (cboInbOutAereo.SelectedValue != null && cboInbOutAereo.SelectedValue != "") 
            {
                string strSQL = "",  ImpExp = "", lna = "", pod = "", pol = "";

                ImpExp = cboInbOutAereo.SelectedValue.Trim();
                lna = cboAerolinea.SelectedValue.Trim() != "" ? cboAerolinea.SelectedValue.Trim() : "";
                pod = cboCiuDestino.SelectedValue.Trim() != "" ? cboCiuDestino.SelectedValue.Trim() : "";
                pol = cboCiuOrigen.SelectedValue.Trim() != "" ? cboCiuOrigen.SelectedValue.Trim() : "";

                DataTable DtCargos = new DataTable();
                strSQL = "Exec sp_busca_valor_Ae '01','','" + ImpExp + "','" + pol + "','" + pod + "','" + lna + "','" + txtCodgoTarifa.Text.Trim() + "',''";
                DtValor_AT = GetData(strSQL);
                if (DtValor_AT.Rows.Count > 0)
                {
                    Session["DtValor_AT"] = DtValor_AT;
                    //llenarTabla_AEREO(DtValor_AT);
                    Session["DtValor_AT"] = DtValor_AT;
                    GrdValorAT.DataSource = DtValor_AT;
                    GrdValorAT.DataBind();

                    DtULSHandling.Clear();
                    ImpExp = "1";
                    strSQL = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'AE',''";
                    DtULSHandling = GetData(strSQL);


                    DtULSHandling = GetData(strSQL);
                    if (DtULSHandling.Rows.Count > 0)
                    {
                        GrvULSh.DataSource = DtULSHandling;
                        GrvULSh.DataBind();

                        if (GrvULSh.Rows.Count > 0)
                        {
                            foreach (GridViewRow wrow in GrvULSh.Rows)
                            {
                                System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                                System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                                decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                if (wvalor == 0)
                                {
                                    CMINIMA.ReadOnly = true;
                                }

                                if (cNombre.Text.Trim() == "COLLECT FEE")
                                {
                                    wdrop.Items.Add(new ListItem("PORCENTAJE"));
                                }
                                else
                                {
                                    wdrop.Items.Add(new ListItem("EMBARQUE"));
                                }

                            }
                        }
                        Session["DtULSHandling"] = DtULSHandling;
                    }
                }
                else
                {
                    RadNotificationMensajes.Show("No se encontraron tarifas con estos requerimientos");
                }
            }
        }

        protected void grdSeleccionAT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                DataRow[] Dr;

                if (Session["DtSeleccionAE"] != null)
                {
                    DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = grdSeleccionAT.Rows[index];

                            KeyValor = grdSeleccionAT.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtSeleccionAE.Select("NUMERO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                DtSeleccionAE.AcceptChanges();

                                Session["DtSeleccionAE"] = DtSeleccionAE;
                                grdSeleccionAT.DataSource = DtSeleccionAE;
                                grdSeleccionAT.DataBind();
                            }

                            break;

                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void btnVPreviaAT_Click(object sender, EventArgs e)
        {
            if (Session["DtSeleccionAE"] != null)
            {
                DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                if (DtSeleccionAE.Rows.Count > 0)
                {
                    DataRow[] rAt = DtSeleccionAE.Select("CODIGOGP='01' AND CARGO_FIJO=2", "");
                    if (rAt.Length > 0)
                    {
                        decimal cminima = Convert.ToDecimal(rAt[0]["CMINIMA"]);
                        decimal CKG45 = Convert.ToDecimal(rAt[0]["CKG45"]);
                        decimal CKG100 = Convert.ToDecimal(rAt[0]["CKG45"]);
                        decimal CKG300 = Convert.ToDecimal(rAt[0]["CKG45"]);
                        decimal CKG500 = Convert.ToDecimal(rAt[0]["CKG45"]);
                        decimal CKG1000 = Convert.ToDecimal(rAt[0]["CKG45"]);

                        if (cminima == 0 && CKG45 == 0 && CKG100 == 0 && CKG300 == 0 && CKG500 == 0 && CKG1000 == 0)
                        {
                            RadNotificationMensajes.Show("Los valores aereos de Margen deben estar diligenciados");
                        }
                        else
                        {
                            XXModal.Value = "AE";
                            ImprimeCotizacion("00", "AE");
                            RadMultiPage1.SelectedIndex = 8;
                            RadTabStrip1.Tabs[8].Selected = true;
                            RadTabStrip1.Tabs[8].Enabled = true;
                        }
                    }
                    else
                    {
                        XXModal.Value = "AE";
                        ImprimeCotizacion("00", "AE");
                        RadMultiPage1.SelectedIndex = 8;
                        RadTabStrip1.Tabs[8].Selected = true;
                        RadTabStrip1.Tabs[8].Enabled = true;
                    }
                }
            }

        }

        protected void chkAllAT_CheckedChanged(object sender, EventArgs e)
        {

        }

        protected void txtMargenAllinAT_TextChanged(object sender, EventArgs e)
        {

        }

        //protected void SelAE_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (Session["DtSeleccionAE"] != null)
        //    {
        //        DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
        //    }
        //    System.Web.UI.WebControls.CheckBox Chkm = (System.Web.UI.WebControls.CheckBox)sender;

        //    GridView grid = ((GridView)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer.NamingContainer);
        //    GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer);

        //    System.Web.UI.WebControls.TextBox wnum = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
        //    //string Nitem = Convert.ToString(GrdValorMT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
        //    if (Chkm.Checked == false)
        //    {
        //        if (DtSeleccionAE.Rows.Count > 0)
        //        {
        //            DataRow[] rg = DtSeleccionAE.Select("NUMERO_CT='" + wnum.Text + "'", "");
        //            if (rg.Length > 0)
        //            {
        //                DtSeleccionAE.Rows.Remove(rg[0]);
        //                Session["DtSeleccionAE"] = DtSeleccionAE;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        ActualizaGrillaAE(1, row);
        //    }
            
        //    //if (Session["DtSeleccionAE"] != null)         // No mostrar la grilla porque el boton vista previa lo lleva al reporte
        //    //{
        //    //    DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
        //    //    grdSeleccionAT.DataSource = DtSeleccionAE;
        //    //    grdSeleccionAT.DataBind();
        //    //    pnlSeleccionAT.Visible = true;
        //    //}
        //}

        #endregion

        #region  //  Tarifas Aereas
        protected void ActualizaGrillaAE(int proceso, GridViewRow row)   // 0 = remove items no checked,  1 no borra los items   
        {
            GridView grid = ((GridView)((System.Web.UI.WebControls.GridViewRow)row).NamingContainer);
            DtValor_AT = (DataTable)Session["DtValor_AT"];
            string Nitem = "";

            if (Session["DtSeleccionAE"] != null)
            {
                DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
            }

            if (DtValor_AT.Rows.Count > 0)
            {
                if (DtSeleccionAE.Rows.Count == 0)
                {
                    DtSeleccionAE = DtValor_AT.Copy();
                    DtSeleccionAE.Clear();
                }
                decimal wvalor45 = 0;
                decimal wvalor100 = 0;
                decimal wvalor300 = 0;
                decimal wvalor500 = 0;
                decimal wvalor1000 = 0;
                decimal wvalorMinima= 0;

                Nitem = Convert.ToString(GrdValorAT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAE");

                DataRow[] rg = DtValor_AT.Select("NUMERO_CT='" + Nitem + "'", "");

                if (wchkSel.Checked == true)
                {
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                    System.Web.UI.WebControls.TextBox nombre = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNOMBRE");
                    System.Web.UI.WebControls.TextBox agente = (System.Web.UI.WebControls.TextBox)row.FindControl("txtAGENTE");
                    if ((System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG45") != null)
                    {
                        System.Web.UI.WebControls.TextBox valor45 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG45");
                        System.Web.UI.WebControls.TextBox valor100 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG100");
                        System.Web.UI.WebControls.TextBox valor500 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG500");
                        System.Web.UI.WebControls.TextBox valor300 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG300");
                        System.Web.UI.WebControls.TextBox valor1000 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG1000");
                        System.Web.UI.WebControls.TextBox valorMinima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCMINIMA");

                        wvalor45 = Convert.ToDecimal(valor45.Text);
                        wvalor100 = Convert.ToDecimal(valor100.Text);
                        wvalor300 = Convert.ToDecimal(valor300.Text);
                        wvalor500 = Convert.ToDecimal(valor500.Text);
                        wvalor1000 = Convert.ToDecimal(valor1000.Text);
                        wvalorMinima = Convert.ToDecimal(valorMinima.Text);
                    }
                    
                    System.Web.UI.WebControls.TextBox moneda = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMONEDA");
                    System.Web.UI.WebControls.TextBox cobro = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCOBRO");
                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                    //System.Web.UI.WebControls.TextBox margUt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG1000"); 
                    System.Web.UI.WebControls.TextBox diastra = (System.Web.UI.WebControls.TextBox)row.FindControl("txtDIASTRA");
                    System.Web.UI.WebControls.TextBox linea = (System.Web.UI.WebControls.TextBox)row.FindControl("txtAERO");
                    System.Web.UI.WebControls.TextBox fechav = (System.Web.UI.WebControls.TextBox)row.FindControl("txtFECHAV");

                    DataRow[] Wrd = DtSeleccionAE.Select("NUMERO_CT='" + Nitem + "'", "");
                    if (Wrd.Length == 0)
                    {
                        DataRow RSel = DtSeleccionAE.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                        RSel["AER_ORI"] = rg[0]["AER_ORI"].ToString().Trim();
                        RSel["AER_DES"] = rg[0]["AER_DES"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["AERO"] = rg[0]["AERO"].ToString().Trim();
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                        RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                        RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                        RSel["MARGEN_SUGERIDO"] = 0;
                        RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                        RSel["COMENTARIO"] = observa.Text.Trim();
                        RSel["COMODITY"] = "";
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["FRECU"] = 0;
                        RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                        RSel["CONTRATO"] = "";
                        RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                        RSel["IB"] = rg[0]["IB"].ToString().Trim();
                        RSel["NUM_ITEM"] = 1;
                        RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["KG45"] = Convert.ToDecimal(rg[0]["KG45"]);
                        RSel["KG100"] = Convert.ToDecimal(rg[0]["KG100"]);
                        RSel["KG500"] = Convert.ToDecimal(rg[0]["KG500"]);
                        RSel["KG1000"] = Convert.ToDecimal(rg[0]["KG1000"]);
                        RSel["KG300"] = Convert.ToDecimal(rg[0]["KG300"]);
                        RSel["CKG45"] = wvalor45;
                        RSel["CKG100"] = wvalor100;
                        RSel["CKG300"] = wvalor300;
                        RSel["CKG500"] = wvalor500;
                        RSel["CKG1000"] = wvalor1000;
                        RSel["CMINIMA"] = wvalorMinima;
                        RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]);
                        RSel["COSTO_VR"] = 0;
                        RSel["COSTO_PC"] = 0;
                        RSel["VENTA_VR"] = 0;
                        RSel["VENTA_PC"] = 0;
                        RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                        DtSeleccionAE.Rows.Add(RSel);
                        Session["DtSeleccionAE"] = DtSeleccionAE;
                    }

                }
                else
                {
                    DataRow[] Wrd = DtSeleccionAE.Select("NUMERO_CT='" + Nitem + "'", "");
                    if (Wrd.Length > 0)
                    {
                        DtSeleccionAE.Rows.Remove(Wrd[0]);
                        Session["DtSeleccionAE"] = DtSeleccionAE;
                    }
                }

            }

            Session["DtValor_AT"] = DtValor_AT;
            GrdValorAT.DataSource = DtValor_AT;
            GrdValorAT.DataBind();

            ActualizaSeleccionAE();

        }

        protected void ActualizaSeleccionAE()
        {
            if (DtSeleccionAE.Rows.Count > 0)
            {
                foreach (GridViewRow row in GrdValorAT.Rows)
                {
                    string Nitem = Convert.ToString(GrdValorAT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAE");
                    DataRow[] rs = DtSeleccionAE.Select("NUMERO_CT='" + Nitem + "'", "");
                    if (rs.Length > 0)
                    {
                        wchkSel.Checked = true;
                    }
                }
            }
        }

        protected void ActualizaGrilla_AdicionalesAE(int proceso)   // 0 = remove items no checked,  1 no borra los items   
        {
            if (Session["DtSeleccionAE"] != null)
            {
                DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
            }
            if (Session["DtValor_AT"] != null)
            {
                DtValor_AT = (DataTable)Session["DtValor_AT"];
            }
            DtAdicionalesAEOPC = (DataTable)Session["DtAdicionalesAEOPC"];

            if (DtAdicionalesAEOPC.Rows.Count > 0)
            {

                foreach (GridViewRow row in grdAdicionOpcAT.Rows)
                {
                    //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");

                    DataRow[] rg = DtAdicionalesAEOPC.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");

                    DataRow[] wrg = DtSeleccionAE.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                    if (wrg.Length > 0)
                    {
                        wrg[0].Delete();
                        DtSeleccionAE.AcceptChanges();
                    }

                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelOPAE");
                    //if (wchkSel.Checked == true)
                    //{
                        System.Web.UI.WebControls.TextBox nombre = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNOMBRE");
                        System.Web.UI.WebControls.TextBox valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                        System.Web.UI.WebControls.TextBox moneda = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMONEDA");
                        System.Web.UI.WebControls.TextBox cobro = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCOBRO");
                        System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                        System.Web.UI.WebControls.TextBox margUt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTATopc");
                        System.Web.UI.WebControls.TextBox linea = (System.Web.UI.WebControls.TextBox)row.FindControl("txtLINEA");
                        System.Web.UI.WebControls.TextBox fechav = (System.Web.UI.WebControls.TextBox)row.FindControl("txtFECHAV");
                        System.Web.UI.WebControls.TextBox valMrgMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");

                        decimal wmargUt = Convert.ToDecimal(margUt.Text);
                        decimal wvalmrgMIn = Convert.ToDecimal(valMrgMin.Text);

                        //decimal valcop = Convert.ToDecimal(valor.Text);
                        string comenta = observa.Text;

                        if (rg.Length > 0)
                        {
                            decimal wvalor = Convert.ToDecimal(rg[0]["VENTA_VR"]);
                            decimal valcop = Convert.ToDecimal(rg[0]["MINIMA"]);
                            //decimal wmargen = Convert.ToDecimal(rg[0]["MARGEN_UT"]);
                            string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                            if (wcomenta != comenta)
                            {
                                rg[0]["OBSERVA"] = comenta;
                            }

                            DataRow RSel = DtSeleccionAE.NewRow();
                            RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                            RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                            RSel["AER_ORI"] = rg[0]["AER_ORI"].ToString().Trim();
                            RSel["AER_DES"] = rg[0]["AER_DES"].ToString().Trim();
                            RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                            RSel["AERO"] = rg[0]["AERO"].ToString().Trim();
                            RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                            RSel["CONTRATO"] = "";
                            RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["VENTA_VR"]) + wmargUt;
                            RSel["MARGEN_SUGERIDO"] = wmargUt;
                            RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"]);
                            RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                            RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                            RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                            RSel["COMENTARIO"] = observa.Text.Trim();     // Notas del cliente
                            RSel["COMODITY"] = "";
                            RSel["FRECU"] = 0;
                            RSel["DIASTRA"] = 0;
                            RSel["CONTRATO"] = "";
                            RSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                            RSel["IB"] = rg[0]["IB"].ToString().Trim();
                            RSel["NUM_ITEM"] = 1;
                            RSel["CODIGO_CT"] = rg[0]["CODIGO_CT"].ToString().Trim();
                            RSel["KG45"] = Convert.ToDecimal(rg[0]["KG45"]);
                            RSel["KG100"] = Convert.ToDecimal(rg[0]["KG100"]);
                            RSel["KG500"] = Convert.ToDecimal(rg[0]["KG500"]);
                            RSel["KG1000"] = Convert.ToDecimal(rg[0]["KG1000"]);
                            RSel["KG300"] = Convert.ToDecimal(rg[0]["KG300"]);
                            RSel["CKG45"] = Convert.ToDecimal(rg[0]["CKG45"]);
                            RSel["CKG100"] = Convert.ToDecimal(rg[0]["CKG100"]);
                            RSel["CKG300"] = Convert.ToDecimal(rg[0]["CKG300"]);
                            RSel["CKG500"] = Convert.ToDecimal(rg[0]["CKG500"]);
                            RSel["CKG1000"] = Convert.ToDecimal(rg[0]["CKG1000"]);
                            RSel["CMINIMA"] = wvalmrgMIn;
                            RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wvalmrgMIn;
                            RSel["COSTO_VR"] = Convert.ToDecimal(rg[0]["COSTO_VR"]);
                            RSel["COSTO_PC"] = Convert.ToDecimal(rg[0]["COSTO_PC"]);
                            RSel["VENTA_VR"] = Convert.ToDecimal(rg[0]["VENTA_VR"]);
                            RSel["VENTA_PC"] = Convert.ToDecimal(rg[0]["VENTA_PC"]);
                            RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                            RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                            DtSeleccionAE.Rows.Add(RSel);
                            Session["DtSeleccionAE"] = DtSeleccionAE;

                        }
                    //}
                    //else
                    //{
                    //    if (rg.Length > 0)
                    //    {
                    //        if (proceso == 0)
                    //        {
                    //            DtValor_AT.Rows.Remove(rg[0]);
                    //            Session["DtValor_AT"] = DtValor_AT;
                    //        }
                    //    }
                    //}
                }
            }

            Session["DtAdicionalesAEOPC"] = DtAdicionalesAEOPC;
            grdSeleccionAT.DataSource = DtSeleccionAE;
            grdSeleccionAT.DataBind();

        }

        protected void txtMARGEN_UTATopc_TextChanged(object sender, EventArgs e)
        {

        }

        protected void btnSalirAT_Click(object sender, EventArgs e)
        {
            int inbound = Convert.ToInt32(cboInbOutAereo.SelectedValue);
            if (Session["DtAdicionalesAEFIJOS"] != null)
            {
                DtAdicionalesAEFIJOS = (DataTable)Session["DtAdicionalesAEFIJOS"];
            }
            if (Session["DtAdicionalesAEOPC"] != null)
            {
                DtAdicionalesAEOPC = (DataTable)Session["DtAdicionalesAEOPC"];
            }
            if (Session["DtRecargoALLinAE"] != null)
            {
                DtRecargoALLinAE = (DataTable)Session["DtRecargoALLinAE"];
            }
            
            if (Session["DtSeleccionAE"] != null)
            {
                DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
            }
            else
            {
                if (DtSeleccionAE.Rows.Count == 0)
                {
                    DtValor_AT = (DataTable)Session["DtValor_AT"];
                    DtSeleccionAE = DtValor_AT.Copy();
                    DtSeleccionAE.Clear();
                }
            }

            if (chkAllAE.Checked)
            {
                foreach (GridViewRow row in GrdAllInAE.Rows)
                {

                    //string Nitem = Convert.ToString(grdAdicionalFCLFIJOS.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                    System.Web.UI.WebControls.TextBox valMrg = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTAE");
                    System.Web.UI.WebControls.TextBox valMrgMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");
                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");

                    decimal wvalmrg = Convert.ToDecimal(valMrg.Text);
                    decimal wvalmrgMIn = Convert.ToDecimal(valMrgMin.Text);

                    DataRow[] rg = DtRecargoALLinAE.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                    DataRow[] wrg = DtSeleccionAE.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                    if (wrg.Length > 0)
                    {
                        wrg[0].Delete();
                        DtSeleccionAE.AcceptChanges();
                    }

                    if (rg.Length > 0)
                    {
                        DataRow RSel = DtSeleccionAE.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                        RSel["AER_ORI"] = rg[0]["AER_ORI"].ToString().Trim();
                        RSel["AER_DES"] = rg[0]["AER_DES"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["AERO"] = rg[0]["AERO"].ToString().Trim();
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["CONTRATO"] = "";
                        RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["VENTA_VR"]) + wvalmrg;
                        RSel["MARGEN_SUGERIDO"] = wvalmrg;
                        RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"]);
                        RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                        RSel["COMENTARIO"] = observa.Text.Trim();     // Notas del cliente
                        RSel["COMODITY"] = "";
                        RSel["FRECU"] = 0;
                        RSel["DIASTRA"] = 0;
                        RSel["CONTRATO"] = "";
                        RSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                        RSel["IB"] = rg[0]["IB"].ToString().Trim();
                        RSel["NUM_ITEM"] = 1;
                        RSel["CODIGO_CT"] = rg[0]["CODIGO_CT"].ToString().Trim();
                        RSel["KG45"] = 0;
                        RSel["KG100"] = 0;
                        RSel["KG500"] = 0;
                        RSel["KG1000"] = 0;
                        RSel["KG300"] = 0;
                        RSel["CKG45"] = 0;
                        RSel["CKG100"] = 0;
                        RSel["CKG300"] = 0;
                        RSel["CKG500"] = 0;
                        RSel["CKG1000"] = 0;
                        RSel["CMINIMA"] = wvalmrgMIn;
                        RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wvalmrgMIn;
                        RSel["COSTO_VR"] = 0;
                        RSel["VENTA_VR"] = Convert.ToDecimal(rg[0]["VENTA_VR"]);
                        RSel["VENTA_PC"] = 0;
                        RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                        DtSeleccionAE.Rows.Add(RSel);
                        Session["DtSeleccionAE"] = DtSeleccionAE;

                    }
                }
            }
            else
            {
                foreach (GridViewRow row in grdAdicionalATFIJOS.Rows)
                {

                    //string Nitem = Convert.ToString(grdAdicionalFCLFIJOS.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                    System.Web.UI.WebControls.TextBox valMrg = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTAE");
                    System.Web.UI.WebControls.TextBox valMrgMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");
                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");

                    decimal wvalmrg = Convert.ToDecimal(valMrg.Text);
                    decimal wvalmrgMIn = Convert.ToDecimal(valMrgMin.Text);

                    DataRow[] rg = DtAdicionalesAEFIJOS.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                    DataRow[] wrg = DtSeleccionAE.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                    if (wrg.Length > 0)
                    {
                        wrg[0].Delete();
                        DtSeleccionAE.AcceptChanges();
                    }

                    if (rg.Length > 0)
                    {
                        DataRow RSel = DtSeleccionAE.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                        RSel["AER_ORI"] = rg[0]["AER_ORI"].ToString().Trim();
                        RSel["AER_DES"] = rg[0]["AER_DES"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["AERO"] = rg[0]["AERO"].ToString().Trim();
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["CONTRATO"] = "";
                        RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["VENTA_VR"]) + wvalmrg;
                        RSel["MARGEN_SUGERIDO"] = wvalmrg;
                        RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"]);
                        RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                        RSel["COMENTARIO"] = observa.Text.Trim();     // Notas del cliente
                        RSel["COMODITY"] = "";
                        RSel["FRECU"] = 0;
                        RSel["DIASTRA"] = 0;
                        RSel["CONTRATO"] = "";
                        RSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                        RSel["IB"] = rg[0]["IB"].ToString().Trim();
                        RSel["NUM_ITEM"] = 1;
                        RSel["CODIGO_CT"] = rg[0]["CODIGO_CT"].ToString().Trim();
                        RSel["KG45"] = Convert.ToDecimal(rg[0]["KG45"]);
                        RSel["KG100"] = Convert.ToDecimal(rg[0]["KG100"]);
                        RSel["KG500"] = Convert.ToDecimal(rg[0]["KG500"]);
                        RSel["KG1000"] = Convert.ToDecimal(rg[0]["KG1000"]);
                        RSel["KG300"] = Convert.ToDecimal(rg[0]["KG300"]);
                        RSel["CKG45"] = Convert.ToDecimal(rg[0]["CKG45"]);
                        RSel["CKG100"] = Convert.ToDecimal(rg[0]["CKG100"]);
                        RSel["CKG300"] = Convert.ToDecimal(rg[0]["CKG300"]);
                        RSel["CKG500"] = Convert.ToDecimal(rg[0]["CKG500"]);
                        RSel["CKG1000"] = Convert.ToDecimal(rg[0]["CKG1000"]);
                        RSel["CMINIMA"] = wvalmrgMIn;
                        RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wvalmrgMIn;
                        RSel["COSTO_VR"] = Convert.ToDecimal(rg[0]["COSTO_VR"]);
                        RSel["COSTO_PC"] = Convert.ToDecimal(rg[0]["COSTO_PC"]);
                        RSel["VENTA_VR"] = Convert.ToDecimal(rg[0]["VENTA_VR"]);
                        RSel["VENTA_PC"] = Convert.ToDecimal(rg[0]["VENTA_PC"]);
                        RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                        DtSeleccionAE.Rows.Add(RSel);
                        Session["DtSeleccionAE"] = DtSeleccionAE;

                    }
                }
            }

            ActualizaGrilla_AdicionalesAE(1);
            if (Session["DtSeleccionAE"] != null)
            {
                DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                grdSeleccionAT.DataSource = DtSeleccionAE;
                grdSeleccionAT.DataBind();
            }

            CodOrg.Value = ""; CodDest.Value = ""; Codagt.Value = ""; Codlna.Value = ""; Codcnt.Value = "";

            string scrptbatch = @"function closeRadWindowLCL() {
                    var radwindowLCL = $find('<%=RadAdicionLCL.ClientID %>');
                    radwindowLCL.close();
                    }";

            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "closeRadWindowLCL()", scrptbatch, true);
        }


        void BindGridDetalles_AE(string idPago, GridView tarifas)
        {
            if (Session["DtSeleccionAE"] != null)
            {
                DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
            }
            if (Session["DtValor_AT"] != null)
            {
                DtValor_AT = (DataTable)Session["DtValor_AT"];
            }
            DataRow[] rg = DtValor_AT.Select("NUMERO_CT='" + idPago + "'");
            DataTable DetTarifa = new DataTable();
            DetTarifa = DtValor_AT.Copy();
            DetTarifa.Clear();
            if (rg.Length > 0)
            {
                DataRow RSel = DetTarifa.NewRow();
                RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                RSel["AER_ORI"] = rg[0]["AER_ORI"].ToString().Trim();
                RSel["AER_DES"] = rg[0]["AER_DES"].ToString().Trim();
                RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                RSel["AERO"] = rg[0]["AERO"].ToString().Trim();
                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                RSel["MARGEN_SUGERIDO"] = 0;
                RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                RSel["COMODITY"] = "";
                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                RSel["FRECU"] = 0;
                RSel["DIASTRA"] = 0;
                RSel["CONTRATO"] = "";
                RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                RSel["IB"] = rg[0]["IB"].ToString().Trim();
                RSel["NUM_ITEM"] = 1;
                RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                RSel["KG45"] = Convert.ToDecimal(rg[0]["KG45"]);
                RSel["KG100"] = Convert.ToDecimal(rg[0]["KG100"]);
                RSel["KG500"] = Convert.ToDecimal(rg[0]["KG500"]);
                RSel["KG1000"] = Convert.ToDecimal(rg[0]["KG1000"]);
                RSel["KG300"] = Convert.ToDecimal(rg[0]["KG300"]);
                RSel["CKG45"] = 0;
                RSel["CKG100"] = 0;
                RSel["CKG300"] = 0;
                RSel["CKG500"] = 0;
                RSel["CKG1000"] = 0;
                RSel["CMINIMA"] = 0;
                RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]); 
                RSel["COSTO_VR"] = 0;
                RSel["COSTO_PC"] = 0;
                RSel["VENTA_VR"] = 0;
                RSel["VENTA_PC"] = 0;
                RSel["COBRO_POR"] = 0;

                DetTarifa.Rows.Add(RSel);
                tarifas.DataSource = DetTarifa;
                tarifas.DataBind();
            }
        }

        protected void GrdValorAT_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string idPago = Convert.ToString(GrdValorAT.DataKeys[e.Row.RowIndex].Values["NUMERO_CT"]);
                codigoAE.Value = idPago;
                var grdDetalles = (GridView)e.Row.FindControl("GridViewDetalles");
                BindGridDetalles_AE(idPago, grdDetalles);
                if (grdDetalles.Rows.Count > 0)
                {
                    foreach (GridViewRow wrow in grdDetalles.Rows)
                    {
                        System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                        System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtCMINIMA");
                        decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                        if (wvalor == 0)
                        {
                            CMINIMA.ReadOnly = true;
                        }
                    }
                }
            }
        }
       
        //protected void GridViewDetalles_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        // Encuentra el TextBox en la fila actual
        //        TextBox txtMINIMA = (TextBox)e.Row.FindControl("txtMINIMA");
        //        TextBox txtcodigo = (TextBox)e.Row.FindControl("txtCODIGOCT");
        //        TextBox KG45 = (TextBox)e.Row.FindControl("txtKG45");
        //        TextBox KG100 = (TextBox)e.Row.FindControl("txtKG100");
        //        TextBox KG500 = (TextBox)e.Row.FindControl("txtKG500");
        //        TextBox KG1000 = (TextBox)e.Row.FindControl("txtKG1000");
        //        TextBox KG300 = (TextBox)e.Row.FindControl("txtKG300");
        //        TextBox CKG45 = (TextBox)e.Row.FindControl("txtCKG45");
        //        TextBox CKG100 = (TextBox)e.Row.FindControl("txtCKG100");
        //        TextBox CKG300 = (TextBox)e.Row.FindControl("txtCKG300");
        //        TextBox CKG500 = (TextBox)e.Row.FindControl("txtCKG500");
        //        TextBox CKG1000 = (TextBox)e.Row.FindControl("txtCKG1000");
        //        TextBox CMINIMA = (TextBox)e.Row.FindControl("txtCMINIMA");

        //        // Genera un ID dinámico (puedes ajustar la lógica según tus necesidades)
        //        string idDinamico = "txtMINIMA_" + codigoAE.Value;
        //        txtMINIMA.ID = idDinamico;
        //        txtcodigo.ID = "txtCODIGOCT_" + codigoAE.Value;
        //        KG45.ID = "txtKG45_" + codigoAE.Value;
        //        KG100.ID = "txtKG100_" + codigoAE.Value;
        //        KG500.ID = "txtKG500_" + codigoAE.Value;
        //        KG1000.ID = "txtKG1000_" + codigoAE.Value;
        //        KG300.ID = "txtKG300_" + codigoAE.Value;
        //        CKG45.ID = "txtCKG45_" + codigoAE.Value;
        //        CKG100.ID = "txtCKG100_" + codigoAE.Value;
        //        CKG300.ID = "txtCKG300_" + codigoAE.Value;
        //        CKG500.ID = "txtCKG500_" + codigoAE.Value;
        //        CKG1000.ID = "txtCKG1000_" + codigoAE.Value;
        //        CMINIMA.ID = "txtCMINIMA_" + codigoAE.Value;

        //    }
        //}

        protected void txtCMARGEN_TextChanged(object sender, EventArgs e)       // Valida Valor del Margen en Aereo
        {   
            
            if (Session["DtSeleccionAE"] != null)
            {
                DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
            }
            if (Session["DtValor_AT"] != null)
            {
                DtValor_AT = (DataTable)Session["DtValor_AT"];

                TextBox wcontrol = (TextBox)sender;
                GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)wcontrol).NamingContainer);
                decimal Valmargen = Convert.ToDecimal(wcontrol.Text);
                string Nitem = Convert.ToString(GrdValorAT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCODIGOCT");
                System.Web.UI.WebControls.TextBox Wvalormin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                System.Web.UI.WebControls.TextBox valormin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCMINIMA");

                System.Web.UI.WebControls.TextBox kg45 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtKG45");
                System.Web.UI.WebControls.TextBox kg100 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtKG100");
                System.Web.UI.WebControls.TextBox kg500 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtKG500");
                System.Web.UI.WebControls.TextBox kg300 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtKG300");
                System.Web.UI.WebControls.TextBox kg1000 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtKG1000");

                System.Web.UI.WebControls.TextBox valor45 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG45");
                System.Web.UI.WebControls.TextBox valor100 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG100");
                System.Web.UI.WebControls.TextBox valor500 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG500");
                System.Web.UI.WebControls.TextBox valor300 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG300");
                System.Web.UI.WebControls.TextBox valor1000 = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCKG1000");

                decimal Yvalormin = Convert.ToDecimal(Wvalormin.Text);
                decimal Xvalormin = Convert.ToDecimal(valormin.Text);
                decimal Xvalor45 = Convert.ToDecimal(valor45.Text);
                decimal Xvalor100 = Convert.ToDecimal(valor100.Text);
                decimal Xvalor500 = Convert.ToDecimal(valor500.Text);
                decimal Xvalor300 = Convert.ToDecimal(valor300.Text);
                decimal Xvalor1000 = Convert.ToDecimal(valor1000.Text);

                decimal Xkg45 = Convert.ToDecimal(kg45.Text);
                decimal Xkg100 = Convert.ToDecimal(kg100.Text);
                decimal Xkg500 = Convert.ToDecimal(kg500.Text);
                decimal Xkg300 = Convert.ToDecimal(kg300.Text);
                decimal Xkg1000 = Convert.ToDecimal(kg1000.Text);


                //if ((Yvalormin>0 && Xvalormin == 0) || Xkg45 > 0 && Xvalor45 == 0 || Xkg100 > 0 && Xvalor100 == 0 || Xkg500 > 0 && Xvalor500 == 0 || Xkg300 > 0 && Xvalor300 == 0 || Xkg1000 > 0 && Xvalor1000 == 0)
                //{
                //    RadNotificationMensajes.Show("Debe diligenciar todos los margenes uqe tengan un valor asociado, VERIFIQUE !!");
                //}
                //else
                //{
                    DataRow[] rg = DtValor_AT.Select("NUMERO_CT='" + numct.Text + "'", "");
                    if (rg.Length > 0)
                    {
                        if (DtSeleccionAE.Rows.Count > 0)
                        {
                            DataRow[] Wrd = DtSeleccionAE.Select("NUMERO_CT='" + numct.Text + "'", "");
                            if (Wrd.Length == 0)
                            {
                                DataRow RSel = DtSeleccionAE.NewRow();
                                RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();   
                                RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                RSel["AER_ORI"] = rg[0]["AER_ORI"].ToString().Trim();
                                RSel["AER_DES"] = rg[0]["AER_DES"].ToString().Trim();
                                RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                RSel["AERO"] = rg[0]["AERO"].ToString().Trim();
                                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                                RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                                RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                                RSel["MARGEN_SUGERIDO"] = 0;
                                RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                                RSel["COMODITY"] = "";
                                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                RSel["FRECU"] = 0;
                                RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                                RSel["CONTRATO"] = "";
                                RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                RSel["IB"] = rg[0]["IB"].ToString().Trim();
                                RSel["NUM_ITEM"] = 1;
                                RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                                RSel["KG45"] = Convert.ToDecimal(rg[0]["KG45"]);
                                RSel["KG100"] = Convert.ToDecimal(rg[0]["KG100"]);
                                RSel["KG500"] = Convert.ToDecimal(rg[0]["KG500"]);
                                RSel["KG1000"] = Convert.ToDecimal(rg[0]["KG1000"]);
                                RSel["KG300"] = Convert.ToDecimal(rg[0]["KG300"]);
                                RSel["CKG45"] = 0;
                                RSel["CKG100"] = 0;
                                RSel["CKG300"] = 0;
                                RSel["CKG500"] = 0;
                                RSel["CKG1000"] = 0;
                                RSel["CMINIMA"] = 0;
                                RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();

                                RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + Xvalormin;
                                RSel["CMINIMA"] = Xvalormin;

                                RSel["KG45"] = Convert.ToDecimal(rg[0]["KG45"]) + Xvalor45;
                                RSel["CKG45"] = Xvalor45;

                                RSel["KG100"] = Convert.ToDecimal(rg[0]["KG100"]) + Xvalor100;
                                RSel["CKG100"] = Xvalor100;

                                RSel["KG300"] = Convert.ToDecimal(rg[0]["KG300"]) + Xvalor300;
                                RSel["CKG300"] = Xvalor300;

                                RSel["KG500"] = Convert.ToDecimal(rg[0]["KG500"]) + Xvalor500;
                                RSel["CKG500"] = Xvalor500;

                                RSel["KG1000"] = Convert.ToDecimal(rg[0]["KG1000"]) + Xvalor1000;
                                RSel["CKG1000"] = Xvalor1000;

                                RSel["COSTO_VR"] = 0;
                                RSel["COSTO_PC"] = 0;
                                RSel["VENTA_VR"] = 0;
                                RSel["VENTA_PC"] = 0;


                                DtSeleccionAE.Rows.Add(RSel);
                                Session["DtSeleccionAE"] = DtSeleccionAE;
                            }
                            else
                            {
                                Wrd[0]["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + Xvalormin;
                                Wrd[0]["CMINIMA"] = Xvalormin;

                                Wrd[0]["KG45"] = Convert.ToDecimal(rg[0]["KG45"]) + Xvalor45;
                                Wrd[0]["CKG45"] = Xvalor45;

                                Wrd[0]["KG100"] = Convert.ToDecimal(rg[0]["KG100"]) + Xvalor100;
                                Wrd[0]["CKG100"] = Xvalor100;

                                Wrd[0]["KG300"] = Convert.ToDecimal(rg[0]["KG300"]) + Xvalor300;
                                Wrd[0]["CKG300"] = Xvalor300;

                                Wrd[0]["KG500"] = Convert.ToDecimal(rg[0]["KG500"]) + Xvalor500;
                                Wrd[0]["CKG500"] = Xvalor500;

                                Wrd[0]["KG1000"] = Convert.ToDecimal(rg[0]["KG1000"]) + Xvalor1000;
                                Wrd[0]["CKG1000"] = Xvalor1000;


                                Session["DtSeleccionAE"] = DtSeleccionAE;
                            }
                        }
                        else
                        {
                            DtSeleccionAE = DtValor_AT.Copy();
                            DtSeleccionAE.Clear();
                            DataRow RSel = DtSeleccionAE.NewRow();
                            RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                            RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                            RSel["AER_ORI"] = rg[0]["AER_ORI"].ToString().Trim();
                            RSel["AER_DES"] = rg[0]["AER_DES"].ToString().Trim();
                            RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                            RSel["AERO"] = rg[0]["AERO"].ToString().Trim();
                            RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                            RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                            RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                            RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                            RSel["MARGEN_SUGERIDO"] = 0;
                            RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                            RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                            RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                            RSel["COMODITY"] = "";
                            RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                            RSel["FRECU"] = 0;
                            RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                            RSel["CONTRATO"] = "";
                            RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                            RSel["IB"] = rg[0]["IB"].ToString().Trim();
                            RSel["NUM_ITEM"] = 1;
                            RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                            RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                            RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]);
                            RSel["KG45"] = Convert.ToDecimal(rg[0]["KG45"]);
                            RSel["KG100"] = Convert.ToDecimal(rg[0]["KG100"]);
                            RSel["KG500"] = Convert.ToDecimal(rg[0]["KG500"]);
                            RSel["KG1000"] = Convert.ToDecimal(rg[0]["KG1000"]);
                            RSel["KG300"] = Convert.ToDecimal(rg[0]["KG300"]);
                            RSel["CKG45"] = 0;
                            RSel["CKG100"] = 0;
                            RSel["CKG300"] = 0;
                            RSel["CKG500"] = 0;
                            RSel["CKG1000"] = 0;
                            RSel["CMINIMA"] = 0;
                            RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();

                            RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + Xvalormin;
                            RSel["CMINIMA"] = Xvalormin;

                            RSel["KG45"] = Convert.ToDecimal(rg[0]["KG45"]) + Xvalor45;
                            RSel["CKG45"] = Xvalor45;

                            RSel["KG100"] = Convert.ToDecimal(rg[0]["KG100"]) + Xvalor100;
                            RSel["CKG100"] = Xvalor100;

                            RSel["KG300"] = Convert.ToDecimal(rg[0]["KG300"]) + Xvalor300;
                            RSel["CKG300"] = Xvalor300;

                            RSel["KG500"] = Convert.ToDecimal(rg[0]["KG500"]) + Xvalor500;
                            RSel["CKG500"] = Xvalor500;

                            RSel["KG1000"] = Convert.ToDecimal(rg[0]["KG1000"]) + Xvalor1000;
                            RSel["CKG1000"] = Xvalor1000;

                            RSel["COSTO_VR"] = 0;
                            RSel["COSTO_PC"] = 0;
                            RSel["VENTA_VR"] = 0;
                            RSel["VENTA_PC"] = 0;

                            DtSeleccionAE.Rows.Add(RSel);
                            Session["DtSeleccionAE"] = DtSeleccionAE;
                        }

                        Session["DtSeleccionAE"] = DtSeleccionAE;

                        grdSeleccionAT.DataSource = DtSeleccionAE;
                        grdSeleccionAT.DataBind();

                        
                    }

                ActualizaSeleccionAE();
            }

        }

        #endregion

        #region Metodos del Seguro

        protected void btnConsultaSeguro_Click(object sender, EventArgs e)
        {
            DtTarifaLCL.Clear();
            GrdLCL.DataSource = null;

            //if (cboImpoExpoSeguro.SelectedValue != null && cboImpoExpoSeguro.SelectedValue != "")
            //{
                string strSQL = "", ImpExp = "", tam = "", lna = "", pod = "", pol = "", wcntr = "", wmod = "";

                //ImpExp = cboImpoExpoSeguro.SelectedValue.Trim() == "IN" ? "1" : "0";
                lna = "";
                wcntr = "";
                //wmod = cboTipoModalidadSeg.SelectedValue.Trim();
                //pod = cboDestinoSeguro.SelectedValue.Trim() != "" ? cboDestinoSeguro.SelectedValue.Trim() : "";
                //pol = cboOrigenSeguro.SelectedValue.Trim() != "" ? cboOrigenSeguro.SelectedValue.Trim() : "";
                //switch (wmod)
                //{
                //    case "FCL":
                //        DtSeguro = GetData("SELECT * FROM VALOR_MT WHERE 1 = 2");
                //        strSQL = "Exec sp_busca_valor_MTSeguro '06'," + ImpExp + ",'" + wcntr + "','" + lna + "','" + wmod + "','" + txtCodTarifaLCL.Text.Trim() + "'";
                //        break;
                //    case "LCL":
                //        DtSeguro = GetData("SELECT * FROM VALOR_MT WHERE 1 = 2");
                //        strSQL = "Exec sp_busca_valor_MTSeguro '06'," + ImpExp + ",'" + wcntr + "','" + lna + "','" + wmod + "','" + txtCodTarifaLCL.Text.Trim() + "'";
                //        break;
                //    case "BB":
                //        DtSeguro = GetData("SELECT * FROM VALOR_MT WHERE 1 = 2");
                //        strSQL = "Exec sp_busca_valor_MTSeguro '06'," + ImpExp + ",'" + wcntr + "','" + lna + "','" + wmod + "','" + txtCodTarifaLCL.Text.Trim() + "'";
                //        break;
                //    case "AER":
                //        DtSeguro = GetData("SELECT * FROM VALOR_AT WHERE 1 = 2");
                //        strSQL = "Exec sp_busca_valor_AeSeguro '06'," + ImpExp + ",'" + lna + "','" + txtCodTarifaLCL.Text.Trim() + "'";
                //        break;
                //    case "TT":
                //        break;

                //}

                ImpExp = "1";
                DtSeguro = GetData("SELECT * FROM TARIFA_SEGURO WHERE 1 = 2");
                strSQL = "Exec sp_busca_valor_MTSeguro '06'," + ImpExp ;

                DtSeguro = GetData(strSQL);
                if (DtSeguro.Rows.Count > 0)
                {
                    GrvSeguro.DataSource = DtSeguro;
                    GrvSeguro.DataBind();
                    Session["DtSeguro"] = DtSeguro;
                }
                else
                {
                    RadNotificationMensajes.Show("No se encontraron tarifas con estos requerimientos");
                }
            //}
        }

        //protected void cboOrigenSeguro_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        //{
        //    DataTable DtExterna = new DataTable();
        //    string sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+','+RTRIM(PAIS)) AS NOMBRE FROM PUERTO WHERE PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%' ORDER BY NMB";
        //    DtExterna = GetData(sqlSelectCommand);
        //    cboOrigenSeguro.ClearSelection();
        //    cboOrigenSeguro.Items.Clear();
        //    cboOrigenSeguro.DataSource = DtExterna;
        //    cboOrigenSeguro.DataTextField = "NOMBRE";
        //    cboOrigenSeguro.DataValueField = "CODIGO";
        //    cboOrigenSeguro.Font.Size = 8;
        //    cboOrigenSeguro.Font.Name = "Tahoma";
        //    cboOrigenSeguro.DataBind();
        //}

        //protected void cboDestinoSeguro_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        //{
        //    DataTable DtExterna = new DataTable();
        //    string sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+','+RTRIM(PAIS)) AS NOMBRE FROM PUERTO WHERE PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%' ORDER BY NMB";
        //    DtExterna = GetData(sqlSelectCommand);
        //    cboDestinoSeguro.ClearSelection();
        //    cboDestinoSeguro.Items.Clear();
        //    cboDestinoSeguro.DataSource = DtExterna;
        //    cboDestinoSeguro.DataTextField = "NOMBRE";
        //    cboDestinoSeguro.DataValueField = "CODIGO";
        //    cboDestinoSeguro.Font.Size = 8;
        //    cboDestinoSeguro.Font.Name = "Tahoma";
        //    cboDestinoSeguro.DataBind();
        //}



        protected void btnAdicionaSeguro_Click(object sender, EventArgs e)
        {
            if (Session["DtSeguro"] != null)
            {
                DtSeguro = (DataTable)Session["DtSeguro"];
                if(DtSeguro.Rows.Count >0)
                {
                    string wmod = "";
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        wmod = "FCL";
                    }

                    if (Session["DtSeleccionLCL"] != null)
                    {
                        DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                        wmod = "LCL";
                    }

                    if (Session["DtSeleccionAE"] != null)
                    {
                        DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                        wmod = "AE";
                    }

                    //************************************************************

                    if (DtSeleccionFCL != null && DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] rg = DtSeleccionFCL.Select("CODIGOGP='06'", "");
                        foreach (DataRow rd in rg)
                        {
                            if (rd["CODIGOGP"].ToString().Trim() == "06")
                            {
                                rd.Delete();
                            }
                        }
                        DtSeleccionFCL.AcceptChanges();
                    }

                    if (DtSeleccionLCL != null && DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] rg = DtSeleccionLCL.Select("CODIGOGP='06'", "");
                        foreach (DataRow rd in rg)
                        {
                            if (rd["CODIGOGP"].ToString().Trim() == "06")
                            {
                                rd.Delete();
                            }
                        }
                        DtSeleccionLCL.AcceptChanges();
                    }

                    if (DtSeleccionAE != null && DtSeleccionAE.Rows.Count > 0)
                    {
                        DataRow[] rg = DtSeleccionAE.Select("CODIGOGP='06'", "");
                        foreach (DataRow rd in rg)
                        {
                            if (rd["CODIGOGP"].ToString().Trim() == "06")
                            {
                                rd.Delete();
                            }
                        }
                        DtSeleccionAE.AcceptChanges();
                    }


                    if (Session["DtSeleccionFCL"] == null && Session["DtSeleccionLCL"] == null && Session["DtSeleccionAE"] == null)
                    {
                        wmod = "FCL";
                        tipoCotizacion = "S";
                        Session["tipoCotizacion"] = tipoCotizacion;

                        DtSeleccionFCL = DtValor_MT.Copy();


                        Session["DtULSHandling"] = null;
                        DtULSHandling.Clear();

                        if (Session["DtULSHandling"] == null)
                        {
                            string strSQL = "", ImpExp = "";

                            ImpExp = "1";
                            strSQL = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'" + wmod + "',''";

                            DtULSHandling = GetData(strSQL);
                            if (DtULSHandling.Rows.Count > 0)
                            {
                                GrvULSh.DataSource = DtULSHandling;
                                GrvULSh.DataBind();

                                if (GrvULSh.Rows.Count > 0)
                                {
                                    foreach (GridViewRow wrow in GrvULSh.Rows)
                                    {
                                        System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                        System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                        System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                                        decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                        if (wvalor == 0)
                                        {
                                            CMINIMA.ReadOnly = true;
                                        }
                                        wdrop.Items.Add(new ListItem("PORCENTAJE"));
                                        wdrop.Items.Add(new ListItem("EMBARQUE"));

                                    }
                                }
                                Session["DtULSHandling"] = DtULSHandling;
                            }
                        }
                    }

                    switch (wmod)
                    {
                        case "FCL":

                            XXModal.Value = "FCL";
                            foreach (GridViewRow row in GrvSeguro.Rows)
                            {
                                //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");

                                DataRow[] rg = DtSeguro.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelSG");
                                if (wchkSel.Checked == true)
                                {

                                    DataRow RSel = DtSeleccionFCL.NewRow();
                                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                    RSel["PTO_ORI"] = "";
                                    RSel["PTO_DES"] = "";
                                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    RSel["LINEA"] = rg[0]["AGENTE"].ToString().Trim();     // rg[0]["LINEA"].ToString().Trim();
                                    RSel["VALOR"] = Convert.ToDecimal(rg[0]["VENTA_PORC"]) + Convert.ToDecimal(rg[0]["MARGEN_SUGERIDO"]);
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["TIPOCNTR"] = "";
                                    RSel["NUM_ITEM"] = 1;
                                    RSel["FECHAV"] = rg[0]["F_VALIDA"].ToString().Trim();
                                    RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    RSel["DIAS_LIBRES_20"] = 0;
                                    RSel["DIAS_LIBRES_40"] = 0;
                                    RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                                    RSel["CONTRATO"] = "";
                                    RSel["COMODITY"] = "";
                                    RSel["COBRO"] = rg[0]["COBRO_POR"].ToString().Trim();
                                    RSel["FRECU"] = "";
                                    RSel["DIASTRA"] = 0;
                                    RSel["COSTO1"] = 0;
                                    RSel["BL"] = 0;
                                    RSel["CMINIMA"] = Convert.ToDecimal(rg[0]["MARGEN_MINIMA"]);
                                    RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + Convert.ToDecimal(rg[0]["MARGEN_MINIMA"]); 
                                    RSel["SELEC1"] = 0;
                                    RSel["MARGEN_UT"] = Convert.ToDecimal(rg[0]["MARGEN_SUGERIDO"]);
                                    RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                                    RSel["CARGO_FIJO"] = 2;
                                    RSel["DLIBRES_VENTA"] = 0;

                                    DtSeleccionFCL.Rows.Add(RSel);
                                    
                                }
                            }
                            Session["DtSeleccionFCL"] = DtSeleccionFCL;

                            break;
                        case "LCL":

                            XXModal.Value = "LCL";

                            foreach (GridViewRow row in GrvSeguro.Rows)
                            {
                                //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");

                                DataRow[] wrg = DtSeguro.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelSG");
                                if (wchkSel.Checked == true)
                                {

                                    DataRow wRSel = DtSeleccionLCL.NewRow();
                                    wRSel["NUMERO_CT"] = wrg[0]["NUMERO_CT"].ToString().Trim();
                                    wRSel["NOMBRE"] = wrg[0]["NOMBRE"].ToString().Trim();
                                    wRSel["CODIGO"] = wrg[0]["CODIGO"].ToString().Trim();
                                    wRSel["CODIGOGP"] = wrg[0]["CODIGOGP"].ToString().Trim();
                                    wRSel["PTO_ORI"] = "";
                                    wRSel["PTO_DES"] = "";

                                    wRSel["AGENTE"] = wrg[0]["AGENTE"].ToString().Trim();
                                    wRSel["LINEA"] = "";
                                    wRSel["MONEDA"] = wrg[0]["MONEDA"].ToString().Trim();
                                    wRSel["CMINIMA"] = Convert.ToDecimal(wrg[0]["MARGEN_MINIMA"]);
                                    wRSel["MINIMA"] = Convert.ToDecimal(wrg[0]["MINIMA"]) + Convert.ToDecimal(wrg[0]["MARGEN_MINIMA"]);
                                    wRSel["W5_TON8"] = Convert.ToDecimal(wrg[0]["VENTA_PORC"]) + Convert.ToDecimal(wrg[0]["MARGEN_SUGERIDO"]);
                                    wRSel["W6_TON14"] = 0;
                                    wRSel["WT_MAYOR_14"] = 0;
                                    wRSel["IMO_VALOR"] = 0;
                                    wRSel["RECARGO_AGENTE"] = Convert.ToDecimal(wrg[0]["RECARGO_AGENTE"]);
                                    wRSel["MARGEN_SUGERIDO"] = Convert.ToDecimal(wrg[0]["MARGEN_SUGERIDO"]);
                                    wRSel["F_VALIDA"] = wrg[0]["F_VALIDA"].ToString().Trim();
                                    wRSel["FECHA"] = wrg[0]["FECHA"].ToString().Trim();
                                    wRSel["CODIGO_CT"] = wrg[0]["CODIGO_CT"].ToString().Trim();
                                    wRSel["NUM_ITEM"] = 1;
                                    wRSel["BL"] = 0;
                                    wRSel["COMODITY"] = "";
                                    wRSel["OBSERVA"] = wrg[0]["OBSERVA"].ToString().Trim();
                                    wRSel["FRECU"] = 0;
                                    wRSel["DIASTRA"] = 0;
                                    wRSel["CONTRATO"] = "";
                                    wRSel["IB"] = Convert.ToInt32(wrg[0]["IB"]);
                                    wRSel["COBRO_POR"] = wrg[0]["COBRO_POR"].ToString().Trim();
                                    wRSel["CARGO_FIJO"] = 2;
                                    wRSel["CT_MINIMA_58"] = 0;
                                    wRSel["CT_MINIMA_614"] = 0;
                                    wRSel["CT_MINIMA_MY614"] = 0;

                                    DtSeleccionLCL.Rows.Add(wRSel);
                                }
                            }

                            Session["DtSeleccionLCL"] = DtSeleccionLCL;
                            break;
                        case "BB":
                            XXModal.Value = "BB";
                            break;
                        case "AE":
                            XXModal.Value = "AE";
                            foreach (GridViewRow row in GrvSeguro.Rows)
                            {
                                //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");

                                DataRow[] xrg = DtSeguro.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelSG");
                                if (wchkSel.Checked == true)
                                {

                                    DataRow XSel = DtSeleccionAE.NewRow();
                                    XSel["NUMERO_CT"] = xrg[0]["NUMERO_CT"].ToString().Trim();
                                    XSel["NOMBRE"] = xrg[0]["NOMBRE"].ToString().Trim();
                                    XSel["AER_ORI"] = "";
                                    XSel["AER_DES"] = "";
                                    XSel["AGENTE"] = xrg[0]["AGENTE"].ToString().Trim();
                                    XSel["AERO"] = "";
                                    XSel["MONEDA"] = xrg[0]["MONEDA"].ToString().Trim();
                                    XSel["CONTRATO"] = "ADU";
                                    XSel["RECARGO_AGENTE"] = Convert.ToDecimal(xrg[0]["VENTA_PORC"]);
                                    XSel["F_VALIDA"] = Convert.ToDateTime(xrg[0]["F_VALIDA"].ToString());
                                    XSel["MARGEN_SUGERIDO"] = Convert.ToDecimal(xrg[0]["MARGEN_SUGERIDO"]);
                                    XSel["CODIGOGP"] = xrg[0]["CODIGOGP"].ToString().Trim();
                                    XSel["CODIGO"] = xrg[0]["CODIGO"].ToString().Trim();
                                    XSel["OBSERVA"] = xrg[0]["OBSERVA"].ToString().Trim();
                                    XSel["COMODITY"] = "";
                                    XSel["MONEDA"] = xrg[0]["MONEDA"].ToString().Trim();
                                    XSel["FRECU"] = 0;
                                    XSel["DIASTRA"] = 0;
                                    XSel["CONTRATO"] = "";
                                    XSel["FECHA"] = xrg[0]["FECHA"].ToString().Trim();
                                    XSel["IB"] = xrg[0]["IB"].ToString().Trim();
                                    XSel["NUM_ITEM"] = 1;
                                    XSel["CODIGO_CT"] = xrg[0]["NUMERO_CT"].ToString().Trim();
                                    XSel["KG45"] = 0;
                                    XSel["KG100"] = 0;
                                    XSel["KG500"] = 0;
                                    XSel["KG1000"] = 0;
                                    XSel["KG300"] = 0;
                                    XSel["CKG45"] = 0;
                                    XSel["CKG100"] = 0;
                                    XSel["CKG300"] = 0;
                                    XSel["CKG500"] = 0;
                                    XSel["CKG1000"] = 0;
                                    XSel["CMINIMA"] = Convert.ToDecimal(xrg[0]["MARGEN_MINIMA"]);
                                    XSel["MINIMA"] = Convert.ToDecimal(xrg[0]["MINIMA"]) + Convert.ToDecimal(xrg[0]["MARGEN_MINIMA"]);
                                    XSel["COSTO_VR"] = 0;
                                    XSel["COSTO_PC"] = 0;
                                    XSel["VENTA_VR"] = Convert.ToDecimal(xrg[0]["VENTA_PORC"]) + Convert.ToDecimal(xrg[0]["MARGEN_SUGERIDO"]);
                                    XSel["VENTA_PC"] = 0;
                                    XSel["COBRO_POR"] = xrg[0]["COBRO_POR"].ToString().Trim();
                                    XSel["CARGO_FIJO"] = 2;

                                    DtSeleccionAE.Rows.Add(XSel);
                                }
                            }
                            Session["DtSeleccionAE"] = DtSeleccionAE;

                            break;

                        case "TT":
                            XXModal.Value = "TT";
                            break;

                    }

                    //if (Session["nro_cotizacion"] != null)
                    //{
                    //    nro_cotizacion = (string)Session["nro_cotizacion"];
                    //}
                    //else
                    //{
                    //    nro_cotizacion = "00";
                    //}

                    //ImprimeCotizacion(nro_cotizacion, wmod);

                    ImprimeCotizacion("00", wmod);
                    RadTabStrip1.Tabs[8].Selected = true;
                    RadMultiPage1.SelectedIndex = 8;
                    RadTabStrip1.Tabs[8].Visible = true;
                    ActualizaSeleccionSeguro();
                }
            }
        }

        protected void txtMARGEN_UTSG_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtSeguro"] != null)
            {
                DtSeguro = (DataTable)Session["DtSeguro"];

                System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
                decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

                GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
                GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                System.Web.UI.WebControls.TextBox valortr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                //System.Web.UI.WebControls.TextBox wmargen = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTSG");
                decimal wvalor = Convert.ToDecimal(valortr.Text);

                DataRow[] rg = DtSeguro.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");

                if (rg.Length > 0)
                {

                    decimal valant = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                    if (valant > valmarg)
                    {
                        wvalmargen.Text = valant.ToString().Trim();
                        RadNotificationMensajes.Show("El Margen no puede ser menor al establecido !!!");
                    }
                    else
                    {
                        rg[0]["MARGEN_SUGERIDO"] = valmarg;
                    }

                    Session["DtSeguro"] = DtSeguro;
                }

            }
        }

        protected void txtMARGENMINIMASG_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtSeguro"] != null)
            {
                DtSeguro = (DataTable)Session["DtSeguro"];

                System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
                decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

                GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
                GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                System.Web.UI.WebControls.TextBox valortr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                //System.Web.UI.WebControls.TextBox wmargen = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTSG");
                decimal wvalor = Convert.ToDecimal(valortr.Text);

                DataRow[] rg = DtSeguro.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");

                if (rg.Length > 0)
                {
                    decimal valant = Convert.ToDecimal(rg[0]["CMINIMA"]);
                    if (valant > valmarg)
                    {
                        wvalmargen.Text = valant.ToString().Trim();
                        RadNotificationMensajes.Show("El Margen no puede ser menor al establecido !!!");
                    }
                    else
                    {
                        rg[0]["MARGEN_MINIMA"] = valmarg;
                    }

                    Session["DtSeguro"] = DtSeguro;
                }
            }
        }

        #endregion

        #region Metodos de Aduana
        protected void btnConsultaAduana_Click(object sender, EventArgs e)
        {

            if (cboImpoExpoAduana.SelectedValue != null && cboImpoExpoAduana.SelectedValue != "")
            {
                DtAduana.Clear();
                DtAdicionalesADUFIJOS.Clear();
                DtAdicionalesADUFOPC.Clear();

                string strSQL = "", ImpExp = "", strSQL0 = "", strSQL1 = "";

                string provee = "";
                if (cboProvAduana.SelectedValue != "" && cboProvAduana.SelectedValue != null)
                    provee = cboProvAduana.SelectedValue;

                ImpExp = cboImpoExpoAduana.SelectedValue.Trim();

                switch (ImpExp)
                {
                    case "1":
                        DtAduana = GetData("SELECT * FROM TARIFA_ADUANA WHERE 1 = 2");
                        strSQL = "Exec sp_busca_valor_Aduana '08'," + ImpExp + ",2,'" + provee + "'" ;
                        strSQL0 = "Exec sp_busca_TarifaAdicionales_Aduana '08'," + ImpExp + ",0,'" + provee + "'";
                        strSQL1 = "Exec sp_busca_TarifaAdicionales_Aduana '08'," + ImpExp + ",1,'" + provee + "'";
                        break;
                    case "0":
                        DtAduana = GetData("SELECT * FROM TARIFA_ADUANA WHERE 1 = 2");
                        strSQL = "Exec sp_busca_valor_Aduana '10'," + ImpExp + ",2,'" + provee + "'";
                        strSQL0 = "Exec sp_busca_TarifaAdicionales_Aduana '10'," + ImpExp + ",0,'" + provee + "'";
                        strSQL1 = "Exec sp_busca_TarifaAdicionales_Aduana '10'," + ImpExp + ",1,'" + provee + "'";
                        break;

                }

                DtAduana = GetData(strSQL);
                if (DtAduana.Rows.Count > 0)
                {
                    lblAdCargosFijos.Visible = true;
                    lblAdCargosOpc.Visible = true;
                    GrvAduana.DataSource = DtAduana;
                    GrvAduana.DataBind();

                    if (GrvAduana.Rows.Count > 0)
                    {
                        foreach (GridViewRow wrow in GrvAduana.Rows)
                        {
                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMAADUANA");
                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                            if (wvalor == 0)
                            {
                                CMINIMA.ReadOnly = true;
                            }
                        }
                    }

                    Session["DtAduana"] = DtAduana;

                    DtAdicionalesADUFOPC = GetData(strSQL0);
                    GrdCgOpcionalesAdu.DataSource = DtAdicionalesADUFOPC;
                    GrdCgOpcionalesAdu.DataBind();

                    if (GrdCgOpcionalesAdu.Rows.Count > 0)
                    {
                        foreach (GridViewRow wrow in GrdCgOpcionalesAdu.Rows)
                        {
                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMAADUANA");
                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                            if (wvalor == 0)
                            {
                                CMINIMA.ReadOnly = true;
                            }
                        }
                    }
                    Session["DtAdicionalesADUFOPC"] = DtAdicionalesADUFOPC;

                    DtAdicionalesADUFIJOS = GetData(strSQL1);
                    GrdCgFijosAdu.DataSource = DtAdicionalesADUFIJOS;
                    GrdCgFijosAdu.DataBind();

                    if (GrdCgFijosAdu.Rows.Count > 0)
                    {
                        foreach (GridViewRow wrow in GrdCgFijosAdu.Rows)
                        {
                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMAADUANA");
                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                            if (wvalor == 0)
                            {
                                CMINIMA.ReadOnly = true;
                            }
                        }
                    }

                    Session["DtAdicionalesADUFIJOS"] = DtAdicionalesADUFIJOS;

                    //ActualizaSeleccionAduana();

                }
                else
                {
                    RadNotificationMensajes.Show("No se encontraron tarifas con estos requerimientos");
                }
            }
        }

        #endregion


        protected void btnAdicionaAduana_Click(object sender, EventArgs e)
        {
            if (Session["DtAduana"] != null)
            {
                DtAduana = (DataTable)Session["DtAduana"];
                DtAdicionalesADUFIJOS = (DataTable)Session["DtAdicionalesADUFIJOS"];
                DtAdicionalesADUFOPC = (DataTable)Session["DtAdicionalesADUFOPC"];
                string worigen = "", wdestino = "";

                if (DtAduana.Rows.Count > 0)
                {
                    string wmod = "";
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        wmod = "FCL";
                    }

                    if (Session["DtSeleccionLCL"] != null)
                    {
                        DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                        wmod = "LCL";
                    }

                    if (Session["DtSeleccionAE"] != null)
                    {
                        DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                        wmod = "AE";
                    }

                    bool tieneAduana = false;

                    if (DtSeleccionFCL != null && DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] rg = DtSeleccionFCL.Select("CODIGOGP='08' OR CODIGOGP='10'", "");
                        foreach (DataRow rd in rg)
                        {
                            if (rd["CODIGOGP"].ToString().Trim() == "08" || rd["CODIGOGP"].ToString().Trim() == "10")
                            {
                                rd.Delete();
                            }
                        }
                        DtSeleccionFCL.AcceptChanges();
                    }

                    if (DtSeleccionLCL != null && DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] rg = DtSeleccionLCL.Select("CODIGOGP='08' OR CODIGOGP='10'", "");
                        foreach (DataRow rd in rg)
                        {
                            if (rd["CODIGOGP"].ToString().Trim() == "08" || rd["CODIGOGP"].ToString().Trim() == "10")
                            {
                                rd.Delete();
                            }
                        }
                        DtSeleccionLCL.AcceptChanges();
                    }

                    if (DtSeleccionAE != null && DtSeleccionAE.Rows.Count > 0)
                    {
                        DataRow[] rg = DtSeleccionAE.Select("CODIGOGP='08' OR CODIGOGP='10'", "");
                        foreach (DataRow rd in rg)
                        {
                            if (rd["CODIGOGP"].ToString().Trim() == "08" || rd["CODIGOGP"].ToString().Trim() == "10")
                            {
                                rd.Delete();
                            }
                        }
                        DtSeleccionAE.AcceptChanges();
                    }

                    if (Session["DtSeleccionFCL"] == null && Session["DtSeleccionLCL"] == null && Session["DtSeleccionAE"] == null)
                    {
                        wmod = "FCL";
                        tipoCotizacion = "C";
                        Session["tipoCotizacion"] = tipoCotizacion;

                        DtValor_MT = (DataTable)Session["DtValor_MT"];
                        DtSeleccionFCL = DtValor_MT.Copy();

                        Session["DtULSHandling"] = null;
                        DtULSHandling.Clear();

                        if (Session["DtULSHandling"] == null)
                        {
                            string strSQL = "", ImpExp = "";

                            ImpExp = "1";
                            strSQL = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'" + wmod + "',''";
                            DtULSHandling = GetData(strSQL);

                            if (DtULSHandling.Rows.Count > 0)
                            {
                                GrvULSh.DataSource = DtULSHandling;
                                GrvULSh.DataBind();

                                if (GrvULSh.Rows.Count > 0)
                                {
                                    foreach (GridViewRow wrow in GrvULSh.Rows)
                                    {
                                        System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                        System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                        System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                                        decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                        if (wvalor == 0)
                                        {
                                            CMINIMA.ReadOnly = true;
                                        }

                                        wdrop.Items.Add(new ListItem("PORCENTAJE"));
                                        wdrop.Items.Add(new ListItem("EMBARQUE"));

                                    }
                                }
                                Session["DtULSHandling"] = DtULSHandling;
                            }
                        }
                    }

                    switch (wmod)
                    {
                        case "FCL":

                            XXModal.Value = "FCL";

                            foreach (GridViewRow row in GrvAduana.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] rg = DtAduana.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMAADUANA");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTADUANA");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                string wcomenta = rg[0]["OBSERVA"].ToString().Trim(); 
                                decimal wminima = Convert.ToDecimal(minima.Text);
                                decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAd");
                                if (wchkSel.Checked == true)
                                {
                                    tieneAduana = true;

                                    DataRow RSel = DtSeleccionFCL.NewRow();
                                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();

                                    if(cboPtoOrigen.SelectedValue != null)
                                        RSel["PTO_ORI"] = cboPtoOrigen.Text.Trim();
                                    else
                                        RSel["PTO_ORI"] = "";
                                    if (cboPtoDestino.SelectedValue != null)
                                        RSel["PTO_DES"] = cboPtoDestino.Text.Trim();
                                    else
                                        RSel["PTO_DES"] = "";

                                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    RSel["LINEA"] = "";     // rg[0]["LINEA"].ToString().Trim();
                                    RSel["VALOR"] = wValor + wMargenVlr;
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["TIPOCNTR"] = "";
                                    RSel["NUM_ITEM"] = 1;
                                    RSel["FECHAV"] = rg[0]["F_VALIDA"].ToString().Trim();
                                    RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    RSel["DIAS_LIBRES_20"] = 0;
                                    RSel["DIAS_LIBRES_40"] = 0;
                                    RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                    if (wcomenta != observa.Text.Trim())
                                        RSel["COMENTARIOS"] = observa.Text.Trim().ToUpper();
                                    else
                                        RSel["COMENTARIOS"] = rg[0]["COMENTARIO"].ToString().Trim();

                                    RSel["CONTRATO"] = "";
                                    RSel["COMODITY"] = "";
                                    RSel["COBRO"] = rg[0]["COBRO_POR"].ToString().Trim();
                                    RSel["FRECU"] = "";
                                    RSel["DIASTRA"] = 0;
                                    RSel["COSTO1"] = 0;
                                    RSel["BL"] = 0;
                                    RSel["CMINIMA"] = wminima;
                                    RSel["MINIMA"] = wminima + wMargenMin;
                                    RSel["SELEC1"] = 0;
                                    RSel["MARGEN_UT"] = wMargenVlr;
                                    RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                                    RSel["DLIBRES_VENTA"] = 0;

                                    DtSeleccionFCL.Rows.Add(RSel);
                                    Session["DtSeleccionFCL"] = DtSeleccionFCL;
                                }
                            }

                            if (tieneAduana == true)
                            {
                                foreach (GridViewRow row in GrdCgFijosAdu.Rows)
                                {
                                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                    DataRow[] rg = DtAdicionalesADUFIJOS.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                    System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                    System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMAADUANA");
                                    System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                    System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTADUANA");
                                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                    string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                                    decimal wminima = Convert.ToDecimal(minima.Text);
                                    decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                    decimal wValor = Convert.ToDecimal(Valor.Text);
                                    decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                    DataRow RSel = DtSeleccionFCL.NewRow();
                                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                    if (cboPtoOrigen.SelectedValue != null)
                                        RSel["PTO_ORI"] = cboPtoOrigen.Text.Trim();
                                    else
                                        RSel["PTO_ORI"] = "";
                                    if (cboPtoDestino.SelectedValue != null)
                                        RSel["PTO_DES"] = cboPtoDestino.Text.Trim();
                                    else
                                        RSel["PTO_DES"] = "";
                                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    RSel["LINEA"] = "";     // rg[0]["LINEA"].ToString().Trim();
                                    RSel["VALOR"] = wValor + wMargenVlr;
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["TIPOCNTR"] = "";
                                    RSel["NUM_ITEM"] = 1;
                                    RSel["FECHAV"] = rg[0]["F_VALIDA"].ToString().Trim();
                                    RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    RSel["DIAS_LIBRES_20"] = 0;
                                    RSel["DIAS_LIBRES_40"] = 0;
                                    RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                    if (wcomenta != observa.Text.Trim())
                                        RSel["COMENTARIOS"] = observa.Text.Trim().ToUpper();
                                    else
                                        RSel["COMENTARIOS"] = rg[0]["COMENTARIO"].ToString().Trim();

                                    RSel["CONTRATO"] = "";
                                    RSel["COMODITY"] = "";
                                    RSel["COBRO"] = rg[0]["COBRO_POR"].ToString().Trim();
                                    RSel["FRECU"] = "";
                                    RSel["DIASTRA"] = 0;
                                    RSel["COSTO1"] = 0;
                                    RSel["CMINIMA"] = wminima;
                                    RSel["MINIMA"] = wminima + wMargenMin;
                                    RSel["SELEC1"] = 0;
                                    RSel["BL"] = 0;
                                    RSel["MARGEN_UT"] = wMargenVlr;
                                    RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                                    RSel["DLIBRES_VENTA"] = 0;

                                    DtSeleccionFCL.Rows.Add(RSel);
                                    Session["DtSeleccionFCL"] = DtSeleccionFCL;
                                }

                                foreach (GridViewRow row in GrdCgOpcionalesAdu.Rows)
                                {
                                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                    DataRow[] rg = DtAdicionalesADUFOPC.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                    System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                    System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMAADUANA");
                                    System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                    System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTADUANA");
                                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                    string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                                    decimal wminima = Convert.ToDecimal(minima.Text);
                                    decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                    decimal wValor = Convert.ToDecimal(Valor.Text);
                                    decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAdOpc");
                                    //if (wchkSel.Checked == true)
                                    //{
                                    DataRow RSel = DtSeleccionFCL.NewRow();
                                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                    if (cboPtoOrigen.SelectedValue != null)
                                        RSel["PTO_ORI"] = cboPtoOrigen.Text.Trim();
                                    else
                                        RSel["PTO_ORI"] = "";
                                    if (cboPtoDestino.SelectedValue != null)
                                        RSel["PTO_DES"] = cboPtoDestino.Text.Trim();
                                    else
                                        RSel["PTO_DES"] = "";
                                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    RSel["LINEA"] = "";     // rg[0]["LINEA"].ToString().Trim();
                                    RSel["VALOR"] = wValor + wMargenVlr;
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["TIPOCNTR"] = "";
                                    RSel["NUM_ITEM"] = 1;
                                    RSel["FECHAV"] = rg[0]["F_VALIDA"].ToString().Trim();
                                    RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    RSel["DIAS_LIBRES_20"] = 0;
                                    RSel["DIAS_LIBRES_40"] = 0;
                                    RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                    if (wcomenta != observa.Text.Trim())
                                        RSel["COMENTARIOS"] = observa.Text.Trim().ToUpper();
                                    else
                                        RSel["COMENTARIOS"] = rg[0]["COMENTARIO"].ToString().Trim();

                                    RSel["CONTRATO"] = "";
                                    RSel["COMODITY"] = "";
                                    RSel["COBRO"] = rg[0]["COBRO_POR"].ToString().Trim();
                                    RSel["FRECU"] = "";
                                    RSel["DIASTRA"] = 0;
                                    RSel["COSTO1"] = 0;
                                    RSel["CMINIMA"] = wminima;
                                    RSel["MINIMA"] = wminima + wMargenMin;
                                    RSel["SELEC1"] = 0;
                                    RSel["BL"] = 0;
                                    RSel["MARGEN_UT"] = wMargenVlr;
                                    RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["RECARGO_AGENTE"]);
                                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                                    RSel["DLIBRES_VENTA"] = 0;

                                    DtSeleccionFCL.Rows.Add(RSel);
                                    Session["DtSeleccionFCL"] = DtSeleccionFCL;
                                    //}
                                }
                            }
                            break;
                        case "LCL":

                            XXModal.Value = "LCL";

                            foreach (GridViewRow row in GrvAduana.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] xrg = DtAduana.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMAADUANA");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTADUANA");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                string wcomenta = xrg[0]["OBSERVA"].ToString().Trim();

                                decimal wminima = Convert.ToDecimal(minima.Text);
                                decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAd");
                                //if (wchkSel.Checked == true)
                                //{
                                    
                                    tieneAduana = true;

                                    DataRow wRSel = DtSeleccionLCL.NewRow();
                                    wRSel["NUMERO_CT"] = xrg[0]["NUMERO_CT"].ToString().Trim();
                                    wRSel["NOMBRE"] = xrg[0]["NOMBRE"].ToString().Trim();
                                    wRSel["CODIGO"] = xrg[0]["CODIGO"].ToString().Trim();
                                    wRSel["CODIGOGP"] = xrg[0]["CODIGOGP"].ToString().Trim();

                                    if (cboPtoOrigLCL.SelectedValue != null)
                                        wRSel["PTO_ORI"] = cboPtoOrigLCL.Text.Trim();
                                    else
                                        wRSel["PTO_ORI"] = "";
                                    if (cboPtoDestLCL.SelectedValue != null)
                                        wRSel["PTO_DES"] = cboPtoDestLCL.Text.Trim();
                                    else
                                        wRSel["PTO_DES"] = "";

                                    wRSel["AGENTE"] = xrg[0]["AGENTE"].ToString().Trim();
                                    wRSel["LINEA"] = "";
                                    wRSel["MONEDA"] = xrg[0]["MONEDA"].ToString().Trim();
                                    wRSel["MINIMA"] = wminima + wMargenMin;
                                    wRSel["W5_TON8"] = wValor + wMargenVlr;
                                    wRSel["W6_TON14"] = 0;
                                    wRSel["WT_MAYOR_14"] = 0;
                                    wRSel["IMO_VALOR"] = 0;
                                    wRSel["RECARGO_AGENTE"] = wValor + wMargenVlr;
                                    wRSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                    wRSel["F_VALIDA"] = xrg[0]["F_VALIDA"].ToString().Trim();
                                    wRSel["FECHA"] = xrg[0]["FECHA"].ToString().Trim();
                                    wRSel["CODIGO_CT"] = xrg[0]["CODIGO_CT"].ToString().Trim();
                                    wRSel["NUM_ITEM"] = 1;
                                    wRSel["BL"] = 0;
                                    wRSel["COMODITY"] = "";
                                    wRSel["OBSERVA"] = xrg[0]["OBSERVA"].ToString().Trim();

                                    if (wcomenta != observa.Text.Trim())
                                        wRSel["COMENTARIOS"] = observa.Text.Trim().ToUpper();
                                    else
                                        wRSel["COMENTARIOS"] = xrg[0]["COMENTARIO"].ToString().Trim();

                                    wRSel["FRECU"] = 0;
                                    wRSel["DIASTRA"] = 0;
                                    wRSel["CONTRATO"] = "";
                                    wRSel["IB"] = Convert.ToInt32(xrg[0]["IB"]);
                                    wRSel["COBRO_POR"] = xrg[0]["COBRO_POR"].ToString().Trim();
                                    wRSel["CARGO_FIJO"] = Convert.ToInt32(xrg[0]["CARGO_FIJO"]);
                                    wRSel["CMINIMA"] = wMargenMin;
                                    wRSel["CT_MINIMA_58"] = 0;
                                    wRSel["CT_MINIMA_58"] = 0;
                                    wRSel["CT_MINIMA_614"] = 0;
                                    wRSel["CT_MINIMA_MY614"] = 0;

                                    DtSeleccionLCL.Rows.Add(wRSel);
                                    Session["DtSeleccionLCL"] = DtSeleccionLCL;
                                //}
                            }
                            if (tieneAduana == true)
                            {
                                foreach (GridViewRow row in GrdCgFijosAdu.Rows)
                                {
                                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                    DataRow[] rg = DtAdicionalesADUFIJOS.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                    System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                    System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMAADUANA");
                                    System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                    System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTADUANA");
                                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                    string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                                    decimal wminima = Convert.ToDecimal(minima.Text);
                                    decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                    decimal wValor = Convert.ToDecimal(Valor.Text);
                                    decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                    DataRow wRSel = DtSeleccionLCL.NewRow();
                                    wRSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    wRSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    wRSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    wRSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                    if (cboPtoOrigLCL.SelectedValue != null)
                                        wRSel["PTO_ORI"] = cboPtoOrigLCL.Text.Trim();
                                    else
                                        wRSel["PTO_ORI"] = "";
                                    if (cboPtoDestLCL.SelectedValue != null)
                                        wRSel["PTO_DES"] = cboPtoDestLCL.Text.Trim();
                                    else
                                        wRSel["PTO_DES"] = "";
                                    wRSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    wRSel["LINEA"] = "";
                                    wRSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    wRSel["MINIMA"] = wminima + wMargenMin;
                                    wRSel["W5_TON8"] = wValor + wMargenVlr;
                                    wRSel["W6_TON14"] = 0;
                                    wRSel["WT_MAYOR_14"] = 0;
                                    wRSel["IMO_VALOR"] = 0;
                                    wRSel["RECARGO_AGENTE"] = wValor + wMargenVlr;
                                    wRSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                    wRSel["F_VALIDA"] = rg[0]["F_VALIDA"].ToString().Trim();
                                    wRSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    wRSel["CODIGO_CT"] = rg[0]["CODIGO_CT"].ToString().Trim();
                                    wRSel["NUM_ITEM"] = 1;
                                    wRSel["BL"] = 0;
                                    wRSel["COMODITY"] = "";
                                    wRSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                    if (wcomenta != observa.Text.Trim())
                                        wRSel["COMENTARIOS"] = observa.Text.Trim().ToUpper();
                                    else
                                        wRSel["COMENTARIOS"] = rg[0]["COMENTARIO"].ToString().Trim();

                                    wRSel["FRECU"] = 0;
                                    wRSel["DIASTRA"] = 0;
                                    wRSel["CONTRATO"] = "";
                                    wRSel["IB"] = Convert.ToInt32(rg[0]["IB"]);
                                    wRSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                                    wRSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                                    wRSel["CMINIMA"] = wMargenMin;
                                    wRSel["CT_MINIMA_58"] = 0;
                                    wRSel["CT_MINIMA_58"] = 0;
                                    wRSel["CT_MINIMA_614"] = 0;
                                    wRSel["CT_MINIMA_MY614"] = 0;

                                    DtSeleccionLCL.Rows.Add(wRSel);
                                    Session["DtSeleccionLCL"] = DtSeleccionLCL;

                                }
                                foreach (GridViewRow row in GrdCgOpcionalesAdu.Rows)
                                {
                                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                    DataRow[] rg = DtAdicionalesADUFOPC.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                    System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                    System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMAADUANA");
                                    System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                    System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTADUANA");
                                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                    string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                                    decimal wminima = Convert.ToDecimal(minima.Text);
                                    decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                    decimal wValor = Convert.ToDecimal(Valor.Text);
                                    decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAdOpc");
                                    if (wchkSel.Checked == true)
                                    {
                                        DataRow wRSel = DtSeleccionLCL.NewRow();
                                        wRSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                        wRSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                        wRSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                        wRSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                        wRSel["PTO_ORI"] = "";
                                        wRSel["PTO_DES"] = "";
                                        wRSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                        wRSel["LINEA"] = "";
                                        wRSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                        wRSel["MINIMA"] = wminima + wMargenMin;
                                        wRSel["W5_TON8"] = wValor + wMargenVlr;
                                        wRSel["W6_TON14"] = 0;
                                        wRSel["WT_MAYOR_14"] = 0;
                                        wRSel["IMO_VALOR"] = 0;
                                        wRSel["RECARGO_AGENTE"] = wValor + wMargenVlr;
                                        wRSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                        wRSel["F_VALIDA"] = rg[0]["F_VALIDA"].ToString().Trim();
                                        wRSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                        wRSel["CODIGO_CT"] = rg[0]["CODIGO_CT"].ToString().Trim();
                                        wRSel["NUM_ITEM"] = 1;
                                        wRSel["BL"] = 0;
                                        wRSel["COMODITY"] = "";
                                        wRSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                        if (wcomenta != observa.Text.Trim())
                                            wRSel["COMENTARIO"] = observa.Text.Trim().ToUpper();
                                        else
                                            wRSel["COMENTARIO"] = rg[0]["COMENTARIO"].ToString().Trim();

                                        wRSel["FRECU"] = 0;
                                        wRSel["DIASTRA"] = 0;
                                        wRSel["CONTRATO"] = "";
                                        wRSel["IB"] = Convert.ToInt32(rg[0]["IB"]);
                                        wRSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                                        wRSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                                        wRSel["CMINIMA"] = wMargenMin;
                                        wRSel["CT_MINIMA_58"] = 0;
                                        wRSel["CT_MINIMA_58"] = 0;
                                        wRSel["CT_MINIMA_614"] = 0;
                                        wRSel["CT_MINIMA_MY614"] = 0;

                                        DtSeleccionLCL.Rows.Add(wRSel);
                                        Session["DtSeleccionLCL"] = DtSeleccionLCL;
                                    }
                                }
                            }
                            break;
                        case "BB":
                            XXModal.Value = "BB";
                            break;
                        case "AE":
                            XXModal.Value = "AE";

                            foreach (GridViewRow row in GrvAduana.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] rg = DtAduana.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMAADUANA");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTADUANA");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                                decimal wminima = Convert.ToDecimal(minima.Text);
                                decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAd");
                                if (wchkSel.Checked == true)
                                {

                                    tieneAduana = true;

                                    DataRow RSel = DtSeleccionAE.NewRow();
                                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    RSel["AER_ORI"] = "";
                                    RSel["AER_DES"] = "";

                                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    RSel["AERO"] = "";
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["CONTRATO"] = "ADU";
                                    RSel["RECARGO_AGENTE"] = wValor + wMargenVlr;
                                    RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                                    RSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                    if (wcomenta != observa.Text.Trim())
                                        RSel["COMENTARIO"] = observa.Text.Trim().ToUpper();
                                    else
                                        RSel["COMENTARIO"] = rg[0]["COMENTARIO"].ToString().Trim();

                                    RSel["COMODITY"] = "";
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["FRECU"] = 0;
                                    RSel["DIASTRA"] = 0;
                                    RSel["CONTRATO"] = "";
                                    RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    RSel["IB"] = rg[0]["IB"].ToString().Trim();
                                    RSel["NUM_ITEM"] = 1;
                                    RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["KG45"] = 0;
                                    RSel["KG100"] = 0;
                                    RSel["KG500"] = 0;
                                    RSel["KG1000"] = 0;
                                    RSel["KG300"] = 0;
                                    RSel["CKG45"] = 0;
                                    RSel["CKG100"] = 0;
                                    RSel["CKG300"] = 0;
                                    RSel["CKG500"] = 0;
                                    RSel["CKG1000"] = 0;
                                    RSel["CMINIMA"] = wMargenMin;
                                    RSel["MINIMA"] = wminima + wMargenMin;
                                    RSel["COSTO_VR"] = 0;
                                    RSel["COSTO_PC"] = 0;
                                    RSel["VENTA_VR"] = wValor + wMargenVlr;
                                    RSel["VENTA_PC"] = 0;
                                    RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                                    DtSeleccionAE.Rows.Add(RSel);
                                    Session["DtSeleccionAE"] = DtSeleccionAE;
                                }
                            }
                            if (tieneAduana == true)
                            {
                                foreach (GridViewRow row in GrdCgFijosAdu.Rows)
                                {
                                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                    DataRow[] rg = DtAdicionalesADUFIJOS.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                    System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                    System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMAADUANA");
                                    System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                    System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTADUANA");
                                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                    string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                                    decimal wminima = Convert.ToDecimal(minima.Text);
                                    decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                    decimal wValor = Convert.ToDecimal(Valor.Text);
                                    decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                    DataRow RSel = DtSeleccionAE.NewRow();
                                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    string[] xori = cboCiuOrigen.Text.Split('-');
                                    string[] xdes = cboCiuDestino.Text.Split('-');
                                    RSel["AER_ORI"] = "";
                                    RSel["AER_DES"] = "";

                                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    RSel["AERO"] = "";
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["CONTRATO"] = "ADU";
                                    RSel["RECARGO_AGENTE"] = wValor + wMargenVlr;
                                    RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                                    RSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                    if (wcomenta != observa.Text.Trim())
                                        RSel["COMENTARIO"] = observa.Text.Trim().ToUpper();
                                    else
                                        RSel["COMENTARIO"] = rg[0]["COMENTARIO"].ToString().Trim();

                                    RSel["COMODITY"] = "";
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["FRECU"] = 0;
                                    RSel["DIASTRA"] = 0;
                                    RSel["CONTRATO"] = "";
                                    RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    RSel["IB"] = rg[0]["IB"].ToString().Trim();
                                    RSel["NUM_ITEM"] = 1;
                                    RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["KG45"] = 0;
                                    RSel["KG100"] = 0;
                                    RSel["KG500"] = 0;
                                    RSel["KG1000"] = 0;
                                    RSel["KG300"] = 0;
                                    RSel["CKG45"] = 0;
                                    RSel["CKG100"] = 0;
                                    RSel["CKG300"] = 0;
                                    RSel["CKG500"] = 0;
                                    RSel["CKG1000"] = 0;
                                    RSel["CMINIMA"] = wMargenMin;
                                    RSel["MINIMA"] = wminima + wMargenMin;
                                    RSel["COSTO_VR"] = 0;
                                    RSel["COSTO_PC"] = 0;
                                    RSel["VENTA_VR"] = wValor + wMargenVlr;
                                    RSel["VENTA_PC"] = 0;
                                    RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                                    DtSeleccionAE.Rows.Add(RSel);
                                    Session["DtSeleccionAE"] = DtSeleccionAE;

                                }
                                foreach (GridViewRow row in GrdCgOpcionalesAdu.Rows)
                                {
                                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                    DataRow[] rg = DtAdicionalesADUFOPC.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                    System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                    System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMAADUANA");
                                    System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                    System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTADUANA");
                                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                    string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                                    decimal wminima = Convert.ToDecimal(minima.Text);
                                    decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                    decimal wValor = Convert.ToDecimal(Valor.Text);
                                    decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAdOpc");
                                    if (wchkSel.Checked == true)
                                    {
                                        DataRow RSel = DtSeleccionAE.NewRow();

                                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                        RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();

                                        string[] xori = cboCiuOrigen.Text.Split('-');
                                        string[] xdes = cboCiuDestino.Text.Split('-');
                                        RSel["AER_ORI"] = "";
                                        RSel["AER_DES"] = "";

                                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                        RSel["AERO"] = "";
                                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                        RSel["CONTRATO"] = "ADU";
                                        RSel["RECARGO_AGENTE"] = wValor + wMargenVlr;
                                        RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                                        RSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                        RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                        RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                        if (wcomenta != observa.Text.Trim())
                                            RSel["COMENTARIO"] = observa.Text.Trim().ToUpper();
                                        else
                                            RSel["COMENTARIO"] = rg[0]["COMENTARIO"].ToString().Trim();

                                        RSel["COMODITY"] = "";
                                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                        RSel["FRECU"] = 0;
                                        RSel["DIASTRA"] = 0;
                                        RSel["CONTRATO"] = "";
                                        RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                        RSel["IB"] = rg[0]["IB"].ToString().Trim();
                                        RSel["NUM_ITEM"] = 1;
                                        RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                        RSel["KG45"] = 0;
                                        RSel["KG100"] = 0;
                                        RSel["KG500"] = 0;
                                        RSel["KG1000"] = 0;
                                        RSel["KG300"] = 0;
                                        RSel["CKG45"] = 0;
                                        RSel["CKG100"] = 0;
                                        RSel["CKG300"] = 0;
                                        RSel["CKG500"] = 0;
                                        RSel["CKG1000"] = 0;
                                        RSel["CMINIMA"] = wMargenMin;
                                        RSel["MINIMA"] = wminima + wMargenMin;
                                        RSel["COSTO_VR"] = 0;
                                        RSel["COSTO_PC"] = 0;
                                        RSel["VENTA_VR"] = wValor + wMargenVlr;
                                        RSel["VENTA_PC"] = 0;
                                        RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                                        DtSeleccionAE.Rows.Add(RSel);
                                        Session["DtSeleccionAE"] = DtSeleccionAE;
                                    }
                                }
                            }
                            break;
                        case "TT":
                            XXModal.Value = "TT";
                            break;

                    }

                    //nro_cotizacion = (string)Session["nro_cotizacion"];
                    //ImprimeCotizacion(nro_cotizacion, wmod);
                    ImprimeCotizacion("00", wmod);
                    RadTabStrip1.Tabs[8].Selected = true;
                    RadMultiPage1.SelectedIndex = 8;
                    RadTabStrip1.Tabs[8].Visible = true;
                    ActualizaSeleccionAduana();
                }
            }
        }


        protected void PageView7_PreRender(object sender, EventArgs e)
        {

            if (Session["DtSeguro"] == null)
            {
                string strSQL = "", ImpExp = "";

                ImpExp = "1";
                DtSeguro = GetData("SELECT * FROM TARIFA_SEGURO WHERE 1 = 2");
                strSQL = "Exec sp_busca_valor_MTSeguro '06'," + ImpExp;

                DtSeguro = GetData(strSQL);
                if (DtSeguro.Rows.Count > 0)
                {
                    GrvSeguro.DataSource = DtSeguro;
                    GrvSeguro.DataBind();
                    Session["DtSeguro"] = DtSeguro;
                }
                else
                {
                    RadNotificationMensajes.Show("No se encontraron tarifas con estos requerimientos");
                }
            }
            //else
            //{
            //    DtSeguro = (DataTable)Session["DtSeguro"];
            //    GrvSeguro.DataSource = DtSeguro;
            //    GrvSeguro.DataBind();
            //    foreach (GridViewRow row in GrvSeguro.Rows)
            //    {
            //        //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
            //        System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
            //        DataRow[] rg = DtSeguro.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
            //        System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelSG");
            //        if (rg.Length > 0)
            //        {
            //            wchkSel.Checked = true;
            //        }
            //    }
                
            //}
        }

        protected void ActualizaSeleccionAduana()
        {
            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
            }
            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
            }
            foreach (GridViewRow row in GrvAduana.Rows)
            {
                //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAd");
                if (DtSeleccionFCL != null)
                {
                    if (DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] rgF = DtSeleccionFCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgF.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
                if (DtSeleccionLCL != null)
                {
                    if (DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] rgL = DtSeleccionLCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgL.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }

                if (DtSeleccionAE != null)
                {
                    if (DtSeleccionAE.Rows.Count > 0)
                    {
                        DataRow[] rgL = DtSeleccionAE.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgL.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
            }


            foreach (GridViewRow row in GrdCgOpcionalesAdu.Rows)
            {
                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAdOpc");
                if (DtSeleccionFCL != null)
                {
                    if (DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] rgF = DtSeleccionFCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgF.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
                if (DtSeleccionLCL != null)
                {
                    if (DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] rgL = DtSeleccionLCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgL.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
            }
        }

        protected void ActualizaSeleccionSeguro()
        {
            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
            }
            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
            }
            foreach (GridViewRow row in GrvSeguro.Rows)
            {
                //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelSG");
                if (DtSeleccionFCL != null)
                {
                    if (DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] rgF = DtSeleccionFCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgF.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
                if (DtSeleccionLCL != null)
                {
                    if (DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] rgL = DtSeleccionLCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgL.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }

                if (DtSeleccionAE != null)
                { 
                    if (DtSeleccionAE.Rows.Count > 0)
                    {
                        DataRow[] rgL = DtSeleccionAE.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgL.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
            }
        }
 
        protected void btnVP_Click(object sender, EventArgs e)
        {
            RadTabStrip1.Tabs[8].Selected = true;
            RadTabStrip1.Tabs[8].DataBind();
        }

        protected void PageView6_PreRender(object sender, EventArgs e)
        {
 
        }

        protected void Unnamed_DataBinding(object sender, EventArgs e)
        {
            string strSQL = "", ImpExp = "", strSQL0 = "", strSQL1 = "";
            if (Session["DtAduana"] != null)
            {
                DtAduana = (DataTable)Session["DtAduana"];
                DtAdicionalesADUFOPC = (DataTable)Session["DtAdicionalesADUFOPC"];
                DtAdicionalesADUFIJOS = (DataTable)Session["DtAdicionalesADUFIJOS"];

                GrdCgOpcionalesAdu.DataSource = DtAdicionalesADUFOPC;
                GrdCgOpcionalesAdu.DataBind();

                GrdCgFijosAdu.DataSource = DtAdicionalesADUFIJOS;
                GrdCgFijosAdu.DataBind();
                ActualizaSeleccionAduana();
            }
            else
            {
                if (cboInbound.SelectedValue != null && cboInbound.SelectedValue != "")
                {
                    ImpExp = cboInbound.SelectedValue.Trim();
                    cboImpoExpoAduana.SelectedValue = ImpExp;
                }
                if (cboImpoExpoLCL.SelectedValue != null && cboImpoExpoLCL.SelectedValue != "")
                {
                    ImpExp = cboImpoExpoLCL.SelectedValue.Trim();
                    cboImpoExpoAduana.SelectedValue = ImpExp;
                }

                if (cboImpoExpoAduana.SelectedValue != null && cboImpoExpoAduana.SelectedValue != "")
                {
                    DtAduana.Clear();
                    DtAdicionalesADUFIJOS.Clear();
                    DtAdicionalesADUFOPC.Clear();

                    ImpExp = cboImpoExpoAduana.SelectedValue.Trim();

                    switch (ImpExp)
                    {
                        case "1":
                            DtAduana = GetData("SELECT * FROM TARIFA_ADUANA WHERE 1 = 2");
                            strSQL = "Exec sp_busca_valor_Aduana '08'," + ImpExp + ",2";
                            strSQL0 = "Exec sp_busca_valor_Aduana '08'," + ImpExp + ",0";
                            strSQL1 = "Exec sp_busca_valor_Aduana '08'," + ImpExp + ",1";
                            break;
                        case "0":
                            DtAduana = GetData("SELECT * FROM TARIFA_ADUANA WHERE 1 = 2");
                            strSQL = "Exec sp_busca_valor_Aduana '10'," + ImpExp + ",2";
                            strSQL0 = "Exec sp_busca_valor_Aduana '10'," + ImpExp + ",0";
                            strSQL1 = "Exec sp_busca_valor_Aduana '10'," + ImpExp + ",1";
                            break;

                    }

                    DtAduana = GetData(strSQL);
                    if (DtAduana.Rows.Count > 0)
                    {
                        lblAdCargosFijos.Visible = true;
                        lblAdCargosOpc.Visible = true;
                        GrvAduana.DataSource = DtAduana;
                        GrvAduana.DataBind();
                        Session["DtAduana"] = DtAduana;

                        DtAdicionalesADUFOPC = GetData(strSQL0);
                        GrdCgOpcionalesAdu.DataSource = DtAdicionalesADUFOPC;
                        GrdCgOpcionalesAdu.DataBind();
                        Session["DtAdicionalesADUFOPC"] = DtAdicionalesADUFOPC;

                        DtAdicionalesADUFIJOS = GetData(strSQL1);
                        GrdCgFijosAdu.DataSource = DtAdicionalesADUFIJOS;
                        GrdCgFijosAdu.DataBind();
                        Session["DtAdicionalesADUFIJOS"] = DtAdicionalesADUFIJOS;

                        ActualizaSeleccionAduana();

                    }
                    else
                    {
                        RadNotificationMensajes.Show("No se encontraron tarifas con estos requerimientos");
                    }
                }
            }
        }

        protected void btnVPreviaTT_Click(object sender, EventArgs e)
        {
            int continua = 1;
            //foreach (GridViewRow rw in GrdValorTT.Rows)
            //{
            //    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)rw.FindControl("SelTT");
            //    if (wchkSel.Checked == true)
            //        continua = 1;
            //}

            if (continua == 1)
            {
                DtValor_TT = (DataTable)Session["DtValor_TT"];
                DtAdicionalesTRTFIJOS = (DataTable)Session["DtAdicionalesTRTFIJOS"];
                DtAdicionalesTRTFOPC = (DataTable)Session["DtAdicionalesTRTFOPC"];

                if (DtValor_TT.Rows.Count > 0 || DtAdicionalesTRTFIJOS.Rows.Count > 0 || DtAdicionalesTRTFOPC.Rows.Count > 0) 
                {
                    string wmod = "";
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        wmod = "FCL";
                    }

                    if (Session["DtSeleccionLCL"] != null)
                    {
                        DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                        wmod = "LCL";
                    }

                    if (Session["DtSeleccionAE"] != null)
                    {
                        DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                        wmod = "AE";
                    }
                    

                    //************************************************************

                    if (DtSeleccionFCL != null)
                    {
                        if (DtSeleccionFCL.Rows.Count > 0)
                        {
                            DataRow[] rd = DtSeleccionFCL.Select("CODIGOGP='07'", "");
                            if (rd.Length>0)
                            {
                                foreach (DataRow wrd in rd)
                                {
                                    wrd.Delete();
                                }
                            }

                        }
                    }

                    if (DtSeleccionLCL != null)
                    {
                        if (DtSeleccionLCL.Rows.Count > 0)
                        {
                            foreach (DataRow rd in DtSeleccionLCL.Rows)
                            {
                                if (rd["CODIGOGP"].ToString().Trim() == "07")
                                {
                                    DtSeleccionLCL.Rows.Remove(rd);
                                }
                            }
                        }
                    }

                    if (DtSeleccionAE != null)
                    {
                        foreach (DataRow rd in DtSeleccionAE.Rows)
                        {
                            if (rd["CODIGOGP"].ToString().Trim() == "07")
                            {
                                DtSeleccionAE.Rows.Remove(rd);
                            }
                        }
                    }

                    if (Session["DtSeleccionFCL"] == null && Session["DtSeleccionLCL"] == null && Session["DtSeleccionAE"] == null)
                    {
                        wmod = "FCL";
                        tipoCotizacion = "T";
                        Session["tipoCotizacion"] = tipoCotizacion;

                        if (DtSeleccionFCL.Rows.Count == 0)
                        {
                            DtSeleccionFCL = DtValor_MT.Copy();
                            DtSeleccionFCL.Clear();


                            Session["DtULSHandling"] = null;
                            DtULSHandling.Clear();

                            if (Session["DtULSHandling"] == null)
                            {
                                string strSQL = "", ImpExp = "";

                                ImpExp = "1";
                                strSQL = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'" + wmod + "',''";

                                DtULSHandling = GetData(strSQL);
                                if (DtULSHandling.Rows.Count > 0)
                                {
                                    GrvULSh.DataSource = DtULSHandling;
                                    GrvULSh.DataBind();

                                    if (GrvULSh.Rows.Count > 0)
                                    {
                                        foreach (GridViewRow wrow in GrvULSh.Rows)
                                        {
                                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                            System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                            if (wvalor == 0)
                                            {
                                                CMINIMA.ReadOnly = true;
                                            }

                                            wdrop.Items.Add(new ListItem("EMBARQUE"));

                                        }
                                    }
                                    Session["DtULSHandling"] = DtULSHandling;
                                }

                            }
                        }
                    }

                    foreach (GridViewRow rw in GrdValorTT.Rows)
                    {
                        System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)rw.FindControl("SelTT");
                        if (wchkSel.Checked == true)
                        {
                            System.Web.UI.WebControls.TextBox Numero = (System.Web.UI.WebControls.TextBox)rw.FindControl("txtNUMERO_CT");
                            System.Web.UI.WebControls.TextBox TxtNumero = (System.Web.UI.WebControls.TextBox)rw.FindControl("txtPESO");
                            System.Web.UI.WebControls.TextBox valMrg = (System.Web.UI.WebControls.TextBox)rw.FindControl("txtMARGEN_SUGERIDO");
                            decimal wvalmrg = Convert.ToDecimal(valMrg.Text); 
                            string wnumero = Numero.Text.Trim();
                            DataRow[] rg = DtValor_TT.Select("NUMERO_CT ='" + wnumero + "'", "");
                            switch (wmod)
                            {
                                case "FCL":

                                    XXModal.Value = "FCL";
                                    DataRow RSel = DtSeleccionFCL.NewRow();
                                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();

                                    if (cboOrigenT.SelectedValue != null)
                                        RSel["PTO_ORI"] = cboOrigenT.Text.Trim();
                                    else
                                        RSel["PTO_ORI"] = "";
                                    if (cboDestinoT.SelectedValue != null)
                                        RSel["PTO_DES"] = cboDestinoT.Text.Trim();
                                    else
                                        RSel["PTO_DES"] = "";

                                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    RSel["LINEA"] = "";     // rg[0]["LINEA"].ToString().Trim();
                                    RSel["VALOR"] = Convert.ToDecimal(rg[0]["TARIFA"]) + wvalmrg;
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    string tipocntr = rg[0]["TAMANO"].ToString().Trim();
                                    string cobropor = "";
                                    if (tipocntr == "LTL")
                                    {
                                        cobropor = "LTL";
                                    }
                                    else
                                    {
                                        cobropor = "CNTR " + rg[0]["TAMANO"].ToString().Trim();
                                    }
                                    RSel["TIPOCNTR"] = cobropor;
                                    RSel["NUM_ITEM"] = 1;
                                    RSel["FECHAV"] = rg[0]["F_VALIDA"].ToString().Trim();
                                    RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    RSel["DIAS_LIBRES_20"] = 0;
                                    RSel["DIAS_LIBRES_40"] = 0;
                                    RSel["OBSERVA"] = rg[0]["NOTA"].ToString().Trim();
                                    RSel["COMENTARIOS"] = "";
                                    RSel["CONTRATO"] = rg[0]["MODO"].ToString().Trim();
                                    RSel["COMODITY"] = "";
                                    RSel["COBRO"] = " HASTA " + Convert.ToInt32(rg[0]["PESO_HAST"]).ToString() + " TONS.";
                                    RSel["FRECU"] = rg[0]["TIPO"].ToString().Trim(); 
                                    RSel["DIASTRA"] = Convert.ToInt32(rg[0]["PESO_HAST"]);
                                    RSel["COSTO1"] = 0;
                                    RSel["CMINIMA"] = 0;
                                    RSel["MINIMA"] = 0;
                                    RSel["SELEC1"] = 0;
                                    RSel["BL"] = 0;
                                    RSel["MARGEN_UT"] = wvalmrg;
                                    RSel["PROFIT_AGT"] = 0;
                                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                                    RSel["DLIBRES_VENTA"] = 0;

                                    DtSeleccionFCL.Rows.Add(RSel);
                                    Session["DtSeleccionFCL"] = DtSeleccionFCL;
                                    break;
                                case "LCL":

                                    XXModal.Value = "LCL";

                                    DataRow wRSel = DtSeleccionLCL.NewRow();
                                    wRSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    wRSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    wRSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    wRSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();

                                    if (cboOrigenT.SelectedValue != null)
                                        wRSel["PTO_ORI"] = cboOrigenT.Text.Trim();
                                    else
                                        wRSel["PTO_ORI"] = "";
                                    if (cboDestinoT.SelectedValue != null)
                                        wRSel["PTO_DES"] = cboDestinoT.Text.Trim();
                                    else
                                        wRSel["PTO_DES"] = "";

                                    wRSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    wRSel["LINEA"] = "";
                                    wRSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    wRSel["MINIMA"] = 0;
                                    wRSel["W5_TON8"] = Convert.ToDecimal(rg[0]["TARIFA"]) + wvalmrg;
                                    wRSel["W6_TON14"] = 0;
                                    wRSel["WT_MAYOR_14"] = 0;
                                    wRSel["IMO_VALOR"] = 0;
                                    wRSel["RECARGO_AGENTE"] = 0;
                                    wRSel["MARGEN_SUGERIDO"] = wvalmrg;
                                    wRSel["F_VALIDA"] = rg[0]["F_VALIDA"].ToString().Trim();
                                    wRSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    wRSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    wRSel["NUM_ITEM"] = 1;
                                    wRSel["BL"] = 0;
                                    wRSel["COMODITY"] = "";
                                    wRSel["OBSERVA"] = rg[0]["NOTA"].ToString().Trim();
                                    wRSel["COMENTARIOS"] = "";
                                    wRSel["FRECU"] = rg[0]["TIPO"].ToString().Trim();
                                    wRSel["DIASTRA"] = Convert.ToInt32(rg[0]["PESO_HAST"]);
                                    wRSel["CONTRATO"] = rg[0]["MODO"].ToString().Trim(); 
                                    wRSel["IB"] = 1;
                                    wRSel["COBRO_POR"] = cboTamCntr.SelectedValue.Trim() + " HASTA " + Convert.ToInt32(rg[0]["PESO_HAST"]).ToString() + " TONS.";
                                    wRSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                                    wRSel["CT_MINIMA_58"] = 0;
                                    wRSel["CT_MINIMA_614"] = 0;
                                    wRSel["CT_MINIMA_MY614"] = 0;
                                    wRSel["IMO_MINIMA"] = 0;
                                    wRSel["CMINIMA"] = 0;

                                    DtSeleccionLCL.Rows.Add(wRSel);
                                    Session["DtSeleccionLCL"] = DtSeleccionLCL;
                                    break;
                                case "BB":
                                    XXModal.Value = "BB";
                                    break;
                                case "AE":
                                    XXModal.Value = "AE";

                                    DataRow ARSel = DtSeleccionAE.NewRow();
                                    ARSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    ARSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    ARSel["AER_ORI"] = rg[0]["ORIGEN"].ToString().Trim();
                                    ARSel["AER_DES"] = rg[0]["DESTINO"].ToString().Trim();
                                    ARSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    ARSel["AERO"] = cboProvTerrt.SelectedValue.Trim();
                                    ARSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();

                                    string wtipocntr = rg[0]["TAMANO"].ToString().Trim();
                                    string wcobropor = "";
                                    if (wtipocntr == "LTL")
                                    {
                                        wcobropor = "LTL";
                                    }
                                    else
                                    {
                                        wcobropor = "CNTR " + rg[0]["TAMANO"].ToString().Trim();
                                    }

                                    ARSel["CONTRATO"] = wcobropor;
                                    ARSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["TARIFA"]) + wvalmrg;
                                    ARSel["MARGEN_SUGERIDO"] = wvalmrg;
                                    ARSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"]);
                                    ARSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                    ARSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    ARSel["OBSERVA"] = rg[0]["NOTA"].ToString().Trim();
                                    ARSel["COMENTARIO"] = "";     // Notas del cliente
                                    ARSel["COMODITY"] = "";
                                    ARSel["FRECU"] = rg[0]["TIPO"].ToString().Trim();
                                    ARSel["DIASTRA"] = Convert.ToInt32(rg[0]["PESO_HAST"]);
                                    ARSel["CONTRATO"] = "";
                                    ARSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                                    ARSel["IB"] = Convert.ToInt32(cboInbOutAereo.SelectedValue);
                                    ARSel["NUM_ITEM"] = 1;
                                    ARSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    ARSel["KG45"] = 0;
                                    ARSel["KG100"] = 0;
                                    ARSel["KG500"] = 0;
                                    ARSel["KG1000"] = 0;
                                    ARSel["KG300"] = 0;
                                    ARSel["CKG45"] = 0;
                                    ARSel["CKG100"] = 0;
                                    ARSel["CKG300"] = 0;
                                    ARSel["CKG500"] = 0;
                                    ARSel["CKG1000"] = 0;
                                    ARSel["CMINIMA"] = 0;
                                    ARSel["MINIMA"] = 0;
                                    ARSel["COSTO_VR"] = 0;
                                    ARSel["COSTO_PC"] = 0;
                                    ARSel["VENTA_VR"] = 0;
                                    ARSel["VENTA_PC"] = 0;
                                    ARSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString() + " - HASTA " + Convert.ToInt32(rg[0]["PESO_HAST"]).ToString() + " TONS.";
                                    ARSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                                    DtSeleccionAE.Rows.Add(ARSel);
                                    Session["DtSeleccionAE"] = DtSeleccionAE;

                                    break;
                                case "TT":
                                    XXModal.Value = "TT";
                                    break;

                            }
                        }
                    }

                    if (continua == 1)
                    {
                        if (GrdTerrestreFijo.Rows.Count > 0)
                        {
                            foreach (GridViewRow rw in GrdTerrestreFijo.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)rw.FindControl("txtNUMERO_CT");
                                System.Web.UI.WebControls.TextBox valMrg = (System.Web.UI.WebControls.TextBox)rw.FindControl("txtMARGEN_UTTERR");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)rw.FindControl("txtNotas");
                                
                                decimal wvalmrg = Convert.ToDecimal(valMrg.Text);

                                DataRow[] rg = DtAdicionalesTRTFIJOS.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                                string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                                if (rg.Length > 0)
                                {
                                    switch (wmod)
                                    {
                                        case "FCL":
                                            
                                            DataRow RSel = DtSeleccionFCL.NewRow();
                                            RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                            RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                            RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                                            RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                                            RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                            RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                                            RSel["VALOR"] = Convert.ToDecimal(rg[0]["VALOR"]) + wvalmrg;                                // rg[0]["VALOR"].ToString().Trim();
                                            RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                            RSel["TIPOCNTR"] = rg[0]["TIPOCNTR"].ToString().Trim();

                                            if (wcomenta != observa.Text.Trim())
                                                RSel["COMENTARIOS"] = observa.Text.Trim().ToUpper();
                                            else
                                                RSel["COMENTARIOS"] = rg[0]["COMENTARIO"].ToString().Trim();

                                            RSel["NUM_ITEM"] = 1;
                                            RSel["FECHAV"] = rg[0]["FECHAV"].ToString().Trim();
                                            RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                            RSel["DIAS_LIBRES_20"] = rg[0]["DIAS_LIBRES_20"].ToString().Trim();
                                            RSel["DIAS_LIBRES_40"] = rg[0]["DIAS_LIBRES_40"].ToString().Trim();
                                            RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                                            RSel["CODIGOGP"] = "07";
                                            RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                                            RSel["COMODITY"] = rg[0]["COMODITY"].ToString().Trim();
                                            RSel["COBRO"] = rg[0]["COBRO_POR"].ToString().Trim();
                                            RSel["FRECU"] = "0";
                                            RSel["DIASTRA"] = Convert.ToInt32(0);
                                            RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                            RSel["COSTO1"] = 0;
                                            RSel["CMINIMA"] = 0;
                                            RSel["MINIMA"] = 0;
                                            RSel["SELEC1"] = 0;
                                            RSel["BL"] = 0;
                                            RSel["MARGEN_UT"] = wvalmrg;
                                            RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                                            RSel["CARGO_FIJO"] = 1;
                                            RSel["DLIBRES_VENTA"] = 0;

                                            DtSeleccionFCL.Rows.Add(RSel);
                                            Session["DtSeleccionFCL"] = DtSeleccionFCL;
                                            break;

                                        case "LCL":

                                            DataRow wRSel = DtSeleccionLCL.NewRow();
                                            wRSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                            wRSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                            wRSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                                            wRSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                                            wRSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                            wRSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                                            wRSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["VALOR"]) + wvalmrg;
                                            wRSel["MARGEN_SUGERIDO"] = wvalmrg;
                                            wRSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                            wRSel["MINIMA"] = 0;
                                            wRSel["CMINIMA"] = 0;
                                            wRSel["W5_TON8"] = 0;
                                            wRSel["W6_TON14"] = 0;
                                            wRSel["WT_MAYOR_14"] = 0;
                                            wRSel["IMO_VALOR"] = 0;
                                            wRSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                                            wRSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                                            wRSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["FECHAV"]);
                                            wRSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                                            wRSel["CODIGOGP"] = "07";
                                            wRSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                            wRSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                            if (wcomenta != observa.Text.Trim())
                                                wRSel["COMENTARIOS"] = observa.Text.Trim().ToUpper();
                                            else
                                                wRSel["COMENTARIOS"] = rg[0]["COMENTARIO"].ToString().Trim();

                                            wRSel["CT_MINIMA_58"] = 0;
                                            wRSel["CT_MINIMA_614"] = 0;
                                            wRSel["CT_MINIMA_MY614"] = 0;
                                            wRSel["IMO_MINIMA"] = 0;
                                            wRSel["BL"] = 0;
                                            wRSel["COMODITY"] = "";
                                            wRSel["FRECU"] = 0;
                                            wRSel["DIASTRA"] = 0;
                                            wRSel["CONTRATO"] = "";
                                            wRSel["IB"] = 1;
                                            wRSel["NUM_ITEM"] = 1;
                                            wRSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                            wRSel["CARGO_FIJO"] = 1;

                                            DtSeleccionLCL.Rows.Add(wRSel);
                                            Session["DtSeleccionLCL"] = DtSeleccionLCL;
                                            break;
                                    }

                                }
                            }
                        }
                        if (GrdTerrestreOpc.Rows.Count > 0)
                        {
                            foreach (GridViewRow rw in GrdTerrestreOpc.Rows)
                            {
                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)rw.FindControl("SelTTOpc");
                                //if (wchkSel.Checked == true)
                                //{
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)rw.FindControl("txtNUMERO_CT");
                                System.Web.UI.WebControls.TextBox valMrg = (System.Web.UI.WebControls.TextBox)rw.FindControl("txtMARGEN_UTTERR");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)rw.FindControl("txtNotas");

                                decimal wvalmrg = Convert.ToDecimal(valMrg.Text);

                                DataRow[] rg = DtAdicionalesTRTFOPC.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                                string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                                if (rg.Length > 0)
                                    {
                                        switch (wmod)
                                        {
                                            case "FCL":

                                                DataRow RSel = DtSeleccionFCL.NewRow();
                                                RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                                RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                                RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                                                RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                                                RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                                RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                                                RSel["VALOR"] = Convert.ToDecimal(rg[0]["VALOR"]) + wvalmrg;                                // rg[0]["VALOR"].ToString().Trim();
                                                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                                RSel["TIPOCNTR"] = rg[0]["TIPOCNTR"].ToString().Trim();

                                                RSel["NUM_ITEM"] = 1;
                                                RSel["FECHAV"] = rg[0]["FECHAV"].ToString().Trim();
                                                RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                                RSel["DIAS_LIBRES_20"] = rg[0]["DIAS_LIBRES_20"].ToString().Trim();
                                                RSel["DIAS_LIBRES_40"] = rg[0]["DIAS_LIBRES_40"].ToString().Trim();
                                                RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                                if (wcomenta != observa.Text.Trim())
                                                    RSel["COMENTARIOS"] = observa.Text.Trim().ToUpper();
                                                else
                                                    RSel["COMENTARIOS"] = rg[0]["COMENTARIO"].ToString().Trim();

                                                RSel["CODIGOGP"] = "07";
                                                RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                                                RSel["COMODITY"] = rg[0]["COMODITY"].ToString().Trim();
                                                RSel["COBRO"] = rg[0]["COBRO_POR"].ToString().Trim();
                                                RSel["FRECU"] = "0";
                                                RSel["DIASTRA"] = Convert.ToInt32(0);
                                                RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                                RSel["COSTO1"] = 0;
                                                RSel["CMINIMA"] = 0;
                                                RSel["MINIMA"] = 0;
                                                RSel["SELEC1"] = 0;
                                                RSel["BL"] = 0;
                                                RSel["MARGEN_UT"] = wvalmrg;
                                                RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                                                RSel["CARGO_FIJO"] = 0;
                                                RSel["DLIBRES_VENTA"] = 0;

                                            DtSeleccionFCL.Rows.Add(RSel);
                                                Session["DtSeleccionFCL"] = DtSeleccionFCL;
                                                break;

                                            case "LCL":

                                                DataRow wRSel = DtSeleccionLCL.NewRow();
                                                wRSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                                wRSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                                wRSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                                                wRSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                                                wRSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                                wRSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                                                wRSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["VALOR"]) + wvalmrg;
                                                wRSel["MARGEN_SUGERIDO"] = wvalmrg;
                                                wRSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                                wRSel["MINIMA"] = 0;
                                                wRSel["CMINIMA"] = 0;
                                                wRSel["W5_TON8"] = 0;
                                                wRSel["W6_TON14"] = 0;
                                                wRSel["WT_MAYOR_14"] = 0;
                                                wRSel["IMO_VALOR"] = 0;
                                                wRSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                                                wRSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                                                wRSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["FECHAV"]);
                                                wRSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                                                wRSel["CODIGOGP"] = "07";
                                                wRSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                                wRSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();

                                                if (wcomenta != observa.Text.Trim())
                                                    wRSel["COMENTARIOS"] = observa.Text.Trim().ToUpper();
                                                else
                                                    wRSel["COMENTARIOS"] = rg[0]["COMENTARIO"].ToString().Trim();

                                                wRSel["CT_MINIMA_58"] = 0;
                                                wRSel["CT_MINIMA_614"] = 0;
                                                wRSel["CT_MINIMA_MY614"] = 0;
                                                wRSel["IMO_MINIMA"] = 0;
                                                wRSel["BL"] = 0;
                                                wRSel["COMODITY"] = "";
                                                wRSel["FRECU"] = 0;
                                                wRSel["DIASTRA"] = 0;
                                                wRSel["CONTRATO"] = "";
                                                wRSel["IB"] = 1;
                                                wRSel["NUM_ITEM"] = 1;
                                                wRSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                                wRSel["CARGO_FIJO"] = 0;

                                                DtSeleccionLCL.Rows.Add(wRSel);
                                                Session["DtSeleccionLCL"] = DtSeleccionLCL;
                                                break;
                                        }

                                    }
                                //}
                            }
                        }
                    }

                    //nro_cotizacion = (string)Session["nro_cotizacion"];
                    //ImprimeCotizacion(nro_cotizacion, wmod);
                    ImprimeCotizacion("00", wmod);
                    RadTabStrip1.Tabs[8].Selected = true;
                    RadMultiPage1.SelectedIndex = 8;
                    RadTabStrip1.Tabs[8].Visible = true;
                    ActualizaSeleccionSeguro();
                }
            }
        }


        protected void chkHeadTT_CheckedChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in GrdValorTT.Rows)
            {
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelTT");
                if (wchkSel.Checked == true)
                {
                    wchkSel.Checked = false;
                }
                else
                {
                    wchkSel.Checked = true;
                }
            }
        }

        protected void cboOrigenT_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if(cboOrigenT.SelectedValue != null && cboOrigenT.SelectedValue!= "")
            {
                if(cboModalidadT.SelectedValue == "URB")
                {
                    string sqlSelectCommandC = "SELECT rtrim(codigo) AS CODIGO, RTRIM(DESCRIPC)+','+RTRIM(PAIS) AS NOMBRE FROM CIUDAD WHERE CODIGO = '"+ cboOrigenT.SelectedValue.Trim() + "'";
                    DataTable DTExterna = new DataTable();
                    DTExterna = GetData(sqlSelectCommandC);
                    cboDestinoT.DataSource = DTExterna;
                    cboDestinoT.DataTextField = "NOMBRE";
                    cboDestinoT.DataValueField = "CODIGO";
                    cboDestinoT.SelectedValue = cboOrigenT.SelectedValue.Trim();
                    cboDestinoT.DataBind();
                }
            }
        }


        protected void btnVistaPreviaULSh_Click(object sender, EventArgs e)
        {

            if (Session["DtULSHandling"] != null)
            {
                DtULSHandling = (DataTable)Session["DtULSHandling"];

                string worigen = "", wdestino = "";

                if (DtULSHandling.Rows.Count > 0)
                {
                    string wmod = "";
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        wmod = "FCL";
                    }

                    if (Session["DtSeleccionLCL"] != null)
                    {
                        DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                        wmod = "LCL";
                    }

                    if (Session["DtSeleccionAE"] != null)
                    {
                        DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                        wmod = "AE";
                    }

                    if (DtSeleccionFCL != null && DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] Drg = DtSeleccionFCL.Select("CODIGOGP='02'", "");
                        foreach (DataRow rg in Drg)
                        {
                            rg.Delete();
                        }
                        DtSeleccionFCL.AcceptChanges();
                    }

                    if (DtSeleccionLCL != null && DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] Drg = DtSeleccionLCL.Select("CODIGOGP='02'", "");
                        foreach (DataRow rg in Drg)
                        {
                            rg.Delete();
                        }
                        DtSeleccionFCL.AcceptChanges();
                    }


                    if (DtSeleccionAE != null && DtSeleccionAE.Rows.Count > 0)
                    {
                        DataRow[] Drg = DtSeleccionAE.Select("CODIGOGP='02'", "");
                        foreach (DataRow rg in Drg)
                        {
                            rg.Delete();
                        }
                        DtSeleccionFCL.AcceptChanges();
                    }


                    if (Session["DtSeleccionFCL"] == null && Session["DtSeleccionLCL"] == null && Session["DtSeleccionAE"] == null)
                    {
                        wmod = "FCL";
                        DtValor_MT = (DataTable)Session["DtValor_MT"];
                        DtSeleccionFCL = DtValor_MT.Copy();
                    }

                    switch (wmod)
                    {
                        case "FCL":

                            XXModal.Value = "FCL";

                            foreach (GridViewRow row in GrvULSh.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] rg = DtULSHandling.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                                System.Web.UI.WebControls.DropDownList wcobrop = (System.Web.UI.WebControls.DropDownList)row.FindControl("drpCobropor");

                                decimal wminima = Convert.ToDecimal(minima.Text);
                                decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelulH");
                                if (wchkSel.Checked == true)
                                {

                                    DataRow RSel = DtSeleccionFCL.NewRow();
                                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();

                                    if (cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "")
                                        RSel["PTO_ORI"] = cboPtoOrigen.Text.Trim();
                                    else
                                        RSel["PTO_ORI"] = "";
                                    if (cboPtoDestino.SelectedValue != null && cboPtoDestino.SelectedValue != "")
                                        RSel["PTO_DES"] = cboPtoDestino.Text.Trim();
                                    else
                                        RSel["PTO_DES"] = "";

                                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    RSel["LINEA"] = "";     // rg[0]["LINEA"].ToString().Trim();
                                    RSel["VALOR"] = wValor + wMargenVlr;
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["TIPOCNTR"] = "";
                                    RSel["NUM_ITEM"] = 1;
                                    RSel["FECHAV"] = rg[0]["FECHAV"].ToString().Trim();
                                    RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    RSel["DIAS_LIBRES_20"] = 0;
                                    RSel["DIAS_LIBRES_40"] = 0;
                                    RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                                    RSel["CONTRATO"] = "";
                                    RSel["COMODITY"] = "";
                                    RSel["BL"] = 0;
                                    RSel["COBRO"] = wcobrop.Text;
                                    RSel["FRECU"] = "";
                                    RSel["DIASTRA"] = 0;
                                    RSel["COSTO1"] = 0;
                                    RSel["CMINIMA"] = wminima;
                                    RSel["MINIMA"] = wminima + wMargenMin;
                                    RSel["SELEC1"] = 0;
                                    RSel["MARGEN_UT"] = wMargenVlr;
                                    RSel["PROFIT_AGT"] = 0;
                                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                                    RSel["DLIBRES_VENTA"] = 0;

                                    DtSeleccionFCL.Rows.Add(RSel);
                                    Session["DtSeleccionFCL"] = DtSeleccionFCL;
                                }
                            }
                            break;

                        case "LCL":

                            XXModal.Value = "LCL";

                            foreach (GridViewRow row in GrvULSh.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] rgd = DtULSHandling.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                                System.Web.UI.WebControls.DropDownList wcobrop = (System.Web.UI.WebControls.DropDownList)row.FindControl("drpCobropor");

                                decimal wminima = Convert.ToDecimal(minima.Text);
                                decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelulH");
                                if (wchkSel.Checked == true)
                                {

                                    DataRow wRSel = DtSeleccionLCL.NewRow();
                                    wRSel["NUMERO_CT"] = rgd[0]["NUMERO_CT"].ToString().Trim();
                                    wRSel["NOMBRE"] = rgd[0]["NOMBRE"].ToString().Trim();
                                    wRSel["CODIGO"] = rgd[0]["CODIGO"].ToString().Trim();
                                    wRSel["CODIGOGP"] = rgd[0]["CODIGOGP"].ToString().Trim();

                                    if (cboPtoOrigLCL.SelectedValue != null && cboPtoOrigLCL.SelectedValue != "")
                                        wRSel["PTO_ORI"] = cboPtoOrigLCL.Text.Trim();
                                    else
                                        wRSel["PTO_ORI"] = "";
                                    if (cboPtoDestLCL.SelectedValue != null && cboPtoDestLCL.SelectedValue != "")
                                        wRSel["PTO_DES"] = cboPtoDestLCL.Text.Trim();
                                    else
                                        wRSel["PTO_DES"] = "";

                                    wRSel["AGENTE"] = rgd[0]["AGENTE"].ToString().Trim();
                                    wRSel["LINEA"] = "";
                                    wRSel["MONEDA"] = rgd[0]["MONEDA"].ToString().Trim();
                                    wRSel["MINIMA"] = wminima + wMargenMin;
                                    wRSel["CMINIMA"] = wMargenMin;
                                    wRSel["W5_TON8"] = wValor + wMargenVlr;
                                    wRSel["W6_TON14"] = 0;
                                    wRSel["WT_MAYOR_14"] = 0;
                                    wRSel["IMO_VALOR"] = 0;
                                    wRSel["RECARGO_AGENTE"] = 0;
                                    wRSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                    wRSel["F_VALIDA"] = rgd[0]["FECHAV"].ToString().Trim();
                                    wRSel["FECHA"] = rgd[0]["FECHA"].ToString().Trim();
                                    wRSel["CODIGO_CT"] = rgd[0]["NUMERO_CT"].ToString().Trim();
                                    wRSel["NUM_ITEM"] = 1;
                                    wRSel["BL"] = 0;
                                    wRSel["COMODITY"] = "";
                                    wRSel["OBSERVA"] = rgd[0]["OBSERVA"].ToString().Trim();
                                    wRSel["FRECU"] = 0;
                                    wRSel["DIASTRA"] = 0;
                                    wRSel["CONTRATO"] = "";
                                    wRSel["IB"] = Convert.ToInt32(rgd[0]["IB"]);
                                    wRSel["CT_MINIMA_58"] = 0;
                                    wRSel["CT_MINIMA_614"] = 0;
                                    wRSel["CT_MINIMA_MY614"] = 0;

                                    //wRSel["COBRO_POR"] = rgd[0]["COBRO_POR"].ToString().Trim();
                                    wRSel["COBRO_POR"] = wcobrop.Text;
                                    wRSel["CARGO_FIJO"] = Convert.ToInt32(rgd[0]["CARGO_FIJO"]);

                                    DtSeleccionLCL.Rows.Add(wRSel);
                                    Session["DtSeleccionLCL"] = DtSeleccionLCL;
                                }
                            }

                            break;
                        case "BB":
                            XXModal.Value = "BB";
                            break;
                        case "AE":
                            XXModal.Value = "AE";

                            foreach (GridViewRow row in GrvULSh.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] rg = DtULSHandling.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox minima = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox MargenMin = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                                System.Web.UI.WebControls.DropDownList wcobrop = (System.Web.UI.WebControls.DropDownList)row.FindControl("drpCobropor");

                                decimal wminima = Convert.ToDecimal(minima.Text);
                                decimal wMargenMin = Convert.ToDecimal(MargenMin.Text);
                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelulH");
                                if (wchkSel.Checked == true)
                                {


                                    DataRow RSel = DtSeleccionAE.NewRow();
                                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();

                                    string[] xori = cboCiuOrigen.Text.Split('-');
                                    string[] xdes = cboCiuDestino.Text.Split('-');
                                    if (cboCiuOrigen.SelectedValue != null && cboCiuOrigen.SelectedValue != "")
                                        RSel["AER_ORI"] = xori[0] + "-" + xori[1];
                                    else
                                        RSel["AER_ORI"] = "";
                                    if (cboCiuDestino.SelectedValue != null && cboCiuDestino.SelectedValue != "")
                                        RSel["AER_DES"] = xdes[0] + "-" + xdes[1];
                                    else
                                        RSel["AER_DES"] = "";

                                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    RSel["AERO"] = "";
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["CONTRATO"] = "ADU";
                                    RSel["RECARGO_AGENTE"] = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                                    RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["FECHAV"].ToString());
                                    RSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                                    RSel["COMODITY"] = "";
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["FRECU"] = 0;
                                    RSel["DIASTRA"] = 0;
                                    RSel["CONTRATO"] = "";
                                    RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    RSel["IB"] = rg[0]["IB"].ToString().Trim();
                                    RSel["NUM_ITEM"] = 1;
                                    RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["KG45"] = 0;
                                    RSel["KG100"] = 0;
                                    RSel["KG500"] = 0;
                                    RSel["KG1000"] = 0;
                                    RSel["KG300"] = 0;
                                    RSel["CKG45"] = 0;
                                    RSel["CKG100"] = 0;
                                    RSel["CKG300"] = 0;
                                    RSel["CKG500"] = 0;
                                    RSel["CKG1000"] = 0;
                                    RSel["CMINIMA"] = wMargenMin;
                                    RSel["MINIMA"] = wminima + wMargenMin;
                                    RSel["COSTO_VR"] = 0;
                                    RSel["COSTO_PC"] = 0;
                                    RSel["VENTA_VR"] = wValor + wMargenVlr;
                                    RSel["VENTA_PC"] = 0;
                                    //RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                                    RSel["COBRO_POR"] = wcobrop.Text;
                                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                                    DtSeleccionAE.Rows.Add(RSel);
                                    Session["DtSeleccionAE"] = DtSeleccionAE;
                                }
                            }

                            break;
                        case "TT":
                            XXModal.Value = "TT";
                            break;

                    }

                    //nro_cotizacion = (string)Session["nro_cotizacion"];
                    //ImprimeCotizacion(nro_cotizacion, wmod);
                    ImprimeCotizacion("00", wmod);
                    RadTabStrip1.Tabs[8].Selected = true;
                    RadMultiPage1.SelectedIndex = 8;
                    RadTabStrip1.Tabs[8].Visible = true;
                    ActualizaSeleccionULH();
                }
            }
        }

        protected void ActualizaSeleccionULH()
        {
            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
            }
            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
            }
            if (Session["DtSeleccionAE"] != null)
            {
                DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
            }
            foreach (GridViewRow row in GrvULSh.Rows)
            {
                //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelulH");
                if (DtSeleccionFCL != null)
                {
                    if (DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] rgF = DtSeleccionFCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgF.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
                if (DtSeleccionLCL != null)
                {
                    if (DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] rgL = DtSeleccionLCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgL.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
            }


            foreach (GridViewRow row in GrvULSh.Rows)
            {
                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelulH");
                if (DtSeleccionFCL != null)
                {
                    if (DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] rgF = DtSeleccionFCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgF.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
                if (DtSeleccionLCL != null)
                {
                    if (DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] rgL = DtSeleccionLCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgL.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
            }
        }

        protected void chkHeadulH_CheckedChanged(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.CheckBox chkSelH = (CheckBox)sender;
            foreach (GridViewRow row in GrvULSh.Rows)
            {
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelulH");
                if (wchkSel.Checked == true)
                {
                    wchkSel.Checked = false;
                }
                else
                {
                    wchkSel.Checked = true;
                }
            }

        }


        protected void cboProvAduana_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string comando = "EXEC Sp_ConsultaProveeedor_Aduana";
            DtExterna = GetData(comando);
            cboProvAduana.ClearSelection();
            cboProvAduana.Items.Clear();
            cboProvAduana.DataSource = DtExterna;
            cboProvAduana.DataTextField = "NOMBRE";
            cboProvAduana.DataValueField = "TERCERO";
            cboProvAduana.Font.Size = 8;
            cboProvAduana.Font.Name = "Tahoma";
            cboProvAduana.DataBind();
        }

        protected void cboModalidadT_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboModalidadT.SelectedValue != null && cboModalidadT.SelectedValue != "")
            {
                string comando = "EXEC Sp_ConsultaTransportador '" + cboModalidadT.SelectedValue.Trim() + "'";
                DataTable DtProv = new DataTable();
                DtProv = GetData(comando);
                if (DtProv.Rows.Count > 0)
                {
                    cboProvTerrt.DataSource = null;
                    cboProvTerrt.DataSource = DtProv;
                    cboProvTerrt.DataTextField = "NOMBRE";
                    cboProvTerrt.DataValueField = "TERCERO";
                    cboProvTerrt.Font.Name = "verdana";
                    cboProvTerrt.Font.Size = 8;
                    cboProvTerrt.DataBind();
                }
            }
        }

        protected void grdSeleccion_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                DataRow[] Dr;

                if (Session["DtSeleccionFCL"] != null)
                {
                    DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = grdSeleccion.Rows[index];

                            KeyValor = grdSeleccion.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtSeleccionFCL.Select("NUMERO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                DtSeleccionFCL.AcceptChanges();

                                Session["DtSeleccionFCL"] = DtSeleccionFCL;
                                grdSeleccion.DataSource = DtSeleccionFCL;
                                grdSeleccion.DataBind();
                            }

                            break;
 
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void btnCargosULSh_Click(object sender, EventArgs e)
        {
            if (Session["DtSeleccionFCL"] == null && Session["DtSeleccionLCL"] == null && Session["DtSeleccionAE"] == null)
            {

                DtULSHandling.Clear();
                string strSQL = "Exec sp_busca_Tarifa_ULSHandling 1,'FCL',''";

                DtULSHandling = GetData(strSQL);
                if (DtULSHandling.Rows.Count > 0)
                {
                    GrvULSh.DataSource = DtULSHandling;
                    GrvULSh.DataBind();

                    if (GrvULSh.Rows.Count > 0)
                    {
                        foreach (GridViewRow wrow in GrvULSh.Rows)
                        {
                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                            System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                            System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                            if (wvalor == 0)
                            {
                                CMINIMA.ReadOnly = true;
                            }

                            if (cNombre.Text.Trim() == "COLLECT FEE")
                            {
                                wdrop.Items.Add(new ListItem("PORCENTAJE"));
                            }
                            else
                            {
                                wdrop.Items.Add(new ListItem("BL"));
                                wdrop.Items.Add(new ListItem("CNTR"));
                                wdrop.Items.Add(new ListItem("EMBARQUE"));
                            }
                        }
                    }
                    Session["DtULSHandling"] = DtULSHandling;
                }
            }
            else
            {
                if (Session["DtSeleccionFCL"] != null)
                {

                    DtULSHandling.Clear();
                    string strSQL = "Exec sp_busca_Tarifa_ULSHandling 1,'FCL',''";

                    DtULSHandling = GetData(strSQL);
                    if (DtULSHandling.Rows.Count > 0)
                    {
                        GrvULSh.DataSource = DtULSHandling;
                        GrvULSh.DataBind();

                        if (GrvULSh.Rows.Count > 0)
                        {
                            foreach (GridViewRow wrow in GrvULSh.Rows)
                            {
                                System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                                System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                                decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                if (wvalor == 0)
                                {
                                    CMINIMA.ReadOnly = true;
                                }

                                if (cNombre.Text.Trim() == "COLLECT FEE")
                                {
                                    wdrop.Items.Add(new ListItem("PORCENTAJE"));
                                }
                                else
                                {
                                    wdrop.Items.Add(new ListItem("BL"));
                                    wdrop.Items.Add(new ListItem("CNTR"));
                                    wdrop.Items.Add(new ListItem("EMBARQUE"));
                                }
                            }
                        }
                        Session["DtULSHandling"] = DtULSHandling;
                    }
                }
                if (Session["DtSeleccionLCL"] != null)
                {

                    DtULSHandling.Clear();
                    string strSQL = "Exec sp_busca_Tarifa_ULSHandling 1,'LCL',''";

                    DtULSHandling = GetData(strSQL);
                    if (DtULSHandling.Rows.Count > 0)
                    {
                        GrvULSh.DataSource = DtULSHandling;
                        GrvULSh.DataBind();

                        if (GrvULSh.Rows.Count > 0)
                        {
                            foreach (GridViewRow wrow in GrvULSh.Rows)
                            {
                                System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                                System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                                decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                if (wvalor == 0)
                                {
                                    CMINIMA.ReadOnly = true;
                                }

                                if (cNombre.Text.Trim() == "COLLECT FEE")
                                {
                                    wdrop.Items.Add(new ListItem("PORCENTAJE"));
                                }
                                else
                                {
                                    wdrop.Items.Add(new ListItem("BL"));
                                    wdrop.Items.Add(new ListItem("CNTR"));
                                    wdrop.Items.Add(new ListItem("EMBARQUE"));
                                }
                            }
                        }
                        Session["DtULSHandling"] = DtULSHandling;
                    }
                }
                if (Session["DtSeleccionAE"] != null)
                {

                    DtULSHandling.Clear();
                    string strSQL = "Exec sp_busca_Tarifa_ULSHandling 1,'AE',''";

                    DtULSHandling = GetData(strSQL);
                    if (DtULSHandling.Rows.Count > 0)
                    {
                        GrvULSh.DataSource = DtULSHandling;
                        GrvULSh.DataBind();

                        if (GrvULSh.Rows.Count > 0)
                        {
                            foreach (GridViewRow wrow in GrvULSh.Rows)
                            {
                                System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                                System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                                decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                if (wvalor == 0)
                                {
                                    CMINIMA.ReadOnly = true;
                                }

                                if (cNombre.Text.Trim() == "COLLECT FEE")
                                {
                                    wdrop.Items.Add(new ListItem("PORCENTAJE"));
                                }
                                else
                                {
                                    wdrop.Items.Add(new ListItem("BL"));
                                    wdrop.Items.Add(new ListItem("CNTR"));
                                    wdrop.Items.Add(new ListItem("EMBARQUE"));
                                }
                            }
                        }
                        Session["DtULSHandling"] = DtULSHandling;
                    }
                }
            }
        }

        protected void txtBL_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtValor_MT"] != null)
            {
                DtValor_MT = (DataTable)Session["DtValor_MT"];
            }

            System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
            decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            string Nitem = Convert.ToString(GrdValorMT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

            DataRow[] rg = DtValor_MT.Select("NUMERO_CT='" + Nitem + "'", "");

            if (rg.Length > 0)
            {
                //ActualizaGrillaFCL(1, row);
                rg[0]["BL"] = valmarg;
                decimal valtrforg = Convert.ToDecimal(rg[0]["MINIMA"]);         //  Valor original de la tarifa
                if (Session["DtSeleccionFCL"] != null)
                {
                    DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                    if (DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] wrg = DtSeleccionFCL.Select("NUMERO_CT='" + Nitem + "'", "");
                        if (wrg.Length > 0)
                        {
                            decimal wprofit = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                            decimal wValBL = Convert.ToDecimal(rg[0]["BL"]);
                            decimal wMargen = Convert.ToDecimal(rg[0]["MARGEN_UT"]);

                            wrg[0]["VALOR"] = valtrforg + wMargen + wprofit + wValBL;
                            wrg[0]["BL"] = wValBL;
                            Session["DtSeleccionFCL"] = DtSeleccionFCL;
                        }
                    }
                    grdSeleccion.DataSource = DtSeleccionFCL;
                    grdSeleccion.DataBind();
                }
            }
        }

        protected void rdPais_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "SELECT TOP 20 PAIS AS CODIGO,rtrim(NMP)+','+rtrim(PAIS) AS NOMBRE FROM PAIS WHERE PAIS LIKE '%" + e.Text + "%' OR NMP LIKE '" + e.Text + "%' ORDER BY NMP";
            DataTable DTPais = new DataTable();
            DTPais = GetData(sqlSelectCommandC);
            rdPais.DataSource = DTPais;
            rdPais.DataTextField = "NOMBRE";
            rdPais.DataValueField = "CODIGO";
            rdPais.DataBind();
        }

        //protected void cboCliente_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        //{
        //    if (e.Text.Length > 2)
        //    {
        //        string sqlSelectCommandC = "exec ULS.DBO.Sp_Consulta_ContactoCotiza '" + e.Text + "'";
        //        DtContacto.Clear();
        //        DtContacto = GetData(sqlSelectCommandC);
        //        cboCliente.DataSource = DtContacto;
        //        cboCliente.DataTextField = "NOMBRE";
        //        cboCliente.DataValueField = "NIT";
        //        cboCliente.DataBind();
        //        Session["DtContacto"] = DtContacto;
        //    }
        //}

        protected void btnBuscaExworks_Click(object sender, EventArgs e)
        {
            Session["DtSeleccionCargosORGDES"] = null;
            Session["DtCargosORGDES_fijo"] = null;
            Session["DtCargosORGDES_Opc"] = null;
            DtCargosORGDES_fijo.Clear();
            DtCargosORGDES_Opc.Clear();

            if (rdImpExp_Exw.SelectedValue != null && rdImpExp_Exw.SelectedValue != "")
            {
                string strSQL = "", ImpExp = "", tam = "", lna = "", pod = "", pol = "", modal="", pais="", cliente="", proveedor="", strSQLEXW = "", tipocnt = ""; ;
                int Cuenta = 1;

                ImpExp = rdImpExp_Exw.SelectedValue.Trim();
                modal = rdModalidad.SelectedValue.Trim() != "" ? rdModalidad.SelectedValue.Trim() : "";
                tam = rdTipoCntrExw.SelectedValue.Trim() != "" ? rdTipoCntrExw.SelectedValue.Trim() : "";
                pod = cboDestExw.SelectedValue.Trim() != "" ? cboDestExw.SelectedValue.Trim() : "";
                pol = cboOrigenExw.SelectedValue.Trim() != "" ? cboOrigenExw.SelectedValue.Trim() : "";
                pais = rdPais.SelectedValue.Trim() != "" ? rdPais.SelectedValue.Trim() : "";
                cliente = cboClienteOrgDest.SelectedValue.Trim() != "" ? cboClienteOrgDest.SelectedValue.Trim() : "";
                proveedor = cboProveedOrgDest.SelectedValue.Trim() != "" ? cboProveedOrgDest.SelectedValue.Trim() : "";

                DataTable DtCargos = new DataTable();
                DtCargos.Clear();
                strSQL = "Exec sp_busca_TarifaCargosORIG_DEST 1,'','','','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "',''";
                DtCargos = GetData(strSQL);

                DataTable DtCargosoRdS = new DataTable();

                if (rdModalidad.SelectedValue == "FCL")
                {
                    //foreach (RadComboBoxItem rcbItem in rdTamCntrExw.Items)
                    //{
                    //    if (rcbItem.Checked == true)
                    //    {
                    //        tam = rcbItem.Value.Trim();
                    //        strSQL = "Exec sp_busca_TarifaCargosORIG_DEST " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "'";
                    //        DtCargosoRdS = GetData(strSQL);
                    //        if (DtCargosoRdS.Rows.Count > 0)
                    //        {
                    //            foreach (DataRow rg in DtCargosoRdS.Rows)
                    //            {
                    //                DtCargos.Rows.Add(rg.ItemArray);
                    //            }
                    //        }
                    //    }
                    //}

                    //////////////////////
                    
                    foreach (RadComboBoxItem rcbItem in rdTamCntrExw.Items)
                    {
                        if (rcbItem.Checked == true)
                        {
                            if (rcbItem.Value == "NOR")
                            {
                                tipocnt = "";
                                tam = rcbItem.Value.Trim();
                                strSQL = "Exec sp_busca_TarifaCargosORIG_DEST " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "','" + tipocnt + "'";
                                DtCargosoRdS = GetData(strSQL);
                                foreach (DataRow rg in DtCargosoRdS.Rows)
                                {
                                    DtCargos.Rows.Add(rg.ItemArray);
                                }
                            }
                            else
                            {
                                foreach (RadComboBoxItem TcItem in rdTipoCntrExw.Items)
                                {
                                    if (TcItem.Checked == true)
                                    {
                                        tipocnt = TcItem.Value.Trim();
                                        tam = rcbItem.Value.Trim();
                                        strSQL = "Exec sp_busca_TarifaCargosORIG_DEST " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "','" + tipocnt + "'";
                                        DtCargosoRdS = GetData(strSQL);
                                        foreach (DataRow rg in DtCargosoRdS.Rows)
                                        {
                                            DtCargos.Rows.Add(rg.ItemArray);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    //////////////////
                }
                else
                {
                    strSQL = "Exec sp_busca_TarifaCargosORIG_DEST " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "',''";
                    DtCargos = GetData(strSQL);
                }

                if(DtCargos.Rows.Count > 0)
                {
                    DtCargosORGDES_fijo = GetData("SELECT CODIGO_CT AS NUMERO_CT, CODIGOGP, CODIGO, LINEA, AGENTE, OBSERVA, MINIMA, MARGEN_MINIMA, COMENTARIO, VALOR, NOMBRE, PTO_ORI, PTO_DES, MODALIDAD, COMODITY, MONEDA, F_VALIDA, FECHA, IB, COBRO_POR, MARGEN_SUGERIDO, NUM_ITEM, CODIGO_CT, CARGO_FIJO, CNTR20, CNTR40, CNTR45, TIPOCNTR FROM TARIFA_ADICIONALES WHERE 1=2");
                    DtCargosORGDES_Opc = GetData("SELECT CODIGO_CT AS NUMERO_CT, CODIGOGP, CODIGO, LINEA, AGENTE, OBSERVA, MINIMA, MARGEN_MINIMA, COMENTARIO, VALOR, NOMBRE, PTO_ORI, PTO_DES, MODALIDAD, COMODITY, MONEDA, F_VALIDA, FECHA, IB, COBRO_POR, MARGEN_SUGERIDO, NUM_ITEM, CODIGO_CT, CARGO_FIJO, CNTR20, CNTR40, CNTR45, TIPOCNTR FROM TARIFA_ADICIONALES WHERE 1=2");

                    DataRow[] rgF = DtCargos.Select("CARGO_FIJO = 1", "");
                    if (rgF.Length > 0)
                    {
                        foreach (DataRow rw in rgF)
                        {
                            DataRow rf;

                            rf = DtCargosORGDES_fijo.NewRow();
                            rf["NUMERO_CT"] = rw["NUMERO_CT"];
                            rf["CODIGOGP"] = rw["CODIGOGP"];
                            rf["CODIGO"] = rw["CODIGO"];
                            rf["LINEA"] = rw["LINEA"];
                            rf["AGENTE"] = rw["AGENTE"];
                            rf["OBSERVA"] = rw["OBSERVA"];
                            rf["MINIMA"] = rw["MINIMA"];
                            rf["MARGEN_MINIMA"] = rw["MARGEN_MINIMA"];
                            rf["COMENTARIO"] = rw["COMENTARIO"];
                            rf["VALOR"] = rw["VALOR"];
                            rf["NOMBRE"] = rw["NOMBRE"];
                            rf["PTO_ORI"] = rw["PTO_ORI"];
                            rf["PTO_DES"] = rw["PTO_DES"];
                            rf["MODALIDAD"] = rw["MODALIDAD"];
                            rf["COMODITY"] = rw["COMODITY"];
                            rf["MONEDA"] = rw["MONEDA"];
                            rf["F_VALIDA"] = rw["F_VALIDA"];
                            rf["FECHA"] = rw["FECHA"];
                            rf["IB"] = rw["IB"];
                            rf["COBRO_POR"] = rw["COBRO_POR"];
                            rf["MARGEN_SUGERIDO"] = rw["MARGEN_SUGERIDO"];
                            rf["NUM_ITEM"] = rw["NUM_ITEM"];
                            rf["CODIGO_CT"] = rw["CODIGO_CT"];
                            rf["CARGO_FIJO"] = rw["CARGO_FIJO"];
                            rf["CNTR20"] = rw["CNTR20"];
                            rf["CNTR40"] = rw["CNTR40"];
                            rf["CNTR45"] = rw["CNTR45"];
                            rf["TIPOCNTR"] = rw["TIPOCNTR"];

                            DtCargosORGDES_fijo.Rows.Add(rf);
                        }
                    }

                    rgF = DtCargos.Select("CARGO_FIJO = 0", "");
                    if (rgF.Length > 0)
                    {
                        foreach (DataRow rw in rgF)
                        {
                            DataRow rf;

                            rf = DtCargosORGDES_Opc.NewRow();
                            rf["NUMERO_CT"] = rw["NUMERO_CT"];
                            rf["CODIGOGP"] = rw["CODIGOGP"];
                            rf["CODIGO"] = rw["CODIGO"];
                            rf["LINEA"] = rw["LINEA"];
                            rf["AGENTE"] = rw["AGENTE"];
                            rf["OBSERVA"] = rw["OBSERVA"];
                            rf["MINIMA"] = rw["MINIMA"];
                            rf["MARGEN_MINIMA"] = rw["MARGEN_MINIMA"];
                            rf["COMENTARIO"] = rw["COMENTARIO"];
                            rf["VALOR"] = rw["VALOR"];
                            rf["NOMBRE"] = rw["NOMBRE"];
                            rf["PTO_ORI"] = rw["PTO_ORI"];
                            rf["PTO_DES"] = rw["PTO_DES"];
                            rf["MODALIDAD"] = rw["MODALIDAD"];
                            rf["COMODITY"] = rw["COMODITY"];
                            rf["MONEDA"] = rw["MONEDA"];
                            rf["F_VALIDA"] = rw["F_VALIDA"];
                            rf["FECHA"] = rw["FECHA"];
                            rf["IB"] = rw["IB"];
                            rf["COBRO_POR"] = rw["COBRO_POR"];
                            rf["MARGEN_SUGERIDO"] = rw["MARGEN_SUGERIDO"];
                            rf["NUM_ITEM"] = rw["NUM_ITEM"];
                            rf["CODIGO_CT"] = rw["CODIGO_CT"];
                            rf["CARGO_FIJO"] = rw["CARGO_FIJO"];
                            rf["CNTR20"] = rw["CNTR20"];
                            rf["CNTR40"] = rw["CNTR40"];
                            rf["CNTR45"] = rw["CNTR45"];
                            rf["TIPOCNTR"] = rw["TIPOCNTR"];

                            DtCargosORGDES_Opc.Rows.Add(rf);
                        }

                    }
                }

                grdCargosOrgDesFijo.DataSource = DtCargosORGDES_fijo;
                grdCargosOrgDesFijo.DataBind();
                Session["DtCargosORGDES_fijo"] = DtCargosORGDES_fijo;

                grdCargosOrgDesOpc.DataSource = DtCargosORGDES_Opc;
                grdCargosOrgDesOpc.DataBind();
                Session["DtCargosORGDES_Opc"] = DtCargosORGDES_Opc;

                DtULSHandling.Clear();
                ImpExp = "1";
                modal = modal == "AIR" ? "AE" : modal;
                strSQLEXW = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'" + modal + "','" + pod + "'";

                DtULSHandling = GetData(strSQLEXW);
                if (DtULSHandling.Rows.Count > 0)
                {
                    GrvULSh.DataSource = DtULSHandling;
                    GrvULSh.DataBind();

                    if (GrvULSh.Rows.Count > 0)
                    {
                        foreach (GridViewRow wrow in GrvULSh.Rows)
                        {
                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                            System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                            System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                            if (wvalor == 0)
                            {
                                CMINIMA.ReadOnly = true;
                            }

                            if (cNombre.Text.Trim() == "COLLECT FEE")
                            {
                                wdrop.Items.Add(new ListItem("PORCENTAJE"));
                            }
                            else
                            {
                                wdrop.Items.Add(new ListItem("BL"));
                                wdrop.Items.Add(new ListItem("CNTR"));
                                wdrop.Items.Add(new ListItem("EMBARQUE"));
                            }
                        }
                    }
                    Session["DtULSHandling"] = DtULSHandling;
                }
            }
        }


        protected void cboOrigenExw_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "select DISTINCT top 20 RTRIM(PTO_ORI) AS NOMBRE from TARIFA_ADICIONALES where CODIGOGP = '18' AND F_VALIDA>=CONVERT(DATETIME, DATEDIFF(DAY,1,GETDATE()))  AND PTO_ORI like '%" + e.Text + "%'";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboOrigenExw.DataSource = DTLinea;
            cboOrigenExw.DataTextField = "NOMBRE";
            cboOrigenExw.DataValueField = "NOMBRE";
            cboOrigenExw.DataBind();
        }

        protected void cboDestExw_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "select DISTINCT top 20 RTRIM(PTO_DES) AS NOMBRE from TARIFA_ADICIONALES where CODIGOGP = '18' AND F_VALIDA>=CONVERT(DATETIME, DATEDIFF(DAY,1,GETDATE())) AND PTO_DES like '%" + e.Text + "%'";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboDestExw.DataSource = DTLinea;
            cboDestExw.DataTextField = "NOMBRE";
            cboDestExw.DataValueField = "NOMBRE";
            cboDestExw.DataBind();
        }

        protected void btnVPreviaCargosOrgDes_Click(object sender, EventArgs e)
        {
            if (Session["DtCargosORGDES_fijo"] != null )
            {
                DtCargosORGDES_fijo = (DataTable)Session["DtCargosORGDES_fijo"];
                DtCargosORGDES_Opc = (DataTable)Session["DtCargosORGDES_Opc"];

                string worigen = "", wdestino = "";

                if (DtCargosORGDES_fijo.Rows.Count > 0 || DtCargosORGDES_Opc.Rows.Count > 0)
                {
                    string wmod = "";
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        wmod = "FCL";
                    }

                    if (Session["DtSeleccionLCL"] != null)
                    {
                        DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                        wmod = "LCL";
                    }

                    if (Session["DtSeleccionAE"] != null)
                    {
                        DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                        wmod = "AIR";
                    }

                    if (DtSeleccionFCL != null && DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] rg = DtSeleccionFCL.Select("CODIGOGP='18'", "");
                        foreach (DataRow rd in rg)
                        {
                            if (rd["CODIGOGP"].ToString().Trim() == "18")
                            {
                                rd.Delete();
                            }
                        }
                        DtSeleccionFCL.AcceptChanges();
                    }

                    if (DtSeleccionLCL != null && DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] rg = DtSeleccionLCL.Select("CODIGOGP='18'", "");
                        foreach (DataRow rd in rg)
                        {
                            if (rd["CODIGOGP"].ToString().Trim() == "18")
                            {
                                rd.Delete();
                            }
                        }
                        DtSeleccionLCL.AcceptChanges();
                    }

                    if (DtSeleccionAE != null && DtSeleccionAE.Rows.Count > 0)
                    {
                        DataRow[] rg = DtSeleccionAE.Select("CODIGOGP='18'", "");
                        foreach (DataRow rd in rg)
                        {
                            if (rd["CODIGOGP"].ToString().Trim() == "18")
                            {
                                rd.Delete();
                            }
                        }
                        DtSeleccionAE.AcceptChanges();
                    }

                    wmod = rdModalidad.SelectedValue.Trim();
                    if (Session["DtSeleccionFCL"] == null && Session["DtSeleccionLCL"] == null && Session["DtSeleccionAE"] == null)
                    {
                       
                        if (wmod == "FCL")
                        {
                            tipoCotizacion = "C";
                            Session["tipoCotizacion"] = tipoCotizacion;

                            DtValor_MT = (DataTable)Session["DtValor_MT"];
                            DtSeleccionFCL = DtValor_MT.Copy();
                        }

                        if (wmod == "LCL")
                        {
                            tipoCotizacion = "C";
                            Session["tipoCotizacion"] = tipoCotizacion;

                            DtTarifaLCL = (DataTable)Session["DtTarifaLCL"];
                            DtSeleccionLCL = DtTarifaLCL.Copy();
                        }

                        if (wmod == "AIR")
                        {
                            tipoCotizacion = "C";
                            Session["tipoCotizacion"] = tipoCotizacion;

                            DtValor_AT = (DataTable)Session["DtValor_AT"];
                            DtSeleccionAE = DtValor_AT.Copy();
                        }


                        if (Session["DtULSHandling"] == null)
                        {
                            string strSQL = "", ImpExp = "";

                            ImpExp = "1";
                            wmod = wmod == "AIR" ? "AE" : wmod;
                            strSQL = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'" + wmod + "',''";
                            DtULSHandling = GetData(strSQL);

                            if (DtULSHandling.Rows.Count > 0)
                            {
                                GrvULSh.DataSource = DtULSHandling;
                                GrvULSh.DataBind();

                                if (GrvULSh.Rows.Count > 0)
                                {
                                    foreach (GridViewRow wrow in GrvULSh.Rows)
                                    {
                                        System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                                        System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                                        System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                                        decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                                        if (wvalor == 0)
                                        {
                                            CMINIMA.ReadOnly = true;
                                        }

                                        wdrop.Items.Add(new ListItem("PORCENTAJE"));
                                        wdrop.Items.Add(new ListItem("EMBARQUE"));

                                    }
                                }
                                Session["DtULSHandling"] = DtULSHandling;
                            }
                        }
                    }

                    switch (wmod)
                    {
                        case "FCL":

                            XXModal.Value = "FCL";

                            foreach (GridViewRow row in grdCargosOrgDesFijo.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] rg = DtCargosORGDES_fijo.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");
                                System.Web.UI.WebControls.TextBox WTIPOCNTR = (System.Web.UI.WebControls.TextBox)row.FindControl("txtTIPOCNTR");

                                decimal wmargMin = Convert.ToDecimal(CMINIMA.Text);
                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                string tipocntr = "";

                                //if (Convert.ToDecimal(rg[0]["CNTR20"]) > 0)
                                //    tipocntr = "20ST";
                                //if (Convert.ToDecimal(rg[0]["CNTR40"]) > 0 || Convert.ToDecimal(rg[0]["CNTR45"]) > 0)
                                //    tipocntr = "40HC";

                                tipocntr = WTIPOCNTR.Text.Trim();

                                DataRow RSel = DtSeleccionFCL.NewRow();
                                RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();

                                RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                                RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();

                                RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                RSel["LINEA"] = "";     // rg[0]["LINEA"].ToString().Trim();
                                RSel["VALOR"] = wValor + wMargenVlr;
                                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                RSel["TIPOCNTR"] = tipocntr;
                                RSel["NUM_ITEM"] = 1;
                                RSel["FECHAV"] = rg[0]["F_VALIDA"].ToString().Trim();
                                RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                RSel["DIAS_LIBRES_20"] = 0;
                                RSel["DIAS_LIBRES_40"] = 0;
                                RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                                RSel["COMENTARIOS"] = observa.Text.Trim();
                                RSel["CONTRATO"] = "";
                                RSel["COMODITY"] = "";
                                RSel["COBRO"] = rg[0]["COBRO_POR"].ToString().Trim();
                                RSel["FRECU"] = "";
                                RSel["DIASTRA"] = 0;
                                RSel["COSTO1"] = 0;
                                RSel["CMINIMA"] = wmargMin;
                                RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wmargMin;
                                RSel["SELEC1"] = 0;
                                RSel["BL"] = 0;
                                RSel["MARGEN_UT"] = wMargenVlr;
                                RSel["PROFIT_AGT"] = 0;
                                RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                                RSel["DLIBRES_VENTA"] = 0;

                                DtSeleccionFCL.Rows.Add(RSel);
                                Session["DtSeleccionFCL"] = DtSeleccionFCL;

                            }
                            foreach (GridViewRow row in grdCargosOrgDesOpc.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] rg = DtCargosORGDES_Opc.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");

                                decimal wmargMin = Convert.ToDecimal(CMINIMA.Text);

                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelCOD");

                                //string tipocntr = "";

                                //if (Convert.ToDecimal(rg[0]["CNTR20"]) > 0)
                                //    tipocntr = "20ST";
                                //if (Convert.ToDecimal(rg[0]["CNTR40"]) > 0 || Convert.ToDecimal(rg[0]["CNTR45"]) > 0)
                                //    tipocntr = "40HC";

                                DataRow RSel = DtSeleccionFCL.NewRow();
                                RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();

                                RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                                RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();

                                RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                RSel["LINEA"] = "";     // rg[0]["LINEA"].ToString().Trim();
                                RSel["VALOR"] = wValor + wMargenVlr;
                                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                RSel["TIPOCNTR"] = rg[0]["TIPOCNTR"].ToString().Trim(); 
                                RSel["NUM_ITEM"] = 1;
                                RSel["FECHAV"] = rg[0]["F_VALIDA"].ToString().Trim();
                                RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                RSel["DIAS_LIBRES_20"] = 0;
                                RSel["DIAS_LIBRES_40"] = 0;
                                RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                                RSel["COMENTARIOS"] = observa.Text.Trim();
                                RSel["CONTRATO"] = "";
                                RSel["COMODITY"] = "";
                                RSel["COBRO"] = rg[0]["COBRO_POR"].ToString().Trim();
                                RSel["FRECU"] = "";
                                RSel["DIASTRA"] = 0;
                                RSel["COSTO1"] = 0;
                                RSel["CMINIMA"] = wmargMin;
                                RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wmargMin;
                                RSel["SELEC1"] = 0;
                                RSel["BL"] = 0;
                                RSel["MARGEN_UT"] = wMargenVlr;
                                RSel["PROFIT_AGT"] = 0;
                                RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                                DtSeleccionFCL.Rows.Add(RSel);
                                Session["DtSeleccionFCL"] = DtSeleccionFCL;
                            }

                            break;
                        case "LCL":

                            XXModal.Value = "LCL";

                            foreach (GridViewRow row in grdCargosOrgDesFijo.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] xrg = DtCargosORGDES_fijo.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");

                                decimal wmargMin = Convert.ToDecimal(CMINIMA.Text);

                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                //System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelAd");
                                //if (wchkSel.Checked == true)
                                //{

                                DataRow wRSel = DtSeleccionLCL.NewRow();
                                wRSel["NUMERO_CT"] = xrg[0]["NUMERO_CT"].ToString().Trim();
                                wRSel["NOMBRE"] = xrg[0]["NOMBRE"].ToString().Trim();
                                wRSel["CODIGO"] = xrg[0]["CODIGO"].ToString().Trim();
                                wRSel["CODIGOGP"] = xrg[0]["CODIGOGP"].ToString().Trim();

                                wRSel["PTO_ORI"] = xrg[0]["PTO_ORI"].ToString().Trim();
                                wRSel["PTO_DES"] = xrg[0]["PTO_DES"].ToString().Trim();

                                wRSel["AGENTE"] = xrg[0]["AGENTE"].ToString().Trim();
                                wRSel["LINEA"] = "";
                                wRSel["MONEDA"] = xrg[0]["MONEDA"].ToString().Trim();
                                wRSel["MINIMA"] = Convert.ToDecimal(xrg[0]["MINIMA"]) + wmargMin;
                                wRSel["W5_TON8"] = wValor + wMargenVlr;
                                wRSel["W6_TON14"] = 0;
                                wRSel["WT_MAYOR_14"] = 0;
                                wRSel["IMO_VALOR"] = 0;
                                wRSel["RECARGO_AGENTE"] = wValor + wMargenVlr;
                                wRSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                wRSel["F_VALIDA"] = xrg[0]["F_VALIDA"].ToString().Trim();
                                wRSel["FECHA"] = xrg[0]["FECHA"].ToString().Trim();
                                wRSel["CODIGO_CT"] = xrg[0]["CODIGO_CT"].ToString().Trim();
                                wRSel["NUM_ITEM"] = 1;
                                wRSel["BL"] = 0;
                                wRSel["COMODITY"] = "";
                                wRSel["OBSERVA"] = xrg[0]["OBSERVA"].ToString().Trim();
                                wRSel["COMENTARIOS"] = observa.Text.Trim();
                                wRSel["FRECU"] = 0;
                                wRSel["DIASTRA"] = 0;
                                wRSel["CONTRATO"] = "";
                                wRSel["IB"] = Convert.ToInt32(xrg[0]["IB"]);
                                wRSel["COBRO_POR"] = xrg[0]["COBRO_POR"].ToString().Trim();
                                wRSel["CARGO_FIJO"] = Convert.ToInt32(xrg[0]["CARGO_FIJO"]);
                                wRSel["CMINIMA"] = wmargMin;
                                wRSel["CT_MINIMA_58"] = 0;
                                wRSel["CT_MINIMA_58"] = 0;
                                wRSel["CT_MINIMA_614"] = 0;
                                wRSel["CT_MINIMA_MY614"] = 0;

                                DtSeleccionLCL.Rows.Add(wRSel);
                                Session["DtSeleccionLCL"] = DtSeleccionLCL;
                                
                            }
                            foreach (GridViewRow row in grdCargosOrgDesOpc.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] xrg = DtCargosORGDES_Opc.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");

                                decimal wmargMin = Convert.ToDecimal(CMINIMA.Text);

                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelCOD");
                                //if (wchkSel.Checked == true)
                                //{

                                    DataRow wRSel = DtSeleccionLCL.NewRow();
                                    wRSel["NUMERO_CT"] = xrg[0]["NUMERO_CT"].ToString().Trim();
                                    wRSel["NOMBRE"] = xrg[0]["NOMBRE"].ToString().Trim();
                                    wRSel["CODIGO"] = xrg[0]["CODIGO"].ToString().Trim();
                                    wRSel["CODIGOGP"] = xrg[0]["CODIGOGP"].ToString().Trim();


                                    wRSel["PTO_ORI"] = xrg[0]["PTO_ORI"].ToString().Trim();
                                    wRSel["PTO_DES"] = xrg[0]["PTO_DES"].ToString().Trim();

                                    wRSel["AGENTE"] = xrg[0]["AGENTE"].ToString().Trim();
                                    wRSel["LINEA"] = "";
                                    wRSel["MONEDA"] = xrg[0]["MONEDA"].ToString().Trim();
                                    wRSel["MINIMA"] = Convert.ToDecimal(xrg[0]["MINIMA"]) + wmargMin;
                                    wRSel["W5_TON8"] = wValor + wMargenVlr;
                                    wRSel["W6_TON14"] = 0;
                                    wRSel["WT_MAYOR_14"] = 0;
                                    wRSel["IMO_VALOR"] = 0;
                                    wRSel["RECARGO_AGENTE"] = wValor + wMargenVlr; 
                                    wRSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                    wRSel["F_VALIDA"] = xrg[0]["F_VALIDA"].ToString().Trim();
                                    wRSel["FECHA"] = xrg[0]["FECHA"].ToString().Trim();
                                    wRSel["CODIGO_CT"] = xrg[0]["CODIGO_CT"].ToString().Trim();
                                    wRSel["NUM_ITEM"] = 1;
                                    wRSel["BL"] = 0;
                                    wRSel["COMODITY"] = "";
                                    wRSel["OBSERVA"] = xrg[0]["OBSERVA"].ToString().Trim();
                                    wRSel["COMENTARIOS"] = observa.Text.Trim();
                                    wRSel["FRECU"] = 0;
                                    wRSel["DIASTRA"] = 0;
                                    wRSel["CONTRATO"] = "";
                                    wRSel["IB"] = Convert.ToInt32(xrg[0]["IB"]);
                                    wRSel["COBRO_POR"] = xrg[0]["COBRO_POR"].ToString().Trim();
                                    wRSel["CARGO_FIJO"] = Convert.ToInt32(xrg[0]["CARGO_FIJO"]);
                                    wRSel["CMINIMA"] = wmargMin;
                                    wRSel["CT_MINIMA_58"] = 0;
                                    wRSel["CT_MINIMA_58"] = 0;
                                    wRSel["CT_MINIMA_614"] = 0;
                                    wRSel["CT_MINIMA_MY614"] = 0;

                                    DtSeleccionLCL.Rows.Add(wRSel);
                                    Session["DtSeleccionLCL"] = DtSeleccionLCL;
                                //}
                            }
                            break;
                        case "BB":
                            XXModal.Value = "BB";
                            break;
                        case "AIR":
                        case "AE":
                            XXModal.Value = "AE";

                            foreach (GridViewRow row in grdCargosOrgDesFijo.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] rg = DtCargosORGDES_fijo.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");

                                decimal wmargMin = Convert.ToDecimal(CMINIMA.Text);

                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                DataRow RSel = DtSeleccionAE.NewRow();
                                RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();

                                RSel["AER_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                                RSel["AER_DES"] = rg[0]["PTO_DES"].ToString().Trim();

                                RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                RSel["AERO"] = "";
                                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                RSel["CONTRATO"] = "ADU";
                                RSel["RECARGO_AGENTE"] = wValor + wMargenVlr;
                                RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                                RSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                                RSel["COMENTARIO"] = observa.Text.Trim();
                                RSel["COMODITY"] = "";
                                RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                RSel["FRECU"] = 0;
                                RSel["DIASTRA"] = 0;
                                RSel["CONTRATO"] = "";
                                RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                RSel["IB"] = rg[0]["IB"].ToString().Trim();
                                RSel["NUM_ITEM"] = 1;
                                RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                RSel["KG45"] = 0;
                                RSel["KG100"] = 0;
                                RSel["KG500"] = 0;
                                RSel["KG1000"] = 0;
                                RSel["KG300"] = 0;
                                RSel["CKG45"] = 0;
                                RSel["CKG100"] = 0;
                                RSel["CKG300"] = 0;
                                RSel["CKG500"] = 0;
                                RSel["CKG1000"] = 0;
                                RSel["CMINIMA"] = wmargMin;
                                RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wmargMin;
                                RSel["COSTO_VR"] = 0;
                                RSel["COSTO_PC"] = 0;
                                RSel["VENTA_VR"] = wValor + wMargenVlr;
                                RSel["VENTA_PC"] = 0;
                                RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                                RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                                DtSeleccionAE.Rows.Add(RSel);
                                Session["DtSeleccionAE"] = DtSeleccionAE;
                                
                            }

                            foreach (GridViewRow row in grdCargosOrgDesOpc.Rows)
                            {
                                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                                DataRow[] rg = DtCargosORGDES_Opc.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                                System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                                System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                                System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                                System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGENMINIMA");

                                decimal wmargMin = Convert.ToDecimal(CMINIMA.Text);

                                decimal wValor = Convert.ToDecimal(Valor.Text);
                                decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelCOD");
                                //if (wchkSel.Checked == true)
                                //{

                                    DataRow RSel = DtSeleccionAE.NewRow();
                                    RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                                    RSel["AER_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                                    RSel["AER_DES"] = rg[0]["PTO_DES"].ToString().Trim();

                                    RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                                    RSel["AERO"] = "";
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["CONTRATO"] = "ADU";
                                    RSel["RECARGO_AGENTE"] = wValor + wMargenVlr;
                                    RSel["F_VALIDA"] = Convert.ToDateTime(rg[0]["F_VALIDA"].ToString());
                                    RSel["MARGEN_SUGERIDO"] = wMargenVlr;
                                    RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                                    RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                                    RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                                    RSel["COMENTARIO"] = observa.Text.Trim();
                                    RSel["COMODITY"] = "";
                                    RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                                    RSel["FRECU"] = 0;
                                    RSel["DIASTRA"] = 0;
                                    RSel["CONTRATO"] = "";
                                    RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                                    RSel["IB"] = rg[0]["IB"].ToString().Trim();
                                    RSel["NUM_ITEM"] = 1;
                                    RSel["CODIGO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                                    RSel["KG45"] = 0;
                                    RSel["KG100"] = 0;
                                    RSel["KG500"] = 0;
                                    RSel["KG1000"] = 0;
                                    RSel["KG300"] = 0;
                                    RSel["CKG45"] = 0;
                                    RSel["CKG100"] = 0;
                                    RSel["CKG300"] = 0;
                                    RSel["CKG500"] = 0;
                                    RSel["CKG1000"] = 0;
                                    RSel["CMINIMA"] = wmargMin;
                                    RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]) + wmargMin;
                                    RSel["COSTO_VR"] = 0;
                                    RSel["COSTO_PC"] = 0;
                                    RSel["VENTA_VR"] = wValor + wMargenVlr;
                                    RSel["VENTA_PC"] = 0;
                                    RSel["COBRO_POR"] = rg[0]["COBRO_POR"].ToString().Trim();
                                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);

                                    DtSeleccionAE.Rows.Add(RSel);
                                    Session["DtSeleccionAE"] = DtSeleccionAE;
                                //}
                            }
                            break;
                        case "TT":
                            XXModal.Value = "TT";
                            break;

                    }

                    //nro_cotizacion = (string)Session["nro_cotizacion"];
                    //ImprimeCotizacion(nro_cotizacion, wmod);
                    ImprimeCotizacion("00", wmod);
                    RadTabStrip1.Tabs[8].Selected = true;
                    RadMultiPage1.SelectedIndex = 8;
                    RadTabStrip1.Tabs[8].Visible = true;
                    ActualizaSeleccionCargosOrgDst();
                }
            }
        }

        protected void ActualizaSeleccionCargosOrgDst()
        {
            if (Session["DtCargosORGDES_Opc"] != null)
            {
                DtCargosORGDES_Opc = (DataTable)Session["DtSeleccionFCL"];
            }

            foreach (GridViewRow row in grdCargosOrgDesOpc.Rows)
            {
                //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelCOD");
                if (DtSeleccionFCL != null)
                {
                    if (DtSeleccionFCL.Rows.Count > 0)
                    {
                        DataRow[] rgF = DtSeleccionFCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgF.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
                if (DtSeleccionLCL != null)
                {
                    if (DtSeleccionLCL.Rows.Count > 0)
                    {
                        DataRow[] rgL = DtSeleccionLCL.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgL.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
                if (DtSeleccionAE != null)
                {
                    if (DtSeleccionAE.Rows.Count > 0)
                    {
                        DataRow[] rgL = DtSeleccionAE.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");
                        if (rgL.Length > 0)
                        {
                            wchkSel.Checked = true;
                        }
                    }
                }
            }
        }
        protected void rdModalidad_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if(rdModalidad.SelectedValue != "" && rdModalidad.SelectedValue != null)
            {
                if (rdModalidad.SelectedValue == "FCL")
                {
                    rdTamCntrExw.Enabled = true;
                    rdTipoCntrExw.Enabled = true;
                }
                else
                {
                    rdTamCntrExw.Enabled = false;
                    rdTipoCntrExw.Enabled = true;
                }
            }
                
        }

        protected void btnGastosLocalFCL_Click(object sender, EventArgs e)
        {
            bool encontro = false;
            foreach (RadComboBoxItem rcbItem in cboTamano.Items)
            {
                if (rcbItem.Checked == true)
                {
                    if(rcbItem.Value=="NOR")
                        encontro = true;
                    foreach (RadComboBoxItem TcItem in cbotipoCntr.Items)
                    {
                        if (TcItem.Checked == true)
                        {
                            encontro = true;
                        }
                    }
                }
            }

            if (cboInbound.SelectedValue != null && cboInbound.SelectedValue != "" && encontro)
            {
                string strSQL = "", ImpExp = "", tam = "", lna = "", pod = "", pol = "";
                int Cuenta = 1;
                ImpExp = cboInbound.SelectedValue.Trim();
                tam = cboTamano.SelectedValue.Trim() != "" ? cboTamano.SelectedValue.Trim() : "";
                lna = cboLinea.SelectedValue.Trim() != "" ? cboLinea.SelectedValue.Trim() : "";
                pod = cboPtoDestino.SelectedValue.Trim() != "" ? cboPtoDestino.SelectedValue.Trim() : "";
                pol = cboPtoOrigen.SelectedValue.Trim() != "" ? cboPtoOrigen.SelectedValue.Trim() : "";

                DtValor_MT = (DataTable)Session["DtValor_MT"];
                //DtRecargoALLin = DtValor_MT.Copy();
                DtRecargoALLin = GetData("EXEC sp_busca_TarifaALLIN '','','', 1,''");
                //DtRecargoALLin.Clear();
                string tipocnt = "";
                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                {
                    if (rcbItem.Checked == true)
                    {
                        if (rcbItem.Value == "NOR")
                        {
                            tipocnt = "";
                            tam = rcbItem.Value.Trim();
                            DataTable DtCargos = new DataTable();
                            if (pod.Contains("CTG") || pod.Contains("CARTAGENA") || pod.Contains("BUN") || pod.Contains("BUENAVENTURA"))
                            {
                                DtCargos = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                            }
                            else
                            {
                                DtCargos = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 1,'','" + tipocnt + "'");
                            }

                            if (DtCargos.Rows.Count > 0)
                            {
                                foreach (DataRow rg in DtCargos.Rows)
                                {
                                    DtRecargoALLin.Rows.Add(rg.ItemArray);
                                }
                            }
                        }
                        else
                        {
                            foreach (RadComboBoxItem TcItem in cbotipoCntr.Items)
                            {
                                if (TcItem.Checked == true)
                                {
                                    tipocnt = TcItem.Value.Trim();
                                    tam = rcbItem.Value.Trim();
                                    DataTable DtCargos = new DataTable();
                                    if (pod.Contains("CTG") || pod.Contains("CARTAGENA") || pod.Contains("BUN") || pod.Contains("BUENAVENTURA"))
                                    {
                                        DtCargos = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                                    }
                                    else
                                    {
                                        DtCargos = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 1,'','" + tipocnt + "'");
                                    }

                                    if (DtCargos.Rows.Count > 0)
                                    {
                                        foreach (DataRow rg in DtCargos.Rows)
                                        {
                                            DtRecargoALLin.Rows.Add(rg.ItemArray);
                                        }
                                    }

                                }
                            }
                        }

                    }
                }

                if (DtRecargoALLin.Rows.Count > 0)
                {
                    GrvAllinFCL.DataSource = DtRecargoALLin;
                    GrvAllinFCL.DataBind();
                    Session["DtRecargoALLin"] = DtRecargoALLin;
                }

                //DtAdicionalesFCLFIJOS = DtValor_MT.Copy();
                DtAdicionalesFCLFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_FCL '','','', 0, 1,''");   //  Inicializar el Datatable para agregar item automatico 'DtRecargoALLin.Rows.Add(rg.ItemArray)'
                DtAdicionalesFCLFIJOS.Clear();

                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                {
                    if (rcbItem.Checked == true)
                    {
                        if (rcbItem.Value == "NOR")
                        {
                            tipocnt = "";
                            DataTable DtCargos = new DataTable();
                            tam = rcbItem.Value.Trim();
                            if (pod.Contains("CTG") || pod.Contains("CARTAGENA") || pod.Contains("BUN") || pod.Contains("BUENAVENTURA"))
                            {
                                DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                            }
                            else
                            {
                                DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 1,'','" + tipocnt + "'");
                            }

                            if (DtCargos.Rows.Count > 0)
                            {
                                foreach (DataRow rg in DtCargos.Rows)
                                {
                                    DtAdicionalesFCLFIJOS.Rows.Add(rg.ItemArray);
                                }
                            }
                        }
                        else
                        {
                            foreach (RadComboBoxItem TcItem in cbotipoCntr.Items)
                            {
                                if (TcItem.Checked == true)
                                {
                                    tipocnt = TcItem.Value.Trim();
                                    DataTable DtCargos = new DataTable();
                                    tam = rcbItem.Value.Trim();
                                    if (pod.Contains("CTG") || pod.Contains("CARTAGENA") || pod.Contains("BUN") || pod.Contains("BUENAVENTURA"))
                                    {
                                        DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                                    }
                                    else
                                    {
                                        DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 1,'','" + tipocnt + "'");
                                    }

                                    if (DtCargos.Rows.Count > 0)
                                    {
                                        foreach (DataRow rg in DtCargos.Rows)
                                        {
                                            DtAdicionalesFCLFIJOS.Rows.Add(rg.ItemArray);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }


                if (DtAdicionalesFCLFIJOS.Rows.Count > 0)
                {
                    foreach (DataRow dr in DtAdicionalesFCLFIJOS.Rows)
                    {
                        dr["PTO_ORI"] = cboPtoOrigen.Text;
                        dr["PTO_DES"] = cboPtoDestino.Text;
                        dr["AGENTE"] = "";
                        dr["LINEA"] = lna;
                        //dr["TIPOCNTR"] = Dr[0]["TIPOCNTR"].ToString().Trim();
                    }
                }

                grdAdicionalFCLFIJOS.DataSource = DtAdicionalesFCLFIJOS;
                grdAdicionalFCLFIJOS.DataBind();
                chkAll.Checked = false;

                Session["DtAdicionalesFCLFIJOS"] = DtAdicionalesFCLFIJOS;

                //***** OPCIONALES ***
                DtAdicionalesFCLFOPC = GetData("EXEC sp_busca_TarifaAdicionales_FCL '','','', 0, 1,''");   //  Inicializar el Datatable para agregar item automatico 'DtRecargoALLin.Rows.Add(rg.ItemArray)'
                DtAdicionalesFCLFOPC.Clear();

                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                {
                    if (rcbItem.Checked == true)
                    {
                        if (rcbItem.Value == "NOR")
                        {
                            tipocnt = "";
                            DataTable DtCargos = new DataTable();
                            tam = rcbItem.Value.Trim();
                            if (pod.Contains("CTG") || pod.Contains("CARTAGENA") || pod.Contains("BUN") || pod.Contains("BUENAVENTURA"))
                            {
                                DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                            }
                            else
                            {
                                DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 1,'','" + tipocnt + "'");
                            }

                            if (DtCargos.Rows.Count > 0)
                            {
                                foreach (DataRow rg in DtCargos.Rows)
                                {
                                    DtAdicionalesFCLFOPC.Rows.Add(rg.ItemArray);
                                }
                            }
                        }
                        else
                        {
                            foreach (RadComboBoxItem TcItem in cbotipoCntr.Items)
                            {
                                if (TcItem.Checked == true)
                                {
                                    tipocnt = TcItem.Value.Trim();
                                    DataTable DtCargos = new DataTable();
                                    tam = rcbItem.Value.Trim();
                                    if (pod.Contains("CTG") || pod.Contains("CARTAGENA") || pod.Contains("BUN") || pod.Contains("BUENAVENTURA"))
                                    {
                                        DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 1,'" + cboPtoDestino.SelectedValue.Trim() + "','" + tipocnt + "'");  // con el pto CTG o BUN
                                    }
                                    else
                                    {
                                        DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 1,'','" + tipocnt + "'");
                                    }

                                    if (DtCargos.Rows.Count > 0)
                                    {
                                        foreach (DataRow rg in DtCargos.Rows)
                                        {
                                            DtAdicionalesFCLFOPC.Rows.Add(rg.ItemArray);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (DtAdicionalesFCLFOPC.Rows.Count > 0)
                {
                    foreach (DataRow dr in DtAdicionalesFCLFOPC.Rows)
                    {
                        dr["PTO_ORI"] = cboPtoOrigen.Text;
                        dr["PTO_DES"] = cboPtoDestino.Text;
                        dr["AGENTE"] = "";
                        dr["LINEA"] = lna;
                        //dr["TIPOCNTR"] = Dr[0]["TIPOCNTR"].ToString().Trim();
                    }
                }
                grdAdicionOpc.DataSource = DtAdicionalesFCLFOPC;
                grdAdicionOpc.DataBind();
                DtULSHandling.Clear();
                ImpExp = "1";
                strSQL = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'FCL','" + pod + "'";

                DtULSHandling = GetData(strSQL);
                if (DtULSHandling.Rows.Count > 0)
                {
                    GrvULSh.DataSource = DtULSHandling;
                    GrvULSh.DataBind();

                    if (GrvULSh.Rows.Count > 0)
                    {
                        foreach (GridViewRow wrow in GrvULSh.Rows)
                        {
                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                            System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                            System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                            if (wvalor == 0)
                            {
                                CMINIMA.ReadOnly = true;
                            }

                            if (cNombre.Text.Trim() == "COLLECT FEE")
                            {
                                wdrop.Items.Add(new ListItem("PORCENTAJE"));
                            }
                            else
                            {
                                wdrop.Items.Add(new ListItem("BL"));
                                wdrop.Items.Add(new ListItem("CNTR"));
                                wdrop.Items.Add(new ListItem("EMBARQUE"));
                            }
                        }
                    }
                    Session["DtULSHandling"] = DtULSHandling;
                }

                Session["DtAdicionalesFCLFOPC"] = DtAdicionalesFCLFOPC;
                //*****************
                string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

            }
            else
            {
                RadNotificationMensajes.Show("El tamaño y el tipo de contenedor SON OBLIGATORIOS !!");
            }
        }

        protected void btnCargosLocAIR_Click(object sender, EventArgs e)
        {
            string ImpExp = cboInbOutAereo.SelectedValue.Trim();
            string lna = cboAerolinea.SelectedValue.Trim();
            string tam = "";


            DtValor_AT = (DataTable)Session["DtValor_AT"];
            if(DtValor_AT != null)
                DtValor_AT = GetData("SELECT * FROM VALOR_AT WHERE 1=2");

            DtRecargoALLinAE = GetData("exec sp_busca_TarifaALLIN_AE '1','',''");
            DataTable DtCargos = new DataTable();
            DtCargos = GetData("exec sp_busca_TarifaALLIN_AE '" + ImpExp + "','','" + lna + "'");
            if (DtCargos.Rows.Count > 0)
            {
                foreach (DataRow rg in DtCargos.Rows)
                {
                    DtRecargoALLinAE.Rows.Add(rg.ItemArray);
                }
                GrdAllInAE.DataSource = DtRecargoALLinAE;
                GrdAllInAE.DataBind();
                Session["DtRecargoALLinAE"] = DtRecargoALLinAE;
            }

            DtAdicionalesAEFIJOS = DtValor_AT.Copy();
            DtAdicionalesAEFIJOS.Clear();
            DtAdicionalesAEFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_AE '" + ImpExp + "','" + tam + "','" + lna + "', 1");
            if (DtAdicionalesAEFIJOS.Rows.Count > 0)
            {
                foreach (DataRow dr in DtAdicionalesAEFIJOS.Rows)
                {
                    dr["AER_ORI"] = cboCiuOrigen.Text;
                    dr["AER_DES"] = cboCiuDestino.Text;
                    dr["AGENTE"] = "";
                    dr["AERO"] = lna;

                }

                grdAdicionalATFIJOS.DataSource = DtAdicionalesAEFIJOS;
                grdAdicionalATFIJOS.DataBind();

                if (grdAdicionalATFIJOS.Rows.Count > 0)
                {
                    foreach (GridViewRow wrow in grdAdicionalATFIJOS.Rows)
                    {
                        System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                        System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                        decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                        if (wvalor == 0)
                        {
                            CMINIMA.ReadOnly = true;
                        }
                    }
                }

                Session["DtAdicionalesAEFIJOS"] = DtAdicionalesAEFIJOS;

                //***** OPCIONALES ***
                DtAdicionalesAEOPC = DtValor_AT.Copy();
                DtAdicionalesAEOPC.Clear();
                DtAdicionalesAEOPC = GetData("EXEC sp_busca_TarifaAdicionales_AE '" + ImpExp + "','" + tam + "','" + lna + "', 0");
                if (DtAdicionalesAEOPC.Rows.Count > 0)
                {
                    foreach (DataRow dr in DtAdicionalesAEOPC.Rows)
                    {
                        dr["AER_ORI"] = cboCiuOrigen.Text;
                        dr["AER_DES"] = cboCiuDestino.Text;
                        dr["AGENTE"] = "";
                        dr["AERO"] = lna;

                    }

                    grdAdicionOpcAT.DataSource = DtAdicionalesAEOPC;
                    grdAdicionOpcAT.DataBind();

                    if (grdAdicionOpcAT.Rows.Count > 0)
                    {
                        foreach (GridViewRow wrow in grdAdicionOpcAT.Rows)
                        {
                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                            if (wvalor == 0)
                            {
                                CMINIMA.ReadOnly = true;
                            }
                        }
                    }
                }

                DtULSHandling.Clear();
                ImpExp = "1";
                string strSQL = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'AE',''";
                DtULSHandling = GetData(strSQL);


                DtULSHandling = GetData(strSQL);
                if (DtULSHandling.Rows.Count > 0)
                {
                    GrvULSh.DataSource = DtULSHandling;
                    GrvULSh.DataBind();

                    if (GrvULSh.Rows.Count > 0)
                    {
                        foreach (GridViewRow wrow in GrvULSh.Rows)
                        {
                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                            System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                            System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                            if (wvalor == 0)
                            {
                                CMINIMA.ReadOnly = true;
                            }

                            if (cNombre.Text.Trim() == "COLLECT FEE")
                            {
                                wdrop.Items.Add(new ListItem("PORCENTAJE"));
                            }
                            else
                            {
                                wdrop.Items.Add(new ListItem("EMBARQUE"));
                            }

                        }
                    }
                    Session["DtULSHandling"] = DtULSHandling;
                }
                Session["DtAdicionalesAEOPC"] = DtAdicionalesAEOPC;
                //*****************
                string script = "function f(){openRadWindowAT(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

                //GrdValorMT.DataSource = DtValor_MT;
                //GrdValorMT.DataBind();
                //ActualizaSeleccionLCL();

                if (Session["DtSeleccionAE"] != null)
                {
                    pnlSeleccionAT.Visible = true;
                    DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                    grdSeleccionAT.DataSource = DtSeleccionAE;
                    grdSeleccionAT.DataBind();
                }
            }
        }

        protected void btnGastosLocLCL_Click(object sender, EventArgs e)
        {
            CodOrg.Value = cboPtoOrigLCL.SelectedValue.Trim();
            CodDest.Value = cboPtoDestLCL.SelectedValue.Trim();
            Codagt.Value = "";
            Codlna.Value = cboLineaLCL.SelectedValue.Trim();

            string tam = "", ImpExp="";
            ImpExp = cboImpoExpoLCL.SelectedValue;
            string lna = cboLineaLCL.SelectedValue.Trim();

            DtAdicionalesLCLFIJOS = DtTarifaLCL.Copy();
            DtAdicionalesLCLFIJOS.Clear();
            DtAdicionalesLCLFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_LCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 0");
            if (DtAdicionalesLCLFIJOS.Rows.Count > 0)
            {
                foreach (DataRow dr in DtAdicionalesLCLFIJOS.Rows)
                {
                    dr["PTO_ORI"] = cboPtoOrigLCL.Text.Trim();
                    dr["PTO_DES"] = cboPtoDestLCL.Text.Trim();
                    dr["AGENTE"] = "";
                    dr["LINEA"] = cboLineaLCL.SelectedValue.Trim();
                    dr["TIPOCNTR"] = "";
                }

                grdAdicionalLCLFIJOS.DataSource = DtAdicionalesLCLFIJOS;
                grdAdicionalLCLFIJOS.DataBind();

                if (grdAdicionalLCLFIJOS.Rows.Count > 0)
                {
                    foreach (GridViewRow wrow in grdAdicionalLCLFIJOS.Rows)
                    {
                        System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                        System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                        decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                        if (wvalor == 0)
                        {
                            CMINIMA.ReadOnly = true;
                        }
                    }
                }
            }

            chkAll.Checked = false;

            Session["DtAdicionalesLCLFIJOS"] = DtAdicionalesLCLFIJOS;

            //***** OPCIONALES ***
            DtAdicionalesLCLFOPC = DtTarifaLCL.Copy();
            DtAdicionalesLCLFOPC.Clear();
            DtAdicionalesLCLFOPC = GetData("EXEC sp_busca_TarifaAdicionales_LCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 0");
            if (DtAdicionalesLCLFOPC.Rows.Count > 0)
            {
                foreach (DataRow dr in DtAdicionalesLCLFOPC.Rows)
                {
                    dr["PTO_ORI"] = cboPtoOrigLCL.Text.Trim();
                    dr["PTO_DES"] = cboPtoDestLCL.Text.Trim();
                    dr["AGENTE"] = "";
                    dr["LINEA"] = cboLineaLCL.SelectedValue.Trim();
                    dr["TIPOCNTR"] = "";
                }

                grdAdicionOpcLCL.DataSource = DtAdicionalesLCLFOPC;
                grdAdicionOpcLCL.DataBind();

                if (grdAdicionOpcLCL.Rows.Count > 0)
                {
                    foreach (GridViewRow wrow in grdAdicionOpcLCL.Rows)
                    {
                        System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                        System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                        decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                        if (wvalor == 0)
                        {
                            CMINIMA.ReadOnly = true;
                        }
                    }
                }
            }

            Session["DtAdicionalesLCLFOPC"] = DtAdicionalesLCLFOPC;
            //*****************
            string script = "function f(){openRadWindowLCL(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

            //ActualizaSeleccionLCL();

            if (Session["DtSeleccionLCL"] != null)
            {
                DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                //grdSeleccionLCL.DataSource = DtSeleccionLCL;
                //grdSeleccionLCL.DataBind();
            }
        }

        protected void btnAgregarCOD_Click(object sender, EventArgs e)
        {

            if(Session["DtCargosORGDES_fijo"] != null || Session["DtCargosORGDES_Opc"] != null)
            {
                DtCargosORGDES_fijo = (DataTable)Session["DtCargosORGDES_fijo"];
                DtCargosORGDES_Opc = (DataTable)Session["DtCargosORGDES_Opc"];

                string wmod = rdModalidad.SelectedValue.Trim();
                if (Session["DtSeleccionFCL"] != null)
                {
                    DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                    wmod = "FCL";
                }

                if (Session["DtSeleccionLCL"] != null)
                {
                    DtSeleccionLCL = (DataTable)Session["DtSeleccionLCL"];
                    wmod = "LCL";
                }

                if (Session["DtSeleccionAE"] != null)
                {
                    DtSeleccionAE = (DataTable)Session["DtSeleccionAE"];
                    wmod = "AIR";
                }
                switch (wmod)
                {
                    case "FCL":

                        XXModal.Value = "FCL";

                        foreach (GridViewRow row in grdCargosOrgDesFijo.Rows)
                        {
                            System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                            DataRow[] rg = DtCargosORGDES_fijo.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                            System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                            System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");

                            decimal wValor = Convert.ToDecimal(Valor.Text);
                            decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                            rg[0]["MARGEN_SUGERIDO"] = wMargenVlr;

                        }
                        foreach (GridViewRow row in grdCargosOrgDesOpc.Rows)
                        {
                            System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                            DataRow[] rg = DtCargosORGDES_Opc.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                            System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                            System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");

                            decimal wValor = Convert.ToDecimal(Valor.Text);
                            decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                            System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelCOD");
                            if (wchkSel.Checked == true)
                            {
                                rg[0]["MARGEN_SUGERIDO"] = wMargenVlr;
                            }

                        }
                        break;
                    case "LCL":

                        XXModal.Value = "LCL";

                        foreach (GridViewRow row in grdCargosOrgDesFijo.Rows)
                        {
                            System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                            DataRow[] xrg = DtCargosORGDES_fijo.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                            System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                            System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                            System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");

                            decimal wValor = Convert.ToDecimal(Valor.Text);
                            decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                            xrg[0]["MARGEN_SUGERIDO"] = wMargenVlr;

                        }
                        foreach (GridViewRow row in grdCargosOrgDesOpc.Rows)
                        {
                            System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                            DataRow[] xrg = DtCargosORGDES_Opc.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                            System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                            System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");

                            decimal wValor = Convert.ToDecimal(Valor.Text);
                            decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                            System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelCOD");
                            if (wchkSel.Checked == true)
                            {
                                xrg[0]["MARGEN_SUGERIDO"] = wMargenVlr;
                            }
                        }
                        break;
                    case "BB":
                        XXModal.Value = "BB";
                        break;
                    case "AIR":
                        XXModal.Value = "AE";

                        foreach (GridViewRow row in grdCargosOrgDesFijo.Rows)
                        {
                            System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                            DataRow[] rg = DtCargosORGDES_fijo.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                            System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                            System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");

                            decimal wValor = Convert.ToDecimal(Valor.Text);
                            decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                            rg[0]["MARGEN_SUGERIDO"] = wMargenVlr;
                        }

                        foreach (GridViewRow row in grdCargosOrgDesOpc.Rows)
                        {
                            System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                            DataRow[] rg = DtCargosORGDES_Opc.Select("CODIGO_CT='" + numct.Text.Trim() + "'", "");
                            System.Web.UI.WebControls.TextBox Valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                            System.Web.UI.WebControls.TextBox MargenVlr = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");

                            decimal wValor = Convert.ToDecimal(Valor.Text);
                            decimal wMargenVlr = Convert.ToDecimal(MargenVlr.Text);

                            System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelCOD");
                            if (wchkSel.Checked == true)
                            {
                                rg[0]["MARGEN_SUGERIDO"] = wMargenVlr;
                            }
                        }
                        break;
                    case "TT":
                        XXModal.Value = "TT";
                        break;

                }
                if (rdImpExp_Exw.SelectedValue != null && rdImpExp_Exw.SelectedValue != "")
                {
                    string strSQL = "", ImpExp = "", tam = "", lna = "", pod = "", pol = "", modal = "", pais = "", cliente = "", proveedor = "", tipocnt="";
                    int Cuenta = 1;
                    ImpExp = rdImpExp_Exw.SelectedValue.Trim();
                    modal = rdModalidad.SelectedValue.Trim() != "" ? rdModalidad.SelectedValue.Trim() : "";
                    tam = rdTipoCntrExw.SelectedValue.Trim() != "" ? rdTipoCntrExw.SelectedValue.Trim() : "";
                    pod = cboDestExw.SelectedValue.Trim() != "" ? cboDestExw.SelectedValue.Trim() : "";
                    pol = cboOrigenExw.SelectedValue.Trim() != "" ? cboOrigenExw.SelectedValue.Trim() : "";
                    pais = rdPais.SelectedValue.Trim() != "" ? rdPais.SelectedValue.Trim() : "";
                    cliente = cboClienteOrgDest.SelectedValue.Trim() != "" ? cboClienteOrgDest.SelectedValue.Trim() : "";
                    proveedor = cboProveedOrgDest.SelectedValue.Trim() != "" ? cboProveedOrgDest.SelectedValue.Trim() : "";


                    DataTable DtCargos = new DataTable();

                    //if (rdModalidad.SelectedValue == "FCL")
                    //{
                    //    foreach (RadComboBoxItem rcbItem in rdTipoCntrExw.Items)
                    //    {
                    //        if (rcbItem.Checked == true)
                    //        {
                    //            tam = rcbItem.Value.Trim();
                    //            strSQL = "Exec sp_busca_TarifaCargosORIG_DEST " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "'";
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    strSQL = "Exec sp_busca_TarifaCargosORIG_DEST " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "'";
                    //}

                    DataTable DtCargosoRdS = new DataTable();

                    if (rdModalidad.SelectedValue == "FCL")
                    {
                        foreach (RadComboBoxItem rcbItem in rdTamCntrExw.Items)
                        {
                            if (rcbItem.Checked == true)
                            {
                                if (rcbItem.Value == "NOR")
                                {
                                    tipocnt = "";
                                    tam = rcbItem.Value.Trim();
                                    strSQL = "Exec sp_busca_TarifaCargosORIG_DEST " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "','" + tipocnt + "'";
                                    DtCargosoRdS = GetData(strSQL);
                                    foreach (DataRow rg in DtCargosoRdS.Rows)
                                    {
                                        DtCargos.Rows.Add(rg.ItemArray);
                                    }
                                }
                                else
                                {
                                    foreach (RadComboBoxItem TcItem in rdTipoCntrExw.Items)
                                    {
                                        if (TcItem.Checked == true)
                                        {
                                            tipocnt = TcItem.Value.Trim();
                                            tam = rcbItem.Value.Trim();
                                            strSQL = "Exec sp_busca_TarifaCargosORIG_DEST " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "','" + tipocnt + "'";
                                            DtCargosoRdS = GetData(strSQL);
                                            foreach (DataRow rg in DtCargosoRdS.Rows)
                                            {
                                                DtCargos.Rows.Add(rg.ItemArray);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                        strSQL = "Exec sp_busca_TarifaCargosORIG_DEST " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "','" + tipocnt + "'";

                    DtCargos = GetData(strSQL);
                    if (DtCargos.Rows.Count > 0)
                    {

                        DataRow[] rgF = DtCargos.Select("CARGO_FIJO = 1", "");
                        if (rgF.Length > 0)
                        {
                            foreach (DataRow rw in rgF)
                            {
                                DataRow rf;

                                rf = DtCargosORGDES_fijo.NewRow();
                                rf["NUMERO_CT"] = rw["NUMERO_CT"];
                                rf["CODIGOGP"] = rw["CODIGOGP"];
                                rf["CODIGO"] = rw["CODIGO"];
                                rf["LINEA"] = rw["LINEA"];
                                rf["AGENTE"] = rw["AGENTE"];
                                rf["OBSERVA"] = rw["OBSERVA"];
                                rf["MINIMA"] = rw["MINIMA"];
                                rf["MARGEN_MINIMA"] = rw["MARGEN_MINIMA"];
                                rf["COMENTARIO"] = rw["COMENTARIO"];
                                rf["VALOR"] = rw["VALOR"];
                                rf["NOMBRE"] = rw["NOMBRE"];
                                rf["PTO_ORI"] = rw["PTO_ORI"];
                                rf["PTO_DES"] = rw["PTO_DES"];
                                rf["MODALIDAD"] = rw["MODALIDAD"];
                                rf["COMODITY"] = rw["COMODITY"];
                                rf["MONEDA"] = rw["MONEDA"];
                                rf["F_VALIDA"] = rw["F_VALIDA"];
                                rf["FECHA"] = rw["FECHA"];
                                rf["IB"] = rw["IB"];
                                rf["COBRO_POR"] = rw["COBRO_POR"];
                                rf["MARGEN_SUGERIDO"] = rw["MARGEN_SUGERIDO"];
                                rf["NUM_ITEM"] = rw["NUM_ITEM"];
                                rf["CODIGO_CT"] = rw["CODIGO_CT"];
                                rf["CARGO_FIJO"] = rw["CARGO_FIJO"];
                                rf["CNTR20"] = rw["CNTR20"];
                                rf["CNTR40"] = rw["CNTR40"];
                                rf["CNTR45"] = rw["CNTR45"];

                                DtCargosORGDES_fijo.Rows.Add(rf);
                            }
                        }

                        rgF = DtCargos.Select("CARGO_FIJO = 0", "");
                        if (rgF.Length > 0)
                        {
                            foreach (DataRow rw in rgF)
                            {
                                DataRow rf;

                                rf = DtCargosORGDES_Opc.NewRow();
                                rf["NUMERO_CT"] = rw["NUMERO_CT"];
                                rf["CODIGOGP"] = rw["CODIGOGP"];
                                rf["CODIGO"] = rw["CODIGO"];
                                rf["LINEA"] = rw["LINEA"];
                                rf["AGENTE"] = rw["AGENTE"];
                                rf["OBSERVA"] = rw["OBSERVA"];
                                rf["MINIMA"] = rw["MINIMA"];
                                rf["MARGEN_MINIMA"] = rw["MARGEN_MINIMA"];
                                rf["COMENTARIO"] = rw["COMENTARIO"];
                                rf["VALOR"] = rw["VALOR"];
                                rf["NOMBRE"] = rw["NOMBRE"];
                                rf["PTO_ORI"] = rw["PTO_ORI"];
                                rf["PTO_DES"] = rw["PTO_DES"];
                                rf["MODALIDAD"] = rw["MODALIDAD"];
                                rf["COMODITY"] = rw["COMODITY"];
                                rf["MONEDA"] = rw["MONEDA"];
                                rf["F_VALIDA"] = rw["F_VALIDA"];
                                rf["FECHA"] = rw["FECHA"];
                                rf["IB"] = rw["IB"];
                                rf["COBRO_POR"] = rw["COBRO_POR"];
                                rf["MARGEN_SUGERIDO"] = rw["MARGEN_SUGERIDO"];
                                rf["NUM_ITEM"] = rw["NUM_ITEM"];
                                rf["CODIGO_CT"] = rw["CODIGO_CT"];
                                rf["CARGO_FIJO"] = rw["CARGO_FIJO"];
                                rf["CNTR20"] = rw["CNTR20"];
                                rf["CNTR40"] = rw["CNTR40"];
                                rf["CNTR45"] = rw["CNTR45"];
                                DtCargosORGDES_Opc.Rows.Add(rf);
                            }

                        }
                    }

                    grdCargosOrgDesFijo.DataSource = DtCargosORGDES_fijo;
                    grdCargosOrgDesFijo.DataBind();
                    Session["DtCargosORGDES_fijo"] = DtCargosORGDES_fijo;

                    grdCargosOrgDesOpc.DataSource = DtCargosORGDES_Opc;
                    grdCargosOrgDesOpc.DataBind();
                    Session["DtCargosORGDES_Opc"] = DtCargosORGDES_Opc;

                }

            }

        }

        protected void cboModalZipCode_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboModalZipCode.SelectedValue != "" && cboModalZipCode.SelectedValue != null)
            {
                if (cboModalZipCode.SelectedValue == "FCL")
                {
                    cboTamCntrZipCode.Enabled = true;
                    cboTipocntrZipCode.Enabled = true;
                }
                else
                {
                    cboTamCntrZipCode.Enabled = false;
                    cboTipocntrZipCode.Enabled = false;
                }
            }
        }

        private readonly HttpClient client = new HttpClient();
        public async Task<string> getZipcode(string wZipCode)
        {
            try
            {
                string zipCode = wZipCode;
                string apiKey = "6tX4amDy6NmOxbdxmtEn2yExXhxhEc8S5wmw99PoSXFQRVKJVan3KnsusUEzKep9";     //Codigo entregado por zIPCODEAPI despues de registrarse
                string url = $"https://www.zipcodeapi.com/rest/{apiKey}/info.json/{zipCode}/degrees";

                string response = await client.GetStringAsync(url);

                string jsonIden = Convert.ToString(JsonConvert.SerializeObject(response));
                string valorTs = jsonIden.Replace(@"{", "").Replace("}", "").Replace(@"\\\", "").Replace("[","").Replace("]", "").Replace("\n","");
                string[] wdatos = jsonIden.Split(',');
                string[] City = wdatos[3].Split(':');
                string[] estado = wdatos[4].Split(':');

                string cadena = City[1].Trim().Replace(@"\\\", "") + "," + estado[1].Trim().Replace(@"\\\", "");
                //string city = jsonIden["city"]?.ToString();
                //string state = jsonIden["state"]?.ToString();

                return cadena.Replace("\"", "").Replace("\\", "");
            }
            catch (Exception ex)
            {
                // Manejo del error (opcionalmente loguea el error)
                return $"Error: {ex.Message}";
            }
        }

        protected void cboClienteZipCode_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string comando = "EXEC Sp_ConsultaProvCliente_Tarifa 0,'" + e.Text + "',''";
            DataTable DtProv = new DataTable();
            DtProv = GetData(comando);
            if (DtProv.Rows.Count > 0)
            {
                cboClienteZipCode.DataSource = null;
                cboClienteZipCode.DataSource = DtProv;
                cboClienteZipCode.DataTextField = "NOMBRE";
                cboClienteZipCode.DataValueField = "TERCERO";
                cboClienteZipCode.Font.Name = "verdana";
                cboClienteZipCode.Font.Size = 8;
                cboClienteZipCode.DataBind();
            }
        }

        protected void btnbuscaTrfZipCode_Click(object sender, EventArgs e)
        {
            Session["DtSeleccionCargosZIPCODE"] = null;
            Session["DtCargosORGZpc_fijo"] = null;
            Session["DtCargosORGZpc_Opc"] = null;
            DtCargosORGZpc_fijo.Clear();
            DtCargosORGZpc_Opc.Clear();

            if(Session["DtValor_MT"] != null)
            {
                DtValor_MT = (DataTable)Session["DtValor_MT"];
                DtValor_MT.Clear();
            }

            if (cboInbOutZipcode.SelectedValue != null && cboInbOutZipcode.SelectedValue != "")
            {
                string strSQL = "", ImpExp = "", tam = "", lna = "", pod = "", pol = "", modal = "", tipcntr = "", cliente = "", proveedor = "", zipcode = "";
                int Cuenta = 1;
                ImpExp = cboInbOutZipcode.SelectedValue.Trim();
                modal = cboModalZipCode.SelectedValue.Trim() != "" ? cboModalZipCode.SelectedValue.Trim() : "";
                tam = cboTamCntrZipCode.SelectedValue.Trim() != "" ? cboTamCntrZipCode.SelectedValue.Trim() : "";
                tipcntr = cboTipocntrZipCode.SelectedValue.Trim() != "" ? cboTipocntrZipCode.SelectedValue.Trim() : "";

                cliente = cboClienteZipCode.SelectedValue.Trim() != "" ? cboClienteZipCode.SelectedValue.Trim() : "";
                proveedor = cboProveeZipCode.SelectedValue.Trim() != "" ? cboProveeZipCode.SelectedValue.Trim() : "";
                zipcode = cbo_zipCode.SelectedValue.Trim() != "" ? cbo_zipCode.SelectedValue.Trim() : "";
                pod = cboPtoDestZipCode.SelectedValue.Trim();
                pol = cboPtoOrgZipCode.SelectedValue.Trim();
                lna = cboProveeZipCode.SelectedValue.Trim();

                DataTable DtCargos = new DataTable();

                if (cboModalZipCode.SelectedValue == "FCL")
                {
                    foreach (RadComboBoxItem rcbItem in cboTamCntrZipCode.Items)
                    {
                        if (rcbItem.Checked == true)
                        {
                            DtCargos.Clear();
                            tam = rcbItem.Value.Trim();
                            strSQL = "Exec sp_busca_TarifaCargosZIPCODE " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "','" + zipcode + "','" + tipcntr + "'";
                            DtCargos = GetData(strSQL);
                            AgregarCargos_ZIPCODE(DtCargos, 1);
                        }
                    }
                }
                else
                {
                    strSQL = "Exec sp_busca_TarifaCargosZIPCODE " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "','" + zipcode + "','" + tipcntr + "'";
                    DtCargos = GetData(strSQL);
                    AgregarCargos_ZIPCODE(DtCargos, 1);
                }

                DtValor_MT = (DataTable)Session["DtValor_MT"];
                GrdZipCode.DataSource = DtValor_MT;
                GrdZipCode.DataBind();
                pod = cboDestinoZipCode.SelectedValue.Trim();
                pol = cboOrigenZipCode.SelectedValue.Trim();

                strSQL = "Exec Sp_busca_TarifaAdicionales_ZipCode " + ImpExp + ",'" + tam + "','" + lna + "','" + modal + "','" + pol + "','" + pod + "','" + cliente + "','" + proveedor + "','" + zipcode + "','" + tipcntr + "'";
                DtCargos = GetData(strSQL);


                if (DtCargos.Rows.Count > 0)
                {
                    DtCargosORGZpc_fijo = GetData("SELECT NUMERO_CT, NOMBRE, AGENTE, VALOR, OBSERVA, MONEDA, CODIGOGP, COBRO_POR AS COBRO, '' FRECU, '' DIASTRA, LINEA, PTO_ORI, CODIGO, F_VALIDA AS FECHAV, 0 COSTO1, 0 CMINIMA, MINIMA, PTO_DES,0 SELEC1, MARGEN_SUGERIDO AS MARGEN_UT, 0 PROFIT_AGT, '' TIPOCNTR, 0 DIAS_LIBRES_20, 0 DIAS_LIBRES_40, '' CONTRATO, COMODITY, FECHA, CARGO_FIJO, COMENTARIO FROM TARIFA_ADICIONALES WHERE 1=2");
                    DtCargosORGZpc_Opc = GetData("SELECT NUMERO_CT, NOMBRE, AGENTE, VALOR, OBSERVA, MONEDA, CODIGOGP, COBRO_POR AS COBRO, '' FRECU, '' DIASTRA, LINEA, PTO_ORI, CODIGO, F_VALIDA AS FECHAV, 0 COSTO1, 0 CMINIMA, MINIMA, PTO_DES,0 SELEC1, MARGEN_SUGERIDO AS MARGEN_UT, 0 PROFIT_AGT, '' TIPOCNTR, 0 DIAS_LIBRES_20, 0 DIAS_LIBRES_40, '' CONTRATO, COMODITY, FECHA, CARGO_FIJO, COMENTARIO FROM TARIFA_ADICIONALES WHERE 1=2");

                    DataRow[] rgF = DtCargos.Select("CARGO_FIJO = 1", "");
                    if (rgF.Length > 0)
                    {
                        Pnzpfijos.Visible = true;
                        foreach (DataRow rw in rgF)
                        {
                            DtCargosORGZpc_fijo.Rows.Add(rw.ItemArray);
                        }
                    }

                    rgF = DtCargos.Select("CARGO_FIJO = 0", "");
                    if (rgF.Length > 0)
                    {
                        PnzpOpc.Visible = true;
                        foreach (DataRow rw in rgF)
                        {
                            DtCargosORGZpc_Opc.Rows.Add(rw.ItemArray);
                        }

                    }
                }

                grdZipCodeFijo.DataSource = DtCargosORGZpc_fijo;
                grdZipCodeFijo.DataBind();
                grdZipCodeOpc.DataSource = DtCargosORGZpc_Opc;
                grdZipCodeOpc.DataBind();
                Session["DtCargosORGZpc_fijo"] = DtCargosORGZpc_fijo;
                Session["DtCargosORGZpc_Opc"] = DtCargosORGZpc_Opc;

                DtULSHandling.Clear();
                ImpExp = "1";
                strSQL = "Exec sp_busca_Tarifa_ULSHandling " + ImpExp + ",'FCL',''";

                DtULSHandling = GetData(strSQL);
                if (DtULSHandling.Rows.Count > 0)
                {
                    GrvULSh.DataSource = DtULSHandling;
                    GrvULSh.DataBind();

                    if (GrvULSh.Rows.Count > 0)
                    {
                        foreach (GridViewRow wrow in GrvULSh.Rows)
                        {
                            System.Web.UI.WebControls.TextBox MINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMINIMA");
                            System.Web.UI.WebControls.TextBox CMINIMA = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtMARGENMINIMA");
                            System.Web.UI.WebControls.TextBox cNombre = (System.Web.UI.WebControls.TextBox)wrow.FindControl("txtNOMBRE");
                            System.Web.UI.WebControls.DropDownList wdrop = (System.Web.UI.WebControls.DropDownList)wrow.FindControl("drpCobropor");

                            decimal wvalor = Convert.ToDecimal(MINIMA.Text);
                            if (wvalor == 0)
                            {
                                CMINIMA.ReadOnly = true;
                            }

                            if (cNombre.Text.Trim() == "COLLECT FEE")
                            {
                                wdrop.Items.Add(new ListItem("PORCENTAJE"));
                            }
                            else
                            {
                                wdrop.Items.Add(new ListItem("BL"));
                                wdrop.Items.Add(new ListItem("CNTR"));
                                wdrop.Items.Add(new ListItem("EMBARQUE"));
                            }
                        }
                    }
                    Session["DtULSHandling"] = DtULSHandling;
                }
            }
        }

        protected void btnVPreviaZipCode_Click(object sender, EventArgs e)
        {
            XXModal.Value = "FCL";
            tipoCotizacion = "M";
            Session["tipoCotizacion"] = tipoCotizacion;

            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                DtCargosORGZpc_fijo = (DataTable)Session["DtCargosORGZpc_fijo"];
                DtCargosORGZpc_Opc = (DataTable)Session["DtCargosORGZpc_Opc"];

                foreach (GridViewRow row in grdZipCodeFijo.Rows)
                {
                    //string Nitem = Convert.ToString(grdAdicionalFCLFIJOS.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                    System.Web.UI.WebControls.TextBox valMrg = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                    System.Web.UI.WebControls.TextBox tipocnt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtTIPOCNTR");
                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");

                    decimal wvalmrg = Convert.ToDecimal(valMrg.Text);

                    DataRow[] rg = DtCargosORGZpc_fijo.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");

                    //string cadena = "", wptoor = "", wptodst = "";
                    //cadena = rg[0]["PTO_ORI"].ToString().Trim();
                    //if (cadena == "")
                    //    wptoor = cboPtoOrgZipCode.Text.Trim();
                    //else
                    //    wptoor = rg[0]["PTO_ORI"].ToString().Trim();

                    //cadena = rg[0]["PTO_DES"].ToString().Trim();
                    //if (cadena == "")
                    //    wptodst = cboPtoDestZipCode.Text.Trim();
                    //else
                    //    wptodst = rg[0]["PTO_DES"].ToString().Trim();

                    if (rg.Length > 0)
                    {
                        DataRow RSel = DtSeleccionFCL.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                        RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                        RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                        RSel["VALOR"] = Convert.ToDecimal(rg[0]["VALOR"]) + wvalmrg;                                // rg[0]["VALOR"].ToString().Trim();
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["TIPOCNTR"] = rg[0]["TIPOCNTR"].ToString().Trim();

                        RSel["NUM_ITEM"] = 1;
                        RSel["FECHAV"] = rg[0]["FECHAV"].ToString().Trim();
                        RSel["DIAS_LIBRES_20"] = rg[0]["DIAS_LIBRES_20"].ToString().Trim();
                        RSel["DIAS_LIBRES_40"] = rg[0]["DIAS_LIBRES_40"].ToString().Trim();
                        RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                        RSel["COMENTARIOS"] = observa.Text.Trim();
                        RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                        RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                        RSel["COMODITY"] = rg[0]["COMODITY"].ToString().Trim();
                        RSel["COBRO"] = rg[0]["COBRO"].ToString().Trim();
                        //RSel["FRECU"] = rg[0]["FRECU"].ToString().Trim();
                        //RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                        RSel["FRECU"] = "0";
                        RSel["BL"] = 0;
                        RSel["DIASTRA"] = Convert.ToInt32(0);
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["COSTO1"] = Convert.ToDecimal(rg[0]["COSTO1"]);
                        RSel["CMINIMA"] = Convert.ToDecimal(rg[0]["CMINIMA"]);
                        RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]);
                        RSel["SELEC1"] = Convert.ToDecimal(rg[0]["SELEC1"]);
                        RSel["MARGEN_UT"] = wvalmrg;
                        RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                        RSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                        RSel["ZIPCODE"] = cbo_zipCode.SelectedValue.Trim();
                        RSel["DLIBRES_VENTA"] = 0;

                        string[] cad2 = cbo_zipCode.Text.Split('-');
                        if (cad2.Length > 0)
                            RSel["DOOR"] = cad2[1];

                        DtSeleccionFCL.Rows.Add(RSel);
                        Session["DtSeleccionFCL"] = DtSeleccionFCL;

                    }
                }

                foreach (GridViewRow row in grdZipCodeOpc.Rows)
                {
                    //string Nitem = Convert.ToString(grdAdicionOpc.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                    System.Web.UI.WebControls.TextBox tipocnt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtTIPOCNTR");

                    DataRow[] rg = DtCargosORGZpc_Opc.Select("NUMERO_CT='" + numct.Text.Trim() + "'", "");

                    System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelFCL");
                    //if (wchkSel.Checked == true)
                    //{
                    System.Web.UI.WebControls.TextBox nombre = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNOMBRE");
                    System.Web.UI.WebControls.TextBox valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                    System.Web.UI.WebControls.TextBox moneda = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMONEDA");
                    System.Web.UI.WebControls.TextBox cobro = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCOBRO");
                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                    System.Web.UI.WebControls.TextBox margUt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UT");
                    System.Web.UI.WebControls.TextBox linea = (System.Web.UI.WebControls.TextBox)row.FindControl("txtLINEA");
                    System.Web.UI.WebControls.TextBox fechav = (System.Web.UI.WebControls.TextBox)row.FindControl("txtFECHAV");

                    decimal wmargUt = Convert.ToDecimal(margUt.Text);

                    //decimal valcop = Convert.ToDecimal(valor.Text);
                    string comenta = observa.Text;

                    if (rg.Length > 0)
                    {
                        decimal wvalor = Convert.ToDecimal(rg[0]["VALOR"]);
                        decimal valcop = Convert.ToDecimal(rg[0]["MINIMA"]);
                        //decimal wmargen = Convert.ToDecimal(rg[0]["MARGEN_UT"]);
                        string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                        //string cadena = "", wptoor = "", wptodst = "";
                        //cadena = rg[0]["PTO_ORI"].ToString().Trim();
                        //if (cadena == "")
                        //    wptoor = cboPtoOrgZipCode.Text.Trim();
                        //else
                        //    wptoor = rg[0]["PTO_ORI"].ToString().Trim();

                        //cadena = rg[0]["PTO_DES"].ToString().Trim();
                        //if (cadena == "")
                        //    wptodst = cboPtoDestZipCode.Text.Trim();
                        //else
                        //    wptodst = rg[0]["PTO_DES"].ToString().Trim();

                        if (wcomenta != comenta)
                        {
                            rg[0]["OBSERVA"] = comenta;
                        }

                        DataRow RSel = DtSeleccionFCL.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = rg[0]["NOMBRE"].ToString().Trim();
                        RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                        RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                        RSel["COBRO"] = rg[0]["COBRO"].ToString().Trim();
                        RSel["COMENTARIOS"] = observa.Text.Trim();
                        RSel["VALOR"] = wvalor + wmargUt;
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["TIPOCNTR"] = rg[0]["TIPOCNTR"].ToString().Trim();
                        RSel["FECHAV"] = rg[0]["FECHAV"].ToString().Trim();
                        RSel["FRECU"] = "0";
                        RSel["BL"] = 0;
                        RSel["DIASTRA"] = 0;
                        RSel["COSTO1"] = 0;
                        RSel["MINIMA"] = 0;
                        RSel["CMINIMA"] = 0;
                        RSel["CMINIMA"] = 0;
                        RSel["MARGEN_UT"] = wmargUt;
                        RSel["PROFIT_AGT"] = 0;
                        RSel["DIAS_LIBRES_20"] = 0;
                        RSel["DIAS_LIBRES_40"] = 0;
                        RSel["NUM_ITEM"] = 1;
                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                        RSel["FECHA"] = Convert.ToDateTime(rg[0]["FECHA"]);
                        RSel["ZIPCODE"] = cbo_zipCode.SelectedValue.Trim();
                        string[] cad2 = cbo_zipCode.Text.Split('-');
                        if (cad2.Length > 0)
                            RSel["DOOR"] = cad2[1];

                        DtSeleccionFCL.Rows.Add(RSel);
                        Session["DtSeleccionFCL"] = DtSeleccionFCL;


                    }

                }
                if (DtSeleccionFCL.Rows.Count > 0)
                {
                    DataRow[] rg = DtSeleccionFCL.Select("CODIGOGP='02'", "");
                    if (rg.Length > 0)
                    {
                        ImprimeCotizacion("00", "FCL");
                        RadTabStrip1.Tabs[8].Selected = true;
                        RadMultiPage1.SelectedIndex = 8;
                        RadTabStrip1.Tabs[8].Visible = true;
                    }
                    else
                    {
                        RadTabStrip1.Tabs[6].Selected = true;
                        RadMultiPage1.SelectedIndex = 6;
                        RadTabStrip1.Tabs[6].Visible = true;
                    }
                }
            }
        }

        //protected async void txtZipCodeOrg_TextChanged(object sender, EventArgs e)
        //{
        //    string zipCode = txtZipCodeOrg.Text; // Suponiendo que tienes un TextBox para el código postal
        //    string result = await getZipcode(zipCode);
        //    txtLocalidadZCOrg.Text = result;
        //}

        //protected async void txtZipCodeDest_TextChanged(object sender, EventArgs e)
        //{
        //    string zipCode = txtZipCodeDest.Text; // Suponiendo que tienes un TextBox para el código postal
        //    string result = await getZipcode(zipCode);
        //    txtLocalidadZCODest.Text = result;
        //}

        protected void cboProveedOrgDest_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string comando = "EXEC Sp_ConsultaProveeedor_Adicionales '','" + e.Text + "'";
            DataTable DtProv = new DataTable();
            DtProv = GetData(comando);
            if (DtProv.Rows.Count > 0)

            {
                cboProveedOrgDest.DataSource = null;
                cboProveedOrgDest.DataSource = DtProv;
                cboProveedOrgDest.DataTextField = "NOMBRE";
                cboProveedOrgDest.DataValueField = "TERCERO";
                cboProveedOrgDest.Font.Name = "verdana";
                cboProveedOrgDest.Font.Size = 8;
                cboProveedOrgDest.DataBind();
            }
        }

        protected void cboProveeZipCode_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string comando = "EXEC Sp_ConsultaProvCliente_Tarifa 0,'','" + e.Text+ "'";
            DataTable DtProv = new DataTable();
            DtProv = GetData(comando);
            if (DtProv.Rows.Count > 0)
            {
                cboProveeZipCode.DataSource = null;
                cboProveeZipCode.DataSource = DtProv;
                cboProveeZipCode.DataTextField = "NOMBRE";
                cboProveeZipCode.DataValueField = "TERCERO";
                cboProveeZipCode.Font.Name = "verdana";
                cboProveeZipCode.Font.Size = 8;
                cboProveeZipCode.DataBind();
            }
        }

        protected void btnGastosLocalTT_Click(object sender, EventArgs e)
        {
            DtValor_TT.Clear();
            GrdValorTT.DataSource = null;

            if (cboOrigenT.SelectedValue != null && cboOrigenT.SelectedValue != "" && cboProvTerrt.SelectedValue != null && cboProvTerrt.SelectedValue != "")
            {
                string strSQL = "", tipo = "", tam = "", peso = "", pod = "", pol = "", modo = "", wtam = "", proveedor = "";

                peso = "0";
                pod = cboDestinoT.Text.Trim() != "" ? cboDestinoT.SelectedValue.Trim() : "";
                pol = cboOrigenT.SelectedValue.Trim() != "" ? cboOrigenT.SelectedValue.Trim() : "";
                modo = cboModalidadT.SelectedValue.Trim();
                string wpuerto = "";
                if (pol.Contains("BUN") || pod.Contains("BUN"))
                {
                    wpuerto = "COBUN";
                }

                if (pol.Contains("CTG") || pod.Contains("CTG"))
                {
                    wpuerto = "COCTG";
                }
                proveedor = cboProvTerrt.SelectedValue;
                foreach (RadComboBoxItem rcbItem in cboTamCntr.Items)
                {
                    if (rcbItem.Checked == true)
                    {
                        if (tam != "")
                        {
                            tam = tam + ",";
                        }

                        wtam = rcbItem.Value.Trim();
                        switch (wtam)
                        {
                            case "20ST":

                                tam = tam + "20";
                                break;
                            case "40ST":
                                tam = tam + "40";
                                break;
                            case "40HC":
                                tam = tam + "40";
                                break;
                            case "45HC":
                                tam = tam + "40";
                                break;
                            case "LTL":
                                tam = tam + "LTL";
                                break;
                        }
                    }
                }

                string provee = "";
                if (cboProvTerrt.SelectedValue != "" && cboProvTerrt.SelectedValue != null)
                    provee = cboProvTerrt.SelectedValue;

                DataTable DtCargos = new DataTable();
                //strSQL = "EXEC Sp_busca_valor_tt '" + pol + "','" + pod + "','" + tipo + "','" + tam + "','" + provee + "','" + peso + "','" + modo + "'";
                //DtValor_TT = GetData(strSQL);

                if (DtValor_TT.Rows.Count == 0)
                {

                    DtAdicionalesTRTFIJOS = DtValor_MT.Copy();
                    DtAdicionalesTRTFIJOS.Clear();
                    DtAdicionalesTRTFOPC = DtValor_MT.Copy();
                    DtAdicionalesTRTFOPC.Clear();

                    DtAdicionalesTRTFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_TT '" + tam + "','" + provee + "','" + modo + "', 1,'" + wpuerto + "'");
                    DtAdicionalesTRTFOPC = GetData("EXEC sp_busca_TarifaAdicionales_TT '" + tam + "','" + provee + "','" + modo + "', 0,'" + wpuerto + "'");
                    if (DtAdicionalesTRTFIJOS.Rows.Count > 0)
                    {
                        foreach (DataRow rp in DtAdicionalesTRTFIJOS.Rows)
                        {
                            rp["PTO_ORI"] = cboOrigenT.Text.Trim();
                            rp["PTO_DES"] = cboDestinoT.Text.Trim();
                        }

                        lblCrgFijoTT.Visible = true;
                        GrdTerrestreFijo.DataSource = DtAdicionalesTRTFIJOS;
                        GrdTerrestreFijo.DataBind();
                    }
                    if (DtAdicionalesTRTFOPC.Rows.Count > 0)
                    {
                        foreach (DataRow rp in DtAdicionalesTRTFOPC.Rows)
                        {
                            rp["PTO_ORI"] = cboOrigenT.Text.Trim();
                            rp["PTO_DES"] = cboDestinoT.Text.Trim();
                        }
                        lblCrgOpcTT.Visible = true;
                        GrdTerrestreOpc.DataSource = DtAdicionalesTRTFOPC;
                        GrdTerrestreOpc.DataBind();
                    }


                    Session["DtAdicionalesTRTFIJOS"] = DtAdicionalesTRTFIJOS;
                    Session["DtAdicionalesTRTFOPC"] = DtAdicionalesTRTFOPC;
                }
                else
                {
                    RadNotificationMensajes.Show("No se encontraron tarifas con estos requerimientos");
                }
            }
            else
            {
                RadNotificationMensajes.Show("Los datos de Origen, Destino y Proveedor son olbigatorios, por favor verifique !!");
            }
        }

        protected void chkAllAE_CheckedChanged(object sender, EventArgs e)
        {
            if (Session["DtValor_AT"] != null)
            {
                DtValor_AT = (DataTable)Session["DtValor_AT"];
                if (chkAllAE.Checked == true)
                {
                    grdAdicionalATFIJOS.Visible = false;
                    titAdFijos.Visible = false;
                }
                else
                {
                    grdAdicionalATFIJOS.Visible = true;
                    titAdFijos.Visible = true;
                }
            }
        }

        protected void cbo_zipCode_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string comando = "EXEC Sp_ConsultaZipCode";
            DataTable DtProv = new DataTable();
            DtProv = GetData(comando);
            if (DtProv.Rows.Count > 0)
            {
                cbo_zipCode.DataSource = null;
                cbo_zipCode.DataSource = DtProv;
                cbo_zipCode.DataTextField = "NOMBRE";
                cbo_zipCode.DataValueField = "CODIGO";
                cbo_zipCode.Font.Name = "verdana";
                cbo_zipCode.Font.Size = 8;
                cbo_zipCode.DataBind();
            }
        }

        protected void GrdZipCode_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                DataRow[] Dr;

                //ActualizaGrillaFCL(0);

                if (Session["DtValor_MT"] != null)
                {
                    DtValor_MT = (DataTable)Session["DtValor_MT"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = GrdValorMT.Rows[index];

                            KeyValor = GrdValorMT.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtValor_MT.Select("NUMERO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                Dr[0].AcceptChanges();

                                Session["DtValor_MT"] = DtValor_MT;
                                GrdValorMT.DataSource = DtValor_MT;
                                GrdValorMT.DataBind();
                            }

                            break;
                        case "Seleccionar":

                            int indice = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemA = GrdValorMT.Rows[indice];

                            KeyValor = GrdValorMT.DataKeys[indice].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtValor_MT.Select("NUMERO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {
                                //txtCodigoAllin.Text = "";
                                //txtNombreAllin.Text = "";
                                //txtMonedaAllin.Text = "";
                                //txtTarifaAllin.Text = "";
                                //txtMargenAllin.Text = "0";
                                //txtFechaAllin.Text = "";
                                //txtCobroPorAllin.Text = "";

                                string ImpExp = cboInbOutZipcode.SelectedValue.Trim();

                                CodOrg.Value = Dr[0]["PTO_ORI"].ToString().Trim();
                                CodDest.Value = Dr[0]["PTO_DES"].ToString().Trim();
                                Codagt.Value = Dr[0]["AGENTE"].ToString().Trim();
                                Codlna.Value = Dr[0]["LINEA"].ToString().Trim();
                                Codcnt.Value = Dr[0]["TIPOCNTR"].ToString().Trim();

                                string tam = Dr[0]["TIPOCNTR"].ToString().Trim();
                                string lna = Dr[0]["LINEA"].ToString().Trim();

                                DtValor_MT = (DataTable)Session["DtValor_MT"];
                                //DtRecargoALLin = DtValor_MT.Copy();
                                DtRecargoALLin = GetData("EXEC sp_busca_TarifaALLIN '','','', 1,''");
                                //DtRecargoALLin.Clear();

                                foreach (RadComboBoxItem rcbItem in cboTamCntrZipCode.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        tam = rcbItem.Value.Trim();
                                        DataTable DtCargos = new DataTable();
                                        if (CodOrg.Value.Contains("CTG") || CodOrg.Value.Contains("CARTAGENA") || CodOrg.Value.Contains("BUN") || CodOrg.Value.Contains("BUENAVENTURA"))
                                        {
                                            DtCargos = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 1,'" + cboDestinoZipCode.SelectedValue.Trim() + "'");  // con el pto CTG o BUN
                                        }
                                        else
                                        {
                                            DtCargos = GetData("EXEC sp_busca_TarifaALLIN '" + ImpExp + "','" + tam + "','" + lna + "', 1,''");
                                        }

                                        if (DtCargos.Rows.Count > 0)
                                        {
                                            foreach (DataRow rg in DtCargos.Rows)
                                            {
                                                DtRecargoALLin.Rows.Add(rg.ItemArray);
                                            }
                                        }

                                    }
                                }

                                if (DtRecargoALLin.Rows.Count > 0)
                                {
                                    GrvAllinFCL.DataSource = DtRecargoALLin;
                                    GrvAllinFCL.DataBind();
                                    Session["DtRecargoALLin"] = DtRecargoALLin;
                                }

                                //DtAdicionalesFCLFIJOS = DtValor_MT.Copy();
                                DtAdicionalesFCLFIJOS = GetData("EXEC sp_busca_TarifaAdicionales_FCL '','','', 0, 1,''");   //  Inicializar el Datatable para agregar item automatico 'DtRecargoALLin.Rows.Add(rg.ItemArray)'
                                DtAdicionalesFCLFIJOS.Clear();

                                foreach (RadComboBoxItem rcbItem in cboTamCntrZipCode.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        DataTable DtCargos = new DataTable();
                                        tam = rcbItem.Value.Trim();
                                        if (CodOrg.Value.Contains("CTG") || CodOrg.Value.Contains("CARTAGENA") || CodOrg.Value.Contains("BUN") || CodOrg.Value.Contains("BUENAVENTURA"))
                                        {
                                            DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 1,'" + cboDestinoZipCode.SelectedValue.Trim() + "'");  // con el pto CTG o BUN
                                        }
                                        else
                                        {
                                            DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 1, 1,''");
                                        }

                                        if (DtCargos.Rows.Count > 0)
                                        {
                                            foreach (DataRow rg in DtCargos.Rows)
                                            {
                                                DtAdicionalesFCLFIJOS.Rows.Add(rg.ItemArray);
                                            }
                                        }
                                    }
                                }


                                if (DtAdicionalesFCLFIJOS.Rows.Count > 0)
                                {
                                    foreach (DataRow dr in DtAdicionalesFCLFIJOS.Rows)
                                    {
                                        dr["PTO_ORI"] = Dr[0]["PTO_ORI"].ToString().Trim();
                                        dr["PTO_DES"] = Dr[0]["PTO_DES"].ToString().Trim();
                                        dr["AGENTE"] = Dr[0]["AGENTE"].ToString().Trim();
                                        dr["LINEA"] = Dr[0]["LINEA"].ToString().Trim();
                                        //dr["TIPOCNTR"] = Dr[0]["TIPOCNTR"].ToString().Trim();
                                    }
                                }

                                grdAdicionalFCLFIJOS.DataSource = DtAdicionalesFCLFIJOS;
                                grdAdicionalFCLFIJOS.DataBind();
                                chkAll.Checked = false;

                                Session["DtAdicionalesFCLFIJOS"] = DtAdicionalesFCLFIJOS;

                                //***** OPCIONALES ***
                                DtAdicionalesFCLFOPC = GetData("EXEC sp_busca_TarifaAdicionales_FCL '','','', 0, 1,''");   //  Inicializar el Datatable para agregar item automatico 'DtRecargoALLin.Rows.Add(rg.ItemArray)'
                                DtAdicionalesFCLFOPC.Clear();

                                foreach (RadComboBoxItem rcbItem in cboTamCntrZipCode.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        DataTable DtCargos = new DataTable();
                                        tam = rcbItem.Value.Trim();

                                        if (CodOrg.Value.Contains("CTG") || CodOrg.Value.Contains("CARTAGENA") || CodOrg.Value.Contains("BUN") || CodOrg.Value.Contains("BUENAVENTURA"))
                                        {
                                            DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 1,'" + cboDestinoZipCode.SelectedValue.Trim() + "'");  // con el pto CTG o BUN
                                        }
                                        else
                                        {
                                            DtCargos = GetData("EXEC sp_busca_TarifaAdicionales_FCL '" + ImpExp + "','" + tam + "','" + lna + "', 0, 1,''");
                                        }

                                        if (DtCargos.Rows.Count > 0)
                                        {
                                            foreach (DataRow rg in DtCargos.Rows)
                                            {
                                                DtAdicionalesFCLFOPC.Rows.Add(rg.ItemArray);
                                            }
                                        }
                                    }
                                }

                                if (DtAdicionalesFCLFOPC.Rows.Count > 0)
                                {
                                    foreach (DataRow dr in DtAdicionalesFCLFOPC.Rows)
                                    {
                                        dr["PTO_ORI"] = Dr[0]["PTO_ORI"].ToString().Trim();
                                        dr["PTO_DES"] = Dr[0]["PTO_DES"].ToString().Trim();
                                        dr["AGENTE"] = Dr[0]["AGENTE"].ToString().Trim();
                                        dr["LINEA"] = Dr[0]["LINEA"].ToString().Trim();
                                        //dr["TIPOCNTR"] = Dr[0]["TIPOCNTR"].ToString().Trim();
                                    }
                                }
                                grdAdicionOpc.DataSource = DtAdicionalesFCLFOPC;
                                grdAdicionOpc.DataBind();

                                Session["DtAdicionalesFCLFOPC"] = DtAdicionalesFCLFOPC;
                                //*****************
                                string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

                                //GrdValorMT.DataSource = DtValor_MT;
                                //GrdValorMT.DataBind();
                                //ActualizaSeleccionFCL();

                                if (Session["DtSeleccionFCL"] != null)
                                {
                                    DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                                    grdSeleccion.DataSource = DtSeleccionFCL;
                                    grdSeleccion.DataBind();
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void SelZpc_CheckedChanged(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.CheckBox wvalmargen = (System.Web.UI.WebControls.CheckBox)sender;

            GridView grid = ((GridView)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.CheckBox)sender).NamingContainer);

            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                string Nitem = Convert.ToString(GrdValorMT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);
                DataRow[] rg = DtSeleccionFCL.Select("NUMERO_CT='" + Nitem + "'", "");
                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelZpc");
                if (wchkSel.Checked == false)
                {
                    if (rg.Length > 0)
                    {
                        rg[0].Delete();
                        DtSeleccionFCL.AcceptChanges();
                        Session["DtSeleccionFCL"] = DtSeleccionFCL;
                        GrdSeleccionZP.DataSource = DtSeleccionFCL;
                        GrdSeleccionZP.DataBind();
                    }
                }
                else
                {
                    ActualizaGrillaZIPCODE(1, row);
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        GrdSeleccionZP.DataSource = DtSeleccionFCL;
                        GrdSeleccionZP.DataBind();
                    }
                }
            }
            else
            {
                ActualizaGrillaZIPCODE(1, row);
                if (Session["DtSeleccionFCL"] != null)
                {
                    DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                    GrdSeleccionZP.DataSource = DtSeleccionFCL;
                    GrdSeleccionZP.DataBind();
                }
            }
        }

        protected void cboPtoOrgZipCode_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+','+RTRIM(PAIS)) AS NOMBRE FROM PUERTO WHERE PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%' ORDER BY NMB";
            DtExterna = GetData(sqlSelectCommand);
            cboPtoOrgZipCode.ClearSelection();
            cboPtoOrgZipCode.Items.Clear();
            cboPtoOrgZipCode.DataSource = DtExterna;
            cboPtoOrgZipCode.DataTextField = "NOMBRE";
            cboPtoOrgZipCode.DataValueField = "CODIGO";
            cboPtoOrgZipCode.Font.Size = 8;
            cboPtoOrgZipCode.Font.Name = "Tahoma";
            cboPtoOrgZipCode.DataBind();
        }

        protected void cboPtoDestZipCode_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+','+RTRIM(PAIS)) AS NOMBRE FROM PUERTO WHERE PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%' ORDER BY NMB";
            DtExterna = GetData(sqlSelectCommand);
            cboPtoDestZipCode.ClearSelection();
            cboPtoDestZipCode.Items.Clear();
            cboPtoDestZipCode.DataSource = DtExterna;
            cboPtoDestZipCode.DataTextField = "NOMBRE";
            cboPtoDestZipCode.DataValueField = "CODIGO";
            cboPtoDestZipCode.Font.Size = 8;
            cboPtoDestZipCode.Font.Name = "Tahoma";
            cboPtoDestZipCode.DataBind();
        }

        protected void ActualizaGrillaZIPCODE(int proceso, GridViewRow row)   // 0 = remove items no checked,  1 no borra los items   
        {
            DtValor_MT = (DataTable)Session["DtValor_MT"];
            DtValor_AT = (DataTable)Session["DtValor_AT"];
            DtValor_TT = (DataTable)Session["DtValor_TT"];

            if (Session["DtSeleccionFCL"] != null)
            {
                DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
            }

            if (DtValor_MT.Rows.Count > 0)
            {
                if (DtSeleccionFCL.Rows.Count == 0)
                {
                    DtSeleccionFCL = DtValor_MT.Copy();
                    DtSeleccionFCL.Clear();
                }
                else
                {
                    System.Web.UI.WebControls.TextBox diflinea = (System.Web.UI.WebControls.TextBox)row.FindControl("txtLINEA");
                    DataRow[] diferente = DtSeleccionFCL.Select("LINEA <> '" + diflinea.Text.Trim() + "'", "");
                    if (diferente.Length > 0)
                    {
                        RadNotificationMensajes.Show("No puede seleccionar Lineas Maritimas o Agente Originador diferentes para cotizar !!");
                        return;
                    }
                }

                string Nitem = Convert.ToString(GrdZipCode.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

                DataRow[] rg = DtValor_MT.Select("NUMERO_CT='" + Nitem + "'", "");
                DataRow[] wrg = DtSeleccionFCL.Select("NUMERO_CT='" + Nitem + "'", "");
                if (wrg.Length > 0)
                {
                    wrg[0].Delete();
                    DtSeleccionFCL.AcceptChanges();
                }

                System.Web.UI.WebControls.CheckBox wchkSel = (System.Web.UI.WebControls.CheckBox)row.FindControl("SelZpc");
                if (wchkSel.Checked == true)
                {
                    System.Web.UI.WebControls.TextBox numct = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNUMERO_CT");
                    System.Web.UI.WebControls.TextBox nombre = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNOMBRE");
                    System.Web.UI.WebControls.TextBox agente = (System.Web.UI.WebControls.TextBox)row.FindControl("txtAGENTE");
                    System.Web.UI.WebControls.TextBox valor = (System.Web.UI.WebControls.TextBox)row.FindControl("txtVALOR");
                    System.Web.UI.WebControls.TextBox bl = (System.Web.UI.WebControls.TextBox)row.FindControl("txtBL");
                    System.Web.UI.WebControls.TextBox moneda = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMONEDA");
                    System.Web.UI.WebControls.TextBox cobro = (System.Web.UI.WebControls.TextBox)row.FindControl("txtCOBRO");
                    System.Web.UI.WebControls.TextBox observa = (System.Web.UI.WebControls.TextBox)row.FindControl("txtNotas");
                    System.Web.UI.WebControls.TextBox margUt = (System.Web.UI.WebControls.TextBox)row.FindControl("txtMARGEN_UTZP");
                    System.Web.UI.WebControls.TextBox profit = (System.Web.UI.WebControls.TextBox)row.FindControl("txtPROFIT_AGT");
                    System.Web.UI.WebControls.TextBox diastra = (System.Web.UI.WebControls.TextBox)row.FindControl("txtDIASTRA");
                    System.Web.UI.WebControls.TextBox linea = (System.Web.UI.WebControls.TextBox)row.FindControl("txtLINEA");
                    System.Web.UI.WebControls.TextBox fechav = (System.Web.UI.WebControls.TextBox)row.FindControl("txtFECHAV");

                    decimal wmargUt = Convert.ToDecimal(margUt.Text);
                    decimal wprofit = Convert.ToDecimal(profit.Text);
                    decimal wbl = Convert.ToDecimal(bl.Text);
                    string comenta = observa.Text;

                    if (rg.Length > 0)
                    {
                        decimal wvalor = Convert.ToDecimal(rg[0]["VALOR"]);
                        decimal valcop = Convert.ToDecimal(rg[0]["MINIMA"]);
                        decimal wmargen = Convert.ToDecimal(rg[0]["MARGEN_UT"]);
                        string wcomenta = rg[0]["OBSERVA"].ToString().Trim();

                        if (wmargen < wmargUt)
                        {
                            rg[0]["MARGEN_UT"] = wmargUt;
                        }

                        if (wmargUt > 0)
                        {
                            valcop = valcop + wmargUt;
                            //rg[0]["VALOR"] = valcop;
                        }
                        if (wprofit > 0)
                        {
                            valcop = valcop + wprofit;
                            //rg[0]["VALOR"] = valcop;
                        }
                        if (wcomenta != comenta)
                        {
                            rg[0]["OBSERVA"] = comenta;
                        }

                        DataRow RSel = DtSeleccionFCL.NewRow();
                        RSel["NUMERO_CT"] = rg[0]["NUMERO_CT"].ToString().Trim();
                        RSel["NOMBRE"] = "FLETE FCL";
                        RSel["PTO_ORI"] = rg[0]["PTO_ORI"].ToString().Trim();
                        RSel["PTO_DES"] = rg[0]["PTO_DES"].ToString().Trim()+", "+ rg[0]["DOOR"].ToString().Trim() + " ZIP CODE "+ rg[0]["ZIPCODE"].ToString().Trim();
                        RSel["AGENTE"] = rg[0]["AGENTE"].ToString().Trim();
                        RSel["LINEA"] = rg[0]["LINEA"].ToString().Trim();
                        RSel["VALOR"] = valcop;              //rg[0]["VALOR"].ToString().Trim();
                        RSel["MONEDA"] = rg[0]["MONEDA"].ToString().Trim();
                        RSel["TIPOCNTR"] = rg[0]["TIPOCNTR"].ToString().Trim();
                        RSel["NUM_ITEM"] = rg[0]["NUM_ITEM"].ToString().Trim();
                        RSel["FECHA"] = rg[0]["FECHA"].ToString().Trim();
                        RSel["FECHAV"] = rg[0]["FECHAV"].ToString().Trim();
                        RSel["DIAS_LIBRES_20"] = rg[0]["DIAS_LIBRES_20"].ToString().Trim();
                        RSel["DIAS_LIBRES_40"] = rg[0]["DIAS_LIBRES_40"].ToString().Trim();
                        RSel["OBSERVA"] = rg[0]["OBSERVA"].ToString().Trim();
                        RSel["COMENTARIOS"] = observa.Text.Trim();
                        RSel["CODIGOGP"] = rg[0]["CODIGOGP"].ToString().Trim();
                        RSel["CONTRATO"] = rg[0]["CONTRATO"].ToString().Trim();
                        RSel["COMODITY"] = rg[0]["COMODITY"].ToString().Trim();
                        RSel["COBRO"] = rg[0]["COBRO"].ToString().Trim();
                        RSel["FRECU"] = rg[0]["FRECU"].ToString().Trim();
                        RSel["DIASTRA"] = Convert.ToInt32(rg[0]["DIASTRA"]);
                        RSel["CODIGO"] = rg[0]["CODIGO"].ToString().Trim();
                        RSel["COSTO1"] = Convert.ToDecimal(rg[0]["COSTO1"]);
                        RSel["CMINIMA"] = Convert.ToDecimal(rg[0]["CMINIMA"]);
                        RSel["MINIMA"] = Convert.ToDecimal(rg[0]["MINIMA"]);
                        RSel["SELEC1"] = Convert.ToDecimal(rg[0]["SELEC1"]);
                        RSel["MARGEN_UT"] = Convert.ToDecimal(rg[0]["MARGEN_UT"]);
                        RSel["PROFIT_AGT"] = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                        RSel["BL"] = wbl;
                        RSel["CARGO_FIJO"] = Convert.ToInt32(rg[0]["CARGO_FIJO"]);
                        RSel["DOOR"] = rg[0]["DOOR"].ToString().Trim();
                        RSel["DELIVERY"] = rg[0]["DELIVERY"].ToString().Trim();
                        RSel["ZIPCODE"] = cbo_zipCode.SelectedValue.Trim();

                        DtSeleccionFCL.Rows.Add(RSel);
                        Session["DtSeleccionFCL"] = DtSeleccionFCL;

                    }
                }
                else
                {
                    if (rg.Length > 0)
                    {
                        if (proceso == 0)
                        {
                            DtValor_MT.Rows.Remove(rg[0]);
                            Session["DtValor_MT"] = DtValor_MT;
                        }
                    }
                }

            }


            Session["DtValor_MT"] = DtValor_MT;
            GrdValorMT.DataSource = DtValor_MT;
            GrdValorMT.DataBind();

            ActualizaSeleccionFCL();
        }

        protected void cboOrigenZipCode_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "select DISTINCT top 20 RTRIM(PTO_ORI) AS NOMBRE from TARIFA_ADICIONALES where CODIGOGP = '15' AND F_VALIDA>=CONVERT(DATETIME, DATEDIFF(DAY,1,GETDATE())) AND ZIPCODE='" + cbo_zipCode.SelectedValue.Trim() + "' AND PTO_ORI like '%" + e.Text + "%'";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboOrigenZipCode.DataSource = DTLinea;
            cboOrigenZipCode.DataTextField = "NOMBRE";
            cboOrigenZipCode.DataValueField = "NOMBRE";
            cboOrigenZipCode.DataBind();
        }

        protected void cboDestinoZipCode_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommandC = "select DISTINCT top 20 RTRIM(PTO_DES) AS NOMBRE from TARIFA_ADICIONALES where CODIGOGP = '15' AND F_VALIDA>=CONVERT(DATETIME, DATEDIFF(DAY,1,GETDATE())) AND ZIPCODE='" + cbo_zipCode.SelectedValue.Trim() + "' AND PTO_DES like '%" + e.Text + "%'";
            DataTable DTLinea = new DataTable();
            DTLinea = GetData(sqlSelectCommandC);
            cboDestinoZipCode.DataSource = DTLinea;
            cboDestinoZipCode.DataTextField = "NOMBRE";
            cboDestinoZipCode.DataValueField = "NOMBRE";
            cboDestinoZipCode.DataBind();
        }

        protected void cbo_zipCode_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cbo_zipCode.SelectedValue != null && cbo_zipCode.SelectedValue != "")
            {
                string sqlSelectCommandC = "select DISTINCT top 20 RTRIM(PTO_DES) AS NOMBRE from TARIFA_ADICIONALES where CODIGOGP = '15' AND F_VALIDA>=CONVERT(DATETIME, DATEDIFF(DAY,1,GETDATE())) AND ZIPCODE='" + cbo_zipCode.SelectedValue.Trim() + "'";
                DataTable DTLinea = new DataTable();
                DTLinea = GetData(sqlSelectCommandC);
                cboDestinoZipCode.DataSource = DTLinea;
                cboDestinoZipCode.DataTextField = "NOMBRE";
                cboDestinoZipCode.DataValueField = "NOMBRE";
                cboDestinoZipCode.DataBind();
            }
        }

        protected void txtMARGEN_UTZP_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtValor_MT"] != null)
            {
                DtValor_MT = (DataTable)Session["DtValor_MT"];
            }

            System.Web.UI.WebControls.TextBox wvalmargen = (System.Web.UI.WebControls.TextBox)sender;
            decimal valmarg = Convert.ToDecimal(wvalmargen.Text);

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            string Nitem = Convert.ToString(GrdZipCode.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

            DataRow[] rg = DtValor_MT.Select("NUMERO_CT='" + Nitem + "'", "");

            if (rg.Length > 0)
            {
                decimal valorg = Convert.ToDecimal(rg[0]["SELEC1"]);
                decimal valtrforg = Convert.ToDecimal(rg[0]["MINIMA"]);         //  Valor original de la tarifa
                if (valmarg < valorg)
                {
                    wvalmargen.Text = valorg.ToString().Trim();
                    RadNotificationMensajes.Show("El Margen no puede ser menor al establecido !!!");
                }
                else
                {
                    //ActualizaGrillaFCL(1, row);
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        if (DtSeleccionFCL.Rows.Count > 0)
                        {
                            DataRow[] wrg = DtSeleccionFCL.Select("NUMERO_CT='" + Nitem + "'", "");
                            if (wrg.Length > 0)
                            {
                                decimal wprofit = Convert.ToDecimal(rg[0]["PROFIT_AGT"]);
                                decimal wValBL = Convert.ToDecimal(rg[0]["BL"]);

                                wrg[0]["VALOR"] = valtrforg + valmarg + wprofit + wValBL;
                                wrg[0]["MARGEN_UT"] = valmarg;
                                Session["DtSeleccionFCL"] = DtSeleccionFCL;
                            }
                        }
                        GrdSeleccionZP.DataSource = DtSeleccionFCL;
                        GrdSeleccionZP.DataBind();
                    }
                }
            }
        }

        protected void cboClienteOrgDest_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string comando = "EXEC Sp_ConsultaProveeedor_Adicionales '"+ e.Text + "',''";
            DataTable DtProv = new DataTable();
            DtProv = GetData(comando);
            if (DtProv.Rows.Count > 0)

            {
                cboClienteOrgDest.DataSource = null;
                cboClienteOrgDest.DataSource = DtProv;
                cboClienteOrgDest.DataTextField = "NOMBRE";
                cboClienteOrgDest.DataValueField = "TERCERO";
                cboClienteOrgDest.Font.Name = "verdana";
                cboClienteOrgDest.Font.Size = 8;
                cboClienteOrgDest.DataBind();
            }
        }

        protected void AgregarCargos_OrgDest(DataTable DtCargos, int nitem)
        {
            int nrg = 1;
            if (Session["DtValor_MT"] != null)
            {
                DtValor_MT = (DataTable)Session["DtValor_MT"];
                foreach (DataRow wr in DtValor_MT.Rows)
                {
                    wr["NUM_ITEM"] = nrg;
                    nrg++;
                }
            }

            nitem = nrg;

            if (DtCargos.Rows.Count > 0)
            {

                foreach (DataRow rg in DtCargos.Rows)
                {
                    DataRow RSel = DtValor_MT.NewRow();

                    RSel["NUMERO_CT"] = rg["NUMERO_CT"].ToString().Trim();
                    RSel["NOMBRE"] = rg["NOMBRE"].ToString().Trim();
                    RSel["CODIGO"] = rg["CODIGO"].ToString().Trim();
                    RSel["CODIGOGP"] = rg["CODIGOGP"].ToString().Trim();

                    RSel["PTO_ORI"] = rg["PTO_ORI"].ToString().Trim();
                    RSel["PTO_DES"] = rg["PTO_DES"].ToString().Trim();

                    RSel["AGENTE"] = rg["AGENTE"].ToString().Trim();
                    RSel["LINEA"] = "";     // rg["LINEA"].ToString().Trim();
                    RSel["VALOR"] = Convert.ToDecimal(rg["VALOR"]);
                    RSel["MONEDA"] = rg["MONEDA"].ToString().Trim();
                    RSel["TIPOCNTR"] = "";
                    RSel["NUM_ITEM"] = 1;
                    RSel["FECHAV"] = rg["F_VALIDA"].ToString().Trim();
                    RSel["FECHA"] = rg["FECHA"].ToString().Trim();
                    RSel["DIAS_LIBRES_20"] = 0;
                    RSel["DIAS_LIBRES_40"] = 0;
                    RSel["OBSERVA"] = rg["OBSERVA"].ToString().Trim();
                    RSel["COMENTARIOS"] = rg["COMENTARIO"].ToString().Trim();
                    RSel["CONTRATO"] = "";
                    RSel["COMODITY"] = "";
                    RSel["COBRO"] = rg["COBRO_POR"].ToString().Trim();
                    RSel["FRECU"] = "";
                    RSel["DIASTRA"] = 0;
                    RSel["COSTO1"] = 0;
                    RSel["CMINIMA"] = Convert.ToDecimal(rg["MARGEN_MINIMA"]);
                    RSel["MINIMA"] = Convert.ToDecimal(rg["MINIMA"]) ;
                    RSel["SELEC1"] = 0;
                    RSel["BL"] = 0;
                    RSel["MARGEN_UT"] = Convert.ToDecimal(rg["MARGEN_SUGERIDO"]);
                    RSel["PROFIT_AGT"] = 0;
                    RSel["CARGO_FIJO"] = Convert.ToInt32(rg["CARGO_FIJO"]);
                    RSel["DLIBRES_VENTA"] = 0;

                    DtValor_MT.Rows.Add(RSel);
                    nitem++;
                }
                Session["DtValor_MT"] = DtValor_MT;
            }
        }

        protected void txtDLIBRESVENTA_TextChanged(object sender, EventArgs e)
        {
            if (Session["DtValor_MT"] != null)
            {
                DtValor_MT = (DataTable)Session["DtValor_MT"];
            }

            System.Web.UI.WebControls.TextBox DlibresV = (System.Web.UI.WebControls.TextBox)sender;
            int valdlibV = Convert.ToInt32(DlibresV.Text);

            GridView grid = ((GridView)((System.Web.UI.WebControls.TextBox)sender).NamingContainer.NamingContainer);
            GridViewRow row = ((GridViewRow)((System.Web.UI.WebControls.TextBox)sender).NamingContainer);

            string Nitem = Convert.ToString(GrdValorMT.DataKeys[row.RowIndex].Values["NUMERO_CT"]);

            DataRow[] rg = DtValor_MT.Select("NUMERO_CT='" + Nitem + "'", "");

            if (rg.Length > 0)
            {
                int valorg = Convert.ToInt32(rg[0]["DIAS_LIBRES_20"]);
                
                if (valdlibV > valorg)
                {
                    DlibresV.Text = "0";
                    RadNotificationMensajes.Show("Los dias libres de venta NO PUEDEN ser mayores a los de compra !!!");
                }
                else
                {
                    //ActualizaGrillaFCL(1, row);
                    if (Session["DtSeleccionFCL"] != null)
                    {
                        DtSeleccionFCL = (DataTable)Session["DtSeleccionFCL"];
                        if (DtSeleccionFCL.Rows.Count > 0)
                        {
                            DataRow[] wrg = DtSeleccionFCL.Select("NUMERO_CT='" + Nitem + "'", "");
                            if (wrg.Length > 0)
                            {

                                wrg[0]["DLIBRES_VENTA"] = valdlibV;
                                Session["DtSeleccionFCL"] = DtSeleccionFCL;
                            }
                        }
                        grdSeleccion.DataSource = DtSeleccionFCL;
                        grdSeleccion.DataBind();
                    }
                }
            }
        }
    }
}