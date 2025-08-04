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

public partial class frmRptConCntr : System.Web.UI.Page
{
    string LINEA = "";
    string RCL = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        LINEA = (Request.QueryString["LINEA"]);
        RCL = (Request.QueryString["RCL"]);
        cargarReporte(LINEA, RCL);
    }
    /// <summary>
    /// Carga el reporte con los datos enviados por parámetros
    /// </summary>
    private void cargarReporte(string LINEA, string RCL)
    {
        try
        {
            if (!LINEA.Equals(string.Empty) && !RCL.Equals(string.Empty))
            {
                var reportSource = new Telerik.ReportViewer.Html5.WebForms.ReportSource();
                reportSource.IdentifierType = IdentifierType.TypeReportSource;
                reportSource.Identifier = typeof(RptConCntr).AssemblyQualifiedName;
                reportSource.Parameters.Add("LINEA", LINEA);
                reportSource.Parameters.Add("RCL", RCL);
                rwRptConCntr.ReportSource = reportSource;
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