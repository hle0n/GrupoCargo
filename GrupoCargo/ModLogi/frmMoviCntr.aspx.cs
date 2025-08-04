using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using GrupoCargo.GenaralDao;
namespace GrupoCargo.ModLogi
{
    public partial class frmMoviCntr : System.Web.UI.Page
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

            if (Request.QueryString["IDEN"]!=null)
            {
                string IDEN = Convert.ToString(Request.QueryString["IDEN"].Replace("'", ""));

                if (!string.IsNullOrEmpty(IDEN))
                {
                    RadMenu menu = (RadMenu)Master.FindControl("menu");
                    System.Web.UI.HtmlControls.HtmlGenericControl nav = (System.Web.UI.HtmlControls.HtmlGenericControl)Master.FindControl("navcabeza");
                    menu.Visible = false;
                    nav.Visible = false;
                    cboNCNTR.Text = IDEN;
                    cboNCNTR.SelectedValue = IDEN;
                }

            }
            //if (cboTIPDOC.SelectedValue == null || cboTIPDOC.SelectedValue=="")
            //{
            //    cboTIPDOC.SelectedValue = "M1";
            //    cboTIPDOC.Text = "M1";
            //}

        }


        protected void Page_PreRender(object sender, EventArgs e)
        {

            UcGeneralControl.SPConsulta("Sp_Consulta_Actividad", empresa);
            UcGeneralControl.AddParamConsulta("NCNTR", cboNCNTR.SelectedValue.Trim(), DbType.String);


        }

        private void CargarPropiedades()
        {
            //UcGeneralControl.Cargarlista("DOCUMENTO", "DOCUMENTO", "DOCUMENT", cboTIPDOC, "DOCUMENTO LIKE 'M%'", true);
            UcGeneralControl.Cargarlista("CODEISO", "NMB", "PUERTO", cboLOCALIZ, "PAIS='CO'");
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboCLIENTE, "TERCERO", "");
            UcGeneralControl.Cargarlista("BL_ORIG", "BL_ORIG", "BL", cboBL_ORIG);
            UcGeneralControl.Cargarlista("CODIGO", "EXPORT", "DESCRIP", "TIPIMPOEXPO", cboEXPORT);
            UcGeneralControl.Cargarlista("CODIGO", "CODIGO", "CNTR", cboNCNTR);
            UcGeneralControl.Cargarlistapor("MOVIMIENTO", "DESCR_MOV", "CODMOVIM", cboMOVIM, "MOVIMIENTO", "");
            UcGeneralControl.Cargarlista("USO", "DESCR_USO", "CODUSO", cboUSO);

            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

    }
}