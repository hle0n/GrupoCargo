//using ClosedXML.Excel;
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
    public partial class frmCargaExcel : System.Web.UI.Page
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

                                        if (Session["DTBL"] != null)
                                        {
                                            DTBL = (DataTable)Session["DTBL"];
                                            if (DTBL.Rows.Count > 0)
                                            {
                                                sqlUpdateCommand = "UPDATE DOCUMENT SET DOC_NUMDOC = (SELECT MAX(CONVERT(INT, BLS) + 1) FROM BL) WHERE DOCUMENTO = 'BL' ";

                                                foreach (DataRow dr in DTBL.Rows)
                                                {
                                                    if (dr.RowState == DataRowState.Deleted)
                                                    {
                                                        DTBL.Rows.Remove(dr);
                                                        DTBL.AcceptChanges();
                                                    }
                                                }
                                                if (DTBL.Rows.Count > 0)
                                                {
                                                    bulkCopy.DestinationTableName = "BL";
                                                    bulkCopy.WriteToServer(DTBL);
                                                }
                                            }
                                        }


                                    }

                                    sqlUpdateCommand = sqlUpdateCommand + " UPDATE DOCUMENT SET DOC_NUMDOC = (SELECT MAX(CONVERT(INT, NUMERO) + 1) FROM FILECAB) WHERE DOCUMENTO = 'FL'";
                                    SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                                    Sqlcommand.Transaction = tr;
                                    Sqlcommand.ExecuteNonQuery();

                                    tr.Commit();
                                    connection.Close();
                                    Session["DTBL"] = null;

                                    Txtmessg.ForeColor = System.Drawing.Color.Green;
                                    Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";

                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                    Session["DTBL"] = null;
                                    tr.Rollback();
                                    connection.Close();
                                }
                            }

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

        protected string TraerPuerto(string nombre)
        {
            string codigo = "";
            DataSet ds = new DataSet();
            string sql = "select CODEISO from PUERTO where NMB='" + nombre + "'";
            ds = genraldat.ConsultQuery(sql, empresa);
            if (ds.Tables[0].Rows.Count > 0)
                codigo = ds.Tables[0].Rows[0]["CODEISO"].ToString().Trim();
            else
                codigo = "XXXXX";
            return codigo;
        }


        DataTable ObtenerExcel(string ruta)
        {
            DataTable DT_Excel = new DataTable();

            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];

            if (ruta.Length > 0)
            {

                DataSet DS = new DataSet();
                DS = genraldat.ConsultQuery("SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = 'FL'", empresa);

                DataSet DSwbl = new DataSet();
                DSwbl = genraldat.ConsultQuery("SELECT DOC_NUMDOC FROM DOCUMENT WHERE DOCUMENTO = 'BL'", empresa);

                if (DS.Tables[0].Rows.Count > 0)
                {
                    int consec = Convert.ToInt32(DS.Tables[0].Rows[0]["DOC_NUMDOC"]);
                    int consbl = Convert.ToInt32(DSwbl.Tables[0].Rows[0]["DOC_NUMDOC"]);

                    string sqlSelectCommand = "SELECT * FROM FILECAB WHERE 1=2";
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    DataTable DTNegocio = new DataTable();
                    adapter.Fill(DTNegocio);

                    sqlSelectCommand = "SELECT * FROM BL WHERE 1=2";
                    adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    adapter.Fill(DTBL);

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
                    DataTable hojas = oConn.GetOleDbSchemaTable(
                       OleDbSchemaGuid.Tables,
                       new object[] { null, null, null, "TABLE" });
                    string hoja = hojas.Rows[0]["TABLE_NAME"].ToString().Trim();
                    oCmd.CommandText = "SELECT * FROM [" + hoja + "]";
                    oCmd.Connection = oConn;
                    oDa.SelectCommand = oCmd;
                    oDa.Fill(DT_Excel);

                    List<string> ArrCancelado = new List<string>();
                    List<string> ArrCodigos = new List<string>();
                    List<string> ArrFiles = new List<string>();

                    oConn.Close();

                    bool encontroBLM = false;
                    bool encontrofile = false;

                    string tipotrns = string.Empty,nit=string.Empty, wtom = string.Empty, porig = string.Empty, pdest = string.Empty, clt = string.Empty, consignee = string.Empty, cscarrier = string.Empty, voyage = string.Empty, vessel = string.Empty, hbl = string.Empty, mbl = string.Empty, imp = string.Empty;
                    DateTime fecha_arri;
                    string service=string.Empty;

                    foreach (DataRow item in DT_Excel.Rows)
                    {
                        if (item[0].ToString().Trim() != null && item[0].ToString().Trim() != "")               //  verifica si hay informacion del negocio o registros en blanco
                        {
                            DataRow rgFile;


                            foreach (string ww in ArrFiles)
                            {
                                if (ww == item[0].ToString().Trim())
                                {
                                    encontrofile = true;
                                }
                            }

                            if (encontrofile == false)
                            {

                                ArrFiles.Add(item[0].ToString().Trim());

                                rgFile = DTNegocio.NewRow();

                                rgFile["CODIGO"] = item[0].ToString();            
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
                                rgFile["FILE_APLL"] = item[1].ToString();           //  CODIGO DEL CONSOLIDADOR
                                rgFile["USUARIO_ACI"] = "";
                                rgFile["NTF"] = "";
                                rgFile["SITIO_DESCARGUE"] = "";
                                rgFile["CURRENCY"] = "";
                                rgFile["SERVICE_LEVEL"] = "";

                                if (empresa.Contains("CAP"))
                                {
                                    nit = item[1].ToString().Trim();
                                    tipotrns = item[2].ToString().Trim();
                                    wtom = item[3].ToString().Trim();
                                    porig = item[4].ToString().Trim();
                                    pdest = item[5].ToString().Trim();
                                    fecha_arri = Convert.ToDateTime(item[9]);
                                    clt = item[26].ToString().Trim();
                                    consignee = item[6].ToString().Trim();
                                    cscarrier = "XXXXX";
                                    voyage = item[11].ToString().Trim();
                                    vessel = item[10].ToString().Trim();
                                    hbl = item[7].ToString().Trim();
                                    mbl = item[8].ToString().Trim();
                                    imp = "";                         
                                }
                                else
                                {
                                    nit = "";
                                    tipotrns = item[5].ToString().Trim();
                                    wtom = item[5].ToString().Trim();
                                    porig = item[6].ToString().Trim();
                                    pdest = item[7].ToString().Trim();
                                    fecha_arri = Convert.ToDateTime(item[3]);
                                    clt = item[10].ToString().Trim();
                                    consignee = item[11].ToString().Trim();
                                    cscarrier = item[12].ToString().Trim();
                                    voyage = item[15].ToString().Trim();
                                    vessel = item[14].ToString().Trim();
                                    hbl = item[8].ToString().Trim();
                                    mbl = item[9].ToString().Trim();
                                    imp = item[4].ToString().Trim();
                                    rgFile["SERVICE_LEVEL"] = item[5].ToString().Trim();
                                }

                                //Aqui empieza a asignar datos para cargar en la BD
                                rgFile["COD_CUST"] = nit;                // nit del cliente
                                if (tipotrns.Contains("Ocean") || tipotrns.Contains("SEA"))
                                {
                                    tipotrns = "M";
                                }
                                else
                                {
                                    tipotrns = "T";
                                }

                                if (wtom != null && wtom != "")
                                {
                                    if (wtom.Contains("FCL"))
                                    {
                                        rgFile["TOM"] = "FCL/FCL";
                                    }
                                    else if (wtom.Contains("LCL"))
                                    {
                                        rgFile["TOM"] = "LCL/LCL";
                                    }
                                    else
                                    {
                                        rgFile["TOM"] = "FCL/FCL";
                                    }
                                }
                                if (!empresa.Contains("CAP"))
                                {
                                    rgFile["PORT_ORIG"] = TraerPuerto(porig);
                                    rgFile["PORT_DEST"] = TraerPuerto(pdest);
                                }
                                else
                                {
                                    rgFile["PORT_ORIG"] = porig;
                                    rgFile["PORT_DEST"] = pdest;
                                }
                                rgFile["AIR_ORIG"] = "";
                                rgFile["AIR_DEST"] = "";
                                if (tipotrns == "M")
                                {
                                    rgFile["TIPO_TRANS"] = "M";
                                }

                                if (tipotrns == "T")
                                {
                                    rgFile["TIPO_TRANS"] = "T";
                                }
                                if (tipotrns != "M" && tipotrns != "T")
                                {
                                    rgFile["TIPO_TRANS"] = "A";
                                }
                                if (fecha_arri != null && fecha_arri.ToString() != "")
                                {
                                    rgFile["EST_ARRIVE"] = fecha_arri;
                                    rgFile["EST_SAIL"] = fecha_arri;
                                }
                                else
                                {
                                    rgFile["EST_ARRIVE"] = Convert.ToDateTime("1900/01/01");
                                    rgFile["EST_SAIL"] = Convert.ToDateTime("1900/01/01");
                                }
                                rgFile["REAL_ARR"] = Convert.ToDateTime("1900/01/01");
                                rgFile["REAL_SAIL"] = Convert.ToDateTime("1900/01/01");
                                rgFile["PREALER"] = Convert.ToDateTime("1900/01/01");
                                if (clt != null)
                                {
                                    rgFile["CLT"] = clt.ToString().Trim().ToUpper().Replace("'", "");
                                }
                                else
                                {
                                    rgFile["CLT"] = "";
                                }
                                if (consignee != null)
                                {
                                    rgFile["CONSIG"] = consignee.ToString().Trim().ToUpper().Replace("'", "");
                                }
                                else
                                {
                                    rgFile["CONSIG"] = "";
                                }
                                if (cscarrier != null)
                                {
                                    rgFile["FWDAGREFER"] = cscarrier.ToString().Trim().ToUpper().Replace("'", "");
                                }
                                else
                                {
                                    rgFile["FWDAGREFER"] = "";
                                }
                                rgFile["OPER_CREA"] = "WEBEXCEL";

                                if (voyage != null)
                                {
                                    rgFile["VOYAGE"] = voyage.ToString().Trim().ToUpper();
                                }
                                else
                                {
                                    rgFile["VOYAGE"] = "";
                                }
                                if (vessel != null)
                                {
                                    rgFile["VESSEL"] = vessel.ToString().Trim().ToUpper();
                                }
                                else
                                {
                                    rgFile["VESSEL"] = "";
                                }
                                rgFile["CERRADO"] = 0;
                                rgFile["ANULADO"] = 0;
                                rgFile["FACTURA"] = 0;
                                rgFile["POF"] = "";
                                rgFile["POV"] = "";
                                if (hbl != null)
                                {
                                    rgFile["BL_HIJO"] = hbl.ToString().Trim().ToUpper();
                                }
                                else
                                {
                                    rgFile["BL_HIJO"] = "PORASIGNAR_" + Convert.ToString(consbl);
                                }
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
                                if (mbl != null)
                                {
                                    rgFile["BL_MASTER"] = mbl.ToString().Trim().ToUpper();
                                }
                                else
                                {
                                    rgFile["BL_MASTER"] = "";
                                }
                                rgFile["ENVIO_FACT"] = 0;
                                rgFile["FECH_ENVIO"] = DateTime.Now.Date;
                                rgFile["CONSOLIDADO"] = "";
                                rgFile["NOM_COLOAD"] = "";
                                if (!imp.ToString().Trim().Equals(string.Empty))
                                {
                                    if (imp.ToString().Trim().ToUpper().Substring(0, 2) == "IM" || imp.ToString().Trim().ToUpper().Substring(0, 2) == "DO")
                                    {
                                        rgFile["EXP_IMP"] = "I";
                                    }
                                    else
                                    {
                                        rgFile["EXP_IMP"] = "E";
                                    }
                                }
                                else
                                    rgFile["EXP_IMP"] = imp;
                                DTNegocio.Rows.Add(rgFile);
                                consec++;
                            }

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

                            DataRow[] wbl = DTBL.Select("BOOKING = '" + rg.Trim() + "'", "");
                            if (wbl.Length > 0)
                            {
                                string sqlUpdateCommand2 = "UPDATE BL SET BOOKING = 'XXX' + RTRIM(BOOKING)  WHERE BOOKING =  '" + rg.ToUpper().Trim() + "'";
                                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
                                {
                                    conn.Open();
                                    SqlCommand Sqlcommand1 = new SqlCommand(sqlUpdateCommand2, conn);
                                    Sqlcommand1.ExecuteNonQuery();
                                    conn.Close();
                                }

                                wbl[0].Delete();

                            }

                        }
                    }

                    //   **** fin verifica repetidos

                    DTBL.AcceptChanges();
                    DTNegocio.AcceptChanges();

                    Session["DTBL"] = DTBL;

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