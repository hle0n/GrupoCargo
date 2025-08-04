
using GrupoCargo.GenaralDao;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace GrupoCargo.ModFact
{
    public partial class frmCarga_Tarifas_dinam : System.Web.UI.Page
    {
        GeneralDAO gendao = new GeneralDAO();
        string empresa = "";
        DataTable DtTarifas = new DataTable();
        DataTable DtTrabajo = new DataTable();
        //DataTable DtTarifas = new DataTable();
        //DataTable DtTarifas = new DataTable();
        //DataTable DtTarifas = new DataTable();
        //DataTable DtTarifas = new DataTable();
        //DataTable DtTarifasSEG = new DataTable();


        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            if (!IsPostBack)
            {
                DtTarifas.Clear();
                Session["DtTarifas"] = DtTarifas;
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


        protected void cboPtoOrigen_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "";

            if (cboTrayecto.SelectedValue != "" && cboTrayecto.SelectedValue != null)
            {
                if (cboTipoTarifa.SelectedValue == "6" || cboTipoTarifa.SelectedValue == "7" || cboTipoTarifa.SelectedValue == "9" || cboTipoTarifa.SelectedValue == "3")
                {
                    if (cboInbound.SelectedValue == "1" && cboTrayecto.SelectedValue != "")
                        sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODEISO)) AS NOMBRE FROM PUERTO WHERE PAIS='" + cboTrayecto.SelectedValue + "' AND (PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%') ORDER BY NMB";

                    if (cboInbound.SelectedValue == "0")
                        sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODEISO)) AS NOMBRE FROM PUERTO WHERE PAIS='CO' AND (PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%') ORDER BY NMB";

                    if (cboInbound.SelectedValue == "2")
                        sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODEISO)) AS NOMBRE FROM PUERTO WHERE (PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%') ORDER BY NMB";
                }

                if (cboTipoTarifa.SelectedValue == "1")
                {
                    if (cboInbound.SelectedValue == "1")
                        sqlSelectCommand = "SELECT RTRIM(CODIGO) AS CODIGO, (RTRIM(NOMBRE)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODIGO)) AS NOMBRE FROM AIRPORT WHERE PAIS<>'CO' AND (CODIGO LIKE '" + e.Text + "%' OR NOMBRE LIKE '" + e.Text + "%') ORDER BY NOMBRE";

                    if (cboInbound.SelectedValue == "0")
                        sqlSelectCommand = "SELECT RTRIM(CODIGO) AS CODIGO, (RTRIM(NOMBRE)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODIGO)) AS NOMBRE FROM AIRPORT WHERE PAIS='CO' AND (CODIGO LIKE '" + e.Text + "%' OR NOMBRE LIKE '" + e.Text + "%') ORDER BY NOMBRE";

                    if (cboInbound.SelectedValue == "2")
                        sqlSelectCommand = "SELECT RTRIM(CODIGO) AS CODIGO, (RTRIM(NOMBRE)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODIGO)) AS NOMBRE FROM AIRPORT WHERE (CODIGO LIKE '" + e.Text + "%' OR NOMBRE LIKE '" + e.Text + "%') ORDER BY NOMBRE";
                }

                if (cboTipoTarifa.SelectedValue == "8" || cboTipoTarifa.SelectedValue == "10" || cboTipoTarifa.SelectedValue == "11" || cboTipoTarifa.SelectedValue == "12")
                {
                    sqlSelectCommand = "SELECT RTRIM(CODIGO) AS CODIGO, (RTRIM(DESCRIPC)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODIGO)) AS NOMBRE FROM CIUDAD WHERE PAIS='CO' AND (CODIGO LIKE '" + e.Text + "%' OR DESCRIPC LIKE '" + e.Text + "%') ORDER BY DESCRIPC";
                }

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
            else
            {
                rdNotificacion.Show("El Pais es obligatorio");
            }
        }


        protected void cboPtoDestino_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "";

            if (cboTrayecto.SelectedValue != "" && cboTrayecto.SelectedValue != null)
            {
                if (cboTipoTarifa.SelectedValue == "6" || cboTipoTarifa.SelectedValue == "7" || cboTipoTarifa.SelectedValue == "9" || cboTipoTarifa.SelectedValue == "3")
                {
                    if (cboInbound.SelectedValue == "1")
                        sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODEISO)) AS NOMBRE FROM PUERTO WHERE PAIS='CO' AND (PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%') ORDER BY NMB";

                    if (cboInbound.SelectedValue == "0")
                        sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODEISO)) AS NOMBRE FROM PUERTO WHERE PAIS='" + cboTrayecto.SelectedValue + "' AND (PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%') ORDER BY NMB";

                    if (cboInbound.SelectedValue == "2")
                        sqlSelectCommand = "SELECT RTRIM(CODEISO) AS CODIGO, (RTRIM(NMB)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODEISO)) AS NOMBRE FROM PUERTO WHERE (PRT LIKE '" + e.Text + "%' OR NMB LIKE '" + e.Text + "%') ORDER BY NMB";

                }

                if (cboTipoTarifa.SelectedValue == "1")
                {
                    if (cboInbound.SelectedValue == "1")
                        sqlSelectCommand = "SELECT RTRIM(CODIGO) AS CODIGO, (RTRIM(NOMBRE)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODIGO)) AS NOMBRE FROM AIRPORT WHERE PAIS='CO' AND (CODIGO LIKE '" + e.Text + "%' OR NOMBRE LIKE '" + e.Text + "%') ORDER BY NOMBRE";

                    if (cboInbound.SelectedValue == "0")
                        sqlSelectCommand = "SELECT RTRIM(CODIGO) AS CODIGO, (RTRIM(NOMBRE)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODIGO)) AS NOMBRE FROM AIRPORT WHERE PAIS<>'CO' AND (CODIGO LIKE '" + e.Text + "%' OR NOMBRE LIKE '" + e.Text + "%') ORDER BY NOMBRE";

                    if (cboInbound.SelectedValue == "2")
                        sqlSelectCommand = "SELECT RTRIM(CODIGO) AS CODIGO, (RTRIM(NOMBRE)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODIGO)) AS NOMBRE FROM AIRPORT WHERE (CODIGO LIKE '" + e.Text + "%' OR NOMBRE LIKE '" + e.Text + "%') ORDER BY NOMBRE";
                }

                if (cboTipoTarifa.SelectedValue == "8" || cboTipoTarifa.SelectedValue == "10" || cboTipoTarifa.SelectedValue == "11" || cboTipoTarifa.SelectedValue == "12")
                {
                    sqlSelectCommand = "SELECT RTRIM(CODIGO) AS CODIGO, (RTRIM(DESCRIPC)+'-'+RTRIM(PAIS)+'-'+RTRIM(CODIGO)) AS NOMBRE FROM CIUDAD WHERE PAIS='CO' AND (CODIGO LIKE '" + e.Text + "%' OR DESCRIPC LIKE '" + e.Text + "%') ORDER BY DESCRIPC";
                }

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
            else
            {
                rdNotificacion.Show("El Pais es obligatorio");
            }
        }

        protected void btnGrabarTarifa_Click(object sender, EventArgs e)
        {
            string[] cadarr;
            string cadena = "";
            bool grabo = false, finditem = false;
            string sqlSelectCommand = "";
            string loscodigos = "", wcodigo = "", Comando = "", numeroct = "";
            DataTable dtConsec = new DataTable();
            string consec1 = "";
            int cns1 = 1;

            DateTime lafecha = DateTime.Today.AddDays(-1);
            int consecutivo = 1;

            string Adufecha = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');

            if (rdFechaInicia.SelectedDate != null && rdFechaTermina.SelectedDate != null)
            {
                if (rdFechaInicia.SelectedDate < rdFechaTermina.SelectedDate)
                {
                    if (cboTipoTarifa.SelectedValue != "" && cboTipoTarifa.SelectedValue != null)
                    {
                        string wopcion = cboTipoTarifa.SelectedValue;
                        string impExp = cboInbound.SelectedValue;
                        string agente = cboProveedor.SelectedValue;
                        string pais = cboTrayecto.SelectedValue;
                        string Tcargo = cboTipoCargo.SelectedValue;
                        string Cliente = cboCliente.SelectedValue;

                        DtTarifas.Clear();

                        string tam = "";

                        switch (wopcion)
                        {
                            case "1":
                                sqlSelectCommand = "UPDATE VALOR_AT SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";   // TARIFAS AEREAS
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'AEREO'";

                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                numeroct = "AIR" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                if (Tcargo == "2")
                                {
                                    DtTarifas = GetData("SELECT * FROM VALOR_AT WHERE 1=2");
                                    foreach (GridViewRow wrow in GrdTarAIR.Rows)
                                    {
                                        CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                        if (wchkSel.Checked == true)
                                        {
                                            TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                            TextBox origen = (TextBox)wrow.FindControl("txtOrigen");
                                            TextBox destino = (TextBox)wrow.FindControl("txtDestino");
                                            TextBox linea = (TextBox)wrow.FindControl("txtLinea");
                                            TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                            TextBox cobropor = (TextBox)wrow.FindControl("txtCobro");
                                            TextBox frecu = (TextBox)wrow.FindControl("txtfrcia");
                                            TextBox transito = (TextBox)wrow.FindControl("txtD_Transito");
                                            TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                            TextBox profit = (TextBox)wrow.FindControl("txtPROFIT");
                                            TextBox minima = (TextBox)wrow.FindControl("txtMinima");
                                            TextBox mrgminima = (TextBox)wrow.FindControl("txtMrg_Minima");
                                            TextBox kg45 = (TextBox)wrow.FindControl("txtKG45");
                                            TextBox mrgkg45 = (TextBox)wrow.FindControl("txtMrg_KG45");
                                            TextBox kg100 = (TextBox)wrow.FindControl("txtKG100");
                                            TextBox mrgkg100 = (TextBox)wrow.FindControl("txtMrg_KG100");
                                            TextBox kg300 = (TextBox)wrow.FindControl("txtKG300");
                                            TextBox mrgkg300 = (TextBox)wrow.FindControl("txtMrg_KG300");
                                            TextBox kg500 = (TextBox)wrow.FindControl("txtKG500");
                                            TextBox mrgkg500 = (TextBox)wrow.FindControl("txtMrg_KG500");
                                            TextBox kg1000 = (TextBox)wrow.FindControl("txtKG1000");
                                            TextBox mrgkg1000 = (TextBox)wrow.FindControl("txtMrg_KG1000");
                                            //TextBox via = (TextBox)wrow.FindControl("txtVia"); 
                                            TextBox notascrm = (TextBox)wrow.FindControl("txtNOTASCMR");
                                            TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");

                                            wcodigo = elcodigo.Text.Trim();
                                            if (wcodigo != "")
                                            {
                                                if (loscodigos != "")
                                                    loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                                else
                                                    loscodigos = "'" + wcodigo + "'";
                                            }

                                                //****************  Adiciona los registros marcados **********

                                                DataRow rg = DtTarifas.NewRow();

                                                rg["AERO"] = cboLinea.SelectedValue.Trim();
                                                rg["CKG45"] = Convert.ToDecimal(mrgkg45.Text);
                                                rg["CKG100"] = Convert.ToDecimal(mrgkg100.Text);
                                                rg["CKG300"] = Convert.ToDecimal(mrgkg300.Text);
                                                rg["CKG500"] = Convert.ToDecimal(mrgkg500.Text);
                                                rg["CKG1000"] = Convert.ToDecimal(mrgkg1000.Text);
                                                rg["KG45"] = Convert.ToDecimal(kg45.Text);
                                                rg["KG100"] = Convert.ToDecimal(kg100.Text);
                                                rg["KG500"] = Convert.ToDecimal(kg500.Text);
                                                rg["KG1000"] = Convert.ToDecimal(kg1000.Text);
                                                rg["KG300"] = Convert.ToDecimal(kg300.Text);
                                                if (origen.Text.Contains("-"))
                                                {
                                                    cadarr = origen.Text.Split('-');
                                                    cadena = cadarr[2];
                                                }
                                                else
                                                    cadena = origen.Text.Trim();

                                                rg["AER_ORI"] = cadena.ToUpper();

                                                if (destino.Text.Contains("-"))
                                                {
                                                    cadarr = destino.Text.Split('-');
                                                    cadena = cadarr[2];
                                                }
                                                else
                                                    cadena = origen.Text.Trim();

                                                rg["AER_DES"] = cadena;

                                                rg["NUMERO_CT"] = numeroct;
                                                rg["CODIGOGP"] = "01";
                                                rg["CODIGO"] = "201";
                                                rg["AGENTE"] = agente;
                                                rg["OBSERVA"] = notascrm.Text.Trim().ToUpper();
                                                rg["CMINIMA"] = Convert.ToDecimal(mrgminima.Text);
                                                rg["MINIMA"] = Convert.ToDecimal(minima.Text);
                                                rg["COMENTARIO"] = notaclt.Text.Trim().ToUpper();
                                                rg["NOMBRE"] = nombre.Text.Trim().ToUpper();
                                                rg["IB"] = impExp;
                                                rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                                rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                                rg["DIASTRA"] = transito.Text;
                                                rg["FRECU"] = frecu.Text;
                                                rg["CONTRATO"] = "";
                                                rg["COSTO_VR"] = 0;
                                                rg["COSTO_PC"] = 0;
                                                rg["VENTA_VR"] = 0;
                                                rg["VENTA_PC"] = 0;
                                                rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                                rg["COMODITY"] = "";
                                                rg["BLOQUEAR"] = 0;
                                                rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                                rg["MARGEN_SUGERIDO"] = 0;
                                                rg["RECARGO_AGENTE"] = Convert.ToDecimal(profit.Text); ;
                                                rg["NUM_ITEM"] = consecutivo;
                                                rg["CODIGO_CT"] = numeroct + consecutivo.ToString().Trim();
                                                rg["CARGO_FIJO"] = 2;
                                                rg["NUMERO_CONTRATO"] = "";
                                                rg["VIA_PASAPOR"] = "";

                                                DtTarifas.Rows.Add(rg);

                                                consecutivo++;

                                        }

                                    }

                                    if (loscodigos != "")
                                        sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                    else
                                        sqlSelectCommand = "";

                                    if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                                    {
                                        rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                                    }
                                    else
                                    {
                                        grabo = GrabarInformacion(DtTarifas, "VALOR_AT", sqlSelectCommand);

                                        if (grabo)
                                            rdNotificacion.Show("Informacion Grabada correctamente !!");
                                        else
                                            rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }


                                }
                                else
                                {
                                    grabo = Prepara_Grabacion_Adicionales("01");
                                    if (grabo)
                                    {
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }
                                break;

                            case "2":
                                sqlSelectCommand = "UPDATE TARIFA_ADUANA SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";      // TARIFAS ADUANA
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'ADUANA'";

                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                numeroct = "CUS" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                if (Tcargo == "2")
                                {
                                    DtTarifas = GetData("SELECT * FROM TARIFA_ADUANA WHERE 1=2");
                                    foreach (GridViewRow wrow in GrdTarADU.Rows)
                                    {
                                        CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                        if (wchkSel.Checked == true)
                                        {
                                            finditem = true;
                                            TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                            TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                            TextBox cobropor = (TextBox)wrow.FindControl("txtCOBROPOR");
                                            TextBox modalidad = (TextBox)wrow.FindControl("txtMODALIDAD");
                                            TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                            TextBox minima = (TextBox)wrow.FindControl("txtMinima");
                                            TextBox mrgminima = (TextBox)wrow.FindControl("txtMrg_Minima");
                                            TextBox ventaprc = (TextBox)wrow.FindControl("txtVENTA_PORC");
                                            TextBox mrgSugerido = (TextBox)wrow.FindControl("txtMARGEN_SUGERIDO");
                                            TextBox notascrm = (TextBox)wrow.FindControl("txtNOTASCMR");
                                            TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");

                                            wcodigo = elcodigo.Text.Trim();
                                            if (wcodigo != "")
                                            {
                                                if (loscodigos != "")
                                                    loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                                else
                                                    loscodigos = "'" + wcodigo + "'";
                                            }
    
                                                //****************  Adiciona los registros marcados **********

                                                DataRow rg = DtTarifas.NewRow();

                                                rg["NUMERO_CT"] = numeroct;
                                                rg["CODIGOGP"] = impExp == "1" ? "08" : "9";
                                                rg["CODIGO"] = "240";
                                                rg["AGENTE"] = agente;
                                                rg["OBSERVA"] = notascrm.Text.Trim().ToUpper();
                                                rg["CMINIMA"] = 0;
                                                rg["MINIMA"] = Convert.ToDecimal(minima.Text);
                                                rg["MARGEN_MINIMA"] = Convert.ToDecimal(mrgminima.Text);
                                                rg["COMENTARIO"] = notaclt.Text.Trim().ToUpper();
                                                rg["VENTA_PORC"] = Convert.ToDecimal(ventaprc.Text);
                                                rg["NOMBRE"] = nombre.Text.Trim().ToUpper();
                                                rg["PTO_ORI"] = "";
                                                rg["PTO_DES"] = "";
                                                rg["MODALIDAD"] = modalidad.Text.Trim();
                                                rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                                rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                                rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                                rg["IB"] = impExp;
                                                rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                                rg["MARGEN_SUGERIDO"] = Convert.ToDecimal(mrgSugerido.Text);
                                                rg["RECARGO_AGENTE"] = 0;
                                                rg["NUM_ITEM"] = consecutivo;
                                                rg["CODIGO_CT"] = numeroct + consecutivo.ToString().Trim();
                                                rg["CARGO_FIJO"] = 2;

                                                DtTarifas.Rows.Add(rg);

                                                consecutivo++;
                                            
                                        }
                                    }

                                    if (loscodigos != "")
                                        sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                    else
                                        sqlSelectCommand = "";

                                    if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                                    {
                                        rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                                    }
                                    else
                                    {
                                        grabo = GrabarInformacion(DtTarifas, "TARIFA_ADUANA", sqlSelectCommand);

                                        if (grabo)
                                            rdNotificacion.Show("Informacion Grabada correctamente !!");
                                        else
                                            rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }

                                }
                                else
                                {
                                    string cargo = cboInbound.SelectedValue == "1" ? "08" : "10";
                                    grabo = Prepara_Grabacion_Adicionales(cargo);
                                    if (grabo)
                                    {
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }

                                break;
                            case "3":
                                sqlSelectCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";      // TARIFAS ADUANA
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'COD'";

                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                numeroct = "COD" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');


                                DtTarifas = GetData("SELECT * FROM TARIFA_ADICIONALES WHERE 1=2");
                                foreach (GridViewRow wrow in GrdTarEXW.Rows)
                                {
                                    CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                    if (wchkSel.Checked == true)
                                    {
                                        TextBox origen = (TextBox)wrow.FindControl("txtORIGEN");
                                        TextBox destino = (TextBox)wrow.FindControl("txtDESTINO");
                                        TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                        TextBox Wagente = (TextBox)wrow.FindControl("txtAGENTE");
                                        TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                        TextBox modalidad = (TextBox)wrow.FindControl("txtMODALIDAD");
                                        TextBox cobropor = (TextBox)wrow.FindControl("txtCOBRO");
                                        TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                        TextBox minima = (TextBox)wrow.FindControl("txtMinima");
                                        TextBox mrgminima = (TextBox)wrow.FindControl("txtMrg_Minima");
                                        TextBox venta = (TextBox)wrow.FindControl("txtVALOR");
                                        TextBox mrgSugerido = (TextBox)wrow.FindControl("txtMARGEN_SUGERIDO");
                                        TextBox notascrm = (TextBox)wrow.FindControl("txtNOTASCMR");
                                        TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");
                                        TextBox tipocntr = (TextBox)wrow.FindControl("txtTIPOCNTR");
                                        TextBox tamano = (TextBox)wrow.FindControl("txtTAMANO");
                                        DropDownList CargoFijo = (DropDownList)wrow.FindControl("cboCargoFO");

                                        wcodigo = elcodigo.Text.Trim();
                                        if (wcodigo != "")
                                        {
                                            if (loscodigos != "")
                                                loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                            else
                                                loscodigos = "'" + wcodigo + "'";
                                        }
    
                                            //****************  Adiciona los registros marcados **********

                                            DataRow rg = DtTarifas.NewRow();

                                            rg["NUMERO_CT"] = numeroct;
                                            rg["CODIGOGP"] = "18";
                                            rg["CODIGO"] = "205";
                                            rg["LINEA"] = agente;           // Proveedor
                                            rg["AGENTE"] = Cliente;     //Cliente
                                            rg["OBSERVA"] = notascrm.Text.Trim().ToUpper();
                                            rg["MINIMA"] = Convert.ToDecimal(minima.Text);
                                            rg["MARGEN_MINIMA"] = Convert.ToDecimal(mrgminima.Text);
                                            rg["COMENTARIO"] = notaclt.Text.Trim().ToUpper();
                                            rg["VALOR"] = Convert.ToDecimal(venta.Text);
                                            rg["NOMBRE"] = nombre.Text.Trim().ToUpper();
                                            rg["PTO_ORI"] = origen.Text.Trim().ToUpper();
                                            rg["PTO_DES"] = destino.Text.Trim().ToUpper();
                                            rg["MODALIDAD"] = modalidad.Text.Trim().ToUpper();
                                            rg["COMODITY"] = "";
                                            rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                            rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                            rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                            rg["IB"] = impExp;
                                            rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                            rg["MARGEN_SUGERIDO"] = Convert.ToDecimal(mrgSugerido.Text);
                                            rg["NUM_ITEM"] = consecutivo;
                                            rg["CODIGO_CT"] = numeroct + consecutivo.ToString().Trim();
                                            rg["CARGO_FIJO"] = Convert.ToInt32(CargoFijo.SelectedValue);
                                            rg["CNTR20"] = 0;
                                            rg["CNTR40"] = 0;
                                            rg["CNTR45"] = 0;
                                            rg["LTL"] = 0;
                                            rg["ZIPCODE"] = "";
                                            rg["IVA"] = "";
                                            rg["TIPOCNTR"] = tipocntr.Text.Trim().ToUpper();
                                            rg["TAMANO"] = tamano.Text.Trim();

                                            DtTarifas.Rows.Add(rg);

                                            consecutivo++;
                                        
                                    }
                                }

                                if (loscodigos != "")
                                    sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                else
                                    sqlSelectCommand = "";

                                if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                                {
                                    rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                                }
                                else
                                {
                                    grabo = GrabarInformacion(DtTarifas, "TARIFA_ADICIONALES", sqlSelectCommand);

                                    if (grabo)
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    else
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                }

                                break;
                            case "4":
                                sqlSelectCommand = "UPDATE TARIFA_SEGURO SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";      // TARIFAS ADUANA
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'SEGURO'";

                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                numeroct = "INS" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                DtTarifas = GetData("SELECT * FROM TARIFA_SEGURO WHERE 1=2");
                                foreach (GridViewRow wrow in GrdTarSEG.Rows)
                                {
                                    CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                    if (wchkSel.Checked == true)
                                    {
                                        TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                        TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                        TextBox cobropor = (TextBox)wrow.FindControl("txtCOBROPOR");
                                        TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                        TextBox minima = (TextBox)wrow.FindControl("txtMinima");
                                        TextBox mrgminima = (TextBox)wrow.FindControl("txtMrg_Minima");
                                        TextBox ventaprc = (TextBox)wrow.FindControl("txtVENTA_PORC");
                                        TextBox mrgSugerido = (TextBox)wrow.FindControl("txtMARGEN_SUGERIDO");
                                        TextBox notascrm = (TextBox)wrow.FindControl("txtNOTASCMR");
                                        TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");

                                        wcodigo = elcodigo.Text.Trim();
                                        if (wcodigo != "")
                                        {
                                            if (loscodigos != "")
                                                loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                            else
                                                loscodigos = "'" + wcodigo + "'";
                                        }
                    
                                            //****************  Adiciona los registros marcados **********

                                            DataRow rg = DtTarifas.NewRow();

                                            rg["NUMERO_CT"] = numeroct;
                                            rg["CODIGOGP"] = "06";
                                            rg["CODIGO"] = "283";
                                            rg["AGENTE"] = agente;
                                            rg["OBSERVA"] = notascrm.Text.Trim().ToUpper();
                                            rg["CMINIMA"] = 0;
                                            rg["MINIMA"] = Convert.ToDecimal(minima.Text);
                                            rg["MARGEN_MINIMA"] = Convert.ToDecimal(mrgminima.Text);
                                            rg["COMENTARIO"] = notaclt.Text.Trim().ToUpper();
                                            rg["VENTA_PORC"] = Convert.ToDecimal(ventaprc.Text);
                                            rg["NOMBRE"] = nombre.Text.Trim().ToUpper();
                                            rg["PTO_ORI"] = "";
                                            rg["PTO_DES"] = "";
                                            rg["MODALIDAD"] = "";
                                            rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                            rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                            rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                            rg["IB"] = impExp;
                                            rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                            rg["MARGEN_SUGERIDO"] = Convert.ToDecimal(mrgSugerido.Text);
                                            rg["RECARGO_AGENTE"] = 0;
                                            rg["NUM_ITEM"] = consecutivo;
                                            rg["CODIGO_CT"] = numeroct + consecutivo.ToString().Trim();

                                            DtTarifas.Rows.Add(rg);

                                            consecutivo++;
                                        
                                    }
                                }

                                if (loscodigos != "")
                                    sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                else
                                    sqlSelectCommand = "";

                                if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                                {
                                    rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                                }
                                else
                                {
                                    grabo = GrabarInformacion(DtTarifas, "TARIFA_SEGURO", sqlSelectCommand);

                                    if (grabo)
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    else
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                }

                                break;
                            case "5":
                                break;
                            case "6":

                                sqlSelectCommand = "UPDATE VALOR_MT_NEW SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";   // TARIFAS AEREAS
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'FCL'";

                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                numeroct = "FCL" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                if (Tcargo == "2")
                                {
                                    DtTarifas = GetData("SELECT * FROM VALOR_MT_NEW WHERE 1=2");
                                    foreach (GridViewRow wrow in GrdTarFCL.Rows)
                                    {
                                        CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                        if (wchkSel.Checked == true)
                                        {
                                            TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                            TextBox origen = (TextBox)wrow.FindControl("txtOrigen");
                                            TextBox destino = (TextBox)wrow.FindControl("txtDestino");
                                            TextBox linea = (TextBox)wrow.FindControl("txtLinea");
                                            TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                            TextBox cobropor = (TextBox)wrow.FindControl("txtCobro");
                                            TextBox frecu = (TextBox)wrow.FindControl("txtFRECU");
                                            TextBox transito = (TextBox)wrow.FindControl("txtDIASTRA");
                                            TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                            TextBox profit = (TextBox)wrow.FindControl("txtPROFIT");
                                            TextBox tipocntr = (TextBox)wrow.FindControl("txtTIPOCNTR");
                                            TextBox tamano = (TextBox)wrow.FindControl("txtTAMANO");
                                            TextBox valor = (TextBox)wrow.FindControl("txtVALOR");
                                            TextBox mrg_Sugerido = (TextBox)wrow.FindControl("txtMARGEN_SUGERIDO");
                                            TextBox release = (TextBox)wrow.FindControl("txtBLRELEASE");
                                            TextBox dLibres = (TextBox)wrow.FindControl("txtDLIBRES");
                                            TextBox contrato = (TextBox)wrow.FindControl("txtCONTRATO");
                                            TextBox pasapor = (TextBox)wrow.FindControl("txtVIA_PASAPOR");
                                            TextBox notascrm = (TextBox)wrow.FindControl("txtNOTASCMR");
                                            TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");

                                            wcodigo = elcodigo.Text.Trim();
                                            if (wcodigo != "")
                                            {
                                                if (loscodigos != "")
                                                    loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                                else
                                                    loscodigos = "'" + wcodigo + "'";
                                            }
                            
                                                //****************  Adiciona los registros marcados **********

                                                DataRow rg = DtTarifas.NewRow();

                                                if (origen.Text.Contains("-"))
                                                {
                                                    cadarr = origen.Text.Split('-');
                                                    cadena = cadarr[2];
                                                }
                                                else
                                                    cadena = origen.Text.Trim();

                                                rg["PTO_ORI"] = cadena.ToUpper();

                                                if (destino.Text.Contains("-"))
                                                {
                                                    cadarr = destino.Text.Split('-');
                                                    cadena = cadarr[2];
                                                }
                                                else
                                                    cadena = destino.Text.Trim();

                                                rg["PTO_DES"] = cadena;

                                                if (linea.Text.Contains("-"))
                                                {
                                                    cadarr = linea.Text.Split('-');
                                                    cadena = cadarr[1];
                                                }
                                                else
                                                    cadena = linea.Text.Trim();

                                                rg["LINEA"] = cadena;

                                                rg["NUMERO_CT"] = numeroct;
                                                rg["CODIGOGP"] = "01";
                                                rg["CODIGO"] = "201";
                                                rg["AGENTE"] = agente;
                                                rg["OBSERVA"] = notascrm.Text.Trim().ToUpper();
                                                rg["CMINIMA"] = 0;
                                                rg["MINIMA"] = 0;
                                                rg["COMENTARIO"] = notaclt.Text.Trim().ToUpper();
                                                rg["COSTO_VR"] = 0;
                                                rg["COSTO_PC"] = 0;
                                                rg["VENTA_VR"] = Convert.ToDecimal(valor.Text);
                                                rg["VENTA_PC"] = 0;
                                                rg["NOMBRE"] = nombre.Text.Trim().ToUpper();
                                                rg["CNTR20"] = 0;
                                                rg["CNTR40"] = 0;
                                                rg["CNTR45"] = 0;
                                                rg["CNTR40H"] = 0;
                                                rg["CNTR40H_C"] = 0;
                                                rg["CNTR40_C"] = 0;
                                                rg["CNTR20_C"] = 0;
                                                rg["CNTR45_C"] = 0;
                                                rg["FCL"] = 1;
                                                rg["LCL"] = 0;
                                                rg["BB"] = 0;
                                                rg["COMODITY"] = "GENERAL";
                                                rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                                rg["FRECU"] = frecu.Text;
                                                rg["DIASTRA"] = transito.Text;
                                                rg["CONTRATO"] = contrato.Text;
                                                rg["TRANSBOR"] = "";
                                                rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                                rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                                rg["IB"] = impExp;
                                                rg["BLOQUEAR"] = 0;
                                                rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                                rg["MARGEN_SUGERIDO"] = Convert.ToDecimal(mrg_Sugerido.Text);
                                                rg["RECARGO_AGENTE"] = Convert.ToDecimal(profit.Text);
                                                rg["DIAS_LIBRES_20"] = Convert.ToInt32(dLibres.Text);
                                                rg["DIAS_LIBRES_40"] = 0;
                                                rg["NUM_ITEM"] = consecutivo;
                                                rg["CODIGO_CT"] = numeroct + consecutivo.ToString().Trim();
                                                rg["NOR"] = 0;
                                                rg["BL"] = Convert.ToDecimal(release.Text);
                                                rg["RELEASE"] = 0;
                                                rg["CARGO_FIJO"] = 2;
                                                rg["NUMERO_CONTRATO"] = "";
                                                rg["VIA_PASAPOR"] = pasapor.Text.Trim().ToUpper();
                                                rg["ZIPCODE"] = "";
                                                rg["DOOR"] = "";
                                                rg["DELIVERY"] = "";
                                                rg["TAMANO"] = tamano.Text;
                                                rg["TIPOCNTR"] = tipocntr.Text;

                                                DtTarifas.Rows.Add(rg);

                                                consecutivo++;
                                            

                                        }

                                    }

                                    if (loscodigos != "")
                                        sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                    else
                                        sqlSelectCommand = "";

                                    if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                                    {
                                        rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                                    }
                                    else
                                    {
                                        grabo = GrabarInformacion(DtTarifas, "VALOR_MT_NEW", sqlSelectCommand);

                                        if (grabo)
                                            rdNotificacion.Show("Informacion Grabada correctamente !!");
                                        else
                                            rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }


                                }
                                else
                                {
                                    grabo = Prepara_Grabacion_Adicionales("01");
                                    if (grabo)
                                    {
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }
                                break;

                            case "7":

                                sqlSelectCommand = "UPDATE TARIFAS_LCL SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";   // TARIFAS AEREAS
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'LCL'";

                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                numeroct = "LCL" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                if (Tcargo == "2")
                                {
                                    DtTarifas = GetData("SELECT * FROM TARIFAS_LCL WHERE 1=2");
                                    foreach (GridViewRow wrow in GrdTarLCL.Rows)
                                    {
                                        CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                        if (wchkSel.Checked == true)
                                        {
                                            TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                            TextBox origen = (TextBox)wrow.FindControl("txtOrigen");
                                            TextBox destino = (TextBox)wrow.FindControl("txtDestino");
                                            //TextBox linea = (TextBox)wrow.FindControl("txtLinea");
                                            TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                            TextBox cobropor = (TextBox)wrow.FindControl("txtCOBRO");
                                            TextBox frecu = (TextBox)wrow.FindControl("txtFRECU");
                                            TextBox transito = (TextBox)wrow.FindControl("txtDIASTRA");
                                            TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                            TextBox minima = (TextBox)wrow.FindControl("txtMinima");
                                            TextBox mrgminima = (TextBox)wrow.FindControl("txtMrg_Minima");
                                            TextBox ton8 = (TextBox)wrow.FindControl("txtW5_TON8");
                                            TextBox mrgton8 = (TextBox)wrow.FindControl("txtMRG_W5TON8");
                                            TextBox ton14 = (TextBox)wrow.FindControl("txtW6_TON14");
                                            TextBox mrgton14 = (TextBox)wrow.FindControl("txtMRG_W614");
                                            TextBox tonmy14 = (TextBox)wrow.FindControl("txtWT_MAYOR_14");
                                            TextBox mrgtonmy14 = (TextBox)wrow.FindControl("txtMRG_MY614");
                                            TextBox pasapor = (TextBox)wrow.FindControl("txtPASAPOR");
                                            TextBox contrato = (TextBox)wrow.FindControl("txtCONTRATO");
                                            TextBox notascrm = (TextBox)wrow.FindControl("txtNOTASCMR");
                                            TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");

                                            wcodigo = elcodigo.Text.Trim();
                                            if (wcodigo != "")
                                            {
                                                if (loscodigos != "")
                                                    loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                                else
                                                    loscodigos = "'" + wcodigo + "'";
                                            }
                          
                                                //****************  Adiciona los registros marcados **********

                                                DataRow rg = DtTarifas.NewRow();

                                                if (origen.Text.Contains("-"))
                                                {
                                                    cadarr = origen.Text.Split('-');
                                                    cadena = cadarr[2];
                                                }
                                                else
                                                    cadena = origen.Text.Trim();

                                                rg["PTO_ORI"] = cadena.ToUpper();

                                                if (destino.Text.Contains("-"))
                                                {
                                                    cadarr = destino.Text.Split('-');
                                                    cadena = cadarr[2];
                                                }
                                                else
                                                    cadena = destino.Text.Trim();

                                                rg["PTO_DES"] = cadena;

                                                //if (linea.Text.Contains("-"))
                                                //{
                                                //    cadarr = linea.Text.Split('-');
                                                //    cadena = cadarr[1];
                                                //}
                                                //else
                                                //    cadena = linea.Text.Trim();

                                                rg["LINEA"] = cboLinea.SelectedValue;

                                                rg["NUMERO_CT"] = numeroct;
                                                rg["CODIGOGP"] = "01";
                                                rg["CODIGO"] = "201";
                                                rg["AGENTE"] = cboProveedor.SelectedValue; ;
                                                rg["OBSERVA"] = notascrm.Text.Trim().ToUpper();
                                                rg["NOMBRE"] = nombre.Text.Trim().ToUpper();
                                                rg["W5_TON8"] = Convert.ToDecimal(ton8.Text);
                                                rg["CT_MINIMA_58"] = Convert.ToDecimal(mrgton8.Text);
                                                rg["W6_TON14"] = Convert.ToDecimal(ton14.Text);
                                                rg["CT_MINIMA_614"] = Convert.ToDecimal(mrgton14.Text);
                                                rg["WT_MAYOR_14"] = Convert.ToDecimal(tonmy14.Text);
                                                rg["CT_MINIMA_MY614"] = Convert.ToDecimal(mrgtonmy14.Text);
                                                rg["IMO_MINIMA"] = 0;
                                                rg["IMO_VALOR"] = 0;
                                                rg["BL"] = 0;
                                                rg["COMODITY"] = "";
                                                rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                                rg["FRECU"] = frecu.Text;
                                                rg["DIASTRA"] = transito.Text;
                                                rg["CONTRATO"] = contrato.Text.Trim();
                                                rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                                rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                                rg["IB"] = impExp;
                                                rg["MARGEN_SUGERIDO"] = 0;
                                                rg["RECARGO_AGENTE"] = 0;
                                                rg["NUM_ITEM"] = consecutivo;
                                                rg["CODIGO_CT"] = numeroct + consecutivo.ToString().Trim();
                                                rg["CMINIMA"] = Convert.ToDecimal(mrgminima.Text);
                                                rg["MINIMA"] = Convert.ToDecimal(minima.Text);
                                                rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                                rg["NUMERO_CONTRATO"] = "";
                                                rg["VIA_PASAPOR"] = pasapor.Text.Trim().ToUpper();
                                                rg["COMENTARIOS"] = notaclt.Text.Trim().ToUpper();
                                                rg["CARGO_FIJO"] = 2;

                                                DtTarifas.Rows.Add(rg);

                                                consecutivo++;
                                            

                                        }

                                    }

                                    if (loscodigos != "")
                                        sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                    else
                                        sqlSelectCommand = "";


                                    grabo = GrabarInformacion(DtTarifas, "TARIFAS_LCL", sqlSelectCommand);

                                    if (grabo)
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    else
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");


                                }
                                else
                                {
                                    grabo = Prepara_Grabacion_Adicionales("01");
                                    if (grabo)
                                    {
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }

                                break;
                            case "8":

                                sqlSelectCommand = "UPDATE VALOR_TT SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";      // TARIFAS ADUANA
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'DTA'";
                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                consec1 = "DTA" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                DtTarifas = GetData("SELECT * FROM VALOR_TT WHERE 1=2");
                                if (Tcargo == "2")
                                {
                                    foreach (GridViewRow wrow in GrdTarTRT.Rows)
                                    {
                                        CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                        if (wchkSel.Checked == true)
                                        {

                                            TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                            TextBox proveedor = (TextBox)wrow.FindControl("txtPROVEEDOR");
                                            TextBox origen = (TextBox)wrow.FindControl("txtORIGEN");
                                            TextBox destino = (TextBox)wrow.FindControl("txtDESTINO");
                                            TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                            TextBox cobropor = (TextBox)wrow.FindControl("txtCOBROPOR");
                                            TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                            TextBox medida = (TextBox)wrow.FindControl("txtMEDIDA");
                                            TextBox valor = (TextBox)wrow.FindControl("txtVALOR");
                                            TextBox mrgSugerido = (TextBox)wrow.FindControl("txtMARGEN_UT");
                                            DropDownList tipo = (DropDownList)wrow.FindControl("cboTipo");
                                            TextBox tamano = (TextBox)wrow.FindControl("txtTAMANO");
                                            TextBox pesoh = (TextBox)wrow.FindControl("txtPESOH");
                                            TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");
                                            //DropDownList modo = (DropDownList)wrow.FindControl("cbomodo");


                                            wcodigo = elcodigo.Text.Trim();
                                            if (wcodigo != "")
                                            {
                                                if (loscodigos != "")
                                                    loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                                else
                                                    loscodigos = "'" + wcodigo + "'";
                                            }
                                            
                               
                                            //****************  Adiciona los registros marcados **********

                                            DataRow rg = DtTarifas.NewRow();

                                            if (origen.Text.Contains("-"))
                                            {
                                                cadarr = origen.Text.Split('-');
                                                cadena = cadarr[2];
                                            }
                                            else
                                                cadena = origen.Text.Trim();

                                            rg["ORIGEN"] = cadena.ToUpper();

                                            if (destino.Text.Contains("-"))
                                            {
                                                cadarr = destino.Text.Split('-');
                                                cadena = cadarr[2];
                                            }
                                            else
                                                cadena = destino.Text.Trim();

                                            rg["DESTINO"] = cadena;

                                            if (proveedor.Text.Contains("-"))
                                            {
                                                cadarr = proveedor.Text.Split('-');
                                                cadena = cadarr[1];
                                            }
                                            else
                                                cadena = proveedor.Text.Trim();

                                            rg["CARRIER"] = cadena;

                                            rg["NUMERO_CT"] = consec1;
                                            rg["CODIGO_CT"] = consec1 + cns1.ToString().Trim();
                                            rg["NUM_ITEM"] = cns1;
                                            cns1++;

                                            rg["NOTA"] = notaclt.Text.Trim().ToUpper();
                                            rg["TIPO"] = tipo.SelectedValue.Trim().ToUpper();
                                            rg["TAMANO"] = tamano.Text.Trim().ToUpper();
                                            rg["PESO_HAST"] = Convert.ToInt32(pesoh.Text);
                                            rg["MODO"] ="DTA";
                                            rg["MEDIDA"] = medida.Text.Trim().ToUpper();
                                            rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                            rg["TARIFA"] = Convert.ToDecimal(valor.Text);
                                            rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                            rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                            rg["VR_COMPRA"] = 1;
                                            rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                            rg["MARGEN_SUGERIDO"] = Convert.ToDecimal(mrgSugerido.Text);
                                            rg["NUM_ITEM"] = consecutivo;
                                            rg["BLOQUEAR"] = 0;

                                            DtTarifas.Rows.Add(rg);

                                            consecutivo++;
                                            
                                        }
                                    }

                                    if (loscodigos != "")
                                        sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                    else
                                        sqlSelectCommand = "";

                                    if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                                    {
                                        rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                                    }
                                    else
                                    {
                                        grabo = GrabarInformacion(DtTarifas, "VALOR_TT", sqlSelectCommand);

                                        if (grabo)
                                            rdNotificacion.Show("Informacion Grabada correctamente !!");
                                        else
                                            rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }

                                else
                                {
                                    grabo = Prepara_Grabacion_Adicionales("07");
                                    if (grabo)
                                    {
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }
                                break;

                            case "9":
                                sqlSelectCommand = "UPDATE VALOR_MT_NEW SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";   // TARIFAS AEREAS
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'ZPC'";

                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                numeroct = "ZPC" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                if (Tcargo == "2")
                                {
                                    DtTarifas = GetData("SELECT * FROM VALOR_MT_NEW WHERE 1=2");
                                    foreach (GridViewRow wrow in GrdTarZPC.Rows)
                                    {
                                        CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                        if (wchkSel.Checked == true)
                                        {
                                            TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                            TextBox origen = (TextBox)wrow.FindControl("txtOrigen");
                                            TextBox destino = (TextBox)wrow.FindControl("txtDestino");
                                            TextBox linea = (TextBox)wrow.FindControl("txtLinea");
                                            TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                            TextBox cobropor = (TextBox)wrow.FindControl("txtCobro");
                                            TextBox frecu = (TextBox)wrow.FindControl("txtFRECU");
                                            TextBox transito = (TextBox)wrow.FindControl("txtDIASTRA");
                                            TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                            TextBox profit = (TextBox)wrow.FindControl("txtPROFIT");
                                            TextBox tipocntr = (TextBox)wrow.FindControl("txtTIPOCNTR");
                                            TextBox tamano = (TextBox)wrow.FindControl("txtTAMANO");
                                            TextBox valor = (TextBox)wrow.FindControl("txtVALOR");
                                            TextBox mrg_Sugerido = (TextBox)wrow.FindControl("txtMARGEN_SUGERIDO");
                                            TextBox release = (TextBox)wrow.FindControl("txtBLRELEASE");
                                            TextBox dLibres = (TextBox)wrow.FindControl("txtDLIBRES");
                                            TextBox contrato = (TextBox)wrow.FindControl("txtCONTRATO");
                                            TextBox pasapor = (TextBox)wrow.FindControl("txtVIA_PASAPOR");
                                            TextBox notascrm = (TextBox)wrow.FindControl("txtNOTASCMR");
                                            TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");
                                            TextBox zipcode = (TextBox)wrow.FindControl("txtZIPCODE");
                                            TextBox door = (TextBox)wrow.FindControl("txtDOOR");
                                            TextBox delivery = (TextBox)wrow.FindControl("txtDELIVERY");

                                            wcodigo = elcodigo.Text.Trim();
                                            if (wcodigo != "")
                                            {
                                                if (loscodigos != "")
                                                    loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                                else
                                                    loscodigos = "'" + wcodigo + "'";
                                            }
                       
                                                //****************  Adiciona los registros marcados **********

                                                DataRow rg = DtTarifas.NewRow();

                                                if (origen.Text.Contains("-"))
                                                {
                                                    cadarr = origen.Text.Split('-');
                                                    cadena = cadarr[2];
                                                }
                                                else
                                                    cadena = origen.Text.Trim();

                                                rg["PTO_ORI"] = cadena.ToUpper();

                                                if (destino.Text.Contains("-"))
                                                {
                                                    cadarr = destino.Text.Split('-');
                                                    cadena = cadarr[2];
                                                }
                                                else
                                                    cadena = destino.Text.Trim();

                                                rg["PTO_DES"] = cadena;

                                                if (linea.Text.Contains("-"))
                                                {
                                                    cadarr = linea.Text.Split('-');
                                                    cadena = cadarr[1];
                                                }
                                                else
                                                    cadena = linea.Text.Trim();

                                                rg["LINEA"] = cadena;

                                                rg["NUMERO_CT"] = numeroct;
                                                rg["CODIGOGP"] = "15";
                                                rg["CODIGO"] = "201";
                                                rg["AGENTE"] = agente;
                                                rg["OBSERVA"] = notascrm.Text.Trim().ToUpper();
                                                rg["CMINIMA"] = 0;
                                                rg["MINIMA"] = 0;
                                                rg["COMENTARIOS"] = notaclt.Text.Trim().ToUpper();
                                                rg["COSTO_VR"] = 0;
                                                rg["COSTO_PC"] = 0;
                                                rg["VENTA_VR"] = Convert.ToDecimal(valor.Text);
                                                rg["VENTA_PC"] = 0;
                                                rg["NOMBRE"] = nombre.Text.Trim().ToUpper();
                                                rg["CNTR20"] = 0;
                                                rg["CNTR40"] = 0;
                                                rg["CNTR45"] = 0;
                                                rg["CNTR40H"] = 0;
                                                rg["CNTR40H_C"] = 0;
                                                rg["CNTR40_C"] = 0;
                                                rg["CNTR20_C"] = 0;
                                                rg["CNTR45_C"] = 0;
                                                rg["FCL"] = 1;
                                                rg["LCL"] = 0;
                                                rg["BB"] = 0;
                                                rg["COMODITY"] = "";
                                                rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                                rg["FRECU"] = frecu.Text;
                                                rg["DIASTRA"] = transito.Text;
                                                rg["CONTRATO"] = contrato.Text;
                                                rg["TRANSBOR"] = "";
                                                rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                                rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                                rg["IB"] = impExp;
                                                rg["BLOQUEAR"] = 0;
                                                rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                                rg["MARGEN_SUGERIDO"] = Convert.ToDecimal(mrg_Sugerido.Text);
                                                rg["RECARGO_AGENTE"] = Convert.ToDecimal(profit.Text);
                                                rg["DIAS_LIBRES_20"] = Convert.ToInt32(dLibres.Text);
                                                rg["DIAS_LIBRES_20"] = 0;
                                                rg["NUM_ITEM"] = consecutivo;
                                                rg["CODIGO_CT"] = numeroct + consecutivo.ToString().Trim();
                                                rg["NOR"] = 0;
                                                rg["BL"] = Convert.ToDecimal(release.Text);
                                                rg["RELEASE"] = 0;
                                                rg["CARGO_FIJO"] = 2;
                                                rg["NUMERO_CONTRATO"] = "";
                                                rg["VIA_PASAPOR"] = pasapor.Text.Trim().ToUpper();
                                                rg["ZIPCODE"] = zipcode.Text.Trim().ToUpper();
                                                rg["DOOR"] = door.Text.Trim().ToUpper();
                                                rg["DELIVERY"] = delivery.Text.Trim().ToUpper();
                                                rg["TAMANO"] = tamano.Text;
                                                rg["TIPOCNTR"] = tipocntr.Text;

                                                DtTarifas.Rows.Add(rg);

                                                consecutivo++;
                                            

                                        }

                                    }

                                    if (loscodigos != "")
                                        sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                    else
                                        sqlSelectCommand = "";

                                    if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                                    {
                                        rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                                    }
                                    else
                                    {
                                        grabo = GrabarInformacion(DtTarifas, "VALOR_MT_NEW", sqlSelectCommand);

                                        if (grabo)
                                            rdNotificacion.Show("Informacion Grabada correctamente !!");
                                        else
                                            rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }

                                }
                                else
                                {
                                    grabo = Prepara_Grabacion_Adicionales("15");
                                    if (grabo)
                                    {
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }
                                break;

                            case "10":
                                consec1 = "";
                                cns1 = 1;

                                sqlSelectCommand = "UPDATE VALOR_TT SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";      // TARIFAS ADUANA
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'NAC'";
                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                consec1 = "NAC" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                DtTarifas = GetData("SELECT * FROM VALOR_TT WHERE 1=2");
                                if (Tcargo == "2")
                                {
                                    foreach (GridViewRow wrow in GrdTarTRT.Rows)
                                    {
                                        CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                        if (wchkSel.Checked == true)
                                        {

                                            TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                            TextBox proveedor = (TextBox)wrow.FindControl("txtPROVEEDOR");
                                            TextBox origen = (TextBox)wrow.FindControl("txtORIGEN");
                                            TextBox destino = (TextBox)wrow.FindControl("txtDESTINO");
                                            TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                            TextBox cobropor = (TextBox)wrow.FindControl("txtCOBROPOR");
                                            TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                            TextBox medida = (TextBox)wrow.FindControl("txtMEDIDA");
                                            TextBox valor = (TextBox)wrow.FindControl("txtVALOR");
                                            TextBox mrgSugerido = (TextBox)wrow.FindControl("txtMARGEN_UT");
                                            DropDownList tipo = (DropDownList)wrow.FindControl("cboTipo");
                                            TextBox tamano = (TextBox)wrow.FindControl("txtTAMANO");
                                            TextBox pesoh = (TextBox)wrow.FindControl("txtPESOH");
                                            TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");
                                            //DropDownList modo = (DropDownList)wrow.FindControl("cbomodo");


                                            wcodigo = elcodigo.Text.Trim();
                                            if (wcodigo != "")
                                            {
                                                if (loscodigos != "")
                                                    loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                                else
                                                    loscodigos = "'" + wcodigo + "'";
                                            }


                                            //****************  Adiciona los registros marcados **********

                                            DataRow rg = DtTarifas.NewRow();

                                            if (origen.Text.Contains("-"))
                                            {
                                                cadarr = origen.Text.Split('-');
                                                cadena = cadarr[2];
                                            }
                                            else
                                                cadena = origen.Text.Trim();

                                            rg["ORIGEN"] = cadena.ToUpper();

                                            if (destino.Text.Contains("-"))
                                            {
                                                cadarr = destino.Text.Split('-');
                                                cadena = cadarr[2];
                                            }
                                            else
                                                cadena = destino.Text.Trim();

                                            rg["DESTINO"] = cadena;

                                            if (proveedor.Text.Contains("-"))
                                            {
                                                cadarr = proveedor.Text.Split('-');
                                                cadena = cadarr[1];
                                            }
                                            else
                                                cadena = proveedor.Text.Trim();

                                            rg["CARRIER"] = cadena;

                                            rg["NUMERO_CT"] = consec1;
                                            rg["CODIGO_CT"] = consec1 + cns1.ToString().Trim();
                                            rg["NUM_ITEM"] = cns1;
                                            cns1++;

                                            rg["NOTA"] = notaclt.Text.Trim().ToUpper();
                                            rg["TIPO"] = tipo.SelectedValue.Trim().ToUpper();
                                            rg["TAMANO"] = tamano.Text.Trim().ToUpper();
                                            rg["PESO_HAST"] = Convert.ToInt32(pesoh.Text);
                                            rg["MODO"] = "NAC";
                                            rg["MEDIDA"] = medida.Text.Trim().ToUpper();
                                            rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                            rg["TARIFA"] = Convert.ToDecimal(valor.Text);
                                            rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                            rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                            rg["VR_COMPRA"] = 1;
                                            rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                            rg["MARGEN_SUGERIDO"] = Convert.ToDecimal(mrgSugerido.Text);
                                            rg["NUM_ITEM"] = consecutivo;
                                            rg["BLOQUEAR"] = 0;

                                            DtTarifas.Rows.Add(rg);

                                            consecutivo++;

                                        }
                                    }

                                    if (loscodigos != "")
                                        sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                    else
                                        sqlSelectCommand = "";

                                    if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                                    {
                                        rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                                    }
                                    else
                                    {
                                        grabo = GrabarInformacion(DtTarifas, "VALOR_TT", sqlSelectCommand);

                                        if (grabo)
                                            rdNotificacion.Show("Informacion Grabada correctamente !!");
                                        else
                                            rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }

                                else
                                {
                                    grabo = Prepara_Grabacion_Adicionales("07");
                                    if (grabo)
                                    {
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }
                                break;

                            case "11":
                                consec1 = "";
                                cns1 = 1;

                                sqlSelectCommand = "UPDATE VALOR_TT SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";      // TARIFAS ADUANA
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'OTM'";
                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                consec1 = "OTM" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                DtTarifas = GetData("SELECT * FROM VALOR_TT WHERE 1=2");
                                if (Tcargo == "2")
                                {
                                    foreach (GridViewRow wrow in GrdTarTRT.Rows)
                                    {
                                        CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                        if (wchkSel.Checked == true)
                                        {

                                            TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                            TextBox proveedor = (TextBox)wrow.FindControl("txtPROVEEDOR");
                                            TextBox origen = (TextBox)wrow.FindControl("txtORIGEN");
                                            TextBox destino = (TextBox)wrow.FindControl("txtDESTINO");
                                            TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                            TextBox cobropor = (TextBox)wrow.FindControl("txtCOBROPOR");
                                            TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                            TextBox medida = (TextBox)wrow.FindControl("txtMEDIDA");
                                            TextBox valor = (TextBox)wrow.FindControl("txtVALOR");
                                            TextBox mrgSugerido = (TextBox)wrow.FindControl("txtMARGEN_UT");
                                            DropDownList tipo = (DropDownList)wrow.FindControl("cboTipo");
                                            TextBox tamano = (TextBox)wrow.FindControl("txtTAMANO");
                                            TextBox pesoh = (TextBox)wrow.FindControl("txtPESOH");
                                            TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");
                                            //DropDownList modo = (DropDownList)wrow.FindControl("cbomodo");


                                            wcodigo = elcodigo.Text.Trim();
                                            if (wcodigo != "")
                                            {
                                                if (loscodigos != "")
                                                    loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                                else
                                                    loscodigos = "'" + wcodigo + "'";
                                            }


                                            //****************  Adiciona los registros marcados **********

                                            DataRow rg = DtTarifas.NewRow();

                                            if (origen.Text.Contains("-"))
                                            {
                                                cadarr = origen.Text.Split('-');
                                                cadena = cadarr[2];
                                            }
                                            else
                                                cadena = origen.Text.Trim();

                                            rg["ORIGEN"] = cadena.ToUpper();

                                            if (destino.Text.Contains("-"))
                                            {
                                                cadarr = destino.Text.Split('-');
                                                cadena = cadarr[2];
                                            }
                                            else
                                                cadena = destino.Text.Trim();

                                            rg["DESTINO"] = cadena;

                                            if (proveedor.Text.Contains("-"))
                                            {
                                                cadarr = proveedor.Text.Split('-');
                                                cadena = cadarr[1];
                                            }
                                            else
                                                cadena = proveedor.Text.Trim();

                                            rg["CARRIER"] = cadena;

                                            rg["NUMERO_CT"] = consec1;
                                            rg["CODIGO_CT"] = consec1 + cns1.ToString().Trim();
                                            rg["NUM_ITEM"] = cns1;
                                            cns1++;

                                            rg["NOTA"] = notaclt.Text.Trim().ToUpper();
                                            rg["TIPO"] = tipo.SelectedValue.Trim().ToUpper();
                                            rg["TAMANO"] = tamano.Text.Trim().ToUpper();
                                            rg["PESO_HAST"] = Convert.ToInt32(pesoh.Text);
                                            rg["MODO"] = "OTM";
                                            rg["MEDIDA"] = medida.Text.Trim().ToUpper();
                                            rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                            rg["TARIFA"] = Convert.ToDecimal(valor.Text);
                                            rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                            rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                            rg["VR_COMPRA"] = 1;
                                            rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                            rg["MARGEN_SUGERIDO"] = Convert.ToDecimal(mrgSugerido.Text);
                                            rg["NUM_ITEM"] = consecutivo;
                                            rg["BLOQUEAR"] = 0;

                                            DtTarifas.Rows.Add(rg);

                                            consecutivo++;

                                        }
                                    }

                                    if (loscodigos != "")
                                        sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                    else
                                        sqlSelectCommand = "";

                                    if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                                    {
                                        rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                                    }
                                    else
                                    {
                                        grabo = GrabarInformacion(DtTarifas, "VALOR_TT", sqlSelectCommand);

                                        if (grabo)
                                            rdNotificacion.Show("Informacion Grabada correctamente !!");
                                        else
                                            rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }

                                else
                                {
                                    grabo = Prepara_Grabacion_Adicionales("07");
                                    if (grabo)
                                    {
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }
                                break;

                            case "12":
                                consec1 = "";
                                cns1 = 1;

                                sqlSelectCommand = "UPDATE VALOR_TT SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";      // TARIFAS ADUANA
                                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'URB'";
                                dtConsec.Clear();
                                dtConsec = GetData(Comando);
                                consec1 = "URB" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                DtTarifas = GetData("SELECT * FROM VALOR_TT WHERE 1=2");
                                if (Tcargo == "2")
                                {
                                    foreach (GridViewRow wrow in GrdTarTRT.Rows)
                                    {
                                        CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                                        if (wchkSel.Checked == true)
                                        {

                                            TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                                            TextBox proveedor = (TextBox)wrow.FindControl("txtPROVEEDOR");
                                            TextBox origen = (TextBox)wrow.FindControl("txtORIGEN");
                                            TextBox destino = (TextBox)wrow.FindControl("txtDESTINO");
                                            TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                                            TextBox cobropor = (TextBox)wrow.FindControl("txtCOBROPOR");
                                            TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                                            TextBox medida = (TextBox)wrow.FindControl("txtMEDIDA");
                                            TextBox valor = (TextBox)wrow.FindControl("txtVALOR");
                                            TextBox mrgSugerido = (TextBox)wrow.FindControl("txtMARGEN_UT");
                                            DropDownList tipo = (DropDownList)wrow.FindControl("cboTipo");
                                            TextBox tamano = (TextBox)wrow.FindControl("txtTAMANO");
                                            TextBox pesoh = (TextBox)wrow.FindControl("txtPESOH");
                                            TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");
                                            //DropDownList modo = (DropDownList)wrow.FindControl("cbomodo");


                                            wcodigo = elcodigo.Text.Trim();
                                            if (wcodigo != "")
                                            {
                                                if (loscodigos != "")
                                                    loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                                                else
                                                    loscodigos = "'" + wcodigo + "'";
                                            }


                                            //****************  Adiciona los registros marcados **********

                                            DataRow rg = DtTarifas.NewRow();

                                            if (origen.Text.Contains("-"))
                                            {
                                                cadarr = origen.Text.Split('-');
                                                cadena = cadarr[2];
                                            }
                                            else
                                                cadena = origen.Text.Trim();

                                            rg["ORIGEN"] = cadena.ToUpper();

                                            if (destino.Text.Contains("-"))
                                            {
                                                cadarr = destino.Text.Split('-');
                                                cadena = cadarr[2];
                                            }
                                            else
                                                cadena = destino.Text.Trim();

                                            rg["DESTINO"] = cadena;

                                            if (proveedor.Text.Contains("-"))
                                            {
                                                cadarr = proveedor.Text.Split('-');
                                                cadena = cadarr[1];
                                            }
                                            else
                                                cadena = proveedor.Text.Trim();

                                            rg["CARRIER"] = cadena;

                                            rg["NUMERO_CT"] = consec1;
                                            rg["CODIGO_CT"] = consec1 + cns1.ToString().Trim();
                                            rg["NUM_ITEM"] = cns1;
                                            cns1++;

                                            rg["NOTA"] = notaclt.Text.Trim().ToUpper();
                                            rg["TIPO"] = tipo.SelectedValue.Trim().ToUpper();
                                            rg["TAMANO"] = tamano.Text.Trim().ToUpper();
                                            rg["PESO_HAST"] = Convert.ToInt32(pesoh.Text);
                                            rg["MODO"] = "URB";
                                            rg["MEDIDA"] = medida.Text.Trim().ToUpper();
                                            rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                                            rg["TARIFA"] = Convert.ToDecimal(valor.Text);
                                            rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                                            rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                                            rg["VR_COMPRA"] = 1;
                                            rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                                            rg["MARGEN_SUGERIDO"] = Convert.ToDecimal(mrgSugerido.Text);
                                            rg["NUM_ITEM"] = consecutivo;
                                            rg["BLOQUEAR"] = 0;

                                            DtTarifas.Rows.Add(rg);

                                            consecutivo++;

                                        }
                                    }

                                    if (loscodigos != "")
                                        sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                                    else
                                        sqlSelectCommand = "";

                                    if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                                    {
                                        rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                                    }
                                    else
                                    {
                                        grabo = GrabarInformacion(DtTarifas, "VALOR_TT", sqlSelectCommand);

                                        if (grabo)
                                            rdNotificacion.Show("Informacion Grabada correctamente !!");
                                        else
                                            rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }

                                else
                                {
                                    grabo = Prepara_Grabacion_Adicionales("07");
                                    if (grabo)
                                    {
                                        rdNotificacion.Show("Informacion Grabada correctamente !!");
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("NO SE GRABO LA INFORMACION !!");
                                    }
                                }
                                break;
                        }
                    }

                }
            }
            else
            {
                rdNotificacion.Show("Las fechas de inicio y final son obligatorias");
            }
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            if (cboTipoTarifa.SelectedValue != "" && cboTipoTarifa.SelectedValue != null)
            {
                string wopcion = cboTipoTarifa.SelectedValue;
                string impExp = cboInbound.SelectedValue;
                string Tcargo = cboTipoCargo.SelectedValue;
                string agente = cboProveedor.SelectedValue;
                string pais = cboTrayecto.SelectedValue;
                string Cliente = cboCliente.SelectedValue;
                string linea = cboLinea.SelectedValue;

                DtTarifas.Clear();

                string tam = "";

                switch (wopcion)
                {
                    case "1":

                        if (Tcargo == "2")
                        {
                            DtTarifas = GetData("EXEC Sp_QueryAIR_CargarTarifa '" + cboLinea.SelectedValue.Trim() + "', " + impExp);
                            GrdTarAIR.Visible = true;
                            GrdTarADC.Visible = false;
                            GrdTarAIR.DataSource = DtTarifas;
                            GrdTarAIR.DataBind();
                        }
                        else
                        {
                            DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'AE', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '',''");
                            GrdTarADC.Visible = true;
                            GrdTarAIR.Visible = false;
                            GrdTarADC.DataSource = DtTarifas;
                            GrdTarADC.DataBind();
                        }
                        GrdTarFCL.Visible = false;
                        GrdTarLCL.Visible = false;
                        GrdTarADU.Visible = false;
                        GrdTarSEG.Visible = false;
                        GrdTarEXW.Visible = false;
                        GrdTarTRT.Visible = false;
                        GrdTarZPC.Visible = false;

                        Session["DtTarifas"] = DtTarifas;

                        break;

                    case "2":
                        if (Tcargo == "2")
                        {
                            DtTarifas = GetData("EXEC Sp_QueryADUANA_CargarTarifa " + impExp + ", '" + agente + "'");
                            GrdTarADU.Visible = true;
                            GrdTarADC.Visible = false;
                            GrdTarADU.DataSource = DtTarifas;
                            GrdTarADU.DataBind();
                        }
                        else
                        {
                            DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'ADU', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '',''");
                            GrdTarADC.Visible = true;
                            GrdTarADU.Visible = false;
                            GrdTarADC.DataSource = DtTarifas;
                            GrdTarADC.DataBind();
                        }

                        GrdTarFCL.Visible = false;
                        GrdTarAIR.Visible = false;
                        GrdTarLCL.Visible = false;
                        GrdTarSEG.Visible = false;
                        GrdTarEXW.Visible = false;
                        GrdTarTRT.Visible = false;
                        GrdTarZPC.Visible = false;

                        Session["DtTarifas"] = DtTarifas;
                        break;

                    case "3":
                        if (cboModalidad.SelectedValue != "" && cboModalidad.SelectedValue != null)
                        {
                            DtTarifas = GetData("EXEC Sp_QueryEXWORKS_CargarTarifa '" + agente + "'," + impExp + ", " + cboTipoCargo.SelectedValue + ", '" + cboModalidad.SelectedValue + "','','" + Cliente + "'");

                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarTRT.Visible = false;
                            GrdTarEXW.Visible = true;
                            GrdTarZPC.Visible = false;
                            GrdTarADC.Visible = false;
                            GrdTarEXW.DataSource = DtTarifas;
                            GrdTarEXW.DataBind();
                            Session["DtTarifas"] = DtTarifas;
                        }
                        else
                        {
                            rdNotificacion.Show("La modalidad es obligatoria !");
                        }
                        break;
                    case "4":
                        if (Tcargo == "2")
                        {
                            DtTarifas = GetData("EXEC Sp_QuerySEGURO_CargarTarifa " + impExp + ", '" + agente + "'");
                            GrdTarSEG.Visible = true;
                            GrdTarADC.Visible = false;
                            GrdTarSEG.DataSource = DtTarifas;
                            GrdTarSEG.DataBind();
                        }
                        else
                        {
                            DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'SEG', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '',''");
                            GrdTarADC.Visible = true;
                            GrdTarSEG.Visible = false;
                            GrdTarADC.DataSource = DtTarifas;
                            GrdTarADC.DataBind();
                        }
                        GrdTarFCL.Visible = false;
                        GrdTarAIR.Visible = false;
                        GrdTarLCL.Visible = false;
                        GrdTarADU.Visible = false;
                        GrdTarEXW.Visible = false;
                        GrdTarTRT.Visible = false;
                        GrdTarZPC.Visible = false;

                        Session["DtTarifas"] = DtTarifas;
                        break;
                    case "5":
                        break;
                    case "6":

                        if (Tcargo == "2")
                        {
                            bool encontro = false;
                            foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                            {
                                if (rcbItem.Checked == true)
                                {
                                    if (encontro == false)
                                        DtTarifas = GetData("EXEC Sp_QueryFCL_CargarTarifa '" + pais + "', 1, '', '', ''");

                                    encontro = true;

                                    tam = rcbItem.Value.Trim();
                                    DtTrabajo.Clear();
                                    DtTrabajo = GetData("EXEC Sp_QueryFCL_CargarTarifa '" + pais + "', " + impExp + ", '" + agente + "', '" + tam + "', '" + cbotipoCntr.SelectedValue + "'");
                                    foreach (DataRow rg in DtTrabajo.Rows)
                                    {
                                        DtTarifas.Rows.Add(rg.ItemArray);
                                    }
                                }
                            }
                            if (encontro == false)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryFCL_CargarTarifa '" + pais + "', " + impExp + ", '" + agente + "', '', '" + cbotipoCntr.SelectedValue + "'");
                            }

                            GrdTarFCL.Visible = true;
                            GrdTarADC.Visible = false;
                            GrdTarFCL.DataSource = DtTarifas;
                            GrdTarFCL.DataBind();
                        }
                        else
                        {
                            DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'FCL', " + impExp + ", '', '', 2, '',''");
                            foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                            {
                                if (rcbItem.Checked == true)
                                {
                                    tam = rcbItem.Value.Trim();
                                    DtTrabajo.Clear();
                                    DtTrabajo = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'FCL', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '" + tam + "','" + cbotipoCntr.SelectedValue + "'");
                                    foreach (DataRow rg in DtTrabajo.Rows)
                                    {
                                        DtTarifas.Rows.Add(rg.ItemArray);
                                    }

                                }
                            }

                            GrdTarADC.Visible = true;
                            GrdTarFCL.Visible = false;
                            GrdTarADC.DataSource = DtTarifas;
                            GrdTarADC.DataBind();

                        }

                        GrdTarAIR.Visible = false;
                        GrdTarLCL.Visible = false;
                        GrdTarADU.Visible = false;
                        GrdTarSEG.Visible = false;
                        GrdTarEXW.Visible = false;
                        GrdTarTRT.Visible = false;
                        GrdTarZPC.Visible = false;

                        Session["DtTarifas"] = DtTarifas;

                        break;
                    case "7":

                        if (Tcargo == "2")
                        {
                            DtTarifas = GetData("EXEC Sp_QueryLCL_CargarTarifa '" + pais + "', " + impExp + ", '" + agente + "'");
                            GrdTarLCL.Visible = true;
                            GrdTarADC.Visible = false;
                            GrdTarLCL.DataSource = DtTarifas;
                            GrdTarLCL.DataBind();
                        }
                        else
                        {
                            DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'LCL', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '',''");
                            GrdTarADC.Visible = true;
                            GrdTarLCL.Visible = false;
                            GrdTarADC.DataSource = DtTarifas;
                            GrdTarADC.DataBind();
                        }

                        GrdTarFCL.Visible = false;
                        GrdTarAIR.Visible = false;
                        GrdTarADU.Visible = false;
                        GrdTarSEG.Visible = false;
                        GrdTarEXW.Visible = false;
                        GrdTarTRT.Visible = false;
                        GrdTarZPC.Visible = false;

                        Session["DtTarifas"] = DtTarifas;

                        break;
                    case "8":

                        if (agente != "")
                        {
                            if (Tcargo == "2")
                            { 
                                DtTarifas = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '','',''");
                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        if(cbotipoCntr.SelectedValue!="" && cbotipoCntr.SelectedValue != null)
                                        {
                                            string tipocnt = cbotipoCntr.SelectedValue;
                                            tam = rcbItem.Value.Trim() + tipocnt;
                                            DtTrabajo.Clear();
                                            DtTrabajo = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '" + agente + "','" + tam + "','DTA'");
                                            foreach (DataRow rg in DtTrabajo.Rows)
                                            {
                                                DtTarifas.Rows.Add(rg.ItemArray);
                                            }
                                        }

                                    }
                                }
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTrabajo = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '" + agente + "','','DTA'");
                                }

                                GrdTarTRT.Visible = true;
                                GrdTarADC.Visible = false;
                                GrdTarTRT.DataSource = DtTarifas;
                                GrdTarTRT.DataBind();
                            }
                            else
                            {

                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'DTA', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '',''");
                                }

                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        tam = rcbItem.Value.Trim();
                                        DtTrabajo.Clear();
                                        DtTrabajo = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'DTA', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '" + tam + "','" + cbotipoCntr.SelectedValue + "'");
                                        foreach (DataRow rg in DtTrabajo.Rows)
                                        {
                                            DtTarifas.Rows.Add(rg.ItemArray);
                                        }

                                    }
                                }


                                GrdTarADC.Visible = true;
                                GrdTarTRT.Visible = false;
                                GrdTarADC.DataSource = DtTarifas;
                                GrdTarADC.DataBind();
                            }


                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarZPC.Visible = false;

                            Session["DtTarifas"] = DtTarifas;
                        }
                        else
                        {
                            rdNotificacion.Show("Proveedor de la tarifa es Obligatorio");
                        }

                        break;

                    case "9":
                        if (Tcargo == "2")
                        {
                            bool encontro = false;
                            foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                            {
                                if (rcbItem.Checked == true)
                                {
                                    if (encontro == false)
                                        DtTarifas = GetData("EXEC Sp_QueryZPC_CargarTarifa 1, '', '', ''");

                                    encontro = true;

                                    tam = rcbItem.Value.Trim();
                                    DtTrabajo.Clear();
                                    DtTrabajo = GetData("EXEC Sp_QueryZPC_CargarTarifa  " + impExp + ", '" + linea + "', '" + tam + "', '" + cbotipoCntr.SelectedValue + "'");
                                    foreach (DataRow rg in DtTrabajo.Rows)
                                    {
                                        DtTarifas.Rows.Add(rg.ItemArray);
                                    }
                                }
                            }
                            if (encontro == false)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryZPC_CargarTarifa " + impExp + ", '" + linea + "', '', '" + cbotipoCntr.SelectedValue + "'");
                            }

                        }
                        else
                        {
                            DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'ZPC', " + impExp + ", '', '', 2, '',''");
                            foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                            {
                                if (rcbItem.Checked == true)
                                {
                                    tam = rcbItem.Value.Trim();
                                    DtTrabajo.Clear();
                                    DtTrabajo = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'FCL', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '" + tam + "','" + cbotipoCntr.SelectedValue + "'");
                                    foreach (DataRow rg in DtTrabajo.Rows)
                                    {
                                        DtTarifas.Rows.Add(rg.ItemArray);
                                    }

                                }
                            }
                        }
                        GrdTarFCL.Visible = false;
                        GrdTarAIR.Visible = false;
                        GrdTarLCL.Visible = false;
                        GrdTarADU.Visible = false;
                        GrdTarSEG.Visible = false;
                        GrdTarEXW.Visible = false;
                        GrdTarTRT.Visible = false;
                        GrdTarZPC.Visible = true;
                        GrdTarADC.Visible = false;
                        GrdTarZPC.DataSource = DtTarifas;
                        GrdTarZPC.DataBind();
                        Session["DtTarifas"] = DtTarifas;
                        break;

                    case "10":
                        if (agente != "")
                        {
                            if (Tcargo == "2")
                            {

                                DtTarifas = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '','',''");
                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        if (cbotipoCntr.SelectedValue != "" && cbotipoCntr.SelectedValue != null)
                                        {
                                            string tipocnt = cbotipoCntr.SelectedValue;
                                            tam = rcbItem.Value.Trim() + tipocnt;
                                            DtTrabajo.Clear();
                                            DtTrabajo = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '" + agente + "','" + tam + "','NAC'");
                                            foreach (DataRow rg in DtTrabajo.Rows)
                                            {
                                                DtTarifas.Rows.Add(rg.ItemArray);
                                            }
                                        }

                                    }
                                }
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTrabajo = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '" + agente + "','','NAC'");
                                }

                                GrdTarTRT.Visible = true;
                                GrdTarADC.Visible = false;
                                GrdTarTRT.DataSource = DtTarifas;
                                GrdTarTRT.DataBind();
                            }
                            else
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'NAC', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '',''");
                                }

                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        tam = rcbItem.Value.Trim();
                                        DtTrabajo.Clear();
                                        DtTrabajo = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'NAC', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '" + tam + "','" + cbotipoCntr.SelectedValue + "'");
                                        foreach (DataRow rg in DtTrabajo.Rows)
                                        {
                                            DtTarifas.Rows.Add(rg.ItemArray);
                                        }

                                    }
                                }

                                GrdTarADC.Visible = true;
                                GrdTarTRT.Visible = false;
                                GrdTarADC.DataSource = DtTarifas;
                                GrdTarADC.DataBind();
                            }

                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarZPC.Visible = false;

                            Session["DtTarifas"] = DtTarifas;
                        }

                        else
                        {
                            rdNotificacion.Show("Proveedor de la tarifa es Obligatorio");
                        }

                        break;

                    case "11":
                        if (agente != "")
                        {
                            if (Tcargo == "2")
                            {
                                
                                DtTarifas = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '','',''");
                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        if (cbotipoCntr.SelectedValue != "" && cbotipoCntr.SelectedValue != null)
                                        {
                                            string tipocnt = cbotipoCntr.SelectedValue;
                                            tam = rcbItem.Value.Trim() + tipocnt;
                                            DtTrabajo.Clear();
                                            DtTrabajo = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '" + agente + "','" + tam + "','OTM'");
                                            foreach (DataRow rg in DtTrabajo.Rows)
                                            {
                                                DtTarifas.Rows.Add(rg.ItemArray);
                                            }
                                        }

                                    }
                                }
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTrabajo = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '" + agente + "','','OTM'");
                                }

                                GrdTarTRT.Visible = true;
                                GrdTarADC.Visible = false;
                                GrdTarTRT.DataSource = DtTarifas;
                                GrdTarTRT.DataBind();
                            }
                            else
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'OTM', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '',''");
                                }

                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        tam = rcbItem.Value.Trim();
                                        DtTrabajo.Clear();
                                        DtTrabajo = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'OTM', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '" + tam + "','" + cbotipoCntr.SelectedValue + "'");
                                        foreach (DataRow rg in DtTrabajo.Rows)
                                        {
                                            DtTarifas.Rows.Add(rg.ItemArray);
                                        }

                                    }
                                }

                                GrdTarADC.Visible = true;
                                GrdTarTRT.Visible = false;
                                GrdTarADC.DataSource = DtTarifas;
                                GrdTarADC.DataBind();
                            }

                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarZPC.Visible = false;

                            Session["DtTarifas"] = DtTarifas;
                        }
                        else
                        {
                            rdNotificacion.Show("Proveedor de la tarifa es Obligatorio");
                        }

                        break;

                    case "12":
                        if (agente != "")
                        {
                            if (Tcargo == "2")
                            {
                                
                                DtTarifas = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '','',''");
                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        if (cbotipoCntr.SelectedValue != "" && cbotipoCntr.SelectedValue != null)
                                        {
                                            string tipocnt = cbotipoCntr.SelectedValue;
                                            tam = rcbItem.Value.Trim() + tipocnt;
                                            DtTrabajo.Clear();
                                            DtTrabajo = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '" + agente + "','" + tam + "','URB'");
                                            foreach (DataRow rg in DtTrabajo.Rows)
                                            {
                                                DtTarifas.Rows.Add(rg.ItemArray);
                                            }
                                        }

                                    }
                                }
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTrabajo = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '" + agente + "','','URB'");
                                }

                                GrdTarTRT.Visible = true;
                                GrdTarADC.Visible = false;
                                GrdTarTRT.DataSource = DtTarifas;
                                GrdTarTRT.DataBind();
                            }
                            else
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'URB', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '',''");
                                }

                                foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                {
                                    if (rcbItem.Checked == true)
                                    {
                                        tam = rcbItem.Value.Trim();
                                        DtTrabajo.Clear();
                                        DtTrabajo = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'URB', " + impExp + ", '" + cboLinea.SelectedValue.Trim() + "', '', " + cboTipoCargo.SelectedValue + ", '" + tam + "','" + cbotipoCntr.SelectedValue + "'");
                                        foreach (DataRow rg in DtTrabajo.Rows)
                                        {
                                            DtTarifas.Rows.Add(rg.ItemArray);
                                        }

                                    }
                                }

                                GrdTarADC.Visible = true;
                                GrdTarTRT.Visible = false;
                                GrdTarADC.DataSource = DtTarifas;
                                GrdTarADC.DataBind();
                            }

                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarZPC.Visible = false;

                            Session["DtTarifas"] = DtTarifas;
                        }
                        else
                        {
                            rdNotificacion.Show("Proveedor de la tarifa es Obligatorio");
                        }

                        break;

                }
            }

        }

        protected void cboTrayecto_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "";

            if (cboTipoTarifa.SelectedValue == "6" || cboTipoTarifa.SelectedValue == "7" || cboTipoTarifa.SelectedValue == "9" || cboTipoTarifa.SelectedValue == "3")
            {

                sqlSelectCommand = "select RTRIM(PAIS) AS CODIGO, RTRIM(NMP) AS NOMBRE from PAIS WHERE PAIS<>'CO' AND NMP LIKE '" + e.Text + "%' order by NOMBRE";
            }
            if (cboTipoTarifa.SelectedValue == "8" || cboTipoTarifa.SelectedValue == "10" || cboTipoTarifa.SelectedValue == "11" || cboTipoTarifa.SelectedValue == "12")
            {

                sqlSelectCommand = "select RTRIM(PAIS) AS CODIGO, RTRIM(NMP) AS NOMBRE from PAIS WHERE PAIS='CO' AND NMP LIKE '" + e.Text + "%' order by NOMBRE";
            }

            if (cboTipoTarifa.SelectedValue == "1")
            {

                sqlSelectCommand = "select RTRIM(PAIS) AS CODIGO, RTRIM(NMP) AS NOMBRE from PAIS WHERE NMP LIKE '" + e.Text + "%' order by NOMBRE";
            }
            DtExterna = GetData(sqlSelectCommand);
                cboTrayecto.ClearSelection();
                cboTrayecto.Items.Clear();
                cboTrayecto.DataSource = DtExterna;
                cboTrayecto.DataTextField = "NOMBRE";
                cboTrayecto.DataValueField = "CODIGO";
                cboTrayecto.Font.Size = 8;
                cboTrayecto.Font.Name = "Tahoma";
                cboTrayecto.DataBind();
         }

        protected void cboProveedor_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "";

            sqlSelectCommand = "select TOP 15 RTRIM(TERCERO) AS CODIGO, RTRIM(TER_RAZONS) AS NOMBRE from TERCEROS WHERE TERCERO LIKE '" + e.Text + "%' OR TER_RAZONS LIKE '" + e.Text + "%' order by NOMBRE";

            DtExterna = GetData(sqlSelectCommand);
            cboProveedor.ClearSelection();
            cboProveedor.Items.Clear();
            cboProveedor.DataSource = DtExterna;
            cboProveedor.DataTextField = "NOMBRE";
            cboProveedor.DataValueField = "CODIGO";
            cboProveedor.Font.Size = 8;
            cboProveedor.Font.Name = "Tahoma";
            cboProveedor.DataBind();
        }

        protected void cboLinea_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            if (cboTipoTarifa.SelectedValue != "" && cboTipoTarifa.SelectedValue != null)
            {
                if (cboTipoTarifa.SelectedValue == "1")
                {
                    DataTable DtExterna = new DataTable();
                    string sqlSelectCommand = "";

                    sqlSelectCommand = "select TOP 15 RTRIM(CODIGO) AS CODIGO, RTRIM(NOMBRE) AS NOMBRE from AIRLINE WHERE CODIGO LIKE '" + e.Text + "%' OR NOMBRE LIKE '" + e.Text + "%' order by NOMBRE";

                    DtExterna = GetData(sqlSelectCommand);
                    cboLinea.ClearSelection();
                    cboLinea.Items.Clear();
                    cboLinea.DataSource = DtExterna;
                    cboLinea.DataTextField = "NOMBRE";
                    cboLinea.DataValueField = "CODIGO";
                    cboLinea.Font.Size = 8;
                    cboLinea.Font.Name = "Tahoma";
                    cboLinea.DataBind();
                }
                if (cboTipoTarifa.SelectedValue == "6" || cboTipoTarifa.SelectedValue == "7" || cboTipoTarifa.SelectedValue == "9")
                {
                    DataTable DtExterna = new DataTable();
                    string sqlSelectCommand = "";

                    sqlSelectCommand = "select TOP 15 RTRIM(LNA) AS CODIGO, RTRIM(NOL) AS NOMBRE from LINEAMAR WHERE LNA LIKE '" + e.Text + "%' OR NOL LIKE '" + e.Text + "%' order by NOMBRE";

                    DtExterna = GetData(sqlSelectCommand);
                    cboLinea.ClearSelection();
                    cboLinea.Items.Clear();
                    cboLinea.DataSource = DtExterna;
                    cboLinea.DataTextField = "NOMBRE";
                    cboLinea.DataValueField = "CODIGO";
                    cboLinea.Font.Size = 8;
                    cboLinea.Font.Name = "Tahoma";
                    cboLinea.DataBind();
                }
            }
        }

        protected void cboTipoTarifa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTipoTarifa.SelectedValue == "3" || cboTipoTarifa.SelectedValue == "2" || cboTipoTarifa.SelectedValue == "5")
            {
                cboModalidad.Visible = true;
                lblmodalidad.Visible = true;
            }
        }

        protected void cboCliente_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "";

            sqlSelectCommand = "select TOP 15 RTRIM(TERCERO) AS CODIGO, RTRIM(TER_RAZONS) AS NOMBRE from TERCEROS WHERE TERCERO LIKE '" + e.Text + "%' OR TER_RAZONS LIKE '" + e.Text + "%' order by NOMBRE";

            DtExterna = GetData(sqlSelectCommand);
            cboCliente.ClearSelection();
            cboCliente.Items.Clear();
            cboCliente.DataSource = DtExterna;
            cboCliente.DataTextField = "NOMBRE";
            cboCliente.DataValueField = "CODIGO";
            cboCliente.Font.Size = 8;
            cboCliente.Font.Name = "Tahoma";
            cboCliente.DataBind();
        }

        protected bool GrabarInformacion(DataTable dtgrb, string tablaDest, string commUpdt)
        {
            bool respuesta = false;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
            {
                connection.Open();

                using (SqlTransaction tr = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                        {

                            if (dtgrb.Rows.Count > 0)
                            {
                                bulkCopy.DestinationTableName = tablaDest;
                                bulkCopy.WriteToServer(dtgrb);

                            }
                        }
                        if (commUpdt != "")
                        {
                            SqlCommand sqlcomando = new SqlCommand(commUpdt, connection);
                            sqlcomando.Transaction = tr;
                            sqlcomando.ExecuteNonQuery();
                        }
                        tr.Commit();
                        respuesta = true;
                        connection.Close();
                    }

                    catch (Exception ex)
                    {
                        tr.Rollback();
                        connection.Close();
                        respuesta = false;
                    }
                }
            }

            return respuesta;
        }

        protected void btnAdiciona_Click(object sender, EventArgs e)
        {

            if (cboTipoTarifa.SelectedValue != "" && cboTipoTarifa.SelectedValue != null)
            {
                if (Session["DtTarifas"] != null)
                {
                    DtTarifas = (DataTable)Session["DtTarifas"];
                }
                string wopcion = cboTipoTarifa.SelectedValue;

                switch (wopcion)
                {
                    case "1":

                        if (cboTipoCargo.SelectedValue == "2")
                        {
                            if (cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "" && cboPtoDestino.SelectedValue != "" && cboPtoDestino.SelectedValue != null)
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryAIR_CargarTarifa '', 1");
                                    GrdTarFCL.Visible = false;
                                    GrdTarAIR.Visible = true;
                                    GrdTarLCL.Visible = false;
                                    GrdTarADU.Visible = false;
                                    GrdTarSEG.Visible = false;
                                    GrdTarEXW.Visible = false;
                                    GrdTarTRT.Visible = false;
                                    GrdTarZPC.Visible = false;
                                    GrdTarADC.Visible = false;
                                }

                                DataRow rg = DtTarifas.NewRow();
                                rg["ORIGEN"] = cboPtoOrigen.Text;
                                rg["DESTINO"] = cboPtoDestino.Text;
                                //rg["AGENTE"] = cboProveedor.Text;
                                rg["LINEA"] = cboLinea.Text.Trim() + "-" + cboLinea.SelectedValue.Trim();
                                rg["NOMBRE"] = "FLETE AEREO INTERNACIONAL";
                                DtTarifas.Rows.Add(rg);
                                GrdTarAIR.DataSource = DtTarifas;
                                GrdTarAIR.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                            else
                            {
                                rdNotificacion.Show("El origen y el destino son obligatorios");
                            }
                        }
                        else
                        {
                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarTRT.Visible = false;
                            GrdTarZPC.Visible = false;
                            GrdTarADC.Visible = true;

                            if (DtTarifas.Rows.Count == 0)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'AE', 0, '', '', 0, '',''");

                            }

                            DataRow rg = DtTarifas.NewRow();
                            //rg["AGENTE"] = cboProveedor.Text;
                            rg["Proveedor"] = cboLinea.Text;
                            rg["Cliente"] = cboCliente.Text;
                            rg["Nombre"] = "";
                            rg["Cobro_por"] = "";
                            rg["Moneda"] = "";
                            rg["Minima"] = 0;
                            rg["Mrg_Minima"] = 0;
                            rg["Valor"] = 0;
                            rg["Margen_Sgrd"] = 0;
                            rg["LugarCgo"] = "";
                            rg["Notas_Comercial"] = "";
                            rg["Notas_Cliente"] = "";
                            rg["Tamano"] = "";
                            rg["Tipocntr"] = "";

                            DtTarifas.Rows.Add(rg);
                            GrdTarADC.DataSource = DtTarifas;
                            GrdTarADC.DataBind();
                            Session["DtTarifas"] = DtTarifas;
                        }

                        break;
                    case "2":

                        if (cboTipoCargo.SelectedValue == "2")
                        {
                            if (cboProveedor.SelectedValue != null && cboProveedor.SelectedValue != "")
                            {
                                if (cboModalidad.SelectedValue != null && cboModalidad.SelectedValue != "")
                                {
                                    if (DtTarifas.Rows.Count == 0)
                                    {
                                        DtTarifas = GetData("EXEC Sp_QueryADUANA_CargarTarifa 0, ''");
                                        GrdTarFCL.Visible = false;
                                        GrdTarAIR.Visible = false;
                                        GrdTarLCL.Visible = false;
                                        GrdTarADU.Visible = true;
                                        GrdTarSEG.Visible = false;
                                        GrdTarEXW.Visible = false;
                                        GrdTarTRT.Visible = false;
                                        GrdTarADC.Visible = false;
                                    }

                                    DataRow rg = DtTarifas.NewRow();

                                    //rg["AGENTE"] = cboProveedor.Text;

                                    rg["NOMBRE"] = "DESADUANAMIENTO";
                                    rg["MODALIDAD"] = cboModalidad.SelectedValue;
                                    DtTarifas.Rows.Add(rg);
                                    GrdTarADU.DataSource = DtTarifas;
                                    GrdTarADU.DataBind();
                                    Session["DtTarifas"] = DtTarifas;
                                }
                                else
                                {
                                    rdNotificacion.Show("La modalidad es Obligatoria");
                                }
                            }
                            else
                            {
                                rdNotificacion.Show("El Proveedor de la tarifa es Obligatorio");
                            }
                        }
                        else
                        {
                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarTRT.Visible = false;
                            GrdTarZPC.Visible = false;
                            GrdTarADC.Visible = true;

                            if (DtTarifas.Rows.Count == 0)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'ADU', 0, '', '', " + cboTipoCargo.SelectedValue + ", '',''");
                            }

                            DataRow rg = DtTarifas.NewRow();
                            //rg["AGENTE"] = cboProveedor.Text;
                            rg["Proveedor"] = cboProveedor.Text;
                            rg["Cliente"] = cboCliente.Text;
                            rg["Nombre"] = "";
                            rg["Cobro_por"] = "";
                            rg["Moneda"] = "";
                            rg["Minima"] = 0;
                            rg["Mrg_Minima"] = 0;
                            rg["Valor"] = 0;
                            rg["Margen_Sgrd"] = 0;
                            rg["LugarCgo"] = "";
                            rg["Notas_Comercial"] = "";
                            rg["Notas_Cliente"] = "";
                            rg["Tamano"] = "";
                            rg["Tipocntr"] = "";

                            DtTarifas.Rows.Add(rg);
                            GrdTarADC.DataSource = DtTarifas;
                            GrdTarADC.DataBind();
                            Session["DtTarifas"] = DtTarifas;
                        }

                        break;
                    case "3":
                        if (cboProveedor.SelectedValue != null && cboProveedor.SelectedValue != "")
                        {
                            if (cboModalidad.SelectedValue != null && cboModalidad.SelectedValue != "")
                            {
                                string origen = "", destino = "", cadena="";
                                String[] cadarr;
                                if (cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "")
                                {
                                    origen = cboPtoOrigen.Text;
                                    if (origen.Contains("-"))
                                    {
                                        cadarr = origen.Split('-');
                                        origen = cadarr[0];
                                    }
                                    
                                }
                                if (cboPtoDestino.SelectedValue != null && cboPtoDestino.SelectedValue != "")
                                {
                                    destino = cboPtoDestino.Text;
                                    if (destino.Contains("-"))
                                    {
                                        cadarr = destino.Split('-');
                                        destino = cadarr[0];
                                    }

                                }

                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryEXWORKS_CargarTarifa '',1, 1, '','',''");
                                    GrdTarFCL.Visible = false;
                                    GrdTarAIR.Visible = false;
                                    GrdTarLCL.Visible = false;
                                    GrdTarADU.Visible = false;
                                    GrdTarSEG.Visible = false;
                                    GrdTarEXW.Visible = true;
                                    GrdTarTRT.Visible = false;
                                    GrdTarADC.Visible = false;
                                }

                                if (cboModalidad.SelectedValue == "FCL")
                                {
                                    if (cbotipoCntr.SelectedValue != null && cbotipoCntr.SelectedValue != "")
                                    {
                                        string tam = "";
                                        
                                        foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                        {
                                            if (rcbItem.Checked == true)
                                            {
                                                tam = rcbItem.Value.Trim();

                                                DataRow rg = DtTarifas.NewRow();

                                                rg["AGENTE"] = cboCliente.SelectedValue.Trim();
                                                rg["MODALIDAD"] = cboModalidad.SelectedValue;
                                                rg["TIPOCNTR"] = cbotipoCntr.SelectedValue;
                                                rg["TAMANO"] = tam;
                                                rg["ORIGEN"] = origen;
                                                rg["DESTINO"] = destino;

                                                DtTarifas.Rows.Add(rg);

                                            }
                                        }
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("El tipo y tamano del Contenedor son obligatorios");
                                    }
                                }
                                else
                                {

                                    DataRow rg = DtTarifas.NewRow();
                                    //rg["LINEA"] = cboProveedor.SelectedValue.Trim();
                                    rg["AGENTE"] = cboCliente.SelectedValue.Trim();
                                    rg["MODALIDAD"] = cboModalidad.SelectedValue;
                                    rg["TIPOCNTR"] = "";
                                    rg["TAMANO"] = "";
                                    rg["ORIGEN"] = origen;
                                    rg["DESTINO"] = destino;
                                    DtTarifas.Rows.Add(rg);
                                }

                                GrdTarEXW.DataSource = DtTarifas;
                                GrdTarEXW.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                            else
                            {
                                rdNotificacion.Show("La modalidad es Obligatoria");
                            }
                        }
                        else
                        {
                            rdNotificacion.Show("El Proveedor de la tarifa es Obligatorio");
                        }

                        break;
                    case "4":
                        if (cboProveedor.SelectedValue != null && cboProveedor.SelectedValue != "")
                        {
                            if (cboModalidad.SelectedValue != null && cboModalidad.SelectedValue != "")
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QuerySEGURO_CargarTarifa 0, ''");
                                    GrdTarFCL.Visible = false;
                                    GrdTarAIR.Visible = false;
                                    GrdTarLCL.Visible = false;
                                    GrdTarADU.Visible = false;
                                    GrdTarSEG.Visible = true;
                                    GrdTarEXW.Visible = false;
                                    GrdTarTRT.Visible = false;
                                    GrdTarADC.Visible = false;
                                }

                                DataRow rg = DtTarifas.NewRow();

                                //rg["AGENTE"] = cboProveedor.Text;

                                rg["NOMBRE"] = "COORDINACION Y MANEJO DEL RIESGO";

                                DtTarifas.Rows.Add(rg);
                                GrdTarSEG.DataSource = DtTarifas;
                                GrdTarSEG.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                            else
                            {
                                rdNotificacion.Show("La modalidad es Obligatoria");
                            }
                        }
                        else
                        {
                            rdNotificacion.Show("El Proveedor de la tarifa es Obligatorio");
                        }
                        break;
                    case "5":

                        break;
                    case "6":

                        if (cboTipoCargo.SelectedValue == "2")
                        {
                            if (cboProveedor.SelectedValue != null && cboProveedor.SelectedValue != "" && cboLinea.SelectedValue != null && cboLinea.SelectedValue != "" && cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "" && cboPtoDestino.SelectedValue != null && cboPtoDestino.SelectedValue != "")
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryFCL_CargarTarifa '', 1, '', '', ''");
                                    GrdTarFCL.Visible = true;
                                    GrdTarAIR.Visible = false;
                                    GrdTarLCL.Visible = false;
                                    GrdTarADU.Visible = false;
                                    GrdTarSEG.Visible = false;
                                    GrdTarEXW.Visible = false;
                                    GrdTarTRT.Visible = false;
                                    GrdTarADC.Visible = false;
                                }
                                bool encontro = false;
                                if (cbotipoCntr.SelectedValue != null && cbotipoCntr.SelectedValue != "" && cboTipoContrato.SelectedValue != null && cboTipoContrato.SelectedValue != "")
                                {
                                    string tam = "";
                                    foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                    {
                                        if (rcbItem.Checked == true)
                                        {
                                            encontro = true;
                                            tam = rcbItem.Value.Trim();

                                            DataRow rg = DtTarifas.NewRow();
                                            rg["ORIGEN"] = cboPtoOrigen.Text;
                                            rg["DESTINO"] = cboPtoDestino.Text;
                                            rg["LINEA"] = cboLinea.Text.Trim() + "-" + cboLinea.SelectedValue.Trim();
                                            rg["NOMBRE"] = "FLETE INTERNACIONAL";
                                            rg["TIPOCNTR"] = cbotipoCntr.SelectedValue;
                                            rg["TAMANO"] = tam;
                                            rg["CONTRATO"] = cboTipoContrato.SelectedValue.Trim();
                                            DtTarifas.Rows.Add(rg);
                                        }
                                    }
                                    if (encontro == false)
                                        rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                }

                                else
                                {
                                    rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                }

                                GrdTarFCL.DataSource = DtTarifas;
                                GrdTarFCL.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                            else
                            {
                                rdNotificacion.Show("El Proveedor de la tarifa, la linea, Origen y Destino son obligatorios");
                            }
                        }
                        else
                        {
                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarTRT.Visible = false;
                            GrdTarZPC.Visible = false;
                            GrdTarADC.Visible = true;

                            if (DtTarifas.Rows.Count == 0)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'FCL', 0, '', '', 2, '',''");
                            }
                            string tam = "";
                            bool encontro = false;
                            foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                            {
                                if (rcbItem.Checked == true)
                                {
                                    encontro = true;
                                    tam = rcbItem.Value.Trim();
                                    DataRow rg = DtTarifas.NewRow();

                                    rg["Proveedor"] = cboLinea.SelectedValue.Trim();
                                    rg["Cliente"] = cboCliente.Text;
                                    rg["Nombre"] = "";
                                    rg["Cobro_por"] = "";
                                    rg["Moneda"] = "";
                                    rg["Minima"] = 0;
                                    rg["Mrg_Minima"] = 0;
                                    rg["Valor"] = 0;
                                    rg["Margen_Sgrd"] = 0;
                                    rg["LugarCgo"] = "";
                                    rg["Notas_Comercial"] = "";
                                    rg["Notas_Cliente"] = "";
                                    rg["TAMANO"] = tam;
                                    rg["TIPOCNTR"] = cbotipoCntr.SelectedValue;

                                    DtTarifas.Rows.Add(rg);
                                }
                            }
                            if (encontro == false)
                                rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                            else
                            {
                                GrdTarADC.DataSource = DtTarifas;
                                GrdTarADC.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                        }

                        break;

                    case "7":

                        if (cboTipoCargo.SelectedValue == "2")
                        {
                            if (cboProveedor.SelectedValue != null && cboProveedor.SelectedValue != "" && cboLinea.SelectedValue != null && cboLinea.SelectedValue != "" && cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "" && cboPtoDestino.SelectedValue != null && cboPtoDestino.SelectedValue != "")
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryLCL_CargarTarifa '', 1, ''");
                                    GrdTarFCL.Visible = false;
                                    GrdTarAIR.Visible = false;
                                    GrdTarLCL.Visible = true;
                                    GrdTarADU.Visible = false;
                                    GrdTarSEG.Visible = false;
                                    GrdTarEXW.Visible = false;
                                    GrdTarTRT.Visible = false;
                                    GrdTarZPC.Visible = false;
                                }

                                DataRow rg = DtTarifas.NewRow();
                                rg["ORIGEN"] = cboPtoOrigen.Text;
                                rg["DESTINO"] = cboPtoDestino.Text;
                                rg["LINEA"] = cboLinea.Text.Trim() + "-" + cboLinea.SelectedValue.Trim();
                                rg["NOMBRE"] = "FLETE LCL";
                                rg["CONTRATO"] = cboTipoContrato.SelectedValue.Trim();

                                DtTarifas.Rows.Add(rg);
                                GrdTarLCL.DataSource = DtTarifas;
                                GrdTarLCL.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                            else
                            {
                                rdNotificacion.Show("la Linea, el origen y el destino son obligatorios");
                            }
                        }
                        else
                        {
                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarTRT.Visible = false;
                            GrdTarZPC.Visible = false;
                            GrdTarADC.Visible = true;

                            if (DtTarifas.Rows.Count == 0)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'LCL', 0, '', '', " + cboTipoCargo.SelectedValue + ", '',''");
                            }

                            DataRow rg = DtTarifas.NewRow();
                            //rg["AGENTE"] = cboProveedor.Text;
                            rg["Proveedor"] = cboProveedor.Text;
                            rg["Cliente"] = cboCliente.Text;
                            rg["Nombre"] = "";
                            rg["Cobro_por"] = "";
                            rg["Moneda"] = "";
                            rg["Minima"] = 0;
                            rg["Mrg_Minima"] = 0;
                            rg["Valor"] = 0;
                            rg["Margen_Sgrd"] = 0;
                            rg["LugarCgo"] = "";
                            rg["Notas_Comercial"] = "";
                            rg["Notas_Cliente"] = "";
                            rg["Tamano"] = "";
                            rg["Tipocntr"] = "";

                            DtTarifas.Rows.Add(rg);
                            GrdTarADC.DataSource = DtTarifas;
                            GrdTarADC.DataBind();
                            Session["DtTarifas"] = DtTarifas;
                        }
                        break;

                    case "8":

                        if (cboTipoCargo.SelectedValue == "2")
                        {
                            if (cboProveedor.SelectedValue != null && cboProveedor.SelectedValue != "" && cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "" && cboPtoDestino.SelectedValue != null && cboPtoDestino.SelectedValue != "")
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '', 1, ''");
                                    GrdTarFCL.Visible = false;
                                    GrdTarAIR.Visible = false;
                                    GrdTarLCL.Visible = false;
                                    GrdTarADU.Visible = false;
                                    GrdTarSEG.Visible = false;
                                    GrdTarEXW.Visible = false;
                                    GrdTarTRT.Visible = true;
                                    GrdTarZPC.Visible = false;
                                    GrdTarADC.Visible = false;
                                }

                                if (cbotipoCntr.SelectedValue != "LTL")
                                {
                                    if (cboTipoContrato.SelectedValue != null && cboTipoContrato.SelectedValue != "" && cbotipoCntr.SelectedValue != "")
                                    {
                                        string tam = "", wticntr = "";
                                        wticntr = cbotipoCntr.SelectedValue;
                                        foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                        {
                                            if (rcbItem.Checked == true)
                                            {

                                                tam = rcbItem.Value.Trim();

                                                DataRow rg = DtTarifas.NewRow();
                                                rg["ORIGEN"] = cboPtoOrigen.Text;
                                                rg["DESTINO"] = cboPtoDestino.Text;
                                                rg["PROVEEDOR"] = cboProveedor.Text.Trim() + "-" + cboProveedor.SelectedValue.Trim();
                                                rg["NOMBRE"] = "TRANSPORTE TERRESTRE";
                                                rg["TAMANO"] = tam + wticntr;
                                                DtTarifas.Rows.Add(rg);
                                            }
                                        }
                                        GrdTarTRT.DataSource = DtTarifas;
                                        GrdTarTRT.DataBind();
                                        Session["DtTarifas"] = DtTarifas;
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                    }
                                }
                                else
                                {
                                    DataRow rg = DtTarifas.NewRow();
                                    rg["ORIGEN"] = cboPtoOrigen.Text;
                                    rg["DESTINO"] = cboPtoDestino.Text;
                                    rg["PROVEEDOR"] = cboProveedor.Text.Trim() + "-" + cboProveedor.SelectedValue.Trim();
                                    rg["NOMBRE"] = "TRANSPORTE TERRESTRE";
                                    rg["TAMANO"] = "LTL";
                                    DtTarifas.Rows.Add(rg);

                                    GrdTarTRT.DataSource = DtTarifas;
                                    GrdTarTRT.DataBind();
                                    Session["DtTarifas"] = DtTarifas;
                                }
                            }
                            else
                            {
                                rdNotificacion.Show("El origen y el destino son obligatorios");
                            }
                        }
                        else
                        {
                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarTRT.Visible = false;
                            GrdTarZPC.Visible = false;
                            GrdTarADC.Visible = true;

                            if (DtTarifas.Rows.Count == 0)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'DTA','', '', '', " + cboTipoCargo.SelectedValue + ", '',''");
                            }

                            if (cbotipoCntr.SelectedValue != "LTL")
                            {
                                if (cboTipoContrato.SelectedValue != null && cboTipoContrato.SelectedValue != "" && cbotipoCntr.SelectedValue != "")
                                {
                                    string tam = "", wticntr = "";
                                    wticntr = cbotipoCntr.SelectedValue;
                                    foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                    {
                                        if (rcbItem.Checked == true)
                                        {

                                            tam = rcbItem.Value.Trim();

                                            DataRow rg = DtTarifas.NewRow();

                                            rg["Proveedor"] = cboProveedor.Text + "-" + cboProveedor.SelectedValue.Trim();
                                            rg["Cliente"] = "";
                                            rg["Nombre"] = "";
                                            rg["Cobro_por"] = "CNTR";
                                            rg["Moneda"] = "COP";
                                            rg["Minima"] = 0;
                                            rg["Mrg_Minima"] = 0;
                                            rg["Valor"] = 0;
                                            rg["Margen_Sgrd"] = 0;
                                            rg["LugarCgo"] = cboPtoDestino.SelectedValue != null ? "CO"+cboPtoDestino.Text.Trim() : "" ;
                                            rg["Notas_Comercial"] = "";
                                            rg["Notas_Cliente"] = "";
                                            rg["Tamano"] = tam;
                                            rg["Tipocntr"] = wticntr;

                                            DtTarifas.Rows.Add(rg);

                                        }
                                    }
                                    GrdTarADC.DataSource = DtTarifas;
                                    GrdTarADC.DataBind();
                                    Session["DtTarifas"] = DtTarifas;
                                }
                                else
                                {
                                    rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                }
                            }
                            else 
                            { 
                                DataRow rg = DtTarifas.NewRow();
                                //rg["AGENTE"] = cboProveedor.Text;
                                rg["Proveedor"] = cboProveedor.Text + "-" + cboProveedor.SelectedValue.Trim();
                                rg["Cliente"] = "";
                                rg["Nombre"] = "";
                                rg["Cobro_por"] = "";
                                rg["Moneda"] = "";
                                rg["Minima"] = 0;
                                rg["Mrg_Minima"] = 0;
                                rg["Valor"] = 0;
                                rg["Margen_Sgrd"] = 0;
                                rg["LugarCgo"] = cboPtoOrigen.SelectedValue != null ? "CO" + cboPtoOrigen.SelectedValue.Trim() : "";
                                rg["Notas_Comercial"] = "";
                                rg["Notas_Cliente"] = "";
                                rg["Tamano"] = "";
                                rg["Tipocntr"] = "LTL";

                                DtTarifas.Rows.Add(rg);
                                GrdTarADC.DataSource = DtTarifas;
                                GrdTarADC.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }

                        }
                        break;

                    case "9":
                        if (cboTipoCargo.SelectedValue == "2")
                        {
                            if (cboLinea.SelectedValue != null && cboLinea.SelectedValue != "" && cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "" && cboPtoDestino.SelectedValue != null && cboPtoDestino.SelectedValue != "")
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryZPC_CargarTarifa 1, '', '', ''");
                                    GrdTarFCL.Visible = false;
                                    GrdTarAIR.Visible = false;
                                    GrdTarLCL.Visible = false;
                                    GrdTarADU.Visible = false;
                                    GrdTarSEG.Visible = false;
                                    GrdTarEXW.Visible = false;
                                    GrdTarTRT.Visible = false;
                                    GrdTarZPC.Visible = true;
                                    GrdTarADC.Visible = false;
                                }
                                bool encontro = false;
                                if (cbotipoCntr.SelectedValue != null && cbotipoCntr.SelectedValue != "" && cboTipoContrato.SelectedValue != null && cboTipoContrato.SelectedValue != "")
                                {
                                    string tam = "";
                                    foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                    {
                                        if (rcbItem.Checked == true)
                                        {
                                            encontro = true;
                                            tam = rcbItem.Value.Trim();

                                            DataRow rg = DtTarifas.NewRow();
                                            rg["ORIGEN"] = cboPtoOrigen.Text;
                                            rg["DESTINO"] = cboPtoDestino.Text;
                                            rg["LINEA"] = cboLinea.Text.Trim() + "-" + cboLinea.SelectedValue.Trim();
                                            rg["TIPOCNTR"] = cbotipoCntr.SelectedValue;
                                            rg["TAMANO"] = tam;
                                            rg["CONTRATO"] = cboTipoContrato.SelectedValue.Trim();
                                            DtTarifas.Rows.Add(rg);
                                        }
                                    }
                                    if (encontro == false)
                                        rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                }

                                else
                                {
                                    rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                }

                                GrdTarZPC.DataSource = DtTarifas;
                                GrdTarZPC.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                            else
                            {
                                rdNotificacion.Show("la linea, Origen y Destino son obligatorios");
                            }
                        }
                        else
                        {
                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarTRT.Visible = false;
                            GrdTarZPC.Visible = false;
                            GrdTarADC.Visible = true;

                            if (DtTarifas.Rows.Count == 0)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'ZPC', 0, '', '', 2, '',''");
                            }
                            string tam = "";
                            bool encontro = false;
                            foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                            {
                                if (rcbItem.Checked == true)
                                {
                                    encontro = true;
                                    tam = rcbItem.Value.Trim();
                                    DataRow rg = DtTarifas.NewRow();

                                    rg["Proveedor"] = cboProveedor.Text;
                                    rg["Cliente"] = cboCliente.Text;
                                    rg["Nombre"] = "";
                                    rg["Cobro_por"] = "";
                                    rg["Moneda"] = "";
                                    rg["Minima"] = 0;
                                    rg["Mrg_Minima"] = 0;
                                    rg["Valor"] = 0;
                                    rg["Margen_Sgrd"] = 0;
                                    rg["LugarCgo"] = cboPtoOrigen.SelectedValue != null ? "CO" + cboPtoOrigen.SelectedValue.Trim() : "";
                                    rg["Notas_Comercial"] = "";
                                    rg["Notas_Cliente"] = "";
                                    rg["TAMANO"] = tam;
                                    rg["TIPOCNTR"] = cbotipoCntr.SelectedValue;

                                    DtTarifas.Rows.Add(rg);
                                }
                            }
                            if (encontro == false)
                                rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                            else
                            {
                                GrdTarADC.DataSource = DtTarifas;
                                GrdTarADC.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                        }

                        break;

                    case "10":

                        if (cboTipoCargo.SelectedValue == "2")
                        {
                            if (cboProveedor.SelectedValue != null && cboProveedor.SelectedValue != "" && cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "" && cboPtoDestino.SelectedValue != null && cboPtoDestino.SelectedValue != "")
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '', 1, ''");
                                    GrdTarFCL.Visible = false;
                                    GrdTarAIR.Visible = false;
                                    GrdTarLCL.Visible = false;
                                    GrdTarADU.Visible = false;
                                    GrdTarSEG.Visible = false;
                                    GrdTarEXW.Visible = false;
                                    GrdTarTRT.Visible = true;
                                    GrdTarZPC.Visible = false;
                                    GrdTarADC.Visible = false;
                                }

                                if (cbotipoCntr.SelectedValue != "LTL")
                                {
                                    if (cboTipoContrato.SelectedValue != null && cboTipoContrato.SelectedValue != "" && cbotipoCntr.SelectedValue != "")
                                    {
                                        string tam = "", wticntr = "";
                                        wticntr = cbotipoCntr.SelectedValue;
                                        foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                        {
                                            if (rcbItem.Checked == true)
                                            {

                                                tam = rcbItem.Value.Trim();

                                                DataRow rg = DtTarifas.NewRow();
                                                rg["ORIGEN"] = cboPtoOrigen.Text;
                                                rg["DESTINO"] = cboPtoDestino.Text;
                                                rg["PROVEEDOR"] = cboProveedor.Text.Trim() + "-" + cboProveedor.SelectedValue.Trim();
                                                rg["NOMBRE"] = "TRANSPORTE TERRESTRE";
                                                rg["TAMANO"] = tam + wticntr;
                                                DtTarifas.Rows.Add(rg);
                                            }
                                        }
                                        GrdTarTRT.DataSource = DtTarifas;
                                        GrdTarTRT.DataBind();
                                        Session["DtTarifas"] = DtTarifas;
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                    }
                                }
                                else
                                {
                                    DataRow rg = DtTarifas.NewRow();
                                    rg["ORIGEN"] = cboPtoOrigen.Text;
                                    rg["DESTINO"] = cboPtoDestino.Text;
                                    rg["PROVEEDOR"] = cboProveedor.Text.Trim() + "-" + cboProveedor.SelectedValue.Trim();
                                    rg["NOMBRE"] = "TRANSPORTE TERRESTRE";
                                    rg["TAMANO"] = "LTL";
                                    DtTarifas.Rows.Add(rg);

                                    GrdTarTRT.DataSource = DtTarifas;
                                    GrdTarTRT.DataBind();
                                    Session["DtTarifas"] = DtTarifas;
                                }
                            }
                            else
                            {
                                rdNotificacion.Show("El origen y el destino son obligatorios");
                            }

                        }
                        else
                        {
                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarTRT.Visible = false;
                            GrdTarZPC.Visible = false;
                            GrdTarADC.Visible = true;

                            if (DtTarifas.Rows.Count == 0)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'NAC','', '', '', " + cboTipoCargo.SelectedValue + ", '',''");
                            }

                            if (cbotipoCntr.SelectedValue != "LTL")
                            {
                                if (cboTipoContrato.SelectedValue != null && cboTipoContrato.SelectedValue != "" && cbotipoCntr.SelectedValue != "")
                                {
                                    string tam = "", wticntr = "";
                                    wticntr = cbotipoCntr.SelectedValue;
                                    foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                    {
                                        if (rcbItem.Checked == true)
                                        {

                                            tam = rcbItem.Value.Trim();

                                            DataRow rg = DtTarifas.NewRow();
                                            //rg["AGENTE"] = cboProveedor.Text;
                                            rg["Proveedor"] = cboProveedor.Text + "-" + cboProveedor.SelectedValue.Trim();
                                            rg["Cliente"] = "";
                                            rg["Nombre"] = "";
                                            rg["Cobro_por"] = "CNTR";
                                            rg["Moneda"] = "COP";
                                            rg["Minima"] = 0;
                                            rg["Mrg_Minima"] = 0;
                                            rg["Valor"] = 0;
                                            rg["Margen_Sgrd"] = 0;
                                            rg["LugarCgo"] = cboPtoOrigen.SelectedValue != null ? "CO" + cboPtoOrigen.SelectedValue.Trim() : "";
                                            rg["Notas_Comercial"] = "";
                                            rg["Notas_Cliente"] = "";
                                            rg["Tamano"] = tam;
                                            rg["Tipocntr"] = wticntr;

                                            DtTarifas.Rows.Add(rg);

                                        }
                                    }
                                    GrdTarADC.DataSource = DtTarifas;
                                    GrdTarADC.DataBind();
                                    Session["DtTarifas"] = DtTarifas;
                                }
                                else
                                {
                                    rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                }
                            }
                            else
                            {
                                DataRow rg = DtTarifas.NewRow();
                                //rg["AGENTE"] = cboProveedor.Text;
                                rg["Proveedor"] = cboProveedor.Text + "-" + cboProveedor.SelectedValue.Trim();
                                rg["Cliente"] = "";
                                rg["Nombre"] = "";
                                rg["Cobro_por"] = "";
                                rg["Moneda"] = "";
                                rg["Minima"] = 0;
                                rg["Mrg_Minima"] = 0;
                                rg["Valor"] = 0;
                                rg["Margen_Sgrd"] = 0;
                                rg["LugarCgo"] = cboPtoOrigen.SelectedValue != null ? "CO" + cboPtoOrigen.SelectedValue.Trim() : "";
                                rg["Notas_Comercial"] = "";
                                rg["Notas_Cliente"] = "";
                                rg["Tamano"] = "";
                                rg["Tipocntr"] = "LTL";

                                DtTarifas.Rows.Add(rg);
                                GrdTarADC.DataSource = DtTarifas;
                                GrdTarADC.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                        }

                        break;

                    case "11":

                        if (cboTipoCargo.SelectedValue == "2")
                        {
                            if (cboProveedor.SelectedValue != null && cboProveedor.SelectedValue != "" && cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "" && cboPtoDestino.SelectedValue != null && cboPtoDestino.SelectedValue != "")
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '', 1, ''");
                                    GrdTarFCL.Visible = false;
                                    GrdTarAIR.Visible = false;
                                    GrdTarLCL.Visible = false;
                                    GrdTarADU.Visible = false;
                                    GrdTarSEG.Visible = false;
                                    GrdTarEXW.Visible = false;
                                    GrdTarTRT.Visible = true;
                                    GrdTarZPC.Visible = false;
                                    GrdTarADC.Visible=false;
                                }

                                if (cbotipoCntr.SelectedValue != "LTL")
                                {
                                    if (cboTipoContrato.SelectedValue != null && cboTipoContrato.SelectedValue != "" && cbotipoCntr.SelectedValue != "")
                                    {
                                        string tam = "", wticntr = "";
                                        wticntr = cbotipoCntr.SelectedValue;
                                        foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                        {
                                            if (rcbItem.Checked == true)
                                            {

                                                tam = rcbItem.Value.Trim();

                                                DataRow rg = DtTarifas.NewRow();
                                                rg["ORIGEN"] = cboPtoOrigen.Text;
                                                rg["DESTINO"] = cboPtoDestino.Text;
                                                rg["PROVEEDOR"] = cboProveedor.Text.Trim() + "-" + cboProveedor.SelectedValue.Trim();
                                                rg["NOMBRE"] = "TRANSPORTE TERRESTRE";
                                                rg["TAMANO"] = tam + wticntr;
                                                DtTarifas.Rows.Add(rg);
                                            }
                                        }
                                        GrdTarTRT.DataSource = DtTarifas;
                                        GrdTarTRT.DataBind();
                                        Session["DtTarifas"] = DtTarifas;
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                    }
                                }
                                else
                                {
                                    DataRow rg = DtTarifas.NewRow();
                                    rg["ORIGEN"] = cboPtoOrigen.Text;
                                    rg["DESTINO"] = cboPtoDestino.Text;
                                    rg["PROVEEDOR"] = cboProveedor.Text.Trim() + "-" + cboProveedor.SelectedValue.Trim();
                                    rg["NOMBRE"] = "TRANSPORTE TERRESTRE";
                                    rg["TAMANO"] = "LTL";
                                    DtTarifas.Rows.Add(rg);

                                    GrdTarTRT.DataSource = DtTarifas;
                                    GrdTarTRT.DataBind();
                                    Session["DtTarifas"] = DtTarifas;

                                }
                            }
                            else
                            {
                                rdNotificacion.Show("El origen y el destino son obligatorios");
                            }
                        }
                        else
                        {
                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarTRT.Visible = false;
                            GrdTarZPC.Visible = false;
                            GrdTarADC.Visible = true;

                            if (DtTarifas.Rows.Count == 0)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'OTM','', '', '', " + cboTipoCargo.SelectedValue + ", '',''");
                            }

                            if (cbotipoCntr.SelectedValue != "LTL")
                            {
                                if (cboTipoContrato.SelectedValue != null && cboTipoContrato.SelectedValue != "" && cbotipoCntr.SelectedValue != "")
                                {
                                    string tam = "", wticntr = "";
                                    wticntr = cbotipoCntr.SelectedValue;
                                    foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                    {
                                        if (rcbItem.Checked == true)
                                        {

                                            tam = rcbItem.Value.Trim();

                                            DataRow rg = DtTarifas.NewRow();
                                            //rg["AGENTE"] = cboProveedor.Text;
                                            rg["Proveedor"] = cboProveedor.Text + "-" + cboProveedor.SelectedValue.Trim();
                                            rg["Cliente"] = "";
                                            rg["Nombre"] = "";
                                            rg["Cobro_por"] = "CNTR";
                                            rg["Moneda"] = "COP";
                                            rg["Minima"] = 0;
                                            rg["Mrg_Minima"] = 0;
                                            rg["Valor"] = 0;
                                            rg["Margen_Sgrd"] = 0;
                                            rg["LugarCgo"] = cboPtoOrigen.SelectedValue != null ? "CO" + cboPtoOrigen.SelectedValue.Trim() : "";
                                            rg["Notas_Comercial"] = "";
                                            rg["Notas_Cliente"] = "";
                                            rg["Tamano"] = tam;
                                            rg["Tipocntr"] = wticntr;

                                            DtTarifas.Rows.Add(rg);

                                        }
                                    }
                                    GrdTarADC.DataSource = DtTarifas;
                                    GrdTarADC.DataBind();
                                    Session["DtTarifas"] = DtTarifas;
                                }
                                else
                                {
                                    rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                }
                            }
                            else
                            {
                                DataRow rg = DtTarifas.NewRow();
                                //rg["AGENTE"] = cboProveedor.Text;
                                rg["Proveedor"] = cboProveedor.Text + "-" + cboProveedor.SelectedValue.Trim();
                                rg["Cliente"] = "";
                                rg["Nombre"] = "";
                                rg["Cobro_por"] = "";
                                rg["Moneda"] = "";
                                rg["Minima"] = 0;
                                rg["Mrg_Minima"] = 0;
                                rg["Valor"] = 0;
                                rg["Margen_Sgrd"] = 0;
                                rg["LugarCgo"] = cboPtoOrigen.SelectedValue != null ? "CO" + cboPtoOrigen.SelectedValue.Trim() : "";
                                rg["Notas_Comercial"] = "";
                                rg["Notas_Cliente"] = "";
                                rg["Tamano"] = "";
                                rg["Tipocntr"] = "LTL";

                                DtTarifas.Rows.Add(rg);
                                GrdTarADC.DataSource = DtTarifas;
                                GrdTarADC.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                        }

                        break;

                    case "12":

                        if (cboTipoCargo.SelectedValue == "2")
                        {
                            if (cboProveedor.SelectedValue != null && cboProveedor.SelectedValue != "" && cboPtoOrigen.SelectedValue != null && cboPtoOrigen.SelectedValue != "" && cboPtoDestino.SelectedValue != null && cboPtoDestino.SelectedValue != "")
                            {
                                if (DtTarifas.Rows.Count == 0)
                                {
                                    DtTarifas = GetData("EXEC Sp_QueryTERRESTRE_CargarTarifa '', 1, ''");
                                    GrdTarFCL.Visible = false;
                                    GrdTarAIR.Visible = false;
                                    GrdTarLCL.Visible = false;
                                    GrdTarADU.Visible = false;
                                    GrdTarSEG.Visible = false;
                                    GrdTarEXW.Visible = false;
                                    GrdTarTRT.Visible = true;
                                    GrdTarZPC.Visible = false;
                                    GrdTarADC.Visible=false;    
                                }

                                if (cbotipoCntr.SelectedValue != "LTL")
                                {
                                    if (cboTipoContrato.SelectedValue != null && cboTipoContrato.SelectedValue != "" && cbotipoCntr.SelectedValue != "")
                                    {
                                        string tam = "", wticntr = "";
                                        wticntr = cbotipoCntr.SelectedValue;
                                        foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                        {
                                            if (rcbItem.Checked == true)
                                            {

                                                tam = rcbItem.Value.Trim();

                                                DataRow rg = DtTarifas.NewRow();
                                                rg["ORIGEN"] = cboPtoOrigen.Text;
                                                rg["DESTINO"] = cboPtoDestino.Text;
                                                rg["PROVEEDOR"] = cboProveedor.Text.Trim() + "-" + cboProveedor.SelectedValue.Trim();
                                                rg["NOMBRE"] = "TRANSPORTE TERRESTRE";
                                                rg["TAMANO"] = tam + wticntr;
                                                DtTarifas.Rows.Add(rg);
                                            }
                                        }
                                        GrdTarTRT.DataSource = DtTarifas;
                                        GrdTarTRT.DataBind();
                                        Session["DtTarifas"] = DtTarifas;
                                    }
                                    else
                                    {
                                        rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                    }
                                }
                                else
                                {
                                    DataRow rg = DtTarifas.NewRow();
                                    rg["ORIGEN"] = cboPtoOrigen.Text;
                                    rg["DESTINO"] = cboPtoDestino.Text;
                                    rg["PROVEEDOR"] = cboProveedor.Text.Trim() + "-" + cboProveedor.SelectedValue.Trim();
                                    rg["NOMBRE"] = "TRANSPORTE TERRESTRE";
                                    rg["TAMANO"] = "LTL";
                                    DtTarifas.Rows.Add(rg);

                                    GrdTarTRT.DataSource = DtTarifas;
                                    GrdTarTRT.DataBind();
                                    Session["DtTarifas"] = DtTarifas;
                                }
                            }
                            else
                            {
                                rdNotificacion.Show("El origen y el destino son obligatorios");
                            }

                        }
                        else
                        {
                            GrdTarFCL.Visible = false;
                            GrdTarAIR.Visible = false;
                            GrdTarLCL.Visible = false;
                            GrdTarADU.Visible = false;
                            GrdTarSEG.Visible = false;
                            GrdTarEXW.Visible = false;
                            GrdTarTRT.Visible = false;
                            GrdTarZPC.Visible = false;
                            GrdTarADC.Visible = true;

                            if (DtTarifas.Rows.Count == 0)
                            {
                                DtTarifas = GetData("EXEC Sp_QueryAdicionales_CargarTarifa 'URB','', '', '', " + cboTipoCargo.SelectedValue + ", '',''");
                            }

                            if (cbotipoCntr.SelectedValue != "LTL")
                            {
                                if (cboTipoContrato.SelectedValue != null && cboTipoContrato.SelectedValue != "" && cbotipoCntr.SelectedValue != "")
                                {
                                    string tam = "", wticntr = "";
                                    wticntr = cbotipoCntr.SelectedValue;
                                    foreach (RadComboBoxItem rcbItem in cboTamano.Items)
                                    {
                                        if (rcbItem.Checked == true)
                                        {

                                            tam = rcbItem.Value.Trim();

                                            DataRow rg = DtTarifas.NewRow();
                                            //rg["AGENTE"] = cboProveedor.Text;
                                            rg["Proveedor"] = cboProveedor.Text + "-" + cboProveedor.SelectedValue.Trim();
                                            rg["Cliente"] = "";
                                            rg["Nombre"] = "";
                                            rg["Cobro_por"] = "CNTR";
                                            rg["Moneda"] = "COP";
                                            rg["Minima"] = 0;
                                            rg["Mrg_Minima"] = 0;
                                            rg["Valor"] = 0;
                                            rg["Margen_Sgrd"] = 0;
                                            rg["LugarCgo"] = cboPtoOrigen.SelectedValue != null ? "CO" + cboPtoOrigen.SelectedValue.Trim() : "";
                                            rg["Notas_Comercial"] = "";
                                            rg["Notas_Cliente"] = "";
                                            rg["Tamano"] = tam;
                                            rg["Tipocntr"] = wticntr;

                                            DtTarifas.Rows.Add(rg);

                                        }
                                    }
                                    GrdTarADC.DataSource = DtTarifas;
                                    GrdTarADC.DataBind();
                                    Session["DtTarifas"] = DtTarifas;
                                }
                                else
                                {
                                    rdNotificacion.Show("El tipo de contrato, tamano y tipo del Contenedor son obligatorios");
                                }
                            }
                            else
                            {
                                DataRow rg = DtTarifas.NewRow();
                                //rg["AGENTE"] = cboProveedor.Text;
                                rg["Proveedor"] = cboProveedor.Text + "-" + cboProveedor.SelectedValue.Trim();
                                rg["Cliente"] = "";
                                rg["Nombre"] = "";
                                rg["Cobro_por"] = "";
                                rg["Moneda"] = "";
                                rg["Minima"] = 0;
                                rg["Mrg_Minima"] = 0;
                                rg["Valor"] = 0;
                                rg["Margen_Sgrd"] = 0;
                                rg["LugarCgo"] = cboPtoOrigen.SelectedValue != null ? "CO" + cboPtoOrigen.SelectedValue.Trim() : "";
                                rg["Notas_Comercial"] = "";
                                rg["Notas_Cliente"] = "";
                                rg["Tamano"] = "";
                                rg["Tipocntr"] = "LTL";

                                DtTarifas.Rows.Add(rg);
                                GrdTarADC.DataSource = DtTarifas;
                                GrdTarADC.DataBind();
                                Session["DtTarifas"] = DtTarifas;
                            }
                        }

                        break;

                }
            }
        }

        protected bool Prepara_Grabacion_Adicionales(string codgrp)
        {
            string impExp = cboInbound.SelectedValue;
            string Tcargo = cboTipoCargo.SelectedValue;

            string mensaje = "";
            string[] cadarr;
            string cadena = "";
            bool grabo = false, errores = false;
            string sqlSelectCommand = "", wmodal = "";
            string loscodigos = "", Comando = "", numeroct = "", wcodigo = "";
            DataTable dtConsec = new DataTable();

            DateTime lafecha = DateTime.Today.AddDays(-1);
            int consecutivo = 1;

            string Adufecha = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');

            sqlSelectCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + Adufecha + "' WHERE CODIGO_CT IN(";      // TARIFAS ADUANA
            Comando = "EXEC Sp_Devuelve_CodigoTarifa 'CAD'";

            dtConsec.Clear();
            dtConsec = GetData(Comando);
            numeroct = "CAD" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

            switch (cboTipoTarifa.SelectedValue)
            {
                case "1":
                    wmodal = "AE";
                    break;
                case "2":
                    wmodal = "ADU";
                    break;
                case "3":
                    wmodal = "AE";
                    break;
                case "6":
                    wmodal = "FCL";
                    break;
                case "7":
                    wmodal = "LCL";
                    break;
                case "8":
                    wmodal = "DTA";
                    break;
                case "10":
                    wmodal = "NAC";
                    break;
                case "11":
                    wmodal = "OTM";
                    break;
                case "12":
                    wmodal = "URB";
                    break;
            }
            DtTarifas = GetData("SELECT * FROM TARIFA_ADICIONALES WHERE 1=2");
            foreach (GridViewRow wrow in GrdTarADC.Rows)
            {
                CheckBox wchkSel = (CheckBox)wrow.FindControl("chkSel");
                DropDownList cfijo = (DropDownList)wrow.FindControl("cboCargoFO");
                if (wchkSel.Checked == true)
                {
                    
                    if (cfijo.SelectedValue == null && cfijo.SelectedValue == "")
                        errores = true;

                        TextBox destino = (TextBox)wrow.FindControl("txtLUGARCGO");
                    TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                    TextBox linea = (TextBox)wrow.FindControl("txtPROVEEDOR");
                    TextBox Wagente = (TextBox)wrow.FindControl("txtCLIENTE");
                    TextBox nombre = (TextBox)wrow.FindControl("txtNombre");
                    //TextBox modalidad = (TextBox)wrow.FindControl("txtMODALIDAD");
                    TextBox cobropor = (TextBox)wrow.FindControl("txtCOBRO");
                    TextBox moneda = (TextBox)wrow.FindControl("txtMoneda");
                    TextBox minima = (TextBox)wrow.FindControl("txtMinima");
                    TextBox mrgminima = (TextBox)wrow.FindControl("txtMrg_Minima");
                    TextBox venta = (TextBox)wrow.FindControl("txtVALOR");
                    TextBox mrgSugerido = (TextBox)wrow.FindControl("txtMARGEN_SUGERIDO");
                    TextBox notascrm = (TextBox)wrow.FindControl("txtNOTASCMR");
                    TextBox notaclt = (TextBox)wrow.FindControl("txtNOTASCLT");
                    TextBox tipocntr = (TextBox)wrow.FindControl("txtTIPOCNTR");
                    TextBox tamano = (TextBox)wrow.FindControl("txtTAMANO");

                    wcodigo = elcodigo.Text.Trim();
                    if (wcodigo != "")
                    {
                        if (loscodigos != "")
                            loscodigos = loscodigos + "," + "'" + wcodigo + "'";
                        else
                            loscodigos = "'" + wcodigo + "'";
                    }

                    //****************  Adiciona los registros marcados **********

                    DataRow rg = DtTarifas.NewRow();

                    rg["PTO_ORI"] = "";

                    if (destino.Text.Contains("-"))
                    {
                        cadarr = destino.Text.Split('-');
                        cadena = cadarr[2];
                    }
                    else
                        cadena = destino.Text.Trim();

                    rg["PTO_DES"] = cadena;

                    if (linea.Text.Contains("-"))
                    {
                        cadarr = linea.Text.Split('-');
                        cadena = cadarr[1];
                    }
                    else
                        cadena = linea.Text.Trim();

                    rg["LINEA"] = cadena;       // Proveedor

                    if (Wagente.Text.Contains("-"))
                    {
                        cadarr = Wagente.Text.Split('-');
                        cadena = cadarr[1];
                    }
                    else
                        cadena = Wagente.Text.Trim();

                    rg["AGENTE"] = cadena;       // Cliente

                    rg["NUMERO_CT"] = numeroct;
                    rg["CODIGOGP"] = codgrp;
                    rg["CODIGO"] = "205";
                    rg["OBSERVA"] = notascrm.Text.Trim().ToUpper();
                    rg["MINIMA"] = Convert.ToDecimal(minima.Text);
                    rg["MARGEN_MINIMA"] = Convert.ToDecimal(mrgminima.Text);
                    rg["COMENTARIO"] = notaclt.Text.Trim().ToUpper();
                    rg["VALOR"] = Convert.ToDecimal(venta.Text);
                    rg["NOMBRE"] = nombre.Text.Trim().ToUpper();
                    rg["MODALIDAD"] = wmodal;
                    rg["COMODITY"] = "";
                    rg["MONEDA"] = moneda.Text.Trim().ToUpper();
                    rg["F_VALIDA"] = rdFechaTermina.SelectedDate.Value;
                    rg["FECHA"] = rdFechaInicia.SelectedDate.Value;
                    rg["IB"] = impExp;
                    rg["COBRO_POR"] = cobropor.Text.Trim().ToUpper();
                    rg["MARGEN_SUGERIDO"] = Convert.ToDecimal(mrgSugerido.Text);
                    rg["NUM_ITEM"] = consecutivo;
                    rg["CODIGO_CT"] = numeroct + consecutivo.ToString().Trim();
                    rg["CARGO_FIJO"] = cfijo.SelectedValue;
                    rg["CNTR20"] = 0;
                    rg["CNTR40"] = 0;
                    rg["CNTR45"] = 0;
                    rg["LTL"] = 0;
                    rg["ZIPCODE"] = "";
                    rg["IVA"] = "";
                    rg["TIPOCNTR"] = tipocntr.Text.Trim().ToUpper();
                    rg["TAMANO"] = tamano.Text.Trim();

                    DtTarifas.Rows.Add(rg);

                    consecutivo++;
                    
                }
            }

            if (errores == false)
            {
                if (loscodigos != "")
                    sqlSelectCommand = sqlSelectCommand + loscodigos + ")";
                else
                    sqlSelectCommand = "";

                if (sqlSelectCommand == "" && DtTarifas.Rows.Count == 0)
                {
                    rdNotificacion.Show("NO HAY INFORMACION PARA GRABAR !!");
                    return false;
                }
                else
                {
                    grabo = GrabarInformacion(DtTarifas, "TARIFA_ADICIONALES", sqlSelectCommand);

                    if (grabo)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            else
            {
                rdNotificacion.Show("No ha definido SI ES CARGO FIJO / OPCIONAL en algunos items !!");
                return false;
            }

        }

        protected void GrdTarADC_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["DtTarifas"] != null)
                DtTarifas = (DataTable)Session["DtTarifas"];

            switch (e.CommandName)
            {

                case "Seleccionar":

                    int indice = Convert.ToInt32(e.CommandArgument);
                    GridViewRow wrow = GrdTarADC.Rows[indice];
                    TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                    string wcodigo = elcodigo.Text.Trim();
                    DataRow[] rgbusca = DtTarifas.Select("CODIGO_CT='" + wcodigo + "'", "");
                    if (rgbusca.Length > 0)
                    {
                        DataRow rg = DtTarifas.NewRow();
                        rg = rgbusca[0];
                        rg["CODIGO_CT"] = "";
                        DtTarifas.Rows.Add(rg.ItemArray);
                        rgbusca[0]["CODIGO_CT"] = wcodigo;
                    }

                    GrdTarADC.DataSource= DtTarifas;
                    GrdTarADC.DataBind();
                    Session["DtTarifas"] = DtTarifas;

                    break;
            }
        }


        protected void GrdTarADC_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Recorre los controles de celda
                foreach (Control control in e.Row.Cells[1].Controls) // Ajusta el índice si tu ButtonField está en otra columna
                {
                    ImageButton imgBtn = control as ImageButton;
                    if (imgBtn != null && imgBtn.CommandName == "Seleccionar")
                    {
                        imgBtn.ToolTip = "Duplicar";
                    }
                }
            }
        }

        protected void GrdTarFCL_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["DtTarifas"] != null)
                DtTarifas = (DataTable)Session["DtTarifas"];

            switch (e.CommandName)
            {

                case "Seleccionar":

                    int indice = Convert.ToInt32(e.CommandArgument);
                    GridViewRow wrow = GrdTarFCL.Rows[indice];
                    TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                    string wcodigo = elcodigo.Text.Trim();
                    DataRow[] rgbusca = DtTarifas.Select("CODIGO_CT='" + wcodigo + "'", "");
                    if (rgbusca.Length > 0)
                    {
                        DataRow rg = DtTarifas.NewRow();
                        rg = rgbusca[0];
                        rg["CODIGO_CT"] = "";
                        DtTarifas.Rows.Add(rg.ItemArray);
                        rgbusca[0]["CODIGO_CT"] = wcodigo;
                    }

                    GrdTarFCL.DataSource = DtTarifas;
                    GrdTarFCL.DataBind();
                    Session["DtTarifas"] = DtTarifas;

                    break;
            }
        }

        protected void GrdTarFCL_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Recorre los controles de celda
                foreach (Control control in e.Row.Cells[1].Controls) // Ajusta el índice si tu ButtonField está en otra columna
                {
                    ImageButton imgBtn = control as ImageButton;
                    if (imgBtn != null && imgBtn.CommandName == "Seleccionar")
                    {
                        imgBtn.ToolTip = "Duplicar";
                    }
                }
            }
        }

        protected void GrdTarAIR_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["DtTarifas"] != null)
                DtTarifas = (DataTable)Session["DtTarifas"];

            switch (e.CommandName)
            {

                case "Seleccionar":

                    int indice = Convert.ToInt32(e.CommandArgument);
                    GridViewRow wrow = GrdTarAIR.Rows[indice];
                    TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                    string wcodigo = elcodigo.Text.Trim();
                    DataRow[] rgbusca = DtTarifas.Select("CODIGO_CT='" + wcodigo + "'", "");
                    if (rgbusca.Length > 0)
                    {
                        DataRow rg = DtTarifas.NewRow();
                        rg = rgbusca[0];
                        rg["CODIGO_CT"] = "";
                        DtTarifas.Rows.Add(rg.ItemArray);
                        rgbusca[0]["CODIGO_CT"] = wcodigo;
                    }

                    GrdTarAIR.DataSource = DtTarifas;
                    GrdTarAIR.DataBind();
                    Session["DtTarifas"] = DtTarifas;

                    break;
            }
        }

        protected void GrdTarAIR_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Recorre los controles de celda
                foreach (Control control in e.Row.Cells[1].Controls) // Ajusta el índice si tu ButtonField está en otra columna
                {
                    ImageButton imgBtn = control as ImageButton;
                    if (imgBtn != null && imgBtn.CommandName == "Seleccionar")
                    {
                        imgBtn.ToolTip = "Duplicar";
                    }
                }
            }
        }

        protected void GrdTarLCL_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["DtTarifas"] != null)
                DtTarifas = (DataTable)Session["DtTarifas"];

            switch (e.CommandName)
            {

                case "Seleccionar":

                    int indice = Convert.ToInt32(e.CommandArgument);
                    GridViewRow wrow = GrdTarLCL.Rows[indice];
                    TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                    string wcodigo = elcodigo.Text.Trim();
                    DataRow[] rgbusca = DtTarifas.Select("CODIGO_CT='" + wcodigo + "'", "");
                    if (rgbusca.Length > 0)
                    {
                        DataRow rg = DtTarifas.NewRow();
                        rg = rgbusca[0];
                        rg["CODIGO_CT"] = "";
                        DtTarifas.Rows.Add(rg.ItemArray);
                        rgbusca[0]["CODIGO_CT"] = wcodigo;
                    }

                    GrdTarLCL.DataSource = DtTarifas;
                    GrdTarLCL.DataBind();
                    Session["DtTarifas"] = DtTarifas;

                    break;
            }
        }

        protected void GrdTarLCL_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Recorre los controles de celda
                foreach (Control control in e.Row.Cells[1].Controls) // Ajusta el índice si tu ButtonField está en otra columna
                {
                    ImageButton imgBtn = control as ImageButton;
                    if (imgBtn != null && imgBtn.CommandName == "Seleccionar")
                    {
                        imgBtn.ToolTip = "Duplicar";
                    }
                }
            }
        }

        protected void GrdTarADU_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["DtTarifas"] != null)
                DtTarifas = (DataTable)Session["DtTarifas"];

            switch (e.CommandName)
            {

                case "Seleccionar":

                    int indice = Convert.ToInt32(e.CommandArgument);
                    GridViewRow wrow = GrdTarADU.Rows[indice];
                    TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                    string wcodigo = elcodigo.Text.Trim();
                    DataRow[] rgbusca = DtTarifas.Select("CODIGO_CT='" + wcodigo + "'", "");
                    if (rgbusca.Length > 0)
                    {
                        DataRow rg = DtTarifas.NewRow();
                        rg = rgbusca[0];
                        rg["CODIGO_CT"] = "";
                        DtTarifas.Rows.Add(rg.ItemArray);
                        rgbusca[0]["CODIGO_CT"] = wcodigo;
                    }

                    GrdTarADU.DataSource = DtTarifas;
                    GrdTarADU.DataBind();
                    Session["DtTarifas"] = DtTarifas;

                    break;
            }
        }

        protected void GrdTarADU_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Recorre los controles de celda
                foreach (Control control in e.Row.Cells[1].Controls) // Ajusta el índice si tu ButtonField está en otra columna
                {
                    ImageButton imgBtn = control as ImageButton;
                    if (imgBtn != null && imgBtn.CommandName == "Seleccionar")
                    {
                        imgBtn.ToolTip = "Duplicar";
                    }
                }
            }
        }

        protected void GrdTarSEG_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["DtTarifas"] != null)
                DtTarifas = (DataTable)Session["DtTarifas"];

            switch (e.CommandName)
            {

                case "Seleccionar":

                    int indice = Convert.ToInt32(e.CommandArgument);
                    GridViewRow wrow = GrdTarSEG.Rows[indice];
                    TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                    string wcodigo = elcodigo.Text.Trim();
                    DataRow[] rgbusca = DtTarifas.Select("CODIGO_CT='" + wcodigo + "'", "");
                    if (rgbusca.Length > 0)
                    {
                        DataRow rg = DtTarifas.NewRow();
                        rg = rgbusca[0];
                        rg["CODIGO_CT"] = "";
                        DtTarifas.Rows.Add(rg.ItemArray);
                        rgbusca[0]["CODIGO_CT"] = wcodigo;
                    }

                    GrdTarSEG.DataSource = DtTarifas;
                    GrdTarSEG.DataBind();
                    Session["DtTarifas"] = DtTarifas;

                    break;
            }
        }

        protected void GrdTarSEG_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Recorre los controles de celda
                foreach (Control control in e.Row.Cells[1].Controls) // Ajusta el índice si tu ButtonField está en otra columna
                {
                    ImageButton imgBtn = control as ImageButton;
                    if (imgBtn != null && imgBtn.CommandName == "Seleccionar")
                    {
                        imgBtn.ToolTip = "Duplicar";
                    }
                }
            }
        }

        protected void GrdTarEXW_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["DtTarifas"] != null)
                DtTarifas = (DataTable)Session["DtTarifas"];

            switch (e.CommandName)
            {

                case "Seleccionar":

                    int indice = Convert.ToInt32(e.CommandArgument);
                    GridViewRow wrow = GrdTarEXW.Rows[indice];
                    TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                    string wcodigo = elcodigo.Text.Trim();
                    DataRow[] rgbusca = DtTarifas.Select("CODIGO_CT='" + wcodigo + "'", "");
                    if (rgbusca.Length > 0)
                    {
                        DataRow rg = DtTarifas.NewRow();
                        rg = rgbusca[0];
                        rg["CODIGO_CT"] = "";
                        DtTarifas.Rows.Add(rg.ItemArray);
                        rgbusca[0]["CODIGO_CT"] = wcodigo;
                    }

                    GrdTarEXW.DataSource = DtTarifas;
                    GrdTarEXW.DataBind();
                    Session["DtTarifas"] = DtTarifas;

                    break;
            }
        }

        protected void GrdTarEXW_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Recorre los controles de celda
                foreach (Control control in e.Row.Cells[1].Controls) // Ajusta el índice si tu ButtonField está en otra columna
                {
                    ImageButton imgBtn = control as ImageButton;
                    if (imgBtn != null && imgBtn.CommandName == "Seleccionar")
                    {
                        imgBtn.ToolTip = "Duplicar";
                    }
                }
            }
        }

        protected void GrdTarTRT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["DtTarifas"] != null)
                DtTarifas = (DataTable)Session["DtTarifas"];

            switch (e.CommandName)
            {

                case "Seleccionar":

                    int indice = Convert.ToInt32(e.CommandArgument);
                    GridViewRow wrow = GrdTarTRT.Rows[indice];
                    TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                    string wcodigo = elcodigo.Text.Trim();
                    DataRow[] rgbusca = DtTarifas.Select("CODIGO_CT='" + wcodigo + "'", "");
                    if (rgbusca.Length > 0)
                    {
                        DataRow rg = DtTarifas.NewRow();
                        rg = rgbusca[0];
                        rg["CODIGO_CT"] = "";
                        DtTarifas.Rows.Add(rg.ItemArray);
                        rgbusca[0]["CODIGO_CT"] = wcodigo;
                    }

                    GrdTarTRT.DataSource = DtTarifas;
                    GrdTarTRT.DataBind();
                    Session["DtTarifas"] = DtTarifas;

                    break;
            }
        }

        protected void GrdTarTRT_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Recorre los controles de celda
                foreach (Control control in e.Row.Cells[1].Controls) // Ajusta el índice si tu ButtonField está en otra columna
                {
                    ImageButton imgBtn = control as ImageButton;
                    if (imgBtn != null && imgBtn.CommandName == "Seleccionar")
                    {
                        imgBtn.ToolTip = "Duplicar";
                    }
                }
            }
        }

        protected void GrdTarZPC_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (Session["DtTarifas"] != null)
                DtTarifas = (DataTable)Session["DtTarifas"];

            switch (e.CommandName)
            {

                case "Seleccionar":

                    int indice = Convert.ToInt32(e.CommandArgument);
                    GridViewRow wrow = GrdTarZPC.Rows[indice];
                    TextBox elcodigo = (TextBox)wrow.FindControl("txtCODIGO_CT");
                    string wcodigo = elcodigo.Text.Trim();
                    DataRow[] rgbusca = DtTarifas.Select("CODIGO_CT='" + wcodigo + "'", "");
                    if (rgbusca.Length > 0)
                    {
                        DataRow rg = DtTarifas.NewRow();
                        rg = rgbusca[0];
                        rg["CODIGO_CT"] = "";
                        DtTarifas.Rows.Add(rg.ItemArray);
                        rgbusca[0]["CODIGO_CT"] = wcodigo;
                    }

                    GrdTarZPC.DataSource = DtTarifas;
                    GrdTarZPC.DataBind();
                    Session["DtTarifas"] = DtTarifas;

                    break;
            }
        }

        protected void GrdTarZPC_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Recorre los controles de celda
                foreach (Control control in e.Row.Cells[1].Controls) // Ajusta el índice si tu ButtonField está en otra columna
                {
                    ImageButton imgBtn = control as ImageButton;
                    if (imgBtn != null && imgBtn.CommandName == "Seleccionar")
                    {
                        imgBtn.ToolTip = "Duplicar";
                    }
                }
            }
        }

        protected void cboTipoCargo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DtTarifas.Clear();
            Session["DtTarifas"] = DtTarifas;
        }
    }
}
