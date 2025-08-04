using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using GrupoCargo.GeneralEntid;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModFact
{
    public partial class AprobarLiberacion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


            string EMPRESA = Convert.ToString(Request.QueryString["empresa"].Replace("'", ""));
            string APROBACION = Convert.ToString(Request.QueryString["aprobacion"].Replace("'", ""));
            string USUARIO = Convert.ToString(Request.QueryString["user"].Replace("'", ""));
            string FILE = Convert.ToString(Request.QueryString["file"].Replace("'", ""));
            GeneralDAO genraldat = new GeneralDAO();
            DataSet DSfile = new DataSet();
            DataSet fAprobacion = new DataSet();
            DataSet fSolicitud = new DataSet();
            string sql = "SELECT NUMERO FROM FILECAB WHERE CODIGO = '" + FILE + "'";
            DSfile = genraldat.ConsultQuery(sql, EMPRESA);
            int validar = DSfile.Tables[0].Rows.Count;
            if (APROBACION == "YES" || APROBACION == "yes") {
                if (validar > 0)
                {
                    string numero = DSfile.Tables[0].Rows[0]["NUMERO"].ToString().Trim();
                    sql = "SELECT REAL FROM FILEFECH WHERE NUMERO = '" + numero + "' AND CODIGO=63";
                    fSolicitud = genraldat.ConsultQuery(sql, EMPRESA);
                    int validar2 = fSolicitud.Tables[0].Rows.Count;
                    if (validar2 > 0) {
                        DateTime date = Convert.ToDateTime(fSolicitud.Tables[0].Rows[0]["REAL"].ToString());
                        string fecha = date.ToString("dd/MM/yyyy").Trim();
                        if (fecha != "01/01/1900")
                        {
                            sql = "SELECT REAL FROM FILEFECH WHERE NUMERO = '" + numero + "' AND CODIGO=64";
                            fAprobacion = genraldat.ConsultQuery(sql, EMPRESA);
                            int validar3 = fAprobacion.Tables[0].Rows.Count;
                            if (validar3 > 0)
                            {
                                date = Convert.ToDateTime(fAprobacion.Tables[0].Rows[0]["REAL"].ToString());
                                fecha = date.ToString("dd/MM/yyyy").Trim();
                                if (fecha == "01/01/1900")
                                {
                                    DataSet bObservaciones = new DataSet();
                                    bObservaciones = genraldat.ConsultQuery("SELECT OBSERVACIONES FROM FILECAB WHERE CODIGO = '" + FILE + "'", EMPRESA);
                                    int validar4 = bObservaciones.Tables[0].Rows.Count;
                                    string observacionesActual;
                                    if (validar4 > 0)
                                    {
                                        string observaciones = bObservaciones.Tables[0].Rows[0]["OBSERVACIONES"].ToString().Trim();
                                        observacionesActual = "UPDATE [dbo].[FILECAB] SET OBSERVACIONES = '" + DateTime.Now + " - " + USUARIO + " - 08-CONFIRMACIÓN DE LIBERACIÓN" + Environment.NewLine + observaciones + "' WHERE CODIGO='" + FILE + "'";
                                        genraldat.ActualizaDatos(observacionesActual, EMPRESA);
                                    }
                                    else
                                    {
                                        observacionesActual = "UPDATE [dbo].[FILECAB] SET OBSERVACIONES = '" + DateTime.Now + " - " + USUARIO + " - 08-CONFIRMACIÓN DE LIBERACIÓN WHERE CODIGO='" + FILE + "'";
                                        genraldat.ActualizaDatos(observacionesActual, EMPRESA);
                                    }
                                    string format = "yyyy-MM-dd HH:mm:ss";
                                    DateTime fecha2 = DateTime.Now;
                                    string actual = "UPDATE [dbo].[FILEFECH] SET REAL = '" + fecha2.ToString(format) + "', USUARIO_ACI='" + USUARIO + "' WHERE NUMERO='" + numero.Trim() + "'AND CODIGO=64";
                                    genraldat.ActualizaDatos(actual, EMPRESA);
                                    Response.Write("<script language='JavaScript'>alert('La Solicitud de Liberación fue confirmada con exito...!!!');</script>");
                                }
                                else
                                {
                                    Response.Write("<script language='JavaScript'>alert('La Solicitud de Liberación ya fue aprobada para este file...!!!');</script>");
                                }
                            }
                        }
                        else
                        {
                            Response.Write("<script language='JavaScript'>alert('El file no tiene solicitud de Liberación, por favor verifique...!!!');</script>");
                        }
                    }
                    else
                    {
                        Response.Write("<script language='JavaScript'>alert(No se encuentra la Solicitud de Liberación, por favor verifique...!!!');</script>");
                    }
                }
                else
                {
                    Response.Write("<script language='JavaScript'>alert('No se encuentra el File, por favor verifique...!!!');</script>");
                }
            }
            else
            {
                Response.Write("<script language='JavaScript'>alert('El File no está autorizado para aprobar la Liberación, por favor verifique...!!!');</script>");
            }
            
        }
    }
}