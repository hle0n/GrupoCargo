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
using System.Configuration;

namespace GrupoCargo.ModDocu

{
    public partial class frmFILEKeyLog : System.Web.UI.Page
    {
        string empresa = "";
        string bl = "";
        private GeneralDAO genraldat;
        int valida = 1;                  

        protected void Page_Load(object sender, EventArgs e)
        {           
            if (Request.QueryString["NUMERO"] != null)
            {
                string codigo = Convert.ToString(Request.QueryString["NUMERO"].Replace("'", ""));
                DataSet DSwbl2 = new DataSet();
                DataSet DSwbl3 = new DataSet();                
                genraldat = new GeneralDAO();
                valida = 2;
                if (!string.IsNullOrEmpty(codigo))
                {
                    RadMenu menu = (RadMenu)Master.FindControl("menu");
                    System.Web.UI.HtmlControls.HtmlGenericControl nav = (System.Web.UI.HtmlControls.HtmlGenericControl)Master.FindControl("navcabeza");
                    empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    menu.Visible = false;
                    nav.Visible = false;
                    //cboFC_GEM.Text = codigo;
                    //cboFC_GEM.SelectedValue = codigo; 
                }
            }

            if (!IsPostBack && Request.QueryString["NUMERO"] == null)
            {
                valida = 1;
              
            }
            else
            {
                valida = 2;
            }           
            string fechadesco = "";
            string.Format("", fechadesco);
            genraldat = new GeneralDAO();

            if (cboCOD_CUST.SelectedValue=="")
            {
                cboCOD_CUST.SelectedValue = "0";
            }
            

            UsuarioDTO persona1 = (UsuarioDTO)Session["Persona"];
            string script = @"<script>
                function OnDateSelected(sender, e)
                {
                    var se = sender._clientStateFieldID;
                    var index = se.replace('ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl', '').replace('_REAL_ClientState', '').replace('_ESTIMADA_ClientState','');
                    document.getElementById('ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl' + index + '_USUARIO_ACI').value = '" + persona1.usuario.ToUpper() + @"'             
                }


            </script> ";
                   


            Page.ClientScript.RegisterStartupScript(this.GetType(), "OnDateSelected", script);





            if (RtxtCODIGO.Text.Trim() != "")
            {
                
            }

            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            if (!IsPostBack)
            {                
                Session["observacion"] = null;
               
            }
            else
            {

            }

           
            Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadAsyncUpload rasl = (RadAsyncUpload)contr.FindControl("UcGeneralGrid").FindControl("RadAsyncUpadjun");

            var prueba123 = Request.Form["__EVENTTARGET"];
            //if (XRtxtObservaciones.Text.Trim() != "" && cboDISPOSICION.Text.Trim() != "")
            if (XRtxtObservaciones.Text.Trim() != "")
            {
                //string personaduana = "";
                //if (XRtxtPerAduana.Text.Trim()!="")
                //{
                //    personaduana = "PERSONA ADUANA:"+ XRtxtPerAduana.Text.Trim();
                //}
                //RtxtObservaciones.Text = DateTime.Now + " - " + persona1.usuario + " - " + cboDISPOSICION.Text.Trim() + " - " + personaduana + " - " + XRtxtObservaciones.Text.Trim() + Environment.NewLine + RtxtObservaciones.Text;
                RtxtObservaciones.Text = DateTime.Now + " - " + persona1.usuario +  " - " + XRtxtObservaciones.Text.Trim() + Environment.NewLine + RtxtObservaciones.Text;
                XRtxtObservaciones.Text = "";
            }
        
            if (RtxtUSUARIO_ACI.Text == "")
            {
                RtxtUSUARIO_ACI.Text = persona1.usuario;
            }

            XRtxtUsuario.Text = persona1.usuario;

            if (RtxtBLEMI_ORIG.Text == "1")
            {
                RtxtBLEMI_ORIG.Text = "2";

            }
            

            if (rasl.UploadedFiles.Count > 0 || FlstListaRuta.Items.Count > 0)
            {
                var prueba = UcGeneralGrid.CampXDefectcab;
                UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";IFS=" + 1;
                prueba = UcGeneralGrid.CampXDefectcab;
            }
            else if (rasl.InitialFileInputsCount == 0 || FlstListaRuta.Items.Count == 0)
            {
                UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";IFS=" + 0;
            }




            if (persona1.usuario== RtxtUSUARIO_ACI.Text)
            {
                string format = "yyyy-MM-dd HH:mm:ss";    // modify the format depending upon input required in the column in database                             
                DateTime fecha2 = DateTime.Now;
                string fecha3 = fecha2.ToString(format);
                UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";DATE_ACT=" + fecha3;
            }

            
            //UsuarioDTO persona1 = (UsuarioDTO)Session["Persona"];
            //RtxtUSUARIO_ACI.Text = persona1.usuario;

            CargarPropiedades();


            

        }

