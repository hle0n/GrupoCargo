using System;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using System.Collections;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModCXP
{
    
    public partial class frmRevisar_FactProveedores : System.Web.UI.Page
    {
        DataTable DtFiltro = new DataTable();
        DataTable DtDetalle = new DataTable();
        DataTable DtCaugtdet = new DataTable();
        GeneralDAO gendao = new GeneralDAO();
        string empresa = "";

        protected void Page_Load(object sender, EventArgs e)
        {

            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            CargarPropiedades();
            if (IsPostBack == false)
            {
                Session["DtFiltro"] = null;
                Session["DtDetalle"] = null;

                DtDetalle.Columns.Add("BASE", typeof(Decimal));
                DtDetalle.Columns.Add("CSERVICIO", typeof(string));
                DtDetalle.Columns.Add("COD_CUENTA", typeof(string));
                DtDetalle.Columns.Add("PORC_IVA", typeof(Decimal));
                DtDetalle.Columns.Add("VALOR_IVA", typeof(Decimal));
                DtDetalle.Columns.Add("VALOR_RTEIVA", typeof(Decimal));
                DtDetalle.Columns.Add("PORC_RETFTE", typeof(Decimal));
                DtDetalle.Columns.Add("VALOR_RTEFTE", typeof(Decimal));
                DtDetalle.Columns.Add("PORC_ICA", typeof(Decimal));
                DtDetalle.Columns.Add("VALOR_ICA", typeof(Decimal));
                DtDetalle.Columns.Add("VALORTOTAL", typeof(Decimal));
                DtDetalle.Columns.Add("VALORDSCTO", typeof(Decimal));
                DtDetalle.Columns.Add("VALOR_CREE", typeof(Decimal));
                DtDetalle.Columns.Add("CUENTA_NOM", typeof(string));
                DtDetalle.Columns.Add("VALOR_USD", typeof(Decimal));
                DtDetalle.Columns.Add("CIT", typeof(string));
                DtDetalle.Columns.Add("TERCERO", typeof(string));
                DtDetalle.Columns.Add("ACT_ECO", typeof(string));
                DtDetalle.Columns.Add("REGIMEN", typeof(string));
                DtDetalle.Columns.Add("DOCUMENTO", typeof(string));
                DtDetalle.Columns.Add("NUMERO_CPB", typeof(string));
                DtDetalle.Columns.Add("NUM_ITEM", typeof(Int32));
                DtDetalle.Columns.Add("LNA", typeof(string));

                Session["DtDetalle"] = DtDetalle ;

                Rdfechaproceso.SelectedDate = DateTime.Now.Date;

            }
            else
            {
                if (Session["DtDetalle"] != null)
                {
                    DtDetalle = (DataTable)Session["DtDetalle"];
                }
            }
        }

        private void CargarPropiedades()
        {


            UcGeneralControl.Cargarlista("LNA", "NOL", "LINEAMAR", cboLinea);
            UcGeneralControl.Cargarlista("SUCURSAL", "DESCRIP", "SUCURSAL", cboCiudad);
            UcGeneralControl.Cargarlista("SUCURSAL", "DESCRIP", "SUCURSAL", cbo_Ciudad);
            //string sqlSelectCommandC = "SELECT SUCURSAL as codigo, s.DESCRIP FROM SUCURSAL s ORDER BY s.DESCRIP";

            //SqlDataAdapter adapterC = new SqlDataAdapter(sqlSelectCommandC, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            //DataTable DTCiudad = new DataTable();
            //adapterC.Fill(DTCiudad);
            //cboCiudad.DataSource = DTCiudad;
            //cboCiudad.DataTextField = "DESCRIP";
            //cboCiudad.DataValueField = "codigo";
            //cboCiudad.DataBind();
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cbociudades_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox combo = (RadComboBox)sender;

            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 20 SUCURSAL,RTRIM(DESCRIP) AS NOMBRE FROM SUCURSAL where SUCURSAL like '" + e.Text + "%' OR DESCRIP like '" + e.Text + "%' ORDER BY DESCRIP ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            combo.ClearSelection();
            combo.Items.Clear();
            adapter.Fill(DtExterna);
            combo.DataSource = DtExterna;
            combo.DataTextField = "NOMBRE";
            combo.DataValueField = "SUCURSAL";
            combo.Font.Size = 8;
            combo.Font.Name = "Tahoma";

            combo.DataBind();
        }

        protected void FiltroRevisar_BatchEditCommand(object sender, GridBatchEditingEventArgs e)
        {

        }

 
        protected void RdDetalle_UpdateCommand(object sender, GridCommandEventArgs e)
        {

            if (Session["DtDetalle"] != null)
            {
                DtDetalle = (DataTable)Session["DtDetalle"];
            }

            if (Session["DtFiltro"] != null)
            {
                DtFiltro = (DataTable)Session["DtFiltro"];
            }

            GridEditableItem editItem = e.Item as GridEditableItem;
            Hashtable newValues = new Hashtable();
            Hashtable oldValues = new Hashtable();

            int selRowIndex = editItem.ItemIndex;

            RadTextBox Sdcto = (RadTextBox)RdDetalle.MasterTableView.Items[selRowIndex].FindControl("IDocumento");
            RadTextBox SNumero = (RadTextBox)RdDetalle.MasterTableView.Items[selRowIndex].FindControl("Inumero_cpb");

            string wdcto = Sdcto.Text.Trim();        // Columna de documento
            string wNumero = SNumero.Text.Trim();       // Columna de numero de comprobante


            DataRow[] wfl = DtFiltro.Select("DOCUMENTO='" + wdcto + "' AND NUMERO_CPB = '" + wNumero + "'");
            DataRow rgfiltro = wfl[0];

            e.Item.OwnerTableView.ExtractValuesFromItem(newValues, editItem);
            e.Item.OwnerTableView.ExtractValuesFromItem(oldValues, editItem);

            var ctrE = e.Item.FindControl("ECServicio");

            decimal SubTot = 0;
            SubTot = Convert.ToDecimal(DtDetalle.Compute("(SUM(BASE) + SUM(VALOR_IVA)) - (SUM(VALOR_RTEFTE) + SUM(VALOR_CREE) + SUM(VALOR_RTEIVA) + SUM(VALOR_ICA))", ""));
            rnSubtotalDet.Value = Convert.ToDouble(SubTot) ;
            if(Convert.ToDecimal(rnAbono.Value) > 0)
            {
                rnDiferencia.Value = rnSubtotalDet.Value - rnAbono.Value ;
            }
            else
            {
                rnDiferencia.Value = rnTotObligacion.Value - rnSubtotalDet.Value;
            }
                
            decimal wtasa =  Convert.ToDecimal(wfl[0]["TASA"]);
            if (wtasa > 0 && Convert.ToDouble(rnSubtotalDet.Value) != 0)
            {
                rnDolares.Value = Math.Round(Convert.ToDouble(rnSubtotalDet.Value) / Convert.ToDouble(wtasa),2);
            }

         }

        protected void RdDetalle_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (Session["DtDetalle"] != null)
            {
                DtDetalle = (DataTable)Session["DtDetalle"];
                if (DtDetalle.Rows.Count > 0)
                {
                    RdDetalle.DataSource = DtDetalle;
                }
            }

        }

        protected void cboLinea_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT LNA,NOL,RTRIM(LNA) + ' - ' + RTRIM(NOL) AS NOMBRE FROM LINEAMAR WHERE LNA LIKE '%" + e.Text + "%' OR NOL LIKE '%" + e.Text + "%' ORDER BY NOL";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTLinea = new DataTable();
            cboLinea.ClearSelection();
            cboLinea.Items.Clear();
            adapter.Fill(DTLinea);
            cboLinea.DataSource = DTLinea;
            cboLinea.DataTextField = "NOMBRE";
            cboLinea.DataValueField = "LNA";
            cboLinea.DataBind();
        }

        protected void Sel_CheckedChanged(object sender, EventArgs e)
        {
            cbo_Ciudad.ClearSelection();
            cbo_Ciudad.Text = "";
            cbo_Ciudad.SelectedValue = "";
            cbo_Ciudad.SelectedIndex = -1;
            cbo_Ciudad.DataBind();

            if (Session["DtFiltro"] != null)
            {
                DtFiltro = (DataTable)Session["DtFiltro"];
            }
            rnSubtotalDet.Value = 0;
            rnDiferencia.Value = 0;
            rnTotObligacion.Value = 0;

            int selRowIndex = ((GridDataItem)(((RadCheckBox)sender).Parent.Parent)).RowIndex;
            selRowIndex = selRowIndex - 2;
            RadCheckBox CheckBox1 = (RadCheckBox)FiltroRevisar.MasterTableView.Items[selRowIndex].FindControl("Sel");

            if (CheckBox1.Checked == true)
            {
                DtDetalle.Clear();
                RdDetalle.DataSource = null;
                RdDetalle.DataBind();

                //FiltroRevisar.MasterTableView.Items[selRowIndex].BackColor = System.Drawing.Color.NavajoWhite;

                DataTable DtCuentas = new DataTable();
                DataTable PlanCuentas = new DataTable();
                DataTable TabCIIU = new DataTable();
                DataTable TRetICA = new DataTable();

                
                DataRow[] RgPerfilCta;
                DataRow[] Rgica;
                //string wdcto = rgfiltro["DOCUMENTO"].ToString().Trim();        // Columna de documento
                //string wNumero = rgfiltro["NUMERO_CPB"].ToString().Trim();       // Columna de numero de comprobante

                RadTextBox Sdcto = (RadTextBox)FiltroRevisar.MasterTableView.Items[selRowIndex].FindControl("Documento");
                RadTextBox SNumero = (RadTextBox)FiltroRevisar.MasterTableView.Items[selRowIndex].FindControl("Numerocpb");

                string wdcto = Sdcto.Text.Trim();        // Columna de documento
                string wNumero = SNumero.Text.Trim();       // Columna de numero de comprobante

                
                DataRow[] wfl = DtFiltro.Select("DOCUMENTO='" + wdcto + "' AND NUMERO_CPB = '" + wNumero + "'");
                DataRow rgfiltro = wfl[0];

                Decimal WVdescuento = 0;
                Decimal WVAbono = 0;
                Decimal WValorCgdetCOP = 0;
                Decimal WValorCgdetUSD = 0;
                Decimal WVCueTasiR = 0;
                Decimal WPorcb = 0;
                Decimal WVrBase = 0;
                Decimal WPorcICA = 0;

                string Wcit = "";
                string WCod_ciiu = "";
                string WRegimen = "";
                string WTipoCtrby = "";
                string WTercero = "";
                string WTercero2 = "";
                string WReteFte = "";
                string WCodCuenta = "";
                string WRetNat = "";
                string WRetCree = "";
                string WIva = "";
                string WCuentaIVA = "";
                string WCen_Cost = "";
                string WActEco = "";

                if (Convert.ToDecimal(rgfiltro["DCTO"]) > 0 )      // Columna de valor descuento
                {
                    WVdescuento = Convert.ToDecimal(Convert.ToDecimal(rgfiltro["DCTO"]));
                }

                if (Convert.ToDecimal(rgfiltro["TOT_DEBITO"]) > 0)      // Columna de valor Abonos
                {
                    WVAbono = Convert.ToDecimal(rgfiltro["TOT_DEBITO"]);
                }

                if (rgfiltro["ACT_ECO"] != null)      // Columna de valor Abonos
                {
                     WActEco = rgfiltro["ACT_ECO"].ToString();
                }

                string sqlSelectCommand = "exec Sp_Revisar_DetalleFactProv '" + wdcto + "','" + wNumero + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                adapter.Fill(DtCaugtdet);

                if (DtCaugtdet.Rows.Count > 0)
                {

                    sqlSelectCommand = "SELECT * FROM CUENTAS WHERE CUE_TERMIN = 'S' ORDER BY COD_CUENTA ";
                    adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.Fill(PlanCuentas);
                    int cont = 1;
                    foreach (DataRow rw in DtCaugtdet.Rows)
                    {
                        DataRow rgd = DtDetalle.NewRow();

                        string wcad = rw["CIT"].ToString().Trim();

                        if (wcad == "730" || wcad == "731" || wcad == "732" || wcad == "734" || wcad == "728" || wcad == "735" || wcad == "711" || wcad == "765" || wcad == "737" || wcad == "742" || wcad == "740" || wcad == "755")
                        {
                            WValorCgdetCOP = Convert.ToDecimal(rw["VALOR"]) ;
                            WVrBase = Convert.ToDecimal(rw["VR_BASE"]) ;
                        }
                        else
                        {
                            WValorCgdetCOP = Convert.ToDecimal(rw["VALOR"]);
                        }

                            // Valor en pesos del detalle de causacion
                        WValorCgdetUSD = Convert.ToDecimal(rw["VALOR_USD"]);       // Valor en dolares del detalle de causacion
                        Wcit = Convert.ToString(rw["CIT"]).Trim();                     // Valor del codigo de item CIT del detalle de causacion
                        WTercero2 = Convert.ToString(rw["TERCERO2"]).Trim();
                        WTercero = rgfiltro["TERCERO"].ToString().Trim();           // Columna de codigo del tercero
                        WReteFte = Convert.ToString(rw["RTE_FTE"]).Trim();
                        WRetNat = Convert.ToString(rw["RET_NAT"]).Trim();
                        WVrBase = Convert.ToDecimal(rw["VR_BASE"]);
                        WPorcb = Convert.ToDecimal(rw["PORC_B"]);
                        WRetCree = Convert.ToString(rw["RET_CRE"]).Trim();
                        WIva = Convert.ToString(rw["IVA"]).Trim();
                        WCuentaIVA = Convert.ToString(rw["CUENTA_I"]).Trim();
                        WCen_Cost = Convert.ToString(rw["CEN_COST"]).Trim();        // Ciudad de Servicio
                        WPorcICA = Convert.ToDecimal(rw["PORCENTA"]);       // Valor del PORCENTAJE % DE ICA

                        rgd["DOCUMENTO"] = rw["DOCUMENTO"].ToString();
                        rgd["NUMERO_CPB"] = rw["NUMERO_CPB"].ToString();
                        rgd["COD_CUENTA"] = rw["COD_CUENTA"].ToString();
                        rgd["LNA"] = rw["LNA"].ToString();
                        rgd["CIT"] = rw["CIT"].ToString();
                        rgd["NUM_ITEM"] = cont;
                        //  Inicializr los valores numericos
                        rgd["VALOR_USD"] = 0;
                        rgd["VALORDSCTO"] = 0;
                        rgd["VALOR_IVA"] = 0;
                        rgd["VALOR_RTEFTE"] = 0;
                        rgd["VALOR_ICA"] = 0;
                        rgd["VALORTOTAL"] = 0;
                        rgd["VALOR_RTEIVA"] = 0;

                        //if (WCen_Cost == null || WCen_Cost.Trim() == "")
                        //{
                        //    rgd["CSERVICIO"] = "";
                        //    WCen_Cost = "";
                        //}
                        //else
                        //    rgd["CSERVICIO"] = WCen_Cost.Trim();

                        rgd["CSERVICIO"] = "";
                        WCen_Cost = "";

                        rgd["TERCERO"] = WTercero;
                        rgd["ACT_ECO"] = WActEco;

                        //  Fin inicializar

                        rgd["BASE"] = WValorCgdetCOP;
                        rgd["VALOR_USD"] = WValorCgdetUSD;

                        rgd["PORC_ICA"] = Convert.ToDecimal(rw["PORCENTA"]);

                        if ((WTercero2 != "" && WTercero2 != null) && (Wcit != "730" && Wcit != "671"))
                        {
                            WCod_ciiu = Convert.ToString(rw["COD_CIIU"]).Trim();
                            WRegimen = Convert.ToString(rw["REGIMEN"]).Trim();
                            WTipoCtrby = Convert.ToString(rw["TIPOCONTRBY"]).Trim();
                        }
                        else
                        {
                            
                            WCod_ciiu = rgfiltro["COD_CIIU"].ToString().Trim();           // COD CIIU del tercero de la cabecera
                            WRegimen = rgfiltro["REGIMEN"].ToString().Trim();            // Regimen del tercero de la cabecera
                            WTipoCtrby = rgfiltro["TIPOCONTRBY"].ToString().Trim();          // Tipo de contribuyente del tercero de la cabecera
                        }

                        DataSet DS = new DataSet();
                        DS = gendao.ConsultQuery("SELECT CUE_DESCRI FROM CUENTAS A WHERE EXISTS(SELECT * FROM MOVD" + Rdfechaproceso.SelectedDate.Value.Year.ToString() + " B WHERE B.DOCUMENTO = '" + wdcto + "' AND B.NUMERO_CPB = '" + wNumero + "' and B.cit = '" + rw["CIT"].ToString().Trim() + "' AND B.LNA='" + rw["LNA"].ToString().Trim() + "' AND (B.COD_CUENTA LIKE '5%' or B.COD_CUENTA LIKE '1330%' or B.COD_CUENTA LIKE '136%') AND A.COD_CUENTA = B.COD_CUENTA)", empresa);
                        if(DS.Tables[0].Rows.Count>0)
                        {
                            rgd["CUENTA_NOM"] = DS.Tables[0].Rows[0]["CUE_DESCRI"].ToString().Trim();
                        }
                        else
                        {
                            rgd["CUENTA_NOM"] = "";

                        }
                       
                        if (WVdescuento > 0)
                        {
                            if (cont == 1)
                            {
                                rgd["VALORDSCTO"] = Convert.ToDecimal(Math.Round(WValorCgdetCOP * (WVdescuento / 100), 0)) + WVAbono;
                            }
                            else
                            {
                                rgd["VALORDSCTO"] = Convert.ToDecimal(Math.Round(WValorCgdetCOP * (WVdescuento / 100), 0)) ;
                            }
                        }
                        else
                        {
                            if (cont == 1)
                            {
                                rgd["VALORDSCTO"] = WVAbono;
                            }
                        }

                        if (WReteFte == "S")
                        {
                            if (WTipoCtrby.Trim().ToUpper() == "AUTO RETEN.")
                            {
                                rgd["VALOR_RTEFTE"] = 0;
                            }
                            else
                            {
                                if (WRegimen == "SIMPLIFICADO")
                                {
                                    WCodCuenta = Convert.ToString(rw["CUENTA_R_S"]).Trim();
                                    RgPerfilCta = PlanCuentas.Select("COD_CUENTA = '" + WCodCuenta.Trim() + "'", "");
                                    if (RgPerfilCta.Length > 0)
                                        WVCueTasiR = Convert.ToDecimal(RgPerfilCta[0]["CUE_TASI_R"]);
                                    else
                                        WVCueTasiR = 0;

                                    if (WCodCuenta == "236701")
                                    {
                                        rgd["VALOR_RTEFTE"] = Math.Round(WValorCgdetCOP * (WVCueTasiR / 100) * (15 / 100), 0);
                                        rgd["PORC_RETFTE"] = WVCueTasiR;
                                    }
                                }
                                else
                                {
                                    WCodCuenta = Convert.ToString(rw["CUENTA_R"]).Trim();
                                    RgPerfilCta = PlanCuentas.Select("COD_CUENTA = '" + WCodCuenta.Trim() + "'", "");
                                    if (RgPerfilCta.Length > 0)
                                        WVCueTasiR = Convert.ToDecimal(RgPerfilCta[0]["CUE_TASI_R"]);
                                    else
                                        WVCueTasiR = 0;

                                    rgd["VALOR_RTEFTE"] = Math.Round(WValorCgdetCOP * (WVCueTasiR / 100), 0);
                                    rgd["PORC_RETFTE"] = WVCueTasiR;
                                }

                            }
                        }

                        if (WRetNat == "S")
                        {
                            rgd["PORC_RETFTE"] = WPorcb;
                            rgd["VALOR_RTEFTE"] = Math.Round(WVrBase * (WPorcb / 100), 0);
                        }

                        if (WTipoCtrby.Trim().ToUpper() == "AUTO RETEN." || WRetCree != "S")
                            rgd["VALOR_CREE"] = 0;
                        else
                        {
                            //RgCiiu = TabCIIU.Select("CODIGO = '" + WCod_ciiu.Trim() + "'", "");       // Estos pasos estan deshabilitados en FAMCS
                            //if (RgCiiu.Length > 0)
                            //{
                            //    WCodCuenta = Convert.ToString(RgCiiu[0]["CUENTA"]);
                            //    RgPerfilCta = PlanCuentas.Select("COD_CUENTA = '" + WCodCuenta.Trim() + "'", "");
                            //    WVCueTasiR = Convert.ToDecimal(RgPerfilCta[0]["CUE_TASI_R"]);
                            //    rgd["VALOR_CREE"] = Math.Round(WValorCgdetCOP * (WVCueTasiR / 100), 0);
                            //}
                            rgd["VALOR_CREE"] = 0;
                        }

                        if ((WRegimen.Trim().ToUpper() != "NO RESPONSABLE" && WRegimen.Trim().ToUpper() != "SIMPLIFICADO") && WIva == "S")
                        {
                            RgPerfilCta = PlanCuentas.Select("COD_CUENTA = '" + WCuentaIVA.Trim() + "'", "");
                            WVCueTasiR = Convert.ToDecimal(RgPerfilCta[0]["CUE_TASI_R"]);
                            rgd["VALOR_IVA"] = Math.Round(WValorCgdetCOP * (WVCueTasiR / 100), 0);
                            rgd["PORC_IVA"] = WVCueTasiR;
                        }

                        if (WRegimen == "SIMPLIFICADO")
                        {
                            if (Convert.ToDecimal(rgd["VALOR_IVA"]) > 0)
                                rgd["VALOR_RTEIVA"] = Math.Round(Convert.ToDecimal(rgd["VALOR_IVA"]) * (50 / 100), 0);
                            else
                                rgd["VALOR_RTEIVA"] = 0;
                        }

                        //////        CALCULA LA RETENCION DE ICA  ////

                        //if ((WRegimen == "SIMPLIFICADO" || WRegimen == "COMUN") && WPorcICA != 0)
                        //{
                        //    Rgica = TRetICA.Select("CIUDAD = '" + WCen_Cost.Trim() + "' AND ACT_ECO = '" + WActEco.Trim() + "'", "");
                        //    if (Rgica.Length > 0)
                        //    {
                        //        WPorcICA = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                        //        rgd["VALOR_ICA"] = Math.Round(WValorCgdetCOP * (WPorcICA / 100), 0);
                        //        rgd["PORC_ICA"] = WPorcICA;
                        //    }
                        //    else
                        //    {
                        //        rgd["VALOR_ICA"] = 0;
                        //        rgd["PORC_ICA"] = 0;
                        //    }
                        //}
                        //else
                        //{
                        //    rgd["VALOR_ICA"] = 0;
                        //    rgd["PORC_ICA"] = 0;
                        //}

                        rgd["VALOR_ICA"] = 0;
                        rgd["PORC_ICA"] = Convert.ToDecimal(rw["PORCENTA"]); 

                        ////////////   FIN CALCULA RETE ICA

                        rgd["CIT"] = Wcit;
                        rgd["REGIMEN"] = WRegimen;
                        rgd["VALORTOTAL"] = WValorCgdetCOP + Convert.ToDecimal(rgd["VALOR_IVA"]) - (Convert.ToDecimal(rgd["VALOR_RTEFTE"]) + Convert.ToDecimal(rgd["VALOR_CREE"]) + Convert.ToDecimal(rgd["VALOR_RTEIVA"]));

                        cont++;

                        DtDetalle.Rows.Add(rgd);

                    }       // fin Foreach

                    
                    if (wfl.Length > 0)
                    {
                        decimal TotObl = Convert.ToDecimal(wfl[0]["TOT_CREDIT"]);
                        rnTotObligacion.Value = Convert.ToDouble(TotObl);
                        rnAbono.Value = Convert.ToDouble(wfl[0]["TOT_DEBITO"]) ;
                    }

                    Session["DtDetalle"] = DtDetalle;

                    RdDetalle.DataSource = DtDetalle;
                    RdDetalle.DataBind();
                    
                    //if (RdDetalle.MasterTableView.Items.Count > 20)
                    //{
                    //    RdDetalle.Height = Unit.Pixel(400);
                    //}
                    //else
                    //{
                    //    RdDetalle.Height = Unit.Percentage(100);
                    //}

                }
            }


        }

        protected void cbociudades_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //////        CALCULA LA RETENCION DE ICA  ////

            if (Session["DtFiltro"] != null)
            {
                DtFiltro = (DataTable)Session["DtFiltro"];
            }

            if (Session["DtDetalle"] != null)
            {
                DtDetalle = (DataTable)Session["DtDetalle"];
            }

            RadComboBox combo = (RadComboBox)sender;

            DataTable TRetICA = new DataTable();
            string sqlSelectCommand = "SELECT * FROM RET_ICA ORDER BY CIUDAD ";
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.Fill(TRetICA);

            int selRowIndex = ((GridDataItem)(((RadComboBox)sender).Parent.Parent)).RowIndex;
            selRowIndex = selRowIndex - 2;
            RadTextBox Wdoc= new RadTextBox();
            RadTextBox Wnum = new RadTextBox();
            RadNumericTextBox wit = new RadNumericTextBox();

            
            string Sdcto ="";
            string SNumero = "";
            int fila = 0;

            if (RdDetalle.MasterTableView.GetColumn("DOCUMENTO") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("DOCUMENTO") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                {
                    Wdoc = (RadTextBox)c;
                    Sdcto = Wdoc.Text.Trim();
                }
            }

            if (RdDetalle.MasterTableView.GetColumn("NUMERO_CPB") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("NUMERO_CPB") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
                {
                    Wnum = (RadTextBox)c;
                    SNumero = Wnum.Text;
                }
            }

            if (RdDetalle.MasterTableView.GetColumn("NUM_ITEM") != null)
            {
                var c = (RdDetalle.MasterTableView.GetColumn("NUM_ITEM") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                {
                    wit = (RadNumericTextBox)c;
                    fila = Convert.ToInt32(wit.Value);
                }
            }

            DataRow[] SDet = DtDetalle.Select("DOCUMENTO='" + Sdcto + "' AND NUMERO_CPB='" + SNumero + "' AND NUM_ITEM=" + fila.ToString() , "");
            DataRow rgDet = SDet[0];

            DataRow [] rgfil = DtFiltro.Select("DOCUMENTO='"+ Sdcto + "' AND NUMERO_CPB='" + SNumero + "'","");
            if (rgfil.Length > 0)
            {
                RadNumericTextBox RcICA = new RadNumericTextBox();
                RadNumericTextBox RcPorcICA = new RadNumericTextBox();
                RadNumericTextBox RcBase = new RadNumericTextBox();

                decimal WPorcICA = 0;
                decimal VrBase = 0;

                if (RdDetalle.MasterTableView.GetColumn("PORC_ICA") != null)
                {
                    var c = (RdDetalle.MasterTableView.GetColumn("PORC_ICA") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                    {
                        RcPorcICA = (RadNumericTextBox)c;
                    }
                }

                if (RdDetalle.MasterTableView.GetColumn("VALOR_ICA") != null)
                {
                    var c = (RdDetalle.MasterTableView.GetColumn("VALOR_ICA") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                    {
                        RcICA = (RadNumericTextBox)c;
                    }
                }

                if (RdDetalle.MasterTableView.GetColumn("BASE") != null)
                {
                    var c = (RdDetalle.MasterTableView.GetColumn("BASE") as GridTemplateColumn).CurrentColumnEditor.ContainerControl.Controls[1];

                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
                    {
                        RcBase = (RadNumericTextBox)c;
                    }
                }

                // -------------------------- validacion ------------------------

                //if (rgfil[0]["REGIMEN"].ToString().Trim() == "SIMPLIFICADO" || rgfil[0]["REGIMEN"].ToString().Trim() == "COMUN")
                //{
                    DataRow[] Rgica = TRetICA.Select("CIUDAD = '" + combo.SelectedValue.Trim() + "' AND ACT_ECO = '" + rgfil[0]["ACT_ECO"].ToString().Trim() + "'", "");
                if (Rgica.Length > 0)
                {
                    decimal wpica = 0;
                    string wcit = "";

                    if (rgDet["CIT"] != null)
                    {
                        wcit = rgDet["CIT"].ToString().Trim();
                    }

                    if (rgDet["PORC_ICA"] != null)
                    {
                        wpica = Convert.ToDecimal(rgDet["PORC_ICA"]);
                    }

                    string ciud = combo.SelectedValue.Trim();

                    if ((ciud.Contains("CTG") || ciud.Contains("BOG") || ciud.Contains("BUN")) && wpica > 0)
                    {
                        if (wcit == "611")
                        {
                            WPorcICA = 0;
                        }
                        else
                        {
                            WPorcICA = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                            VrBase = Convert.ToDecimal(RcBase.Value);
                            RcICA.Value = Convert.ToDouble(Math.Round(VrBase * (WPorcICA / 1000), 0));
                            RcPorcICA.Value = Convert.ToDouble(WPorcICA);
                            rgDet["PORC_ICA"] = RcPorcICA.Value;
                            rgDet["VALOR_ICA"] = RcICA.Value;
                        }
                    }

                    if ((ciud.Contains("BRQ") || ciud.Contains("SMA")) && !rgfil[0]["REGIMEN"].ToString().Trim().Contains("GRAN") && Convert.ToInt32(rgfil[0]["TIPO_ENT"]) < 2 && wpica > 0 )
                    {
                        if (wcit == "611")
                        {
                            WPorcICA = 0;
                        }
                        else
                        {
                            WPorcICA = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                            VrBase = Convert.ToDecimal(RcBase.Value);
                            RcICA.Value = Convert.ToDouble(Math.Round(VrBase * (WPorcICA / 1000), 0));
                            RcPorcICA.Value = Convert.ToDouble(WPorcICA);
                            rgDet["PORC_ICA"] = RcPorcICA.Value;
                            rgDet["VALOR_ICA"] = RcICA.Value;
                        }
                    }

                    if ((ciud.Contains("MED") || ciud.Contains("SMA")) && rgfil[0]["REGIMEN"].ToString().Trim() == "SIMPLIFICADO" && wpica > 0)
                    {
                        if (wcit == "611")
                        {
                            WPorcICA = 0;
                        }
                        else
                        {
                            WPorcICA = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                            VrBase = Convert.ToDecimal(RcBase.Value);
                            RcICA.Value = Convert.ToDouble(Math.Round(VrBase * (WPorcICA / 1000), 0));
                            RcPorcICA.Value = Convert.ToDouble(WPorcICA);
                            rgDet["PORC_ICA"] = RcPorcICA.Value;
                            rgDet["VALOR_ICA"] = RcICA.Value;
                        }
                    }

                    if (ciud.Contains("CAL") && !rgfil[0]["REGIMEN"].ToString().Trim().Contains("GRAN") && wpica > 0)
                    {
                        if (wcit == "611")
                        {
                            WPorcICA = 0;
                        }
                        else
                        {
                            WPorcICA = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                            VrBase = Convert.ToDecimal(RcBase.Value);
                            RcICA.Value = Convert.ToDouble(Math.Round(VrBase * (WPorcICA / 1000), 0));
                            RcPorcICA.Value = Convert.ToDouble(WPorcICA);
                            rgDet["PORC_ICA"] = RcPorcICA.Value;
                            rgDet["VALOR_ICA"] = RcICA.Value;
                        }
                    }

                }

                rgDet["CSERVICIO"] = combo.SelectedValue.Trim();
                Session["DtDetalle"] = DtDetalle;
                //}


                // ----------------------- FIN VALIDACION --------------------------------------

            }
            ////////////   FIN CALCULA RETE ICA
        }

        protected void btnGrabar_Click(object sender, EventArgs e)
        {
            if (Session["DtFiltro"] != null)
            {
                DtFiltro = (DataTable)Session["DtFiltro"];
            }

            if (Session["DtDetalle"] != null)
            {
                DtDetalle = (DataTable)Session["DtDetalle"];
            }

            if (DtDetalle.Rows.Count > 0)
            {
                rnDiferencia.Value = rnTotObligacion.Value - rnAbono.Value - rnSubtotalDet.Value;
                if (rnDiferencia.Value == 0)
                {
                    bool continua = true;

                    foreach(DataRow jj in DtDetalle.Rows)
                    {
                        if(jj["CSERVICIO"].ToString() == "" || jj["CSERVICIO"].ToString()== null)
                        {
                            continua = false;
                        }
                    }

                    if (continua == true)
                    {
                        DataRow rgDet = DtDetalle.Rows[0];
                        DataRow[] rgfil = DtFiltro.Select("DOCUMENTO='" + rgDet["DOCUMENTO"].ToString() + "' AND NUMERO_CPB='" + rgDet["NUMERO_CPB"].ToString() + "'", "");
                        if (rgfil.Length > 0)
                        {
                            // ********************
                            foreach (Telerik.Web.UI.GridDataItem wit in FiltroRevisar.MasterTableView.Items)
                            {
                                //string val1 = wit.Cells[1].Text.ToString();

                                RadTextBox Sdcto = (RadTextBox)wit.FindControl("Documento");
                                RadTextBox SNumero = (RadTextBox)wit.FindControl("Numerocpb");

                                string wdcto = Sdcto.Text.Trim();        // Columna de documento
                                string wNumero = SNumero.Text.Trim();       // Columna de numero de comprobante

                                if (wdcto == rgDet["DOCUMENTO"].ToString() && wNumero== rgDet["NUMERO_CPB"].ToString().Trim())
                                {
                                    wit.BackColor = System.Drawing.Color.NavajoWhite;
                                    break;
                                }
                            }
                            // ********************
                            string sqlSelectCommand = "UPDATE HOJACXP SET APROBADO = 1,REVISADO=1 WHERE DOCUMENTO = '" + rgfil[0]["DOCUMENTO"].ToString() + "' AND NUMERO_OBL = '" + rgfil[0]["NUMERO_OBL"].ToString().Trim() + "' AND TERCERO = '" + rgfil[0]["TERCERO"].ToString().Trim() + "'";
                            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
                            {
                                SqlCommand Sqlcommand = new SqlCommand(sqlSelectCommand, connection);

                                Sqlcommand.Connection.Open();
                                Sqlcommand.ExecuteNonQuery();
                                Sqlcommand.Connection.Close();
                            }
                            string mensaje = "Los datos fueron grabados correctamente !!! ";
                            RadNotificationMensajesgrd.Show(mensaje);

                            
                        }
                    }
                    else
                    {
                        string mensaje = "No se ha seleccionado la ciudad para todos los items ";
                        RadNotificationMensajesgrd.Show(mensaje);
                    }
                }
            }
        }

        protected void FiltroRevisar_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (Session["DtFiltro"] != null)
            {
                DtFiltro = (DataTable)Session["DtFiltro"];
                FiltroRevisar.DataSource = DtFiltro;
            }

        }

        protected void btnConsulta_Click(object sender, EventArgs e)
        {
            DtFiltro.Clear();
            FiltroRevisar.DataSource = null;

            DtDetalle.Clear();
            RdDetalle.DataSource = null;
            Session["DtFiltro"] = null;
            Session["DtDetalle"] = null;

            string wLinea = "";
            string wCiudad = "";
            if (cboLinea.SelectedValue != null && cboLinea.SelectedValue != "")
            {
                wLinea = cboLinea.SelectedValue;
            }
            if (cboCiudad.SelectedValue != null && cboCiudad.SelectedValue != "")
            {
                wCiudad = cboCiudad.SelectedValue;
            }
            
            Boolean wDpago = Convert.ToBoolean(ChkDoblepago.Checked);
            int WDoblep = 0;

            if (wDpago == true)
                WDoblep = 1;
            else
                WDoblep = 0;

            string sqlSelectCommand = "exec Sp_Revisar_FactProveedor '" + wLinea + "','" + wCiudad + "'," + WDoblep.ToString().Trim();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            adapter.Fill(DtFiltro);
            FiltroRevisar.DataSource = DtFiltro;
            FiltroRevisar.DataBind();
            RdDetalle.DataBind();
            Session["DtFiltro"] = DtFiltro;
            Session["DtDetalle"] = DtDetalle;
        }

        protected void cbo_Ciudad_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cbo_Ciudad.SelectedValue != null && cbo_Ciudad.SelectedValue != "")
            {
                if (Session["DtFiltro"] != null)
                {
                    DtFiltro = (DataTable)Session["DtFiltro"];
                }

                if (Session["DtDetalle"] != null)
                {
                    DtDetalle = (DataTable)Session["DtDetalle"];
                }

                if (DtDetalle.Rows.Count > 0)
                {
                    decimal WPorcICA = 0;
                    decimal VrBase = 0;

                    DataRow wr = DtDetalle.Rows[0];
                    DataTable TRetICA = new DataTable();
                    string sqlSelectCommand = "SELECT * FROM RET_ICA ORDER BY CIUDAD ";
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.Fill(TRetICA);

                    DataRow[] rgfil = DtFiltro.Select("DOCUMENTO='" + wr["DOCUMENTO"].ToString() + "' AND NUMERO_CPB='" + wr["NUMERO_CPB"].ToString() + "'", "");
                    if (rgfil.Length > 0)
                    {
                        DataRow[] Rgica = TRetICA.Select("CIUDAD = '" + cbo_Ciudad.SelectedValue + "' AND ACT_ECO = '" + rgfil[0]["ACT_ECO"].ToString().Trim() + "'", "");
                        if (Rgica.Length > 0)
                        {

                            foreach (DataRow rgDet in DtDetalle.Rows)
                            {

                                decimal wpica = 0;
                                string wcit = "";

                                if (rgDet["CIT"] != null)
                                {
                                    wcit = rgDet["CIT"].ToString().Trim();
                                }

                                if (rgDet["PORC_ICA"] != null)
                                {
                                    wpica = Convert.ToDecimal(rgDet["PORC_ICA"]);
                                }

                                string ciud = cbo_Ciudad.SelectedValue;

                                if ((ciud.Contains("CTG") || ciud.Contains("BOG") || ciud.Contains("BUN")) && wpica > 0)
                                {
                                    if (wcit == "611")
                                    {
                                        WPorcICA = 0;
                                    }
                                    else
                                    {
                                        WPorcICA = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                                        VrBase = Convert.ToDecimal(rgDet["BASE"]);
                                        rgDet["PORC_ICA"] = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                                        rgDet["VALOR_ICA"] = Convert.ToDecimal(Math.Round(VrBase * (WPorcICA / 1000), 0));
                                    }
                                }

                                if ((ciud.Contains("BRQ") || ciud.Contains("SMA")) && !rgfil[0]["REGIMEN"].ToString().Trim().Contains("GRAN") && Convert.ToInt32(rgfil[0]["TIPO_ENT"]) < 2 && wpica > 0)
                                {
                                    if (wcit == "611")
                                    {
                                        WPorcICA = 0;
                                    }
                                    else
                                    {
                                        WPorcICA = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                                        VrBase = Convert.ToDecimal(rgDet["BASE"]);
                                        rgDet["PORC_ICA"] = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                                        rgDet["VALOR_ICA"] = Convert.ToDecimal(Math.Round(VrBase * (WPorcICA / 1000), 0));
                                    }
                                }

                                if ((ciud.Contains("MED") || ciud.Contains("SMA")) && rgfil[0]["REGIMEN"].ToString().Trim() == "SIMPLIFICADO" && wpica > 0)
                                {
                                    if (wcit == "611")
                                    {
                                        WPorcICA = 0;
                                    }
                                    else
                                    {
                                        WPorcICA = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                                        VrBase = Convert.ToDecimal(rgDet["BASE"]);
                                        rgDet["PORC_ICA"] = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                                        rgDet["VALOR_ICA"] = Convert.ToDecimal(Math.Round(VrBase * (WPorcICA / 1000), 0));
                                    }
                                }

                                if (ciud.Contains("CAL") && !rgfil[0]["REGIMEN"].ToString().Trim().Contains("GRAN") && wpica > 0)
                                {
                                    if (wcit == "611")
                                    {
                                        WPorcICA = 0;
                                    }
                                    else
                                    {
                                        WPorcICA = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                                        VrBase = Convert.ToDecimal(rgDet["BASE"]);
                                        rgDet["PORC_ICA"] = Convert.ToDecimal(Rgica[0]["PORCENTA"]);
                                        rgDet["VALOR_ICA"] = Convert.ToDecimal(Math.Round(VrBase * (WPorcICA / 1000), 0));
                                    }
                                }


                                rgDet["CSERVICIO"] = cbo_Ciudad.SelectedValue;
                                
                            }
                        }

                        Session["DtDetalle"] = DtDetalle;
                        decimal SubTot = 0;
                        SubTot = Convert.ToDecimal(DtDetalle.Compute("(SUM(BASE) + SUM(VALOR_IVA)) - (SUM(VALOR_RTEFTE) + SUM(VALOR_CREE) + SUM(VALOR_RTEIVA) + SUM(VALOR_ICA) + SUM(VALORDSCTO))", ""));
                        rnSubtotalDet.Value = Convert.ToDouble(SubTot);
                        //if (Convert.ToDecimal(rnAbono.Value) > 0)
                        //{
                        //    rnDiferencia.Value = rnSubtotalDet.Value - rnAbono.Value;
                        //}
                        //else
                        //{
                        //    rnDiferencia.Value = rnTotObligacion.Value - rnSubtotalDet.Value;
                        //}

                        rnDiferencia.Value = (rnTotObligacion.Value - rnAbono.Value) - rnSubtotalDet.Value;

                        decimal wtasa = Convert.ToDecimal(rgfil[0]["TASA"]);
                        if (wtasa > 0 && Convert.ToDouble(rnSubtotalDet.Value) != 0)
                        {
                            rnDolares.Value = Math.Round(Convert.ToDouble(rnSubtotalDet.Value) / Convert.ToDouble(wtasa), 2);
                        }
                        RdDetalle.DataSource = DtDetalle;
                        RdDetalle.DataBind();
                    }
                }
            }
        }
    }
}