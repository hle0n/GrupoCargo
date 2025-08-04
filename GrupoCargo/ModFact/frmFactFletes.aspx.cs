using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Text;
using System.Collections;
using GrupoCargo.GenaralDao;


namespace GrupoCargo.ModFact
{
    public partial class frmFactFletes : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        DataSet DsFactura = new DataSet();
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            DsFactura.Tables.Add("FACTDET");
            DsFactura.Tables["FACTDET"].Columns.Add("RECARGO", typeof(string));
            DsFactura.Tables["FACTDET"].Columns.Add("NOMRECARG", typeof(string));
            DsFactura.Tables["FACTDET"].Columns.Add("COSTOUSD", typeof(Decimal));
            DsFactura.Tables["FACTDET"].Columns.Add("COSTOPES", typeof(Decimal));
            DsFactura.Tables["FACTDET"].Columns.Add("VENTAUSD", typeof(Decimal));
            DsFactura.Tables["FACTDET"].Columns.Add("VENTAPES", typeof(Decimal));
            DsFactura.Tables["FACTDET"].Columns.Add("UTILIDAD", typeof(Decimal));
            DsFactura.Tables["FACTDET"].Columns.Add("ESQUEMA", typeof(string));
            DsFactura.Tables["FACTDET"].Columns.Add("FILE_NUM", typeof(string));
            DsFactura.Tables["FACTDET"].Columns.Add("INGRESO", typeof(char));
            DsFactura.Tables["FACTDET"].Columns.Add("DOCUMENTO", typeof(string));
            DsFactura.Tables["FACTDET"].Columns.Add("NUM_FAC", typeof(string));
            DsFactura.Tables["FACTDET"].Columns.Add("NUM_ITEM", typeof(int));
            DsFactura.Tables["FACTDET"].Columns.Add("IVA", typeof(char));

            llenarcomboxmanu();

            CargarPropiedades();

