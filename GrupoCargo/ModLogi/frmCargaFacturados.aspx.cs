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
using System.Web.UI;

namespace GrupoCargo.ModLogi
{
    public partial class frmCargaFacturados : System.Web.UI.Page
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
                    string ruta = $"{Server.MapPath("~/")}{ConfigurationManager.AppSettings["RutaArchivosExcel"]}{ filename}";


                    if (File.Exists(ruta))
                    {
                        System.IO.File.Delete(ruta);
                    }
                    FileUploadControl.SaveAs(Server.MapPath("~/") + ConfigurationManager.AppSettings["RutaArchivosExcel"] + filename);
                    hdfRuta.Value = ruta;
                    hdfNombreArchivo.Value = filename;
                    AbrirVentanaEmergente();
                }
                catch (Exception ex)
                {
                    //FileUploadControl.Dispose();
                    RadNotificacionMensajes.Show("Error al subir los datos: " + ex.Message);
                }
                finally
                {

                    //FileUploadControl.Dispose();
                }

            }
            else
                RadNotificacionMensajes.Show("No se encontró el archivo adjunto");
        }

        protected void LimpiarOcultos()
        {
            hdfAbrirGrid.Value = "";
            hdfHojaExcel.Value = "";
            hdfNombreArchivo.Value = "";
            hdfRuta.Value = "";
            
        }

        public void AbrirVentanaEmergente()
        {
            try
            {
                string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                hdfAbrirGrid.Value = "True";
                RadGrid1.Rebind();
                //FileUploadControl.Dispose();
            }
            catch(Exception ex)
            {
                //FileUploadControl.Dispose();
                RadNotificacionMensajes.Show("Error al mostrar los datos: " + ex.Message);
            }
        }

     
        public OleDbConnection ConexionAExcel()
        {
            OleDbConnection oleDbConnection = new OleDbConnection();
            try
            {
                string extension = Path.GetExtension(hdfNombreArchivo.Value);  
                switch (extension.ToLower())
                {
                    case ".xls":
                        oleDbConnection.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + hdfRuta.Value + ";Extended Properties=Excel 8.0;Mode=Share Deny None;user id=Admin;password=;";

                        break;
                    case ".xlsx":
                        oleDbConnection.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + hdfRuta.Value + ";Extended Properties=Excel 12.0;Mode=Share Deny None;user id=Admin;password=;";

                        break;
                }
            }
            catch (Exception ex)
            {
          
            }
            return oleDbConnection;
        }

        public DataTable ObtenerHojasExcel(string ruta)
        {
            DataTable dtHojas = new DataTable();
            if (ruta.Length > 0)
            {
                OleDbConnection oleDbConnection = ConexionAExcel();
                oleDbConnection.Open();
                dtHojas = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                oleDbConnection.Close();
            }
            return dtHojas;
        }


        public DataTable ObtenerExcel()
        {
            DataTable DT_Excel = new DataTable();
            try
            {
                DataTable hojas = ObtenerHojasExcel(hdfRuta.Value);
                LlenarListaHojas(hojas);                
            
                if (hdfRuta.Value.Length > 0)
                {
                    OleDbCommand oCmd = new OleDbCommand();
                    OleDbDataAdapter oDa = new OleDbDataAdapter();
                    OleDbConnection oConn = ConexionAExcel();
                    oConn.Open();
                    oCmd.CommandText = $"SELECT * FROM [{hdfHojaExcel.Value}]";
                    oCmd.Connection = oConn;
                    oDa.SelectCommand = oCmd;
                    oDa.Fill(DT_Excel);
                    oConn.Close();
                }
                
            }
            catch(Exception ex)
            {
                if (DT_Excel.Rows.Count == 0)
                    RadNotificacionMensajes.Show("Seleccione un valor valido");
                //FileUploadControl.Dispose();
            }
            return DT_Excel;
        }

        protected void btnCargarDatos_Click(Object sender,EventArgs e)
        {
            DataTable datos = ObtenerExcel();
            ActualizarDatos(datos);
            LimpiarOcultos();

        }

        protected void ActualizarDatos(DataTable datos)
        {
            try
            {
                string query = "";
                if (datos.Rows.Count > 0)
                {
                    query = query + "'" + datos.Columns[0].ColumnName.Trim() + "',";                    
                    foreach (DataRow row in datos.Rows)
                    {
                        query = query + "'" + row[0].ToString().Trim() + "',";
                    }
                    query = query.Remove(query.Length - 1);
                }

                query = "Update FILECAB set FACTURA=1 where CODIGO in(" + query + ")";
                genraldat.ConsultQuery(query, empresa);
                RadNotificacionMensajes.Show("Los datos fueron actualizados");
            }
            catch (Exception ex)
            {
                RadNotificacionMensajes.Show("Error al cargar los datos: " + ex.Message);
            }
        }
       

        public void LlenarListaHojas(DataTable hojas)
        {        
            if (hdfHojaExcel.Value == "")
            {
                ListaHojas.Items.Clear();
                ListaHojas.Text = "";
                foreach (DataRow row in hojas.Rows)
                {
                    ListaHojas.Items.Add(row["TABLE_NAME"].ToString());
                }
                hdfHojaExcel.Value = hojas.Rows[0]["TABLE_NAME"].ToString();
            }
            else
            {
                foreach (DataRow row in hojas.Rows)
                {
                    ListaHojas.Items.Add(row["TABLE_NAME"].ToString());
                }         
            }

        }

        protected void RadGrid1_NeedDataSource1(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            try
            {
                if (hdfAbrirGrid.Value == "True")
                {
                    RadGrid1.DataSource = ObtenerExcel();
                    hdfAbrirGrid.Value = "False";
                }
            }
            catch(Exception ex)
            {
                RadNotificacionMensajes.Show("Error al mostrar los datos: " + ex.Message);
            }
        }

        protected void ListaHojas_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            hdfHojaExcel.Value = ListaHojas.Text;
            AbrirVentanaEmergente();
        }
    }
}