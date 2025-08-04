//using ClosedXML.Excel;
using Fam.Entidades;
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
    public partial class frmCargaTarifas : System.Web.UI.Page
    {
        
        DataTable DtArchTarifas = new DataTable();
        DataTable TarifasLCL = new DataTable();
        DataTable DtTarifasValidas = new DataTable();
        string empresa = "";
        GeneralDAO genraldat = new GeneralDAO();
        bool estructura = true;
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
                    DtArchTarifas.Clear();
                    DtArchTarifas = new DataTable();

                    DataTable DTsaveFile = new DataTable();
                    DataTable DTsaveBL = new DataTable();

                    string filename = Path.GetFileName(FileUploadControl.FileName);
                    string ruta = Server.MapPath("~/") + ConfigurationManager.AppSettings["RutaArchivosExcel"] + filename;

                    if (File.Exists(ruta))
                    {
                        File.Delete(ruta);
                    }

                    FileUploadControl.SaveAs(Server.MapPath("~/") + ConfigurationManager.AppSettings["RutaArchivosExcel"] + filename);

                    if (RbOption.Items[6].Selected == true)
                    {
                        DtArchTarifas = ObtenerExcel_Adicionales(ruta);
                    }

                    if (RbOption.Items[7].Selected == true)
                    {
                        DtArchTarifas = ObtenerExcel_Cargos_ORIGEN_DESTINO(ruta);
                    }

                    if (RbOption.Items[7].Selected == false && RbOption.Items[6].Selected == false && RbOption.Items[8].Selected == false)
                    {
                        DtArchTarifas = ObtenerExcel(ruta);
                    }

                    if (RbOption.Items[8].Selected == true)
                    {
                        DtArchTarifas = ObtenerExcel_Cargos_ZIPCODE(ruta);
                    }

                    if (estructura)
                    {

                        if (DtArchTarifas.Rows.Count > 0)
                        {
                            //*****  GRABAR INFORMACION
                            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
                            {
                                connection.Open();
                                using (SqlTransaction tr = connection.BeginTransaction(IsolationLevel.Serializable))
                                {
                                    if (RbOption.Items[1].Selected == true || RbOption.Items[8].Selected == true)     //  Tarifas Maritimo
                                    {
                                        try
                                        {

                                            //genraldat.LimpiarTabla("Tarifas_Agentes", empresa);
                                            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                            {

                                                if (DtArchTarifas.Rows.Count > 0)
                                                {
                                                    bulkCopy.DestinationTableName = "VALOR_MT_NEW";
                                                    bulkCopy.WriteToServer(DtArchTarifas);
                                                }

                                            }

                                            tr.Commit();
                                            connection.Close();
                                            
                                            Txtmessg.ForeColor = System.Drawing.Color.Green;
                                            //genraldat.ConsultQuery($"EXEC Inserta_tarifas_MT", empresa);
                                            Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";

                                        }
                                        catch (Exception ex)
                                        {
                                            string error = ex.Message;
                                            Txtmessg.ForeColor = System.Drawing.Color.Red;
                                            Txtmessg.Text = $"ERROR AL GRABAR LA INFORMACIÓN: {error}";
                                            
                                            tr.Rollback();
                                            connection.Close();
                                        }
                                    }

                                    if (RbOption.Items[0].Selected == true)     //  Tarifas Aereo
                                    {
                                        try
                                        {

                                            genraldat.LimpiarTabla("Tarifas_Agentes_Aereo", empresa);
                                            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                            {

                                                if (DtArchTarifas.Rows.Count > 0)
                                                {
                                                    bulkCopy.DestinationTableName = "Tarifas_Agentes_Aereo";
                                                    bulkCopy.WriteToServer(DtArchTarifas);
                                                }

                                            }

                                            tr.Commit();
                                            connection.Close();
                                            
                                            Txtmessg.ForeColor = System.Drawing.Color.Green;
                                            genraldat.ConsultQuery($"EXEC Inserta_tarifas_AT", empresa);
                                            Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";

                                        }
                                        catch (Exception ex)
                                        {
                                            string error = ex.Message;
                                            Txtmessg.ForeColor = System.Drawing.Color.Red;
                                            Txtmessg.Text = $"ERROR AL GRABAR LA INFORMACIÓN: {error}";
                                            
                                            tr.Rollback();
                                            connection.Close();
                                        }
                                    }


                                    if (RbOption.Items[2].Selected == true)     //  Tarifas Maritimo LCL
                                    {
                                        try
                                        {
                                            if (Session["TarifasLCL"] != null)
                                            {
                                                TarifasLCL = ((DataTable)Session["TarifasLCL"]);
                                            }
                                            if (TarifasLCL.Rows.Count > 0)
                                            {
                                                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                                {

                                                    if (DtArchTarifas.Rows.Count > 0)
                                                    {
                                                        bulkCopy.DestinationTableName = "TARIFAS_LCL";
                                                        bulkCopy.WriteToServer(TarifasLCL);
                                                    }

                                                }

                                                tr.Commit();
                                                connection.Close();
                                                
                                                Txtmessg.ForeColor = System.Drawing.Color.Green;
                                                Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            string error = ex.Message;
                                            Txtmessg.ForeColor = System.Drawing.Color.Red;
                                            Txtmessg.Text = $"ERROR AL GRABAR LA INFORMACIÓN: {error}";
                                            
                                            tr.Rollback();
                                            connection.Close();
                                        }
                                    }

                                    if (RbOption.Items[4].Selected == true)     //  Tarifas SEGURO
                                    {
                                        try
                                        {
                                            if (DtArchTarifas.Rows.Count > 0)
                                            {
                                                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                                {
                                                    bulkCopy.DestinationTableName = "TARIFA_SEGURO";
                                                    bulkCopy.WriteToServer(DtArchTarifas);
                                                }

                                                tr.Commit();
                                                connection.Close();
                                                
                                                Txtmessg.ForeColor = System.Drawing.Color.Green;
                                                Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            string error = ex.Message;
                                            Txtmessg.ForeColor = System.Drawing.Color.Red;
                                            Txtmessg.Text = $"ERROR AL GRABAR LA INFORMACIÓN: {error}";
                                            
                                            tr.Rollback();
                                            connection.Close();
                                        }
                                    }

                                    if (RbOption.Items[5].Selected == true)     //  Tarifas ADUANA
                                    {
                                        try
                                        {
                                            if (DtArchTarifas.Rows.Count > 0)
                                            {
                                                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                                {
                                                    bulkCopy.DestinationTableName = "TARIFA_ADUANA";
                                                    bulkCopy.WriteToServer(DtArchTarifas);
                                                }

                                                tr.Commit();
                                                connection.Close();

                                                Txtmessg.ForeColor = System.Drawing.Color.Green;
                                                Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            string error = ex.Message;
                                            Txtmessg.ForeColor = System.Drawing.Color.Red;
                                            Txtmessg.Text = $"ERROR AL GRABAR LA INFORMACIÓN: {error}";

                                            tr.Rollback();
                                            connection.Close();
                                        }
                                    }

                                    if (RbOption.Items[3].Selected == true)     //  Tarifas TERRESTRES
                                    {
                                        try
                                        {
                                            if (DtArchTarifas.Rows.Count > 0)
                                            {
                                                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                                {
                                                    bulkCopy.DestinationTableName = "VALOR_TT";
                                                    bulkCopy.WriteToServer(DtArchTarifas);
                                                }

                                                tr.Commit();
                                                connection.Close();

                                                Txtmessg.ForeColor = System.Drawing.Color.Green;
                                                Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            string error = ex.Message;
                                            Txtmessg.ForeColor = System.Drawing.Color.Red;
                                            Txtmessg.Text = $"ERROR AL GRABAR LA INFORMACIÓN: {error}";

                                            tr.Rollback();
                                            connection.Close();
                                        }
                                    }

                                    if (RbOption.Items[6].Selected == true)     //  Tarifas Cargos Adicionales
                                    {
                                        try
                                        {
                                            if (DtArchTarifas.Rows.Count > 0)
                                            {
                                                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                                {
                                                    bulkCopy.DestinationTableName = "TARIFA_ADICIONALES";
                                                    bulkCopy.WriteToServer(DtArchTarifas);
                                                }

                                                tr.Commit();
                                                connection.Close();

                                                Txtmessg.ForeColor = System.Drawing.Color.Green;
                                                Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            string error = ex.Message;
                                            Txtmessg.ForeColor = System.Drawing.Color.Red;
                                            Txtmessg.Text = $"ERROR AL GRABAR LA INFORMACIÓN: {error}";

                                            tr.Rollback();
                                            connection.Close();
                                        }
                                    }
                                    if (RbOption.Items[7].Selected == true)     //  Tarifas Cargos Adicionales
                                    {
                                        try
                                        {
                                            if (DtArchTarifas.Rows.Count > 0)
                                            {
                                                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tr))
                                                {
                                                    bulkCopy.DestinationTableName = "TARIFA_ADICIONALES";
                                                    bulkCopy.WriteToServer(DtArchTarifas);
                                                }

                                                tr.Commit();
                                                connection.Close();

                                                Txtmessg.ForeColor = System.Drawing.Color.Green;
                                                Txtmessg.Text = "LA INFORMACION SE GRABO CORRECTAMENTE  !! ";
                                            }

                                        }
                                        catch (Exception ex)
                                        {
                                            string error = ex.Message;
                                            Txtmessg.ForeColor = System.Drawing.Color.Red;
                                            Txtmessg.Text = $"ERROR AL GRABAR LA INFORMACIÓN: {error}";

                                            tr.Rollback();
                                            connection.Close();
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        estructura = true;
                        Txtmessg.ForeColor = System.Drawing.Color.Red;
                        Txtmessg.Text = $"LA ESTRUCTURA DEL ARCHIVO NO ES CORRECTA";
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

        protected decimal ConvertNum(string num)
        {
            decimal numero=0;
            try
            {
                numero = Convert.ToDecimal(num.Trim());
            }
            catch(Exception)
            {
                numero = 0;
            }
            return numero;
        }

        protected string ConvertDate(string fecha)
        {
            string date1 = string.Empty;
            try
            {
                DateTime result;
                fecha = fecha.Replace("/", "-");
                if (DateTime.TryParseExact(fecha, "M-d-yyyy", null, System.Globalization.DateTimeStyles.None, out result))
                {
                    fecha = result.ToString("dd-MM-yyyy");
                }
                date1 = Convert.ToDateTime(fecha).ToString("dd-MM-yyyy").Trim();
            }
            catch (Exception ex)
            {
                date1 = string.Empty;
            }
            return date1;
        }

        DataTable ObtenerExcel(string ruta)
        {
            DataTable DT_Excel = new DataTable();
            DataTable DTNegocio = new DataTable();
            GeneralEntid.UsuarioDTO persona = (GeneralEntid.UsuarioDTO)Session["Persona"];
            SqlCommand sqlcomando;
            SqlConnection conn = new SqlConnection();
            string sqlSelectCommand = "";
            string numeroctOTM = "", numeroctDTA = "", numeroctURB = "", numeroctNAC = "", cadena="";
            DateTime fechaTrue = DateTime.Today;
            
            string numeroct = "";
            int cuenta = 1;

            if (ruta.Length > 0)
            {
                if (RbOption.Items[1].Selected == true)     //  Tarifas Maritimo FCL
                {
                    sqlSelectCommand = "SELECT * FROM VALOR_MT_NEW WHERE 1=2";
                    DTNegocio = genraldat.ConsultQueryDT(sqlSelectCommand, empresa);
                    string Comando = "EXEC Sp_Devuelve_CodigoTarifa 'FCL'";
                    DataTable dtConsec = new DataTable();
                    dtConsec = GetData(Comando);
                    numeroct = "FCL" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');
                }
                if (RbOption.Items[0].Selected == true)     //  Tarifas AEREO
                {
                    sqlSelectCommand = "SELECT * FROM Tarifas_Agentes_Aereo WHERE 1=2";
                    DTNegocio = genraldat.ConsultQueryDT(sqlSelectCommand, empresa);
                }

                if (RbOption.Items[2].Selected == true)     //  Tarifas Maritimo LCL
                {
                    sqlSelectCommand = "SELECT * FROM TARIFAS_LCL WHERE 1=2";
                    DTNegocio = genraldat.ConsultQueryDT(sqlSelectCommand, empresa);
                    string Comando = "EXEC Sp_Devuelve_CodigoTarifa 'LCL'";
                    DataTable dtConsec = new DataTable();
                    dtConsec = GetData(Comando);
                    numeroct = "LCL" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');
                    Comando = "SELECT * FROM TARIFAS_LCL WHERE 1=2";
                    TarifasLCL = GetData(Comando);
                }
                if (RbOption.Items[4].Selected == true)     //  Tarifas Maritimo SEGURO
                {
                    sqlSelectCommand = "SELECT * FROM TARIFA_SEGURO WHERE 1=2";
                    DTNegocio = genraldat.ConsultQueryDT(sqlSelectCommand, empresa);
                    string Comando = "EXEC Sp_Devuelve_CodigoTarifa 'SEGURO'";
                    DataTable dtConsec = new DataTable();
                    dtConsec = GetData(Comando);
                    numeroct = "INS" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');
                    Comando = "SELECT * FROM TARIFA_SEGURO WHERE 1=2";
                    TarifasLCL = GetData(Comando);

                    DateTime lafecha = DateTime.Today.AddDays(-1);
                    string Adufecha = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');

                    sqlSelectCommand = "UPDATE TARIFA_SEGURO SET F_VALIDA='" + Adufecha + "' WHERE F_VALIDA>=GETDATE()";
                    conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    conn.Open();
                    sqlcomando = new SqlCommand(sqlSelectCommand, conn);
                    sqlcomando.ExecuteNonQuery();
                    conn.Close();
                }

                if (RbOption.Items[5].Selected == true)     //  Tarifas Maritimo ADUANA
                {
                    sqlSelectCommand = "SELECT * FROM TARIFA_ADUANA WHERE 1=2";
                    DTNegocio = genraldat.ConsultQueryDT(sqlSelectCommand, empresa);
                    string Comando = "EXEC Sp_Devuelve_CodigoTarifa 'ADUANA'";
                    DataTable dtConsec = new DataTable();
                    dtConsec = GetData(Comando);
                    numeroct = "CUS" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');
                    Comando = "SELECT * FROM TARIFA_ADUANA WHERE 1=2";
                    TarifasLCL = GetData(Comando);

                    DateTime lafecha = DateTime.Today.AddDays(-1);
                    string Adufecha = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');

                    sqlSelectCommand = "UPDATE TARIFA_ADUANA SET F_VALIDA='" + Adufecha + "' WHERE F_VALIDA>=GETDATE()";
                    conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                    conn.Open();
                    sqlcomando = new SqlCommand(sqlSelectCommand, conn);
                    sqlcomando.ExecuteNonQuery();
                    conn.Close();
                }

               
                if (RbOption.Items[3].Selected == true)     //  Tarifas TERRESTRE
                {
                    DtTarifasValidas.Clear();
                    string Comando = "SELECT * FROM VALOR_TT WHERE F_VALIDA>=GETDATE()";
                    DtTarifasValidas = GetData(Comando);

                    sqlSelectCommand = "SELECT * FROM VALOR_TT WHERE 1=2";
                    DTNegocio = genraldat.ConsultQueryDT(sqlSelectCommand, empresa);
                    Comando = "EXEC Sp_Devuelve_CodigoTarifa 'TT'";
                    DataTable dtConsec = new DataTable();
                    dtConsec = GetData(Comando);

                    DateTime lafecha = DateTime.Today.AddDays(-1);
                    string xfecha = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');

                    string sqlUpdateCommand;

                    if (dtConsec.Rows.Count> 0)
                    {
                        foreach(DataRow rx in dtConsec.Rows)
                        {
                            switch (rx["MODO"].ToString())
                            {
                                case "OTM":
                                    numeroctOTM = "OTM" + rx["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                    //sqlUpdateCommand = "UPDATE VALOR_TT SET F_VALIDA='" + xfecha + "' WHERE F_VALIDA>=GETDATE() AND MODO = 'OTM'";
                                    //conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                    //conn.Open();
                                    //sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                    //sqlcomando.ExecuteNonQuery();
                                    //conn.Close();

                                    break;
                                case "DTA":
                                    numeroctDTA = "DTA" + rx["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                    //sqlUpdateCommand = "UPDATE VALOR_TT SET F_VALIDA='" + xfecha + "' WHERE F_VALIDA>=GETDATE() AND MODO = 'DTA'";
                                    //conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                    //conn.Open();
                                    //sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                    //sqlcomando.ExecuteNonQuery();
                                    //conn.Close();

                                    break;
                                case "URB":
                                    numeroctURB = "URB" + rx["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                    //sqlUpdateCommand = "UPDATE VALOR_TT SET F_VALIDA='" + xfecha + "' WHERE F_VALIDA>=GETDATE() AND MODO = 'URB'";
                                    //conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                    //conn.Open();
                                    //sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                    //sqlcomando.ExecuteNonQuery();
                                    //conn.Close();

                                    break;
                                case "NAC":
                                    numeroctNAC = "NAC" + rx["NUMERO"].ToString().Trim().PadLeft(5, '0');

                                    //sqlUpdateCommand = "UPDATE VALOR_TT SET F_VALIDA='" + xfecha + "' WHERE F_VALIDA>=GETDATE() AND MODO = 'NAC'";
                                    //conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                    //conn.Open();
                                    //sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                    //sqlcomando.ExecuteNonQuery();
                                    //conn.Close();

                                    break;
                            }
                        }
                    }
                }

                //if (RbOption.Items[6].Selected == true)     //  Tarifas CARGOS ADICIONALES
                //{
                //    sqlSelectCommand = "SELECT * FROM TARIFA_ADICIONALES WHERE 1=2";
                //    DTNegocio = genraldat.ConsultQueryDT(sqlSelectCommand, empresa);
                //    string Comando = "EXEC Sp_Devuelve_CodigoTarifa 'CAD'";
                //    DataTable dtConsec = new DataTable();
                //    dtConsec = GetData(Comando);
                //    numeroct = "CAD" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');
                //    Comando = "SELECT * FROM TARIFA_ADICIONALES WHERE 1=2";
                //    TarifasLCL = GetData(Comando);
                //}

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
                OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
                //string hoja = hojas.Rows[0]["TABLE_NAME"].ToString().Trim().ToUpper();
                //oCmd.CommandText = "SELECT * FROM [" + hoja + "]";
                //string hoja = hojas.Rows[0]["TABLE_NAME"].ToString().Trim().ToUpper();
                DataRow[] hoja = hojas.Select("TABLE_NAME like '%Hoja%'", "");
                oCmd.CommandText = "SELECT * FROM [" + hoja[0]["TABLE_NAME"].ToString() + "]";
                oCmd.Connection = oConn;
                oDa.SelectCommand = oCmd;
                oDa.Fill(DT_Excel);              
                oConn.Close();


                if (DT_Excel.Columns.Count > 0)
                {
                    try
                    {
                        foreach (DataRow item in DT_Excel.Rows)
                        {
                            if (item[1].ToString().Trim() != null && item[1].ToString().Trim() != "")               //  verifica si hay informacion del negocio o registros en blanco
                            {
                                DataRow rgFile;
                                if (RbOption.Items[1].Selected == true)     //  Tarifas Maritimo FCL
                                {
                                    
                                    string[] origen = item[0].ToString().Trim().Split(',');
                                    string[] destino = item[1].ToString().Trim().Split(',');
                                    string[] linea = item[2].ToString().Trim().Split(',');
                                    string nav = item[3].ToString().Trim();
                                    string wtipocntr = item[5].ToString() == string.Empty || item[5].ToString() == null ? string.Empty : item[5].ToString().Trim().ToUpper();

                                    if (wtipocntr.Contains("-"))
                                    {
                                        string[] tipocntr = wtipocntr.Split('-');
                                        wtipocntr = tipocntr[0];
                                    }
                                    
                                    if(nav.Contains("-"))
                                    {
                                        string[] AgenteNav = item[3].ToString().Trim().Split('-');
                                        nav = AgenteNav[1];
                                    }

                                    DateTime fechaValida = item[14].ToString() == string.Empty || item[14].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[14].ToString());

                                    if (fechaTrue < fechaValida)
                                    {
                                        rgFile = DTNegocio.NewRow();
                                        rgFile["NUMERO_CT"] = numeroct;
                                        rgFile["CODIGOGP"] = "01";
                                        rgFile["CODIGO"] = "201";
                                        rgFile["LINEA"] = linea[0];
                                        rgFile["AGENTE"] = nav;
                                        rgFile["OBSERVA"] = item[23].ToString() == string.Empty || item[23].ToString() == null ? string.Empty : item[23].ToString();
                                        rgFile["COMENTARIO"] = item[24].ToString() == string.Empty || item[24].ToString() == null ? string.Empty : item[24].ToString();
                                        rgFile["CMINIMA"] = 0;
                                        rgFile["MINIMA"] = 0;
                                        rgFile["COSTO_VR"] = 0;
                                        rgFile["COSTO_PC"] = 0;
                                        rgFile["VENTA_VR"] = item[7].ToString() == string.Empty || item[7].ToString() == null ? 0 : ConvertNum(item[7].ToString());
                                        rgFile["VENTA_PC"] = 0;
                                        rgFile["NOMBRE"] = "FLETE INTERNACIONAL";
                                        rgFile["CNTR20"] = 0;
                                        rgFile["CNTR40"] = 0;
                                        rgFile["CNTR45"] = 0;
                                        rgFile["PTO_ORI"] = origen[2];
                                        rgFile["PTO_DES"] = destino[2];
                                        rgFile["CNTR40H"] = 0;
                                        rgFile["CNTR40H_C"] = 0;
                                        rgFile["CNTR40_C"] = 0;
                                        rgFile["CNTR20_C"] = 0;
                                        rgFile["CNTR45_C"] = 0;
                                        rgFile["FCL"] = 1;
                                        rgFile["LCL"] = 0;
                                        rgFile["BB"] = 0;
                                        rgFile["COMODITY"] = item[19].ToString() == string.Empty || item[19].ToString() == null ? "GENERAL" : item[19].ToString().Trim().ToUpper();
                                        rgFile["MONEDA"] = item[17].ToString() == string.Empty || item[17].ToString() == null ? string.Empty : item[17].ToString().Trim().ToUpper();
                                        rgFile["FRECU"] = item[26].ToString() == string.Empty || item[26].ToString() == null ? string.Empty : item[26].ToString().Trim().ToUpper();
                                        rgFile["DIASTRA"] = item[22].ToString() == string.Empty || item[22].ToString() == null ? string.Empty : item[22].ToString().Trim().ToUpper();
                                        rgFile["CONTRATO"] = item[4].ToString() == string.Empty || item[4].ToString() == null ? string.Empty : item[4].ToString().Trim().ToUpper();
                                        rgFile["TRANSBOR"] = "";
                                        rgFile["FECHA"] = item[13].ToString() == string.Empty || item[13].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[13].ToString());
                                        rgFile["F_VALIDA"] = item[14].ToString() == string.Empty || item[14].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[14].ToString());
                                        rgFile["IB"] = item[25].ToString() == string.Empty || item[25].ToString() == null ? 0 : Convert.ToInt32(item[25].ToString());
                                        if (destino[2].Substring(0, 2) == "CO")
                                        {
                                            rgFile["IB"] = 1;
                                        }
                                        rgFile["BLOQUEAR"] = 0;
                                        rgFile["COBRO_POR"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? "GENERAL" : item[9].ToString().Trim().ToUpper();
                                        rgFile["MARGEN_SUGERIDO"] = item[18].ToString() == string.Empty || item[18].ToString() == null ? 0 : ConvertNum(item[18].ToString());
                                        rgFile["RECARGO_AGENTE"] = item[8].ToString() == string.Empty || item[8].ToString() == null ? 0 : ConvertNum(item[8].ToString());
                                        rgFile["DIAS_LIBRES_20"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? 0 : ConvertNum(item[12].ToString());
                                        rgFile["DIAS_LIBRES_40"] = 0;
                                        rgFile["NUM_ITEM"] = cuenta;
                                        rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                        rgFile["NOR"] = 0;
                                        rgFile["BL"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? 0 : ConvertNum(item[10].ToString());
                                        rgFile["RELEASE"] = 0;
                                        rgFile["CARGO_FIJO"] = 2;
                                        rgFile["NUMERO_CONTRATO"] = item[20].ToString() == string.Empty || item[20].ToString() == null ? string.Empty : item[20].ToString().Trim().ToUpper();
                                        cadena = item[21].ToString() == string.Empty || item[21].ToString() == null ? string.Empty : item[21].ToString().Trim().ToUpper();
                                        cadena = cadena.Replace("&", "").Replace("'", "").Replace("/", " ");
                                        rgFile["VIA_PASAPOR"] = cadena;
                                        rgFile["ZIPCODE"] = "";
                                        rgFile["DOOR"] = "";
                                        rgFile["DELIVERY"] = "";
                                        rgFile["TAMANO"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? string.Empty : item[6].ToString().Trim().ToUpper();
                                        rgFile["TIPOCNTR"] = wtipocntr;

                                        DTNegocio.Rows.Add(rgFile);
                                        cuenta++;

                                    }

                                }

                                if (RbOption.Items[0].Selected == true)     //  Tarifas Aereo
                                {
                                    string[] wlinea = item[2].ToString().Trim().Split(',');
                                    string[] worigen = item[0].ToString().Trim().Split('-');
                                    string[] wdestino = item[1].ToString().Trim().Split('-');
                                    rgFile = DTNegocio.NewRow();
                                    rgFile["ORIGEN"] = worigen[0].ToString() == string.Empty || worigen[0].ToString() == null ? string.Empty : worigen[0].ToString().Trim().ToUpper();
                                    rgFile["DESTINO"] = wdestino[0].ToString() == string.Empty || wdestino[0].ToString() == null ? string.Empty : wdestino[0].ToString().Trim().ToUpper();
                                    rgFile["CARRIER"] = wlinea[0] == string.Empty || wlinea[0] == null ? string.Empty : wlinea[0];

                                    string carrier = item[3].ToString() == string.Empty || item[3].ToString() == null ? string.Empty : item[3].ToString().Trim().ToUpper();
                                    if (item[3].ToString().Trim().Contains("-"))
                                    {
                                        string[] wcarr = item[3].ToString().Trim().Split('-');
                                        carrier = wcarr[1];

                                    }

                                    rgFile["AGENT"] = carrier;
                                    rgFile["MINIMA"] = item[4].ToString() == string.Empty || item[4].ToString() == null ? 0 : ConvertNum(item[4].ToString());
                                    rgFile["KG45"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? 0 : ConvertNum(item[5].ToString());
                                    rgFile["KG100"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                    rgFile["KG300"] = item[7].ToString() == string.Empty || item[7].ToString() == null ? 0 : ConvertNum(item[7].ToString());
                                    rgFile["KG500"] = item[8].ToString() == string.Empty || item[8].ToString() == null ? 0 : ConvertNum(item[8].ToString());
                                    rgFile["KG1000"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? 0 : ConvertNum(item[9].ToString());
                                    rgFile["PROFIT AGENT"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? 0 : ConvertNum(item[10].ToString());
                                    rgFile["OBSERVACION"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? string.Empty : item[11].ToString();
                                    rgFile["COMENTARIO"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? string.Empty : item[11].ToString();
                                    rgFile["VALIDITY FROM"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[12].ToString());
                                    rgFile["VALIDITY END"] = item[13].ToString() == string.Empty || item[13].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[13].ToString());
                                    rgFile["FRECUENCIA"] = item[14].ToString() == string.Empty || item[14].ToString() == null ? string.Empty : item[14].ToString().Trim().ToUpper();
                                    rgFile["MONEDA"] = item[15].ToString() == string.Empty || item[15].ToString() == null ? string.Empty : item[15].ToString().Trim().ToUpper();
                                    rgFile["MARGEN"] = item[16].ToString() == string.Empty || item[16].ToString() == null ? 0 : ConvertNum(item[16].ToString());
                                    rgFile["COMODITY"] = item[17].ToString() == string.Empty || item[17].ToString() == null ? "GENERAL" : item[17].ToString().Trim().ToUpper();
                                    rgFile["COBRO_POR"] = item[18].ToString() == string.Empty || item[18].ToString() == null ? "" : item[18].ToString().Trim().ToUpper();
                                    rgFile["DIASTRA"] = item[20].ToString() == string.Empty || item[20].ToString() == null ? 0 : ConvertNum(item[20].ToString());
                                    rgFile["IB"] = ConvertNum(item[21].ToString());
                                    rgFile["VIA_PASAPOR"] = "";
                                    rgFile["NUMERO_CONTRATO"] = "";

                                    DTNegocio.Rows.Add(rgFile);
                                }

                                if (RbOption.Items[2].Selected == true)     //  Tarifas MARITIMO LCL
                                {
                                    DataRow rnew = TarifasLCL.NewRow();

                                    string[] origen = item[0].ToString().Trim().Split(',');
                                    string[] destino = item[1].ToString().Trim().Split(',');
                                    string[] linea = item[2].ToString().Trim().Split(',');

                                    rgFile = DTNegocio.NewRow();
                                    rgFile["PTO_ORI"] = origen[2];
 
                                    DTNegocio.Rows.Add(rgFile);

                                    Session["TarifasLCL"] = TarifasLCL;

                                    rnew["NUMERO_CT"] = numeroct;
                                    rnew["CODIGOGP"] = "01";
                                    rnew["CODIGO"] = "201";
                                    rnew["LINEA"] = linea[0];

                                    string carrier = item[3].ToString() == string.Empty || item[3].ToString() == null ? string.Empty : item[3].ToString().Trim().ToUpper();
                                    if (item[3].ToString().Trim().Contains("-"))
                                    {
                                        string[] wcarr = item[3].ToString().Trim().Split('-');
                                        carrier = wcarr[1];
                                    }

                                    rnew["AGENTE"] = carrier;
                                    rnew["OBSERVA"] = item[20].ToString() == string.Empty || item[20].ToString() == null ? "" : item[20].ToString().Trim().ToUpper();
                                    rnew["COMENTARIOS"] = item[20].ToString() == string.Empty || item[20].ToString() == null ? "" : item[20].ToString().Trim().ToUpper();
                                    rnew["NOMBRE"] = "FLETE LCL";
                                    rnew["MINIMA"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? 0 : ConvertNum(item[5].ToString());
                                    rnew["CMINIMA"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                    rnew["W5_TON8"] = item[7].ToString() == string.Empty || item[7].ToString() == null ? 0 : ConvertNum(item[7].ToString());
                                    rnew["CT_MINIMA_58"] = item[8].ToString() == string.Empty || item[8].ToString() == null ? 0 : ConvertNum(item[8].ToString());       //Guardar aqui el Margen
                                    rnew["CT_MINIMA_614"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? 0 : ConvertNum(item[10].ToString());
                                    rnew["W6_TON14"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? 0 : ConvertNum(item[9].ToString());
                                    rnew["WT_MAYOR_14"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? 0 : ConvertNum(item[11].ToString());
                                    rnew["CT_MINIMA_MY614"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? 0 : ConvertNum(item[12].ToString());
                                    //rnew["IMO_MINIMA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? 0 : ConvertNum(item[11].ToString());
                                    //rnew["IMO_VALOR"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? 0 : ConvertNum(item[12].ToString());
                                    rnew["IMO_MINIMA"] = 0;
                                    rnew["IMO_VALOR"] = 0;
                                    rnew["BL"] = item[14].ToString() == string.Empty || item[14].ToString() == null ? 0 : ConvertNum(item[14].ToString());
                                    rnew["PTO_ORI"] = origen[2];
                                    rnew["PTO_DES"] = destino[2];
                                    rnew["COMODITY"] = item[19].ToString() == string.Empty || item[19].ToString() == null ? "GENERAL" : item[19].ToString().Trim().ToUpper();
                                    rnew["MONEDA"] = item[18].ToString() == string.Empty || item[18].ToString() == null ? string.Empty : item[18].ToString().Trim().ToUpper();
                                    rnew["FRECU"] = "";
                                    rnew["DIASTRA"] = item[22].ToString() == string.Empty || item[22].ToString() == null ? 0 : ConvertNum(item[22].ToString());
                                    rnew["CONTRATO"] = item[4].ToString() == string.Empty || item[4].ToString() == null ? string.Empty : item[4].ToString().Trim().ToUpper();
                                    rnew["FECHA"] = item[16].ToString() == string.Empty || item[16].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[16].ToString());
                                    rnew["F_VALIDA"] = item[17].ToString() == string.Empty || item[17].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[17].ToString());

                                    if(origen[1].ToString() == "CO")
                                    {
                                        rnew["IB"] = 0;
                                    }
                                    else
                                    {
                                        rnew["IB"] = 1;
                                    }
                                    
                                    rnew["COBRO_POR"] = item[13].ToString() == string.Empty || item[13].ToString() == null ? "" : item[13].ToString().Trim().ToUpper();
                                    rnew["MARGEN_SUGERIDO"] = 0;
                                    rnew["RECARGO_AGENTE"] = 0;
                                    rnew["NUM_ITEM"] = cuenta;
                                    rnew["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                    rnew["NUMERO_CONTRATO"] = "";         // En la plantilla no pusieron este dato
                                    rnew["VIA_PASAPOR"] = item[21].ToString() == string.Empty || item[21].ToString() == null ? "" : item[21].ToString().Trim().ToUpper();

                                    TarifasLCL.Rows.Add(rnew);
                                    cuenta++;
                                    Session["TarifasLCL"] = TarifasLCL;

                                }

                                if (RbOption.Items[4].Selected == true)     //  Tarifas Seguro
                                {

                                    rgFile = DTNegocio.NewRow();
                                    rgFile["NUMERO_CT"] = numeroct;
                                    rgFile["CODIGOGP"] = "06";
                                    rgFile["CODIGO"] = "283";

                                    string carrier = item[1].ToString() == string.Empty || item[1].ToString() == string.Empty ? string.Empty : item[1].ToString().Trim().ToUpper();
                                    if (item[1].ToString().Trim().Contains("-"))
                                    {
                                        string[] wcarr = item[1].ToString().Trim().Split('-');
                                        carrier = wcarr[1];

                                    }

                                    rgFile["AGENTE"] = carrier;
                                    rgFile["NOMBRE"] = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();
                                    rgFile["MINIMA"] = item[3].ToString() == string.Empty || item[3].ToString() == null ? 0 : ConvertNum(item[3].ToString());
                                    rgFile["MARGEN_MINIMA"] = item[4].ToString() == string.Empty || item[4].ToString() == null ? 0 : ConvertNum(item[4].ToString());
                                    rgFile["CMINIMA"] = item[4].ToString() == string.Empty || item[4].ToString() == null ? 0 : ConvertNum(item[4].ToString());
                                    rgFile["VENTA_PORC"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? 0 : ConvertNum(item[5].ToString());
                                    rgFile["MARGEN_SUGERIDO"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                    rgFile["MONEDA"] = item[7].ToString() == string.Empty || item[7].ToString() == null ? string.Empty : item[7].ToString().Trim().ToUpper();
                                    rgFile["FECHA"] = item[8].ToString() == string.Empty || item[8].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[8].ToString());
                                    rgFile["F_VALIDA"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[9].ToString());
                                    rgFile["IB"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? string.Empty : item[10].ToString();
                                    rgFile["OBSERVA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? string.Empty :item[11].ToString();
                                    rgFile["COMENTARIO"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? string.Empty : item[11].ToString();
                                    rgFile["PTO_ORI"] = "";
                                    rgFile["PTO_DES"] = "";
                                    rgFile["MODALIDAD"] = "";
                                    rgFile["COBRO_POR"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? string.Empty : item[12].ToString();
                                    rgFile["RECARGO_AGENTE"] = 0;
                                    rgFile["NUM_ITEM"] = cuenta;
                                    rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();

                                    DTNegocio.Rows.Add(rgFile);
                                    cuenta++;
                                }

                                if (RbOption.Items[5].Selected == true)     //  Tarifas Aduana
                                {

                                    rgFile = DTNegocio.NewRow();
                                    rgFile["NUMERO_CT"] = numeroct;
                                    
                                    if (item[11].ToString() == "1")
                                    {
                                        rgFile["IB"] = 1;
                                        rgFile["CODIGOGP"] = "08";
                                    }
                                    else
                                    {
                                        rgFile["IB"] = 0;
                                        rgFile["CODIGOGP"] = "10";
                                    }

                                    string codigo = item[0].ToString().Trim();
                                    if (item[0].ToString().Trim().Contains("-"))
                                    {
                                        string[] wcod = item[0].ToString().Trim().Split('-');
                                        codigo = wcod[0];
                                    }
                                    rgFile["CODIGO"] = "240";

                                    string carrier = item[1].ToString() == string.Empty || item[1].ToString() == string.Empty ? string.Empty : item[1].ToString().Trim().ToUpper();
                                    if (item[1].ToString().Trim().Contains("-"))
                                    {
                                        string[] wcarr = item[1].ToString().Trim().Split('-');
                                        carrier = wcarr[1];

                                    }

                                    rgFile["AGENTE"] = carrier;
                                    rgFile["NOMBRE"] = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();
                                    rgFile["MINIMA"] = item[3].ToString() == string.Empty || item[3].ToString() == null ? 0 : ConvertNum(item[3].ToString());
                                    rgFile["MARGEN_MINIMA"] = item[4].ToString() == string.Empty || item[4].ToString() == null ? 0 : ConvertNum(item[4].ToString());
                                    rgFile["CMINIMA"] = item[4].ToString() == string.Empty || item[4].ToString() == null ? 0 : ConvertNum(item[4].ToString());
                                    rgFile["VENTA_PORC"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? 0 : ConvertNum(item[5].ToString());
                                    rgFile["MARGEN_SUGERIDO"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                    rgFile["MODALIDAD"] = item[7].ToString() == string.Empty || item[7].ToString() == null ? string.Empty : item[7].ToString().Trim().ToUpper();
                                    rgFile["MONEDA"] = item[8].ToString() == string.Empty || item[8].ToString() == null ? string.Empty : item[8].ToString().Trim().ToUpper();
                                    rgFile["FECHA"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[9].ToString());
                                    rgFile["F_VALIDA"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[10].ToString());
                                    
                                    rgFile["OBSERVA"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? "" : item[12].ToString();
                                    rgFile["COMENTARIO"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? "" : item[12].ToString();
                                    rgFile["CARGO_FIJO"] = 2;
                                    //rgFile["CARGO_FIJO"] = item[13].ToString() == string.Empty || item[13].ToString() == null ? 0 : ConvertNum(item[13].ToString());
                                    rgFile["PTO_ORI"] = "";
                                    rgFile["PTO_DES"] = "";
                                    rgFile["COBRO_POR"] = "";
                                    rgFile["RECARGO_AGENTE"] = 0;
                                    rgFile["NUM_ITEM"] = cuenta;
                                    rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();

                                    DTNegocio.Rows.Add(rgFile);
                                    cuenta++;
                                }

                                if (RbOption.Items[3].Selected == true)     //  Tarifas Terrestres
                                {
                                    string condicion = "", wmodo = "", wconv = "", wtam="", carrier = "",  ORIGEN ="",  DESTINO ="",  TIPO ="",  TAMANO ="",  MEDIDA ="",  MONEDA ="",  F_VALIDA ="",  COBRO_POR="";
                                    decimal PESO_HAST;

                                    DateTime xfval = item[13].ToString() == string.Empty || item[13].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[13].ToString());
                                    PESO_HAST = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                    MEDIDA = item[8].ToString() == string.Empty || item[8].ToString() == string.Empty ? string.Empty : item[8].ToString().Trim().ToUpper();
                                    MONEDA = item[9].ToString() == string.Empty || item[9].ToString() == string.Empty ? string.Empty : item[9].ToString().Trim().ToUpper();
                                    F_VALIDA = xfval.Year.ToString() + "/" + xfval.Month.ToString().Trim().PadLeft(2, '0') + "/" + xfval.Day.ToString().Trim().PadLeft(2, '0');
                                    COBRO_POR = item[14].ToString() == string.Empty || item[14].ToString() == string.Empty ? string.Empty : item[14].ToString().Trim().ToUpper();

                                    TIPO = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                    TAMANO = item[5].ToString() == string.Empty || item[5].ToString() == string.Empty ? string.Empty : item[5].ToString().Trim().ToUpper();

                                    wmodo = item[7].ToString() == string.Empty || item[7].ToString() == string.Empty ? string.Empty : item[7].ToString().Trim().ToUpper();
                                    carrier = item[1].ToString() == string.Empty || item[1].ToString() == string.Empty ? string.Empty : item[1].ToString().Trim().ToUpper();
                                    if (item[1].ToString().Trim().Contains("-"))
                                    {
                                        string[] wcarr = item[1].ToString().Trim().Split('-');
                                        carrier = wcarr[1];

                                    }
                                    ORIGEN = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();
                                    if (ORIGEN.Contains(","))
                                    {
                                        string[] ciudades = item[2].ToString().Trim().Split(',');
                                        ORIGEN = ciudades[2];
                                    }
                                    DESTINO = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? string.Empty : item[3].ToString().Trim().ToUpper();
                                    if (DESTINO.Contains(","))
                                    {
                                        string[] ciudades = item[3].ToString().Trim().Split(',');
                                        DESTINO = ciudades[2];
                                    }

                                    condicion = "CARRIER ='" + carrier + "' AND ORIGEN ='" + ORIGEN + "' AND DESTINO ='" + DESTINO + "' AND TIPO ='" + TIPO + "' AND TAMANO ='" + TAMANO + "' AND PESO_HAST =" + PESO_HAST.ToString() + " AND MODO ='" + wmodo + "' AND MEDIDA ='" + MEDIDA + "' AND MONEDA ='" + MONEDA + "' AND F_VALIDA ='" + F_VALIDA + "' AND COBRO_POR='" + COBRO_POR + "'";
                                    DataRow[] rfbusca = DtTarifasValidas.Select(condicion, "");
                                    if (rfbusca.Length == 0)
                                    {
                                        rgFile = DTNegocio.NewRow();

                                        wconv = wmodo;
                                        switch (wmodo)
                                        {
                                            case "OTM":
                                                wconv = "OTM";
                                                rgFile["NUMERO_CT"] = numeroctOTM;
                                                numeroct = numeroctOTM;
                                                break;
                                            case "DTA":
                                                wconv = "DTA";
                                                rgFile["NUMERO_CT"] = numeroctDTA;
                                                numeroct = numeroctDTA;
                                                break;
                                            case "URBANO":
                                                wconv = "URB";
                                                rgFile["NUMERO_CT"] = numeroctURB;
                                                numeroct = numeroctURB;
                                                break;
                                            case "NACIONALIZADO":
                                                wconv = "NAC";
                                                rgFile["NUMERO_CT"] = numeroctNAC;
                                                numeroct = numeroctNAC;
                                                break;
                                        }

                                        rgFile["CARRIER"] = carrier;
                                        rgFile["ORIGEN"] = ORIGEN;
                                        rgFile["DESTINO"] = DESTINO;

                                        rgFile["TIPO"] = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                        wtam = item[5].ToString() == string.Empty || item[5].ToString() == string.Empty ? string.Empty : item[5].ToString().Trim().ToUpper();
                                        if (wtam == "0")
                                        {
                                            rgFile["TAMANO"] = "LTL";
                                        }
                                        else
                                        {
                                            rgFile["TAMANO"] = wtam;
                                        }
                                        rgFile["PESO_HAST"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                        rgFile["MODO"] = wconv;
                                        rgFile["MEDIDA"] = item[8].ToString() == string.Empty || item[8].ToString() == string.Empty ? string.Empty : item[8].ToString().Trim().ToUpper();
                                        rgFile["MONEDA"] = item[9].ToString() == string.Empty || item[9].ToString() == string.Empty ? string.Empty : item[9].ToString().Trim().ToUpper();
                                        rgFile["TARIFA"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? 0 : ConvertNum(item[10].ToString());
                                        rgFile["MARGEN_SUGERIDO"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? 0 : ConvertNum(item[11].ToString());
                                        rgFile["FECHA"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[12].ToString());
                                        rgFile["F_VALIDA"] = item[13].ToString() == string.Empty || item[13].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[13].ToString());
                                        rgFile["NOTA"] = item[16].ToString() == string.Empty || item[16].ToString() == string.Empty ? string.Empty : item[16].ToString().Trim().ToUpper();
                                        rgFile["VR_COMPRA"] = item[15].ToString() == string.Empty || item[15].ToString() == null ? 1 : ConvertNum(item[15].ToString());
                                        rgFile["COBRO_POR"] = item[14].ToString() == string.Empty || item[14].ToString() == string.Empty ? string.Empty : item[14].ToString().Trim().ToUpper();
                                        rgFile["NUM_ITEM"] = cuenta;
                                        rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                        //rgFile["BLOQUEAR"] = 0;

                                        DTNegocio.Rows.Add(rgFile);
                                        cuenta++;
                                    }
                                }
                            }       // fin verifica si hay informacion del negocio o registros en blanco

                        }
                        DTNegocio.AcceptChanges();
                        RdDetalle.DataSource = DTNegocio;
                        RdDetalle.DataBind();
                        return DTNegocio;
                    }
                    catch(Exception ex)
                    {

                    }
                }
                else
                {
                    estructura=false;
                    return DT_Excel;
                }
            }
            {
                return DT_Excel;
            }
        }

        DataTable ObtenerExcel_Adicionales(string ruta)
        {
            
            DataTable DTNegocio = new DataTable();
            GeneralEntid.UsuarioDTO persona = (GeneralEntid.UsuarioDTO)Session["Persona"];
            string sqlSelectCommand = "";

            string numeroct = "";
            int cuenta = 1;

            if (ruta.Length > 0)
            {

                sqlSelectCommand = "SELECT * FROM TARIFA_ADICIONALES WHERE 1=2";
                DTNegocio = genraldat.ConsultQueryDT(sqlSelectCommand, empresa);
                string Comando = "EXEC Sp_Devuelve_CodigoTarifa 'CAD'";
                DataTable dtConsec = new DataTable();
                dtConsec = GetData(Comando);
                numeroct = "CAD" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');
                Comando = "SELECT * FROM TARIFA_ADICIONALES WHERE 1=2";
                TarifasLCL = GetData(Comando);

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
                DataTable hojas = oConn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
                DataRow[] hoja = hojas.Select("TABLE_NAME IN('LCL$', 'AEREO$', 'FCL$', 'ADUANA$', 'OTM$', 'DTA$', 'URBANO$', 'NACIONALIZADO$', 'ULS_HANDLING$','LTL$')", "");
                DateTime lafecha = DateTime.Today.AddDays(-1);
                string xfecha = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');
                SqlCommand sqlcomando;
                SqlConnection conn = new SqlConnection();
                string sqlUpdateCommand;
                string cadobserva = "";
                foreach (DataRow rhoja in hoja)
                {
                    DataTable DT_Excel = new DataTable();
                    oCmd.CommandText = "SELECT * FROM [" + rhoja["TABLE_NAME"].ToString() + "]";
                    oCmd.Connection = oConn;
                    oDa.SelectCommand = oCmd;
                    oDa.Fill(DT_Excel);
                    oConn.Close();
                    if (DT_Excel.Columns.Count > 0)
                    {
                        try
                        {
                            DataRow rgFile;
                            string wconv = "", wtam = "", wmodo = "", wcod = "", wimpo = "", wfijo = "", wlinea = "", wnombre = "";
                            switch (rhoja["TABLE_NAME"].ToString())
                            {
                                case "FCL$":

                                    if (DT_Excel.Rows.Count > 0)
                                    {
                                        DataRow witem = DT_Excel.Rows[0];       // Se acordo con Mariana cargar por linea los gastos adicionales 2025-07-07
                                        string[] nomli;
                                        string lin = witem[3].ToString() == string.Empty || witem[3].ToString() == string.Empty ? string.Empty : witem[3].ToString().Trim().ToUpper();
                                        if (lin.Contains(","))
                                        {
                                            nomli = lin.Split(',');
                                            lin = nomli[0];
                                        }

                                        sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE MODALIDAD='FCL' AND CODIGOGP='01' AND LINEA='" + lin + "'";
                                        conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                        conn.Open();
                                        sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                        sqlcomando.ExecuteNonQuery();
                                        conn.Close();
                                    }

                                    foreach (DataRow item in DT_Excel.Rows)
                                    {
                                        if (item[0].ToString() != "")
                                        {
                                            wmodo = "FCL";
                                            //wcod = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                            wcod = "205";
                                            wnombre = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                            wnombre = wnombre.Replace("/", " ").Replace("%", " ").Replace("*", " ").Replace("#", " ").Replace("+", " ").Replace("-", " ");
                                            wimpo = item[13].ToString() == string.Empty || item[13].ToString() == string.Empty ? string.Empty : item[13].ToString().Trim().ToUpper();
                                            wfijo = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();
                                            string wtipocntr = item[7].ToString() == string.Empty || item[7].ToString() == null ? string.Empty : item[7].ToString().Trim().ToUpper();

                                            if (wtipocntr.Contains("-"))
                                            {
                                                string[] tipocntr = wtipocntr.Split('-');
                                                wtipocntr = tipocntr[0];
                                            }

                                            string[] wnom = wcod.Split('-');

                                            rgFile = DTNegocio.NewRow();

                                            rgFile["NUMERO_CT"] = numeroct;
                                            rgFile["CODIGO"] = wcod;
                                            rgFile["MODALIDAD"] = wmodo;
                                            rgFile["LINEA"] = "";

                                            wconv = "01";
                                            rgFile["CODIGOGP"] = wconv;
                                            wlinea = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? string.Empty : item[3].ToString().Trim().ToUpper();
                                            if (wlinea.Contains(","))
                                            {
                                                wnom = wlinea.Split(',');
                                                rgFile["LINEA"] = wnom[0];
                                            }

                                            if (wmodo == "OTM" || wmodo == "DTA" || wmodo == "URB" || wmodo == "NAC" || wmodo == "LTL")
                                            {
                                                wconv = "07";
                                                rgFile["CODIGOGP"] = wconv;
                                            }
                                            if (wmodo == "ADU")
                                            {
                                                wconv = "08";
                                                rgFile["CODIGOGP"] = wconv;
                                            }
                                            if (wmodo == "SEG")
                                            {
                                                wconv = "06";
                                                rgFile["CODIGOGP"] = wconv;
                                            }
                                            if (wmodo == "AER")
                                            {
                                                wconv = "01";
                                                rgFile["CODIGOGP"] = wconv;
                                                wlinea = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? string.Empty : item[3].ToString().Trim().ToUpper();
                                                if (wlinea.Contains("-"))
                                                {
                                                    wnom = wlinea.Split('-');
                                                    rgFile["LINEA"] = wnom[0];
                                                }
                                            }

                                            rgFile["NOMBRE"] = "";
                                            if (wnombre != "")
                                            {
                                                rgFile["NOMBRE"] = wnombre;
                                            }
                                            else
                                            {
                                                if (wcod.Contains("-"))
                                                {
                                                    wnom = wcod.Split('-');
                                                    rgFile["NOMBRE"] = wnom[1];
                                                }
                                            }


                                            rgFile["AGENTE"] = "";
                                            rgFile["PTO_ORI"] = "";
                                            rgFile["PTO_DES"] = item[15].ToString() == string.Empty || item[15].ToString() == string.Empty ? string.Empty : item[15].ToString().Trim().ToUpper();
                                            cadobserva = item[14].ToString() == string.Empty || item[14].ToString() == string.Empty ? string.Empty : item[14].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "").Replace("*","");
                                            rgFile["OBSERVA"] = cadobserva;
                                            rgFile["MINIMA"] = 0;
                                            rgFile["MARGEN_MINIMA"] = 0;
                                            rgFile["VALOR"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? 0 : ConvertNum(item[5].ToString());
                                            rgFile["COMENTARIO"] = "";
                                            rgFile["COMODITY"] = "";
                                            rgFile["MONEDA"] = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString();
                                            rgFile["FECHA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[11].ToString());
                                            rgFile["F_VALIDA"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[12].ToString());
                                            wnom = wimpo.Split('-');
                                            rgFile["IB"] = wnom[0];
                                            rgFile["COBRO_POR"] = item[10].ToString() == string.Empty || item[10].ToString() == string.Empty ? string.Empty : item[10].ToString().Trim().ToUpper();
                                            rgFile["MARGEN_SUGERIDO"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                            rgFile["NUM_ITEM"] = cuenta;
                                            rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                            wnom = wfijo.Split('-');
                                            rgFile["CARGO_FIJO"] = wnom[0];
                                            rgFile["TIPOCNTR"] = wtipocntr;
                                            rgFile["TAMANO"] = item[8].ToString() == string.Empty || item[8].ToString() == string.Empty ? string.Empty : item[8].ToString().Trim().ToUpper();
                                            rgFile["CNTR20"] = 0;
                                            rgFile["CNTR40"] = 0;
                                            rgFile["CNTR45"] = 0;
                                            rgFile["LTL"] = 0;

                                            DTNegocio.Rows.Add(rgFile);
                                            cuenta++;
                                        }
                                    }
                                    break;

                                case "LCL$":
                                    if (DT_Excel.Rows.Count > 0)
                                    {
                                        sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE MODALIDAD='LCL' AND CODIGOGP='01'";
                                        conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                        conn.Open();
                                        sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                        sqlcomando.ExecuteNonQuery();
                                        conn.Close();
                                    }

                                    foreach (DataRow item in DT_Excel.Rows)
                                    {
                                        if (item[0].ToString() != "")
                                        {
                                            
                                            wmodo = "LCL";
                                            //wcod = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                            wcod = "205";
                                            wnombre = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                            wnombre = wnombre.Replace("/", " ").Replace("%", " ").Replace("*", " ").Replace("#", " ").Replace("+", " ").Replace("-", " ");
                                            wimpo = item[12].ToString() == string.Empty || item[12].ToString() == string.Empty ? string.Empty : item[12].ToString().Trim().ToUpper();
                                            wfijo = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();

                                            string[] wnom ;

                                            rgFile = DTNegocio.NewRow();

                                            rgFile["NUMERO_CT"] = numeroct;
                                            rgFile["CODIGO"] = wcod;
                                            rgFile["MODALIDAD"] = wmodo;
                                            rgFile["LINEA"] = "";

                                            if (wmodo == "FCL" || wmodo == "LCL")
                                            {
                                                wconv = "01";
                                                rgFile["CODIGOGP"] = wconv;
                                                wlinea = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? string.Empty : item[3].ToString().Trim().ToUpper();
                                                if (wlinea.Contains(","))
                                                {
                                                    wnom = wlinea.Split(',');
                                                    rgFile["LINEA"] = wnom[0];
                                                }
                                                else
                                                    rgFile["LINEA"] = wlinea;
                                            }

                                            rgFile["NOMBRE"] = wnombre;
                                            //rgFile["NOMBRE"] = "";
                                            //if (wcod.Contains("-"))
                                            //{
                                            //    wnom = wcod.Split('-');
                                            //    rgFile["NOMBRE"] = wnom[1];
                                            //}

                                            rgFile["AGENTE"] = "";
                                            rgFile["PTO_ORI"] = "";
                                            rgFile["PTO_DES"] = "";
                                            cadobserva = item[13].ToString() == string.Empty || item[13].ToString() == string.Empty ? string.Empty : item[13].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "");
                                            rgFile["OBSERVA"] = cadobserva;
                                            rgFile["MINIMA"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? 0 : ConvertNum(item[5].ToString());
                                            rgFile["MARGEN_MINIMA"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                            rgFile["VALOR"] = item[7].ToString() == string.Empty || item[7].ToString() == null ? 0 : ConvertNum(item[7].ToString());
                                            rgFile["COMENTARIO"] = "";
                                            rgFile["COMODITY"] = "";
                                            rgFile["MONEDA"] = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                            rgFile["FECHA"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[10].ToString());
                                            rgFile["F_VALIDA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[11].ToString());
                                            wnom = wimpo.Split('-');
                                            rgFile["IB"] = wnom[0];
                                            rgFile["COBRO_POR"] = item[9].ToString() == string.Empty || item[9].ToString() == string.Empty ? string.Empty : item[9].ToString().Trim().ToUpper();
                                            rgFile["MARGEN_SUGERIDO"] = item[8].ToString() == string.Empty || item[8].ToString() == null ? 0 : ConvertNum(item[8].ToString());
                                            rgFile["NUM_ITEM"] = cuenta;
                                            rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                            wnom = wfijo.Split('-');
                                            rgFile["CARGO_FIJO"] = wnom[0];
                                            rgFile["CNTR20"] = 0;
                                            rgFile["CNTR40"] = 0;
                                            rgFile["CNTR45"] = 0;
                                            rgFile["LTL"] = 0;

                                            DTNegocio.Rows.Add(rgFile);
                                            cuenta++;
                                        }
                                    }
                                    break;

                                case "AEREO$":
                                    if (DT_Excel.Rows.Count > 0)
                                    {
                                        sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE MODALIDAD='AE' AND CODIGOGP='01'";
                                        conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                        conn.Open();
                                        sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                        sqlcomando.ExecuteNonQuery();
                                        conn.Close();
                                    }

                                    foreach (DataRow item in DT_Excel.Rows)
                                    {
                                        if (item[0].ToString() != "")
                                        {
                                            
                                            wmodo = "AE";
                                            //wcod = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                            wcod = "205";
                                            wnombre = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                            wnombre = wnombre.Replace("/", " ").Replace("%", " ").Replace("*", " ").Replace("#", " ").Replace("+", " ").Replace("-", " ");
                                            wimpo = item[12].ToString() == string.Empty || item[12].ToString() == string.Empty ? string.Empty : item[12].ToString().Trim().ToUpper();
                                            wfijo = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();

                                            string[] wnom = wcod.Split('-');

                                            rgFile = DTNegocio.NewRow();

                                            rgFile["NUMERO_CT"] = numeroct;
                                            rgFile["CODIGO"] = wnom[0];
                                            rgFile["MODALIDAD"] = wmodo;
                                            rgFile["LINEA"] = "";

                                            wconv = "01";
                                            rgFile["CODIGOGP"] = wconv;
                                            wlinea = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? string.Empty : item[3].ToString().Trim().ToUpper();
                                            if (wlinea.Contains("-"))
                                            {
                                                wnom = wlinea.Split('-');
                                                rgFile["LINEA"] = wnom[0];
                                            }

                                            rgFile["NOMBRE"] = "";
                                            if (wnombre != "")
                                            {
                                                rgFile["NOMBRE"] = wnombre;
                                            }
                                            else
                                            {
                                                if (wcod.Contains("-"))
                                                {
                                                    wnom = wcod.Split('-');
                                                    rgFile["NOMBRE"] = wnom[1];
                                                }
                                            }

                                            rgFile["AGENTE"] = "";
                                            rgFile["PTO_ORI"] = "";
                                            rgFile["PTO_DES"] = "";
                                            cadobserva = item[13].ToString() == string.Empty || item[13].ToString() == string.Empty ? string.Empty : item[13].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "");
                                            rgFile["OBSERVA"] = cadobserva;
                                            rgFile["MINIMA"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? 0 : ConvertNum(item[5].ToString());
                                            rgFile["MARGEN_MINIMA"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                            rgFile["VALOR"] = item[7].ToString() == string.Empty || item[7].ToString() == null ? 0 : ConvertNum(item[7].ToString());
                                            rgFile["COMENTARIO"] = item[14].ToString() == string.Empty || item[14].ToString() == string.Empty ? string.Empty : item[14].ToString().Trim().ToUpper();
                                            rgFile["COMODITY"] = "";
                                            rgFile["MONEDA"] = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                            rgFile["FECHA"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[10].ToString());
                                            rgFile["F_VALIDA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[11].ToString());
                                            wnom = wimpo.Split('-');
                                            rgFile["IB"] = Convert.ToInt32(wnom[0]);
                                            rgFile["COBRO_POR"] = item[9].ToString() == string.Empty || item[9].ToString() == string.Empty ? string.Empty : item[9].ToString().Trim().ToUpper();
                                            rgFile["MARGEN_SUGERIDO"] = item[8].ToString() == string.Empty || item[8].ToString() == null ? 0 : ConvertNum(item[8].ToString());
                                            rgFile["NUM_ITEM"] = cuenta;
                                            rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                            wnom = wfijo.Split('-');
                                            rgFile["CARGO_FIJO"] = Convert.ToInt32(wnom[0]);
                                            rgFile["CNTR20"] = 0;
                                            rgFile["CNTR40"] = 0;
                                            rgFile["CNTR45"] = 0;
                                            rgFile["LTL"] = 0;

                                            DTNegocio.Rows.Add(rgFile);
                                            cuenta++;
                                        }
                                    }
                                    break;

                                case "ADUANA$":
                                    if (DT_Excel.Rows.Count > 0)
                                    {
                                        sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE MODALIDAD='ADU' AND (CODIGOGP='08' OR CODIGOGP='10')";
                                        conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                        conn.Open();
                                        sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                        sqlcomando.ExecuteNonQuery();
                                        conn.Close();
                                    }

                                    foreach (DataRow item in DT_Excel.Rows)
                                    {
                                        if (item[0].ToString() != "")
                                        {
                                            
                                            wmodo = "ADU";
                                            //wcod = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                            wcod = "205";
                                            wnombre = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                            wnombre = wnombre.Replace("/", " ").Replace("%", " ").Replace("*", " ").Replace("#", " ").Replace("+", " ").Replace("-", " ");
                                            wimpo = item[11].ToString() == string.Empty || item[11].ToString() == string.Empty ? string.Empty : item[11].ToString().Trim().ToUpper();
                                            wfijo = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();

                                            string[] wnom = wcod.Split('-');

                                            rgFile = DTNegocio.NewRow();

                                            rgFile["NUMERO_CT"] = numeroct;
                                            rgFile["CODIGO"] = wnom[0].Trim();
                                            rgFile["MODALIDAD"] = wmodo;


                                            wnom = wimpo.Split('-');
                                            wconv = wnom[0];
                                            if (wconv == "1")
                                            {
                                                rgFile["IB"] = 1;
                                                rgFile["CODIGOGP"] = "08";
                                            }
                                            else
                                            {
                                                rgFile["IB"] = 0;
                                                rgFile["CODIGOGP"] = "10";
                                            }

                                            wlinea = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? string.Empty : item[3].ToString().Trim().ToUpper();

                                            rgFile["LINEA"] = wlinea;
                                            if (wlinea.Contains("-"))
                                            {
                                                wnom = wlinea.Split('-');
                                                rgFile["LINEA"] = wnom[1].Trim();
                                            }

                                            rgFile["NOMBRE"] = "";
                                            if (wnombre != "")
                                            {
                                                rgFile["NOMBRE"] = wnombre;
                                            }
                                            else
                                            {
                                                if (wcod.Contains("-"))
                                                {
                                                    wnom = wcod.Split('-');
                                                    rgFile["NOMBRE"] = wnom[1];
                                                }
                                            }


                                            rgFile["AGENTE"] = "";
                                            rgFile["PTO_ORI"] = "";
                                            rgFile["PTO_DES"] = "";
                                            cadobserva = item[12].ToString() == string.Empty || item[12].ToString() == string.Empty ? string.Empty : item[12].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "");
                                            rgFile["OBSERVA"] = cadobserva;
                                            rgFile["MINIMA"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? 0 : ConvertNum(item[5].ToString());
                                            rgFile["MARGEN_MINIMA"] = 0;
                                            rgFile["VALOR"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                            cadobserva = item[13].ToString() == string.Empty || item[13].ToString() == string.Empty ? string.Empty : item[13].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "");
                                            rgFile["COMENTARIO"] = cadobserva;
                                            rgFile["COMODITY"] = "";
                                            rgFile["MONEDA"] = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                            rgFile["FECHA"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[9].ToString());
                                            rgFile["F_VALIDA"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[10].ToString());
                                            wnom = wimpo.Split('-');
                                            rgFile["IB"] = wnom[0];
                                            rgFile["COBRO_POR"] = item[8].ToString() == string.Empty || item[8].ToString() == string.Empty ? string.Empty : item[8].ToString().Trim().ToUpper();
                                            rgFile["MARGEN_SUGERIDO"] = item[7].ToString() == string.Empty || item[7].ToString() == null ? 0 : ConvertNum(item[7].ToString());
                                            rgFile["NUM_ITEM"] = cuenta;
                                            rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                            wnom = wfijo.Split('-');
                                            rgFile["CARGO_FIJO"] = wnom[0];
                                            rgFile["CNTR20"] = 0;
                                            rgFile["CNTR40"] = 0;
                                            rgFile["CNTR45"] = 0;
                                            rgFile["LTL"] = 0;

                                            DTNegocio.Rows.Add(rgFile);
                                            cuenta++;
                                        }
                                    }
                                    break;

                                case "OTM$": case "DTA$": case "URBANO$": case "NACIONALIZADO$": case "LTL$":
                                    
                                    string modot = "";
                                    string elnombre = "";
                                    if (rhoja["TABLE_NAME"].ToString() == "OTM$")
                                    {
                                        if (DT_Excel.Rows.Count > 0)
                                        {
                                            sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE MODALIDAD='OTM' AND CODIGOGP='07'";
                                            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                            conn.Open();
                                            sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                            sqlcomando.ExecuteNonQuery();
                                            conn.Close();
                                            modot = "OTM";
                                        }
                                    }

                                    if (rhoja["TABLE_NAME"].ToString() == "DTA$")
                                    {
                                        if (DT_Excel.Rows.Count > 0)
                                        {
                                            sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE MODALIDAD='DTA' AND CODIGOGP='07'";
                                            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                            conn.Open();
                                            sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                            sqlcomando.ExecuteNonQuery();
                                            conn.Close();
                                            modot = "DTA";
                                        }
                                    }
                                    if (rhoja["TABLE_NAME"].ToString() == "URBANO$")
                                    {
                                        if (DT_Excel.Rows.Count > 0)
                                        {
                                            sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE MODALIDAD='URB' AND CODIGOGP='07'";
                                            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                            conn.Open();
                                            sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                            sqlcomando.ExecuteNonQuery();
                                            conn.Close();
                                            modot = "URB";
                                        }
                                    }
                                    if (rhoja["TABLE_NAME"].ToString() == "NACIONALIZADO$")
                                    {
                                        if (DT_Excel.Rows.Count > 0)
                                        {
                                            sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE MODALIDAD='NAC' AND CODIGOGP='07'";
                                            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                            conn.Open();
                                            sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                            sqlcomando.ExecuteNonQuery();
                                            conn.Close();
                                            modot = "NAC";
                                        }
                                    }
                                    if (rhoja["TABLE_NAME"].ToString() == "LTL$")
                                    {
                                        if (DT_Excel.Rows.Count > 0)
                                        {
                                            sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE MODALIDAD='LTL' AND CODIGOGP='07'";
                                            conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                            conn.Open();
                                            sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                            sqlcomando.ExecuteNonQuery();
                                            conn.Close();
                                            modot = "LTL";
                                        }
                                    }
                                    foreach (DataRow item in DT_Excel.Rows)
                                    {
                                        try
                                        {

                                        
                                            if (item[0].ToString() != "")
                                            {
                                                
                                                wcod = "205";
                                                wnombre = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                                wnombre = wnombre.Replace("/", " ").Replace("%", " ").Replace("*", " ").Replace("#", " ").Replace("+", " ").Replace("-", " ");
                                                wimpo = item[13].ToString() == string.Empty || item[13].ToString() == string.Empty ? string.Empty : item[13].ToString().Trim().ToUpper();
                                                wfijo = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();
                                                string[] wnom = wcod.Split('-');

                                                rgFile = DTNegocio.NewRow();

                                                rgFile["NUMERO_CT"] = numeroct;
                                                rgFile["CODIGO"] = wnom[0].Trim();
                                                rgFile["MODALIDAD"] = modot;
                                                rgFile["LINEA"] = "";

                                                wconv = "07";
                                                rgFile["CODIGOGP"] = wconv;

                                                //**************en la plantilla de excel no cargaron el proveedor
                                                wlinea = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? string.Empty : item[3].ToString().Trim().ToUpper();
                                                rgFile["LINEA"] = wlinea;

                                                if (wlinea.Contains("-"))
                                                {
                                                    wnom = wlinea.Split('-');
                                                    rgFile["LINEA"] = wnom[1].Trim();
                                                }

                                                rgFile["COMENTARIO"] = "";
                                                cadobserva = item[15].ToString() == string.Empty || item[15].ToString() == string.Empty ? string.Empty : item[15].ToString().Trim().ToUpper();
                                                cadobserva = cadobserva.Replace("&", "Y");
                                                cadobserva = cadobserva.Replace("/", "");
                                                cadobserva = cadobserva.Replace("'", "");
                                                cadobserva = cadobserva.Replace("#", "");
                                                rgFile["OBSERVA"] = cadobserva;
                                                rgFile["LTL"] = 0;

                                                if (modot == "DTA" || modot == "URB" || modot == "NAC" || modot == "LTL")
                                                {
                                                    if(modot != "LTL")
                                                        rgFile["LTL"] = item[16].ToString() == string.Empty || item[16].ToString() == null ? 0 : ConvertNum(item[16].ToString());

                                                    wconv = "07";
                                                    rgFile["CODIGOGP"] = wconv;
                                                    rgFile["COMENTARIO"] = item[15].ToString() == string.Empty || item[15].ToString() == string.Empty ? string.Empty : item[15].ToString().Trim().ToUpper();
                                                    rgFile["OBSERVA"] = item[14].ToString() == string.Empty || item[14].ToString() == string.Empty ? string.Empty : item[14].ToString().Trim().ToUpper();
                                                }

                                                if (modot == "OTM")
                                                {
                                                    wconv = "07";
                                                    rgFile["CODIGOGP"] = wconv;
                                                    rgFile["COMENTARIO"] = item[16].ToString() == string.Empty || item[16].ToString() == string.Empty ? string.Empty : item[16].ToString().Trim().ToUpper();
                                                    rgFile["OBSERVA"] = item[15].ToString() == string.Empty || item[15].ToString() == string.Empty ? string.Empty : item[15].ToString().Trim().ToUpper();
                                                    rgFile["LTL"] = item[17].ToString() == string.Empty || item[17].ToString() == null ? 0 : ConvertNum(item[17].ToString());
                                                    elnombre = item[18].ToString() == string.Empty || item[18].ToString() == string.Empty ? string.Empty : item[18].ToString().Trim().ToUpper();

                                                }

                                                rgFile["NOMBRE"] = wnombre;

                                                if (elnombre != "")
                                                {
                                                    rgFile["NOMBRE"] = elnombre;
                                                }

                                                //rgFile["NOMBRE"] = "";

                                                //if (elnombre != "")
                                                //{
                                                //    rgFile["NOMBRE"] = elnombre;
                                                //}
                                                //else
                                                //{
                                                //    if (wcod.Contains("-"))
                                                //    {
                                                //        wnom = wcod.Split('-');
                                                //        rgFile["NOMBRE"] = wnom[1];
                                                //    }
                                                //}

                                                rgFile["AGENTE"] = "";
                                                rgFile["PTO_ORI"] = "";
                                                if(modot=="OTM")
                                                {
                                                    rgFile["PTO_DES"] = item[14].ToString() == string.Empty || item[14].ToString() == string.Empty ? string.Empty : item[14].ToString().Trim().ToUpper();
                                                }
                                                else
                                                {
                                                    rgFile["PTO_DES"] = "";
                                                }
                                            
                                                rgFile["MINIMA"] = 0;
                                                rgFile["MARGEN_MINIMA"] = 0;
                                                rgFile["VALOR"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? 0 : ConvertNum(item[5].ToString());
                                                rgFile["COMODITY"] = "";
                                                rgFile["MONEDA"] = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                                rgFile["FECHA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[11].ToString());
                                                rgFile["F_VALIDA"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[12].ToString());
                                                rgFile["IB"] = 1;
                                                rgFile["COBRO_POR"] = item[10].ToString() == string.Empty || item[10].ToString() == string.Empty ? string.Empty : item[10].ToString().Trim().ToUpper();
                                                rgFile["MARGEN_SUGERIDO"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                                rgFile["NUM_ITEM"] = cuenta;
                                                rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                                wnom = wfijo.Split('-');
                                                rgFile["CARGO_FIJO"] = wnom[0];
                                                rgFile["CNTR20"] = item[7].ToString() == string.Empty || item[7].ToString() == null ? 0 : ConvertNum(item[7].ToString());
                                                rgFile["CNTR40"] = item[8].ToString() == string.Empty || item[8].ToString() == null ? 0 : ConvertNum(item[8].ToString());
                                                rgFile["CNTR45"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? 0 : ConvertNum(item[9].ToString());
                                                

                                                DTNegocio.Rows.Add(rgFile);
                                                cuenta++;
                                            }
                                        }
                                        catch(Exception ex)
                                        {
                                            int J = 1;
                                        }
                                    }
                                    break;

                                case "ULS_HANDLING$":

                                    sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE CODIGOGP='02'";
                                    conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                    conn.Open();
                                    sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                    sqlcomando.ExecuteNonQuery();
                                    conn.Close();

                                    foreach (DataRow item in DT_Excel.Rows)
                                    {
                                        if (item[1].ToString() != "")
                                        {
                                            
                                            wmodo = item[1].ToString() == string.Empty || item[1].ToString() == string.Empty ? string.Empty : item[1].ToString().Trim().ToUpper();
                                            wcod = "205";
                                            wnombre = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                            wnombre = wnombre.Replace("/", " ").Replace("%", " ").Replace("*", " ").Replace("#", " ").Replace("+", " ").Replace("-", " ");
                                            wimpo = item[10].ToString() == string.Empty || item[10].ToString() == string.Empty ? string.Empty : item[10].ToString().Trim().ToUpper();
                                            wfijo = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();

                                            string[] wnom = wcod.Split('-');

                                            rgFile = DTNegocio.NewRow();

                                            rgFile["NUMERO_CT"] = numeroct;
                                            rgFile["CODIGO"] = wnom[0];
                                            rgFile["MODALIDAD"] = wmodo;
                                            rgFile["LINEA"] = "";

                                            wconv = "02";
                                            rgFile["CODIGOGP"] = wconv;

                                            rgFile["NOMBRE"] = wnombre;
                                            //rgFile["NOMBRE"] = "";
                                            //if (wcod.Contains("-"))
                                            //{
                                            //    wnom = wcod.Split('-');
                                            //    rgFile["NOMBRE"] = wnom[1];
                                            //}

                                            rgFile["AGENTE"] = "";
                                            rgFile["PTO_ORI"] = "";
                                            rgFile["PTO_DES"] = item[13].ToString() == string.Empty || item[13].ToString() == string.Empty ? string.Empty : item[13].ToString().Trim().ToUpper();
                                            rgFile["OBSERVA"] = item[11].ToString() == string.Empty || item[11].ToString() == string.Empty ? string.Empty : item[11].ToString().Trim().ToUpper();
                                            rgFile["MINIMA"] = item[4].ToString() == string.Empty || item[4].ToString() == null ? 0 : ConvertNum(item[4].ToString());
                                            rgFile["MARGEN_MINIMA"] = 0;
                                            rgFile["VALOR"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? 0 : ConvertNum(item[5].ToString());
                                            rgFile["COMENTARIO"] = item[11].ToString() == string.Empty || item[11].ToString() == string.Empty ? string.Empty : item[11].ToString().Trim().ToUpper();
                                            rgFile["COMODITY"] = "";
                                            rgFile["MONEDA"] = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? string.Empty : item[3].ToString().Trim().ToUpper();
                                            rgFile["FECHA"] = item[8].ToString() == string.Empty || item[8].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[8].ToString());
                                            rgFile["F_VALIDA"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[9].ToString());
                                            wnom = wimpo.Split('-');
                                            rgFile["IB"] = wnom[0];
                                            rgFile["COBRO_POR"] = item[7].ToString() == string.Empty || item[7].ToString() == string.Empty ? string.Empty : item[7].ToString().Trim().ToUpper();
                                            rgFile["MARGEN_SUGERIDO"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? 0 : ConvertNum(item[6].ToString());
                                            rgFile["NUM_ITEM"] = cuenta;
                                            rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                            wnom = wfijo.Split('-');
                                            rgFile["CARGO_FIJO"] = wnom[0];
                                            rgFile["CNTR20"] = 0;
                                            rgFile["CNTR40"] = 0;
                                            rgFile["CNTR45"] = 0;
                                            rgFile["LTL"] = 0;

                                            DTNegocio.Rows.Add(rgFile);
                                            cuenta++;
                                        }
                                    }
                                    break;

                                case "ZIPCODE":

                                    string[] wmodal;

                                    if (DT_Excel.Rows.Count > 0)
                                    {
                                        DataRow witem = DT_Excel.Rows[0];   

                                        string wzipc= witem[22].ToString() == string.Empty || witem[22].ToString() == string.Empty ? string.Empty : witem[22].ToString().Trim().ToUpper();

                                        wmodo = witem[7].ToString() == string.Empty || witem[7].ToString() == string.Empty ? string.Empty : witem[7].ToString().Trim().ToUpper();
                                        if (wmodo.Contains("-"))
                                        {
                                            wmodal = wmodo.Split('-');
                                            wmodo = wmodal[0];
                                        }

                                        sqlUpdateCommand = "UPDATE TARIFA_ADICIONALES SET F_VALIDA='" + xfecha + "' WHERE MODALIDAD='" + wmodo +"' AND CODIGOGP='15' AND ZIPCODE='" + wzipc + "'";
                                        conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                                        conn.Open();
                                        sqlcomando = new SqlCommand(sqlUpdateCommand, conn);
                                        sqlcomando.ExecuteNonQuery();
                                        conn.Close();
                                    }



                                    foreach (DataRow item in DT_Excel.Rows)
                                    {
                                        if (item[0].ToString() != "")
                                        {
                                            wmodo = item[7].ToString() == string.Empty || item[7].ToString() == string.Empty ? string.Empty : item[7].ToString().Trim().ToUpper();
                                            if (wmodo.Contains("-"))
                                            {
                                                wmodal = wmodo.Split('-');
                                                wmodo = wmodal[0];
                                            }

                                            wcod = "205";
                                            wnombre = item[1].ToString() == string.Empty || item[1].ToString() == string.Empty ? string.Empty : item[1].ToString().Trim().ToUpper();
                                            wnombre = wnombre.Replace("/", " ").Replace("%", " ").Replace("*", " ").Replace("#", " ").Replace("+", " ").Replace("-", " ");
                                            wimpo = item[21].ToString() == string.Empty || item[21].ToString() == string.Empty ? string.Empty : item[21].ToString().Trim().ToUpper();
                                            wfijo = item[16].ToString() == string.Empty || item[16].ToString() == string.Empty ? string.Empty : item[16].ToString().Trim().ToUpper();

                                            string wtipocntr = item[13].ToString() == string.Empty || item[13].ToString() == null ? string.Empty : item[13].ToString().Trim().ToUpper();

                                            if (wtipocntr.Contains("-"))
                                            {
                                                string[] tipocntr = wtipocntr.Split('-');
                                                wtipocntr = tipocntr[0];
                                            }

                                            string[] wnom ;

                                            rgFile = DTNegocio.NewRow();

                                            wlinea = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();
                                            if (wlinea.Contains("-"))
                                            {
                                                wnom = wlinea.Split('-');
                                                rgFile["LINEA"] = wnom[1];
                                            }

                                            rgFile["NUMERO_CT"] = numeroct;
                                            rgFile["CODIGO"] = wcod;
                                            rgFile["MODALIDAD"] = wmodo;
                                            wconv = "01";
                                            rgFile["CODIGOGP"] = "15";
                                            rgFile["AGENTE"] = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                            rgFile["NOMBRE"] = wnombre;

                                            rgFile["PTO_ORI"] = "";
                                            rgFile["PTO_DES"] = item[23].ToString() == string.Empty || item[23].ToString() == string.Empty ? string.Empty : item[23].ToString().Trim().ToUpper();
                                            cadobserva = item[20].ToString() == string.Empty || item[20].ToString() == string.Empty ? string.Empty : item[20].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "").Replace("*", "");
                                            rgFile["OBSERVA"] = cadobserva;
                                            rgFile["MINIMA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? 0 : ConvertNum(item[11].ToString());
                                            rgFile["MARGEN_MINIMA"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? 0 : ConvertNum(item[12].ToString());
                                            rgFile["VALOR"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? 0 : ConvertNum(item[9].ToString());
                                            rgFile["MARGEN_SUGERIDO"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? 0 : ConvertNum(item[10].ToString());

                                            cadobserva = item[19].ToString() == string.Empty || item[19].ToString() == string.Empty ? string.Empty : item[19].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "").Replace("*", "");
                                            rgFile["COMENTARIO"] = cadobserva;
                                            rgFile["COMODITY"] = "";
                                            rgFile["MONEDA"] = item[8].ToString() == string.Empty || item[8].ToString() == string.Empty ? string.Empty : item[8].ToString();
                                            rgFile["FECHA"] = item[17].ToString() == string.Empty || item[17].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[17].ToString());
                                            rgFile["F_VALIDA"] = item[18].ToString() == string.Empty || item[18].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[18].ToString());

                                            wnom = wimpo.Split('-');
                                            rgFile["IB"] = wnom[0];
                                            rgFile["COBRO_POR"] = item[15].ToString() == string.Empty || item[15].ToString() == string.Empty ? string.Empty : item[15].ToString().Trim().ToUpper();
                                            rgFile["NUM_ITEM"] = cuenta;
                                            rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();

                                            wnom = wfijo.Split('-');
                                            rgFile["CARGO_FIJO"] = wnom[0];
                                            rgFile["TIPOCNTR"] = wtipocntr;
                                            rgFile["TAMANO"] = item[14].ToString() == string.Empty || item[14].ToString() == string.Empty ? string.Empty : item[14].ToString().Trim().ToUpper();
                                            rgFile["CNTR20"] = 0;
                                            rgFile["CNTR40"] = 0;
                                            rgFile["CNTR45"] = 0;
                                            rgFile["LTL"] = 0;
                                            rgFile["ZIPCODE"] = item[22].ToString() == string.Empty || item[22].ToString() == string.Empty ? string.Empty : item[22].ToString().Trim().ToUpper();

                                            DTNegocio.Rows.Add(rgFile);
                                            cuenta++;
                                        }
                                    }
                                    break;

                            }
                        }
                        catch (Exception ex)
                        {
                            estructura = false;
                            return DTNegocio;
                        }
                    }
                }

                DTNegocio.AcceptChanges();
                RdDetalle.DataSource = DTNegocio;
                RdDetalle.DataBind();
                return DTNegocio;
             }

            else
            {
                return DTNegocio;
            }

        }

        DataTable ObtenerExcel_Cargos_ORIGEN_DESTINO(string ruta)
        {
            DataTable DT_Excel = new DataTable();
            DataTable DTNegocio = new DataTable();
            GeneralEntid.UsuarioDTO persona = (GeneralEntid.UsuarioDTO)Session["Persona"];
            string sqlSelectCommand = "";

            string numeroct = "";
            int cuenta = 1;


            if (ruta.Length > 0)
            {

                string Comando = "";

                DtTarifasValidas.Clear();
                Comando = "SELECT * FROM TARIFA_ADICIONALES WHERE F_VALIDA>=GETDATE()";
                DtTarifasValidas = GetData(Comando);

                sqlSelectCommand = "SELECT * FROM TARIFA_ADICIONALES WHERE 1=2";
                DTNegocio = genraldat.ConsultQueryDT(sqlSelectCommand, empresa);

                Comando = "EXEC Sp_Devuelve_CodigoTarifa 'COD'";
                DataTable dtConsec = new DataTable();
                dtConsec = GetData(Comando);
                numeroct = "COD" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                Comando = "SELECT * FROM TARIFA_ADICIONALES WHERE 1=2";
                TarifasLCL = GetData(Comando);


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
                OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
                //string hoja = hojas.Rows[0]["TABLE_NAME"].ToString().Trim().ToUpper();
                //oCmd.CommandText = "SELECT * FROM [" + hoja + "]";
                //string hoja = hojas.Rows[0]["TABLE_NAME"].ToString().Trim().ToUpper();
                DataRow[] hoja = hojas.Select("TABLE_NAME like '%Hoja%'", "");
                oCmd.CommandText = "SELECT * FROM [" + hoja[0]["TABLE_NAME"].ToString() + "]";
                oCmd.Connection = oConn;
                oDa.SelectCommand = oCmd;
                oDa.Fill(DT_Excel);   
                oConn.Close();

                if (DT_Excel.Columns.Count > 0)
                {
                    try
                    {
                        DataRow rgFile;

                        foreach (DataRow item in DT_Excel.Rows)
                        {
                            if (item[0].ToString() != "")
                            {
                                string wconv = "", wlinea = "", wmodo = "", wcod = "", wimpo = "", wfijo = "", Proveedor = "", cliente = "", modalidad="", nomRecargo="", cadobserva="", pais="", origen="", destino="", fechaVal="", fecha ="", codigogp="",zipcode="",wnombre="";
                                string[] cad1;
                                string[] cadena;
                                decimal valcntr = 0;

                                cliente = item[0].ToString() == string.Empty || item[0].ToString() == string.Empty ? string.Empty : item[0].ToString().Trim().ToUpper();
                                wcod = "205";
                                wnombre = item[1].ToString() == string.Empty || item[1].ToString() == string.Empty ? string.Empty : item[1].ToString().Trim().ToUpper();
                                wnombre = wnombre.Replace("/", " ").Replace("%", " ").Replace("*", " ").Replace("#", " ").Replace("+", " ").Replace("-", " ");
                                nomRecargo = wnombre;
                                //nomRecargo = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();
                                Proveedor = item[2].ToString() == string.Empty || item[2].ToString() == string.Empty ? string.Empty : item[2].ToString().Trim().ToUpper();
                                wmodo = item[7].ToString();
                                wimpo = item[22].ToString() == string.Empty || item[22].ToString() == string.Empty ? string.Empty : item[22].ToString().Trim().ToUpper();
                                wfijo = item[17].ToString() == string.Empty || item[17].ToString() == string.Empty ? string.Empty : item[17].ToString().Trim().ToUpper();
                                origen = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? "" : item[3].ToString().Trim().ToUpper();
                                DateTime wfec = item[18].ToString() == string.Empty || item[18].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[18].ToString());
                                DateTime xfval = item[19].ToString() == string.Empty || item[19].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[19].ToString());
                                zipcode = item[23].ToString() == string.Empty || item[23].ToString() == string.Empty ? string.Empty : item[23].ToString().Trim().ToUpper();
                                fechaVal = xfval.Year.ToString() +"/"+ xfval.Month.ToString().Trim().PadLeft(2, '0') + "/" + xfval.Day.ToString().Trim().PadLeft(2, '0');
                                fecha = wfec.Year.ToString() + "/" + wfec.Month.ToString().Trim().PadLeft(2, '0') + "/" + wfec.Day.ToString().Trim().PadLeft(2, '0');
                                modalidad = wmodo;

                                if (wmodo.Contains("-"))
                                {
                                    cadena = wmodo.Split('-');
                                    modalidad = cadena[0];
                                }
                                if (Proveedor.Contains(","))
                                {
                                    cadena = Proveedor.Split(',');
                                    wlinea = cadena[0];        // usar este campo para el proveedor cuando es la linea
                                }

                                if (Proveedor.Contains("-"))
                                {
                                    cadena = Proveedor.Split('-');
                                    wlinea = cadena[1];        // usar este campo para el proveedor cuando es un nit
                                }

                                origen = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? "" : item[3].ToString().Trim().ToUpper();
                                destino = item[5].ToString() == string.Empty || item[5].ToString() == string.Empty ? "" : item[5].ToString().Trim().ToUpper();

                                pais = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                if (pais != "" && pais.Contains("-") && origen != "")
                                {
                                    cadena = pais.Split('-');
                                    origen = origen + "," + cadena[0];
                                }

                                
                                if (pais != "" && pais.Contains("-") && destino != "")
                                {
                                    cadena = pais.Split('-');
                                    destino = destino + "," + cadena[0];
                                }

                                cad1 = wimpo.Split('-');
                                cadena = wfijo.Split('-');

                                string condicion = "";

                                if (zipcode != string.Empty)     //  verifica si es zipcode o servicios en origen   15=Zipcode   18=Serv Origen /Destino
                                {
                                    condicion = "CODIGOGP = '15' AND LINEA = '" + wlinea + "' AND AGENTE = '" + cliente + "' AND NOMBRE = '" + nomRecargo + "' AND PTO_ORI = '" + origen + "' AND PTO_DES = '" + destino + "' AND MODALIDAD = '" + modalidad + "' AND F_VALIDA = '" + fechaVal + "' AND FECHA = '" + fecha + "' AND IB = " + cad1[0] + " AND CARGO_FIJO = " + cadena[0];
                                    codigogp = "15";
                                }
                                else
                                {
                                    condicion = "CODIGOGP = '18' AND LINEA = '" + wlinea + "' AND AGENTE = '" + cliente + "' AND NOMBRE = '" + nomRecargo + "' AND PTO_ORI = '" + origen + "' AND PTO_DES = '" + destino + "' AND MODALIDAD = '" + modalidad + "' AND F_VALIDA = '" + fechaVal + "' AND FECHA = '" + fecha + "' AND IB = " + cad1[0] + " AND CARGO_FIJO = " + cadena[0];
                                    codigogp = "18";
                                }
                                DataRow[] rfbusca = DtTarifasValidas.Select(condicion, "");
                                if (rfbusca.Length == 0)
                                {
                                    if (modalidad != "FCL")
                                    {
                                        string[] xnom ;

                                        rgFile = DTNegocio.NewRow();

                                        rgFile["NUMERO_CT"] = numeroct;
                                        rgFile["CODIGO"] = wcod;
                                        rgFile["MODALIDAD"] = modalidad;
                                        rgFile["LINEA"] = "";        // usar este campo para el proveedor
                                        if (Proveedor.Contains(","))
                                        {
                                            cadena = Proveedor.Split(',');
                                            rgFile["LINEA"] = cadena[0];        // usar este campo para el proveedor
                                        }

                                        if (Proveedor.Contains("-"))
                                        {
                                            cadena = Proveedor.Split('-');
                                            rgFile["LINEA"] = cadena[1];
                                            wlinea = cadena[1];        // usar este campo para el proveedor cuando es un nit
                                        }

                                        rgFile["CODIGOGP"] = codigogp;

                                        rgFile["NOMBRE"] = wnombre;
                                        //if (nomRecargo != "")
                                        //{
                                        //    rgFile["NOMBRE"] = nomRecargo;
                                        //}
                                        //else
                                        //{
                                        //    if (wcod.Contains("-"))
                                        //    {
                                        //        xnom = wcod.Split('-');
                                        //        rgFile["NOMBRE"] = xnom[1];
                                        //    }
                                        //}

                                        rgFile["AGENTE"] = cliente;     // usar este campo para el cliente
                                        rgFile["PTO_ORI"] = "";
                                        origen = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? "" : item[3].ToString().Trim().ToUpper();
                                        pais = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                        if (pais != "" && pais.Contains("-") && origen != "")
                                        {
                                            cadena = pais.Split('-');
                                            origen = origen + "," + cadena[0];
                                            rgFile["PTO_ORI"] = origen;
                                        }

                                        rgFile["PTO_DES"] = "";
                                        destino = item[5].ToString() == string.Empty || item[5].ToString() == string.Empty ? "" : item[5].ToString().Trim().ToUpper();
                                        pais = item[6].ToString() == string.Empty || item[6].ToString() == string.Empty ? string.Empty : item[6].ToString().Trim().ToUpper();
                                        if (pais != "" && pais.Contains("-") && destino != "")
                                        {
                                            cadena = pais.Split('-');
                                            destino = destino + "," + cadena[0];
                                            rgFile["PTO_DES"] = destino;
                                        }

                                        cadobserva = item[20].ToString() == string.Empty || item[20].ToString() == string.Empty ? string.Empty : item[20].ToString().Trim().ToUpper();
                                        cadobserva = cadobserva.Replace("&", "Y");
                                        cadobserva = cadobserva.Replace("/", "");
                                        cadobserva = cadobserva.Replace("'", "");
                                        cadobserva = cadobserva.Replace("#", "");
                                        rgFile["OBSERVA"] = cadobserva;

                                        cadobserva = item[21].ToString() == string.Empty || item[21].ToString() == string.Empty ? string.Empty : item[21].ToString().Trim().ToUpper();
                                        cadobserva = cadobserva.Replace("&", "Y");
                                        cadobserva = cadobserva.Replace("/", "");
                                        cadobserva = cadobserva.Replace("'", "");
                                        cadobserva = cadobserva.Replace("#", "");
                                        rgFile["COMENTARIO"] = cadobserva;

                                        rgFile["VALOR"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? 0 : ConvertNum(item[9].ToString());
                                        rgFile["MARGEN_SUGERIDO"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? 0 : ConvertNum(item[10].ToString());
                                        rgFile["MINIMA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? 0 : ConvertNum(item[11].ToString());
                                        rgFile["MARGEN_MINIMA"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? 0 : ConvertNum(item[12].ToString());
                                        rgFile["COMODITY"] = "";
                                        rgFile["MONEDA"] = item[8].ToString() == string.Empty || item[8].ToString() == string.Empty ? string.Empty : item[8].ToString();
                                        rgFile["FECHA"] = item[18].ToString() == string.Empty || item[18].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[18].ToString());
                                        rgFile["F_VALIDA"] = item[19].ToString() == string.Empty || item[19].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[19].ToString());

                                        xnom = wimpo.Split('-');
                                        rgFile["IB"] = xnom[0];

                                        rgFile["COBRO_POR"] = item[16].ToString() == string.Empty || item[16].ToString() == string.Empty ? string.Empty : item[16].ToString().Trim().ToUpper();
                                        rgFile["NUM_ITEM"] = cuenta;
                                        rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                        xnom = wfijo.Split('-');
                                        rgFile["CARGO_FIJO"] = xnom[0];
                                        rgFile["CNTR20"] = item[13].ToString() == string.Empty || item[13].ToString() == null ? 0 : ConvertNum(item[13].ToString());
                                        rgFile["CNTR40"] = item[14].ToString() == string.Empty || item[14].ToString() == null ? 0 : ConvertNum(item[14].ToString());
                                        rgFile["CNTR45"] = item[15].ToString() == string.Empty || item[15].ToString() == null ? 0 : ConvertNum(item[15].ToString());
                                        rgFile["LTL"] = 0;
                                        rgFile["ZIPCODE"] = zipcode;

                                        DTNegocio.Rows.Add(rgFile);
                                        cuenta++;
                                    }
                                    else
                                    {
                                        valcntr =  item[13].ToString() == string.Empty || item[13].ToString() == null ? 0 : ConvertNum(item[13].ToString());
                                        string[] wnom ;

                                        if (valcntr > 0)
                                        {
                                            rgFile = DTNegocio.NewRow();

                                            rgFile["NUMERO_CT"] = numeroct;
                                            rgFile["CODIGO"] = wcod;
                                            rgFile["MODALIDAD"] = modalidad;
                                            rgFile["LINEA"] = "";        // usar este campo para el proveedor
                                            if (Proveedor.Contains(","))
                                            {
                                                cadena = Proveedor.Split(',');
                                                rgFile["LINEA"] = cadena[0];        // usar este campo para el proveedor
                                            }

                                            if (Proveedor.Contains("-"))
                                            {
                                                cadena = Proveedor.Split('-');
                                                rgFile["LINEA"] = cadena[1];
                                                wlinea = cadena[1];        // usar este campo para el proveedor cuando es un nit
                                            }

                                            rgFile["CODIGOGP"] = codigogp;

                                            rgFile["NOMBRE"] = wnombre;
                                            //if (nomRecargo != "")
                                            //{
                                            //    rgFile["NOMBRE"] = nomRecargo;
                                            //}
                                            //else
                                            //{
                                            //    if (wcod.Contains("-"))
                                            //    {
                                            //        wnom = wcod.Split('-');
                                            //        rgFile["NOMBRE"] = wnom[1];
                                            //    }
                                            //}

                                            rgFile["AGENTE"] = cliente;     // usar este campo para el cliente
                                            rgFile["PTO_ORI"] = "";
                                            origen = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? "" : item[3].ToString().Trim().ToUpper();
                                            pais = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                            if (pais != "" && pais.Contains("-") && origen != "")
                                            {
                                                cadena = pais.Split('-');
                                                origen = origen + "," + cadena[0];
                                                rgFile["PTO_ORI"] = origen;
                                            }

                                            rgFile["PTO_DES"] = "";
                                            destino = item[5].ToString() == string.Empty || item[5].ToString() == string.Empty ? "" : item[5].ToString().Trim().ToUpper();
                                            pais = item[6].ToString() == string.Empty || item[6].ToString() == string.Empty ? string.Empty : item[6].ToString().Trim().ToUpper();
                                            if (pais != "" && pais.Contains("-") && destino != "")
                                            {
                                                cadena = pais.Split('-');
                                                destino = destino + "," + cadena[0];
                                                rgFile["PTO_DES"] = destino;
                                            }

                                            cadobserva = item[20].ToString() == string.Empty || item[20].ToString() == string.Empty ? string.Empty : item[20].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "");
                                            rgFile["OBSERVA"] = cadobserva;

                                            cadobserva = item[21].ToString() == string.Empty || item[21].ToString() == string.Empty ? string.Empty : item[21].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "");
                                            rgFile["COMENTARIO"] = cadobserva;

                                            rgFile["VALOR"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? 0 : ConvertNum(item[9].ToString());
                                            rgFile["MARGEN_SUGERIDO"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? 0 : ConvertNum(item[10].ToString());
                                            rgFile["MINIMA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? 0 : ConvertNum(item[11].ToString());
                                            rgFile["MARGEN_MINIMA"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? 0 : ConvertNum(item[12].ToString());
                                            rgFile["COMODITY"] = "";
                                            rgFile["MONEDA"] = item[8].ToString() == string.Empty || item[8].ToString() == string.Empty ? string.Empty : item[8].ToString();
                                            rgFile["FECHA"] = item[18].ToString() == string.Empty || item[18].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[18].ToString());
                                            rgFile["F_VALIDA"] = item[19].ToString() == string.Empty || item[19].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[19].ToString());

                                            wnom = wimpo.Split('-');
                                            rgFile["IB"] = wnom[0];

                                            rgFile["COBRO_POR"] = item[16].ToString() == string.Empty || item[16].ToString() == string.Empty ? string.Empty : item[16].ToString().Trim().ToUpper();
                                            rgFile["NUM_ITEM"] = cuenta;
                                            rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                            wnom = wfijo.Split('-');
                                            rgFile["CARGO_FIJO"] = wnom[0];
                                            rgFile["CNTR20"] = item[13].ToString() == string.Empty || item[13].ToString() == null ? 0 : ConvertNum(item[13].ToString());
                                            rgFile["CNTR40"] = 0;
                                            rgFile["CNTR45"] = 0;
                                            rgFile["LTL"] = 0;
                                            rgFile["ZIPCODE"] = zipcode;

                                            DTNegocio.Rows.Add(rgFile);
                                            cuenta++;

                                            //*********************************
                                        }

                                        valcntr = 0;
                                        valcntr = item[14].ToString() == string.Empty || item[14].ToString() == null ? 0 : ConvertNum(item[14].ToString());
                                        if (valcntr > 0)
                                        {
                                            //wnom = wcod.Split('-');

                                            rgFile = DTNegocio.NewRow();

                                            rgFile["NUMERO_CT"] = numeroct;
                                            rgFile["CODIGO"] = wcod;
                                            rgFile["MODALIDAD"] = modalidad;
                                            if (Proveedor.Contains(","))
                                            {
                                                cadena = Proveedor.Split(',');
                                                rgFile["LINEA"] = cadena[0];        // usar este campo para el proveedor
                                            }

                                            if (Proveedor.Contains("-"))
                                            {
                                                cadena = Proveedor.Split('-');
                                                rgFile["LINEA"] = cadena[1];
                                                wlinea = cadena[1];        // usar este campo para el proveedor cuando es un nit
                                            }
                                            rgFile["CODIGOGP"] = codigogp;

                                            rgFile["NOMBRE"] = wnombre;
                                            //if (nomRecargo != "")
                                            //{
                                            //    rgFile["NOMBRE"] = nomRecargo;
                                            //}
                                            //else
                                            //{
                                            //    if (wcod.Contains("-"))
                                            //    {
                                            //        wnom = wcod.Split('-');
                                            //        rgFile["NOMBRE"] = wnom[1];
                                            //    }
                                            //}

                                            rgFile["AGENTE"] = cliente;     // usar este campo para el cliente
                                            rgFile["PTO_ORI"] = "";
                                            origen = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? "" : item[3].ToString().Trim().ToUpper();
                                            pais = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                            if (pais != "" && pais.Contains("-") && origen != "")
                                            {
                                                cadena = pais.Split('-');
                                                origen = origen + "," + cadena[0];
                                                rgFile["PTO_ORI"] = origen;
                                            }

                                            rgFile["PTO_DES"] = "";
                                            destino = item[5].ToString() == string.Empty || item[5].ToString() == string.Empty ? "" : item[5].ToString().Trim().ToUpper();
                                            pais = item[6].ToString() == string.Empty || item[6].ToString() == string.Empty ? string.Empty : item[6].ToString().Trim().ToUpper();
                                            if (pais != "" && pais.Contains("-") && destino != "")
                                            {
                                                cadena = pais.Split('-');
                                                destino = destino + "," + cadena[0];
                                                rgFile["PTO_DES"] = destino;
                                            }

                                            cadobserva = item[20].ToString() == string.Empty || item[20].ToString() == string.Empty ? string.Empty : item[20].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "");
                                            rgFile["OBSERVA"] = cadobserva;

                                            cadobserva = item[21].ToString() == string.Empty || item[21].ToString() == string.Empty ? string.Empty : item[21].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "");
                                            rgFile["COMENTARIO"] = cadobserva;

                                            rgFile["VALOR"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? 0 : ConvertNum(item[9].ToString());
                                            rgFile["MARGEN_SUGERIDO"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? 0 : ConvertNum(item[10].ToString());
                                            rgFile["MINIMA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? 0 : ConvertNum(item[11].ToString());
                                            rgFile["MARGEN_MINIMA"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? 0 : ConvertNum(item[12].ToString());
                                            rgFile["COMODITY"] = "";
                                            rgFile["MONEDA"] = item[8].ToString() == string.Empty || item[8].ToString() == string.Empty ? string.Empty : item[8].ToString();
                                            rgFile["FECHA"] = item[18].ToString() == string.Empty || item[18].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[18].ToString());
                                            rgFile["F_VALIDA"] = item[19].ToString() == string.Empty || item[19].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[19].ToString());

                                            wnom = wimpo.Split('-');
                                            rgFile["IB"] = wnom[0];

                                            rgFile["COBRO_POR"] = item[16].ToString() == string.Empty || item[16].ToString() == string.Empty ? string.Empty : item[16].ToString().Trim().ToUpper();
                                            rgFile["NUM_ITEM"] = cuenta;
                                            rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                            wnom = wfijo.Split('-');
                                            rgFile["CARGO_FIJO"] = wnom[0];
                                            rgFile["CNTR20"] = 0;
                                            rgFile["CNTR40"] = item[14].ToString() == string.Empty || item[14].ToString() == null ? 0 : ConvertNum(item[14].ToString());
                                            rgFile["CNTR45"] = 0;
                                            rgFile["LTL"] = 0;
                                            rgFile["ZIPCODE"] = zipcode;

                                            DTNegocio.Rows.Add(rgFile);
                                            cuenta++;
                                            //*************************************************
                                        }

                                        valcntr = 0;
                                        valcntr = item[15].ToString() == string.Empty || item[15].ToString() == null ? 0 : ConvertNum(item[15].ToString());
                                        if (valcntr > 0)
                                        {
                                            //wnom = wcod.Split('-');

                                            rgFile = DTNegocio.NewRow();

                                            rgFile["NUMERO_CT"] = numeroct;
                                            rgFile["CODIGO"] = wcod;
                                            rgFile["MODALIDAD"] = modalidad;

                                            if (Proveedor.Contains(","))
                                            {
                                                cadena = Proveedor.Split(',');
                                                rgFile["LINEA"] = cadena[0];        // usar este campo para el proveedor
                                            }

                                            if (Proveedor.Contains("-"))
                                            {
                                                cadena = Proveedor.Split('-');
                                                rgFile["LINEA"] = cadena[1];
                                                wlinea = cadena[1];        // usar este campo para el proveedor cuando es un nit
                                            }

                                            rgFile["CODIGOGP"] = codigogp;

                                            rgFile["NOMBRE"] = wnombre;
                                            //if (nomRecargo != "")
                                            //{
                                            //    rgFile["NOMBRE"] = nomRecargo;
                                            //}
                                            //else
                                            //{
                                            //    if (wcod.Contains("-"))
                                            //    {
                                            //        wnom = wcod.Split('-');
                                            //        rgFile["NOMBRE"] = wnom[1];
                                            //    }
                                            //}

                                            rgFile["AGENTE"] = cliente;     // usar este campo para el cliente
                                            rgFile["PTO_ORI"] = "";
                                            origen = item[3].ToString() == string.Empty || item[3].ToString() == string.Empty ? "" : item[3].ToString().Trim().ToUpper();
                                            pais = item[4].ToString() == string.Empty || item[4].ToString() == string.Empty ? string.Empty : item[4].ToString().Trim().ToUpper();
                                            if (pais != "" && pais.Contains("-") && origen != "")
                                            {
                                                cadena = pais.Split('-');
                                                origen = origen + "," + cadena[0];
                                                rgFile["PTO_ORI"] = origen;
                                            }

                                            rgFile["PTO_DES"] = "";
                                            destino = item[5].ToString() == string.Empty || item[5].ToString() == string.Empty ? "" : item[5].ToString().Trim().ToUpper();
                                            pais = item[6].ToString() == string.Empty || item[6].ToString() == string.Empty ? string.Empty : item[6].ToString().Trim().ToUpper();
                                            if (pais != "" && pais.Contains("-") && destino != "")
                                            {
                                                cadena = pais.Split('-');
                                                destino = destino + "," + cadena[0];
                                                rgFile["PTO_DES"] = destino;
                                            }

                                            cadobserva = item[20].ToString() == string.Empty || item[20].ToString() == string.Empty ? string.Empty : item[20].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "");
                                            rgFile["OBSERVA"] = cadobserva;

                                            cadobserva = item[21].ToString() == string.Empty || item[21].ToString() == string.Empty ? string.Empty : item[21].ToString().Trim().ToUpper();
                                            cadobserva = cadobserva.Replace("&", "Y");
                                            cadobserva = cadobserva.Replace("/", "");
                                            cadobserva = cadobserva.Replace("'", "");
                                            cadobserva = cadobserva.Replace("#", "");
                                            rgFile["COMENTARIO"] = cadobserva;

                                            rgFile["VALOR"] = item[9].ToString() == string.Empty || item[9].ToString() == null ? 0 : ConvertNum(item[9].ToString());
                                            rgFile["MARGEN_SUGERIDO"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? 0 : ConvertNum(item[10].ToString());
                                            rgFile["MINIMA"] = item[11].ToString() == string.Empty || item[11].ToString() == null ? 0 : ConvertNum(item[11].ToString());
                                            rgFile["MARGEN_MINIMA"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? 0 : ConvertNum(item[12].ToString());
                                            rgFile["COMODITY"] = "";
                                            rgFile["MONEDA"] = item[8].ToString() == string.Empty || item[8].ToString() == string.Empty ? string.Empty : item[8].ToString();
                                            rgFile["FECHA"] = item[18].ToString() == string.Empty || item[18].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[18].ToString());
                                            rgFile["F_VALIDA"] = item[19].ToString() == string.Empty || item[19].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[19].ToString());

                                            wnom = wimpo.Split('-');
                                            rgFile["IB"] = wnom[0];

                                            rgFile["COBRO_POR"] = item[16].ToString() == string.Empty || item[16].ToString() == string.Empty ? string.Empty : item[16].ToString().Trim().ToUpper();
                                            rgFile["NUM_ITEM"] = cuenta;
                                            rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                            wnom = wfijo.Split('-');
                                            rgFile["CARGO_FIJO"] = wnom[0];
                                            rgFile["CNTR20"] = 0;
                                            rgFile["CNTR40"] = 0;
                                            rgFile["CNTR45"] = item[15].ToString() == string.Empty || item[15].ToString() == null ? 0 : ConvertNum(item[15].ToString());
                                            rgFile["LTL"] = 0;
                                            rgFile["ZIPCODE"] = zipcode;

                                            DTNegocio.Rows.Add(rgFile);
                                            cuenta++;
                                        }
                                    }
                                }
                            }
                        }
 
                    }
                    catch (Exception ex)
                    {
                        estructura = false;
                        return DTNegocio;
                    }
                }

                DTNegocio.AcceptChanges();
                RdDetalle.DataSource = DTNegocio;
                RdDetalle.DataBind();
                return DTNegocio;
            }

            else
            {
                return DTNegocio;
            }

        }
        protected DataTable GetData(string query)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.Fill(DtConsulta);
            return DtConsulta;
        }

        DataTable ObtenerExcel_Cargos_ZIPCODE(string ruta)
        {
            DataTable DT_Excel = new DataTable();
            DataTable DTNegocio = new DataTable();
            GeneralEntid.UsuarioDTO persona = (GeneralEntid.UsuarioDTO)Session["Persona"];
            SqlConnection conn = new SqlConnection();

            string cadena = "";

            if (ruta.Length > 0)
            {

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
                OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });

                DataRow[] hoja = hojas.Select("TABLE_NAME like '%Hoja%'", "");
                oCmd.CommandText = "SELECT * FROM [" + hoja[0]["TABLE_NAME"].ToString() + "]";
                oCmd.Connection = oConn;
                oDa.SelectCommand = oCmd;
                oDa.Fill(DT_Excel);
                oConn.Close();


                if (DT_Excel.Columns.Count > 0)
                {
                    try
                    {

                        string sqlSelectCommand = "SELECT * FROM VALOR_MT_NEW WHERE 1=2";
                        DTNegocio = genraldat.ConsultQueryDT(sqlSelectCommand, empresa);
                        string Comando = "EXEC Sp_Devuelve_CodigoTarifa 'ZPC'";
                        DataTable dtConsec = new DataTable();
                        dtConsec = GetData(Comando);
                        string numeroct = "ZPC" + dtConsec.Rows[0]["NUMERO"].ToString().Trim().PadLeft(5, '0');

                        string cliente = "";
                        int cuenta = 1;
                        DateTime fechaTrue = DateTime.Today;

                        foreach (DataRow item in DT_Excel.Rows)
                        {
                            if (item[1].ToString().Trim() != null && item[1].ToString().Trim() != "")               //  verifica si hay informacion del negocio o registros en blanco
                            {
                                DataRow rgFile;

                                cliente = item[0].ToString().Trim();
  
                                string[] origen = item[3].ToString().Trim().Split(',');
                                string[] destino = item[4].ToString().Trim().Split(',');
                                string[] linea = item[9].ToString().Trim().Split(',');
                                string[] modal = item[11].ToString().Trim().Split('-');
                                string[] wimpo = item[26].ToString().Trim().Split('-');
                                string wtipocntr = item[15].ToString() == string.Empty || item[15].ToString() == null ? string.Empty : item[15].ToString().Trim().ToUpper();

                                if (wtipocntr.Contains("-"))
                                {
                                    string[] tipocntr = wtipocntr.Split('-');
                                    wtipocntr = tipocntr[0];
                                }

                                DateTime fechaValida = item[23].ToString() == string.Empty || item[23].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[23].ToString());

                                if (fechaTrue < fechaValida)
                                {
                                    rgFile = DTNegocio.NewRow();
                                    rgFile["NUMERO_CT"] = numeroct;
                                    rgFile["CODIGOGP"] = "15";
                                    rgFile["CODIGO"] = cuenta==1 ? "201" : "205";
                                    rgFile["LINEA"] = linea[0];
                                    rgFile["AGENTE"] = item[0].ToString() == string.Empty || item[0].ToString() == null ? string.Empty : item[0].ToString();
                                    rgFile["OBSERVA"] = item[24].ToString() == string.Empty || item[24].ToString() == null ? string.Empty : item[24].ToString();
                                    rgFile["COMENTARIO"] = item[25].ToString() == string.Empty || item[25].ToString() == null ? string.Empty : item[25].ToString();
                                    rgFile["CMINIMA"] = 0;
                                    rgFile["MINIMA"] = 0;
                                    rgFile["COSTO_VR"] = 0;
                                    rgFile["COSTO_PC"] = 0;
                                    rgFile["VENTA_VR"] = item[13].ToString() == string.Empty || item[13].ToString() == null ? 0 : ConvertNum(item[13].ToString());
                                    rgFile["VENTA_PC"] = 0;
                                    rgFile["NOMBRE"] = item[1].ToString() == string.Empty || item[1].ToString() == null ? string.Empty : item[1].ToString();
                                    rgFile["CNTR20"] = 0;
                                    rgFile["CNTR40"] = 0;
                                    rgFile["CNTR45"] = 0;
                                    rgFile["PTO_ORI"] = origen[2];
                                    rgFile["PTO_DES"] = destino[2];
                                    rgFile["CNTR40H"] = 0;
                                    rgFile["CNTR40H_C"] = 0;
                                    rgFile["CNTR40_C"] = 0;
                                    rgFile["CNTR20_C"] = 0;
                                    rgFile["CNTR45_C"] = 0;
                                    rgFile["FCL"] = 1;
                                    rgFile["LCL"] = 0;
                                    rgFile["BB"] = 0;
                                    rgFile["COMODITY"] = item[28].ToString() == string.Empty || item[28].ToString() == null ? "GENERAL" : item[28].ToString().Trim().ToUpper();
                                    rgFile["MONEDA"] = item[12].ToString() == string.Empty || item[12].ToString() == null ? string.Empty : item[12].ToString().Trim().ToUpper();
                                    rgFile["FRECU"] = item[29].ToString() == string.Empty || item[29].ToString() == null ? string.Empty : item[29].ToString().Trim().ToUpper();
                                    rgFile["DIASTRA"] = item[21].ToString() == string.Empty || item[21].ToString() == null ? string.Empty : item[21].ToString().Trim().ToUpper();
                                    rgFile["CONTRATO"] = item[10].ToString() == string.Empty || item[10].ToString() == null ? string.Empty : item[10].ToString().Trim().ToUpper();
                                    rgFile["TRANSBOR"] = "";
                                    rgFile["FECHA"] = item[22].ToString() == string.Empty || item[22].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[22].ToString());
                                    rgFile["F_VALIDA"] = item[23].ToString() == string.Empty || item[23].ToString() == null ? Convert.ToDateTime("1900/01/01") : Convert.ToDateTime(item[23].ToString());
                                    rgFile["IB"] = wimpo[0];
                                    rgFile["BLOQUEAR"] = 0;
                                    rgFile["COBRO_POR"] = item[17].ToString() == string.Empty || item[17].ToString() == null ? "GENERAL" : item[17].ToString().Trim().ToUpper();
                                    rgFile["MARGEN_SUGERIDO"] = item[14].ToString() == string.Empty || item[14].ToString() == null ? 0 : ConvertNum(item[14].ToString());
                                    rgFile["RECARGO_AGENTE"] = item[30].ToString() == string.Empty || item[30].ToString() == null ? 0 : ConvertNum(item[30].ToString());
                                    rgFile["DIAS_LIBRES_20"] = item[18].ToString() == string.Empty || item[18].ToString() == null ? 0 : ConvertNum(item[18].ToString());
                                    rgFile["DIAS_LIBRES_40"] = 0;
                                    rgFile["NUM_ITEM"] = cuenta;
                                    rgFile["CODIGO_CT"] = numeroct + cuenta.ToString().Trim().ToUpper();
                                    rgFile["NOR"] = 0;
                                    rgFile["BL"] = 0;
                                    rgFile["RELEASE"] = 0;
                                    rgFile["CARGO_FIJO"] = 2;
                                    rgFile["NUMERO_CONTRATO"] = item[27].ToString() == string.Empty || item[27].ToString() == null ? string.Empty : item[27].ToString().Trim().ToUpper();
                                    cadena = item[20].ToString() == string.Empty || item[20].ToString() == null ? string.Empty : item[20].ToString().Trim().ToUpper();
                                    cadena = cadena.Replace("&", "").Replace("'", "").Replace("/", " ");
                                    rgFile["VIA_PASAPOR"] = cadena;
                                    rgFile["ZIPCODE"] = item[6].ToString() == string.Empty || item[6].ToString() == null ? string.Empty : item[6].ToString().Trim().ToUpper();
                                    rgFile["DOOR"] = item[5].ToString() == string.Empty || item[5].ToString() == null ? string.Empty : item[5].ToString().Trim().ToUpper();
                                    rgFile["DELIVERY"] = item[8].ToString() == string.Empty || item[8].ToString() == null ? string.Empty : item[8].ToString().Trim().ToUpper();
                                    rgFile["TAMANO"] = item[16].ToString() == string.Empty || item[16].ToString() == null ? string.Empty : item[16].ToString().Trim().ToUpper();
                                    rgFile["TIPOCNTR"] = wtipocntr;

                                    DTNegocio.Rows.Add(rgFile);
                                    cuenta++;
                                }
                            }

                        }

                    }

                    catch (Exception ex)
                    {
                        estructura = false;
                        return DTNegocio;
                    }

                    DTNegocio.AcceptChanges();
                    RdDetalle.DataSource = DTNegocio;
                    RdDetalle.DataBind();
                    return DTNegocio;

                }
                else
                {
                    return DTNegocio;
                }
            }
            else
            {
                return DTNegocio;
            }
        }

    }
}


