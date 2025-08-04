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
    public partial class frmCargaDetFileExcel: System.Web.UI.Page
    {

        DataTable DTFile = new DataTable();
        DataTable DTDetFile = new DataTable();
        string empresa = "",numero;
        GeneralDAO genraldat = new GeneralDAO(); 
        

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));     
            numero= Convert.ToString(Request.QueryString["numero"]);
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
                                        bulkCopy.DestinationTableName = "DETCARGAF";
                                        bulkCopy.WriteToServer(DTFile);

                                        if (Session["DTDetFile"] != null)
                                        {
                                            DTDetFile = (DataTable)Session["DTDetFile"];
                                            bulkCopy.DestinationTableName = "DETCARGAF";
                                            bulkCopy.WriteToServer(DTDetFile);
                                        }
                                    }

                                    tr.Commit();
                                    Txtmessg.ForeColor = System.Drawing.Color.Green;
                                    Txtmessg.Text = "La información se grabó correctamente  !! ";

                                }
                                catch (Exception ex)
                                {
                                    string error = ex.Message;
                                    Session["DTBL"] = null;
                                    tr.Rollback();
                                    Txtmessg.Text = "Ocurrio el siguiente error: "+ error+" No se pudo cargar la información, Por favor verifique  !! ";
                                    connection.Close();
                                }
                            }
                            //foreach (DataRow rgcnt in DTFile.Rows)
                            //{
                            //    string sqlUpdateCommand = "EXEC Sp_ActualizaContenedores '" + rgcnt["BLS"].ToString().Trim() + "','" + rgcnt["IDEN"].ToString().Trim() + "','" + rgcnt["TYPO"].ToString().Trim() + "','" + rgcnt["TAMANO"].ToString().Trim() + "'";
                            //    SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                            //    Sqlcommand.ExecuteNonQuery();
                            //}
                            connection.Close();

                            

                        }
                    }
                    else
                    {

                        Txtmessg.ForeColor = System.Drawing.Color.Red;
                        Txtmessg.Text = "No hay datos para actualizar  !! ";
                    }
                    //if (File.Exists(ruta))
                    //{
                    //    File.Delete(ruta);
                    //}                 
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
                string sqlSelectCommand = "SELECT * FROM DETCARGAF WHERE 1=2";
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
                oCmd.CommandText = "SELECT * FROM [Hoja1$]";
                oCmd.Connection = oConn;
                oDa.SelectCommand = oCmd;
                oDa.Fill(DT_Excel);

                if (DT_Excel.Rows.Count > 0)
                {
                    var distinctMasterBL = (from row in DT_Excel.AsEnumerable()
                                           select row.Field<string>("CONTENEDOR")).Distinct();              // Agrupa y filtra por tercero la tabla
                    
                    foreach (var name in distinctMasterBL)
                    {
                        if (name != null && name != "")
                        {
                            DataRow[] rgcnt = DT_Excel.Select("[CONTENEDOR] = '" + name.Trim() + "'", "");

                            if (rgcnt.Length > 0)
                            {
                                DataSet DSwbl = new DataSet();
                                //DSwbl = genraldat.ConsultQuery("SELECT BLS,BL_ORIG,DESCRT,PESO_ORIG AS PQT,KG_CNTR,M3_CNTR,BLMASTER,BOOKING FROM BL WHERE BLMASTER = '" + name.Trim() + "'", empresa);
                                DSwbl = genraldat.ConsultQuery("SELECT NUMERO,NUM_ITEM FROM DETCARGAF WHERE NUMERO = '" + numero + "'", empresa);
                                if (DSwbl.Tables[0].Rows.Count > 0)
                                {
                                        DataSet DSdet = new DataSet();
                                        DSdet = genraldat.ConsultQuery("SELECT count(numero) cuantos FROM DETCARGAF WHERE NUMERO = '" + numero + "'", empresa);

                                    if (Convert.ToInt32(DSdet.Tables[0].Rows[0]["CUANTOS"]) == 0)
                                    {
                                        int nItems = Convert.ToInt32(DSdet.Tables[0].Rows[0]["CUANTOS"]);
                                        int nitem = nItems + 1;
                                        string wtipo = "";
                                        foreach (DataRow wrg in rgcnt)
                                        {
                                            if (wrg[7] != null && wrg[7].ToString().Trim() != "")
                                            {
                                                DataRow rg = DTDetcarga.NewRow();
                                                rg["DOCUMEN"] = "FL";
                                                rg["NUMERO"] = numero;
                                                rg["NUM_ITEM"] = nitem;
                                                rg["MRS"] = "N/M";
                                                rg["PQT"] = wrg["PAQUETES"];
                                                rg["DCP"] = wrg["DESCRIPCION"];
                                                rg["GRW"] = Convert.ToDecimal(wrg["PESO KG"]);
                                                rg["MSM"] = Convert.ToDecimal(wrg["VOLUMEN"]);
                                                rg["ESTC"] = wrg["MODALIDAD"];
                                                wtipo = wrg["C SUELTA"].ToString();
                                                switch (wtipo)
                                                {
                                                    case "SUELTA":
                                                        rg["FLAG"] = "1";
                                                        break;
                                                    case "CONTENERIZADA":
                                                        rg["FLAG"] = "2";
                                                        break;
                                                    case "GRANEL":
                                                        rg["FLAG"] = "3";
                                                        break;
                                                    case "MIXTA":
                                                        rg["FLAG"] = "4";
                                                        break;
                                                    case "POR SUS PROPIOS MEDIOS":
                                                        rg["FLAG"] = "5";
                                                        break;
                                                    case "GRANDES VOLUMENES":
                                                        rg["FLAG"] = "6";
                                                        break;
                                                    default:
                                                        rg["FLAG"] = "Error";
                                                        break;
                                                       
                                                }
                                                rg["IDEN"] = wrg["CONTENEDOR"];
                                                wtipo = wrg["TIPO CNTR"].ToString();
                                                switch (wtipo)
                                                {
                                                    case "Estandar":
                                                        rg["TYPO"] = "1";
                                                        break;
                                                    case "Destapado (open top)":
                                                        rg["TYPO"] = "3";
                                                        break;
                                                    case "Colapsable (collapsable)":
                                                        rg["TYPO"] = "4";
                                                        break;
                                                    case "Plataforma (platform)":
                                                        rg["TYPO"] = "5";
                                                        break;
                                                    case "Tanque (tank)":
                                                        rg["TYPO"] = "6";
                                                        break;
                                                    case "Granelero":
                                                        rg["TYPO"] = "7";
                                                        break;
                                                    case "Refrigerado (reefer)":
                                                        rg["TYPO"] = "8";
                                                        break;

                                                }
                                                rg["SHPOWND"] = wrg["SHP OWN"];
                                                rg["DESCRIP"] = wrg["DESCRIPCION"];
                                                wtipo = wrg["TIPOCARGA"].ToString();
                                                switch (wtipo)
                                                {
                                                    case "AEROSOL":
                                                        rg["TIPOCARGA"] = "AE";
                                                        break;
                                                    case "AMPOLLA":
                                                        rg["TIPOCARGA"] = "AM";
                                                        break;
                                                    case "BARRIL":
                                                        rg["TIPOCARGA"] = "BA";
                                                        break;
                                                    case "BOBINA":
                                                        rg["TIPOCARGA"] = "BB";
                                                        break;
                                                    case "MANOJO":
                                                        rg["TIPOCARGA"] = "BE";
                                                        break;
                                                    case "SACO":
                                                        rg["TIPOCARGA"] = "BG";
                                                        break;
                                                    case "HAZ":
                                                        rg["TIPOCARGA"] = "BH";
                                                        break;
                                                    case "CUBO":
                                                        rg["TIPOCARGA"] = "BJ";
                                                        break;
                                                    case "CESTA":
                                                        rg["TIPOCARGA"] = "BK";
                                                        break;
                                                    case "FARDO":
                                                        rg["TIPOCARGA"] = "BL";
                                                        break;
                                                    case "BARRA":
                                                        rg["TIPOCARGA"] = "BR";
                                                        break;
                                                    case "BOTELLA":
                                                        rg["TIPOCARGA"] = "BS";
                                                        break;
                                                    case "PIEZA":
                                                        rg["TIPOCARGA"] = "BT";
                                                        break;
                                                    case "COFRE":
                                                        rg["TIPOCARGA"] = "CF";
                                                        break;
                                                    case "JAULA":
                                                        rg["TIPOCARGA"] = "CG";
                                                        break;
                                                    case "ATAUD":
                                                        rg["TIPOCARGA"] = "CJ";
                                                        break;
                                                    case "ESPIRA":
                                                        rg["TIPOCARGA"] = "CL";
                                                        break;
                                                    case "CAJA":
                                                        rg["TIPOCARGA"] = "CS";
                                                        break;
                                                    case "CAJA DE CARTON":
                                                        rg["TIPOCARGA"] = "CT";
                                                        break;
                                                    case "CUBIERTA":
                                                        rg["TIPOCARGA"] = "CV";
                                                        break;
                                                    case "CILINDRO":
                                                        rg["TIPOCARGA"] = "CY";
                                                        break;
                                                    case "BIDON":
                                                        rg["TIPOCARGA"] = "DR";
                                                        break;
                                                    case "BANASTA PARA FRUTAS":
                                                        rg["TIPOCARGA"] = "FC";
                                                        break;
                                                    case "FRASCO":
                                                        rg["TIPOCARGA"] = "FL";
                                                        break;
                                                    case "ARMAZON":
                                                        rg["TIPOCARGA"] = "FR";
                                                        break;
                                                    case "VIGUETAS":
                                                        rg["TIPOCARGA"] = "GI";
                                                        break;
                                                    case "LINGOTE":
                                                        rg["TIPOCARGA"] = "IN";
                                                        break;
                                                    case "JARRO":
                                                        rg["TIPOCARGA"] = "JR";
                                                        break;
                                                    case "ESTERA":
                                                        rg["TIPOCARGA"] = "MT";
                                                        break;
                                                    case "SACO SIN EMBALAR, SIN ENVASAR":
                                                        rg["TIPOCARGA"] = "NE";
                                                        break;
                                                    case "RED":
                                                        rg["TIPOCARGA"] = "NT";
                                                        break;
                                                    case "PAQUETE":
                                                        rg["TIPOCARGA"] = "PC";
                                                        break;
                                                    case "CHAPA":
                                                        rg["TIPOCARGA"] = "PG";
                                                        break;
                                                    case "TUBO":
                                                        rg["TIPOCARGA"] = "PI";
                                                        break;
                                                    case "BULTO":
                                                        rg["TIPOCARGA"] = "PK";
                                                        break;
                                                    case "BOLSA":
                                                        rg["TIPOCARGA"] = "PO";
                                                        break;
                                                    case "BANDEJA":
                                                        rg["TIPOCARGA"] = "PU";
                                                        break;
                                                    case "VARILLA":
                                                        rg["TIPOCARGA"] = "RD";
                                                        break;
                                                    case "ANILLA":
                                                        rg["TIPOCARGA"] = "RG";
                                                        break;
                                                    case "CARRETE":
                                                        rg["TIPOCARGA"] = "RL";
                                                        break;
                                                    case "ROLLO":
                                                        rg["TIPOCARGA"] = "RO";
                                                        break;
                                                    case "HOJA":
                                                        rg["TIPOCARGA"] = "ST";
                                                        break;
                                                    case "MALETA":
                                                        rg["TIPOCARGA"] = "SU";
                                                        break;
                                                    case "LATA":
                                                        rg["TIPOCARGA"] = "TN";
                                                        break;
                                                    case "TONEL":
                                                        rg["TIPOCARGA"] = "TO";
                                                        break;
                                                    case "BAUL":
                                                        rg["TIPOCARGA"] = "TR";
                                                        break;
                                                    case "GRANEL, GAS(A 1301 mbar 15 c)":
                                                        rg["TIPOCARGA"] = "VG";
                                                        break;
                                                    case "GRANEL, LIQUIDO":
                                                        rg["TIPOCARGA"] = "VL";
                                                        break;
                                                    case "GRANEL, SOLIDO, PART. GRANDES (Nodulos)":
                                                        rg["TIPOCARGA"] = "VO";
                                                        break;
                                                    case "GRANEL, GAS LICUADO (temp/pres anormal)":
                                                        rg["TIPOCARGA"] = "VQ";
                                                        break;
                                                    case "GRANEL, SOLIDO, PART. GRANULAR (Granos)":
                                                        rg["TIPOCARGA"] = "VR";
                                                        break;
                                                    case "GRANEL, SOLIDO, PART. FINAS (polvos)":
                                                        rg["TIPOCARGA"] = "VY";
                                                        break;
                                                    case "GARRAFON":
                                                        rg["TIPOCARGA"] = "WB";
                                                        break;
                                                    case "OTROS EMBALAJES":
                                                        rg["TIPOCARGA"] = "YY";
                                                        break;
                                                    case "INDEFINIDO":
                                                        rg["TIPOCARGA"] = "99";
                                                        break;
                                                    case "Ampolla, protegida":
                                                        rg["TIPOCARGA"] = "AP";
                                                        break;
                                                    case "Atomizador":
                                                        rg["TIPOCARGA"] = "AT";
                                                        break;
                                                    case "Cajón de botellas, botellero":
                                                        rg["TIPOCARGA"] = "BC";
                                                        break;
                                                    case "Tabla":
                                                        rg["TIPOCARGA"] = "BD";
                                                        break;
                                                    case "Balón, sin proteger":
                                                        rg["TIPOCARGA"] = "60";
                                                        break;
                                                    case "Cubo (bin)":
                                                        rg["TIPOCARGA"] = "BI";
                                                        break;
                                                    case "Bala, sin comprimir                                                                                 ":
                                                        rg["TIPOCARGA"] = "62";
                                                        break;
                                                    case "Botella, sin proteger, cilíndrica":
                                                        rg["TIPOCARGA"] = "BO";
                                                        break;
                                                    case "Balón, protegido":
                                                        rg["TIPOCARGA"] = "BP";
                                                        break;
                                                    case "Botella, protegida, cilíndrica":
                                                        rg["TIPOCARGA"] = "BQ";
                                                        break;
                                                    case "Barrica (butt)":
                                                        rg["TIPOCARGA"] = "BU";
                                                        break;
                                                    case "Botella, protegida, bulbosa":
                                                        rg["TIPOCARGA"] = "BV";
                                                        break;
                                                    case "Caja (box)":
                                                        rg["TIPOCARGA"] = "BX";
                                                        break;
                                                    case "Tabla, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "BY";
                                                        break;
                                                    case "Barras, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "BZ";
                                                        break;
                                                    case "Lata, rectangular":
                                                        rg["TIPOCARGA"] = "CA";
                                                        break;
                                                    case "Cajón de cerveza":
                                                        rg["TIPOCARGA"] = "CB";
                                                        break;
                                                    case "Lechera":
                                                        rg["TIPOCARGA"] = "CC";
                                                        break;
                                                    case "Nasa":
                                                        rg["TIPOCARGA"] = "CE";
                                                        break;
                                                    case "Arcón":
                                                        rg["TIPOCARGA"] = "CH";
                                                        break;
                                                    case "Lata":
                                                        rg["TIPOCARGA"] = "CI";
                                                        break;
                                                    case "Cuba (cask)":
                                                        rg["TIPOCARGA"] = "CK";
                                                        break;
                                                    case "Garrafa, sin proteger":
                                                        rg["TIPOCARGA"] = "CO";
                                                        break;
                                                    case "Garrafa, protegida":
                                                        rg["TIPOCARGA"] = "CP";
                                                        break;
                                                    case "Cajón":
                                                        rg["TIPOCARGA"] = "CR";
                                                        break;
                                                    case "Lata, cilíndrica":
                                                        rg["TIPOCARGA"] = "CX";
                                                        break;
                                                    case "Lona":
                                                        rg["TIPOCARGA"] = "CZ";
                                                        break;
                                                    case "Damajuana, sin proteger":
                                                        rg["TIPOCARGA"] = "DJ";
                                                        break;
                                                    case "Damajuana, protegida":
                                                        rg["TIPOCARGA"] = "DP";
                                                        break;
                                                    case "Sobre":
                                                        rg["TIPOCARGA"] = "EN";
                                                        break;
                                                    case "Cajón armado":
                                                        rg["TIPOCARGA"] = "FD";
                                                        break;
                                                    case "Barrilito":
                                                        rg["TIPOCARGA"] = "FI";
                                                        break;
                                                    case "Pelicula plástica (filmpack)":
                                                        rg["TIPOCARGA"] = "FP";
                                                        break;
                                                    case "Bombona de gas":
                                                        rg["TIPOCARGA"] = "GB";
                                                        break;
                                                    case "Viga, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "GZ";
                                                        break;
                                                    case "Cuba (hogshead)":
                                                        rg["TIPOCARGA"] = "HG";
                                                        break;
                                                    case "Canasta":
                                                        rg["TIPOCARGA"] = "HR";
                                                        break;
                                                    case "Lingotes, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "IZ";
                                                        break;
                                                    case "Jerricán, rectangular":
                                                        rg["TIPOCARGA"] = "JC";
                                                        break;
                                                    case "Jarra (jug)":
                                                        rg["TIPOCARGA"] = "JG";
                                                        break;
                                                    case "Saco de yute":
                                                        rg["TIPOCARGA"] = "JT";
                                                        break;
                                                    case "Jerricán, cilindrico":
                                                        rg["TIPOCARGA"] = "JY";
                                                        break;
                                                    case "Barrilete (keg)":
                                                        rg["TIPOCARGA"] = "KG";
                                                        break;
                                                    case "Tronco":
                                                        rg["TIPOCARGA"] = "LG";
                                                        break;
                                                    case "Tronco, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "33";
                                                        break;
                                                    case "Bolsa de hojas superpuestas":
                                                        rg["TIPOCARGA"] = "MB";
                                                        break;
                                                    case "Cajón de leche":
                                                        rg["TIPOCARGA"] = "MC";
                                                        break;
                                                    case "Saco de paredes múltiples":
                                                        rg["TIPOCARGA"] = "MS";
                                                        break;
                                                    case "Caja de fósforos":
                                                        rg["TIPOCARGA"] = "MX";
                                                        break;
                                                    case "Caja-nido":
                                                        rg["TIPOCARGA"] = "NS";
                                                        break;
                                                    case "Cofre (footlocker)":
                                                        rg["TIPOCARGA"] = "OF";
                                                        break;
                                                    case "Cajetilla":
                                                        rg["TIPOCARGA"] = "PA";
                                                        break;
                                                    case "Cubeta (pail)":
                                                        rg["TIPOCARGA"] = "PL";
                                                        break;
                                                    case "Tablón":
                                                        rg["TIPOCARGA"] = "PN";
                                                        break;
                                                    case "Chapas, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "PY";
                                                        break;
                                                    case "Tablones, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "PZ";
                                                        break;
                                                    case "Saco de red (rednet)":
                                                        rg["TIPOCARGA"] = "RT";
                                                        break;
                                                    case "Varillas, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "RZ";
                                                        break;
                                                    case "Saco":
                                                        rg["TIPOCARGA"] = "SA";
                                                        break;
                                                    case "Cajón plano":
                                                        rg["TIPOCARGA"] = "SC";
                                                        break;
                                                    case "Bobina (spindle)":
                                                        rg["TIPOCARGA"] = "SD";
                                                        break;
                                                    case "Arcón marino":
                                                        rg["TIPOCARGA"] = "SE";
                                                        break;
                                                    case "Bolsita (sachet)":
                                                        rg["TIPOCARGA"] = "SH";
                                                        break;
                                                    case "Jaula abierta":
                                                        rg["TIPOCARGA"] = "SK";
                                                        break;
                                                    case "Lámina deslizadora (slipsheet)":
                                                        rg["TIPOCARGA"] = "SL";
                                                        break;
                                                    case "Lámina":
                                                        rg["TIPOCARGA"] = "SM";
                                                        break;
                                                    case "Pelicula termorretráctil":
                                                        rg["TIPOCARGA"] = "SW";
                                                        break;
                                                    case "Hojas, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "SZ";
                                                        break;
                                                    case "Cuba":
                                                        rg["TIPOCARGA"] = "TB";
                                                        break;
                                                    case "Cajón de té":
                                                        rg["TIPOCARGA"] = "TC";
                                                        break;
                                                    case "Tubo, plegable (tube, collapsible)":
                                                        rg["TIPOCARGA"] = "TD";
                                                        break;
                                                    case "Tanque, rectangular":
                                                        rg["TIPOCARGA"] = "TK";
                                                        break;
                                                    case "Fajos (truss)":
                                                        rg["TIPOCARGA"] = "TS";
                                                        break;
                                                    case "Tubo (tube)":
                                                        rg["TIPOCARGA"] = "TU";
                                                        break;
                                                    case "Tanque, cilindrico":
                                                        rg["TIPOCARGA"] = "TY";
                                                        break;
                                                    case "Tubos (tubes), en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "TZ";
                                                        break;
                                                    case "Tanque":
                                                        rg["TIPOCARGA"] = "TZ";
                                                        break;
                                                    case "Frasca":
                                                        rg["TIPOCARGA"] = "VI";
                                                        break;
                                                    case "Enavasado al vacío":
                                                        rg["TIPOCARGA"] = "VP";
                                                        break;

                                                }
                                                rg["IMO"] = wrg["IMO"];
                                                rg["COD_IMO"] = wrg["COD_IMO"];
                                                rg["UNDPESO"] = "";
                                                rg["UNDMEDID"] = "";
                                                rg["FLAG_REPOR"] = "";
                                                rg["PESO_ORIG"] = wrg["PESO_ORIG"];
                                                rg["MED_ORIG"] = wrg["MED_ORIG"];
                                                rg["SELLO"] = wrg["SELLO"];
                                                rg["PESONETO"] = wrg["PESO NETO"];
                                                wtipo = wrg["TAMANO CNTR"].ToString();
                                                switch (wtipo)
                                                {
                                                    case "20 PIES":
                                                        rg["CNTRSIZE"] = "1";
                                                        break;
                                                    case "HIGH CUBE":
                                                        rg["CNTRSIZE"] = "2";
                                                        break;
                                                    case "40 PIES":
                                                        rg["CNTRSIZE"] = "3";
                                                        break;
                                                    case "45 PIES":
                                                        rg["CNTRSIZE"] = "4";
                                                        break;

                                                }
                                                rg["CANT_CNTR"] = wrg["CANT_CNTR"];
                                                rg["BLOQUEAR"] = 0;
                                                DTDetcarga.Rows.Add(rg);

                                                //**************  Adicionar el detalle al file   *******************************

                                                nitem++;
                                            }
                                        }

                                    }
                                    else
                                    {
                                        int nItems = Convert.ToInt32(DSdet.Tables[0].Rows[0]["CUANTOS"]);
                                        int nitem = nItems + 1;
                                        string wtipo = "";
                                        foreach (DataRow wrg in rgcnt)
                                        {
                                            if (wrg[7] != null && wrg[7].ToString().Trim() != "")
                                            {
                                                DataRow rg = DTDetcarga.NewRow();
                                                rg["DOCUMEN"] = "FL";
                                                rg["NUMERO"] =numero;
                                                rg["NUM_ITEM"] = nitem;
                                                rg["MRS"] = "N/M";
                                                rg["PQT"] = wrg["PAQUETES"];
                                                rg["DCP"] = wrg["DESCRIPCION"];
                                                rg["GRW"] = Convert.ToDecimal(wrg["PESO KG"]);
                                                rg["MSM"] = Convert.ToDecimal(wrg["VOLUMEN"]);
                                                rg["ESTC"] = wrg["MODALIDAD"];                                               
                                                wtipo = wrg["C SUELTA"].ToString();
                                                switch (wtipo)
                                                {
                                                    case "SUELTA":
                                                        rg["FLAG"] = "1";
                                                        break;
                                                    case "CONTENERIZADA":
                                                        rg["FLAG"] = "2";
                                                        break;
                                                    case "GRANEL":
                                                        rg["FLAG"] = "3";
                                                        break;
                                                    case "MIXTA":
                                                        rg["FLAG"] = "4";
                                                        break;
                                                    case "POR SUS PROPIOS MEDIOS":
                                                        rg["FLAG"] = "5";
                                                        break;
                                                    case "GRANDES VOLUMENES":
                                                        rg["FLAG"] = "6";
                                                        break;
                                                    default:
                                                        rg["FLAG"] = "Error";
                                                        break;
                                                }
                                                rg["IDEN"] = wrg["CONTENEDOR"];
                                                wtipo = wrg["TIPO CNTR"].ToString();
                                                switch (wtipo)
                                                {
                                                    case "Estandar":
                                                        rg["TYPO"] = "1";
                                                        break;
                                                    case "Destapado (open top)":
                                                        rg["TYPO"] = "3";
                                                        break;
                                                    case "Colapsable (collapsable)":
                                                        rg["TYPO"] = "4";
                                                        break;
                                                    case "Plataforma (platform)":
                                                        rg["TYPO"] = "5";
                                                        break;
                                                    case "Tanque (tank)":
                                                        rg["TYPO"] = "6";
                                                        break;
                                                    case "Granelero":
                                                        rg["TYPO"] = "7";
                                                        break;
                                                    case "Refrigerado (reefer)":
                                                        rg["TYPO"] = "8";
                                                        break;

                                                }
                                                rg["SHPOWND"] = wrg["SHP OWN"];
                                                rg["DESCRIP"] = wrg["DESCRIPCION"];
                                                wtipo = wrg["TIPOCARGA"].ToString();
                                                switch (wtipo)
                                                {
                                                    case "AEROSOL":
                                                        rg["TIPOCARGA"] = "AE";
                                                        break;
                                                    case "AMPOLLA":
                                                        rg["TIPOCARGA"] = "AM";
                                                        break;
                                                    case "BARRIL":
                                                        rg["TIPOCARGA"] = "BA";
                                                        break;
                                                    case "BOBINA":
                                                        rg["TIPOCARGA"] = "BB";
                                                        break;
                                                    case "MANOJO":
                                                        rg["TIPOCARGA"] = "BE";
                                                        break;
                                                    case "SACO":
                                                        rg["TIPOCARGA"] = "BG";
                                                        break;
                                                    case "HAZ":
                                                        rg["TIPOCARGA"] = "BH";
                                                        break;
                                                    case "CUBO":
                                                        rg["TIPOCARGA"] = "BJ";
                                                        break;
                                                    case "CESTA":
                                                        rg["TIPOCARGA"] = "BK";
                                                        break;
                                                    case "FARDO":
                                                        rg["TIPOCARGA"] = "BL";
                                                        break;
                                                    case "BARRA":
                                                        rg["TIPOCARGA"] = "BR";
                                                        break;
                                                    case "BOTELLA":
                                                        rg["TIPOCARGA"] = "BS";
                                                        break;
                                                    case "PIEZA":
                                                        rg["TIPOCARGA"] = "BT";
                                                        break;
                                                    case "COFRE":
                                                        rg["TIPOCARGA"] = "CF";
                                                        break;
                                                    case "JAULA":
                                                        rg["TIPOCARGA"] = "CG";
                                                        break;
                                                    case "ATAUD":
                                                        rg["TIPOCARGA"] = "CJ";
                                                        break;
                                                    case "ESPIRA":
                                                        rg["TIPOCARGA"] = "CL";
                                                        break;
                                                    case "CAJA":
                                                        rg["TIPOCARGA"] = "CS";
                                                        break;
                                                    case "CAJA DE CARTON":
                                                        rg["TIPOCARGA"] = "CT";
                                                        break;
                                                    case "CUBIERTA":
                                                        rg["TIPOCARGA"] = "CV";
                                                        break;
                                                    case "CILINDRO":
                                                        rg["TIPOCARGA"] = "CY";
                                                        break;
                                                    case "BIDON":
                                                        rg["TIPOCARGA"] = "DR";
                                                        break;
                                                    case "BANASTA PARA FRUTAS":
                                                        rg["TIPOCARGA"] = "FC";
                                                        break;
                                                    case "FRASCO":
                                                        rg["TIPOCARGA"] = "FL";
                                                        break;
                                                    case "ARMAZON":
                                                        rg["TIPOCARGA"] = "FR";
                                                        break;
                                                    case "VIGUETAS":
                                                        rg["TIPOCARGA"] = "GI";
                                                        break;
                                                    case "LINGOTE":
                                                        rg["TIPOCARGA"] = "IN";
                                                        break;
                                                    case "JARRO":
                                                        rg["TIPOCARGA"] = "JR";
                                                        break;
                                                    case "ESTERA":
                                                        rg["TIPOCARGA"] = "MT";
                                                        break;
                                                    case "SACO SIN EMBALAR, SIN ENVASAR":
                                                        rg["TIPOCARGA"] = "NE";
                                                        break;
                                                    case "RED":
                                                        rg["TIPOCARGA"] = "NT";
                                                        break;
                                                    case "PAQUETE":
                                                        rg["TIPOCARGA"] = "PC";
                                                        break;
                                                    case "CHAPA":
                                                        rg["TIPOCARGA"] = "PG";
                                                        break;
                                                    case "TUBO":
                                                        rg["TIPOCARGA"] = "PI";
                                                        break;
                                                    case "BULTO":
                                                        rg["TIPOCARGA"] = "PK";
                                                        break;
                                                    case "BOLSA":
                                                        rg["TIPOCARGA"] = "PO";
                                                        break;
                                                    case "BANDEJA":
                                                        rg["TIPOCARGA"] = "PU";
                                                        break;
                                                    case "VARILLA":
                                                        rg["TIPOCARGA"] = "RD";
                                                        break;
                                                    case "ANILLA":
                                                        rg["TIPOCARGA"] = "RG";
                                                        break;
                                                    case "CARRETE":
                                                        rg["TIPOCARGA"] = "RL";
                                                        break;
                                                    case "ROLLO":
                                                        rg["TIPOCARGA"] = "RO";
                                                        break;
                                                    case "HOJA":
                                                        rg["TIPOCARGA"] = "ST";
                                                        break;
                                                    case "MALETA":
                                                        rg["TIPOCARGA"] = "SU";
                                                        break;
                                                    case "LATA":
                                                        rg["TIPOCARGA"] = "TN";
                                                        break;
                                                    case "TONEL":
                                                        rg["TIPOCARGA"] = "TO";
                                                        break;
                                                    case "BAUL":
                                                        rg["TIPOCARGA"] = "TR";
                                                        break;
                                                    case "GRANEL, GAS(A 1301 mbar 15 c)":
                                                        rg["TIPOCARGA"] = "VG";
                                                        break;
                                                    case "GRANEL, LIQUIDO":
                                                        rg["TIPOCARGA"] = "VL";
                                                        break;
                                                    case "GRANEL, SOLIDO, PART. GRANDES (Nodulos)":
                                                        rg["TIPOCARGA"] = "VO";
                                                        break;
                                                    case "GRANEL, GAS LICUADO (temp/pres anormal)":
                                                        rg["TIPOCARGA"] = "VQ";
                                                        break;
                                                    case "GRANEL, SOLIDO, PART. GRANULAR (Granos)":
                                                        rg["TIPOCARGA"] = "VR";
                                                        break;
                                                    case "GRANEL, SOLIDO, PART. FINAS (polvos)":
                                                        rg["TIPOCARGA"] = "VY";
                                                        break;
                                                    case "GARRAFON":
                                                        rg["TIPOCARGA"] = "WB";
                                                        break;
                                                    case "OTROS EMBALAJES":
                                                        rg["TIPOCARGA"] = "YY";
                                                        break;
                                                    case "INDEFINIDO":
                                                        rg["TIPOCARGA"] = "99";
                                                        break;
                                                    case "Ampolla, protegida":
                                                        rg["TIPOCARGA"] = "AP";
                                                        break;
                                                    case "Atomizador":
                                                        rg["TIPOCARGA"] = "AT";
                                                        break;
                                                    case "Cajón de botellas, botellero":
                                                        rg["TIPOCARGA"] = "BC";
                                                        break;
                                                    case "Tabla":
                                                        rg["TIPOCARGA"] = "BD";
                                                        break;
                                                    case "Balón, sin proteger":
                                                        rg["TIPOCARGA"] = "60";
                                                        break;
                                                    case "Cubo (bin)":
                                                        rg["TIPOCARGA"] = "BI";
                                                        break;
                                                    case "Bala, sin comprimir                                                                                 ":
                                                        rg["TIPOCARGA"] = "62";
                                                        break;
                                                    case "Botella, sin proteger, cilíndrica":
                                                        rg["TIPOCARGA"] = "BO";
                                                        break;
                                                    case "Balón, protegido":
                                                        rg["TIPOCARGA"] = "BP";
                                                        break;
                                                    case "Botella, protegida, cilíndrica":
                                                        rg["TIPOCARGA"] = "BQ";
                                                        break;
                                                    case "Barrica (butt)":
                                                        rg["TIPOCARGA"] = "BU";
                                                        break;
                                                    case "Botella, protegida, bulbosa":
                                                        rg["TIPOCARGA"] = "BV";
                                                        break;
                                                    case "Caja (box)":
                                                        rg["TIPOCARGA"] = "BX";
                                                        break;
                                                    case "Tabla, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "BY";
                                                        break;
                                                    case "Barras, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "BZ";
                                                        break;
                                                    case "Lata, rectangular":
                                                        rg["TIPOCARGA"] = "CA";
                                                        break;
                                                    case "Cajón de cerveza":
                                                        rg["TIPOCARGA"] = "CB";
                                                        break;
                                                    case "Lechera":
                                                        rg["TIPOCARGA"] = "CC";
                                                        break;
                                                    case "Nasa":
                                                        rg["TIPOCARGA"] = "CE";
                                                        break;
                                                    case "Arcón":
                                                        rg["TIPOCARGA"] = "CH";
                                                        break;
                                                    case "Lata":
                                                        rg["TIPOCARGA"] = "CI";
                                                        break;
                                                    case "Cuba (cask)":
                                                        rg["TIPOCARGA"] = "CK";
                                                        break;
                                                    case "Garrafa, sin proteger":
                                                        rg["TIPOCARGA"] = "CO";
                                                        break;
                                                    case "Garrafa, protegida":
                                                        rg["TIPOCARGA"] = "CP";
                                                        break;
                                                    case "Cajón":
                                                        rg["TIPOCARGA"] = "CR";
                                                        break;
                                                    case "Lata, cilíndrica":
                                                        rg["TIPOCARGA"] = "CX";
                                                        break;
                                                    case "Lona":
                                                        rg["TIPOCARGA"] = "CZ";
                                                        break;
                                                    case "Damajuana, sin proteger":
                                                        rg["TIPOCARGA"] = "DJ";
                                                        break;
                                                    case "Damajuana, protegida":
                                                        rg["TIPOCARGA"] = "DP";
                                                        break;
                                                    case "Sobre":
                                                        rg["TIPOCARGA"] = "EN";
                                                        break;
                                                    case "Cajón armado":
                                                        rg["TIPOCARGA"] = "FD";
                                                        break;
                                                    case "Barrilito":
                                                        rg["TIPOCARGA"] = "FI";
                                                        break;
                                                    case "Pelicula plástica (filmpack)":
                                                        rg["TIPOCARGA"] = "FP";
                                                        break;
                                                    case "Bombona de gas":
                                                        rg["TIPOCARGA"] = "GB";
                                                        break;
                                                    case "Viga, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "GZ";
                                                        break;
                                                    case "Cuba (hogshead)":
                                                        rg["TIPOCARGA"] = "HG";
                                                        break;
                                                    case "Canasta":
                                                        rg["TIPOCARGA"] = "HR";
                                                        break;
                                                    case "Lingotes, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "IZ";
                                                        break;
                                                    case "Jerricán, rectangular":
                                                        rg["TIPOCARGA"] = "JC";
                                                        break;
                                                    case "Jarra (jug)":
                                                        rg["TIPOCARGA"] = "JG";
                                                        break;
                                                    case "Saco de yute":
                                                        rg["TIPOCARGA"] = "JT";
                                                        break;
                                                    case "Jerricán, cilindrico":
                                                        rg["TIPOCARGA"] = "JY";
                                                        break;
                                                    case "Barrilete (keg)":
                                                        rg["TIPOCARGA"] = "KG";
                                                        break;
                                                    case "Tronco":
                                                        rg["TIPOCARGA"] = "LG";
                                                        break;
                                                    case "Tronco, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "33";
                                                        break;
                                                    case "Bolsa de hojas superpuestas":
                                                        rg["TIPOCARGA"] = "MB";
                                                        break;
                                                    case "Cajón de leche":
                                                        rg["TIPOCARGA"] = "MC";
                                                        break;
                                                    case "Saco de paredes múltiples":
                                                        rg["TIPOCARGA"] = "MS";
                                                        break;
                                                    case "Caja de fósforos":
                                                        rg["TIPOCARGA"] = "MX";
                                                        break;
                                                    case "Caja-nido":
                                                        rg["TIPOCARGA"] = "NS";
                                                        break;
                                                    case "Cofre (footlocker)":
                                                        rg["TIPOCARGA"] = "OF";
                                                        break;
                                                    case "Cajetilla":
                                                        rg["TIPOCARGA"] = "PA";
                                                        break;
                                                    case "Cubeta (pail)":
                                                        rg["TIPOCARGA"] = "PL";
                                                        break;
                                                    case "Tablón":
                                                        rg["TIPOCARGA"] = "PN";
                                                        break;
                                                    case "Chapas, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "PY";
                                                        break;
                                                    case "Tablones, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "PZ";
                                                        break;
                                                    case "Saco de red (rednet)":
                                                        rg["TIPOCARGA"] = "RT";
                                                        break;
                                                    case "Varillas, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "RZ";
                                                        break;
                                                    case "Saco":
                                                        rg["TIPOCARGA"] = "SA";
                                                        break;
                                                    case "Cajón plano":
                                                        rg["TIPOCARGA"] = "SC";
                                                        break;
                                                    case "Bobina (spindle)":
                                                        rg["TIPOCARGA"] = "SD";
                                                        break;
                                                    case "Arcón marino":
                                                        rg["TIPOCARGA"] = "SE";
                                                        break;
                                                    case "Bolsita (sachet)":
                                                        rg["TIPOCARGA"] = "SH";
                                                        break;
                                                    case "Jaula abierta":
                                                        rg["TIPOCARGA"] = "SK";
                                                        break;
                                                    case "Lámina deslizadora (slipsheet)":
                                                        rg["TIPOCARGA"] = "SL";
                                                        break;
                                                    case "Lámina":
                                                        rg["TIPOCARGA"] = "SM";
                                                        break;
                                                    case "Pelicula termorretráctil":
                                                        rg["TIPOCARGA"] = "SW";
                                                        break;
                                                    case "Hojas, en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "SZ";
                                                        break;
                                                    case "Cuba":
                                                        rg["TIPOCARGA"] = "TB";
                                                        break;
                                                    case "Cajón de té":
                                                        rg["TIPOCARGA"] = "TC";
                                                        break;
                                                    case "Tubo, plegable (tube, collapsible)":
                                                        rg["TIPOCARGA"] = "TD";
                                                        break;
                                                    case "Tanque, rectangular":
                                                        rg["TIPOCARGA"] = "TK";
                                                        break;
                                                    case "Fajos (truss)":
                                                        rg["TIPOCARGA"] = "TS";
                                                        break;
                                                    case "Tubo (tube)":
                                                        rg["TIPOCARGA"] = "TU";
                                                        break;
                                                    case "Tanque, cilindrico":
                                                        rg["TIPOCARGA"] = "TY";
                                                        break;
                                                    case "Tubos (tubes), en haz/atado/fajo":
                                                        rg["TIPOCARGA"] = "TZ";
                                                        break;
                                                    case "Tanque":
                                                        rg["TIPOCARGA"] = "TZ";
                                                        break;
                                                    case "Frasca":
                                                        rg["TIPOCARGA"] = "VI";
                                                        break;
                                                    case "Enavasado al vacío":
                                                        rg["TIPOCARGA"] = "VP";
                                                        break;

                                                }
                                                rg["IMO"] = wrg["IMO"];
                                                rg["COD_IMO"] = wrg["COD_IMO"];                                               
                                                rg["UNDPESO"] = "";
                                                rg["UNDMEDID"] = "";
                                                rg["FLAG_REPOR"] = "";
                                                rg["PESO_ORIG"] = wrg["PESO_ORIG"];
                                                rg["MED_ORIG"] = wrg["MED_ORIG"];
                                                rg["SELLO"] = wrg["SELLO"];
                                                rg["PESONETO"] = wrg["PESO NETO"];
                                                wtipo = wrg["TAMANO CNTR"].ToString();
                                                switch (wtipo)
                                                {
                                                    case "20 PIES":
                                                        rg["CNTRSIZE"] = "1";
                                                        break;
                                                    case "HIGH CUBE":
                                                        rg["CNTRSIZE"] = "2";
                                                        break;
                                                    case "40 PIES":
                                                        rg["CNTRSIZE"] = "3";
                                                        break;
                                                    case "45 PIES":
                                                        rg["CNTRSIZE"] = "4";
                                                        break;

                                                }
                                                rg["CANT_CNTR"] = wrg["CANT_CNTR"];
                                                rg["BLOQUEAR"] = 0;
                                                DTDetcarga.Rows.Add(rg);

                                                //**************  Adicionar el detalle al file   *******************************

                                                nitem++;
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