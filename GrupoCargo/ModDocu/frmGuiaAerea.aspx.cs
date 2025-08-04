using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModDocu
{
    public partial class frmGuiaAerea : System.Web.UI.Page
    {
        RadGrid rgvDGA = new RadGrid();
        RadGrid rgvDGO = new RadGrid();
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            CargarPropiedades();
            if (IsPostBack == true)
            {
                RdteFCB.SelectedDate = DateTime.Now;
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {

            UcGeneralControl.SPConsulta("Sp_buscafile_GuiaAerea",empresa);
            UcGeneralControl.AddParamConsulta("FILENUM", cboBOOKING.SelectedValue.ToString(), DbType.String);
        }

        private void CargarPropiedades()
        {
            //UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboTDC, "DOCUMENTO", "");
            UcGeneralControl.Cargarlista("CODIGO", "CODIGO", "FILECAB", cboBOOKING);
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "AIRLINE", cboAIRLINE, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTER_FACT, "TERCERO", "");
            UcGeneralControl.Cargarlista("SUCURSAL", "LGE", "DESCRIP", "SUCURSAL", cboLGE);
            UcGeneralControl.Cargarlista("CODIGO", "AIRPORT_RC", "NOMBRE", "AIRPORT", cboAIRPORT_RC);
            UcGeneralControl.Cargarlista("CODIGO", "EXP_IMP", "DESCRIP", "TIPIMPOEXPO", cboEXP_IMP);
            //UcGeneralControl.Cargarlista("RCL", "RCL", "RCL", "RECALADA", cboRCL);

            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");

        }


        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            string sqlSelectCommand = "exec Sp_buscafile_GuiaAerea '" + cboBOOKING.SelectedValue.Trim() + "'";

            GeneralDAO genraldat = new GeneralDAO();

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtTraeDatos = new DataTable();
            DataTable DtCargos = new DataTable();

            adapter.Fill(DtTraeDatos);
            DataRow rg = DtTraeDatos.Rows[0];

            UcGeneralGrid.RadgvCargarGrillaVali("select TIPOCARGA,DCP, IMO, COD_IMO, ESTC, PQT, GRW, DESCRIP,PESONETO,'S' AS FLAG, 'AW' AS TDC,'1' AS BLS, ABS(NUM_ITEM) AS NUM_ITEM from DETCARGAF  where numero = '" + rg["NUMERO"].ToString().Trim() + "':select CGO, o.DESCRIPC AS DESCR, f.RATE, VENT_COLL AS COLL,VENT_PRP AS PRP, 'AW' AS TDC, '1' AS BLS, ABS(NUM_ITEM) AS NUM_ITEM from FILEDET f,OTR_CONCP o where NUMERO = '" + rg["NUMERO"].ToString().Trim() + "' and f.CGO = o.CODIGO", "DETCRGAIR,DTCRGOAIR", "NUMERO", e.Value, 1, 1);

        }

        //protected void cboRCL_TextChanged(object sender, EventArgs e)
        //{
        //    UcGeneralControl.CargarDatosSelect(cboRCL.SelectedValue, ((Telerik.Web.UI.RadComboBox)(sender)));
        //}
        //protected void cboRCL_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    UcGeneralControl.CargarDatosSelect(cboRCL.SelectedValue, ((Telerik.Web.UI.RadComboBox)(sender)));
        //}
    }
}