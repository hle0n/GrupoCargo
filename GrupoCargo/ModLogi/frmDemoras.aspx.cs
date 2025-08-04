using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using Telerik.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System.Collections;

namespace GrupoCargo.ModLogi
{
    public partial class frmDemoras : System.Web.UI.Page
    {
        string empresa = "";
        string BL_ORIG = "";
        private GeneralDAO genraldat = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {

            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (Request.QueryString["BL_HIJO"] != null)
            {
                string codigo = Convert.ToString(Request.QueryString["BL_HIJO"].Replace("'", ""));
                if (!string.IsNullOrEmpty(codigo))
                {
                    RadMenu menu = (RadMenu)Master.FindControl("menu");
                    System.Web.UI.HtmlControls.HtmlGenericControl nav = (System.Web.UI.HtmlControls.HtmlGenericControl)Master.FindControl("navcabeza");
                    menu.Visible = false;
                    nav.Visible = false;
                    cboFC_GEM.Text = codigo;
                    cboFC_GEM.SelectedValue = codigo;
                }
            }

            if (Session["idCabeza"] != null)
            {
                BL_ORIG = Session["idCabeza"].ToString();
                string prueba = BL_ORIG.Substring(0, 4);
                if (BL_ORIG.Substring(0, 4) == "INFO")
                {
                    cboFC_GEM.SelectedValue = BL_ORIG.Substring(4);
                    cboFC_GEM.Text = BL_ORIG.Substring(4);
                    Session["idCabeza"] = null;
                }
            }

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
            if (RdteFECH_CREA.SelectedDate == null)
            {
                RdteFECH_CREA.SelectedDate = DateTime.Today.Date;
            }
        }

        protected void Page_PreInit(object sender, EventArgs e)
        {
            //Page.MasterPageFile = "~/SiteMaxWidth.Master";

        }
        protected void Page_PreRender(object sender, EventArgs e)
        {

            UcGeneralControl.AddParamConsulta("BL_ORIG", cboFC_GEM.SelectedValue.Trim(), DbType.String);
            if (BL_ORIG != "")
            {
                Cargrilla(cboFC_GEM.SelectedValue);
            }

        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlista("BL_ORIG", "BL_ORIG", "BL", cboFC_GEM);
            UcGeneralControl.Cargarlista("LNA", "LINEA", "NOL", "LINEAMAR", cboLINEA);
            UcGeneralControl.Cargarlista("CODEISO", "PUERTO", "NMB", "PUERTO", cboPUERTO);
            UcGeneralControl.Cargarlista("MCB_VALOR", "CONVERT(varchar(12), MCB_VALOR) as info", "MON_CAMB", cboTASA, " MONEDA = 'TRM' ORDER BY MCB_FECHA DESC", true);
            UcGeneralControl.Cargarlista("TERCERO", "TER_RAZONS", "TERCEROS", cboCLIENTE);
            //UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboCLIENTE, "TERCERO", "ACTIVO=1");

            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");

        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            UcGeneralControl.SPConsulta("Sp_LiquidaDemora", empresa);
            Cargrilla(e.Value);
        }



        protected void Cargrilla(string valbl)
        {
            UcGeneralGrid.RadgvCargarGrillaVali("EXEC Sp_Liquidacion_Demoras '" + cboFC_GEM.SelectedValue.Trim() + "'", "DETDEMO", "NUM_DOC", valbl, 1, 1);
            //UcGeneralGrid.RadgvCargarGrillaVali("SELECT D.IDEN AS CNTR,D.TYPO AS TIPO,D.TAMANO,F.REAL_ARR AS FECH_DES,DATEADD(DAY,10,F.REAL_ARR) AS FECH_DEV,0 AS DIAS_LIB,0 AS DEMORA,0  AS VAL_DEM,0 AS REPARA,0 AS LAVADO,'LQ' AS TIPO_DOC,'1' AS NUM_DOC, D.NUM_ITEM FROM BL B, DETCARGA D, FILECAB F WHERE B.BL_ORIG = '" + cboFC_GEM.SelectedValue.Trim() + "' AND B.BLS = D.BLS AND B.BOOKING = F.CODIGO", "DETDEMO", "NUM_DOC", valbl, 1, 1);
        }

        protected void cboCLIENTE_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            DataTable DtExterna = new DataTable();
            string sqlSelectCommand = "SELECT TOP 15 TERCERO, (rtrim(TERCERO) + '-' + RTRIM(TER_RAZONS)) AS NOMBRE FROM TERCEROS WHERE ACTIVO = 1 AND (TERCERO LIKE '%" + e.Text + "%' OR TER_RAZONS LIKE '%" + e.Text + "%')";
            DtExterna.Clear();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings["ULS" + "Connection"].ConnectionString);
            cboCLIENTE.ClearSelection();
            cboCLIENTE.Items.Clear();
            adapter.Fill(DtExterna);
            cboCLIENTE.DataSource = DtExterna;
            cboCLIENTE.DataTextField = "NOMBRE";
            cboCLIENTE.DataValueField = "TERCERO";
            cboCLIENTE.SelectedIndex = 0;
            cboCLIENTE.DataBind();
        }

    }
}