using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;

namespace GrupoCargo.ModLogi
{
    public partial class frmCargaContenedor : System.Web.UI.Page
    {

        DataTable DTFile = new DataTable();
        DataTable DTDetFile = new DataTable();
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

                    string filename = Path.GetFileName(FileUploadControl.FileName);
                    string ruta = Server.MapPath("~/") + ConfigurationManager.AppSettings["RutaArchivosExcel"] + filename;

                    if (File.Exists(ruta))
                    {
                        File.Delete(ruta);
                    }

                    FileUploadControl.SaveAs(Server.MapPath("~/") + ConfigurationManager.AppSettings["RutaArchivosExcel"] + filename);
                    DTFile = ObtenerExcel(ruta);
                    if (DTFile.Rows.Count > 0)
                    {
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
                                        bulkCopy.DestinationTableName = "DETCARGA";
                                        bulkCopy.WriteToServer(DTFile);

                                        if (Session["DTDetFile"] != null)
                                        {
                                            DTDetFile = (DataTable)Session["DTDetFile"];
                                            bulkCopy.DestinationTableName = "DETCARGAF";
                                            bulkCopy.WriteToServer(DTDetFile);
                                        }
                                    }

                                    tr.Commit();
  
                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                    Session["DTBL"] = null;
                                    tr.Rollback();
                                    connection.Close();
                                }
                            }

                            foreach (DataRow rgcnt in DTFile.Rows)
                            {
                                string sqlUpdateCommand = "EXEC Sp_ActualizaContenedores '" + rgcnt["BLS"].ToString().Trim() + "','" + rgcnt["IDEN"].ToString().Trim() + "','" + rgcnt["TYPO"].ToString().Trim() + "','" + rgcnt["TAMANO"].ToString().Trim() + "'";
                                SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                                Sqlcommand.ExecuteNonQuery();
                            }

                            connection.Close();

                            Txtmessg.ForeColor = System.Drawing.Color.Green;
                            Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";

                        }
                    }
                    else
                    {

                        Txtmessg.ForeColor = System.Drawing.Color.Red;
                        Txtmessg.Text = "NO HAY DATOS PARA ACTUALIZAR  !! ";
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
            DataTable DTDetcarga = new DataTable();

            if (ruta.Length > 0)
            {
                string sqlSelectCommand = "SELECT * FROM DETCARGA WHERE 1=2";
                SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                adapter.Fill(DTDetcarga);

                sqlSelectCommand = "SELECT * FROM DETCARGAF WHERE 1=2";
                adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                adapter.Fill(DTDetFile);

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
                oCmd.CommandText = "SELECT * FROM [Sheet1$]";
                oCmd.Connection = oConn;
                oDa.SelectCommand = oCmd;
                oDa.Fill(DT_Excel);

                if (DT_Excel.Rows.Count > 0)
                {
                    var distinctMasterBL = (from row in DT_Excel.AsEnumerable()
                                           select row.Field<string>("MASTER REF")).Distinct();               // Agrupa y filtra por tercero la tabla
                    
                    foreach (var name in distinctMasterBL)
                    {
                        if (name != null && name != "")
                        {
                            DataRow[] rgcnt = DT_Excel.Select("[MASTER REF] = '" + name.Trim() + "'", "");

                            if (rgcnt.Length > 0)
                            {
                                DataSet DSwbl = new DataSet();
                                DSwbl = genraldat.ConsultQuery("SELECT BLS,BL_ORIG,DESCRT,PESO_ORIG AS PQT,KG_CNTR,M3_CNTR,BLMASTER,BOOKING FROM BL WHERE BLMASTER = '" + name.Trim() + "'", empresa);
                                if (DSwbl.Tables[0].Rows.Count > 0)
                                {
                                    foreach (DataRow rbl in DSwbl.Tables[0].Rows)
                                    {
                                        DataSet DSdet = new DataSet();
                                        DSdet = genraldat.ConsultQuery("SELECT count(bls) cuantos FROM DETCARGA WHERE BLS = '" + rbl["BLS"].ToString().Trim() + "'", empresa);

                                        if (Convert.ToInt32(DSdet.Tables[0].Rows[0]["CUANTOS"]) == 0)
                                        {
                                            int nitem = 1;
                                            int witem = 1;
                                            string wtipo = "";
                                            string wtam = "";
                                            foreach (DataRow wrg in rgcnt)
                                            {
                                                if (wrg[7] != null && wrg[7].ToString().Trim() != "")
                                                {
                                                    if (wrg[7].ToString().Trim().Length == 11)
                                                    {
                                                        wtipo = wrg[8].ToString().Trim().Substring(2, 2);
                                                        wtam = wrg[8].ToString().Trim().Substring(0, 2);

                                                        DataRow rg = DTDetcarga.NewRow();
                                                        rg["TDC"] = "BL";
                                                        rg["BLS"] = rbl["BLS"].ToString().Trim();
                                                        rg["NUM_ITEM"] = nitem;
                                                        rg["MRS"] = "N/M";

                                                        if (rgcnt.Length == 1)
                                                        {
                                                            rg["PQT"] = Convert.ToDecimal(rbl["PQT"]);
                                                            rg["GRW"] = Convert.ToDecimal(rbl["KG_CNTR"]);
                                                            rg["MSM"] = Convert.ToDecimal(rbl["M3_CNTR"]);
                                                        }
                                                        else
                                                        {
                                                            rg["PQT"] = 0;
                                                            rg["GRW"] = 0;
                                                            rg["MSM"] = 0;
                                                        }

                                                        rg["DCP"] = rbl["DESCRT"].ToString().Trim();
                                                        rg["ESTC"] = "FCL/FCL";
                                                        rg["FLAG"] = "2";
                                                        rg["IDEN"] = wrg[7].ToString().Trim();

                                                        switch (wtipo)
                                                        {
                                                            case "HC":
                                                                rg["TYPO"] = "1";
                                                                rg["TAMANO"] = "2";
                                                                break;
                                                            case "RE":
                                                                rg["TYPO"] = "8";
                                                                break;
                                                            case "GP":
                                                                rg["TYPO"] = "1";
                                                                break;
                                                            case "TK":
                                                                rg["TYPO"] = "6";
                                                                break;
                                                            case "OT":
                                                                rg["TYPO"] = "3";
                                                                break;
                                                            case "BB":
                                                                rg["TYPO"] = "5";
                                                                break;
                                                            case "GR":
                                                                rg["TYPO"] = "7";
                                                                break;
                                                        }

                                                        if (wtipo != "HC")
                                                        {
                                                            switch (wtam)
                                                            {
                                                                case "20":
                                                                    rg["TAMANO"] = "1";
                                                                    break;
                                                                case "40":
                                                                    rg["TAMANO"] = "3";
                                                                    break;
                                                                case "45":
                                                                    rg["TAMANO"] = "4";
                                                                    break;
                                                            }
                                                        }

                                                        rg["SHPOWND"] = "N";
                                                        if (rbl["DESCRT"].ToString().Trim().Length > 30)
                                                        {
                                                            rg["DESCRIP"] = rbl["DESCRT"].ToString().Trim().Substring(0, 29);
                                                        }
                                                        else
                                                        {
                                                            rg["DESCRIP"] = rbl["DESCRT"].ToString().Trim();
                                                        }
                                                        rg["TIPOCARGA"] = "";
                                                        rg["IMO"] = "N";
                                                        rg["COD_IMO"] = 0;
                                                        rg["UNDPESO"] = "";
                                                        rg["UNDMEDID"] = "";
                                                        rg["FLAG_REPOR"] = "";
                                                        rg["PESO_ORIG"] = 0;
                                                        rg["MED_ORIG"] = 0;
                                                        rg["SELLO"] = "";
                                                        rg["PESONETO"] = 0;
                                                        rg["BLOQUEAR"] = 0;

                                                        DTDetcarga.Rows.Add(rg);

                                                        //**************  Adicionar el detalle al file   *******************************
 
                                                        nitem++;
                                                    }
                                                }
                                            }

                                            if (rbl["BL_ORIG"].ToString().Trim() != rbl["BLMASTER"].ToString().Trim())
                                            {
                                                DataSet DSwF = new DataSet();
                                                DSwF = genraldat.ConsultQuery("SELECT F.DOCUMEN,F.NUMERO,F.BL_HIJO FROM FILECAB F WHERE F.CODIGO = '" + rbl["BOOKING"].ToString().Trim() + "' AND F.NUMERO NOT IN(SELECT D.NUMERO FROM DETCARGAF D WHERE F.NUMERO = D.NUMERO)", empresa);
                                                if (DSwF.Tables[0].Rows.Count > 0)
                                                {
                                                    foreach (DataRow wrg in rgcnt)
                                                    {
                                                        if (wrg[7] != null && wrg[7].ToString().Trim() != "")
                                                        {
                                                            if (wrg[7].ToString().Trim().Length == 11)
                                                            {
                                                                wtipo = wrg[8].ToString().Trim().Substring(2, 2);
                                                                wtam = wrg[8].ToString().Trim().Substring(0, 2);
                                                                DataRow rgf = DTDetFile.NewRow();
                                                                rgf["DOCUMEN"] = "FL";
                                                                rgf["NUMERO"] = DSwF.Tables[0].Rows[0]["NUMERO"].ToString().Trim();
                                                                rgf["NUM_ITEM"] = witem;
                                                                rgf["MRS"] = "N/M";

                                                                if (rgcnt.Length == 1)
                                                                {
                                                                    rgf["PQT"] = Convert.ToDecimal(rbl["PQT"]);
                                                                    rgf["GRW"] = Convert.ToDecimal(rbl["KG_CNTR"]);
                                                                    rgf["MSM"] = Convert.ToDecimal(rbl["M3_CNTR"]);
                                                                }
                                                                else
                                                                {
                                                                    rgf["PQT"] = 0;
                                                                    rgf["GRW"] = 0;
                                                                    rgf["MSM"] = 0;
                                                                }

                                                                rgf["DCP"] = rbl["DESCRT"].ToString().Trim();
                                                                rgf["ESTC"] = "FCL/FCL";
                                                                rgf["FLAG"] = "2";
                                                                rgf["IDEN"] = wrg[7].ToString().Trim();

                                                                switch (wtipo)
                                                                {
                                                                    case "HC":
                                                                        rgf["TYPO"] = "1";
                                                                        rgf["CNTRSIZE"] = "2";
                                                                        break;
                                                                    case "RE":
                                                                        rgf["TYPO"] = "8";
                                                                        break;
                                                                    case "GP":
                                                                        rgf["TYPO"] = "1";
                                                                        break;
                                                                    case "TK":
                                                                        rgf["TYPO"] = "6";
                                                                        break;
                                                                    case "OT":
                                                                        rgf["TYPO"] = "3";
                                                                        break;
                                                                    case "BB":
                                                                        rgf["TYPO"] = "5";
                                                                        break;
                                                                    case "GR":
                                                                        rgf["TYPO"] = "7";
                                                                        break;
                                                                }

                                                                if (wtipo != "HC")
                                                                {
                                                                    switch (wtam)
                                                                    {
                                                                        case "20":
                                                                            rgf["CNTRSIZE"] = "1";
                                                                            break;
                                                                        case "40":
                                                                            rgf["CNTRSIZE"] = "3";
                                                                            break;
                                                                        case "45":
                                                                            rgf["CNTRSIZE"] = "4";
                                                                            break;
                                                                    }
                                                                }

                                                                rgf["SHPOWND"] = "N";
                                                                if (rbl["DESCRT"].ToString().Trim().Length > 30)
                                                                {
                                                                    rgf["DESCRIP"] = rbl["DESCRT"].ToString().Trim().Substring(0, 29);
                                                                }
                                                                else
                                                                {
                                                                    rgf["DESCRIP"] = rbl["DESCRT"].ToString().Trim();
                                                                }
                                                                rgf["TIPOCARGA"] = "";
                                                                rgf["IMO"] = "N";
                                                                rgf["COD_IMO"] = 0;
                                                                rgf["UNDPESO"] = "";
                                                                rgf["UNDMEDID"] = "";
                                                                rgf["FLAG_REPOR"] = "";
                                                                rgf["PESO_ORIG"] = 0;
                                                                rgf["MED_ORIG"] = 0;
                                                                rgf["SELLO"] = "";
                                                                rgf["PESONETO"] = 0;
                                                                rgf["CANT_CNTR"] = 1;
                                                                rgf["BLOQUEAR"] = 0;

                                                                DTDetFile.Rows.Add(rgf);

                                                                witem++;
                                                            }
                                                        }
                                                    }
                                                }

                                            }
                                        }
                                    }
                                }
                            }

                        }
                    }
                    Session["DTDetFile"] = DTDetFile;

                    RdDetalle.DataSource = DT_Excel;
                    RdDetalle.DataBind();

                    return DTDetcarga;
                }
                else
                {
                    return DTDetcarga;
                }
            }
            else
            {
                return DTDetcarga;
            }
        }
    }
}