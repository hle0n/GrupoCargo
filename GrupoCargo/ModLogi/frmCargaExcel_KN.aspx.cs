using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;

namespace GrupoCargo.ModLogi
{
    public partial class frmCargaExcel_KN : System.Web.UI.Page
    {
        DataTable DTFile = new DataTable();
        DataTable DTBL = new DataTable();
        string empresa = "";
        GeneralDAO genraldat = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        }
        protected void BtnEnviar_Click(object sender, EventArgs e)
        {
            if (FileUploadControl.HasFile)
            {
                try
                {
                    DTFile.Clear();
                    DTFile = new DataTable();

                    DataTable DTsaveFile = new DataTable();
                    DataTable DTsaveBL = new DataTable();

                    string filename = Path.GetFileName(FileUploadControl.FileName);
                    string ruta = Server.MapPath("~/") + ConfigurationManager.AppSettings["RutaArchivosExcel"] + filename;

                    if (File.Exists(ruta))
                    {
                        File.Delete(ruta);
                    }

                    FileUploadControl.SaveAs(Server.MapPath("~/") + ConfigurationManager.AppSettings["RutaArchivosExcel"] + filename);
                    DTFile = ObtenerExcel(ruta);

                    DataSet DsConsec = new DataSet();
                    DsConsec = genraldat.ConsultQuery("SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = 'FL'", empresa);

                    int nitem = 0;
                    if (DsConsec.Tables[0].Rows.Count > 0)
                    {
                        nitem = Convert.ToInt32(DsConsec.Tables[0].Rows[0]["DOC_NUMDOC"]);
                    }

                    if (DTFile.Rows.Count > 0)
                    {
                        foreach (DataRow dr in DTFile.Rows)
                        {
                            if (dr.RowState == DataRowState.Deleted)
                            {
                                DTFile.Rows.Remove(dr);
                                DTFile.AcceptChanges();
                            }
                            else
                            {
                                dr["NUMERO"] = nitem.ToString().Trim();
                                nitem++;
                            }
                        }
                        string sqlUpdateCommand = "";
                        //*****  GRABAR INFORMACION
                        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
                        {
                            connection.Open();
                            using (SqlTransaction tr = connection.BeginTransaction(IsolationLevel.Serializable))
                            {

                                try
                                {
                                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                    {

                                        if (DTFile.Rows.Count > 0)
                                        {
                                            bulkCopy.DestinationTableName = "FILECAB";
                                            bulkCopy.WriteToServer(DTFile);
                                        }

                                        //if (Session["DTBL"] != null)
                                        //{
                                        //    DTBL = (DataTable)Session["DTBL"];
                                        //    if (DTBL.Rows.Count > 0)
                                        //    {
                                        //        sqlUpdateCommand = "UPDATE DOCUMENT SET DOC_NUMDOC = (SELECT MAX(CONVERT(INT, BLS) + 1) FROM BL) WHERE DOCUMENTO = 'BL' ";

                                        //        foreach (DataRow dr in DTBL.Rows)
                                        //        {
                                        //            if (dr.RowState == DataRowState.Deleted)
                                        //            {
                                        //                DTBL.Rows.Remove(dr);
                                        //                DTBL.AcceptChanges();
                                        //            }
                                        //        }
                                        //        if (DTBL.Rows.Count > 0)
                                        //        {
                                        //            bulkCopy.DestinationTableName = "BL";
                                        //            bulkCopy.WriteToServer(DTBL);
                                        //        }
                                        //    }
                                        //}


                                    }

                                    sqlUpdateCommand = sqlUpdateCommand + " UPDATE DOCUMENT SET DOC_NUMDOC = (SELECT MAX(CONVERT(INT, NUMERO) + 1) FROM FILECAB) WHERE DOCUMENTO = 'FL'";
                                    SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                                    Sqlcommand.Transaction = tr;
                                    Sqlcommand.ExecuteNonQuery();

                                    tr.Commit();
                                    connection.Close();
                                    //Session["DTBL"] = null;

                                    Txtmessg.ForeColor = System.Drawing.Color.Green;
                                    Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";

                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                    //Session["DTBL"] = null;
                                    tr.Rollback();
                                    connection.Close();
                                }
                            }

                            //if(DTBL.Rows.Count > 0)
                            //{
                            //    DataRow[] RgDet = DTBL.Select("BL_ORIG <> BLMASTER AND BL_ORIG <> ''", "");
                            //    if(RgDet.Length > 0)
                            //    {
                            //        foreach(DataRow rx in RgDet)
                            //        {
                            //            int numcnt = Convert.ToInt32(rx["CAN_CONT"]);

                            //            for (int i = 1; i <= numcnt; i++)
                            //            {
                            //                string sqlUpdateCommand = "UPDATE CODIGOS_DIAN_RSV SET RESERVADO='S',BL_ORIG='" + rsv["BL_ORIG"].ToString().Trim() + "',NOMBREXML='" + wnombrefile + "' WHERE CODIGO = '" + rsv["CODIGO"].ToString().Trim() + "'";
                            //                SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                            //                Sqlcommand.Connection.Open();
                            //                Sqlcommand.ExecuteNonQuery();
                            //                Sqlcommand.Connection.Close();
                            //            }
                            //        }
                            //    }
                            //}
                        }

                    }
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


        DataTable ObtenerExcel(string ruta)
        {
            DataTable DT_Excel = new DataTable();

            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

            if (ruta.Length > 0)
            {

                DataSet DS = new DataSet();
                DS = genraldat.ConsultQuery("SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = 'FL'", empresa);

                //DataSet DSwbl = new DataSet();
                //DSwbl = genraldat.ConsultQuery("SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = 'BL'", empresa);

                if (DS.Tables[0].Rows.Count > 0)
                {
                    int consec = Convert.ToInt32(DS.Tables[0].Rows[0]["DOC_NUMDOC"]);
                    //int consbl = Convert.ToInt32(DSwbl.Tables[0].Rows[0]["DOC_NUMDOC"]);

                    string sqlSelectCommand = "SELECT * FROM FILECAB WHERE 1=2";
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTNegocio = new DataTable();
                    adapter.Fill(DTNegocio);

                    //sqlSelectCommand = "SELECT T.TERCERO,T.TER_RAZONS,T.TER_DIGVER,T.TER_DIR_DI FROM ULS.DBO.EMPRESA E, TERCEROS T WHERE E.nombre = '" + empresa + "' AND E.NIT = T.TERCERO";
                    //adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    //DataTable DtAgente = new DataTable();
                    //adapter.Fill(DtAgente);

                    //DataRow rgAg = DtAgente.Rows[0];

                    //sqlSelectCommand = "SELECT * FROM BL WHERE 1=2";
                    //adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    //adapter.Fill(DTBL);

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
                        return null;
                    }

                    oConn.Open();
                    //oCmd.CommandText = "SELECT * FROShM [Sheet1$]";
                    oCmd.CommandText = "SELECT * FROM [Hoja1$]";
                    oCmd.Connection = oConn;
                    oDa.SelectCommand = oCmd;
                    oDa.Fill(DT_Excel);

                    List<string> ArrCancelado = new List<string>();
                    List<string> ArrCodigos = new List<string>();
                    List<string> ArrFiles = new List<string>();

                    oConn.Close();

                    //bool encontroBLM = false;
                    bool encontrofile = false;

                    string tipotrns = "";


                    foreach (DataRow item in DT_Excel.Rows)
                    {
                        if (item[0].ToString().Trim() != null && item[0].ToString().Trim() != "")               //  verifica si hay informacion del negocio o registros en blanco
                        {

                            tipotrns = item[2].ToString().Trim().ToUpper();

                            // **********  GRABA FILE

                            DataRow rgFile;

                            foreach (string ww in ArrFiles)
                            {
                                if (ww == item[2].ToString().Trim())
                                {
                                    encontrofile = true;
                                }
                            }

                            if (encontrofile == false)
                            {

                                ArrFiles.Add(item[0].ToString().Trim());

                                rgFile = DTNegocio.NewRow();

                                rgFile["CODIGO"] = item[2].ToString();
                                rgFile["COD_CUST"] = "";                // nit del cliente
                                rgFile["COD_AGEN"] = "";
                                rgFile["ORIG_AGE"] = "";
                                rgFile["DEST_AGE"] = "";
                                rgFile["NOTI_AGE"] = "";
                                rgFile["ORIG_CUS"] = "";
                                rgFile["DEST_CUS"] = "";
                                rgFile["NOTI_CUS"] = "";
                                rgFile["DATE_CRT"] = DateTime.Now.Date;
                                rgFile["NUM_QUOTE"] = "0";
                                rgFile["DOCUMEN"] = "FL";
                                rgFile["NUMERO"] = Convert.ToString(consec);
                                rgFile["DELI_CUS"] = "0";
                                rgFile["DELI_AGE"] = "0";
                                rgFile["DIAS_LIBRES"] = 0;
                                rgFile["INSPE_AUTO"] = 3;
                                rgFile["FILE_APLL"] = item[3].ToString();           //  CODIGO DEL CONSOLIDADOR
                                rgFile["USUARIO_ACI"] = "";
                                rgFile["TOM"] = "FCL/FCL";
                                rgFile["CLT"] = item[1].ToString();
                                rgFile["NUM_MANIFIESTO"] = item[4].ToString();
                                rgFile["NOM_TRANSPORTADOR"] = item[0].ToString();
                                rgFile["PORT_ORIG"] = "";
                                rgFile["PORT_DEST"] = "";
                                rgFile["AIR_ORIG"] = "";
                                rgFile["AIR_DEST"] = "";
                                rgFile["TIPO_TRANS"] = "M";
                                rgFile["EST_ARRIVE"] = Convert.ToDateTime("1900/01/01");
                                rgFile["EST_SAIL"] = Convert.ToDateTime("1900/01/01");
                                rgFile["REAL_ARR"] = Convert.ToDateTime("1900/01/01");
                                rgFile["REAL_SAIL"] = Convert.ToDateTime("1900/01/01");
                                rgFile["PREALER"] = Convert.ToDateTime("1900/01/01");
                                rgFile["CONSIG"] = "";
                                rgFile["NTF"] = "";
                                rgFile["FWDAGREFER"] = "";
                                rgFile["VOYAGE"] = "";
                                rgFile["OPER_CREA"] = "WEBEXCEL";
                                rgFile["SITIO_DESCARGUE"] = item[21].ToString();
                                rgFile["VESSEL"] = "";
                                rgFile["CERRADO"] = 0;
                                rgFile["ANULADO"] = 0;
                                rgFile["FACTURA"] = 0;
                                rgFile["POF"] = "";
                                rgFile["POV"] = "";
                                rgFile["CURRENCY"] = "";
                                rgFile["BL_HIJO"] = "PORASIGNAR_";
                                rgFile["TASA"] = 0;
                                rgFile["IFS"] = 0;
                                rgFile["CNS"] = 0;
                                rgFile["COMISGENER"] = "";
                                rgFile["VOYAGE_APL"] = "";
                                rgFile["BLEMI_ORIG"] = 0;
                                rgFile["BLEMI_DEST"] = 0;
                                rgFile["BLEMI_EREL"] = 0;
                                rgFile["BL_ORIGIN"] = 0;
                                rgFile["CERT_FLETE"] = 0;
                                rgFile["OPERATIVO"] = "";
                                rgFile["APROBADO"] = 0;
                                rgFile["MCIA"] = 0;
                                rgFile["BLOQUEAR"] = 0;
                                rgFile["BL_MASTER"] = "";
                                rgFile["ENVIO_FACT"] = 0;
                                rgFile["FECH_ENVIO"] = DateTime.Now.Date;
                                rgFile["CONSOLIDADO"] = "";
                                rgFile["NOM_COLOAD"] = "";
                                rgFile["EXP_IMP"] = "I";
                                rgFile["SERVICE_LEVEL"] = "";

                                DTNegocio.Rows.Add(rgFile);
                                consec++;
                            }

                            //**************  // FIN GRABA FILE

 
                        }       // fin verifica si hay informacion del negocio o registros en blanco
                    }

                    //   **** Verifica si hay files repetidos
                    string buscacod = "";
                    foreach (string cad in ArrCodigos)
                    {
                        if (buscacod == "")
                        {
                            buscacod = "'" + cad.Trim() + "'";
                        }
                        else
                        {
                            buscacod = buscacod + ",'" + cad.Trim() + "'";
                        }

                    }

                    buscacod = "";

                    foreach (string cad in ArrFiles)
                    {
                        if (buscacod == "")
                        {
                            buscacod = "'" + cad.Trim() + "'";
                        }
                        else
                        {
                            buscacod = buscacod + ",'" + cad.Trim() + "'";
                        }
                    }

                    if (buscacod != "" && buscacod != null)
                    {
                        DataSet DsFileRep = new DataSet();
                        DsFileRep = genraldat.ConsultQuery("SELECT CODIGO,BL_MASTER,EST_ARRIVE,VOYAGE,SITIO_DESCARGUE,VESSEL FROM FILECAB WHERE CODIGO IN(" + buscacod + ")", empresa);
                        if (DsFileRep.Tables[0].Rows.Count > 0)
                        {

                            foreach (DataRow xrg in DsFileRep.Tables[0].Rows)
                            {

                                DataRow[] wr = DTNegocio.Select("CODIGO = '" + xrg["CODIGO"] + "'", "");
                                if (wr.Length > 0)
                                {

                                    DateTime eta = Convert.ToDateTime(wr[0]["EST_ARRIVE"]);
                                    string wweta = eta.Year.ToString().Trim() + eta.Month.ToString().Trim().PadLeft(2, '0') + eta.Day.ToString().Trim().PadLeft(2, '0');
                                    string motonave = wr[0]["VESSEL"].ToString().Trim();
                                    string lugardestino = wr[0]["PORT_DEST"].ToString().Trim();
                                    string viaje = wr[0]["VOYAGE"].ToString().Trim();
                                    string muelle = wr[0]["SITIO_DESCARGUE"].ToString().Trim().ToUpper();
                                    string wclt = wr[0]["CLT"].ToString().Trim().ToUpper();
                                    string wconsg = wr[0]["CONSIG"].ToString().Trim().ToUpper();
                                    string wntf = wr[0]["NTF"].ToString().Trim().ToUpper();
                                    try
                                    {
                                        string sqlUpdateCommand1 = "UPDATE FILECAB SET CLT = '" + wclt + "', CONSIG = '" + wconsg + "', NTF = '" + wntf + "',EST_ARRIVE = '" + wweta + "',VESSEL = '" + motonave + "',VOYAGE='" + viaje + "',PORT_DEST='" + lugardestino + "',SITIO_DESCARGUE='" + muelle + "',BLEMI_ORIG=2  WHERE CODIGO = '" + xrg["CODIGO"].ToString().Trim() + "'";
                                        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
                                        {
                                            conn.Open();
                                            SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand1, conn);
                                            Sqlcommand.ExecuteNonQuery();
                                            conn.Close();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        RadLabel1.Text = ex.Message;
                                    }
                                    wr[0].Delete();
                                }

                            }

                            RdRepetidos.DataSource = DsFileRep.Tables[0];
                            RdRepetidos.DataBind();
                        }
                    }

                    if (ArrCancelado.Count > 0)
                    {
                        foreach (string rg in ArrCancelado)
                        {
                            DataRow[] wr = DTNegocio.Select("CODIGO = '" + rg.Trim() + "'", "");
                            if (wr.Length > 0)
                            {
                                wr[0].Delete();

                                string sqlUpdateCommand1 = "UPDATE FILECAB SET CODIGO = 'XXX' + RTRIM(CODIGO) WHERE CODIGO = '" + rg.ToUpper().Trim() + "'";
                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
                                {
                                    conn.Open();
                                    SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand1, conn);
                                    Sqlcommand.ExecuteNonQuery();
                                    conn.Close();
                                }

                                wr[0].Delete();

                            }

                        }
                    }

                    //   **** fin verifica repetidos

                    //DTBL.AcceptChanges();
                    DTNegocio.AcceptChanges();

                    //Session["DTBL"] = DTBL;

                    RdDetalle.DataSource = DTNegocio;
                    RdDetalle.DataBind();
                    return DTNegocio;
                }
                else
                {
                    return DT_Excel;
                }
            }
            {
                return DT_Excel;
            }
        }
    }
}