        //protected void Page_UnLoad(object sender, EventArgs e)
        //{
        //    string prueba = "";

        //}
        protected void Page_Init(object sender, EventArgs e)
        {
            UsuarioDTO persona1 = (UsuarioDTO)Session["Persona"];
            //Session["ConsulWher"] = null;
            //Session["idCabeza"] = null;
            //Session["CargarGrilla"] = null;
            //Session["DatakeyCabeza"] = null;
            //Session["DatosEXTERNOS"] = null;
            UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";POF=" + cboPORT_DEST.Text + ";POV=" + cboPORT_ORIG.Text;

            // UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";POF=" + cboPORT_DEST.Text + ";POV=" + cboPORT_ORIG.Text + ";USUARIO_ACI=" + persona1.usuario;

            //if (persona1.roles[0].idRol.ToString() == "17")
            //{
            //    UcGeneralGrid.CodigosGen = null;
            //}
        }
        protected void BtnCargaExcelFile(object sender, EventArgs e)
        {
            
            UcGeneralControl.recargar();

        }
        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboCOD_CUST, "TER_RAZONS", "");
            UcGeneralControl.Cargarlista("PRT", "PORT_ORIG", "NMB", "PUERTO", cboPORT_ORIG);
            UcGeneralControl.Cargarlista("PRT", "PORT_DEST", "NMB", "PUERTO", cboPORT_DEST);
            UcGeneralControl.Cargarlista("CODIGO", "DISPOSICION", "NOMBRE", "Disposicion_carga", cboDISPOSICION);
            UcGeneralControl.Cargarlista("CODIGO", "INSPE_AUTO", "DESCRIP", "TBL_INSPECCION", cboINSPE_AUTO);
            UcGeneralControl.Cargarlista("lna", "VOYAGE_APL", "NOL", "LINEAMAR", cboVOYAGE_APL);
            UcGeneralControl.Cargarlista("CODIGO", "INCOTER", "NOMBRE", "INCOTERM", cboINCOTER);
            //UcGeneralControl.Cargarlista("rtrim(tercero) as info", "TERCERO + ' - '+TER_RAZONS AS TER_RAZONS ", "TERCEROS", cboCOD_CUST, true);
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            //llenarcomboxmanu();
            
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadAsyncUpload rasl = (RadAsyncUpload)contr.FindControl("UcGeneralGrid").FindControl("RadAsyncUpadjun");
            if (rasl.UploadedFiles.Count > 0 || FlstListaRuta.Items.Count > 0)
            {
                var prueba = UcGeneralGrid.CampXDefectcab;
                UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";IFS=" + 1;
                prueba = UcGeneralGrid.CampXDefectcab;
            }
            else if (rasl.InitialFileInputsCount == 0 || FlstListaRuta.Items.Count == 0)
            {
                UcGeneralGrid.CampXDefectcab = UcGeneralGrid.CampXDefectcab + ";IFS=" + 0;
            }
            if (RdteDATE_CRT.SelectedDate == null)
            {
                RdteDATE_CRT.SelectedDate = DateTime.Now;
            }       
            //RtxtCODIGO.ReadOnly = true;
            //RtxtSITIO_DESCARGUE.ReadOnly = true;
            RtxtUSUARIO_ACI.ReadOnly = true;
            RtxtBLEMI_ORIG.Visible = false;
            XRtxtUsuario.Visible = false;

            RNtxVALOR_DEPOSITO.Value = 0;
            RNtxVALOR_DROP.Value = 0;
            RNtxVALOR_DROP.Text = "0";
            RNtxVALOR_DEPOSITO.Text = "0";
            //Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            //RadGrid rgv = (RadGrid)contr.FindControl("UcGeneralGrid").FindControl("rgvFILEFECH");

            //GridDataItem item = (GridDataItem)rgv.Items[0];
            //RadCheckBox rchk = (RadCheckBox)item.FindControl("ChkDel");

