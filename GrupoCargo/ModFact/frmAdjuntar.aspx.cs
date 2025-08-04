using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.IO;
using GrupoCargo.GeneralEntid;
using GrupoCargo.GenaralDao;
using System.Data;
using System.Collections;
using GrupoCargo.GeneralDao;
using System.Configuration;

namespace GrupoCargo.ModFact
{
    public partial class frmAdjuntar : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            
            CargarPropiedades();
            
        }


        protected void BtnEnviar_Click(object sender, EventArgs e)
        {
            string cod = Convert.ToString(Request.QueryString["codigo"]);
            empresa= Convert.ToString(Request.QueryString["empresa2"]);
            string ruta = "";
            string NombreRuta = "ArchivosFile";
            //string NombreRuta = Convert.ToString(Request.QueryString["nombreruta"]);
            ruta = "DATOS" + empresa + @"\" + NombreRuta + @"\";
            //cod = resultCab.Trim().Trim();// Request.QueryString["CODIGO"];

            List<string> arry = new List<string>();
            String rootPath = Server.MapPath("~");
            var files = RadAsyncUpadjun1.UploadedFiles;
            if (TipoDoc.SelectedValue != "")
            {
                if (!string.IsNullOrEmpty(cod))
                {
                    foreach (UploadedFile file in files)
                    {
                        string codigo = TipoDoc.SelectedValue;
                        string filename = codigo + " " + file.FileName.ToString().Trim();
                        string sourcePath = @"C:\windows\temp";
                        string targetPath = ruta;// ConfigurationManager.AppSettings[CargaArchivo];
                        string ncarpeta = cod.Trim();//Convert.ToString(Request.QueryString["CODIGO"]).Replace("'", "");
                        targetPath = rootPath + targetPath;
                        string sourceFile = System.IO.Path.Combine(sourcePath, file.FileName);
                        string destFile = System.IO.Path.Combine(targetPath + ncarpeta, filename);
                        var prueba = file.InputStream;
                        FileStream tmpFile = (FileStream)file.InputStream;
                        if (!System.IO.Directory.Exists(targetPath + ncarpeta))
                        {
                            System.IO.Directory.CreateDirectory(targetPath + ncarpeta);
                        }
                        System.IO.File.Copy(tmpFile.Name, destFile, true);
                        arry.Add(destFile);
                        Txtmessg.ForeColor = System.Drawing.Color.Green;
                        Txtmessg.Text = "Archivo adjunto correctamente  !! ";
                        TipoDoc.SelectedValue = "";
                        string script = "window.close();";
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "closewindows", script, true);

                    }
                }
                else
                {
                    //foreach (UploadedFile file in files)
                    //{
                    //    FileStream tmpFile = (FileStream)file.InputStream;
                    //    arry.Add(tmpFile.Name);
                    //}
                }
            }
            else
            {
                Txtmessg.ForeColor = System.Drawing.Color.Red;
                Txtmessg.Text = "Debe seleccionar el tipo de documento  !! ";
            }

        }
        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("Codigo", "Documento", "Tipos_Documentos_file", TipoDoc, "Codigo", "");
           
        }
        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
            
        }

    }
}