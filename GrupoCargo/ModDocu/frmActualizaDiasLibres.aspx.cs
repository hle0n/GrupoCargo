using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;

namespace GrupoCargo.ModDocu
{
    public partial class frmActualizaDiasLibres : System.Web.UI.Page
    {

        DataTable DTFile = new DataTable();
        string empresa = "";
        GeneralDAO genraldat = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        }
        protected void BtnEnviar_Click(object sender, EventArgs e)
        {
            bool resp = false;
            if (FileUploadControl.HasFile)
            {
                try
                {
                    DTFile.Clear();
                    DTFile = new DataTable();

                    string filename = Path.GetFileName(FileUploadControl.FileName);
                    string ruta = Server.MapPath("~/") + ConfigurationManager.AppSettings["RutaArchivosExcel"] + filename;

                    if (File.Exists(ruta))
                    {
                        File.Delete(ruta);
                    }

                    FileUploadControl.SaveAs(Server.MapPath("~/") + ConfigurationManager.AppSettings["RutaArchivosExcel"] + filename);
                    resp = ObtenerExcel(ruta);

                    Txtmessg.ForeColor = System.Drawing.Color.Green;
                    Txtmessg.Text = "Documentos actualizados correctamente !! " ;

                    File.Delete(ruta);
                    //********
                }
                catch (Exception ex)
                {
                    Txtmessg.ForeColor = System.Drawing.Color.Red;
                    Txtmessg.Text = "Problemas al cargar el archivo: " + ex.Message;
                }
            }
        }


        bool ObtenerExcel(string ruta)
        {
            DataTable DT_Excel = new DataTable();


            if (ruta.Length > 0)
            {

                string sqlSelectCommand = "SELECT * FROM FILECAB WHERE 1=2";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                DataTable DTNegocio = new DataTable();
                adapter.Fill(DTNegocio);


                OleDbConnection oConn = new OleDbConnection();
                OleDbCommand oCmd = new OleDbCommand();
                OleDbDataAdapter oDa = new OleDbDataAdapter();

                try
                {
                    string extension = Path.GetExtension(FileUploadControl.FileName);
                    switch (extension.ToLower())
                    {
                        case ".xls":
                            oConn.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + ruta + ";Extended Properties=Excel 8.0;Mode=Share Deny None;user id=Admin;password=;";

                            break;
                        case ".xlsx":
                            oConn.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ruta + ";Extended Properties=Excel 12.0;Mode=Share Deny None;user id=Admin;password=;";

                            break;
                    }
                }
                catch
                {
                    return false;
                }

                oConn.Open();
                oCmd.CommandText = "SELECT * FROM [Sheet1$]";
                oCmd.Connection = oConn;
                oDa.SelectCommand = oCmd;
                oDa.Fill(DT_Excel);

                List<string> ArrCodigos = new List<string>();
                oConn.Close();

                foreach (DataRow item in DT_Excel.Rows)
                {
                    //if (item[0].ToString().Trim() != null && item[0].ToString().Trim() != "")               //  verifica si hay informacion del negocio o registros en blanco
                    if (item[0].ToString().Trim() != null && item[0].ToString().Trim() != "")               //  verifica si hay informacion del negocio o registros en blanco
                    {

                        // **********  GRABA FILE

                        DataRow rgFile;

                        rgFile = DTNegocio.NewRow();

                        //rgFile["CODIGO"] = item[0].ToString();
                        rgFile["CODIGO"] = item[0].ToString();


                        //if (item[13] != null)
                        //{
                        //    rgFile["VESSEL"] = item[13].ToString().Trim().ToUpper();
                        //}
                        //else
                        //{
                        //    rgFile["VESSEL"] = "";
                        //}

                        //if (item[2] != null)
                        //{
                        //    rgFile["BL_HIJO"] = item[2].ToString().Trim().ToUpper();
                        //}
                        //else
                        //{
                        //    rgFile["BL_HIJO"] = "";
                        //}

                        //if (item[3] != null)
                        //{
                        //    rgFile["BL_MASTER"] = item[3].ToString().Trim().ToUpper();
                        //}
                        //else
                        //{
                        //    rgFile["BL_MASTER"] = "";
                        //}

                        //if (item[6] != null)      archivo anterior
                        if (item[1] != null)                    //          Archivo cargarcontenedores
                        {
                            var TipoDato = item[1].GetType();

                            if (Convert.ToString(TipoDato) != "System.Decimal" && Convert.ToString(TipoDato) != "System.Int64" && Convert.ToString(TipoDato) != "System.Double")
                            {
                                rgFile["DIAS_LIBRES"] = 0;
                            }
                            else
                            {

                                //rgFile["DIAS_LIBRES"] = Convert.ToInt32(item[6]);     // archivo anterior

                                if(Convert.ToInt32(item[1])>0)
                                {
                                    rgFile["DIAS_LIBRES"] = Convert.ToInt32(item[1]);
                                }
                                else
                                {
                                    rgFile["DIAS_LIBRES"] = 0;
                                }
                             }

                        }


                        DTNegocio.Rows.Add(rgFile);

                        //**************  // FIN GRABA FILE
                    }

                }

                foreach (DataRow dw in DTNegocio.Rows)
                {
                    if (Convert.ToInt32(dw["DIAS_LIBRES"]) > 0)
                    {
                        string sqlUpdateCommand1 = "UPDATE FILECAB SET DIAS_LIBRES = " + dw["DIAS_LIBRES"].ToString().Trim() + " WHERE CODIGO = '" + dw["CODIGO"].ToString().Trim() + "'";
                        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
                        {
                            conn.Open();
                            SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand1, conn);
                            Sqlcommand.ExecuteNonQuery();
                            conn.Close();
                        }
                    }
                }

                RdDetalle.DataSource = DTNegocio;
                RdDetalle.DataBind();
                return true;
            }

            return true;
        }
    }
}