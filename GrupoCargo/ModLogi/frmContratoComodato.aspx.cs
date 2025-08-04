using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using GrupoCargo.GenaralDao;
namespace GrupoCargo.ModLogi
{
    public partial class frmContratoComodato : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            CargarPropiedades();
            
            if (RdteFECHA.SelectedDate == null || RdteFECHA.SelectedDate.ToString().Length == 0)
            {
                RdteFECHA.SelectedDate = DateTime.Today;
            }
        }
        protected void Page_PreRender(object sender, EventArgs e)
        {
            UcGeneralControl.SPConsulta("SP_CalculaDiasLimites",empresa);
            UcGeneralControl.AddParamConsulta("RECAL", cboRECAL__RCL.SelectedValue.ToString(), DbType.String);
            UcGeneralControl.AddParamConsulta("TERCERO", cboEMPRESA__TER_FACT.SelectedValue.ToString(), DbType.String);
            UcGeneralControl.AddParamConsulta("LINEA", cboLINEA__LINEA.SelectedValue.ToString(), DbType.String);

        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlista("BLS", "BL_ORIG", "BL", cboBLS);
            UcGeneralControl.Cargarlista("TERCERO", "EMPRESA", "TER_RAZONS", "TERCEROS", cboEMPRESA__TER_FACT);
            UcGeneralControl.Cargarlista("TERCERO", "USUARIO", "TER_RAZONS", "TERCEROS", cboUSUARIO__TER_FACT);
            UcGeneralControl.Cargarlista("PRT", "PUEORI__PRT", "NMB", "PUERTO", cboPUEORI__PRT);
            UcGeneralControl.Cargarlista("RCL", "RCL", "RECALADA", cboRECAL__RCL);
            UcGeneralControl.Cargarlista("PRT", "PUEDES__DISCH", "NMB", "PUERTO", cboPUEDES__DISCH);
            UcGeneralControl.Cargarlista("PRT", "CIUDEMP__DISCH", "NMB", "PUERTO", cboCIUDEMP__DISCH);
            UcGeneralControl.Cargarlista("SITIO", "SITIO_DEV", "DESCRIP", "SITICNTR", cboSITIO_DEV);
            UcGeneralControl.Cargarlista("NAV", "NAVE__NAV", "NMQ", "BUQUES", cboNAVE__NAV);
            UcGeneralControl.Cargarlista("LNA", "LINEA", "NOL","LINEAMAR", cboLINEA__LINEA);
            UcGeneralControl.Cargarlista("BL_ORIG",  "BL_ORIG", "BL", cboBL_ORIG);
            UcGeneralControl.Cargarlista("CODIGO", "DESCRIP", "AGENNAVI", cboAGENTE);
            UcGeneralControl.Cargarlista("CODIGO", "ENT_DEVOL__EXP_IMP", "DESCRIP", "TIPIMPOEXPO", cboENT_DEVOL__EXP_IMP);
            UcGeneralControl.Cargarlista("IDEN", "IDEN", "DETCARGA", cboNCNTR, "bls ='" + cboBLS.SelectedValue.Trim() + "'");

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

        protected void cboRECAL__RCL_TextChanged(object sender, EventArgs e)
        {
            UcGeneralControl.CargarDatosSelect(cboRECAL__RCL.SelectedValue, ((Telerik.Web.UI.RadComboBox)(sender)));
        }
    }
}