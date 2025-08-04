using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Web.UI;

namespace GrupoCargo.GenaralDao
{
    public class BaseDAO : System.Web.UI.Page
    {

        #region Variables
        private SqlCommand sqlCommand;
        private SqlConnection conexionBD;
        //private SqlDataAdapter adapter;
        //private SqlDataReader reader;
        protected IList<SqlParameter> parameters;
        protected string result, resultdt;
        private Object resultadoEscalar;
        private const int timeoutConexion = 10; //Sacarlo del config
        private string cadena;
        protected string sql = string.Empty;
        #endregion Variables
        SqlTransaction tran;
        #region Propiedades
        /// <summary>
        /// Lista de parámetros que van a ser usados por los procedimientos almacenados
        /// </summary>
        public IList<SqlParameter> Parameters
        {
            get { return parameters; }
            set { parameters = value; }
        }


        public string Result
        {
            get { return result; }
            set { result = value; }
        }

        public string Resultdt
        {
            get { return resultdt; }
            set { resultdt = value; }
        }

        /// <summary>
        /// Propiedad que maneja la conexión hacia la base de datos
        /// </summary>
        public SqlConnection Connection
        {
            get { return conexionBD; }
            set { conexionBD = value; }
        }

        /// <summary>
        /// Se usa para enviar la sentencia sql que va a ejecutar el motor de BD
        /// </summary>
        public SqlCommand Command
        {
            get { return sqlCommand; }
            set { sqlCommand = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Object ResultadoEscalar
        {
            get { return resultadoEscalar; }
            set { resultadoEscalar = value; }
        }

        #endregion Propiedades

        #region Constructor/Destructor
        /// <summary>
        /// Constructor de la clase BaseDAO donde se inicializan las propiedades de conexion, que van a ser heredados por todos los DAOS Hijos
        /// Se actualiza para manejar desde el constructor la cadena de conexión hacia las diferentes bases de datos 
        /// </summary>
        public BaseDAO()
        {
            string empresa = string.Empty;
            cadena = ConfigurationManager.ConnectionStrings["ULSConnection"].ConnectionString;
            conexionBD = new SqlConnection();
            Connection.ConnectionString = cadena;
            Command = new SqlCommand(sql, Connection);
            Command.CommandTimeout = timeoutConexion;
        }


        #endregion Constructor/Destructor

        #region Métodos Públicos
        /// <summary>
        /// Este método cierra la conexion hacia la base de datos recibiendo como parámetro el sqlconnection
        /// </summary>
        /// <param name="cnx"></param>
        public void CerrarConexion(SqlConnection cnx)
        {
            CerrarCnx(cnx);
        }

        /// <summary>
        /// Este método cierra la conexion hacia la base de datos sin recibir parametros, este caso cuando no se conoce la conexión
        /// </summary>
        public void CerrarConexion()
        {
            CerrarCnx(Connection);
        }

        /// <summary>
        /// Esta funcion ejecuta querys que no devuelven valor (INSERT, UPDATE, DELETE)
        /// </summary>
        /// <remarks></remarks>
        protected void ExecuteNonQuery()
        {
            try
            {
                if (Connection.State.Equals(ConnectionState.Closed))
                    Connection.Open();

                if (parameters != null)
                {
                    Command.Parameters.Clear();
                    for (int param = 0; param < parameters.Count(); param++)
                        Command.Parameters.Add(parameters[param]);
                }

                Command.CommandText = sql;
                Command.ExecuteNonQuery();
                Command.Parameters.Clear();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                CerrarConexion();
            }
        }

        protected void ExecuteNonQuery(string wempresa)
        {
            try
            {
                cadena = ConfigurationManager.ConnectionStrings[wempresa + "Connection"].ConnectionString;
                conexionBD = new SqlConnection();
                Connection.ConnectionString = cadena;

                if (parameters != null)
                {
                    for (int param = 0; param < parameters.Count(); param++)
                        Command.Parameters.Add(parameters[param]);
                }
                Command.Connection = Connection;
                Command.Connection.Open();
                Command.CommandText = sql;
                Command.ExecuteNonQuery();
                Command.Parameters.Clear();
                Command.Connection.Close();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                CerrarConexion();
            }
        }

        /// <summary>
        /// Esta funcion devuelve una variable con un solo campo resultado de la consulta
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        protected object ExecuteEscalar(string empresa)
        {

            conectar(empresa);
            try
            {
                if (Connection.State.Equals(ConnectionState.Closed))
                    conexionBD.Open();

                if (parameters != null)
                {
                    for (int param = 0; param < parameters.Count(); param++)
                        Command.Parameters.Add(parameters[param]);
                }

                Command.CommandText = sql;
                object numero = Command.ExecuteScalar();
                resultadoEscalar = numero;
                Command.Parameters.Clear();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                CerrarConexion();
            }
            return resultadoEscalar;
        }


        protected void ExecuteNonQuery_transac()
        {
            try
            {
                if (Connection.State.Equals(ConnectionState.Closed))
                    Connection.Open();

                if (parameters != null)
                {
                    for (int param = 0; param < parameters.Count(); param++)
                        Command.Parameters.Add(parameters[param]);
                }

                Command.CommandText = sql;
                Command.ExecuteNonQuery();
                Command.Parameters.Clear();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //CerrarConexion();
            }
        }

        protected object ExecuteEscalar_transac()
        {
            try
            {
                if (Connection.State.Equals(ConnectionState.Closed))
                    conexionBD.Open();

                if (parameters != null)
                {
                    for (int param = 0; param < parameters.Count(); param++)
                        Command.Parameters.Add(parameters[param]);
                }

                Command.CommandText = sql;
                resultadoEscalar = Command.ExecuteScalar();
                Command.Parameters.Clear();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //CerrarConexion();   //  No cerramos la conexion para dejar abierta y manejar
            }
            return resultadoEscalar;
        }

        /// <summary>
        /// Esta funcion devuelve una variable con un solo campo resultado de la consulta   ???????
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        protected SqlDataReader ExecuteReader()
        {
            try
            {
                if (Connection.State.Equals(ConnectionState.Closed))
                    conexionBD.Open();

                if (parameters != null)
                {
                    Command.Parameters.Clear();
                    for (int param = 0; param < parameters.Count(); param++)
                        Command.Parameters.Add(parameters[param]);
                }
                Command.Connection = conexionBD;
                Command.CommandText = sql;
                return Command.ExecuteReader();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //CerrarConexion();
            }
        }

        protected SqlDataReader ExecuteReadersp(string empresa)
        {

            conectarSP(empresa);
            try
            {

                if (Connection.State.Equals(ConnectionState.Closed))
                    conexionBD.Open();

                if (parameters != null)
                {
                    for (int param = 0; param < parameters.Count(); param++)
                        Command.Parameters.Add(parameters[param]);
                }
                Command.CommandText = sql;
                return Command.ExecuteReader();

            }
            catch (Exception ex)
            {
                throw ex;

            }
            finally
            {
                // CerrarConexion();
            }


        }






        /// <summary>
        /// Esta funcion devuelve el resultado de la ejecucion de unb Comando SQL en un Dataset
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        ///
        public DataSet Execute_QueryDataset(String Wquery, String QueryTable)
        {
            try
            {

                DataSet DsRetorna = new DataSet();

                if (Connection.State.Equals(ConnectionState.Closed))
                    conexionBD.Open();

                if (parameters != null)
                {
                    for (int param = 0; param < parameters.Count(); param++)
                        Command.Parameters.Add(parameters[param]);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(Wquery, conexionBD);
                adapter.Fill(DsRetorna, QueryTable);

                CerrarConexion();

                return DsRetorna;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //CerrarConexion();
            }
        }


        protected object ExecuteEscalarRoll(string empresa)
        {

            string sqlTrans = @"BEGIN TRANSACTION
            SET NOCOUNT off
            BEGIN TRY  
                    " + sql + @"             
            			  COMMIT TRANSACTION
                END TRY  
            BEGIN CATCH 
                               ROLLBACK TRANSACTION
                    SELECT ERROR_MESSAGE() AS ErrorNumber;
            END CATCH ";

            conectar(empresa);
            string ERROR = "";
            try
            {
                if (Connection.State.Equals(ConnectionState.Closed))
                    Connection.Open();
                //tran = Connection.BeginTransaction();

                if (parameters != null)
                {
                    for (int param = 0; param < parameters.Count(); param++)
                        Command.Parameters.Add(parameters[param]);
                }

                Command.CommandText = sqlTrans;
                //Command.Transaction = tran;
                //var prueba = Command.ExecuteNonQuery();
                //var pruebas = Command.ExecuteScalar();
                resultadoEscalar = Command.ExecuteScalar();
                Command.Parameters.Clear();
                //tran.Commit();

                if (resultadoEscalar != null)
                {
                    result = resultadoEscalar.ToString();
                }
                else
                {
                    result = null;
                }

            }
            catch (Exception ex)
            {
                resultadoEscalar = ex.Message;
                result = "Error la ingresar datos. Revisar...";
                ERROR = ex.GetType().ToString();
            }
            if (ERROR == "")
            {

            }

            CerrarConexion();
            return result;
        }


        void conectar(string empresa)
        {
            cadena = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
            conexionBD = new SqlConnection();
            Connection.ConnectionString = cadena;
            Command = new SqlCommand(sql, Connection);
            Command.CommandTimeout = timeoutConexion;
        }


        void conectarSP(string empresa)
        {
            cadena = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
            conexionBD = new SqlConnection();
            Connection.ConnectionString = cadena;
            Command = new SqlCommand(sql, Connection);

            Command.CommandType = System.Data.CommandType.StoredProcedure;
            Command.CommandTimeout = timeoutConexion;
        }


        protected void ExecuteNonQueryRoll(string empresa)
        {
            //Result = "";
            conectar(empresa);
            try
            {

                if (Connection.State.Equals(ConnectionState.Closed))
                    Connection.Open();
                tran = Connection.BeginTransaction();

                if (parameters != null)
                {
                    for (int param = 0; param < parameters.Count(); param++)
                        Command.Parameters.Add(parameters[param]);
                }

                Command.CommandText = sql;
                Command.Transaction = tran;
                Command.ExecuteNonQuery();
                Command.Parameters.Clear();
                tran.Commit();
            }
            catch (SqlException ex)
            {
                tran.Rollback();
                Result = ex.Message;
            }
            finally
            {
                CerrarConexion();
            }
        }
        #endregion  Métodos Públicos

        #region Métodos Privados
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cnx"></param>
        private void CerrarCnx(SqlConnection cnx)
        {
            if (cnx.State.Equals(ConnectionState.Open))
                cnx.Close();
        }

        #endregion Métodos Privados
    }
}