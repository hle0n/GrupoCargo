using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System;
using System.Configuration;
using GrupoCargo.GeneralEntid;
using System.Linq;

namespace GrupoCargo.GenaralDao
{
    public class GeneralDAO : BaseDAO
    {
        public GeneralDAO()
            : base()
        {

        }

        public void InsGeneral(IList<GeneralDTO> general, string procedure)
        {
            sql = procedure;
            Command.CommandType = System.Data.CommandType.StoredProcedure;
            Parameters = new List<SqlParameter>();

            //var props = ULS.Entidades.BaseDTO.GetPropertiesWithDbAttribute<GeneralDTO>();

            for (int i = 0; i < general.Count; i++)
            {
                SqlParameter parametro = new SqlParameter();
                parametro.ParameterName = "@" + general[i].parametro;
                parametro.DbType = general[i].tipo;
                parametro.Value = general[i].valor;
                Parameters.Add(parametro);
            }
            ExecuteNonQuery();
        }

        public DataTable ListarGeneral(IList<GeneralDTO> general, string procedure)
        {
            DataTable table = new DataTable();
            sql = procedure;
            Command.CommandType = System.Data.CommandType.StoredProcedure;
            Parameters = new List<SqlParameter>();
            for (int i = 0; i < general.Count; i++)
            {
                SqlParameter parametro = new SqlParameter();
                parametro.ParameterName = "@" + general[i].parametro;
                parametro.DbType = general[i].tipo;
                parametro.Value = general[i].valor;
                Parameters.Add(parametro);
            }

            using (SqlDataReader reader = ExecuteReader())
            {
                if (reader.HasRows)
                {
                    table.Load(reader);
                    //table = reader.GetSchemaTable();
                }
            }
            CerrarConexion();
            return table;
        }





        public DataTable ListarGeneral(IList<GeneralDTO> general, string procedure, string empresa)
        {
            DataTable table = new DataTable();
            sql = procedure;

            Parameters = new List<SqlParameter>();
            for (int i = 0; i < general.Count; i++)
            {
                SqlParameter parametro = new SqlParameter();
                parametro.ParameterName = "@" + general[i].parametro;
                parametro.DbType = general[i].tipo;
                parametro.Value = general[i].valor;
                Parameters.Add(parametro);
            }

            using (SqlDataReader reader = ExecuteReadersp(empresa))
            {
                if (reader.HasRows)
                {
                    table.Load(reader);
                    //table = reader.GetSchemaTable();
                }
            }
            CerrarConexion();
            return table;
        }

        public List<Cuenta2> ObtenerCuentaPorId(string idCuenta, string empresa)
        {
            List<Cuenta2> resultado = new List<Cuenta2>();

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
            {


                using (SqlCommand cmd = new SqlCommand("SP_ObtenerCuentaPorId", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdCuenta", Convert.ToInt32(idCuenta));
                    cmd.Parameters.AddWithValue("@Empresa", empresa);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var cuenta = new Cuenta2
                            {
                                IdCuenta = Convert.ToInt32(reader["IdCuenta"]),
                                NombreCuenta = reader["NombreCuenta"].ToString(),
                                AsignadoA = Convert.ToInt32(reader["AsignadoA"]),
                                // agrega los demás campos según los necesites
                            };

                            resultado.Add(cuenta);
                        }
                    }
                }
            }

            return resultado;
        }


        public DataTable ListarGeneral2(string procedure, string empresa)
        {
            DataTable table = new DataTable();
            sql = procedure;
            DataTable dt = new DataTable();
            using (SqlDataReader reader = ExecuteReader())
            {
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

            }
            CerrarConexion();
            return dt;

        }

        //public void ActualizaDatos(string tabla, string upvalues, string Filtro)
        //{
        //    try
        //    {
        //        sql = "UPDATE " + tabla + " SET " + upvalues + " where " + Filtro;
        //        Command.CommandType = System.Data.CommandType.Text;
        //        ExecuteNonQuery();
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        public IList<RolOpcionDTO> ListarGeneralist(IList<GeneralDTO> general, string procedure, string empresa)
        {

            IList<RolOpcionDTO> opcionesListDTO = new List<RolOpcionDTO>();
            RolOpcionDTO rolOpcionDTO = new RolOpcionDTO();
            DataTable table = new DataTable();
            sql = procedure;

            Parameters = new List<SqlParameter>();
            for (int i = 0; i < general.Count; i++)
            {
                SqlParameter parametro = new SqlParameter();
                parametro.ParameterName = "@" + general[i].parametro;
                parametro.DbType = general[i].tipo;
                parametro.Value = general[i].valor;
                Parameters.Add(parametro);
            }

            using (SqlDataReader reader = ExecuteReadersp(empresa))
            {
                if (reader.HasRows)
                {
                    table.Load(reader);
                    //table = reader.GetSchemaTable();
                }
            }


            using (SqlDataReader reader = ExecuteReader())
            {
                if (reader.HasRows)
                {
                    var props = BaseDTO.GetPropertiesWithDbAttribute<RolOpcionDTO>();
                    while (reader.Read())
                    {
                        rolOpcionDTO = new RolOpcionDTO();
                        foreach (string item in props)
                        {
                            rolOpcionDTO.GetType().GetProperty(item).SetValue(rolOpcionDTO, reader[item].Equals(DBNull.Value) ? null : reader[item]);
                        }
                        opcionesListDTO.Add(rolOpcionDTO);
                    }
                }
            }
            CerrarConexion();
            return opcionesListDTO;

        }



        public DataTable ListarGeneralQ(string[] general, string procedure, string empresa)
        {
            DataTable table = new DataTable();
            sql = procedure;
            Command.CommandType = System.Data.CommandType.StoredProcedure;
            Parameters = new List<SqlParameter>();
            for (int i = 0; i < general.Length; i++)
            {
                SqlParameter parametro = new SqlParameter();
                parametro.ParameterName = "@" + general[i];
                Parameters.Add(parametro);
            }

            using (SqlDataReader reader = ExecuteReadersp(empresa))
            {
                if (reader.HasRows)
                {
                    table.Load(reader);
                }

            }
            CerrarConexion();
            return table;
        }


        public void insertartabla(DataTable dt, string Ntabla)
        {
            DataTable table = new DataTable();
            sql = "delete from " + Ntabla + "   insert into  [dbo]." + Ntabla + " (CODIGO, BLOQUEAR, NOMBRE) select  nc.CODIGO, nc.BLOQUEAR, nc.NOMBRE from @myTableType3 AS nc;";
            Parameters = new List<SqlParameter>();
            SqlParameter parameter = new SqlParameter();
            parameter.ParameterName = "@myTableType3";
            parameter.SqlDbType = SqlDbType.Structured;
            parameter.TypeName = "dbo.MyTableType3";
            parameter.Value = dt;
            Parameters.Add(parameter);
            ExecuteNonQuery();
        }

        public string InsertarDatos(string EER)
        {
            return "";
        }

        public string InsertarDatos(string campos, string values, string tabla, string filtro, string updtipcdoc, string valresult, string sqldet, string empresa, string valuesLog)
        {

            string Error = "";
            try
            {
                string eliminar = "";
                string insertarLog = "";


                if (filtro != "")
                {
                    eliminar = "delete from  " + tabla + " where " + filtro + " ";
                }

                if (values != "" && values != null)
                {
                    sql = sql + " " + eliminar + "INSERT INTO " + tabla + " (" + campos + ")" + " VALUES " + values + valresult + "; ";
                }
                else
                {
                    sql = sql + " " + eliminar;
                }

                if (valuesLog != "" && valuesLog != null)
                {
                    insertarLog = "INSERT INTO REGIS_TRAN(PRINCIPAL, ESTRUC, USUARIO, HORA, FPROC, FSIST, PROCESO)" + valuesLog;
                    sql = insertarLog + " " + sqldet + "" + sql + updtipcdoc;
                }
                else
                {
                    sql = " " + sqldet + "" + sql + updtipcdoc;
                    Console.Write(sql);

                }

                Command.CommandType = System.Data.CommandType.Text;

                if (valresult == "")
                {
                    ExecuteNonQueryRoll(empresa);
                }
                else if (valresult != "")
                {
                    ExecuteEscalarRoll(empresa);
                }

                Error = Result;
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
            return Error;
        }


        public string contrucInsertarDatos(string campos, string values, string tabla, string filtro, string updtipcdoc, string valresult)
        {
            string resultado = "";
            try
            {
                string eliminar = "";

                if (filtro != "")
                {
                    eliminar = "delete from  " + tabla + " where " + filtro + " ";
                }

                if (values != "" && values != null)
                {
                    sql = eliminar + "INSERT INTO " + tabla + " (" + campos + ")" + " VALUES " + values + valresult + updtipcdoc;
                }
                else
                {
                    sql = eliminar;
                }


                resultado = sql;

            }
            catch (Exception)
            {
                throw;
            }
            return resultado;
        }


        public string contrucInsertarDatos(string campos, string values, string tabla, string filtro, string updtipcdoc, string valresult, string PRUEBA)
        {
            string resultado = "";
            try
            {
                string eliminar = "";

                if (filtro != "")
                {
                    eliminar = "delete from  " + tabla + " where " + filtro + " ";
                }

                if (values != "" && values != null)
                {
                    sql = eliminar + "INSERT INTO " + tabla + " (" + campos + ")" + " VALUES " + values + valresult + updtipcdoc;
                }
                else
                {
                    sql = eliminar;
                }

                resultado = sql;
            }
            catch (Exception)
            {
                throw;
            }
            return resultado;
        }

        //se ingresa query y realiza rollback
        public string InsertarQuery(string sqlq, string empresa)
        {
            string resultado = "";
            try
            {
                sql = sqlq;
                Command.CommandType = System.Data.CommandType.Text;
                resultado = (string)ExecuteEscalarRoll(empresa);
            }
            catch (Exception ex)
            {
                resultado = ex.Message;
            }
            return resultado;
        }

        //consulta cualquier query y devuelve un datset
        public DataSet ConsultQuery(string query, string empresa)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataSet ds = new DataSet();
            adapter.SelectCommand.CommandTimeout = 5000;
            adapter.Fill(ds);
            return ds;
        }