            Control contr2 = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadGrid grv = (RadGrid)contr2.FindControl("UcGeneralControl").FindControl("RadgvGeneral");
            var llaves2 = grv.MasterTableView.DataKeyValues;
            string llaveValor = "";
            if (llaves2.Count == 1 && valida==2)
            {
                
                foreach (Telerik.Web.UI.DataKey i in llaves2)
                {
                    if (Request.QueryString["NUMERO"] != null && (!IsPostBack))
                    {
                        llaveValor = Request.QueryString["NUMERO"].ToString().Trim();
                    }
                    else
                    {
                        llaveValor = i["NUMERO"].ToString().Trim();
                    }
                    DataSet DSwbl2 = new DataSet();
                    DataSet DSwbl3 = new DataSet();
                    genraldat = new GeneralDAO();
                    empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    string sql = "SELECT REAL FROM FILEFECH WHERE NUMERO = '" + llaveValor + "'" + " AND CODIGO=63";
                    DSwbl2 = genraldat.ConsultQuery(sql, empresa);
                    sql = "SELECT REAL FROM FILEFECH WHERE NUMERO = '" + llaveValor + "'" + " AND CODIGO=64";
                    DSwbl3 = genraldat.ConsultQuery(sql, empresa);
                    int validar2 = DSwbl2.Tables[0].Rows.Count;
                    int validar3 = DSwbl3.Tables[0].Rows.Count;
                    if (validar2 > 0)
                    {
                        DateTime date = Convert.ToDateTime(DSwbl2.Tables[0].Rows[0]["REAL"].ToString());
                        string fecha = date.ToString("dd/MM/yyyy").Trim();
                        if (fecha == "01/01/1900")
                        {
                            XRCpruebabox.Checked = false;
                            XRCpruebabox.Enabled = true;
                            ImageButton2.Enabled = true;
                        }
                        else
                        {
                            XRCpruebabox.Enabled = false;
                            XRCpruebabox.Checked = true;
                            ImageButton2.Enabled = false;
                        }
                    }
                    else
                    {
                        XRCpruebabox.Checked = false;
                        XRCpruebabox.Enabled = true;
                        ImageButton2.Enabled = true;
                    }
                    if (validar3 > 0)
                    {
                        DateTime date = Convert.ToDateTime(DSwbl3.Tables[0].Rows[0]["REAL"].ToString());
                        string fecha = date.ToString("dd/MM/yyyy").Trim();
                        if (fecha == "01/01/1900")
                        {
                            XRCheckBox2.Checked = false;
                            XRCheckBox2.Enabled = true;
                            ImageButton1.Enabled = true;
                        }
                        else
                        {
                            XRCheckBox2.Checked = true;
                            XRCheckBox2.Enabled = false;
                            ImageButton1.Enabled = false;
                        }
                    }
                    else
                    {
                        XRCheckBox2.Checked = false;
                        XRCheckBox2.Enabled = true;
                        ImageButton1.Enabled = true;
                    }

                }

            }
        }


        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        //protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        //{
        //    UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        //}

        //protected void cboDISPOSICION_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    bool valbus = false;
        //    if (Session["buscar"] != null)
        //    {
        //        valbus = (bool)Session["buscar"];
        //    }

        //    string sep = "";
        //    if (valbus)
        //    {
        //        if (Session["observacion"] == null)
        //        {

        //            if (RtxtObservaciones.Text.Trim() != "")
        //            {
        //                Session["observacion"] = RtxtObservaciones.Text;
        //                sep = "|";
        //            }

        //            XRtxtObservaciones.Text = DateTime.Now.ToString() + " - " + RtxtObservaciones.Text + sep + e.Text;
        //        }
        //        else
        //        {
        //           // XRtxtObservaciones.Text = Session["observacion"].ToString() + "|" + DateTime.Now.ToString() + " - " + e.Text;
        //            XRtxtObservaciones.Text =  DateTime.Now.ToString() + " - " + e.Text;
        //        }
        //    }
        //    else
        //    {
        //        XRtxtObservaciones.Text = DateTime.Now.ToString() + " - " + e.Text;
        //    }

        //}

        protected void FlstListaRuta_SelectedIndexChanged(object sender, EventArgs e)
        {
            var ConsulKey = Session["ConsulWher"].ToString().Replace("AND", ",").Split(',');
            DataSet codigo = new DataSet();
            var KEY = ConsulKey[1].Split('=');

            if (XRchkDescarga.Checked == true)
            {
                  string nfile = FlstListaRuta.SelectedValue;
                  var ext = FlstListaRuta.SelectedValue.Split('.');
                  string llave = Session["idCabeza"].ToString();
                  string extension = Path.GetExtension(nfile);
                  Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
                  RadGrid grv = (RadGrid)contr.FindControl("UcGeneralControl").FindControl("RadgvGeneral");
                  Response.ClearContent();
                  Response.Clear();
                  
                  string llaveValor = KEY[1].ToString().Trim().Replace("'", ""); //item.GetDataKeyValue(llave).ToString().Trim();
                  string sql = "SELECT CODIGO FROM FILECAB WHERE NUMERO= '" + llaveValor + "'";
                  codigo = genraldat.ConsultQuery(sql, empresa);
                  int validarCod = codigo.Tables[0].Rows.Count;
                  if (validarCod > 0)
                  {
                  
                      string llavecod = codigo.Tables[0].Rows[0]["CODIGO"].ToString().Trim();
                      if (extension.Equals(".xlsx"))
                      {                        
                          Response.ContentType = "application / vnd.openxmlformats - officedocument.spreadsheetml.sheet";                        
                          Response.AppendHeader("content-disposition", "attachment; filename="+nfile);
                      }
                      else
                      {
                          Response.ContentType = "application/" + extension;// ext[1].ToString(); //+ ext[1].ToString();
                          Response.AppendHeader("content-disposition", "inline; filename=" + nfile);
                      }
                  
                      
                      //Response.WriteFile(Server.MapPath("~/DATOS" + empresa + "/FILEKeyLog/" + llaveValor + "/" + nfile));     
                      string RUTA = Server.MapPath("~/DATOS" + empresa + "/ArchivosFile/" + llavecod + "/" + nfile);
                      Response.TransmitFile(RUTA);
                      Response.Flush();                      
                      HttpContext.Current.ApplicationInstance.CompleteRequest();
                      Response.ClearContent();
                      Response.Clear();
                      FlstListaRuta.ClearSelection();

                  }              

            }
            else
            {
                FlstListaRuta.ClearSelection();
            }
        }

        protected void ImbBucarMBL_Click(object sender, ImageClickEventArgs e)
        {
            BuscarBL(RtxtBL_MASTER.Text.Trim());
        }

        protected void BuscarBL(string NumeroBL)
        {
            bl = NumeroBL;
            if (NumeroBL != "")
            {
                genraldat = new GeneralDAO();
                // var llaves = RadgvFILE.MasterTableView.DataKeyNames;

                Session["buscar"] = true;
                //GridEditableItem item = e.Item as GridEditableItem;

                string consulta = "";

                consulta = "BL_ORIG='" + NumeroBL + "'";
                DataSet dt = new DataSet();
                dt = genraldat.ConsultGen("BL", "*", consulta, empresa);
                if (dt.Tables[0].Rows.Count > 0)
                {
                    visualizarBL(dt);
                }
                else
                {
                        RNotifi.Animation = NotificationAnimation.Slide;
                        RNotifi.Title = "Revisar";
                        RNotifi.ContentIcon = "warning";
                        RNotifi.Text = "No se encontro informacion del BL" ;
                        RNotifi.Show(); ;
                }
            }
            else
            {
                RNotifi.Animation = NotificationAnimation.Slide;
                RNotifi.Title = "Revisar";
                RNotifi.ContentIcon = "warning";
                RNotifi.Text = "Debe Escribir un BL";
                RNotifi.Show();
            }
        }



        void visualizarBL(DataSet dt)
        {
            string llaveValor = "";
            string consulta = "";
            string consultaQ = "";
            string consulidCabeza = "";
            foreach (DataRow i in dt.Tables [0].Rows)
                    {
                llaveValor = RtxtBL_MASTER.Text; //item.GetDataKeyValue(i).ToString().Trim();
                consulta = "TDC='" + i["TDC"] + "' AND " + "BLS=" + i["BLS"];

                consulidCabeza = "TDC='" + i["TDC"] + "'," + "BLS=" + i["BLS"];

                Session["idCabeza"] = consulidCabeza;

                Session["CargarGrilla"] = true;
                consultaQ = "TDC='" + i["TDC"] + "'&" + "BLS=" + i["BLS"];

                string querystring = consultaQ;
                Session["DatakeyCabeza"] = "?" + consultaQ.ToString();
            }
            Session ["ConsulWher"] = consulta;

            Session ["DatosEXTERNOS"] = dt;

            //Response.Redirect("~/ModDocu/frmFILE.aspx?EMPRESA=" + empresa);


            string idcntr = "BL=" + bl;


            string QueryStringparam = "";
            string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
            QueryStringparam = qsempresa + "&" + idcntr;



            //RadWindow1.NavigateUrl = "~/ModDocu/frmBL.aspx?" + QueryStringparam;
            //string script = "function f(){openRadWindow().maximize(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);

            string querystrfile = "";
            if (Request.QueryString["NUMERO"] != null)
            {
                string codigo = Convert.ToString(Request.QueryString["NUMERO"].Replace("'", ""));
                querystrfile="&" + "NUMERO=" +codigo ;
            }

            Response.Redirect("~/ModDocu/frmBL.aspx?" + QueryStringparam+ querystrfile);


        }
        protected void ImbBuscarHBL_Click(object sender, ImageClickEventArgs e)
        {
            BuscarBL(RtxtBl_Hijo.Text.Trim());
        }

        protected void ImgCrearMBL_Click(object sender, ImageClickEventArgs e)
        {

            genraldat = new GeneralDAO();
            // var llaves = RadgvFILE.MasterTableView.DataKeyNames;

            Session["buscar"] = true;
            //GridEditableItem item = e.Item as GridEditableItem;

            string consulta = "";

            consulta = "BL_ORIG='" + RtxtBL_MASTER.Text + "'";
            DataSet dt = new DataSet();
            dt = genraldat.ConsultGen("BL", "*", consulta, empresa);

            if (dt.Tables[0].Rows.Count > 0)
            {
                RNotifi.Animation = NotificationAnimation.Slide;
                RNotifi.Title = "Revisar";
                RNotifi.ContentIcon = "warning";
                RNotifi.Text = "El BL ya existe!";
                RNotifi.Show(); ;
            }
            else
            {
                genraldat = new GeneralDAO();
                DataTable dtbl = new DataTable();
                GeneralDTO paramdto = new GeneralDTO();

                GeneralDTO gd = new GeneralDTO();
                IList<GeneralDTO> gdt = new List<GeneralDTO>();
                IList<GeneralDTO> gdtupt = new List<GeneralDTO>();
                gd = new GeneralDTO();
                gd.parametro = "bl";
                gd.valor = RtxtBL_MASTER.Text;
                gd.tipo = DbType.String;
                gdtupt.Add(gd);


                gd = new GeneralDTO();
                gd.parametro = "numfile";
                gd.valor = RtxtCODIGO.Text.Trim();
                gd.tipo = DbType.String;
                gdtupt.Add(gd);


                dtbl = genraldat.ListarGeneral(gdtupt, "Sp_Genera_bl_File", empresa);
                //valida = dtbl.Rows[0][""].ToString();
                if (dtbl.Rows.Count == 0)
                {
                    dt = genraldat.ConsultGen("BL", "*", consulta, empresa);
                    visualizarBL(dt);
                }
                else
                {
                    RNotifi.Animation = NotificationAnimation.Slide;
                    RNotifi.Title = "Revisar";
                    RNotifi.ContentIcon = "warning";
                    RNotifi.Text = "El BL no pudo ser creado";
                    RNotifi.Show(); ;
                }
            }
        }

        protected void OrdenLiberacion_Click(object sender, ImageClickEventArgs e)
        {
            if (RtxtCODIGO.Text.Trim() != "")
            {
                UsuarioDTO persona1 = (UsuarioDTO)Session["Persona"];
                string user1 = persona1.usuario;
                string codigo2 = RtxtCODIGO.Text.Trim();
                string numero;
                DataSet DSwbl = new DataSet();
                DataSet DSwbl2 = new DataSet();
                DSwbl = genraldat.ConsultQuery("SELECT NUMERO FROM FILECAB WHERE CODIGO = '" + RtxtCODIGO.Text.Trim() + "'", empresa);
                int validar = DSwbl.Tables[0].Rows.Count;
                if (validar > 0)
                {
                    numero = DSwbl.Tables[0].Rows[0]["NUMERO"].ToString().Trim();
                    DSwbl2 = genraldat.ConsultQuery("SELECT REAL FROM FILEFECH WHERE NUMERO = '" + numero.Trim() + "'" + " AND CODIGO=63", empresa);
                    int validar2 = DSwbl2.Tables[0].Rows.Count;
                    if (validar2 > 0)
                    {
                        DateTime date = Convert.ToDateTime(DSwbl2.Tables[0].Rows[0]["REAL"].ToString());
                        string fecha = date.ToString("dd/MM/yyyy").Trim();
                        if (fecha != "01/01/1900")
                        {
                            RNotifi.Animation = NotificationAnimation.Slide;
                            RNotifi.Title = "Revisar";
                            RNotifi.ContentIcon = "warning";
                            RNotifi.Text = "Ya tiene Solicitud de Liberación!!!";
                            //XRCpruebabox.Enabled = false;
                            XRCpruebabox.Checked = false;
                            //ImageButton2.Enabled = false;
                            RNotifi.Show();
                        }
                        else
                        {
                            if (XRCpruebabox.Checked == true && codigo2 != "" && codigo2 != null)
                            {
                                DataSet bObservaciones = new DataSet();
                                bObservaciones = genraldat.ConsultQuery("SELECT OBSERVACIONES FROM FILECAB WHERE CODIGO = '" + codigo2 + "'", empresa);                                       
                                string observaciones = bObservaciones.Tables[0].Rows[0]["OBSERVACIONES"].ToString().Trim();
                                string observacionesActual = "UPDATE [dbo].[FILECAB] SET OBSERVACIONES = '" + DateTime.Now + " - " + user1 + " - 07-ORDEN DE LIBERACIÓN" + Environment.NewLine + observaciones + "' WHERE CODIGO='" + codigo2 + "'";
                                genraldat.ActualizaDatos(observacionesActual, empresa);                              
                                string format = "yyyy-MM-dd HH:mm:ss";    // modify the format depending upon input required in the column in database                             
                                DateTime fecha2 = DateTime.Now;
                                string actual = "UPDATE [dbo].[FILEFECH] SET REAL = '" + fecha2.ToString(format) + "', USUARIO_ACI='"+ user1+"' WHERE NUMERO='" + numero.Trim() + "'" + " AND CODIGO=63";
                                
                                genraldat.ActualizaDatos(actual, empresa);
                              
                                XRCpruebabox.Enabled = false;
                                XRCpruebabox.Checked = true;
                                ImageButton2.Enabled = false;
                                RNotifi.Animation = NotificationAnimation.Slide;
                                RNotifi.Title = "Correcto";
                                RNotifi.ContentIcon = "warning";
                                RNotifi.Text = "Datos guardados correctamente !!!";
                                RNotifi.Show();
                            }
                            else
                            {
                                RNotifi.Animation = NotificationAnimation.Slide;
                                RNotifi.Title = "Revisar";
                                RNotifi.ContentIcon = "warning";
                                RNotifi.Text = "Debe seleccionar la casilla correspondiente !!!";
                                RNotifi.Show();

                            }
                        }
                    }
                    else
                    {
                        RNotifi.Animation = NotificationAnimation.Slide;
                        RNotifi.Title = "Revisar";
                        RNotifi.ContentIcon = "warning";
                        RNotifi.Text = "No se encuentra registro para Solicitud de Liberación!!!";
                        XRCpruebabox.Checked = false;
                        RNotifi.Show();
                    }
                }
                else
                {
                    RNotifi.Animation = NotificationAnimation.Slide;
                    RNotifi.Title = "Revisar";
                    RNotifi.ContentIcon = "warning";
                    RNotifi.Text = "Debe guardar primero la información del File!!!";
                    XRCpruebabox.Checked = false;
                    RNotifi.Show(); ;
                }
            }
            else
            {
                RNotifi.Animation = NotificationAnimation.Slide;
                RNotifi.Title = "Revisar";
                RNotifi.ContentIcon = "warning";
                RNotifi.Text = "No se encuentra información del File!!!";
                XRCpruebabox.Checked = false;
                RNotifi.Show(); ;
            }
        }

        protected void AprobacionLiberacion_Click(object sender, ImageClickEventArgs e)
        {
            if (RtxtCODIGO.Text.Trim() != "")
            {

                UsuarioDTO persona1 = (UsuarioDTO)Session["Persona"];
                string user1 = persona1.usuario;
                string codigo2 = RtxtCODIGO.Text.Trim();
                string numero;
                DataSet DSwbl = new DataSet();
                DataSet DSwbl2 = new DataSet();                
                DSwbl = genraldat.ConsultQuery("SELECT NUMERO FROM FILECAB WHERE CODIGO = '" + RtxtCODIGO.Text.Trim() + "'", empresa);
                int validar = DSwbl.Tables[0].Rows.Count;
                if (validar>0)
                {
                    numero = DSwbl.Tables[0].Rows[0]["NUMERO"].ToString().Trim();                   
                    DSwbl2 = genraldat.ConsultQuery("SELECT REAL FROM FILEFECH WHERE NUMERO = '" + numero.Trim() + "'" + " AND CODIGO=64", empresa);
                    int validar2 = DSwbl2.Tables[0].Rows.Count;
                    if (validar2 > 0)
                    {
                        DateTime date = Convert.ToDateTime(DSwbl2.Tables[0].Rows[0]["REAL"].ToString());
                        string fecha = date.ToString("dd/MM/yyyy").Trim();
                        if (fecha != "01/01/1900")
                        {
                            RNotifi.Animation = NotificationAnimation.Slide;
                            RNotifi.Title = "Revisar";
                            RNotifi.ContentIcon = "warning";
                            RNotifi.Text = "Ya tiene Aprobación de Liberación!!!";
                            XRCheckBox2.Checked = false;
                            RNotifi.Show();
                        }
                        else
                        {
                            if (XRCheckBox2.Checked == true && codigo2 != "" && codigo2 != null)
                            {
                                DataSet bObservaciones = new DataSet();
                                bObservaciones = genraldat.ConsultQuery("SELECT OBSERVACIONES FROM FILECAB WHERE CODIGO = '" + codigo2 + "'", empresa);                                                            
                                string observaciones = bObservaciones.Tables[0].Rows[0]["OBSERVACIONES"].ToString().Trim();                                    
                                string observacionesActual = "UPDATE [dbo].[FILECAB] SET OBSERVACIONES = '" +DateTime.Now + " - " + user1 + " - 08-CONFIRMACIÓN DE LIBERACIÓN" + Environment.NewLine + observaciones+"' WHERE CODIGO='"+ codigo2 + "'";
                                genraldat.ActualizaDatos(observacionesActual, empresa);                             
                                string format = "yyyy-MM-dd HH:mm:ss";    // modify the format depending upon input required in the column in database                             
                                DateTime fecha2 = DateTime.Now;
                                string actual = "UPDATE [dbo].[FILEFECH] SET REAL = '" + fecha2.ToString(format) + "', USUARIO_ACI='" + user1 + "' WHERE NUMERO='" + numero.Trim() + "'" + " AND CODIGO=64";
                                genraldat.ActualizaDatos(actual, empresa);
                                //XRCheckBox2.Enabled = false;        
                       
                                XRCheckBox2.Checked = true;
                                XRCheckBox2.Enabled = false;
                                ImageButton1.Enabled = false;                                
                                RNotifi.Animation = NotificationAnimation.Slide;
                                RNotifi.Title = "Correcto";
                                RNotifi.ContentIcon = "warning";
                                RNotifi.Text = "Datos guardados correctamente !!!";
                                RNotifi.Show();

                            }
                            else
                            {
                                RNotifi.Animation = NotificationAnimation.Slide;
                                RNotifi.Title = "Revisar";
                                RNotifi.ContentIcon = "warning";
                                RNotifi.Text = "Debe seleccionar la casilla correspondiente !!!";
                                RNotifi.Show(); ;
                            }
                        }
                    }
                    else
                    {
                        RNotifi.Animation = NotificationAnimation.Slide;
                        RNotifi.Title = "Revisar";
                        RNotifi.ContentIcon = "warning";
                        RNotifi.Text = "No se encuentra registro para Aprobación de Liberación!!!";
                        XRCheckBox2.Checked = false;
                        RNotifi.Show();
                    }
                }
                else
                {
                    RNotifi.Animation = NotificationAnimation.Slide;
                    RNotifi.Title = "Revisar";
                    RNotifi.ContentIcon = "warning";
                    RNotifi.Text = "Debe guardar primero la información del File!!!";
                    XRCheckBox2.Checked = false;
                    RNotifi.Show(); ;
                }
            }
            else
            {
                RNotifi.Animation = NotificationAnimation.Slide;
                RNotifi.Title = "Revisar";
                RNotifi.ContentIcon = "warning";
                RNotifi.Text = "No se encuentra información del File!!!";
                XRCheckBox2.Checked = false;
                RNotifi.Show(); ;
            }
        }

        protected void BtnAdjuntarArchivos(object sender, EventArgs e)
        {
            if (RtxtCODIGO.Text != "")
            {
                string codigo = RtxtCODIGO.Text;
                string NombreRuta = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
                string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
                string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
                string emp= empresa.ToString().Trim();
                string ruta = urlserver + "/ModFact/frmAdjuntar.aspx?" + qsempresa + "&codigo=" + codigo + "&nombreruta=" + NombreRuta + "&empresa2="+emp;
                string myScript = @"function openPopUp()
                     {
                       var popup;
                       popup=window.open(""" + ruta + @""", ""My Window"", ""height =300,width =1000"");
                     }";
                ScriptManager.RegisterStartupScript(this, typeof(Page), "script", myScript, true);

                ClientScript.RegisterStartupScript(GetType(), "MostrarVentana", "openPopUp();", true);
            }
            else
            {
                RNotifi.Title = "No se encuentra informacion del File: ";
                RNotifi.Show();

            }

        }
        protected void ImgcrearHBL_Click(object sender, ImageClickEventArgs e)
        {
            genraldat = new GeneralDAO();
            // var llaves = RadgvFILE.MasterTableView.DataKeyNames;

            Session["buscar"] = true;
            //GridEditableItem item = e.Item as GridEditableItem;

            string consulta = "";

            consulta = "BL_ORIG='" + RtxtBl_Hijo.Text + "'";
            DataSet dt = new DataSet();
            dt = genraldat.ConsultGen("BL", "*", consulta, empresa);

            if (dt.Tables[0].Rows.Count > 0)
            {
                RNotifi.Animation = NotificationAnimation.Slide;
                RNotifi.Title = "Revisar";
                RNotifi.ContentIcon = "warning";
                RNotifi.Text = "El BL ya existe!";
                RNotifi.Show(); ;
            }
            else
            {
                genraldat = new GeneralDAO();
                DataTable dtbl = new DataTable();
                GeneralDTO paramdto = new GeneralDTO();

                GeneralDTO gd = new GeneralDTO();
                IList<GeneralDTO> gdt = new List<GeneralDTO>();
                IList<GeneralDTO> gdtupt = new List<GeneralDTO>();
                gd = new GeneralDTO();
                gd.parametro = "bl";
                gd.valor = RtxtBl_Hijo.Text;
                gd.tipo = DbType.String;
                gdtupt.Add(gd);


                gd = new GeneralDTO();
                gd.parametro = "numfile";
                gd.valor = RtxtCODIGO.Text.Trim();
                gd.tipo = DbType.String;
                gdtupt.Add(gd);


                dtbl = genraldat.ListarGeneral(gdtupt, "Sp_Genera_bl_File", empresa);
                //valida = dtbl.Rows[0][""].ToString();
                if (dtbl.Rows.Count == 0)
                {
                    dt = genraldat.ConsultGen("BL", "*", consulta, empresa);
                    visualizarBL(dt);
                }
                else
                {
                    RNotifi.Animation = NotificationAnimation.Slide;
                    RNotifi.Title = "Revisar";
                    RNotifi.ContentIcon = "warning";
                    RNotifi.Text = "El BL no pudo ser creado";
                    RNotifi.Show(); ;
                }
            }
        }

        //protected void RtxtCODIGO_TextChanged(object sender, EventArgs e)
        //{
        //    RtxtFILE_APLL.Text = RtxtCODIGO.Text;
        //}

        //protected void Button1_Click(object sender, EventArgs e)
        //{
        //    Response.Redirect(HttpContext.Current.Request.UrlReferrer.AbsolutePath);
        //}



        //void llenarcomboxmanu()
        //{
        //    if (cboINSPE_AUTO.Items.Count == 0)
        //    {
        //        RadComboBoxItem AUT = new RadComboBoxItem();
        //        AUT.Text = "AUTOMATICO";
        //        AUT.Value = "1";
        //        cboINSPE_AUTO.Items.Add(AUT);
        //        AUT.DataBind();
        //        RadComboBoxItem FIS = new RadComboBoxItem();
        //        FIS.Text = "FISICO";
        //        FIS.Value = "0";
        //        cboINSPE_AUTO.Items.Add(FIS);
        //        FIS.DataBind();
        //    }
        //}
    }
}
