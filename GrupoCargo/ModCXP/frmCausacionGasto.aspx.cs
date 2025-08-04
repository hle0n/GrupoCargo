using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using GrupoCargo.GenaralDao;
using System.Data.SqlClient;
using System.Configuration;
using GrupoCargo.GeneralEntid;
using System.Reflection;
using System.Transactions;




namespace GrupoCargo.ModCXP
{
    public partial class frmCausacionGasto : System.Web.UI.Page
    {
        // private GeneralDAO genral;
        GeneralDAO genraldat;
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        DataSet ds = new DataSet();
        string filtro = string.Empty;
        RadComboBox cbogeneral;
        string[] parametros;
        string cadena1 = "";
        string cadena2 = "";
        private bool _evitandoBucle = false;
        string controlName = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            controlName = this.Request.Params.Get("__EVENTTARGET");
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            Btnuevo.Style.Add("background-color", val);
            BtnGuardar.Style.Add("background-color", val);
            genraldat = new GeneralDAO();


            if (!IsPostBack)
            {
                Session["caugtdet"] = null;
                if (Request.QueryString["WDOCUMENTO"] != null && Request.QueryString["WNUMERO"] != null)
                {                  
                    cadena1 = Request.QueryString["WDOCUMENTO"];
                    cadena2 = Request.QueryString["WNUMERO"];
                    string[] parametros = cadena1.Split('=');
                    string[] parametros2 = cadena2.Split('=');
                    LlenarFormulario(parametros[1], parametros2[1], 0);
                }
            }
            BindCausacionCXP(new List<CAUGTDET>());
        }

        

        protected void BindCausacionCXP(IList<CAUGTDET> caugtdet)
        {
            if (caugtdet != null && caugtdet.Count > 0)
            {
                Session["caugtdet"] = caugtdet;
                radGridCausacionCXP.DataSource = caugtdet;
            }
            else
                radGridCausacionCXP.DataSource = string.Empty;
        }






        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            //UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            string selectquery = "DOCUMENTO, NUMERO_CPB,TERCERO,FECH_FAC,TPO_PAGO";
            var campos = selectquery.Split(',');
            for (int i = 1; i < RadCausacionCab.MasterTableView.ColumnSettings.Count; i++)
            {
                RadCausacionCab.MasterTableView.GetColumn(RadCausacionCab.MasterTableView.ColumnSettings[i].UniqueName.ToString()).Display = false;
            }
            foreach (string i in campos)
            {
                var conver = i.Replace("__", ",").ToString();
                var alias = conver.Split(',');

                if (alias.Count() > 1)
                {
                    RadCausacionCab.MasterTableView.GetColumn(alias[0]).HeaderText = alias[1].ToString();
                    RadCausacionCab.MasterTableView.GetColumn(alias[0]).Display = true;
                }
                else
                {
                    RadCausacionCab.MasterTableView.GetColumn(i).Display = true;

                }

                RadCausacionCab.MasterTableView.GetColumn("btnBuscar").Display = true;
            }





