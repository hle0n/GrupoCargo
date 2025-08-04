using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using Telerik.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModDocu
{
    public partial class frmFEN : System.Web.UI.Page
    {
        string empresa = "";
        private GeneralDAO adminNegocio;

        protected void Page_Load(object sender, EventArgs e)
        {
            adminNegocio = new GeneralDAO();
            empresa = adminNegocio.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            CargarPropiedades();
            UcGeneralControl.CampXDefectcab = UcGeneralControl.CampXDefectcab + ";FCB" + DateTime.Now;
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadGrid rgv = (RadGrid)contr.FindControl("UcGeneralGrid").FindControl("rgvDETCARGAB");
            //UcGeneralGrid.AddControls();
            UcGeneralControl.SPConsulta("SP_ConsultaLineaXValor", empresa);
            UcGeneralControl.AddParamConsulta("BLS", XcboBLS2.SelectedValue.ToString(), DbType.String);
            RtxtBOOKING.ReadOnly = true;
            var valor_mod = cboTOM.SelectedValue;
            if (valor_mod.Contains("No"))
                HabilitarMaritimo(false);
            else
                HabilitarMaritimo(true);
        }

        public void HabilitarMaritimo(bool habilitar)
        {
            //div_aereo_orig.Visible = !habilitar;
            //div_aereo_dest.Visible = !habilitar;
            //div_mari_orig.Visible = habilitar;
            //div_mari_dest.Visible = habilitar;
        }

        private void CargarPropiedades()
        {
            //UcGeneralControl.Cargarlista("DOCUMENTO", "DOCUMENTO", "DOCUMENT", cboTDC, "DOCUMENTO='BO'", true);
            UcGeneralControl.Cargarlista("LNA", "LINEA", "NOL", "LINEAMAR", cboLINEA);
            UcGeneralControl.Cargarlista("TERCERO", "TER_FACT", "TER_RAZONS", "TERCEROS", cboTER_FACT);
            UcGeneralControl.Cargarlista("SUCURSAL", "ORIG_AGE", "DESCRIP", "SUCURSAL", cboLGE);
            UcGeneralControl.Cargarlista("PRT", "DISCH", "NMB", "PUERTO", _cboDISCH);
            UcGeneralControl.Cargarlista("PRT", "NMB", "PUERTO", _cboPRT);
            UcGeneralControl.Cargarlista("CODIGO", "AIRPORIG", "DESCRIPC", "CIUDAD", XcboAIRPORIG__PRT, "DESCRIPC <> ''");
            UcGeneralControl.Cargarlista("CODIGO", "AIRPDEST", "DESCRIPC", "CIUDAD", XcboAIRPDEST__DISCH, "DESCRIPC <> ''");
            UcGeneralControl.Cargarlista("CODIGO", "EXP_IMP", "DESCRIP", "TIPIMPOEXPO", cboEXP_IMP);
            UcGeneralControl.Cargarlista("CODIGO", "BQ_MADRE", "DESCRIP", "TIPFILE", cboBQ_MADRE);
            UcGeneralControl.Cargarlista("BLS", "BLS", "COTIZABO", XcboBLS2);
            UcGeneralControl.Cargarlista("COD_VEND", "COD_VEND", "NOMBRE", "VENDEDOR", cboCOD_VEND);
            UcGeneralControl.Cargarlista("CODIGO", "INCOTER", "NOMBRE", "INCOTERM", cboINCOTER);
            UcGeneralControl.Cargarlista("TIP_CLIE", "CLI_REFERIDO", "DESCRIPC", "TIPO_CLI", cboCLI_REFERIDO);
            UcGeneralControl.Cargarlista("CODIGO", "CNS", "NOMBRE", "TIPOTRANSPORTE", cboCNS);
            UcGeneralControl.Cargarlista("CODIGO", "PUNTORIG", "DESCRIPC", "CIUDAD", cboPUNTORIG);
            UcGeneralControl.Cargarlista("CODIGO", "PCR", "DESCRIPC", "CIUDAD", cboPCR);

            //UcGeneralControl.Cargarlista("SIGLA_MOD", "TOM", "SIGLA_MOD", "MODLCNTR", cboTOM);
            //UcGeneralControl.Cargarlista("CODIGO", "TOM", "NOMBRE", "TIPO_MOVIM", cboTOM);
            llenarcomboxmanu();
            //se llenan los valores de los multiline
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboCLT, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboNTF, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboCONSIG, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboFWDAGREFER, true);

            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }
        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            // Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CargarDatosSelect(e.Value, ((Telerik.Web.UI.RadComboBox)(sender)));
            //UcGeneralGrid.RadgvCargarGrillaVali("DETCARGAC,DETCARGOC", "DETCARGAB,DETCARGOB", "BLS", e.Value,0);
            UcGeneralGrid.RadgvCargarGrillaVali("'BO' AS TDC,BLS,'' as IMO,'' AS COD_IMO,'2' AS FLAG,NUM_ITEM,PQT, GRW, MSM, TYPO, DESCRIP, TIPOCARGA, CNTR_SIZE AS CNTRSIZE, CANT_CNTR, ALTO, LARGO, ANCHO FROM DETCARGAC:'BO' AS TDC,BLS,NUM_ITEM,CGO, COST_COLL AS COLL, COST_PRP, DESCR, RATE, RATE_PER, PAGA, ITEM_NO, VENT_PRP, TIPOACT,MONEDA FROM DETCARGOC WHERE VENT_PRP<>'0'", "DETCARGAB,DETCARGOB", "BLS", e.Value, 1);
            RtxtBOOKING.Text = XcboBLS2.SelectedValue.ToString().Trim();
            //GeneralDAO genraldat = new GeneralDAO();
            //RadGrid rgv = (RadGrid)contr.FindControl("UcGeneralGrid").FindControl("rgvDETCARGAB");

            //rgv.DataSource = genraldat.ConsultaInfo("DETCARGAB", "BLS" + "=" + e.Value);
            //rgv.Rebind();
            //UserControl.GeneralGrid uc  = new  UserControl.GeneralGrid();
            //uc.LoadControl("Load");// ("~/UserControl/GeneralGrid.ascx");
        }

        protected void XcboCLT_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtCLT.Text = XcboCLT.SelectedValue.ToString();
        }

        protected void XcboNTF_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtNTF.Text = XcboNTF.SelectedValue.ToString();
        }

        protected void XcboCONSIG_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtCONSIG.Text = XcboCONSIG.SelectedValue.ToString();

        }

        protected void XcboFWDAGREFER_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtFWDAGREFER.Text = XcboFWDAGREFER.SelectedValue.ToString();
        }


        void llenarcomboxmanu()
        {
            //cboTOM.Items.Clear();

            if (cboTOM.Items.Count == 0)
            {
                RadComboBoxItem FCL = new RadComboBoxItem();
                FCL.Text = "FCL";
                FCL.Value = "FCL";
                cboTOM.Items.Add(FCL);
                FCL.DataBind();
                RadComboBoxItem LCL = new RadComboBoxItem();
                LCL.Text = "LCL";
                LCL.Value = "LCL";
                cboTOM.Items.Add(LCL);
                LCL.DataBind();
                RadComboBoxItem No = new RadComboBoxItem();
                No.Text = "[No";
                No.Value = "[No";
                cboTOM.Items.Add(No);
                No.DataBind();
                RadComboBoxItem Bre = new RadComboBoxItem();
                Bre.Text = "Bre";
                Bre.Value = "Bre";
                cboTOM.Items.Add(Bre);
                Bre.DataBind();
                cboTOM.DataBind();
            }
        }
    }
}