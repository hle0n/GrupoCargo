using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using GrupoCargo.GenaralDao;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Script.Services;

namespace GrupoCargo.WSConsultaDatos
{
    /// <summary>
    /// Descripción breve de ConsultaDatos
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ConsultaDatos : System.Web.Services.WebService
    {

        [ScriptMethod()]
        [WebMethod]
        public List<string> ConsultaCuentas(string prefixText, int count, string contextKey)
        {
            List<string> Wcuentas = new List<string>();
            try
            {
                string wempresa = contextKey;
                string sqlSelectCommand = "EXEC Sp_ConsultaCuentas_Prefijo '" + prefixText + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[wempresa +"Connection"].ConnectionString);
                DataTable DtConsulta = new DataTable();
                adapter.Fill(DtConsulta);
                
                if (DtConsulta.Rows.Count > 0)
                {

                    foreach (DataRow dr in DtConsulta.Rows)
                    {
                        Wcuentas.Add(dr["NOMBRE"].ToString());
                    }
                }

                return Wcuentas;

            }
            catch(Exception ex)
            {
                Wcuentas.Add(ex.Message);
                return Wcuentas; 
            }
       
        }

        [ScriptMethod()]
        [WebMethod]
        public List<string> ConsultaTerceros(string prefixText, int count, string contextKey)
        {
            List<string> WTerceros = new List<string>();
            try
            {
                string wempresa = contextKey;
                string sqlSelectCommand = "EXEC Sp_ConsultaTerceros_Prefijo '" + prefixText + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[wempresa + "Connection"].ConnectionString);
                DataTable DtConsulta = new DataTable();
                adapter.Fill(DtConsulta);

                if (DtConsulta.Rows.Count > 0)
                {

                    foreach (DataRow dr in DtConsulta.Rows)
                    {
                        WTerceros.Add(dr["NOMBRE"].ToString());
                    }
                }

                return WTerceros;

            }
            catch (Exception ex)
            {
                WTerceros.Add(ex.Message);
                return WTerceros;
            }

        }

        [ScriptMethod()]
        [WebMethod]
        public List<string> ConsultaLinea(string prefixText, int count, string contextKey)
        {
            List<string> WLinea = new List<string>();
            try
            {
                string wempresa = contextKey;
                string sqlSelectCommand = "EXEC Sp_ConsultaLineas_Prefijo '" + prefixText + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[wempresa + "Connection"].ConnectionString);
                DataTable DtConsulta = new DataTable();
                adapter.Fill(DtConsulta);

                if (DtConsulta.Rows.Count > 0)
                {

                    foreach (DataRow dr in DtConsulta.Rows)
                    {
                        WLinea.Add(dr["NOMBRE"].ToString());
                    }
                }

                return WLinea;

            }
            catch (Exception ex)
            {
                WLinea.Add(ex.Message);
                return WLinea;
            }

        }

        [ScriptMethod()]
        [WebMethod]
        public List<string> ConsultaCCosto(string prefixText, int count, string contextKey)
        {
            List<string> WLinea = new List<string>();
            try
            {
                string wempresa = contextKey;
                string sqlSelectCommand = "EXEC Sp_ConsultaCCosto_Prefijo '" + prefixText + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[wempresa + "Connection"].ConnectionString);
                DataTable DtConsulta = new DataTable();
                adapter.Fill(DtConsulta);

                if (DtConsulta.Rows.Count > 0)
                {

                    foreach (DataRow dr in DtConsulta.Rows)
                    {
                        WLinea.Add(dr["NOMBRE"].ToString());
                    }
                }
                return WLinea;
            }
            catch (Exception ex)
            {
                WLinea.Add(ex.Message);
                return WLinea;
            }
        }

        [ScriptMethod()]
        [WebMethod]
        public List<string> ConsultaCIT(string prefixText, int count, string contextKey)
        {
            List<string> WLinea = new List<string>();
            try
            {
                string wempresa = contextKey;
                string sqlSelectCommand = "EXEC Sp_ConsultaCIT_Prefijo '" + prefixText + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[wempresa + "Connection"].ConnectionString);
                DataTable DtConsulta = new DataTable();
                adapter.Fill(DtConsulta);

                if (DtConsulta.Rows.Count > 0)
                {

                    foreach (DataRow dr in DtConsulta.Rows)
                    {
                        WLinea.Add(dr["NOMBRE"].ToString());
                    }
                }
                return WLinea;
            }
            catch (Exception ex)
            {
                WLinea.Add(ex.Message);
                return WLinea;
            }
        }

        [ScriptMethod()]
        [WebMethod]
        public List<string> ConsultaFile(string prefixText, int count, string contextKey)
        {
            List<string> WLinea = new List<string>();
            try
            {
                string wempresa = contextKey;
                string sqlSelectCommand = "EXEC Sp_ConsultaFile_Prefijo '" + prefixText + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[wempresa + "Connection"].ConnectionString);
                DataTable DtConsulta = new DataTable();
                adapter.Fill(DtConsulta);

                if (DtConsulta.Rows.Count > 0)
                {

                    foreach (DataRow dr in DtConsulta.Rows)
                    {
                        WLinea.Add(dr["NOMBRE"].ToString());
                    }
                }
                return WLinea;
            }
            catch (Exception ex)
            {
                WLinea.Add(ex.Message);
                return WLinea;
            }
        }

        [ScriptMethod()]
        [WebMethod]
        public List<string> ConsultaDctoRef(string prefixText, int count, string contextKey)
        {
            List<string> WLinea = new List<string>();
            try
            {
                string wempresa = "", wcodc = "", wterc = "", wlna = "";

                if (contextKey.Contains('-'))
                {
                    string[] cad = contextKey.Split('-');
                    wempresa = cad[0];
                    wcodc = cad[1];
                    wterc = cad[2];
                    wlna = cad[3];

                    string sqlSelectCommand = "EXEC Sp_ConsultaDctoRef_Prefijo '" + wcodc + "','" + wterc + "','" + wlna + "','" + prefixText + "'";
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[wempresa + "Connection"].ConnectionString);
                    DataTable DtConsulta = new DataTable();
                    adapter.Fill(DtConsulta);

                    if (DtConsulta.Rows.Count > 0)
                    {

                        foreach (DataRow dr in DtConsulta.Rows)
                        {
                            WLinea.Add(dr["NOMBRE"].ToString());
                        }
                    }
                    return WLinea;
                }
                else
                {
                    return WLinea;
                }

            }
            catch (Exception ex)
            {
                WLinea.Add(ex.Message);
                return WLinea;
            }
        }


        [ScriptMethod()]
        [WebMethod]
        public List<string> ConsultaSCosto(string prefixText, int count, string contextKey)
        {
            List<string> WLinea = new List<string>();
            try
            {
                string wempresa = "", Ccost = "";

                if (contextKey.Contains('-'))
                {
                    string[] cad = contextKey.Split('-');
                    wempresa = cad[0];
                    Ccost = cad[1];

                    string sqlSelectCommand = "EXEC Sp_ConsultaSCosto_Prefijo '" + Ccost + "','" + prefixText + "'";
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[wempresa + "Connection"].ConnectionString);
                    DataTable DtConsulta = new DataTable();
                    adapter.Fill(DtConsulta);

                    if (DtConsulta.Rows.Count > 0)
                    {

                        foreach (DataRow dr in DtConsulta.Rows)
                        {
                            WLinea.Add(dr["NOMBRE"].ToString());
                        }
                    }
                    return WLinea;
                }
                else
                {
                    return WLinea;
                }

            }
            catch (Exception ex)
            {
                WLinea.Add(ex.Message);
                return WLinea;
            }
        }

    }

}