            DateTime fecha = Convert.ToDateTime(RdteFECH_FAC.SelectedDate);
            if (cboTPO_PAGO__TIPO_PAGO.SelectedValue != "" && RdteFECH_FAC.SelectedDate.ToString() != "")
            {
                fecha = fecha.AddDays(int.Parse(cboTPO_PAGO__TIPO_PAGO.SelectedValue.ToString()));
                RdteFECH_VEN.SelectedDate = fecha;
                //string resultado = fecha.ToString("ddMMyyyy");
            }




        }

        protected void RadCausacionCab_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            ds = genraldat.ConsultaInfoCab("CAUGTCAB", filtro, empresa);
            RadCausacionCab.DataSource = ds.Tables[0];
        }

        protected void LlenarFormulario(string documento, string numero_cpb, int filter)
        {
            try
            {
                List<CAUGTCAB> caugtcab = gendao.TraerCaugtcab(documento, numero_cpb, filter, empresa);
                if (caugtcab.Count > 0)
                {
                    if (caugtcab[0].NUMERO_CPB != null && caugtcab[0].DOCUMENTO != null && caugtcab.Count == 1)
                    {
                        Session["caugtdet"] = null;
                        BindCausacionCXP(GetCaugtdetData(documento, numero_cpb));
                        LlenarFormularioCab(caugtcab[0]);
                        RadCausacionCab.Rebind();
                        radGridCausacionCXP.Rebind();
                    }
                }
            }
            catch (Exception ex)
            {
                RadNotificationMensajesgrd.Show($"Error al cargar los datos: {ex.Message}");
            }
        }

        protected void RadCausacionCab_ItemCommand(object sender, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.FilterCommandName)
            {
                LimpiarFormulario();
                Session["buscar"] = true;
                string documento = string.Empty;
                string numero_cpb = string.Empty;
                filtro = "";
                string Condi = "";
                string columnafil = "";
                bool valida_filtro = true;
                GridFilteringItem ditem = (GridFilteringItem)e.Item;
                for (int i = 3; i <= ditem.OwnerTableView.ColumnSettings.Count - 1; i++)
                {
                    columnafil = ditem.OwnerTableView.ColumnSettings[i].UniqueName.ToString();

                    if (ditem[columnafil].Controls[0].GetType().ToString().Equals("System.Web.UI.WebControls.TextBox"))
                    {

                        TextBox box1 = ditem[columnafil].Controls[0] as TextBox;

                        if (box1.Text.Trim() != "")
                        {
                            if (columnafil.Equals("DOCUMENTO"))
                            {
                                valida_filtro = false;
                                documento = box1.Text.Trim().ToString();
                            }

                            if (columnafil.Equals("NUMERO_CPB"))
                            {
                                valida_filtro = true;
                                numero_cpb = box1.Text.Trim().ToString();
                            }

                            if (!columnafil.Equals("NUMERO_CPB") && !columnafil.Equals("DOCUMENTO"))
                                valida_filtro = true;

                            filtro += Condi + columnafil.ToString().Trim() + " like '" + box1.Text.Trim().ToString() + "%'";
                            Condi = " AND ";
                        }
                    }
                }


                filtro = valida_filtro ? " WHERE " + filtro : string.Empty;

                LlenarFormulario(documento, numero_cpb, 1);



            }
            if (e.CommandName.Equals("Buscar"))
            {
                var llaves = RadCausacionCab.MasterTableView.DataKeyNames;
                GridEditableItem item = e.Item as GridEditableItem;
                LlenarFormulario(item.GetDataKeyValue("DOCUMENTO").ToString().Trim(), item.GetDataKeyValue("NUMERO_CPB").ToString().Trim(), 0);
            }



        }

        protected void LimpiarFormulario()
        {

            foreach (Control control in formcab.Controls)
            {
                if (control is RadNumericTextBox)
                {
                    RadNumericTextBox radNumericTextBox = (RadNumericTextBox)control;
                    radNumericTextBox.Text = string.Empty;
                }

                if (control is RadComboBox)
                {
                    RadComboBox comboBox = (RadComboBox)control;
                    comboBox.ClearSelection();
                    comboBox.Text = string.Empty;
                }

                if (control is RadDatePicker)
                {
                    RadDatePicker datePicker = (RadDatePicker)control;
                    datePicker.Clear();
                }

                if (control is RadTextBox)
                {
                    RadTextBox textBox = (RadTextBox)control;
                    textBox.Text = string.Empty;
                }
            }

            radGridCausacionCXP.DataSource = string.Empty;
            radGridCausacionCXP.MasterTableView.ClearEditItems();
            radGridCausacionCXP.DataBind();

        }

        protected void RadCausacionCab_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }

        protected void RadCausacionCab_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            e.Column.AutoPostBackOnFilter = true;
            e.Column.FilterImageUrl = "~/Images/buscarfiltro.png";

        }

        protected void LlenarFormularioCab(CAUGTCAB caugtcab)
        {
            try
            {
                CargarCbo<DOCUMENT>(caugtcab.DOCUMENTO, cboDOCUMENTO, "DOC_DESCRI", "DOCUMENTO", "SP_TraerDocument");
                cboDOCUMENTO.SelectedValue = caugtcab.DOCUMENTO.Trim();

                RNtxNUMERO_CPB.Text = caugtcab.NUMERO_CPB;

                CargarCbo<Tercero>(caugtcab.TERCERO.Trim(), cboTERCERO, "TER_RAZONS", "TERCERO", "SP_TraerTerceros_Caus");
                cboTERCERO.SelectedValue = caugtcab.TERCERO.Trim();
              
                RNtxTASA.Text = caugtcab.TASA;

                CargarCbo<CIUDAD>(caugtcab.CIUDAD, cboCIUDAD, "DESCRIPC", "CODIGO", "SP_ListarCiudad");
                cboCIUDAD.SelectedValue = caugtcab.CIUDAD.Trim();

                CargarCbo<PAGOS>(caugtcab.TPO_PAGO, cboTPO_PAGO__TIPO_PAGO, "NOM_TIPO", "TIPO_PAGO", "SP_TraerTipoPago");
                cboTPO_PAGO__TIPO_PAGO.SelectedValue = caugtcab.TPO_PAGO.Trim();

                CargarCbo<TABCCOST>(caugtcab.CEN_COST, cboCEN_COST, "CCO_DESCRI", "CEN_COSTO", "SP_ListarCenCosto");
                cboCEN_COST.SelectedValue = caugtcab.CEN_COST.Trim();

                CargarCbo<RESPONSAB>(caugtcab.RESPONSABL.Trim(), cboRESPONSABL, "NOMBRE", "CODIGO", "SP_TraerResponsable", true);
                cboRESPONSABL.SelectedValue = caugtcab.RESPONSABL.Trim();

                cboFACT_USD.SelectedValue = caugtcab.FACT_USD.Trim();

                RntxDCTO.Value = (double?)caugtcab.DCTO;

                RtxtNUMERO_FAC.Text = caugtcab.NUMERO_FAC.ToString().Trim();

                RdteFECH_FAC.SelectedDate = caugtcab.FECH_FAC;

                RtxtOBSERVACIO.Text = caugtcab.OBSERVACIO.ToString().Trim();

                cboAPROBADO.SelectedValue = caugtcab.APROBADO.ToString().Trim();

                RtxtNO_ORDEN.Text = caugtcab.NO_ORDEN.ToString().Trim();


            }
            catch (Exception ex)
            {
                RadNotificationMensajesgrd.Show($"Error al cargar los datos: {ex.Message}");
            }

        }


        protected void cboDOCUMENTO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarCbo<DOCUMENT>(e.Text, (RadComboBox)sender, "DOC_DESCRI", "DOCUMENTO", "SP_TraerDocument");

        }

        protected void CargarCbo<T>(string filtro, RadComboBox cbo, string descrip, string codigo, string sp)
        {
            try
            {
                filtro = filtro == null ? string.Empty : filtro;
                List<T> documentos = gendao.ListarDocumentos<T>(filtro.ToString().Trim(), sp);
                List<T> documentos2 = new List<T>();
                foreach (T doc in documentos)
                {
                    PropertyInfo prop = typeof(T).GetProperty(codigo);
                    PropertyInfo prop2 = typeof(T).GetProperty(descrip);

                    if (prop != null)
                    {
                        string docCodigo = prop.GetValue(doc).ToString().Trim();
                        string docDescrip = prop2.GetValue(doc) as string;
                        prop.SetValue(doc, docCodigo.Trim());
                        prop2.SetValue(doc, docCodigo.Trim() + " - " + docDescrip.Trim());

                        documentos2.Add(doc);
                    }
                }
                CargarCombo(cbo, documentos2, codigo, descrip);
            }
            catch (Exception)
            {

            }
        }

        protected void CargarCbo<T>(string filtro, RadComboBox cbo, string descrip, string codigo, string sp, bool dec)
        {
            List<T> documentos = gendao.ListarDocumentos<T>(filtro, sp);
            List<T> documentos2 = new List<T>();
            foreach (T doc in documentos)
            {
                PropertyInfo prop = typeof(T).GetProperty(codigo);
                PropertyInfo prop2 = typeof(T).GetProperty(descrip);

                if (prop != null)
                {
                    decimal docCodigo = (decimal)prop.GetValue(doc);
                    string docDescrip = prop2.GetValue(doc) as string;
                    prop.SetValue(doc, docCodigo);
                    prop2.SetValue(doc, docCodigo + " - " + docDescrip);

                    documentos2.Add(doc);
                }
            }
            CargarCombo(cbo, documentos2, codigo, descrip);
        }

        protected void CargarCombo<T>(RadComboBox cbo, List<T> list, string datavalue, string datatext)
        {
            cbo.Items.Clear();
            cbo.DataSource = list;
            cbo.DataValueField = datavalue;
            cbo.DataTextField = datatext;
            cbo.DataBind();
        }

        protected void cboTERCERO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarCbo<Tercero>(e.Text, (RadComboBox)sender, "TER_RAZONS", "TERCERO", "SP_TraerTerceros_Caus");
        }

        protected void cboTASA_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            RadComboBox cbo = (RadComboBox)sender;
            cbo.ClearSelection();
            var filtro = e.Text;
            if (filtro.Equals(string.Empty))
            {
                filtro = Convert.ToDateTime(RdteFECH_FAC.SelectedDate).ToString("yyyy-MM-dd HH:mm:ss").Trim();
            }
            CargarCbo<TASA>(filtro, (RadComboBox)sender, "MCB_FECHA", "MCB_VALOR", "SP_ListarTasa");

        }

        protected void cboCIUDAD_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarCbo<CIUDAD>(e.Text, (RadComboBox)sender, "DESCRIPC", "CODIGO", "SP_ListarCiudad");
        }

        protected void cboRESPONSABL_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            List<RESPONSAB> lisrespon = gendao.ListarDocumentos<RESPONSAB>(e.Text, "SP_TraerResponsable");
            CargarCombo((RadComboBox)sender, lisrespon, "CODIGO", "NOMBRE");
        }

        protected void cboTPO_PAGO__TIPO_PAGO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            List<PAGOS> lispagos = gendao.ListarDocumentos<PAGOS>(e.Text, "SP_TraerTipoPago");
            CargarCombo((RadComboBox)sender, lispagos, "TIPO_PAGO", "NOM_TIPO");
        }

        protected void radGridCausacionCXP_ItemDataBound(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    if (e.Item is GridEditFormInsertItem || e.Item is GridDataInsertItem)
                    {
                        if (cboDOCUMENTO.SelectedValue != null && RNtxNUMERO_CPB.Text != string.Empty)
                        {
                            List<CAUGTDET> lis_caugtdet = (List<CAUGTDET>)Session["caugtdet"];

                            RadTextBox txtdocumento = (RadTextBox)e.Item.FindControl("txtdocumento");
                            txtdocumento.Text = cboDOCUMENTO.SelectedValue.ToString().Trim();

                            RadTextBox numero_cpb = (RadTextBox)e.Item.FindControl("txtnumcpb");
                            numero_cpb.Text = RNtxNUMERO_CPB.Text.ToString().Trim();

                            int num_item = lis_caugtdet == null ? 1 : (int)lis_caugtdet.Max(item => item.NUM_ITEM) + 1;
                            RadTextBox txtnumitem = (RadTextBox)e.Item.FindControl("txtnumitem");
                            txtnumitem.Text = num_item.ToString();

                        }
                    }
                    else
                    {
                        GridEditableItem editedItem = e.Item as GridEditableItem;
                        CAUGTDET caugtdet = (CAUGTDET)editedItem.DataItem;


                        RadTextBox txtdocumento = (RadTextBox)editedItem.FindControl("txtdocumento");
                        txtdocumento.Text = caugtdet.DOCUMENTO == null ? string.Empty : caugtdet.DOCUMENTO.ToString().Trim();

                        RadTextBox numero_cpb = (RadTextBox)editedItem.FindControl("txtnumcpb");
                        numero_cpb.Text = caugtdet.NUMERO_CPB == null ? string.Empty : caugtdet.NUMERO_CPB.ToString().Trim();

                        RadTextBox txtnumitem = (RadTextBox)editedItem.FindControl("txtnumitem");
                        txtnumitem.Text = caugtdet.NUM_ITEM.ToString() == null ? string.Empty : caugtdet.NUM_ITEM.ToString().Trim();

                        cbogeneral = (RadComboBox)editedItem.FindControl("cboitem");
                        CargarCbo<ITEM_CAB>(caugtdet.CIT.ToString().Trim(), cbogeneral, "DSC", "CIT", "SP_Traer_Item_Cab");
                        cbogeneral.SelectedValue = caugtdet.CIT.ToString().Trim();

                        cbogeneral = (RadComboBox)editedItem.FindControl("cbolinea");
                        CargarCbo<LINEAMAR>(caugtdet.LNA.ToString().Trim(), cbogeneral, "NOL", "LNA", "SP_TraerLineaMaritima");
                        cbogeneral.SelectedValue = caugtdet.LNA.ToString().Trim();

                        cbogeneral = (RadComboBox)editedItem.FindControl("cborecalada");
                        CargarCbo<RECALADA>(caugtdet.RCL.ToString().Trim(), cbogeneral, "RCL", "LNA", "SP_Traer_Recalada");
                        cbogeneral.SelectedValue = caugtdet.RCL == null ? string.Empty : caugtdet.RCL.ToString().Trim();

                        RadNumericTextBox valor = (RadNumericTextBox)editedItem.FindControl("valor_pesosRd");
                        valor.Value = (double?)caugtdet.VALOR;

                        RadNumericTextBox valor_usd = (RadNumericTextBox)editedItem.FindControl("valor_usdRd");
                        valor_usd.Value = (double?)caugtdet.VALOR_USD;

                        cbogeneral = (RadComboBox)editedItem.FindControl("cbocostos");
                        CargarCbo<TABCCOST>(caugtdet.C_COSTO, cbogeneral, "CCO_DESCRI", "CEN_COSTO", "SP_ListarCenCosto");
                        cbogeneral.SelectedValue = caugtdet.C_COSTO == null ? string.Empty : caugtdet.C_COSTO.ToString().Trim();

                        cbogeneral = (RadComboBox)editedItem.FindControl("cbosubcosto");
                        CargarCbo<TABCCOST>($"{caugtdet.C_COSTO.ToString().Trim()}-{caugtdet.CEN_COSTO.ToString().Trim()}", cbogeneral, "CCO_DESCRI", "SUB_COSTO", "SP_ListarSubCenCosto");
                        cbogeneral.SelectedValue = caugtdet.CEN_COSTO == null ? string.Empty : caugtdet.CEN_COSTO.ToString().Trim();

                        cbogeneral = (RadComboBox)editedItem.FindControl("cbociudades");
                        CargarCbo<CIUDAD>(caugtdet.CEN_COST, cbogeneral, "DESCRIPC", "CODIGO", "SP_ListarCiudad");
                        cbogeneral.SelectedValue = caugtdet.CEN_COST.ToString().Trim();

                        cbogeneral = (RadComboBox)editedItem.FindControl("cboesquema");
                        CargarCbo<ESQUEMAS>(caugtdet.ESQUEMA, cbogeneral, "DESCRIPCIO", "ESQUEMA", "SP_Traer_Esquemas");
                        cbogeneral.SelectedValue = caugtdet.ESQUEMA == null ? string.Empty : caugtdet.ESQUEMA.ToString().Trim();

                        cbogeneral = (RadComboBox)editedItem.FindControl("cboiva");
                        cbogeneral.SelectedValue = caugtdet.IVA == null || caugtdet.IVA == string.Empty ? "N" : caugtdet.IVA.ToString().Trim();

                        cbogeneral = (RadComboBox)editedItem.FindControl("cborterte");
                        cbogeneral.SelectedValue = caugtdet.RTE_FTE == null || caugtdet.RTE_FTE == string.Empty ? "N" : caugtdet.RTE_FTE.ToString().Trim();

                        RadNumericTextBox cont40 = (RadNumericTextBox)editedItem.FindControl("rntcon40");
                        cont40.Value = caugtdet.CONT_40;

                        RadNumericTextBox cont20 = (RadNumericTextBox)editedItem.FindControl("rntcon20");
                        cont20.Value = caugtdet.CONT_20;

                        RadNumericTextBox rntica = (RadNumericTextBox)editedItem.FindControl("rntica");
                        rntica.Value = (double?)caugtdet.IVA2;

                        cbogeneral = (RadComboBox)editedItem.FindControl("cbotercero2");
                        CargarCbo<Tercero>(caugtdet.TERCERO2, cbogeneral, "TER_RAZONS", "TERCERO", "SP_TraerTerceros_Caus");
                        cbogeneral.SelectedValue = caugtdet.TERCERO2 == null ? string.Empty : caugtdet.TERCERO2.ToString().Trim();

                        RadTextBox factura = (RadTextBox)editedItem.FindControl("txtfactura");
                        factura.Text = caugtdet.FACTURA2 == null ? string.Empty : caugtdet.FACTURA2.ToString().Trim();

                        cbogeneral = (RadComboBox)editedItem.FindControl("cbociudadest");
                        CargarCbo<CIUDAD>(caugtdet.CIUDAD_DES, cbogeneral, "DESCRIPC", "CODIGO", "SP_ListarCiudad");
                        cbogeneral.SelectedValue = caugtdet.CIUDAD_DES == null ? string.Empty : caugtdet.CIUDAD_DES.ToString().Trim();
                    }

                }




            }
            catch (Exception ex)
            {
                RadNotificationMensajesgrd.Show($"Ha ocurrido en error: {ex.Message}");
            }





        }

        protected void radGridCausacionCXP_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (Session["caugtdet"] != null)
            {
                List<CAUGTDET> lis_caugtdet = (List<CAUGTDET>)Session["caugtdet"];
                radGridCausacionCXP.DataSource = lis_caugtdet;
            }
            else
                radGridCausacionCXP.DataSource = string.Empty;
        }

        protected IList<CAUGTDET> GetCaugtdetData(string documento, string numero_cpb)
        {
            IList<CAUGTDET> caugtdet = gendao.ListarCaugtdet(documento, numero_cpb);
            return caugtdet;
        }

        protected void cboitem_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarCbo<ITEM_CAB>(e.Text, (RadComboBox)sender, "DSC", "CIT", "SP_Traer_Item_Cab");
        }

        protected void cbolinea_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarCbo<LINEAMAR>(e.Text, (RadComboBox)sender, "NOL", "LNA", "SP_TraerLineaMaritima");
        }

        protected void cborecalada_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarCbo<RECALADA>(e.Text, (RadComboBox)sender, "RCL", "LNA", "SP_Traer_Recalada");
        }

        protected void cbocostos_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarCbo<TABCCOST>(e.Text, (RadComboBox)sender, "CCO_DESCRI", "CEN_COSTO", "SP_ListarCenCosto");
        }

        protected void cbosubcosto_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {

        }


        protected void cboesquema_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            CargarCbo<ESQUEMAS>(e.Text, (RadComboBox)sender, "DESCRIPCIO", "ESQUEMA", "SP_Traer_Esquemas");
        }

        protected void cbopres_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {

        }

        protected void valor_TextChanged(object sender, EventArgs e)
        {
            if (_evitandoBucle) return;

            _evitandoBucle = true;

            try
            {
                if (controlName.Contains("valor_pesosRd"))
                {
                    RadNumericTextBox actual = (RadNumericTextBox)sender;
                    Control contenedor = actual.NamingContainer;

                    RadNumericTextBox valor_usd = (RadNumericTextBox)contenedor.FindControl("valor_usdRd");

                    double valorIngresado;
                    if (!double.TryParse(actual.Text, out valorIngresado))
                        return;

                    valor_usd.Value = ConvertirTasa(valorIngresado, true);

                    if (valor_usd.Value == 0)
                    {
                        actual.Value = 0;
                    }
                    else
                    {
                        hdfValorPesos.Value = actual.Value.ToString();
                        hdfValorUsd.Value = valor_usd.Value.ToString();
                    }
                }

            }
            catch { }
            
        }

        protected void valor_usd_TextChanged(object sender, EventArgs e)
        {
            if (_evitandoBucle) return;

            _evitandoBucle = true;
            try
            {
                if (controlName.Contains("valor_usdRd"))
                {
                    RadNumericTextBox actual = (RadNumericTextBox)sender;
                    Control contenedor = actual.NamingContainer;

                    RadNumericTextBox valor = (RadNumericTextBox)contenedor.FindControl("valor_pesosRd");

                    string valorUsd = actual.Value.ToString().Replace(".", ",");


                    double valorIngresado;
                    if (!double.TryParse(valorUsd, out valorIngresado))
                        return;                  

                    valor.Value = ConvertirTasa(valorIngresado, false);

                    if (valor.Value == 0)
                    {
                        actual.Value = 0;
                    }
                    else
                    {

                        actual.Value = valorIngresado;

                        hdfValorUsd.Value = actual.Value.ToString();
                        hdfValorPesos.Value = valor.Value.ToString();
                    }
                }
             
            }     
            catch {}
        }

        protected double ConvertirTasa(double valor, bool pesos)
        {
            if (!RNtxTASA.Equals(string.Empty))
            {
                double tasa = Convert.ToDouble(RNtxTASA.Value);
                if (tasa > 0)
                {
                    if (pesos)
                    {
                        return (double)(valor / tasa);
                    }
                    return (double)(valor * tasa);
                }
                else
                {                    
                    MensajeAlerta("Error", "Debe digitar la tasa","warning");
                    return 0;
                }
               
            }
            return 0;
        }

        protected void MensajeAlerta(string titulo, string mensaje, string icono)
        {
            RadNotificationMensajesgrd.Title = titulo;
            RadNotificationMensajesgrd.Text = mensaje;
            RadNotificationMensajesgrd.ContentIcon = icono;
            RadNotificationMensajesgrd.Show();
        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            string mensaje = "";
            string titulo = "";
            string icono = "";
            if (!cboDOCUMENTO.SelectedValue.Equals(string.Empty) && !RNtxNUMERO_CPB.Text.ToString().Equals(string.Empty))
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    try
                    {
                        List<CAUGTCAB> caugtcab = gendao.TraerCaugtcab(cboDOCUMENTO.SelectedValue.ToString().Trim(), RNtxNUMERO_CPB.Text.ToString().Trim(), 0, empresa);
                        GrabarCaugtcab(ObtenerCaugtcab(caugtcab[0]));
                        CAUGTDET_KEY key = new CAUGTDET_KEY
                        {
                            DOCUMENTO = caugtcab[0].DOCUMENTO,
                            NUMERO_CPB = caugtcab[0].NUMERO_CPB,
                            NUM_ITEM = 0
                        };
                        List<CAUGTDET> lst_caugtdet = (List<CAUGTDET>)Session["caugtdet"];
                        EliminarCaugtdet(caugtcab[0].DOCUMENTO, caugtcab[0].NUMERO_CPB);
                        GrabarCaugtdet(lst_caugtdet);
                        gendao.InsGeneralObj(new { caugtcab[0].DOCUMENTO, caugtcab[0].NUMERO_CPB }, "[Graba_conta_cxp]");
                        tran.Complete();
                        GenerarReporte();
                        LimpiarFormulario();
                        Session["caugtdet"] = null;

                        mensaje = "La información se guardó con éxito";
                        titulo = "Ok";
                        icono = "ok";
                    }
                    catch (Exception ex)
                    {
                        mensaje = "Error al guardar la información: " + ex.Message;
                        titulo = "Error";
                        icono = "info";
                        tran.Dispose();
                    }
                    finally
                    {
                        MensajeAlerta(titulo, mensaje,icono);
                    }

                }
            }


        }

        protected void Btnuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        protected CAUGTCAB ObtenerCaugtcab(CAUGTCAB caugtcab)
        {
            if (!cboDOCUMENTO.SelectedValue.ToString().Equals(string.Empty) && !RNtxNUMERO_CPB.Text.Equals(string.Empty))
            {
                caugtcab.DOCUMENTO = cboDOCUMENTO.SelectedValue.ToString().Trim();
                caugtcab.NUMERO_CPB = RNtxNUMERO_CPB.Text.ToString().Trim();
                caugtcab.TERCERO = cboTERCERO.SelectedValue.ToString().Trim();
                caugtcab.FECH_FAC = RdteFECH_FAC.SelectedDate;
                caugtcab.TPO_PAGO = cboTPO_PAGO__TIPO_PAGO.SelectedValue.ToString().Trim();
                caugtcab.FECH_VEN = RdteFECH_VEN.SelectedDate;
                caugtcab.NUMERO_FAC = RtxtNUMERO_FAC.Text.ToString().Trim();
                caugtcab.DCTO = Convert.ToDecimal(RntxDCTO.Text.ToString().Trim());
                caugtcab.CIUDAD = cboCIUDAD.SelectedValue.ToString().Trim();
                caugtcab.CEN_COST = cboCEN_COST.SelectedValue.ToString().Trim();
                caugtcab.A_NULAR = string.Empty;
                caugtcab.TASA = ObtenerTasa(RNtxTASA.Text.ToString().Trim());
                caugtcab.BLOQUEAR = 0;
                caugtcab.APROBADO = cboAPROBADO.SelectedValue.ToString().Trim();
                caugtcab.RESPONSABL = cboRESPONSABL.SelectedValue.ToString().Trim();
                caugtcab.OBSERVACIO = RtxtOBSERVACIO.Text.ToString().Trim();
                caugtcab.NO_ORDEN = RtxtNO_ORDEN.Text.ToString().Trim();
                caugtcab.FACT_USD = cboFACT_USD.SelectedValue.ToString().Trim();
                caugtcab.FECHA_CREA = DateTime.Now;


                return caugtcab;
            }

            return null;

        }

        protected DateTime ObtenerFecha(string fecha1)
        {
            DateTime fecha2 = Convert.ToDateTime(fecha1);
            return fecha2;

        }

        protected IList<CAUGTDET> ObtenerCaugtdet()
        {
            List<CAUGTDET> lst_caugtdet = (List<CAUGTDET>)Session["det_caugtdet"];
            if(lst_caugtdet.Count > 0 )                            
                return lst_caugtdet;
            return null;

        }

        protected void EliminarCaugtdet(string documento, string numero_cpb)
        {
            try
            {
                gendao.LimpiarTabla("CAUGTDET", empresa, $"DOCUMENTO='{documento}' AND NUMERO_CPB='{numero_cpb}'");
            }
            catch (Exception)
            {

            }

        }

        protected void GrabarCaugtcab(CAUGTCAB caugtcab)
        {
            try
            {
                gendao.InsGeneralObj(caugtcab, "[SP_Graba_CAUGTCAB]");
            }
            catch (Exception)
            {

            }

        }

        protected void GrabarCaugtdet(List<CAUGTDET> caugtdet)
        {
            try
            {             
                gendao.InsGeneralObj(caugtdet, "[SP_Graba_CAUGTDET]");
            }
            catch (Exception)
            {

            }

        }

        protected void GenerarReporte()
        {
            string fechapro = Convert.ToDateTime(RdteFECH_FAC.SelectedDate).ToString("yyyy/MM/dd").Trim();       
            string url = "../Reportes/ReportGen.aspx?Dcto=" + cboDOCUMENTO.SelectedValue.Trim() + "&Numero=" + RNtxNUMERO_CPB.Text.Trim() + "&fecha=" + fechapro + "&empresa=" + empresa + "&NReport=rptRepDctoContable";         
            string script = "function f(){var oWnd = $find(\"" + ManejadorVentanas2.ClientID + "\");oWnd.setSize(1000, 500);oWnd.setUrl(\"" + url + "\");oWnd.SetModal(true);oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Maximize + Telerik.Web.UI.WindowBehaviors.Close);oWnd.show(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, addScriptTags: true);
        }

        protected string ObtenerTasa(string tasa)
        {
            tasa = tasa.Replace(".", "");
            if(tasa.Length>5)
                tasa = tasa.Substring(0, 6);
            tasa = $"{tasa.Substring(0, 4)}.{tasa.Substring(4)}";

            return tasa;
        }
        protected void radGridCausacionCXP_ItemCommand(object sender, GridCommandEventArgs e)
        {

            List<CAUGTDET> lis_caugtdet = (List<CAUGTDET>)Session["caugtdet"] == null ? new List<CAUGTDET>() : (List<CAUGTDET>)Session["caugtdet"];         
            radGridCausacionCXP.DataSource = lis_caugtdet;

            if (e.CommandName == "Edit")
            {
                GridEditableItem editedItem = e.Item as GridEditableItem;
                string num_item = editedItem.GetDataKeyValue("NUM_ITEM").ToString();            
                CAUGTDET caugtdet = lis_caugtdet.FirstOrDefault(item => item.NUM_ITEM.ToString().Trim() == num_item);
                hdfValorPesos.Value = caugtdet.VALOR.ToString();                    
                hdfValorUsd.Value = caugtdet.VALOR_USD.ToString();
            }

            if (e.CommandName == "Update")
            {
                try
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        try
                        {

                            GridEditableItem editedItem = e.Item as GridEditableItem;
                            string num_item = ((RadTextBox)editedItem.FindControl("txtnumitem")).Text.ToString().Trim();
                            CAUGTDET caugtdet = lis_caugtdet.FirstOrDefault(item => item.NUM_ITEM.ToString().Trim() == num_item);
                            int index = lis_caugtdet.FindIndex(item => item.NUM_ITEM.ToString().Trim() == num_item);
                            caugtdet = ObtenerCaugtdet(caugtdet, editedItem, false);
                            if(hdfValorUsd.Value!="0")
                                caugtdet.VALOR_USD = Convert.ToDecimal(hdfValorUsd.Value);
                            if(hdfValorPesos.Value!="0")
                                caugtdet.VALOR = Convert.ToDecimal(hdfValorPesos.Value);

                            lis_caugtdet[index] = caugtdet;
                            Session["caugtdet"] = lis_caugtdet;
                            //genraldat.InsGeneralObj(caugtdet, "SP_Graba_CAUGTDET");
                            radGridCausacionCXP.Rebind();
                            scope.Complete();
                        }
                        catch (Exception)
                        {
                            scope.Dispose();
                        }

                    }
                }
                catch (Exception ex)
                {
                    RadNotificationMensajesgrd.Show($"Ha ocurrido un error al actualizar la información: {ex.Message} ");
                }
            }

            if (e.CommandName == "PerformInsert")
            {
                try
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        try
                        {
                            GridEditableItem editedItem = e.Item as GridEditableItem;
                            CAUGTDET caugtdet = ObtenerCaugtdet(new CAUGTDET(), editedItem, true);
                            //genraldat.InsGeneralObj(caugtdet, "SP_Graba_CAUGTDET");
                            lis_caugtdet.Add(caugtdet);
                            BindCausacionCXP(lis_caugtdet);
                            scope.Complete();

                        }
                        catch (Exception)
                        {
                            scope.Dispose();
                        }

                    }
                }
                catch (Exception ex)
                {
                    RadNotificationMensajesgrd.Show($"Ha ocurrido un error al actualizar la información: {ex.Message} ");
                }


            }

            if (e.CommandName == "Delete")
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    try
                    {
                        GridEditableItem deletedItem = e.Item as GridEditableItem;
                        string documento = deletedItem.GetDataKeyValue("DOCUMENTO").ToString().Trim();
                        string numero_cpb = deletedItem.GetDataKeyValue("NUMERO_CPB").ToString().Trim();
                        string num_item = deletedItem.GetDataKeyValue("NUM_ITEM").ToString().Trim();

                        CAUGTDET_KEY cd_key = new CAUGTDET_KEY
                        {
                            DOCUMENTO = documento,
                            NUMERO_CPB = numero_cpb,
                            NUM_ITEM = Convert.ToDecimal(num_item)
                        };

                        //gendao.InsGeneralObj(cd_key, "[SP_BorrarItem_CAUGTDET]");
                        CAUGTDET caugtdet = lis_caugtdet.FirstOrDefault(item => item.NUM_ITEM.ToString().Trim() == num_item);
                        lis_caugtdet.Remove(caugtdet);
                        BindCausacionCXP(lis_caugtdet);
                        scope.Complete();
                    }
                    catch (Exception)
                    {
                        scope.Dispose();
                    }
                }
            }


        }



        protected CAUGTDET ObtenerCaugtdet(CAUGTDET caugtdet, GridItem item, bool nuevo)
        {
            caugtdet.DOCUMENTO = ((RadTextBox)item.FindControl("txtdocumento")).Text.ToString().Trim();
            caugtdet.NUMERO_CPB = ((RadTextBox)item.FindControl("txtnumcpb")).Text.ToString().Trim();
            caugtdet.NUM_ITEM = Convert.ToDecimal(((RadTextBox)item.FindControl("txtnumitem")).Text.ToString().Trim());
            caugtdet.CIT = ((RadComboBox)item.FindControl("cboitem")).SelectedValue.ToString();
            caugtdet.LNA = ((RadComboBox)item.FindControl("cbolinea")).SelectedValue.ToString();
            caugtdet.RCL = ((RadComboBox)item.FindControl("cborecalada")).SelectedValue.ToString();
            caugtdet.VALOR = (decimal)((RadNumericTextBox)item.FindControl("valor_pesosRd")).Value;
            caugtdet.VALOR_USD = (decimal)((RadNumericTextBox)item.FindControl("valor_usdRd")).Value;
            caugtdet.C_COSTO = ((RadComboBox)item.FindControl("cbocostos")).SelectedValue.ToString();
            caugtdet.CEN_COSTO = ((RadComboBox)item.FindControl("cbosubcosto")).SelectedValue.ToString();
            caugtdet.CEN_COST = ((RadComboBox)item.FindControl("cbociudades")).SelectedValue.ToString();
            caugtdet.ESQUEMA = ((RadComboBox)item.FindControl("cboesquema")).SelectedValue.ToString();
            caugtdet.IVA = ((RadComboBox)item.FindControl("cboiva")).SelectedValue.ToString();
            caugtdet.RTE_FTE = ((RadComboBox)item.FindControl("cborterte")).SelectedValue.ToString();
            caugtdet.CONT_40 = (int)((RadNumericTextBox)item.FindControl("rntcon40")).Value;
            caugtdet.CONT_20 = (int)((RadNumericTextBox)item.FindControl("rntcon20")).Value;
            caugtdet.IVA2 = (decimal)((RadNumericTextBox)item.FindControl("rntica")).Value;
            caugtdet.TERCERO2 = ((RadComboBox)item.FindControl("cbotercero2")).SelectedValue.ToString();
            caugtdet.FACTURA2 = ((RadTextBox)item.FindControl("txtfactura")).Text.ToString();
            caugtdet.CIUDAD_DES = ((RadComboBox)item.FindControl("cbociudadest")).SelectedValue.ToString();
            caugtdet.FECH_FAC = Convert.ToDateTime(caugtdet.FECH_FAC.ToString("dd-MM-yyyy HH:mm:ss"));

            ITEM_CAB item_cab = (gendao.ListarDocumentos<ITEM_CAB>(caugtdet.CIT, "SP_Traer_Item_Cab"))[0];
            
            caugtdet.CUENTA_I = item_cab.CUENTA_I.ToString().Trim();
            caugtdet.CUENTA_P = item_cab.CUENTA_P.ToString().Trim();
            caugtdet.CUENTA_R = item_cab.CUENTA_R.ToString().Trim();
            caugtdet.CUENTA_R_S = item_cab.CUENTA_R_S.ToString().Trim();
            caugtdet.CUENTA_C_S = item_cab.CUENTA_C_S.ToString().Trim();        

            if (nuevo)
            {
                caugtdet.FECH_FAC = Convert.ToDateTime(Convert.ToDateTime(RdteFECH_FAC.SelectedDate).ToString("dd-MM-yyyy HH:mm:ss"));               
                caugtdet.CUENTA_IC = string.Empty;                
                caugtdet.DESCRIP = string.Empty;
                caugtdet.PORCENTA = 0;
                caugtdet.A_NULAR = string.Empty;
                caugtdet.BLOQUEAR = 0;
                caugtdet.COD_PRE = string.Empty;
                caugtdet.FILE_NUM = string.Empty;
                caugtdet.RET_CRE = string.Empty;
                caugtdet.RET_NAT = string.Empty;
                caugtdet.SUB_COSTO = string.Empty;
            }

            return caugtdet;
        }

    }
}