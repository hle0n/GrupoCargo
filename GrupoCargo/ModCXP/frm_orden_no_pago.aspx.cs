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
using ReportesCargo;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;
using System.IO;
using ReportesCargo.ModFact;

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

        //protected void boton_reporte_Click(object sender, EventArgs e)
        //{
        //    // 1. Obtener los datos del reporte desde el SP
        //    //DataTable DtQueryDcto = GetData("exec Sp_RepFacturaQR 'D1','4820','" + empresa + "','mleon'");
        //    DataTable DtQueryDcto = GetData("exec Sp_RepFacturaQR 'D1','28520','" + empresa + "','mleon'");

        //    // 2. Crear el datasource para el ReportViewer
        //    ReportDataSource dsdctofactura = new ReportDataSource("REPORTE_ULS", DtQueryDcto);

        //    // 3. Obtener la empresa desde el DataTable
        //    string laempresa = DtQueryDcto.Rows[0]["compania"].ToString().ToUpper(); // Asegúrate que el campo exista
        //    string logoArchivo = DtQueryDcto.Rows[0]["logo"].ToString().ToUpper();
        //    string Logo_Iso = "";

        //    // 4. Seleccionar el archivo del logo según la empresa
        //    switch (laempresa)
        //    {
        //        case "UNITED LOGISTIC SERVICES S.A":
        //        case "AGENTES PORTUARIOS SAS":
        //            Logo_Iso = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/Images/Logos/Logo_iso.png");
        //            break;
        //        default:
        //            Logo_Iso = ""; // imagen por defecto en caso de error
        //            break;
        //    }

        //    // 5. Construir la URL completa al logo (accesible desde navegador)
        //    string logoUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/Images/Logos/" + logoArchivo);


        //    // 6. Configurar el ReportViewer
        //    ReportViewer1.ProcessingMode = ProcessingMode.Local;
        //    ReportViewer1.LocalReport.DataSources.Clear();
        //    ReportViewer1.LocalReport.DataSources.Add(dsdctofactura);
        //    ReportViewer1.LocalReport.EnableExternalImages = true;


        //    // 7. Definir y pasar los parámetros al reporte
        //    var paramList = new List<ReportParameter>
        //    {
        //        new ReportParameter("Documento", "D1", false),
        //        new ReportParameter("num_fac", "27134", false),
        //        new ReportParameter("empresa", laempresa, false),
        //        new ReportParameter("usuario", "mleon", false),
        //        new ReportParameter("LogoURL", logoUrl, false),
        //        new ReportParameter("Logo_Iso", Logo_Iso, false) // parámetro para mostrar el logo
        //    };

        //    ReportViewer1.LocalReport.SetParameters(paramList);

        //    // 8. Mostrar el reporte
        //    ReportViewer1.DataBind();
        //    ReportViewer1.Visible = true;
        //}

        protected void boton_reporte_Click(object sender, EventArgs e)
        {
            DataTable DtQueryDcto = GetData("exec Sp_RepFacturaQR 'D1','28520','" + empresa + "','mleon'");
            ReportDataSource dsdctofactura = new ReportDataSource("REPORTE_ULS", DtQueryDcto);

            string laempresa = DtQueryDcto.Rows[0]["compania"].ToString().ToUpper();
            string logoArchivo = DtQueryDcto.Rows[0]["logo"].ToString().ToUpper();
            string Logo_Iso = "";

            switch (laempresa)
            {
                case "UNITED LOGISTIC SERVICES S.A":
                case "AGENTES PORTUARIOS SAS":
                    Logo_Iso = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/Images/Logos/Logo_iso.png");
                    break;
                default:
                    Logo_Iso = "";
                    break;
            }

            string logoUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/Images/Logos/" + logoArchivo);

            // ⚠️ Cargar el RDLC embebido desde la DLL
            ReportViewer1.ProcessingMode = ProcessingMode.Local;
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(dsdctofactura);
            ReportViewer1.LocalReport.EnableExternalImages = true;



            var assembly = typeof(ReportesCargo.ModFact.DummyReference).Assembly;
            string embeddedReportPath = "ReportesCargo.ModFact.REPORTE_FACTURA.rdlc";

            using (Stream reportStream = assembly.GetManifestResourceStream(embeddedReportPath))
            {
                if (reportStream == null)
                {
                    throw new FileNotFoundException("No se encontró el recurso embebido: " + embeddedReportPath);
                }

                ReportViewer1.LocalReport.LoadReportDefinition(reportStream);
            }

            var paramList = new List<ReportParameter>
                        {
                new ReportParameter("Documento", "D1", false),
                new ReportParameter("num_fac", "27134", false),
                new ReportParameter("empresa", laempresa, false),
                new ReportParameter("usuario", "mleon", false),
                new ReportParameter("LogoURL", logoUrl, false),
                new ReportParameter("Logo_Iso", Logo_Iso, false)
            };

                ReportViewer1.LocalReport.SetParameters(paramList);
                ReportViewer1.DataBind();
                ReportViewer1.Visible = true;
        }

        protected DataTable GetData(string query)
        {
          empresa = gendao.DesEncriptarQurEmp(System.Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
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