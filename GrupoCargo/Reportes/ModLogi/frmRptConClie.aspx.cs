#region Imports
using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Telerik.Web.UI;
using ReportesTelerik;
using Telerik.ReportViewer;
using Telerik.ReportViewer.Html5.WebForms;
using ReportesTelerik.RptLogistica;
#endregion
public partial class frmRptConClie : System.Web.UI.Page
{
    string BLORIGINAL = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        BLORIGINAL = (Request.QueryString["BLORIGINAL"]);
        cargarReporte(BLORIGINAL);
    }
    /// <summary>
    /// Carga el reporte con los datos enviados por parámetros
    /// </summary>
    private void cargarReporte(string BLORIGINAL)
    {
        try
        {
            if (!BLORIGINAL.Equals(string.Empty))
            {
                var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                reportSource.IdentifierType = IdentifierType.TypeReportSource;
                reportSource.Identifier = typeof(RptConClie).AssemblyQualifiedName;
                reportSource.Parameters.Add("BLORIGINAL", BLORIGINAL);
                rwRptConClie.ReportSource = reportSource;
            }
            else
            {
                RadNotificationMensajes.Show("Verifique que los datos seleccionados sean los correctos");
            }
        }
        catch (Exception ex)
        {
            RadNotificationMensajes.Show("El reporte solicitado no se encuentra en el sistema" + ex);
        }
    }
}