using System;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModFact
{
    public partial class frmFctOtrosConceptos : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        DataSet DsFactura = new DataSet();
        GeneralDAO GenDAO = new GeneralDAO();
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {

            genraldat = new GeneralDAO();

            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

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

            CargarPropiedades();

        }

        private void CargarPropiedades()
        {
            //UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TER_RAZONS", "");
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TERCERO", "ACTIVO=1 AND TERCERO IN(SELECT DISTINCT H.TERCERO FROM HOJACLIE H)");
            UcGeneralControl.Cargarlista("CODIGO", "FILE_NUM", "CODIGO", "FILECAB", cboFILE_NUM);
            UcGeneralControl.Cargarlistapor("LNA", "NOL", "LINEAMAR", cboLINEA, "LNA", "");
            UcGeneralControl.Cargarlista("SUCURSAL", "SUCUR_CLIE", "SUCURSAL", "HOJACLIE", cboSUCUR_CLIE, "TERCERO ='" + cboTERCERO.SelectedValue.Trim() + "'");
            UcGeneralControl.Cargarlista("MCB_VALOR", "CONVERT(varchar(12), MCB_VALOR) as info", "MON_CAMB", cboTASA, " MONEDA = 'TRM' ORDER BY MCB_FECHA DESC", true);
            llenarcomboxmanu();

            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        //protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    UcGeneralControl.CargarDatosSelect(e.Value, ((Telerik.Web.UI.RadComboBox)(sender)));
        //}



        void llenarcomboxmanu()
        {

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


        protected void XRchkComicion_CheckedChanged(object sender, EventArgs e)
        {
            //try
            //{
            if (XRchkComicion.Checked == true && XRtxtDCTO.Text.Trim() != "" && XRtxtNUMERO.Text.Trim() != "")
            {

                DataSet DS = new DataSet();
                UcGeneralGrid.RadgvCargarGrillaVali("select '923' AS RECARGO, RTRIM(CONCEP) AS CONCEP,SUBSTRING(COMENTARIO,1,11) AS COMENTARIO, 'COMIDEMO' AS ESQUEMA,0.00 AS COSTOUSD,0.00 AS COSTOPES,0.00 AS VENTAUSD,0.00 AS VENTAPES, 'P' AS INGRESO,'S' AS IVA, '' AS FILE_NUM,'COMISION DEMORAS " + cboLINEA.SelectedValue.Trim() + "' AS NOMRECARG, 0 AS UTILIDAD, '' AS DOCUMENTO,'' AS NUM_FAC,1 AS NUM_ITEM FROM FACTDET WHERE DOCUMENTO = '" + XRtxtDCTO.Text.Trim() + "' AND NUM_FAC = '" + XRtxtNUMERO.Text.Trim() + "'", "FACTDET", "NUM_FAC", XRtxtNUMERO.Text.Trim(), 1, 1);
            }
            //    else
            //    {
            //        RadNotification1.Show("Los datos del documento y numero de factura no corresponden !!");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    string mensaje = ex.Message;
            //    RadNotification1.Show("Se presento un error : " + ex.Message);
            //}
        }

        protected void cboDOCUMENTO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {

            DataSet DS = new DataSet();
            genraldat = new GeneralDAO();
            cboDOCUMENTO.ClearSelection();
            cboDOCUMENTO.Items.Clear();
            cboDOCUMENTO.DataSource = null;
            if (cboDOLARES.SelectedValue != null)
            {
                if (cboDOLARES.SelectedValue.Equals("N"))

                    DS = genraldat.ConsultGen("DOCUMENT", "TOP 10  (DOCUMENTO + ' - ' +RTRIM(DOC_DESCRI)) AS DOC_DESCRI ,DOCUMENTO", "DOCUMENTO like 'F%' AND DOC_DESCRI LIKE '" + e.Text.Trim() + "%' ORDER BY DOCUMENTO", empresa);
                else
                    DS = genraldat.ConsultGen("DOCUMENT", "TOP 10  (DOCUMENTO + ' - ' +RTRIM(DOC_DESCRI)) AS DOC_DESCRI ,DOCUMENTO", "DOCUMENTO like 'D%' AND DOC_DESCRI LIKE '" + e.Text.Trim() + "%' ORDER BY DOCUMENTO", empresa);
            }
            cboDOCUMENTO.DataSource = DS;
            cboDOCUMENTO.DataTextField = "DOC_DESCRI";
            cboDOCUMENTO.DataValueField = "DOCUMENTO";
            cboDOCUMENTO.DataBind();
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (RtxnTOT_EQUIV.Text.Trim() == "")
            {
                RtxnTOT_EQUIV.Value = 0;
            }
            if (RtxnTOT_PESOS.Text.Trim() == "")
            {
                RtxnTOT_PESOS.Value = 0;
            }
            llenarcomboxmanu();
        }
    }
}