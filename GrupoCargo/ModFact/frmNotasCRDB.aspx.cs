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
    public partial class frmNotasCRDB : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        string empresa = "";
        GeneralDAO GenDAO = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (IsPostBack == false)
            {

                DataTable DtExterna = new DataTable();
                string sqlSelectCommand = "SELECT top 15 MCB_VALOR,CONVERT(varchar(12), MCB_VALOR) AS info FROM MON_CAMB where  MONEDA = 'TRM' and MCB_FECHA <= getdate() ORDER BY MCB_FECHA DESC ";
                DtExterna.Clear();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                XcboTASA.ClearSelection();
                XcboTASA.Items.Clear();
                adapter.Fill(DtExterna);
                XcboTASA.DataSource = DtExterna;
                XcboTASA.DataTextField = "info";
                XcboTASA.DataValueField = "MCB_VALOR";
                XcboTASA.SelectedIndex = 0;
                XcboTASA.DataBind();

            }

            CargarPropiedades();
        }

        private void CargarPropiedades()
        {
            //UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TER_RAZONS", "");
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TERCERO", "ACTIVO=1 AND TERCERO IN(SELECT DISTINCT H.TERCERO FROM HOJACLIE H)");
            UcGeneralControl.Cargarlista("NUMERO_OBL", "NUMERO_OBL", "HOJACXC", XcboObligacion, "TERCERO ='" + cboTERCERO.SelectedValue.Trim() + "'");
            //UcGeneralControl.Cargarlista("MONEDA", "CURRENCY", "MONEDA", "MON_CAMB", XcboCURRENCY);
            UcGeneralControl.Cargarlistapor("LNA", "NOL", "LINEAMAR", cboLINEA, "LNA", "");
            UcGeneralControl.Cargarlista("MCB_VALOR", "CONVERT(varchar(12), MCB_VALOR) as info", "MON_CAMB", XcboTASA, " MONEDA = 'TRM' ORDER BY MCB_FECHA DESC", true);

            //if (XcboCURRENCY.SelectedValue != "")
            //{
            //    UcGeneralControl.Cargarlista("MCB_VALOR", "CONVERT(varchar(12), MCB_VALOR)) as info", "MON_CAMB", XcboTASA, " MONEDA = 'TRM' ORDER BY MCB_FECHA DESC", true);
            //}
            //else
            //{
            //    UcGeneralControl.Cargarlista("MCB_VALOR", "CONVERT(varchar(12), MCB_VALOR)) as info", "MON_CAMB", XcboTASA, " MONEDA = 'TRM' ORDER BY MCB_FECHA DESC", true);
            //}

            llenarcomboxmanu();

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


        void llenarcomboxmanu()
        {
            //cboTOM.Items.Clear();

            if (XcboDOLARES.Items.Count == 0)
            {
                RadComboBoxItem FCL = new RadComboBoxItem();
                FCL.Text = "SI";
                FCL.Value = "S";
                XcboDOLARES.Items.Add(FCL);
                FCL.DataBind();
                RadComboBoxItem LCL = new RadComboBoxItem();
                LCL.Text = "NO";
                LCL.Value = "N";
                XcboDOLARES.Items.Add(LCL);
                LCL.DataBind();
                XcboDOLARES.DataBind();
            }
        }

        protected void XcboObligacion_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (XcboObligacion.SelectedValue != null && XcboObligacion.SelectedValue != "")
            {
                DataSet DS = new DataSet();
                DS = GenDAO.ConsultQuery("SELECT H.NUMERO_OBL,H.LNA,H.DOCUMENTO,(H.TOT_DEBITO - H.TOT_CREDIT) AS SALDO FROM HOJACXC H,FACTCAB F WHERE H.TERCERO='" + cboTERCERO.SelectedValue.Trim() + "' AND H.NUMERO_OBL='" + XcboObligacion.SelectedValue.Trim() + "' AND H.TERCERO = F.TERCERO AND H.DOCUMENTO = F.DOCUMENTO AND H.NUMERO_OBL = F.NUM_FAC", empresa);
                if (DS.Tables[0].Rows.Count > 0)
                {
                    if(cboDOCUMENTO.SelectedValue.Trim().Contains("ND") || cboDOCUMENTO.SelectedValue.Trim().Contains("DU"))
                    {
                        DataRow drw = DS.Tables[0].Rows[0];
                        UcGeneralGrid.RadgvCargarGrillaVali("SELECT RECARGO AS CONCP_CNT, SUBSTRING(NOMRECARG,0, 60) AS CONCEPTO,'" + drw["NUMERO_OBL"].ToString().Trim() + "' AS DCTO_REF, TASA,(SELECT ESQUEMAND FROM OTR_CONCP WHERE CODIGO = F.RECARGO) AS ESQUEMA, IIF(F.DOCUMENTO LIKE 'D%', SUM(F.COSTOUSD), SUM(F.COSTOPES)) AS VAL_THC, IIF(F.DOCUMENTO LIKE 'D%', SUM(F.VENTAUSD), SUM(F.VENTAPES)) AS VALOR, IIF(F.DOCUMENTO LIKE 'D%', (SUM(F.VENTAUSD)-SUM(COSTOUSD)), (SUM(F.VENTAPES)-SUM(COSTOPES))) AS UTILIDAD,'01' AS CEN_COSTO,'S' AFEC_CXC,SUBSTRING(FILE_NUM,1, 10) AS SUB_COSTO,F.IVA,IIF(F.DOCUMENTO LIKE 'D%', 'CU', 'NR') AS DOCUMENTO,'1' AS NUMERO_CPB,ROW_NUMBER() OVER(ORDER BY RECARGO ASC) AS NUM_ITEM FROM FACTDET F WHERE DOCUMENTO = '" + drw["DOCUMENTO"].ToString() + "' AND NUM_FAC = '" + drw["NUMERO_OBL"].ToString().Trim() + "' GROUP BY RECARGO,NOMRECARG,TASA,ESQUEMA,COSTOUSD,COSTOPES,VENTAUSD,VENTAPES,UTILIDAD,FILE_NUM,DOCUMENTO,IVA", "NOTACRDB", "NUMERO_CPB", drw["NUMERO_OBL"].ToString().Trim(), 1, 1);
                    }
                    else
                    {
                        DataRow drw = DS.Tables[0].Rows[0];
                        UcGeneralGrid.RadgvCargarGrillaVali("SELECT RECARGO AS CONCP_CNT, SUBSTRING(NOMRECARG,0, 60) AS CONCEPTO,'" + drw["NUMERO_OBL"].ToString().Trim() + "' AS DCTO_REF, TASA,(SELECT ESQUEMANC FROM OTR_CONCP WHERE CODIGO = F.RECARGO) AS ESQUEMA, IIF(F.DOCUMENTO LIKE 'D%', SUM(F.COSTOUSD), SUM(F.COSTOPES)) AS VAL_THC, IIF(F.DOCUMENTO LIKE 'D%', SUM(F.VENTAUSD), SUM(F.VENTAPES)) AS VALOR, IIF(F.DOCUMENTO LIKE 'D%', (SUM(F.VENTAUSD)-SUM(COSTOUSD)), (SUM(F.VENTAPES)-SUM(COSTOPES))) AS UTILIDAD,'01' AS CEN_COSTO,'S' AFEC_CXC,SUBSTRING(FILE_NUM,1, 10) AS SUB_COSTO,F.IVA,IIF(F.DOCUMENTO LIKE 'D%', 'CU', 'NR') AS DOCUMENTO,'1' AS NUMERO_CPB,ROW_NUMBER() OVER(ORDER BY RECARGO ASC) AS NUM_ITEM FROM FACTDET F WHERE DOCUMENTO = '" + drw["DOCUMENTO"].ToString() + "' AND NUM_FAC = '" + drw["NUMERO_OBL"].ToString().Trim() + "' GROUP BY RECARGO,NOMRECARG,TASA,ESQUEMA,COSTOUSD,COSTOPES,VENTAUSD,VENTAPES,UTILIDAD,FILE_NUM,DOCUMENTO,IVA", "NOTACRDB", "NUMERO_CPB", drw["NUMERO_OBL"].ToString().Trim(), 1, 1);
                    }
                    
                }
            }
        }

        protected void cboDOCUMENTO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            string empresa = "";
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            cboDOCUMENTO.ClearSelection();
            cboDOCUMENTO.Items.Clear();
            cboDOCUMENTO.DataSource = null;

            DataSet DS = new DataSet();
            genraldat = new GeneralDAO();
            if (XcboDOLARES.SelectedValue != null)
            {
                if (XcboDOLARES.SelectedValue.Equals("N"))

                    DS = genraldat.ConsultGen("DOCUMENT", "TOP 10  (DOCUMENTO + ' - ' +RTRIM(DOC_DESCRI)) AS DOC_DESCRI ,DOCUMENTO", "DOCUMENTO like 'N%' AND DOC_DESCRI LIKE '" + e.Text.Trim() + "%' ORDER BY DOCUMENTO", empresa);
                else
                    DS = genraldat.ConsultGen("DOCUMENT", "TOP 10  (DOCUMENTO + ' - ' +RTRIM(DOC_DESCRI)) AS DOC_DESCRI ,DOCUMENTO", "DOCUMENTO like '%U' AND DOC_DESCRI LIKE '" + e.Text.Trim() + "%' ORDER BY DOCUMENTO", empresa);
            }
            cboDOCUMENTO.DataSource = DS;
            cboDOCUMENTO.DataTextField = "DOC_DESCRI";
            cboDOCUMENTO.DataValueField = "DOCUMENTO";
            cboDOCUMENTO.DataBind();
        }
    }
}