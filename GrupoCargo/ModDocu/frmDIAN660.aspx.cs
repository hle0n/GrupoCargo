using GrupoCargo.GenaralDao;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace GrupoCargo.ModDocu
{
    public partial class frmDIAN660 : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            CargarPropiedades();
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlista("BL_ORIG", "BL_ORIG", "BL", XcboBL);
            UcGeneralControl.Cargarlista("CODIGO", "NOMBRE", "CODIGOS_ADUANA", XcboAduanOrg);
            UcGeneralControl.Cargarlista("CODIGO", "NOMBRE", "CODIGOS_ADUANA", XcboAduanDst);
            UcGeneralControl.Cargarlista("CODIGO", "(rtrim(CODIGO)+'-'+rtrim(NOMBRE)+'-'+RTRIM(DIGITO_VER)+'-'+RTRIM(TERCERO)) as info", "EMPRESA_TRANSPORTE",XcboTransport, "CODIGO<>''", true);
            UcGeneralControl.Cargarlista("TERCERO", "(rtrim(TERCERO)+'*'+rtrim(NOMBRE)+'*'+RTRIM(DIG_VERIF)+'*'+RTRIM(COD_MINIS_TR)+'*'+RTRIM(COD_DIAN)) as info", "OPERADOR_MULTIMODAL", XcboOperadorTran, "TERCERO<>''", true);
            UcGeneralControl.Cargarlista("TERCERO", "(rtrim(TERCERO)+'*'+rtrim(PRM_NOMBRE)+'*'+RTRIM(SGD_NOMBRE1)+'*'+RTRIM(PRM_APELLIDO)+'*'+RTRIM(SGD_APELLIDO)) as info", "USUARIOS_DIAN", XcboUsuarioDIAN, "TERCERO<>''", true); 
            //UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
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

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            if (XcboBL.SelectedValue != null && XcboBL.SelectedValue != "" && XcboDeposito.SelectedValue != null && XcboDeposito.SelectedValue != "")
            {
                string url = "";
                string coms = "";
                url = "/ModDocu/frmPrintDIAN660.aspx?Bl=" + XcboBL.SelectedValue.Trim() + "&CodDep=" + XcboDeposito.Text.Trim() + "&FOB=" + rdnFOB.Value.ToString().Trim() + "&EMPRESA=" + empresa + "&TRANSP=" + XcboTransport.Text.Trim() + "&CODDI=" + Txt1165.Text.Trim() + "&FEC=" + Rdfecha.SelectedDate.Value.Date.ToString("yyyy-MM-dd") + "&ADorg=" + XcboAduanOrg.SelectedValue.Trim() + "&ADdst=" + XcboAduanDst.SelectedValue.Trim() + "&CnsAge=" + txtConsecAge.Text.Trim() + "&Operad=" + XcboOperadorTran.Text.Trim() + "&UsDian=" + XcboUsuarioDIAN.Text.Trim();
                coms = "window.open('" + url + "','_blank', 'popup_window', 'fullscreen=yes,height=900,left=0,top=0,resizable=yes');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "closeRadWindow()", coms, true);

                //DataTable DtExterna = new DataTable();
                //string sqlSelectCommand = "SELECT D.IDEN FROM BL INNER JOIN DETCARGA D ON BL.BLS = D.BLS  WHERE BL_ORIG = '" + XcboBL.SelectedValue.Trim() + "'";
                //SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                //adapter.Fill(DtExterna);

                //if (DtExterna.Rows.Count > 0)
                //{
                //    string cntrs = "";
                //    foreach (DataRow dr in DtExterna.Rows)
                //    {
                //        cntrs = cntrs + dr["IDEN"].ToString().Trim() + ",";
                //    }
                //    if (DtExterna.Rows.Count > 1)
                //    {
                //        url = "/ModDocu/PrintDIAN660_2.aspx?cntrs=" + cntrs;
                //        coms = "window.open('" + url + "','_blank', 'popup_window', 'fullscreen=yes,height=900,left=0,top=0,resizable=yes');";
                //        Page.ClientScript.RegisterStartupScript(this.GetType(), "closeRadWindow()", coms, true);
                //    }
                //}
            }
        }

        protected void XcboBL_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (XcboBL.SelectedValue != null || XcboBL.SelectedValue != "")
            {
                DataTable DtExterna = new DataTable();
                string sqlSelectCommand = "SELECT BL_ORIG,DISCH,PRT FROM BL WHERE BL_ORIG = '" + XcboBL.SelectedValue.Trim() + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                adapter.Fill(DtExterna);

                if (DtExterna.Rows.Count > 0)
                {
                    DataTable DtDeposi = new DataTable();
                    string codpto = DtExterna.Rows[0]["DISCH"].ToString().Trim();
                    if(codpto=="COBUN")
                    {
                        sqlSelectCommand = "SELECT RTRIM(CODIGO) AS CODIGO,(RTRIM(CODIGO) + '-' + RTRIM(NOMBRE)) as NOMBRE FROM DEPOSITOS_SYGA  ORDER BY NOMBRE";
                        adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    }
                    else
                    {
                        sqlSelectCommand = "SELECT RTRIM(CODIGO) AS CODIGO,(RTRIM(CODIGO) + '-' + RTRIM(NOMBRE)) as NOMBRE FROM DEPOSITOS_ZFRANCA  ORDER BY NOMBRE";
                        adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    }
                    adapter.Fill(DtDeposi);
                    if (DtDeposi.Rows.Count > 0)
                    {
                        XcboDeposito.ClearSelection();
                        XcboDeposito.Items.Clear();
                        XcboDeposito.DataSource = DtDeposi;
                        XcboDeposito.DataTextField = "NOMBRE";
                        XcboDeposito.DataValueField = "CODIGO";
                        XcboDeposito.Font.Size = 8;
                        XcboDeposito.Font.Name = "Tahoma";
                        XcboDeposito.DataBind();
                    }
                }
            }
            
        }
    }
}