
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using static GrupoCargo.General.ConsultaDatosAPIController;


namespace GrupoCargo.General
{
    public class ConsultaDatosAPIController : ApiController
    {
        public class ConsultaCentroCostos
        {
            public string codCcosto { get; set; }
            public string empresa { get; set; }
        }

        public class BuscaTercero
        {
            public string CarTercero { get; set; }
            public string empresa { get; set; }
        }

        [HttpPost]
        public HttpResponseMessage Traer_CentroCostos([FromBody] ConsultaCentroCostos datosJq)
        {
            List<TABCCOST> CcostoEdit = new List<TABCCOST>();

            if (datosJq.codCcosto == null)
                datosJq.codCcosto = "";

            string empresa = datosJq.empresa;

            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;  // Coloca tu cadena de conexión
            string sql = "EXEC SP_CONSULTA_CCOSTOS @CCosto";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@CCosto", datosJq.codCcosto);


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                CcostoEdit.Add(new TABCCOST
                                {
                                    CEN_COSTO = reader["CEN_COSTO"].ToString(),
                                    CCO_DESCRI = reader["CCO_DESCRI"].ToString(),
                                    SUB_COSTO = reader["SUB_COSTO"].ToString(),
                                });

                            }
                        }
                    }

                    connection.Close();

                    return Request.CreateResponse(System.Net.HttpStatusCode.OK, CcostoEdit);
                }

                catch (Exception ex)
                {
                    connection.Close();

                    return Request.CreateErrorResponse(System.Net.HttpStatusCode.InternalServerError, "Error al ejecutar obtener datos: " + ex.Message);
                }
            }
        }

        public class UpdateImpRequest
        {
            public string CEN_COSTO { get; set; }
            public string CCO_DESCRI { get; set; }
            public string SUB_COSTO { get; set; }
            public string empresa { get; set; }


        }

        [HttpPost]
        public IHttpActionResult UpdateImp([FromBody] UpdateImpRequest request)
        {

            if (request == null)
            {
                return BadRequest("Datos de entrada inválidos.");
            }

            string empresa = request.empresa;
            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

                    using (SqlCommand cmd = new SqlCommand("SP_ACTUALIZAR_CENTROS_COSTO", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CENTRO", request.CEN_COSTO);
                        cmd.Parameters.AddWithValue("@NOMBRE", request.CCO_DESCRI);
                        cmd.Parameters.AddWithValue("@SUBCENTRO", request.SUB_COSTO);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        conn.Close();
                        return Ok(new { message = "Registro actualizado con éxito" });
                    }
                }

                catch (Exception ex)
                {
                    conn.Close();
                    return InternalServerError(new Exception("Error al actualizar: " + ex.Message));
                }
            }

        }

        public class AgregarSUBRequest
        {
            public string CEN_COSTO { get; set; }
            public string CCO_DESCRI { get; set; }
            public string SUB_COSTO { get; set; }
            public string empresa { get; set; }


        }

        [HttpPost]
        public IHttpActionResult AgregarSUB([FromBody] AgregarSUBRequest request)
        {

            if (request == null)
            {
                return BadRequest("Datos de entrada inválidos.");
            }

            string empresa = request.empresa;
            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

                    using (SqlCommand cmd = new SqlCommand("SP_AGREGAR_SUBCENTRO_COSTO", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CENTRO", request.CEN_COSTO);
                        cmd.Parameters.AddWithValue("@NOMBRE", request.CCO_DESCRI);
                        cmd.Parameters.AddWithValue("@SUBCENTRO", request.SUB_COSTO);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        conn.Close();
                        return Ok(new { message = "Registro agregado con éxito" });
                    }
                }

                catch (Exception ex)
                {
                    conn.Close();
                    return InternalServerError(new Exception("Error al agregar: " + ex.Message));
                }
            }

        }

        public class AgregarCCRequest
        {
            public string CEN_COSTO { get; set; }
            public string CCO_DESCRI { get; set; }
            public string SUB_COSTO { get; set; }
            public string empresa { get; set; }


        }

        [HttpPost]
        public IHttpActionResult AgregarCC([FromBody] AgregarCCRequest request)
        {

            if (request == null)
            {
                return BadRequest("Datos de entrada inválidos.");
            }

            if (request.SUB_COSTO == null)
            {
                request.SUB_COSTO = "";
            }

            string empresa = request.empresa;
            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

                    using (SqlCommand cmd = new SqlCommand("SP_AGREGAR_CENTRO_COSTO", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CENTRO", request.CEN_COSTO);
                        cmd.Parameters.AddWithValue("@NOMBRE", request.CCO_DESCRI);
                        cmd.Parameters.AddWithValue("@SUBCENTRO", request.SUB_COSTO);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        conn.Close();
                        return Ok(new { message = "Centro de Costo agregado con éxito" });
                    }
                }

                catch (Exception ex)
                {
                    conn.Close();
                    return InternalServerError(new Exception("Error al agregar: " + ex.Message));
                }
            }

        }

        public class DeleteRequest
        {
            public string CEN_COSTO { get; set; }
            public string SUB_COSTO { get; set; }
            public string empresa { get; set; }


        }

        [HttpPost]
        public IHttpActionResult Delete([FromBody] DeleteRequest request)
        {

            if (request == null)
            {
                return BadRequest("Datos de entrada inválidos.");
            }

            string empresa = request.empresa;
            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

                    using (SqlCommand cmd = new SqlCommand("SP_ELIMINAR_CENTRO_COSTO ", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CENTRO", request.CEN_COSTO);
                        cmd.Parameters.AddWithValue("@SUBCENTRO", request.SUB_COSTO);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        conn.Close();
                        return Ok(new { message = "Registro eliminado con éxito" });
                    }
                }

                catch (Exception ex)
                {
                    conn.Close();
                    return InternalServerError(new Exception("Error al eliminar: " + ex.Message));
                }
            }

        }

        // Controlador para linea maritima --------------------------------------------------------------------------------------------------

        // TRAER INFORMACION DE LINEA MARITIMA

        public class ConsultaLNA
        {
            public string LNA { get; set; }
            public string empresa { get; set; }
        }

        [HttpPost]


        public HttpResponseMessage Traer_LNA([FromBody] ConsultaLNA datosJq)
        {
            List<TABCCOST> LNAEdit = new List<TABCCOST>();

            if (datosJq.LNA == null)
                datosJq.LNA = "";

            string empresa = datosJq.empresa;

            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;  // Coloca tu cadena de conexión
            string sql = "EXEC SP_CONSULTA_LNA @LNA";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@LNA", datosJq.LNA);


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                LNAEdit.Add(new TABCCOST
                                {
                                    LNA = reader["LNA"].ToString(),
                                    NOMBRE_LNA = reader["NOL"].ToString(),
                                    PAIS_LNA = reader["PAIS"].ToString(),
                                    NIT_LNA = reader["NIT"].ToString(),
                                });

                            }
                        }
                    }

                    connection.Close();

                    return Request.CreateResponse(System.Net.HttpStatusCode.OK, LNAEdit);
                }

                catch (Exception ex)
                {
                    connection.Close();

                    return Request.CreateErrorResponse(System.Net.HttpStatusCode.InternalServerError, "Error al ejecutar obtener datos: " + ex.Message);
                }
            }
        }

        // ACTUALIZAR INFORMACION DE LINEA MARITIMA

        public class UpdateLNARequest
        {
            public string LNA { get; set; }
            public string NOMBRE_LNA { get; set; }
            public string PAIS_LNA { get; set; }
            public string NIT_LNA { get; set; }
            public string empresa { get; set; }


        }

        [HttpPost]
        public IHttpActionResult UpdateLNA([FromBody] UpdateLNARequest request)
        {

            if (request == null)
            {
                return BadRequest("Datos de entrada inválidos.");
            }

            string empresa = request.empresa;
            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

                    using (SqlCommand cmd = new SqlCommand("SP_ACTUALIZAR_LINEA", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@LNA", request.LNA);
                        cmd.Parameters.AddWithValue("@NOMBRE_LNA", request.NOMBRE_LNA);
                        cmd.Parameters.AddWithValue("@PAIS_LNA", request.PAIS_LNA);
                        cmd.Parameters.AddWithValue("@NIT_LNA", request.NIT_LNA);


                        conn.Open();
                        cmd.ExecuteNonQuery();

                        conn.Close();
                        return Ok(new { message = "Registro actualizado con éxito" });
                    }
                }

                catch (Exception ex)
                {
                    conn.Close();
                    return InternalServerError(new Exception("Error al actualizar: " + ex.Message));
                }
            }

        }

        // AGREGAR LINEA MARITIMA

        public class AgregarLNARequest
        {
            public string LNA_LINEA { get; set; }
            public string NOMBRE_LNA { get; set; }
            public string PAIS_LNA { get; set; }
            public string NIT_LNA { get; set; }
            public string empresa { get; set; }


        }

        [HttpPost]
        public IHttpActionResult AgregarLNA([FromBody] AgregarLNARequest request)
        {

            if (request == null)
            {
                return BadRequest("Datos de entrada inválidos.");
            }

            string empresa = request.empresa;
            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

                    using (SqlCommand cmd = new SqlCommand("SP_AGREGAR_LINEA", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();

                        cmd.Parameters.AddWithValue("@LNA", request.LNA_LINEA);
                        cmd.Parameters.AddWithValue("@NOMBRE_LNA", request.NOMBRE_LNA);
                        cmd.Parameters.AddWithValue("@PAIS_LNA", request.PAIS_LNA);
                        cmd.Parameters.AddWithValue("@NIT_LNA", request.NIT_LNA);


                        cmd.ExecuteNonQuery();

                        conn.Close();
                        return Ok(new { message = "Linea marítimia agregada con éxito" });
                    }
                }

                catch (Exception ex)
                {
                    conn.Close();
                    return InternalServerError(new Exception("Error al agregar: " + ex.Message));
                }
            }

        }

        // ELIMINAR REGISTRO DE LINEA MARITIMA

        public class DeleteLNARequest
        {
            public string LNA { get; set; }
            public string NIT_LNA { get; set; }
            public string empresa { get; set; }


        }

        [HttpPost]
        public IHttpActionResult DeleteLNA([FromBody] DeleteLNARequest request)
        {

            if (request == null)
            {
                return BadRequest("Datos de entrada inválidos.");
            }

            string empresa = request.empresa;
            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

                    using (SqlCommand cmd = new SqlCommand("SP_ELIMINAR_LINEA", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@LNA", request.LNA);
                        cmd.Parameters.AddWithValue("@NIT_LNA", request.NIT_LNA);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        conn.Close();
                        return Ok(new { message = "Registro eliminado con éxito" });
                    }
                }

                catch (Exception ex)
                {
                    conn.Close();
                    return InternalServerError(new Exception("Error al eliminar: " + ex.Message));
                }
            }

        }

        // ACCIONES PARA ORDEN DE NO PAGO: ONP ------------------------------------------------------------------------------------------------------


        public class ConsultaONP
        {
            public string empresa { get; set; }
            public string OBLIGACION { get; set; }
        }

        [HttpPost]


        public HttpResponseMessage TraerONP([FromBody] ConsultaONP datosJq)
        {
            List<TABCCOST> ordenEdit = new List<TABCCOST>();

            if (datosJq.OBLIGACION == null)
                datosJq.OBLIGACION = "";

            string empresa = datosJq.empresa;

            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;  // Coloca tu cadena de conexión
            string sql = "EXEC SP_CONSULTA_ONP @OBLIGACION";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@OBLIGACION", datosJq.OBLIGACION);


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ordenEdit.Add(new TABCCOST
                                {
                                    FACTURA = reader["FACTURA"].ToString(),
                                    PROVEEDOR = reader["PROVEEDOR"].ToString(),
                                    OBLIGACION = reader["OBLIGACION"].ToString(),
                                    ORDEN_PAGO = reader["ORDEN_NO_PAGO"].ToString(),
                                    OPERATIVO = reader["OPERATIVO"].ToString(),
                                    COMENTARIO = reader["COMENTARIO"].ToString(),
                                    FECHA_ONP = reader.IsDBNull(reader.GetOrdinal("FECHA")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("FECHA"))
                                });


                            }
                        }
                    }

                    connection.Close();

                    return Request.CreateResponse(System.Net.HttpStatusCode.OK, ordenEdit);
                }

                catch (Exception ex)
                {
                    connection.Close();

                    return Request.CreateErrorResponse(System.Net.HttpStatusCode.InternalServerError, "Error al ejecutar obtener datos: " + ex.Message);
                }
            }
        }

        public class UpdateONPRequest
        {
            public string FACTURA_ONP { get; set; }
            public string TERCERO_ONP { get; set; }
            public string OBLIGACION_ONP { get; set; }
            public string ORDEN_NO_PAGO_ONP { get; set; }
            public string OPERATIVO_ONP { get; set; }
            public string COMENTARIO_ONP { get; set; }
            public string DATE { get; set; }
            public string empresa { get; set; }


        }

        [HttpPost]
        public IHttpActionResult UpdateONP([FromBody] UpdateONPRequest request)
        {

            if (request == null)
            {
                return BadRequest("Datos de entrada inválidos.");
            }

            string empresa = request.empresa;
            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {

                    using (SqlCommand cmd = new SqlCommand("SP_INSERTAR_HISTORICO_ONP", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FACTURA", request.FACTURA_ONP);
                        cmd.Parameters.AddWithValue("@TERCERO", request.TERCERO_ONP);
                        cmd.Parameters.AddWithValue("@OBLIGACION", request.OBLIGACION_ONP);
                        cmd.Parameters.AddWithValue("@ORDEN_NO_PAGO", request.ORDEN_NO_PAGO_ONP);
                        cmd.Parameters.AddWithValue("@OPERATIVO", request.OPERATIVO_ONP);
                        cmd.Parameters.AddWithValue("@COMENTARIOS", request.COMENTARIO_ONP);


                        conn.Open();
                        cmd.ExecuteNonQuery();

                        conn.Close();
                        return Ok(new { message = "Registro actualizado con éxito" });
                    }
                }

                catch (Exception ex)
                {
                    conn.Close();
                    return InternalServerError(new Exception("Error al actualizar: " + ex.Message));
                }
            }
        }

        public class EmpresaRequest
        {
            public string empresa { get; set; }
        }

        [HttpPost]
        public IHttpActionResult ObtenerOrdenesPago([FromBody] EmpresaRequest request)
        {
            string empresa = request.empresa;
            List<dynamic> resultado = new List<dynamic>();

            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
            string sql = "SELECT CONSECUTIVO, OPCION FROM OPCIONES_ORDENPAGO"; // Cambia por tu tabla real

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                resultado.Add(new
                                {
                                    Consecutivo = reader["CONSECUTIVO"].ToString(),
                                    Opcion = reader["OPCION"].ToString()
                                });
                            }
                        }
                    }

                    return Ok(resultado);
                }
                catch (Exception ex)
                {
                    return InternalServerError(new Exception("Error al consultar Ordenes de No Pago: " + ex.Message));
                }
            }
        }

        public class FiltroRequest
        {
            public string empresa { get; set; }
            public string OPERATIVO { get; set; }
        }

        [HttpPost]
        public IHttpActionResult BuscarOperativos([FromBody] FiltroRequest request)
        {
            string empresa = request.empresa;
            string OPERATIVO = request.OPERATIVO ?? "";

            List<string> operativos = new List<string>();
            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;

            string sql = "SELECT DISTINCT NOMBRE FROM OPERATIVOS_ORDENPAGO WHERE NOMBRE LIKE @OPERATIVO + '%'";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@OPERATIVO", OPERATIVO);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                operativos.Add(reader["NOMBRE"].ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    return InternalServerError(new Exception("Error buscando operativos: " + ex.Message));
                }
            }

            return Ok(operativos);
        }

        // Traer orden de no pago solo visual para verificar el esado de la obligacion -----------------------------------------------------------

        public class ConsultaONPVisual
        {
            public string empresa { get; set; }
            public string OBLIGACION_VISUAL { get; set; }
        }

        [HttpPost]


        public HttpResponseMessage TraerONPVisual([FromBody] ConsultaONPVisual datosJq)
        {
            List<TABCCOST> ordenVISUALEdit = new List<TABCCOST>();
            if (datosJq.OBLIGACION_VISUAL == null)
            {
                datosJq.OBLIGACION_VISUAL = "";
            }



            string empresa = datosJq.empresa;

            string connectionString = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;  // Coloca tu cadena de conexión
            string sql = "EXEC SP_CONSULTA_ONP_VISUAL @OBLIGACION_VISUAL";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@OBLIGACION_VISUAL", datosJq.OBLIGACION_VISUAL);


                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ordenVISUALEdit.Add(new TABCCOST
                                {
                                    FACTURA = reader["FACTURA"].ToString(),
                                    PROVEEDOR = reader["TERCERO"].ToString(),
                                    OBLIGACION = reader["OBLIGACION"].ToString(),
                                    ORDEN_PAGO = reader["ORDEN_NO_PAGO"].ToString(),
                                    OPERATIVO = reader["OPERATIVO"].ToString(),
                                    COMENTARIO = reader["COMENTARIOS"].ToString(),
                                    FECHA_ONP_VISUAL = Convert.ToDateTime(reader["FECHA"]),
                                });

                            }
                        }
                    }

                    connection.Close();

                    return Request.CreateResponse(System.Net.HttpStatusCode.OK, ordenVISUALEdit);
                }

                catch (Exception ex)
                {
                    connection.Close();

                    return Request.CreateErrorResponse(System.Net.HttpStatusCode.InternalServerError, "Error al ejecutar obtener datos: " + ex.Message);
                }
            }
        }

        [HttpPost]
        public IHttpActionResult ActualizarComercialCuenta(Cuenta2 cuenta)
        {
            try
            {
                if (cuenta.IdCuenta <= 0 || cuenta.AsignadoA <= 0 || string.IsNullOrEmpty(cuenta.empresa))
                    return BadRequest("Datos incompletos o empresa no especificada");

                // Usar cadena de conexión dinámica según la empresa
                string connectionName = cuenta.empresa + "CRM";
                string connString = ConfigurationManager.ConnectionStrings[connectionName]?.ConnectionString;

                if (string.IsNullOrEmpty(connString))
                    return BadRequest("Cadena de conexión no encontrada para la empresa: " + cuenta.empresa);

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SP_ActualizarComercialCuenta", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdCuenta", cuenta.IdCuenta);
                        cmd.Parameters.AddWithValue("@AsignadoA", cuenta.AsignadoA);


                        cmd.ExecuteNonQuery();
                    }

                }
                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        public IHttpActionResult AutoComplete_Tercero([FromBody] BuscaTercero request)
        {

            var AcpTabla = new List<object>();
            string connectionString = ConfigurationManager.ConnectionStrings[request.empresa].ConnectionString;

            string sql = "EXEC Sp_BuscaTercero_Drpd @caracter";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@caracter", request.CarTercero);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                AcpTabla.Add(new
                                {
                                    CODIGO = reader["CODIGO"].ToString(),
                                    NOMBRE = reader["NOMBRE"].ToString()
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    return InternalServerError(new Exception("Error buscando Recalada: " + ex.Message));
                }
            }

            return Ok(AcpTabla);
        }

    }
}