        public DataTable ConsultQueryDT(string query, string empresa)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        //se ingresa query sin rollback
        public string ActualizaDatos(string strupdate, string empresa)
        {

            string result2 = "";
            try
            {
                sql = strupdate;
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteEscalar(empresa);
                result2 = "La Informacion se guardo con exito";
            }
            catch (Exception ex)
            {
                result2 = "La informacion no se actualizo " + ex.Message.ToString();

            }
            return result2;
        }

        public object ObtenerUltimoId(string tabla, string empresa)
        {
            object result;
            try
            {
                sql = $"SELECT IDENT_CURRENT('{tabla}') AS UltimoID;";
                Command.CommandType = System.Data.CommandType.Text;
                result = ExecuteEscalar(empresa);
            }
            catch (Exception e)
            {

                result = e.Message;

            }

            return result;

        }

        public object ObtenerUltimoConsecutivo(string tabla, string columna, string empresa)
        {
            object result;
            try
            {
                sql = $"SELECT MAX(CONVERT(int,{columna})) Consec FROM {tabla}";
                Command.CommandType = System.Data.CommandType.Text;
                result = ExecuteEscalar(empresa);
            }
            catch (Exception e)
            {

                result = e.Message;

            }
            return result;
        }

        public string InsertarRegistro<T>(T objeto, string tabla)
        {
            try
            {
                string query = $"INSERT INTO {tabla} (";
                string values = "VALUES(";
                string value = string.Empty;
                var properties = typeof(T).GetProperties();
                foreach (var property in properties)
                {
                    query += $"{property.Name}, ";

                    switch (Type.GetTypeCode(property.PropertyType))
                    {
                        case TypeCode.DateTime:
                            string datetime = Convert.ToDateTime(property.GetValue(objeto)).ToString("yyyy-MM-dd HH:mm:ss");
                            values += $"'{datetime.Trim()}', ";
                            break;
                        case TypeCode.String:
                            value = property.GetValue(objeto) == null ? string.Empty : property.GetValue(objeto).ToString().Trim();
                            values += $"'{value}', ";
                            break;
                        case TypeCode.Int32:
                            values += $"{property.GetValue(objeto)}, ";
                            break;
                        case TypeCode.Int16:
                            values += $"{property.GetValue(objeto)}, ";
                            break;
                        case TypeCode.Int64:
                            values += $"{property.GetValue(objeto)}, ";
                            break;
                        case TypeCode.Decimal:
                            value = property.GetValue(objeto) == null ? "0" : property.GetValue(objeto).ToString().Replace(",", ".");
                            values += $"{value}, ";
                            break;
                        default:
                            values += $"NULL, ";
                            break;
                    }

                }
                sql = $"{query.TrimEnd(',', ' ') + ")"} {values.TrimEnd(',', ' ') + ")"}";
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();
                return "Ok";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }



        }


        public void InsertarDatos(string campos, string values, string tabla, string empresa)
        {
            try
            {
                string eliminar = "";
                eliminar = "delete from " + tabla;
                sql = eliminar + " INSERT INTO " + tabla + " (" + campos + ")" + " VALUES " + values;
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQueryRoll(empresa);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void LimpiarTabla(string tabla, string empresa, string condicion)
        {
            try
            {
                string eliminar = $"delete from {tabla} where {condicion}";
                sql = eliminar;
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQueryRoll(empresa);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void LimpiarTabla(string tabla, string empresa)
        {
            try
            {
                string eliminar = $"delete from {tabla}";
                sql = eliminar;
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQueryRoll(empresa);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public object ActualizaDatos(string tabla, string upvalues, string Filtro, string empresa)
        {
            //bool valida = true;
            object result;
            try
            {
                sql = "declare @v varchar(max)" + @"
                begin tran
                update " + tabla + @"  set @v =  " + upvalues + " where " + Filtro + @"
                commit
                select @v";
                //sql = "UPDATE " + tabla + " SET " + upvalues + " where " + Filtro;
                Command.CommandType = System.Data.CommandType.Text;
                result = ExecuteEscalar(empresa);
            }
            catch (Exception e)
            {

                result = e.Message;

            }

            return result;
        }

        public object ActualizaDatosFile(string tabla, string upvalues, string Filtro, string empresa)
        {
            //bool valida = true;
            object result;
            try
            {
                sql = "update " + tabla + "  set " + upvalues + " where " + Filtro;
                //sql = "UPDATE " + tabla + " SET " + upvalues + " where " + Filtro;
                Command.CommandType = System.Data.CommandType.Text;
                result = ExecuteEscalar(empresa);
            }
            catch (Exception e)
            {

                result = e.Message;

            }

            return result;
        }

        public DataSet ConsultaInfo(string ntabla, string empresa)
        {
            string sqlSelectCommand = "SELECT  * FROM " + ntabla; // rgv.ID.Substring(3);
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }


        public DataSet ConsultGen(string ntabla, string campo, string filtro, string empresa)
        {
            string sqlSelectCommand = "SELECT " + campo + " FROM " + ntabla + " where " + filtro;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }

        public DataSet consultTerc(string viaje, int tipo, string empresa)
        {
            string sqlSelectCommand = "exec SP_CONSULTA_TERCERO " + "'" + viaje + "'," + tipo;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }

        public DataSet ConsultGen(string ntabla, string campo, string empresa)
        {
            string sqlSelectCommand = "SELECT " + campo + " FROM " + ntabla;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }

        //aqui se realiza la consulta de la informacion
        public DataSet ConsultGen(string er)
        {
            DataSet ds = new DataSet();
            return ds;
        }


        public DataSet Consulval(string query, string empresa)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }


        public DataSet ConsulvalCRM(string query, string empresa)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "CRM"].ConnectionString);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }


        public DataSet ConsulvalCRM(string empresa)
        {
            string sqlSelectCommand = "";
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "CRM"].ConnectionString);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }

        public DataSet ConsultaInfo(string ntabla, string filtro, string empresa)
        {
            string sqlSelectCommand = "SELECT  * FROM " + ntabla + " where " + filtro;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }

        public DataSet ConsultaInfoO(string ntabla, string filtro, string empresa)
        {
            string sqlSelectCommand = "SELECT  TOP(0)* FROM  " + ntabla;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            return ds;
        }


        public DataSet ConsultaInfoCab(string ntabla, string filtro, string empresa)
        {



            string sqlSelectCommand = "";
            if (!string.IsNullOrEmpty(filtro))
            {
                if (filtro.Trim() == "WHERE")
                {
                    sqlSelectCommand = "SELECT top(1)* FROM " + ntabla;
                }
                else
                {
                    sqlSelectCommand = "SELECT  * FROM " + ntabla + filtro;
                }
            }
            else
            {
                sqlSelectCommand = "SELECT top(1)* FROM " + ntabla;
            }

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
               ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);

            DataSet ds = new DataSet();
            adapter.Fill(ds);

            return ds;
        }

        public IList<GridDTO> TraerStrucEncaGrid(string codigo)
        {
            try
            {
                IList<GridDTO> LisStructG = new List<GridDTO>();
                GridDTO StructDTO = new GridDTO();
                sql = " SELECT tab_encab,segs_enca,relac_grilla FROM enca_grilla  WHERE  codigo =" + codigo;
                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {

                        ////PROBAR EL ERROR QUE ESTA APARECIENDO
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            StructDTO = new GridDTO();
                            foreach (DataRow item in table.Rows)
                            {
                                StructDTO.GetType().GetProperty(item[0].ToString()).SetValue(StructDTO, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                            }
                            LisStructG.Add(StructDTO);
                        }
                    }
                }
                return LisStructG;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public List<CAUGTCAB> TraerCaugtcab(string documento, string numero_cpb, int filter, string empresa)
        {
            try
            {                     
                Connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ToString());
                List<CAUGTCAB> lst_caugtcab = new List<CAUGTCAB>();
                CAUGTCAB caugtcab;
                sql = "SP_Traer_CAUGTCAB";
                Command.CommandType = System.Data.CommandType.StoredProcedure;
                Parameters = new List<SqlParameter>();

                SqlParameter paramDoc = new SqlParameter();
                paramDoc.ParameterName = "@DOCUMENTO";
                paramDoc.DbType = System.Data.DbType.String;
                paramDoc.Value = documento;
                Parameters.Add(paramDoc);

                SqlParameter paramNum = new SqlParameter();
                paramNum.ParameterName = "@NUMERO_CPB";
                paramNum.DbType = System.Data.DbType.String;
                paramNum.Value = numero_cpb;
                Parameters.Add(paramNum);

                SqlParameter paramFil = new SqlParameter();
                paramFil.ParameterName = "@FILTER";
                paramFil.DbType = System.Data.DbType.Int32;
                paramFil.Value = filter;
                Parameters.Add(paramFil);

                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {

                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            caugtcab = new CAUGTCAB();
                            foreach (DataRow item in table.Rows)
                            {
                                caugtcab.GetType().GetProperty(item[0].ToString()).SetValue(caugtcab, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                            }
                            lst_caugtcab.Add(caugtcab);
                        }
                    }
                }
                return lst_caugtcab;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public IList<GridDTO> TraerStrucTabla(string codigo)
        {
            try
            {
                IList<GridDTO> LisStruct = new List<GridDTO>();
                GridDTO StructDTO = new GridDTO();
                sql = "select nomcam, tit_column,  orden, tipo, longitud, decimales, formato, input, personaliztipoctr, tipo_valid, STUFF((SELECT '§' + expresion+isnull('¬'+mensaj_err,'') FROM tab_valida where codigo in (select * from fnSplitString(expre_val,',')) FOR XML PATH(''), TYPE).value('.[1]', 'varchar(max)'), 1, 1, '' ) AS expre_val, cod_when,  obliga, ex_enabled, ex_visible, tnt, ejec_prg,  lon_width, formula,camp_depen, si_valida,palias, pestruc, tab_encab, adic_cptp, ord_tabula, segs_enca, tag_grilla, lin_height, pathgrilla, cond_graba, visible, Readonly, relac_grilla,llavgrilla,tipoctr, tablatipoctr, valuetipoctr, textipoctr,filtrotipoctr,crtdepende, filtroctrdepend, validacampo,tipocampo,AutoPostBack,AutoIncremental,titulo,totalizar,Elim_grilla,CheckBoxes FROM  enca_grilla enca " +
                      "INNER JOIN  Det_grilla Det ON Det.CODIGO = enca.CODIGO  WHERE  enca.codigo =" + codigo + " AND visible = 1 ORDER BY orden";

                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            StructDTO = new GridDTO();
                            foreach (DataRow item in table.Rows)
                            {
                                StructDTO.GetType().GetProperty(item[0].ToString()).SetValue(StructDTO, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                            }
                            LisStruct.Add(StructDTO);
                        }
                    }
                }
                return LisStruct;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public IList<GridDTO> TraerStrucTabla(string ff, string ww, int dad, int hh)
        {
            IList<GridDTO> LisStruct = new List<GridDTO>();
            return LisStruct;
        }



        public DataSet ConsultaSelected(string ntabla, string ncampo, string value, string empresa)
        {
            string sqlSelectCommand = "";
            sqlSelectCommand = "SELECT top(1)* FROM " + ntabla.Trim().ToString() + " where rtrim(ltrim(" + ncampo.Trim().ToString() + ")) = '" + value.Trim().ToString() + "'";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);

            DataSet ds = new DataSet();
            adapter.Fill(ds);

            return ds;
        }



        public DataSet ConsultaSelected(string consulta, string empresa)
        {
            string sqlSelectCommand = "";
            sqlSelectCommand = consulta;

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);

            DataSet ds = new DataSet();
            adapter.Fill(ds);

            return ds;
        }

        public void Insertabla(DataTable dt, string tabla, string empresa)
        {
            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.DestinationTableName = tabla;

                    try
                    {
                        // Write from the source to the destination.
                        bulkCopy.WriteToServer(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }

        public DataSet ConsultaAPL_EST(string y, string document, string fechacrea, string fechaproceso, string ntabla, string ndoc, string ordenar, string empresa)
        {
            string sqlSelectCommand = "";

            string consulvalano = "select top (1) " + fechaproceso + " from " + ntabla + " where  " + ndoc + " ='" + document + "'  and month(" + fechaproceso + ")= month('" + fechacrea + "')and year(" + fechaproceso + ")= year('" + fechacrea + "')  order by " + ordenar + " desc  ";
            sqlSelectCommand = consulvalano + "SELECT INI_PERIOD, ACT_PERIOD, INICIALIZA, CIERRE, BLOQUEAR FROM APL_EST1 where ANO='" + y + "'";

            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand,
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);

            DataSet ds = new DataSet();
            adapter.Fill(ds);

            return ds;
        }


        public UsuarioDTO Autenticacion(string usuario, string contrasena, string empresa)
        {
            Command.Connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ToString());
            Command.Connection.Open();
            UsuarioDTO usuarioDTO = new UsuarioDTO();
            RolDTO rolDTO = new RolDTO();
            sql = "SP_AutenticacionG";
            Command.CommandType = System.Data.CommandType.StoredProcedure;
            Parameters = new List<SqlParameter>();
            SqlParameter paramUsuario = new SqlParameter();
            paramUsuario.ParameterName = "@Usuario";
            paramUsuario.DbType = System.Data.DbType.String;
            paramUsuario.Value = usuario;
            SqlParameter paramContrasena = new SqlParameter();
            paramContrasena.ParameterName = "@Contrasena";
            paramContrasena.DbType = System.Data.DbType.String;
            paramContrasena.Value = contrasena;
            Parameters.Add(paramUsuario);
            Parameters.Add(paramContrasena);

            using (SqlDataReader reader = ExecuteReader())
            {
                if (reader.HasRows)
                {
                    var props = BaseDTO.GetPropertiesWithDbAttribute<UsuarioDTO>();
                    while (reader.Read())
                    {
                        usuarioDTO = new UsuarioDTO();
                        foreach (string item in props)
                        {
                            if (!item.Equals("roles"))
                                usuarioDTO.GetType().GetProperty(item).SetValue(usuarioDTO, reader[item].Equals(DBNull.Value) ? null : reader[item]);
                            else
                            {
                                usuarioDTO.roles = new List<RolDTO>();
                                break;
                            }
                        }
                    }
                    reader.NextResult();
                    props = BaseDTO.GetPropertiesWithDbAttribute<RolDTO>();
                    while (reader.Read())
                    {
                        rolDTO = new RolDTO();
                        foreach (string item in props)
                        {
                            rolDTO.GetType().GetProperty(item).SetValue(rolDTO, reader[item].Equals(DBNull.Value) ? null : reader[item]);
                        }
                        usuarioDTO.roles.Add(rolDTO);
                    }
                }
            }
            Command.Connection.Close();
            CerrarConexion();
            return usuarioDTO;
        }


        public void InsertEmailFile(FilemailDTO DtoMail)
        {
            sql = "SP_InsertarEmailFail";
            Command.CommandType = System.Data.CommandType.StoredProcedure;

            Parameters = new List<SqlParameter>();

            SqlParameter paramDOCUMEN = new SqlParameter();
            paramDOCUMEN.ParameterName = "@DOCUMEN";
            paramDOCUMEN.DbType = System.Data.DbType.String;
            paramDOCUMEN.Value = DtoMail.DOCUMEN;

            SqlParameter paramNUMERO = new SqlParameter();
            paramNUMERO.ParameterName = "@NUMERO";
            paramNUMERO.DbType = System.Data.DbType.String;
            paramNUMERO.Value = DtoMail.NUMERO;

            SqlParameter paramNUM_ITEM = new SqlParameter();
            paramNUM_ITEM.ParameterName = "@NUM_ITEM";
            paramNUM_ITEM.DbType = System.Data.DbType.String;
            paramNUM_ITEM.Value = DtoMail.NUM_ITEM;

            SqlParameter paramPARA = new SqlParameter();
            paramPARA.ParameterName = "@PARA";
            paramPARA.DbType = System.Data.DbType.String;
            paramPARA.Value = DtoMail.PARA;

            SqlParameter paramCOPIA = new SqlParameter();
            paramCOPIA.ParameterName = "@COPIA";
            paramCOPIA.DbType = System.Data.DbType.String;
            paramCOPIA.Value = DtoMail.COPIA;

            SqlParameter paramMENSAJE = new SqlParameter();
            paramMENSAJE.ParameterName = "@MENSAJE";
            paramMENSAJE.DbType = System.Data.DbType.String;
            paramMENSAJE.Value = DtoMail.MENSAJE;

            SqlParameter paramOBSERVA = new SqlParameter();
            paramOBSERVA.ParameterName = "@OBSERVA";
            paramOBSERVA.DbType = System.Data.DbType.String;
            paramOBSERVA.Value = DtoMail.OBSERVA;

            SqlParameter paramASUNTO = new SqlParameter();
            paramASUNTO.ParameterName = "@ASUNTO";
            paramASUNTO.DbType = System.Data.DbType.String;
            paramASUNTO.Value = DtoMail.ASUNTO;

            SqlParameter paramFECHA = new SqlParameter();
            paramFECHA.ParameterName = "@FECHA";
            paramFECHA.DbType = System.Data.DbType.DateTime;
            paramFECHA.Value = DtoMail.FECHA;

            SqlParameter paramBLOQUEAR = new SqlParameter();
            paramBLOQUEAR.ParameterName = "@BLOQUEAR";
            paramBLOQUEAR.DbType = System.Data.DbType.Int32;
            paramBLOQUEAR.Value = DtoMail.BLOQUEAR;

            SqlParameter paramMENS_HTM = new SqlParameter();
            paramMENS_HTM.ParameterName = "@MENS_HTM";
            paramMENS_HTM.DbType = System.Data.DbType.String;
            paramMENS_HTM.Value = DtoMail.BLOQUEAR;

            Parameters.Add(paramDOCUMEN);
            Parameters.Add(paramNUMERO);
            Parameters.Add(paramNUM_ITEM);
            Parameters.Add(paramPARA);
            Parameters.Add(paramCOPIA);
            Parameters.Add(paramMENSAJE);
            Parameters.Add(paramOBSERVA);
            Parameters.Add(paramASUNTO);
            Parameters.Add(paramFECHA);
            Parameters.Add(paramBLOQUEAR);
            Parameters.Add(paramMENS_HTM);
            ExecuteNonQuery(DtoMail.EMPRESA);
        }

        public IList<RolOpcionDTO> OpcionesRol(string idRol, string Empresa, string nombreOpcion)
        {
            try
            {
                IList<RolOpcionDTO> opcionesListDTO = new List<RolOpcionDTO>();
                RolOpcionDTO rolOpcionDTO = new RolOpcionDTO();
                sql = "SP_OpcionesRolE";
                Command.CommandType = System.Data.CommandType.StoredProcedure;
                Parameters = new List<SqlParameter>();
                SqlParameter paramRol = new SqlParameter();
                paramRol.ParameterName = "@rol";
                paramRol.DbType = System.Data.DbType.String;
                paramRol.Value = idRol;
                SqlParameter Opcion = new SqlParameter();
                Opcion.ParameterName = "@Opcion";
                Opcion.DbType = System.Data.DbType.String;
                Opcion.Value = nombreOpcion;
                SqlParameter empresa = new SqlParameter();
                empresa.ParameterName = "@empresa";
                empresa.DbType = System.Data.DbType.String;
                empresa.Value = Empresa;
                Parameters.Add(paramRol);
                Parameters.Add(Opcion);
                Parameters.Add(empresa);
                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        var props = BaseDTO.GetPropertiesWithDbAttribute<RolOpcionDTO>();
                        while (reader.Read())
                        {
                            rolOpcionDTO = new RolOpcionDTO();
                            foreach (string item in props)
                            {
                                rolOpcionDTO.GetType().GetProperty(item).SetValue(rolOpcionDTO, reader[item].Equals(DBNull.Value) ? null : reader[item]);
                            }
                            opcionesListDTO.Add(rolOpcionDTO);
                        }
                    }
                }
                return opcionesListDTO;
            }
            catch (Exception ex)
            {
                string mensaje = ex.Message;

                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public string ListUsuarioRol(int idusuario, string empresa)
        {
            string rolid;
            sql = "select rolId from UsuarioRol where idUsuario=" + idusuario;
            rolid = ExecuteEscalar(empresa).ToString();
            return rolid;

        }





        public IList<PersonaUsuario> ListarUsuarios(int tipoID, string id, int filtro)
        {
            try
            {
                IList<PersonaUsuario> LisUsuarios = new List<PersonaUsuario>();
                PersonaUsuario usuario = new PersonaUsuario();
                RolDTO rol = new RolDTO();
                if (filtro != -1)
                {
                    sql = "select p.idTipoIdentificacion \n" +
                            ", p.numeroIdentificacion \n" +
                            ", p.primerNombre + ' ' + p.segundoNombre as nombresPersona \n" +
                            ", p.primerApellido + ' ' + p.segundoApellido as apellidosPersona \n" +
                            ", p.primerNombre \n" +
                            ", p.segundoNombre \n" +
                            ", p.primerApellido \n" +
                            ", p.segundoApellido \n" +
                            ", p.fechaNacimiento \n" +
                            ", u.Cod_Ciudad \n" +
                            ", p.celular \n" +
                            ", p.telefonoFijo \n" +
                            ", p.correo \n" +
                            ", CASE WHEN u.idUsuario IS NULL THEN 0 ELSE u.idUsuario END AS idUsuario \n" +
                            ", u.usuario \n" +
                            ", u.contrasena \n" +
                            ", u.estado \n" +
                            ", u.createdBy \n" +
                            ", u.createdDate \n" +
                            ", u.Act_Contrasena \n" +
                            ", u.Empresa \n" +
                            "from Persona p \n" +
                            "left join Usuario u on p.idTipoIdentificacion = u.idTipoIdentificacion and p.numeroIdentificacion = u.numeroIdentificacion \n" +
                            "where p.idTipoIdentificacion = '" + tipoID + "' and p.numeroIdentificacion = '" + id + "' and u.idUsuario IS NOT NULL; \n" +
                            "select r.idRol, r.soloConsulta, r.createdBy, r.createdDate, r.updatedBy, r.updatedDate \n" +
                            "from Usuario u \n" +
                            "inner join UsuarioRol ur on u.idUsuario = ur.IdUsuario \n" +
                            "inner join Rol r on r.idRol = ur.rolId \n" +
                            "where u.idTipoIdentificacion = '" + tipoID + "' and u.numeroIdentificacion = '" + id + "'";
                }
                else
                {
                    sql = "select p.idTipoIdentificacion \n" +
                            ", p.numeroIdentificacion \n" +
                            ", p.primerNombre + ' ' + p.segundoNombre as nombresPersona \n" +
                            ", p.primerApellido + ' ' + p.segundoApellido as apellidosPersona \n" +
                            ", p.primerNombre \n" +
                            ", p.segundoNombre \n" +
                            ", p.primerApellido \n" +
                            ", rol.nombre as rol \n" +
                            ", p.segundoApellido \n" +
                            ", p.fechaNacimiento \n" +
                            ", p.celular \n" +
                            ", p.telefonoFijo \n" +
                            ", p.correo \n" +
                            ", CASE WHEN u.idUsuario IS NULL THEN 0 ELSE u.idUsuario END AS idUsuario \n" +
                            ", u.usuario \n" +
                            ", u.contrasena \n" +
                             ", u.Cod_Ciudad \n" +
                            ", u.estado \n" +
                            ", u.createdBy \n" +
                            ", u.createdDate \n" +
                            ", u.Act_Contrasena \n" +
                            ", u.Empresa \n" +
                            "from Persona p \n" +
                            "left join Usuario u on p.idTipoIdentificacion = u.idTipoIdentificacion and p.numeroIdentificacion = u.numeroIdentificacion \n" +
                            "left join UsuarioRol ur on ur.idUsuario = u.IdUsuario  \n" +
                            "left join Rol rol on ur.rolId = rol.idRol  \n" +
                            "where u.idUsuario IS NOT NULL";
                }


                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            usuario = new PersonaUsuario();
                            foreach (DataRow item in table.Rows)
                            {
                                usuario.GetType().GetProperty(item[0].ToString()).SetValue(usuario, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                            }
                            LisUsuarios.Add(usuario);
                        }
                        if (filtro != -1)
                        {
                            reader.NextResult();
                            table = reader.GetSchemaTable();
                            LisUsuarios[0].roles = new List<RolDTO>();
                            while (reader.Read())
                            {
                                rol = new RolDTO();
                                foreach (DataRow item in table.Rows)
                                {
                                    rol.GetType().GetProperty(item[0].ToString()).SetValue(rol, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                                }
                                LisUsuarios[0].roles.Add(rol);
                            }
                        }
                    }
                }
                return LisUsuarios;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public void InsertarPersona(Persona persona)
        {
            try
            {
                string format = "yyyy-MM-dd HH:mm:ss";
                sql = "INSERT INTO Persona ([idTipoIdentificacion],[numeroIdentificacion],[primerNombre],[segundoNombre],[primerApellido],[segundoApellido],[fechaNacimiento],[celular],[telefonoFijo],[correo],[createdDate],[createdBy]) VALUES (" +
                    persona.idTipoIdentificacion + ",'" + persona.numeroIdentificacion + "','" + persona.primerNombre + "','" + persona.segundoNombre + "','" + persona.primerApellido + "','" + persona.segundoApellido + "','" + persona.fechaNacimiento.ToString(format) + "','" + persona.celular + "','" + persona.telefonoFijo + "','" + persona.correo + "','" +
                    persona.createdDate.ToString(format) + "','" + persona.createdBy + "')";
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public void Graba_conta_cxp(string documento, string numero_cpb)
        {
            try
            {
                sql = $"EXEC Graba_conta_cxp '{documento}','{numero_cpb}'";
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }


        public void InsertarUsuario(UsuarioDTO usuario)
        {
            try
            {
                //string format = "yyyy-MM-dd HH:mm:ss";

                sql = "INSERT INTO usuario ([idTipoIdentificacion],[numeroIdentificacion],[usuario],[contrasena],[estado],[intentos],[createdBy],[createdDate],[Cod_ciudad],[Empresa]) VALUES (" +
                    usuario.idTipoIdentificacion + ",'" + usuario.numeroIdentificacion + "','" + usuario.usuario + "','" + usuario.contrasena + "','" + usuario.estado + "','" +
                    usuario.intentos + "','" + usuario.createdBy + "','" + usuario.createdDate.ToString() + "','" + usuario.cod_ciudad + "','" + usuario.Empresa + "')";
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public void InsertarUsuarioRol(UsuarioRolDTO usuarioRol)
        {
            try
            {
                sql = "INSERT INTO usuarioRol ([idUsuario],[rolId]) VALUES (" +
                    usuarioRol.idUsuario + "," + usuarioRol.rolId + ")";
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public IList<Rol> ListarRoles()
        {
            try
            {
                IList<Rol> LisRoles = new List<Rol>();
                Rol rol = new Rol();
                sql = "SELECT * FROM Rol ORDER BY nombre";
                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            rol = new Rol();
                            foreach (DataRow item in table.Rows)
                            {
                                rol.GetType().GetProperty(item[0].ToString()).SetValue(rol, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                            }
                            LisRoles.Add(rol);
                        }
                    }
                }
                return LisRoles;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }


        public void ActualizarUsuario(Persona persona, UsuarioDTO usuario)
        {
            string[] llave = { };
            if (Session["LlavePersona"] != null)
            {
                llave = (string[])Session["LlavePersona"];
            }

            try
            {
                sql = "UPDATE Persona \n" +
                       "SET [idTipoIdentificacion] = " + persona.idTipoIdentificacion + " \n" +
                          ",[numeroIdentificacion] = '" + persona.numeroIdentificacion + "' \n" +
                          ",[primerNombre] = '" + persona.primerNombre + "' \n" +
                          ",[segundoNombre] = '" + persona.segundoNombre + "' \n" +
                          ",[primerApellido] = '" + persona.primerApellido + "' \n" +
                          ",[segundoApellido] = '" + persona.segundoApellido + "' \n" +
                          ",[fechaNacimiento] = '" + (Convert.ToDateTime(persona.fechaNacimiento)).ToString("yyyy-MM-dd HH:mm:ss") + "' \n" +
                          ",[celular] = '" + persona.celular + "' \n" +
                          ",[telefonoFijo] = '" + persona.telefonoFijo + "' \n" +
                          ",[correo] = '" + persona.correo + "' \n" +
                          ",[updatedDate] = '" + (Convert.ToDateTime(persona.updatedDate)).ToString("yyyy-MM-dd HH:mm:ss") + "' \n" +
                          ",[updatedBy] = '" + persona.updatedBy + "' \n" +
                     "WHERE idTipoIdentificacion = " + llave[1] + " AND numeroIdentificacion = '" + llave[0] + "'";
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }

            ActualizarUsuarioSinContrasena(usuario, llave);

        }

        /// <summary>
        /// Actualizar objeto usuario
        /// </summary>
        /// <param name="usuario"></param>
        public void ActualizarUsuarioSinContrasena(UsuarioDTO usuario, string[] llave)
        {
            try
            {

                sql = "UPDATE Usuario \n" +
                       "SET [idTipoIdentificacion] = " + usuario.idTipoIdentificacion + " \n" +
                          ",[numeroIdentificacion] = '" + usuario.numeroIdentificacion + "' \n" +
                          ",[usuario] = '" + usuario.usuario + "' \n";
                if (!usuario.contrasena.Equals(string.Empty))
                    sql += ",[contrasena] = '" + usuario.contrasena + "' \n";
                sql += ",[estado] = '" + usuario.estado + "' \n" +
                          ",[intentos] = " + usuario.intentos + " \n" +
                          ",[updatedBy] = '" + usuario.updatedBy + "' \n" +
                          ",[updatedDate] = '" + (Convert.ToDateTime(usuario.updatedDate)).ToString("yyyy-MM-dd HH:mm:ss") + "' \n" +
                          ",[cod_ciudad] = '" + usuario.cod_ciudad + "' \n" +
                          ",[Empresa] = '" + usuario.Empresa + "' \n" +
                          ",[Act_Contrasena] = '" + usuario.Act_Contrasena + "' \n" +
                     "WHERE idTipoIdentificacion = " + llave[1] + " AND numeroIdentificacion = '" + llave[0] + "'";
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public void ActualizarContrasena(string contrasena, int idUsuario, string numeroIdentificacion)
        {
            try
            {
                sql = "UPDATE Usuario \n" +
                       "SET [contrasena] = '" + contrasena + "' \n" +
                       ",[Act_Contrasena] = " + 0 + " \n" +
                     "WHERE idUsuario = " + idUsuario + " AND numeroIdentificacion = '" + numeroIdentificacion + "'";
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public void ActualizarAdjuntos(string numero, string empresa)
        {
            try
            {
                sql = "Update filecab set ifs=1 where numero='" + numero + "'";
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery(empresa);

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public void EliminarRol(int idUsuario, int idRol)
        {
            try
            {
                sql = "DELETE FROM UsuarioRol where idUsuario = " + idUsuario + " AND rolid = " + idRol;
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }
        public IList<TablaAdminstrableDTO> ConsultarTablasAdministrables(string roles, string prefijo)
        {
            IList<TablaAdminstrableDTO> tablasAdministrables = new List<TablaAdminstrableDTO>();
            TablaAdminstrableDTO tablaAdmin = new TablaAdminstrableDTO();
            sql = "SP_TablasAdministrables";
            Command.CommandType = System.Data.CommandType.StoredProcedure;
            Parameters = new List<SqlParameter>();
            SqlParameter paramRol = new SqlParameter();
            paramRol.ParameterName = "@roles";
            paramRol.DbType = System.Data.DbType.String;
            paramRol.Value = roles;
            Parameters.Add(paramRol);
            SqlParameter paramRol2 = new SqlParameter();
            paramRol2.ParameterName = "@prefijo";
            paramRol2.DbType = System.Data.DbType.String;
            paramRol2.Value = prefijo;
            Parameters.Add(paramRol2);
            using (SqlDataReader reader = ExecuteReader())
            {
                if (reader.HasRows)
                {
                    var props = GrupoCargo.GeneralEntid.BaseDTO.GetPropertiesWithDbAttribute<TablaAdminstrableDTO>();
                    while (reader.Read())
                    {
                        tablaAdmin = new TablaAdminstrableDTO();
                        foreach (string item in props)
                        {
                            tablaAdmin.GetType().GetProperty(item).SetValue(tablaAdmin, reader[item].Equals(DBNull.Value) ? null : reader[item]);
                        }
                        tablasAdministrables.Add(tablaAdmin);
                    }
                }
            }
            CerrarConexion();
            Command.Parameters.Clear();
            return tablasAdministrables;
        }

        public IList<ListaReportesDTO> ListarReportes(string empresa)
        {
            try
            {
                IList<ListaReportesDTO> listReportes = new List<ListaReportesDTO>();
                ListaReportesDTO reportes;
                sql = "SELECT * from " + empresa + ".dbo.[Tbl_ListaReportes]";
                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            reportes = new ListaReportesDTO();
                            foreach (DataRow item in table.Rows)
                            {
                                reportes.GetType().GetProperty(item[0].ToString()).SetValue(reportes, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                            }
                            listReportes.Add(reportes);
                        }
                    }
                }
                return listReportes;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public IList<EspecificacionObjetoDTO> ConsultarEspecificacion(string nombreTabla)
        {
            IList<EspecificacionObjetoDTO> especificaciones = new List<EspecificacionObjetoDTO>();
            EspecificacionObjetoDTO especificacion;
            sql = "SP_EspecificacionObjeto";
            Command.CommandType = System.Data.CommandType.StoredProcedure;
            Parameters = new List<SqlParameter>();
            SqlParameter paramRol = new SqlParameter();
            paramRol.ParameterName = "@nombreObjeto";
            paramRol.DbType = System.Data.DbType.String;
            paramRol.Value = nombreTabla;
            Parameters.Add(paramRol);
            using (SqlDataReader reader = ExecuteReader())
            {
                if (reader.HasRows)
                {
                    var props = GrupoCargo.GeneralEntid.BaseDTO.GetPropertiesWithDbAttribute<EspecificacionObjetoDTO>();
                    while (reader.Read())
                    {
                        especificacion = new EspecificacionObjetoDTO();
                        foreach (string item in props)
                        {
                            especificacion.GetType().GetProperty(item).SetValue(especificacion, reader[item].Equals(DBNull.Value) ? null : reader[item]);
                        }
                        especificaciones.Add(especificacion);
                    }
                }
            }
            CerrarConexion();
            Command.Parameters.Clear();
            return especificaciones;
        }
        public IList<LlaveDTO> ConsultarLlaves(string nombreTabla)
        {
            IList<LlaveDTO> llaves = new List<LlaveDTO>();
            LlaveDTO llave;
            sql = "SP_Llaves";
            Command.CommandType = System.Data.CommandType.StoredProcedure;
            Parameters = new List<SqlParameter>();
            SqlParameter paramRol = new SqlParameter();
            paramRol.ParameterName = "@nombreObjeto";
            paramRol.DbType = System.Data.DbType.String;
            paramRol.Value = nombreTabla;
            Parameters.Add(paramRol);
            using (SqlDataReader reader = ExecuteReader())
            {
                if (reader.HasRows)
                {
                    var props = GrupoCargo.GeneralEntid.BaseDTO.GetPropertiesWithDbAttribute<LlaveDTO>();
                    while (reader.Read())
                    {
                        llave = new LlaveDTO();
                        foreach (string item in props)
                        {
                            llave.GetType().GetProperty(item).SetValue(llave, reader[item].Equals(DBNull.Value) ? null : reader[item]);
                        }
                        llaves.Add(llave);
                    }
                }
            }
            CerrarConexion();
            Command.Parameters.Clear();
            return llaves;
        }
        public IList<Rol2DTO> ConsultarRoles(string cadena, string empresa)
        {
            //IList<Rol2DTO> roles = new List<Rol2DTO>();
            //Rol2DTO rol;
            //sql = "SELECT name FROM dbo.splitstring('"+cadena+"', ',')";
            //return roles;

            try
            {
                IList<Rol2DTO> listRoles = new List<Rol2DTO>();
                Rol2DTO roles;
                sql = "SELECT name FROM " + empresa + ".[dbo].splitstring('" + cadena + "', ',')";
                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)//rol2
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            roles = new Rol2DTO();
                            foreach (DataRow item in table.Rows)
                            {
                                roles.GetType().GetProperty(item[0].ToString()).SetValue(roles, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                            }
                            listRoles.Add(roles);
                        }
                    }
                }
                return listRoles;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public IList<LlaveDTO> ConsultarLlavesHomologadas(string nombreTabla)
        {
            IList<LlaveDTO> llaves = new List<LlaveDTO>();
            LlaveDTO llave;
            sql = "SP_LlavesHomologadas";
            Command.CommandType = System.Data.CommandType.StoredProcedure;
            Parameters = new List<SqlParameter>();
            SqlParameter paramRol = new SqlParameter();
            paramRol.ParameterName = "@nombreObjeto";
            paramRol.DbType = System.Data.DbType.String;
            paramRol.Value = nombreTabla;
            Parameters.Add(paramRol);
            using (SqlDataReader reader = ExecuteReader())
            {
                if (reader.HasRows)
                {
                    var props = GrupoCargo.GeneralEntid.BaseDTO.GetPropertiesWithDbAttribute<LlaveDTO>();
                    while (reader.Read())
                    {
                        llave = new LlaveDTO();
                        foreach (string item in props)
                        {
                            llave.GetType().GetProperty(item).SetValue(llave, reader[item].Equals(DBNull.Value) ? null : reader[item]);
                        }
                        llaves.Add(llave);
                    }
                }
            }
            CerrarConexion();
            Command.Parameters.Clear();
            return llaves;
        }
        public IList<EmpresaDTO> ListarEmpresas()
        {
            try
            {

                IList<EmpresaDTO> listEmpresas = new List<EmpresaDTO>();
                EmpresaDTO empresa = new EmpresaDTO();
                sql = "SELECT idEmpresa, nombre, CAST(idEmpresa AS nvarchar) + ';' + nombreConexion nombreConexion, activa, createdBy, createdDate, updatedBy, updatedDate FROM VEmpresa WHERE activa = 'A'";
                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            empresa = new EmpresaDTO();
                            foreach (DataRow item in table.Rows)
                            {
                                empresa.GetType().GetProperty(item[0].ToString()).SetValue(empresa, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                            }
                            listEmpresas.Add(empresa);
                        }
                    }
                }
                return listEmpresas;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }


        public IList<Opcion> ListarOpciones()
        {
            try
            {
                IList<Opcion> LisOpciones = new List<Opcion>();
                Opcion opcion = new Opcion();
                sql = "SELECT * FROM Opcion ORDER BY orden";
                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            opcion = new Opcion();
                            foreach (DataRow item in table.Rows)
                            {
                                opcion.GetType().GetProperty(item[0].ToString()).SetValue(opcion, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                            }
                            LisOpciones.Add(opcion);
                        }
                    }
                }
                return LisOpciones;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public void InsGeneralObj<T>(List<T> dataList, string procedure) where T : class
        {
            if (dataList == null || !dataList.Any())
                return;

            try
            {
                foreach (var data in dataList)
                {
                    sql = procedure;
                    Command.CommandType = System.Data.CommandType.StoredProcedure;
                    Parameters = new List<SqlParameter>();

                    Type dataType = typeof(T);
                    var properties = dataType.GetProperties();

                    foreach (var property in properties)
                    {
                        SqlParameter parametro = new SqlParameter
                        {
                            ParameterName = "@" + property.Name,
                            Value = property.GetValue(data) ?? DBNull.Value
                        };
                        Parameters.Add(parametro);
                    }

                    ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguear el error si es necesario
                throw new Exception("Error al insertar la lista de objetos: " + ex.Message, ex);
            }
        }


        public void InsGeneralObj<T>(T data, string procedure) where T : class
        {
            if (data != null)
            {
                try
                {
                    sql = procedure;
                    Command.CommandType = System.Data.CommandType.StoredProcedure;
                    Parameters = new List<SqlParameter>();

                    Type dataType = typeof(T);
                    var properties = dataType.GetProperties();

                    foreach (var property in properties)
                    {
                        SqlParameter parametro = new SqlParameter();
                        parametro.ParameterName = "@" + property.Name;
                        parametro.Value = property.GetValue(data);
                        Parameters.Add(parametro);
                    }

                    ExecuteNonQuery();
                }
                catch (Exception)
                {
                    throw;
                }
            }

        }

        public IList<FileDet_Nit> ListarFileDet_Nit(string tercero)
        {
            try
            {
                IList<FileDet_Nit> LisFiles = new List<FileDet_Nit>();
                FileDet_Nit File;
                sql = "SP_ListarFilesXNit";
                Command.CommandType = System.Data.CommandType.StoredProcedure;
                Parameters = new List<SqlParameter>();
                SqlParameter parameter = new SqlParameter();
                parameter.ParameterName = "@tercero";
                parameter.DbType = System.Data.DbType.String;
                parameter.Value = tercero;
                Parameters.Add(parameter);
                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            File = new FileDet_Nit();
                            foreach (DataRow item in table.Rows)
                            {
                                var resu1 = item[0].ToString();

                                if (resu1.Equals("FACTURADO"))
                                {
                                    bool facturado = reader[item[0].ToString().Trim()].Equals(0) ? false : true;
                                    File.GetType().GetProperty(item[0].ToString()).SetValue(File, facturado);

                                }
                                else
                                {
                                    File.GetType().GetProperty(item[0].ToString()).SetValue(File, reader[item[0].ToString().Trim()].Equals(DBNull.Value) ? null : reader[item[0].ToString().Trim()]);
                                }

                            }
                            LisFiles.Add(File);
                        }
                    }
                }
                return LisFiles;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public IList<Tercero> ListarTerceros(string filtro)
        {
            try
            {
                IList<Tercero> LisTerceros = new List<Tercero>();
                Tercero tercero;
                sql = "SP_TraerTerceros";
                Command.CommandType = System.Data.CommandType.StoredProcedure;
                Parameters = new List<SqlParameter>();

                SqlParameter paramTERC = new SqlParameter();
                paramTERC.ParameterName = "@TER_RAZONS";
                paramTERC.DbType = System.Data.DbType.String;
                paramTERC.Value = filtro;
                Parameters.Add(paramTERC);

                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            tercero = new Tercero();
                            foreach (DataRow item in table.Rows)
                            {

                                tercero.GetType().GetProperty(item[0].ToString()).SetValue(tercero, reader[item[0].ToString().Trim()].Equals(DBNull.Value) ? null : reader[item[0].ToString().Trim()]);

                            }
                            LisTerceros.Add(tercero);
                        }
                    }
                }
                return LisTerceros;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public IList<CAUGTDET> ListarCaugtdet(string documento, string numero_cpb)
        {
            try
            {
                IList<CAUGTDET> LisCaugtdet = new List<CAUGTDET>();
                CAUGTDET caugtdet;
                sql = "SP_Traer_CAUGTDET";
                Command.CommandType = System.Data.CommandType.StoredProcedure;
                Parameters = new List<SqlParameter>();

                SqlParameter paramDoc = new SqlParameter();
                paramDoc.ParameterName = "@DOCUMENTO";
                paramDoc.DbType = System.Data.DbType.String;
                paramDoc.Value = documento;
                Parameters.Add(paramDoc);

                SqlParameter paramNum = new SqlParameter();
                paramNum.ParameterName = "@NUMERO_CPB";
                paramNum.DbType = System.Data.DbType.String;
                paramNum.Value = numero_cpb;
                Parameters.Add(paramNum);

                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            caugtdet = new CAUGTDET();
                            foreach (DataRow item in table.Rows)
                            {

                                caugtdet.GetType().GetProperty(item[0].ToString()).SetValue(caugtdet, reader[item[0].ToString().Trim()].Equals(DBNull.Value) ? null : reader[item[0].ToString().Trim()]);

                            }
                            LisCaugtdet.Add(caugtdet);
                        }
                    }
                }
                return LisCaugtdet;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public FILECAB TraerFileCab(string codigo)
        {
            try
            {
                FILECAB filecab = new FILECAB();
                sql = "SP_Traer_FILECAB";
                Command.CommandType = System.Data.CommandType.StoredProcedure;
                Parameters = new List<SqlParameter>();

                SqlParameter paramDoc = new SqlParameter();
                paramDoc.ParameterName = "@CODIGO";
                paramDoc.DbType = System.Data.DbType.String;
                paramDoc.Value = codigo;
                Parameters.Add(paramDoc);

                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            foreach (DataRow item in table.Rows)
                            {
                                filecab.GetType().GetProperty(item[0].ToString()).SetValue(filecab, reader[item[0].ToString().Trim()].Equals(DBNull.Value) ? null : reader[item[0].ToString().Trim()]);
                            }
                        }
                    }
                }
                return filecab;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public OTROS_DATOS_FEN TraerOtrosDatos(string deli_cus)
        {
            try
            {
                OTROS_DATOS_FEN otros = new OTROS_DATOS_FEN();
                sql = "SP_Traer_OtrosDatosFEN";
                Command.CommandType = System.Data.CommandType.StoredProcedure;
                Parameters = new List<SqlParameter>();

                SqlParameter paramDoc = new SqlParameter();
                paramDoc.ParameterName = "@DELI_CUS";
                paramDoc.DbType = System.Data.DbType.String;
                paramDoc.Value = deli_cus;
                Parameters.Add(paramDoc);

                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            foreach (DataRow item in table.Rows)
                            {
                                otros.GetType().GetProperty(item[0].ToString()).SetValue(otros, reader[item[0].ToString().Trim()].Equals(DBNull.Value) ? null : reader[item[0].ToString().Trim()]);
                            }
                        }
                    }
                }
                return otros;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public List<DATOS_AUXILIARES_FEN> TraerDatosAuxiliaresFEN(string deli_cus)
        {
            try
            {
                DATOS_AUXILIARES_FEN auxiliares;
                List<DATOS_AUXILIARES_FEN> LisAuxiliares = new List<DATOS_AUXILIARES_FEN>();
                sql = "SP_Traer_AdicionalesFEN";
                Command.CommandType = System.Data.CommandType.StoredProcedure;
                Parameters = new List<SqlParameter>();

                SqlParameter paramDoc = new SqlParameter();
                paramDoc.ParameterName = "@DELI_CUS";
                paramDoc.DbType = System.Data.DbType.String;
                paramDoc.Value = deli_cus;
                Parameters.Add(paramDoc);

                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            auxiliares = new DATOS_AUXILIARES_FEN();
                            foreach (DataRow item in table.Rows)
                            {
                                auxiliares.GetType().GetProperty(item[0].ToString()).SetValue(auxiliares, reader[item[0].ToString().Trim()].Equals(DBNull.Value) ? null : reader[item[0].ToString().Trim()]);
                            }
                            LisAuxiliares.Add(auxiliares);
                        }
                    }
                }
                return LisAuxiliares;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }




        public List<T> ListarDocumentos<T>(string filtro, string sp)
        {
            try
            {
                List<T> LisDocument = new List<T>();
                T document;
                sql = sp;
                Command.CommandType = System.Data.CommandType.StoredProcedure;
                Parameters = new List<SqlParameter>();

                SqlParameter paramDocu = new SqlParameter();
                paramDocu.ParameterName = "@filtro";
                paramDocu.DbType = System.Data.DbType.String;
                paramDocu.Value = filtro;
                Parameters.Add(paramDocu);

                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            document = Activator.CreateInstance<T>();
                            foreach (DataRow item in table.Rows)
                            {

                                document.GetType().GetProperty(item[0].ToString()).SetValue(document, reader[item[0].ToString().Trim()].Equals(DBNull.Value) ? null : reader[item[0].ToString().Trim()]);

                            }
                            LisDocument.Add(document);
                        }
                    }
                }
                Parameters.Clear();
                return LisDocument;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }

        public List<T> ListarDocumentos<T>(List<string> filtros, string sp)
        {
            try
            {
                List<T> LisDocument = new List<T>();
                T document;
                sql = sp;
                Command.CommandType = System.Data.CommandType.StoredProcedure;
                Parameters = new List<SqlParameter>();
                int num = 0;
                foreach (string filt in filtros)
                {
                    SqlParameter paramDocu = new SqlParameter();
                    paramDocu.ParameterName = $"@filtro{num}";
                    paramDocu.DbType = System.Data.DbType.String;
                    paramDocu.Value = filt;
                    Parameters.Add(paramDocu);
                    num++;
                }


                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            document = Activator.CreateInstance<T>();
                            foreach (DataRow item in table.Rows)
                            {

                                document.GetType().GetProperty(item[0].ToString()).SetValue(document, reader[item[0].ToString().Trim()].Equals(DBNull.Value) ? null : reader[item[0].ToString().Trim()]);

                            }
                            LisDocument.Add(document);
                        }
                    }
                }
                Parameters.Clear();
                return LisDocument;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }


        public IList<FACT_PROVEE> FiltrarFactProveedor(string documento, string num_cpb, string tercero, string factproveedor, string fecha, string empresa)
        {
            try
            {
                IList<FACT_PROVEE> FactList = new List<FACT_PROVEE>();
                sql = "SELECT TOP(1000) cc.[DOCUMENTO],cc.[NUMERO_CPB],cc.[TERCERO],cc.[FECH_FAC],cd.LNA,cd.VALOR,cd.NUM_ITEM,cc.[TPO_PAGO],cc.[FECH_VEN],cc.[NUMERO_FAC]" +
                    ",cc.[DCTO],cc.[CIUDAD],cc.[CEN_COST],cc.[BLOQUEAR],case when cc.[A_NULAR]='S' then 'ANULADA' ELSE '' END AS ANULADA" +
                    ",cc.[APROBADO],cc.[RESPONSABL],case when hc.TOT_CREDIT-hc.TOT_DEBITO=0 then 'PAGADA' WHEN hc.REVISADO=1 AND hc.TOT_CREDIT-hc.TOT_DEBITO <> 0 THEN 'REVISADA' " +
                    "WHEN hc.REVISADO <> 1 AND hc.TOT_CREDIT - hc.TOT_DEBITO <> 0 AND cc.APROBADO = 'S' THEN 'APROBADA' " +
                    "WHEN hc.REVISADO <> 1 AND hc.TOT_CREDIT - hc.TOT_DEBITO <> 0 AND cc.APROBADO <> 'S' AND cc.CIUDAD <> '' THEN 'CAUSADA' ELSE 'RECIBIDA'  end AS ESTADO,cc.[OBSERVACIO]" +
                    ", cc.[NO_ORDEN], r.NOMBRE,case when hc.REVISADO= 1 then 'REVISADO' ELSE 'SIN REVISAR' END AS REVISADO, (hc.TOT_CREDIT-hc.TOT_DEBITO) as SALDO " +
                    "FROM " + empresa + ".[dbo].[CAUGTCAB] cc left join CAUGTDET cd on (cd.DOCUMENTO=cc.DOCUMENTO and cd.NUMERO_CPB=cc.NUMERO_CPB) left JOIN RESPONSAB r on(cc.RESPONSABL= r.CODIGO) left join HOJACXP hc on(hc.NUMERO_OBL= cc.NUMERO_FAC and hc.TERCERO= cc.TERCERO)" +
                     "where cc.FECH_FAC>'2017-04-10 00:00:00.000' AND ";
                string where = string.Empty;
                if (!string.IsNullOrWhiteSpace(documento))
                    where += " cc.DOCUMENTO LIKE '%" + documento + "%'";
                if (!string.IsNullOrWhiteSpace(num_cpb))
                {
                    if (!where.Equals(string.Empty))
                        where += " AND ";
                    where += " cc.NUMERO_CPB LIKE '%" + num_cpb + "%'";
                }
                if (!string.IsNullOrWhiteSpace(tercero))
                {
                    if (!where.Equals(string.Empty))
                        where += " AND ";
                    where += " cc.[TERCERO] LIKE '%" + tercero + "%'";
                }
                if (!string.IsNullOrWhiteSpace(factproveedor))
                {
                    if (!where.Equals(string.Empty))
                        where += " AND ";
                    where += " cc.[NUMERO_FAC] LIKE '%" + factproveedor + "%'";
                }
                if (!string.IsNullOrWhiteSpace(fecha))
                {
                    if (!where.Equals(string.Empty))
                        where += " AND ";
                    where += " cc.[FECH_FAC] = '" + fecha + "'";
                }
                sql += where;
                Command.CommandType = System.Data.CommandType.Text;
                using (SqlDataReader reader = ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        DataTable table = reader.GetSchemaTable();
                        while (reader.Read())
                        {
                            FACT_PROVEE FACT = new FACT_PROVEE();
                            foreach (DataRow item in table.Rows)
                            {
                                FACT.GetType().GetProperty(item[0].ToString()).SetValue(FACT, reader[item[0].ToString()].Equals(DBNull.Value) ? null : reader[item[0].ToString()]);
                            }
                            FactList.Add(FACT);

                        }
                    }
                }
                return FactList;
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return null;
            }
            finally
            {
                CerrarConexion();
            }

        }

        public void InsertarPermisosMenu(RolOpcionDTO opcion)
        {
            try
            {
                sql = "INSERT INTO RolOpcion ([idRol],[idEmpresa],[idOpcion],[crear],[leer],[actualizar],[eliminar],[createdBy],[createdDate]) VALUES (" +
                    opcion.idRol + "," + opcion.idEmpresa + "," + opcion.idOpcion + "," + Convert.ToInt16(opcion.crear) + "," + Convert.ToInt16(opcion.leer) + "," + Convert.ToInt16(opcion.actualizar) + "," +
                    Convert.ToInt16(opcion.eliminar) + ",'" + opcion.CreatedBy + "','" + Convert.ToDateTime(opcion.CreatedDate).ToString("yyyy-MM-dd hh:mm:ss") + "')";
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }


        public void BorrarPermisosMenu(int idRol, int idEmpresa)
        {
            try
            {
                sql = "DELETE FROM RolOpcion where idRol = " + idRol + " AND idEmpresa = " + idEmpresa;
                Command.CommandType = System.Data.CommandType.Text;
                ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CerrarConexion();
            }
        }


        public string EncriptarQurEmp(string empresa)
        {

            UsuarioDTO persona = (UsuarioDTO)Session["Persona"];
            string info = "empxsw" + "|*" + DateTime.Now.Year + "*|" + empresa + "'" + "|*" + DateTime.Now.Day + "*|" + "|*" + DateTime.Now.Month + persona.usuario + "*|";
            string result = string.Empty;
            byte[] encryted = System.Text.Encoding.Unicode.GetBytes(info);
            result = Convert.ToBase64String(encryted);



            return result;
        }


        public string DesEncriptarQurEmp(string cadenaAdesencriptar)
        {
            try
            {
                UsuarioDTO persona = (UsuarioDTO)Session["persona"];

                string result = string.Empty;
                byte[] decryted = Convert.FromBase64String(cadenaAdesencriptar);
                result = System.Text.Encoding.Unicode.GetString(decryted).Replace("empxsw" + "|*" + DateTime.Now.Year + "*|", "").Replace("'" + "|*" + DateTime.Now.Day + "*|" + "|*" + DateTime.Now.Month + persona.usuario + "*|", "");
                return result;

            }

            catch (Exception ex)
            {
                result = "Acceso No Autorizado!!!";
                return result;
            }


        }


        public string CalcularDigitoVerificacion(string nit)
        {
            //int longitud = nit.Length;
            //if (longitud <= 9)
            //{
            //    var digitos = new byte[9];
            //    for (int i = 0; i < nit.Length; i++)
            //    {
            //        if (!char.IsDigit(nit[i]))
            //        {
            //            return 0.ToString();
            //        }
            //        digitos[i] = byte.Parse(nit[i].ToString());
            //    }
            //    var v = 41 * digitos[0] +
            //            37 * digitos[1] +
            //            29 * digitos[2] +
            //            23 * digitos[3] +
            //            19 * digitos[4] +
            //            17 * digitos[5] +
            //            13 * digitos[6] +
            //            7 * digitos[7] +
            //            3 * digitos[8];
            //    v = v % 11;
            //    if (v >= 2)
            //        v = 11 - v;

            //    return v.ToString();
            //}
            //else
            //{
            //    return "0";
            //}

            string nitcc = nit.PadLeft(11, '0');
            string armacad = "100000" + nitcc;
            string extrcad = armacad.Substring(2, 15);
            int macum = 0;
            int digito = 0;

            var a_digver = new byte[15];
            a_digver[0] = 71;
            a_digver[1] = 67;
            a_digver[2] = 59;
            a_digver[3] = 53;
            a_digver[4] = 47;
            a_digver[5] = 43;
            a_digver[6] = 41;
            a_digver[7] = 37;
            a_digver[8] = 29;
            a_digver[9] = 23;
            a_digver[10] = 19;
            a_digver[11] = 17;
            a_digver[12] = 13;
            a_digver[13] = 7;
            a_digver[14] = 3;

            for (int i = 0; i <= 14; i++)
            {
                macum = macum + a_digver[i] * int.Parse(extrcad.Substring(i, 1));
            }

            int mcoc = macum / 11;

            int mdif = macum - (mcoc * 11);
            if (mdif == 0 || mdif == 1)
            {
                digito = mdif;
            }
            else
            {
                digito = 11 - mdif;
            }

            return digito.ToString();
        }

    }
}