            if (IsPostBack == false)
            {

                //DataTable DtExterna = new DataTable();
                //string sqlSelectCommand = "SELECT top 15 MCB_VALOR,CONVERT(varchar(12), MCB_VALOR) AS info FROM MON_CAMB where  MONEDA = 'TRM' and MCB_FECHA <= getdate() ORDER BY MCB_FECHA DESC ";
                //DtExterna.Clear();
                //SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                //cboTASA.ClearSelection();
                //cboTASA.Items.Clear();
                //adapter.Fill(DtExterna);
                //cboTASA.DataSource = DtExterna;
                //cboTASA.DataTextField = "info";
                //cboTASA.DataValueField = "MCB_VALOR";
                cboTASA.SelectedIndex = 0;
                cboTASA.DataBind();

            }

        }

        private void CargarPropiedades()
        {
            //UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TER_RAZONS", "");
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TERCERO", "ACTIVO=1 AND TERCERO IN(SELECT DISTINCT H.TERCERO FROM HOJACLIE H)");
            UcGeneralControl.Cargarlista("CODIGO", "EXPIMP", "DESCRIP", "TIPIMPOEXPO", cboEXPIMP);
            UcGeneralControl.Cargarlista("CODIGO", "FILE_NUM", "CODIGO", "FILECAB", cboFILE_NUM);
            UcGeneralControl.Cargarlistapor("LNA", "NOL", "LINEAMAR", cboLINEA, "NOL","");
            UcGeneralControl.Cargarlista("SUCURSAL", "SUCUR_CLIE", "SUCURSAL", "HOJACLIE", cboSUCUR_CLIE, "TERCERO ='" + cboTERCERO.SelectedValue.Trim() + "'");
            //UcGeneralControl.Cargarlista("SUCURSAL", "SUCUR_CLIE", "SUCURSAL", "HOJACLIE", cboSUCUR_CLIE);
            //UcGeneralControl.Cargarlista("MONEDA", "CURRENCY", "MONEDA", "MON_CAMB", cboCURRENCY);
            UcGeneralControl.Cargarlista("MCB_VALOR", "CONVERT(varchar(12), MCB_VALOR) as info", "MON_CAMB", cboTASA, " MONEDA = 'TRM' ORDER BY MCB_FECHA DESC", true);

            UcGeneralControl.Cargarlista("VALCONDIC", "DOLARES", "DESCCONDIC", "TBL_ESTADOGEN", cboDOLARES);
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            UcGeneralControl.CargarDatosSelect(e.Value, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void RadgvGeneralGrid_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {

            RadGrid rgv = new RadGrid();
            rgv = ((Telerik.Web.UI.RadGrid)(sender));
            rgv.DataSource = DsFactura;
        }

        protected void cboFILE_NUM_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //try
            //{

                if (cboFILE_NUM.SelectedValue != null && cboTERCERO.SelectedValue != null && cboTERCERO.SelectedValue != "" && cboTASA.SelectedValue != null)
                {

                    string sqlSelectCommand = "EXEC Sp_consultaFile_Fact '" + cboFILE_NUM.SelectedValue.Trim() + "'";
                    DataRow[] Filtro;
                    DataRow[] Anticipo;
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTOblig = new DataTable();
                    adapter.Fill(DTOblig);
                    if (DTOblig.Rows.Count > 0)
                    {

                        if (cboDOLARES.SelectedValue == "S")
                        {
                            Anticipo = DTOblig.Select("CGO = '999'", "");
                            if(Anticipo.Length > 0)
                            {
                                foreach (DataRow wx in Anticipo)
                                {
                                    wx["MONEDA"] = "USD";
                                }
                            }

                            Filtro = DTOblig.Select("MONEDA = 'USD'", "");
                        }
                        else
                        {
                            Filtro = DTOblig.Select("MONEDA = 'COP'", "");
                        }

                        double ValTasa = Convert.ToDouble(cboTASA.SelectedValue);

                        cboLINEA.SelectedValue = "PRV   ";
                        cboLINEA.Text = "PRV - PROVEEDORES";

                        if (cboFILE_NUM.SelectedValue.Trim().Contains("I"))
                        {
                            cboEXPIMP.SelectedValue = "I";
                            cboEXPIMP.Text = "IMPORTACION";
                        }
                        else
                        {
                            cboEXPIMP.SelectedValue = "E";
                            cboEXPIMP.Text = "EXPORTACION";
                        }
                        DataRow rgcab = DTOblig.Rows[0];

                        if (rgcab["BL"].ToString().Trim() != "")
                        {
                            RtxtHBL_HAWB.Text = rgcab["BL"].ToString().Trim();
                        }
                        if (rgcab["COMENTARIOS"].ToString().Trim() != "")
                        {
                            RtxtOBSERVAC.Text = rgcab["COMENTARIOS"].ToString().Trim();
                        }
                        if (rgcab["BLMASTER"].ToString().Trim() != "")
                        {
                            RtxtMBL_MAWB.Text = rgcab["BLMASTER"].ToString().Trim();
                        }
                        //else
                        //{
                        //    if (rgcab["BLMASTER"].ToString().Trim() != "")
                        //    {
                        //        RtxtMBL_MAWB.Text = rgcab["BLMASTER"].ToString().Trim();
                        //    }
                        //}

                        if (rgcab["Cliente"].ToString().Trim() != "")
                        {
                            RtxtSHIPPER.Text = rgcab["Cliente"].ToString().Trim();
                        }
                        //if (rgcab["cltMarit"].ToString().Trim() != "")
                        //{
                        //    RtxtSHIPPER.Text = rgcab["cltMarit"].ToString().Trim();
                        //}
                        if (rgcab["Consignee"].ToString().Trim() != "")
                        {
                            RtxtCONSIGNEE.Text = rgcab["Consignee"].ToString().Trim();
                        }
                        //if (rgcab["BlConsig"].ToString().Trim() != "")
                        //{
                        //    RtxtCONSIGNEE.Text = rgcab["BlConsig"].ToString().Trim();
                        //}
                        if (rgcab["NMQ"].ToString().Trim() != "")
                        {
                            RtxtNAVE.Text = rgcab["NMQ"].ToString().Trim();
                        }
                        //if (rgcab["FLIGTH_NUM"].ToString().Trim() != "")
                        //{
                        //    RtxtVIAJE.Text = rgcab["FLIGTH_NUM"].ToString().Trim();
                        //}
                        if (rgcab["VIAJE"].ToString().Trim() != "")
                        {
                            RtxtVIAJE.Text = rgcab["VIAJE"].ToString().Trim();
                        }
                        if (cboFILE_NUM.SelectedValue.Trim().Contains("M") || cboFILE_NUM.SelectedValue.Trim().Contains("R"))
                        {
                            RtxtSHIP_VIA.Text = "MARITIMO";
                        }

                        if (cboFILE_NUM.SelectedValue.Trim().Contains("T"))
                        {
                            RtxtSHIP_VIA.Text = "TERRESTRE";
                        }

                        if (cboFILE_NUM.SelectedValue.Trim().Contains("A"))
                        {
                            RtxtSHIP_VIA.Text = "AEREO";
                        }
                        if (cboFILE_NUM.SelectedValue.Trim().Contains("I"))
                        {
                            cboEXPIMP.SelectedValue = "I";
                        }
                        else
                        {
                            cboEXPIMP.SelectedValue = "E";
                        }
                        if (rgcab["LINEA"].ToString().Trim() != "")
                        {
                            cboLINEA.SelectedValue = rgcab["LINEA"].ToString();
                        }

                        DsFactura.Tables["FACTDET"].Clear();
                        int CONSEC = 1;
                        foreach (DataRow Dr in Filtro)
                        {
                            string tipoMoneda = "";
                            string WIngreso = "";
                            string WRecargo = "";
                            double ValCosto = 0;
                            double ValVenta = 0;

                            DataRow DrT;
                            DrT = DsFactura.Tables["FACTDET"].NewRow();



                            DrT["NOMRECARG"] = Convert.ToString(Dr["DESCRIPC"]).Trim().ToUpper();

                            tipoMoneda = Convert.ToString(Dr["MONEDA"]).Trim().ToUpper();
                            ValCosto = Convert.ToDouble(Dr["COSTO"]);
                            ValVenta = Convert.ToDouble(Dr["VENTA"]);
                            WIngreso = Convert.ToString(Dr["INGRESO"]).Trim().ToUpper();
                            WRecargo = Convert.ToString(Dr["CGO"]).Trim();

                            //DrT["MONEDA"] = tipoMoneda;
                            //DrT["TASA"] = cboTASA.SelectedValue;

                            DrT["INGRESO"] = WIngreso;
                            DrT["RECARGO"] = WRecargo;
                            
                            if (WRecargo != "999")
                            {
                                if (tipoMoneda == "USD")
                                {
                                    DrT["COSTOPES"] = Math.Round(ValCosto * ValTasa, 0);
                                    DrT["VENTAPES"] = Math.Round(ValVenta * ValTasa, 0);
                                    DrT["COSTOUSD"] = ValCosto;
                                    DrT["VENTAUSD"] = ValVenta;
                                }
                                else
                                {
                                    DrT["COSTOPES"] = ValCosto;
                                    DrT["VENTAPES"] = ValVenta;
                                    DrT["COSTOUSD"] = 0.00;
                                    DrT["VENTAUSD"] = 0.00;
                                }

                                if (WIngreso != "P" && WRecargo != "428" && WRecargo != "201")
                                {
                                    DrT["COSTOPES"] = DrT["VENTAPES"];
                                    DrT["COSTOUSD"] = DrT["VENTAUSD"];
                                }

                            }
                            else
                            {
                                DrT["COSTOPES"] = ValCosto;
                                DrT["VENTAPES"] = ValVenta;
                                decimal wvltasa = Convert.ToDecimal(Dr["TASA"]);
                                if(wvltasa > 0)
                                {
                                    DrT["COSTOUSD"] = Math.Round(Convert.ToDecimal(DrT["COSTOPES"]) / Convert.ToDecimal(Dr["TASA"]), 2);
                                    DrT["VENTAUSD"] = Math.Round(Convert.ToDecimal(DrT["COSTOPES"]) / Convert.ToDecimal(Dr["TASA"]), 2);
                                }
                                else
                                {
                                    DrT["COSTOUSD"] = 0;
                                    DrT["VENTAUSD"] = 0;
                                }
                        }

                            DrT["UTILIDAD"] = ValVenta - ValCosto;

                            DrT["IVA"] = Convert.ToString(Dr["IVA"]).Trim().ToUpper();
                            DrT["ESQUEMA"] = Convert.ToString(Dr["ESQUEMA"]).Trim().ToUpper();
                            DrT["FILE_NUM"] = Convert.ToString(Dr["CODIGO"]).Trim().ToUpper();
                            DrT["DOCUMENTO"] = "";
                            DrT["NUM_FAC"] = "";
                            DrT["NUM_ITEM"] = CONSEC;

                            DsFactura.Tables["FACTDET"].Rows.Add(DrT);

                            CONSEC++;
                        }
                        if (DsFactura.Tables["FACTDET"].Rows.Count > 0)
                        {
                            var TotOblig = DsFactura.Tables["FACTDET"].Compute("SUM(COSTOPES)", "");
                            Decimal ValOblig = Convert.ToDecimal(TotOblig);
                            RtxnTOT_COSTO.Value = Convert.ToDouble(ValOblig);

                            TotOblig = DsFactura.Tables["FACTDET"].Compute("SUM(VENTAPES)", "");
                            ValOblig = Convert.ToDecimal(TotOblig);
                            RtxnTOT_PESOS.Value = Convert.ToDouble(ValOblig);

                            TotOblig = DsFactura.Tables["FACTDET"].Compute("SUM(VENTAUSD)", "");
                            ValOblig = Convert.ToDecimal(TotOblig);
                            RtxnTOT_EQUIV.Value = Convert.ToDouble(ValOblig);

                            var cntUser = UcGeneralGrid;
                            RadGrid rgv = (RadGrid)UcGeneralGrid.FindControl("rgvFACTDET");
                            Session["TabGrillNoSQL"] = DsFactura.Tables["FACTDET"];
                            //rgv.NeedDataSource += new GridNeedDataSourceEventHandler(this.RadgvGeneralGrid_NeedDataSource);
                            rgv.MasterTableView.DataSource = DsFactura.Tables["FACTDET"];


                            rgv.DataBind();
                        }
                        //else
                        //{
                        //    RadNotification1.Show("No se encontraron registros con este tipo de moneda !!");
                        //}
                    }
                    //else
                    //{
                    //    RadNotification1.Show("No se encontraron datos con estos requerimientos. !!");
                    //}
                }
                else
                {
                    //RadNotification1.Show("Los datos del tercero y linea son obligatorios !!");
                }
            //}
            //catch (Exception ex)
            //{
            //    string mensaje = ex.Message;
            //    //RadNotification1.Show("Se presento un error : " + ex.Message);
            //}
        }

        //protected void cboCURRENCY_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    string empresa = "";
        //    empresa = adminNegocio.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        //    DataSet DS = new DataSet();
        //    genraldat = new GeneralDAO();
        //    DS = genraldat.ConsultGen("MON_CAMB", "TOP 20  CONVERT(CHAR(12),MCB_VALOR) + ' - ' +CONVERT(CHAR(12),MCB_FECHA) AS VFECHA ,CONVERT(numeric(12,2), MCB_VALOR) as MCB_VALOR", "MONEDA='" + cboCURRENCY.SelectedValue.Trim() + "' ORDER BY MCB_FECHA DESC", empresa);
        //    cboTASA.DataSource = DS;
        //    cboTASA.DataTextField = "VFECHA";
        //    cboTASA.DataValueField = "MCB_VALOR";
        //    cboTASA.DataBind();

        //}

      //  protected void cboDOLARES_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
      //  {
            //string empresa = "";
            //cboDOCUMENTO.ClearSelection();
            //cboDOCUMENTO.Items.Clear();
            //cboDOCUMENTO.DataSource = null;
            //empresa = adminNegocio.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            //DataSet DS = new DataSet();
            //genraldat = new GeneralDAO();
            //if(cboDOLARES.SelectedValue != null)
            //{
            //    if(cboDOLARES.SelectedValue.Equals("N"))
            //        DS = genraldat.ConsultGen("DOCUMENT", "TOP 10  (DOCUMENTO + ' - ' +RTRIM(DOC_DESCRI)) AS DOC_DESCRI ,DOCUMENTO", "DOCUMENTO like 'F%' ORDER BY DOCUMENTO", empresa);
            //    else
            //        DS = genraldat.ConsultGen("DOCUMENT", "TOP 10  (DOCUMENTO + ' - ' +RTRIM(DOC_DESCRI)) AS DOC_DESCRI ,DOCUMENTO", "DOCUMENTO like 'D%' ORDER BY DOCUMENTO", empresa);
            //}
            //cboDOCUMENTO.DataSource = DS;
            //cboDOCUMENTO.DataTextField = "DOC_DESCRI";
            //cboDOCUMENTO.DataValueField = "DOCUMENTO";
            //cboDOCUMENTO.DataBind();
       // }

        void llenarcomboxmanu()
        {
            //cboTOM.Items.Clear();

            if (cboDOLARES.Items.Count == 0)
            {
                RadComboBoxItem FCL = new RadComboBoxItem();
                FCL.Text = "SI";
                FCL.Value = "S";
                cboDOLARES.Items.Add(FCL);
                FCL.DataBind();
                RadComboBoxItem LCL = new RadComboBoxItem();
                LCL.Text = "NO";
                LCL.Value = "N";
                cboDOLARES.Items.Add(LCL);
                LCL.DataBind();
                cboDOLARES.DataBind();
            }
        }

        protected void cboDOCUMENTO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string empresa = "";
            cboDOCUMENTO.ClearSelection();
            cboDOCUMENTO.Items.Clear();
            cboDOCUMENTO.DataSource = null;
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            DataSet DS = new DataSet();
          
            if (cboDOLARES.SelectedValue != "")
            {
                if (cboDOLARES.SelectedValue.Equals("N"))
                {
                    DS = genraldat.ConsultGen("DOCUMENT", "TOP 10  (DOCUMENTO + ' - ' +RTRIM(DOC_DESCRI)) AS DOC_DESCRI ,DOCUMENTO", "DOCUMENTO like 'F%' AND DOC_DESCRI LIKE '" + e.Text.Trim() + "%' ORDER BY DOCUMENTO", empresa);
                }
                else
                {
                    DS = genraldat.ConsultGen("DOCUMENT", "TOP 10  (DOCUMENTO + ' - ' +RTRIM(DOC_DESCRI)) AS DOC_DESCRI ,DOCUMENTO", "DOCUMENTO like 'D%' AND DOC_DESCRI LIKE '"+e.Text.Trim()+"%' ORDER BY DOCUMENTO", empresa);
                }
                cboDOCUMENTO.DataSource = DS;
                cboDOCUMENTO.DataTextField = "DOC_DESCRI";
                cboDOCUMENTO.DataValueField = "DOCUMENTO";
                cboDOCUMENTO.DataBind();
            }

        }
    }
}