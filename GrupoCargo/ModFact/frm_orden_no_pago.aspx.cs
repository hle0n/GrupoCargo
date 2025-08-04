using DocumentFormat.OpenXml.Spreadsheet;
using GrupoCargo.GenaralDao;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;

namespace GrupoCargo.ModCXP
{
    public partial class frm_orden_no_pago : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(System.Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (IsPostBack == false)
            {
                laEmpresa.Value = empresa;
            }
        }

        protected void boton_reporte_Click(object sender, EventArgs e)
        {
            ReportDataSource dsDctoContab = new ReportDataSource();
            DataTable DtQueryDcto = GetData("exec Sp_RepFactura 'D1','28267','uls','mleon'");
            dsDctoContab.Name = "ds_reporte_factura_ULS";
            dsDctoContab.Value = DtQueryDcto;

            ReportViewer1.ProcessingMode = ProcessingMode.Local;
            ReportViewer1.LocalReport.ReportPath = "C:/Users/mleon/source/repos/GOL_ULS/ReportesCargo/ModFact/rp_factura_ULS.rdlc";
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(dsDctoContab);

            List<ReportParameter> paramList = new List<ReportParameter>();
            paramList.Add(new ReportParameter("Documento", "D1", false));
            paramList.Add(new ReportParameter("num_fac", "28267", false));
            paramList.Add(new ReportParameter("empresa", "ULS", false));
            paramList.Add(new ReportParameter("usuario", "mleon", false)); // ejemplo

            ReportViewer1.LocalReport.EnableExternalImages = true;

            ReportViewer1.LocalReport.SetParameters(paramList);
            ReportViewer1.DataBind();
            ReportViewer1.Visible = true;
        }


        protected DataTable GetData(string query)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.Fill(DtConsulta);
            return DtConsulta;

        }
        //protected void cbolinea_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        //{
        //    string sqlSelectCommandC = "SELECT LNA,NOL,RTRIM(LNA) + ' - ' + RTRIM(NOL) AS NOMBRE FROM LINEAMAR WHERE LNA LIKE '" + e.Text + "%' OR NOL LIKE '%" + e.Text + "%' ORDER BY NOL";
        //    DataTable DTLinea = new DataTable();
        //    DTLinea = GetData(sqlSelectCommandC);
        //    .DataSource = DTLinea;
        //    cbolinea.DataTextField = "NOMBRE";
        //    cbolinea.DataValueField = "LNA";
        //    cbolinea.DataBind();
        //}
    }
}