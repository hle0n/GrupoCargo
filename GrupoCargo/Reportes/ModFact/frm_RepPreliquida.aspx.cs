using System;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Telerik.Reporting.Processing;
//using Telerik.ReportViewer.Html5.WebForms;
using Microsoft.Reporting.WebForms;
using GrupoCargo.GenaralDao;
using Telerik.ReportViewer.Html5.WebForms;
namespace GrupoCargo.Reportes.ModFact
{
    public partial class frm_RepPreliquida : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        }

        protected void cboFILE_NUM_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            string sqlSelectCommand = "SELECT TOP 10 CODIGO,(RTRIM(CODIGO) + ' - ' + RTRIM(COD_CUST)) AS NOMBRE FROM FILECAB WHERE CODIGO LIKE '" + e.Text + "%' ORDER BY NOMBRE ";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DTFile = new DataTable();
            adapter.Fill(DTFile);
            cboFILE_NUM.DataSource = DTFile;
            cboFILE_NUM.DataTextField = "NOMBRE";
            cboFILE_NUM.DataValueField = "CODIGO";
            cboFILE_NUM.DataBind();
        }

        protected void cboFILE_NUM_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {

            if (cboFILE_NUM.SelectedValue != null && cboFILE_NUM.SelectedValue != "")
            {
                var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                reportSource.IdentifierType = IdentifierType.TypeReportSource;
                reportSource.Identifier = "ReportesCargo.ModFact.Rp_Preliquidacion" + ", ReportesCargo";
                reportSource.Parameters.Add("WFILE", cboFILE_NUM.SelectedValue.ToString());
                ReportViewer2.ReportSource = reportSource;
                ReportViewer2.DataBind();
                ReportViewer2.Visible = true;
            }
        }
    }
}