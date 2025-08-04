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
using System.Web.Services;

namespace GrupoCargo.ModDocu

{
    public partial class frmFILE_ : System.Web.UI.Page
    {
        string empresa = "";
        private GeneralDAO genraldat;       
        protected void Page_Load(object sender, EventArgs e)

        {   
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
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
            //document.getElementById('ctl00_MainContent_UcGeneralGrid_rgvFILEFECH_ctl00_ctl04_ChkDel').style.visibility = 'hidden';
            Page.ClientScript.RegisterStartupScript(this.GetType(), "OnDateSelected", script);

            if (RtxtCODIGO.Text.Trim() != "")
            {

            }

            genraldat = new GeneralDAO();
          
            if (!IsPostBack)
            {
                RdteDATE_CRT.SelectedDate = DateTime.Now;
                Session["observacion"] = null;
            }
            //else
            //{
            //    if (RtxtPROYECTO.Text.Trim() == "")
            //    {
            //        if (RtxtBL_MASTER.Text.Trim() != "")
            //        {

            //            string proyecto = "";
            //            GeneralDAO Genra = new GeneralDAO();
            //            DataSet ds = new DataSet();

            //            ds = Genra.ConsultGen("filecab", "top(1) PROYECTO", "BL_MASTER='" + RtxtBL_MASTER.Text.Trim() + "' AND (PROYECTO IS NOT NULL AND PROYECTO <> '')", empresa);


            //            if (ds.Tables[0].Rows.Count > 0)
            //            {
            //                proyecto = ds.Tables[0].Rows[0]["PROYECTO"].ToString().Trim();
            //            }
            //            else
            //            {
            //                if (empresa == "ULS")
            //                {
            //                    proyecto = RtxtCODIGO.Text.Trim().ToUpper();
            //                }
            //                else
            //                {
            //                    ds = new DataSet();
            //                    ds = Genra.ConsultGen("filecab", "max(convert(int,PROYECTO))+1 as PROYECTO ", empresa);
            //                    proyecto = ds.Tables[0].Rows[0]["PROYECTO"].ToString().Trim();
            //                }
            //            }

            //            if (proyecto != "")
            //            {
            //                RtxtPROYECTO.Text = proyecto;
            //            }
            //        }
            //    }
            //}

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
    
        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboCOD_CUST, "TER_RAZONS", "");
            UcGeneralControl.Cargarlista("CODEISO", "PORT_ORIG", "NMB", "PUERTO", cboPORT_ORIG);
            //UcGeneralControl.Cargarlista("CODDIAN", "PORT_ORIG", "NOMBRE", "LUGAREMB_DIAN", cboPORT_ORIG);
            UcGeneralControl.Cargarlista("CODEISO", "PORT_DEST", "NMB", "PUERTO", cboPORT_DEST);
            //UcGeneralControl.Cargarlista("CODDIAN", "PORT_DEST", "NOMBRE", "LUGAREMB_DIAN", cboPORT_DEST);
            UcGeneralControl.Cargarlista("CODIGO", "DISPOSICION", "NOMBRE", "Disposicion_carga", cboDISPOSICION);
            UcGeneralControl.Cargarlista("CODIGO", "INSPE_AUTO", "DESCRIP", "TBL_INSPECCION", cboINSPE_AUTO);
            UcGeneralControl.Cargarlista("lna", "VOYAGE_APL", "NOL", "LINEAMAR", cboVOYAGE_APL);
            UcGeneralControl.Cargarlista("COD_VEND", "COD_VEND", "NOMBRE", "VENDEDOR", cboCOD_VEND);
            UcGeneralControl.Cargarlista("CODIGO", "OPERATIVO", "NOMBRE", "OPERATIVO", cboOPERATIVO);
            UcGeneralControl.Cargarlista("CODIGO", "AIR_ORIG", "DESCRIPC", "CIUDAD", cboAIR_ORIG);
            UcGeneralControl.Cargarlista("CODIGO", "AIR_DEST", "DESCRIPC", "CIUDAD", cboAIR_DEST);
            UcGeneralControl.Cargarlista("CODIGO", "INCOTER", "NOMBRE", "INCOTERM", cboINCOTER);
            UcGeneralControl.Cargarlista("SIGLA_MOD", "SIGLA_MOD", "SIGLA_MOD", "MODLCNTR", cboTOM);
            //UcGeneralControl.Cargarlista("CODIGO", "BQ_MADRE", "DESCRIP", "TIPFILE", XcboBQ_MADRE);
            //UcGeneralControl.Cargarlista("rtrim(tercero) as info", "TERCERO + ' - '+TER_RAZONS AS TER_RAZONS ", "TERCEROS", cboCOD_CUST, true);

            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboCLT, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboNTF, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboCONSIG, true);
            UcGeneralControl.Cargarlista("rtrim(tercero) +  CHAR(13) + CHAR(10) +rtrim(ter_razons)+CHAR(13) + CHAR(10)+rtrim(ter_direcc)+CHAR(13) + CHAR(10)+rtrim(ter_ciudad)+CHAR(13) + CHAR(10)+rtrim(ter_telefo) as info", "TER_RAZONS", "TERCEROS", XcboFWDAGREFER, true);

            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            //llenarcomboxmanu();
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
            RtxtCODIGO.ReadOnly = true;
            RtxtSITIO_DESCARGUE.ReadOnly = true;
            RtxtUSUARIO_ACI.ReadOnly = true;
            RtxtBLEMI_ORIG.Visible = false;
            XRtxtUsuario.Visible = false;
            RtxtDOCUMEN.Visible = false;

            XcboBQ_MADRE.Items.Clear();
            XcboBQ_MADRE.DataSource = genraldat.ConsultGen("TIPFILE", "RTRIM(CODIGO)AS CODIGO,DESCRIP", empresa);
            XcboBQ_MADRE.DataTextField = "DESCRIP";
            XcboBQ_MADRE.DataValueField = "CODIGO";
            XcboBQ_MADRE.DataBind();

            if (RtxtCODIGO.Text.Trim() != "")
            {
                string tipo_file = RtxtCODIGO.Text.Substring(3, 1);
                XcboBQ_MADRE.SelectedValue = tipo_file;
                XcboBQ_MADRE.Enabled = false;
            }
            Control contr2 = (ContentPlaceHolder)Master.FindControl("MainContent");
            RadGrid grv = (RadGrid)contr2.FindControl("UcGeneralControl").FindControl("RadgvGeneral");
            var llaves2 = grv.MasterTableView.DataKeyValues;
            //yy
            if (llaves2.Count == 1)
            {
                foreach (Telerik.Web.UI.DataKey i in llaves2)
                {
                    string llaveValor = i["NUMERO"].ToString().Trim();
                    DataSet DSwbl2 = new DataSet();
                    DataSet DSwbl3 = new DataSet();
                    genraldat = new GeneralDAO();
                    empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
                    string url;
                    if (empresa == "KEY")
                    {
                        url = "tracking.agpagencia.com/KEY/";
                    }
                    else if(empresa == "BVL")
                    {
                        url = "tracking.bvlcolombia.com/BVL/";
                    }
                    else if (empresa == "OVERSEAS")
                    {
                        url = "tracking.overseas.com.co/OVS/";
                    }
                    else if (empresa == "ULS")
                    {
                        url = "tracking.ulscargo.com/ULS/";
                    }
                    else
                    {
                        url = "tracking.bvlcolombia.com/BVL/";
                    }
                    string sql;                    
                    if (Request.QueryString["NUMERO"] != null && !IsPostBack)
                    {                      
                        llaveValor = Request.QueryString["NUMERO"].ToString().Trim();
                        sql = "SELECT CODIGO FROM FILECAB WHERE NUMERO = '" + llaveValor + "'";
                    }
                    else
                    {
                        sql = "SELECT CODIGO FROM FILECAB WHERE NUMERO = '" + llaveValor + "'";
                    }
                    DSwbl2 = genraldat.ConsultQuery(sql, empresa);                   
                    int validar2 = DSwbl2.Tables[0].Rows.Count;
                    if (validar2 > 0)
                    {
                        string file = DSwbl2.Tables[0].Rows[0]["CODIGO"].ToString().Trim();
                        sql = "SELECT COD_CUST FROM FILECAB WHERE CODIGO= '" + file + "'";
                        DSwbl3 = genraldat.ConsultQuery(sql, empresa);
                        validar2 = DSwbl3.Tables[0].Rows.Count;
                        if (validar2 > 0)
                        {
                            if (DSwbl3.Tables[0].Rows[0]["COD_CUST"].ToString().Trim() != null && DSwbl3.Tables[0].Rows[0]["COD_CUST"].ToString().Trim() != "") {


                                if (!IsPostBack)
                                {
                                    LinkButton1.Text = "";
                                }

                                if (Request.QueryString["NUMERO"] != null || IsPostBack)
                                {
                                    string urlserver = "http://";
                                    int valor1 = 333333333;                                  
                                    string nit1 = DSwbl3.Tables[0].Rows[0]["COD_CUST"].ToString().Trim();                                    
                                    if(nit1.All(char.IsNumber)){
                                        double valor2 = double.Parse(nit1);
                                        double valor3 = valor1 + valor2;
                                        string nit = valor3.ToString();
                                        string ruta = urlserver + url + "TrackFile?file=" + file + "&nit=" + nit;
                                        LinkButton1.Text = ruta;
                                    }                                   
                                    else
                                    {
                                        LinkButton1.Text = "";
                                    }
                                }
                            }
                            else
                            {
                                LinkButton1.Text = "";
                            }
                        }
                        
                    }
                }
            }
            else
            {
                LinkButton1.Text = "";
            }
            

        }

      
        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }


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
                string llave = "CODIGO";// Session["idCabeza"].ToString();
                string extension = Path.GetExtension(nfile);
                Control contr = (ContentPlaceHolder)Master.FindControl("MainContent");
                RadGrid grv = (RadGrid)contr.FindControl("UcGeneralControl").FindControl("RadgvGeneral");
                Response.ClearContent();
                Response.Clear();


                //GridEditableItem item = grv.MasterTableView.Items[0] as GridEditableItem;

                string llaveValor = KEY[1].ToString().Trim().Replace("'", ""); //item.GetDataKeyValue(llave).ToString().Trim();
                string sql = "SELECT CODIGO FROM FILECAB WHERE NUMERO= '" + llaveValor + "'";
                codigo = genraldat.ConsultQuery(sql, empresa);
                int validarCod = codigo.Tables[0].Rows.Count;
                if (validarCod > 0)
                {
                    string llavecod = codigo.Tables[0].Rows[0]["CODIGO"].ToString().Trim();
                    Response.ContentType = "application/" + extension;// ext[1].ToString(); //+ ext[1].ToString();
                    Response.AppendHeader("content-disposition", "inline; filename=" + nfile);
                    string NombreRutaPag = "ArchivosFile";
                    //Response.WriteFile(Server.MapPath("~/DATOS" + empresa + "/FILEKeyLog/" + llaveValor + "/" + nfile));
                    string RUTA = Server.MapPath("~/DATOS" + empresa + "/" + NombreRutaPag + "/" + llavecod + "/" + nfile);   // TRAER DE FLA RUTA DE AGP               
                    Response.TransmitFile(RUTA);
                    Response.Flush();

                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    Response.ClearContent();
                    Response.Clear();

                    FlstListaRuta.ClearSelection();
                    //RtxtObservaciones.Text = "adada";
                    //Response.Close();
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
            if (NumeroBL != "")
            {
                genraldat = new GeneralDAO();
                // var llaves = RadgvFILE.MasterTableView.DataKeyNames;

                Session["buscar"] = true;
                //GridEditableItem item = e.Item as GridEditableItem;
                string llaveValor = "";
                string consulta = "";
                string consultaQ = "";
                string consulidCabeza = "";
                consulta = "BL_ORIG='" + NumeroBL + "'";
                DataSet dt = new DataSet();
                dt = genraldat.ConsultGen("BL", "*", consulta, empresa);
                if (dt.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow i in dt.Tables[0].Rows)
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
                    Session["ConsulWher"] = consulta;

                    Session["DatosEXTERNOS"] = dt;

                    //Response.Redirect("~/ModDocu/frmFILE.aspx?EMPRESA=" + empresa);

                    Response.Redirect("~/ModDocu/frmBL.aspx?EMPRESA=" + genraldat.EncriptarQurEmp(empresa));
                }
                else
                {
                    RNotifi.Animation = NotificationAnimation.Slide;
                    RNotifi.Title = "Revisar";
                    RNotifi.ContentIcon = "warning";
                    RNotifi.Text = "No se Encontro Información para el BL Consultado";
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

        protected void ImbBuscarHBL_Click(object sender, ImageClickEventArgs e)
        {
            BuscarBL(RtxtBl_Hijo.Text.Trim());
        }


        //void llenarcomboxmanu()
        //{
        //    //cboTOM.Items.Clear();

        //    if (cboTOM.Items.Count == 0)
        //    {
        //        RadComboBoxItem FCL = new RadComboBoxItem();
        //        FCL.Text = "FCL";
        //        FCL.Value = "FCL";
        //        cboTOM.Items.Add(FCL);
        //        FCL.DataBind();
        //        RadComboBoxItem LCL = new RadComboBoxItem();
        //        LCL.Text = "LCL";
        //        LCL.Value = "LCL";
        //        cboTOM.Items.Add(LCL);
        //        LCL.DataBind();
        //        RadComboBoxItem No = new RadComboBoxItem();
        //        No.Text = "[No";
        //        No.Value = "[No";
        //        cboTOM.Items.Add(No);
        //        No.DataBind();
        //        RadComboBoxItem Bre = new RadComboBoxItem();
        //        Bre.Text = "Bre";
        //        Bre.Value = "Bre";
        //        cboTOM.Items.Add(Bre);
        //        Bre.DataBind();
        //        cboTOM.DataBind();
        //    }
        //}


        protected void IBtnAgregaDetCargo_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            agregardetallecago();
        }

        void agregardetallecago()
        {
            string query = "";
            int cotiza = Convert.ToInt32(RtxtNUM_QUOTE.Text);       //validar si la cotizacion es del tarifario nuevo
            if(cotiza < 30000)
            {
                query = @" SELECT ROW_NUMBER() OVER(ORDER BY NUM_ITEM ASC) NUM_ITEM,DOCUMEN, NUMERO, CGO, COST_COLL, COST_PRP, VENT_COLL, VENT_PRP, MARG_COLL, MARG_PRP, FACTURA, TIPOACT, MONEDA, DESCRIP, RATE, RATE_PER, COBRO_POR, TERCERO2, COMENTARIO, FACTURADO, COMISION, NETO, BLOQUEAR, INGRESO, IVA, ACEPTADO, NRO_COTIZACION from (SELECT DOCUMEN, NUMERO, CGO, NUM_ITEM, COST_COLL, COST_PRP, VENT_COLL, VENT_PRP, MARG_COLL, MARG_PRP, FACTURA, TIPOACT, MONEDA, DESCRIP, RATE, RATE_PER, COBRO_POR, TERCERO2, COMENTARIO, FACTURADO, COMISION, NETO, BLOQUEAR, INGRESO, IVA, ACEPTADO, NRO_COTIZACION
                           FROM FILEDET
                           WHERE (NUMERO = '" + RtxtNUMERO.Text.Trim() + @"')
                           UNION ALL
                           SELECT 'FL' AS DOCUMEN,'" + RtxtNUMERO.Text.Trim() + @"' as NUMERO,CGO,(NUM_ITEM)*100, COST_COLL,COST_PRP,0 AS VENT_COLL, VENT_PRP,0 MARG_COLL, (VENT_PRP - COST_PRP) MARG_PRP,'' FACTURA,TIPOACT,MONEDA,DESCR as DESCRIP,RATE,ITEM_NO AS RATE_PER,(CASE WHEN COBRO_POR IS NULL OR COBRO_POR = '' THEN RATE_PER ELSE COBRO_POR END) COBRO_POR,'' AS TERCERO2, '' AS COMENTARIO,0 AS FACTURADO,0 AS COMISION,0 AS NETO,0 AS BLOQUEAR, INGRESO,IVA, 'N' ACEPTADO, BLS
                           FROM DETCARGOC WHERE TDC='QN' AND BLS = '" + RtxtNUM_QUOTE.Text.Trim() + "') TAB1";

                //query = @" DELETE FROM FILEDET WHERE (NUMERO = '" + RtxtNUMERO.Text.Trim() + @"' )
                //           SELECT 'FL' AS DOCUMEN,'" + RtxtNUMERO.Text.Trim() + @"' as NUMERO,CGO,ROW_NUMBER() OVER(ORDER BY CGO) NUM_ITEM, COST_COLL,COST_PRP,0 AS VENT_COLL, VENT_PRP,0 MARG_COLL, (VENT_PRP - COST_PRP) MARG_PRP,'' FACTURA,TIPOACT,MONEDA,DESCR as DESCRIP,RATE,RATE_PER,
                //            (CASE WHEN COBRO_POR IS NULL OR COBRO_POR = '' THEN RATE_PER ELSE COBRO_POR END) COBRO_POR,'' AS TERCERO2, ITEM_NO AS COMENTARIO,0 AS FACTURADO,0 AS COMISION,0 AS NETO,0 AS BLOQUEAR, INGRESO,IVA, 'S' ACEPTADO, BLS AS NRO_COTIZACION
                //           FROM DETCARGOC WHERE TDC='QN' AND BLS = '" + RtxtNUM_QUOTE.Text.Trim() + "'";
            }
            else
            {
                query = @" SELECT ROW_NUMBER() OVER(ORDER BY NUM_ITEM ASC) NUM_ITEM,DOCUMEN, NUMERO, CGO, COST_COLL, COST_PRP, VENT_COLL, VENT_PRP, MARG_COLL, MARG_PRP, FACTURA, TIPOACT, MONEDA, DESCRIP, RATE, RATE_PER, COBRO_POR, TERCERO2, COMENTARIO, FACTURADO, COMISION, NETO, BLOQUEAR, INGRESO, IVA, ACEPTADO, NRO_COTIZACION from (SELECT DOCUMEN, NUMERO, CGO, NUM_ITEM, COST_COLL, COST_PRP, VENT_COLL, VENT_PRP, MARG_COLL, MARG_PRP, FACTURA, TIPOACT, MONEDA, DESCRIP, RATE, RATE_PER, COBRO_POR, TERCERO2, COMENTARIO, FACTURADO, COMISION, NETO, BLOQUEAR, INGRESO,IVA, ACEPTADO, NRO_COTIZACION
                           FROM FILEDET
                           WHERE (NUMERO = '" + RtxtNUMERO.Text.Trim() + @"')
                           UNION ALL
                           SELECT 'FL' AS DOCUMEN,'" + RtxtNUMERO.Text.Trim() + @"' as NUMERO,CGO,(NUM_ITEM)*100, COST_COLL,COST_PRP,0 AS VENT_COLL, VENT_PRP,0 MARG_COLL, (VENT_PRP - COST_PRP) MARG_PRP,'' FACTURA,TIPOACT,MONEDA,DESCR as DESCRIP,RATE,ITEM_NO AS RATE_PER,(CASE WHEN COBRO_POR IS NULL OR COBRO_POR = '' THEN RATE_PER ELSE COBRO_POR END) COBRO_POR,'' AS TERCERO2, '' AS COMENTARIO,0 AS FACTURADO,0 AS COMISION,0 AS NETO,0 AS BLOQUEAR, INGRESO,IVA, 'N' ACEPTADO, BLS
                           FROM DETCARGOC WHERE BLS = '" + RtxtNUM_QUOTE.Text.Trim() + "') TAB1";

                //query = @" DELETE FROM FILEDET WHERE (NUMERO = '" + RtxtNUMERO.Text.Trim() + @"' )
                //           SELECT 'FL' AS DOCUMEN,'" + RtxtNUMERO.Text.Trim() + @"' as NUMERO,CGO,ROW_NUMBER() OVER(ORDER BY CGO) NUM_ITEM, COST_COLL,COST_PRP,0 AS VENT_COLL, VENT_PRP,0 MARG_COLL, (VENT_PRP - COST_PRP) MARG_PRP,'' FACTURA,TIPOACT,MONEDA,DESCR as DESCRIP,RATE,RATE_PER,
                //            (CASE WHEN COBRO_POR IS NULL OR COBRO_POR = '' THEN RATE_PER ELSE COBRO_POR END) COBRO_POR,'' AS TERCERO2, ITEM_NO AS COMENTARIO,0 AS FACTURADO,0 AS COMISION,0 AS NETO,0 AS BLOQUEAR, INGRESO,IVA, 'S' ACEPTADO, BLS AS NRO_COTIZACION
                //           FROM DETCARGOC WHERE BLS = '" + RtxtNUM_QUOTE.Text.Trim() + "'";

            }

            UcGeneralGrid.RadgvCargarGrillaVali(query, "FILEDET");
        }



        protected void ChkAPROBADO_CheckedChanged(object sender, EventArgs e)
        {
            DateTime fecha = DateTime.Parse(RdteFECH_ENVIO.SelectedDate.ToString());
            if (ChkAPROBADO.Checked==true && (fecha.ToString("MM/dd/yyyy HH:mm:ss.fff") == "01/01/1900 00:00:00.000" || fecha.ToString("MM/dd/yyyy HH:mm:ss.fff") == "01/01/1900 12:00:00.000"))
            {
                RdteFECH_ENVIO.SelectedDate = DateTime.Now;
                RdteFECH_ENVIO.DataBind();
            }
        }

        protected void ChkENVIO_FACT_CheckedChanged(object sender, EventArgs e)
        {

            DateTime fecha = DateTime.Parse(RdteFECHA_ENVIO_FACT.SelectedDate.ToString());

            if (ChkENVIO_FACT.Checked && (fecha.ToString("MM/dd/yyyy HH:mm:ss.fff") == "01/01/1900 00:00:00.000" || fecha.ToString("MM/dd/yyyy HH:mm:ss.fff") == "01/01/1900 12:00:00.000"))
            {
                RdteFECHA_ENVIO_FACT.SelectedDate = DateTime.Now;
            }
        }


        protected void XcboCLT_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtCLT.Text = XcboCLT.SelectedValue.ToString();
        }

        protected void XcboNTF_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtNTF.Text = XcboNTF.SelectedValue.ToString();
        }

        protected void XcboCONSIG_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtCONSIG.Text = XcboCONSIG.SelectedValue.ToString();

        }

        protected void XcboFWDAGREFER_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtFWDAGREFER.Text = XcboFWDAGREFER.SelectedValue.ToString();
        }

        protected void RtxtBL_MASTER_TextChanged(object sender, EventArgs e)
        {
            if (RtxtBL_MASTER.Text.Trim() != "")
            {

                string proyecto = "";
                GeneralDAO Genra = new GeneralDAO();
                DataSet ds = new DataSet();

                //ds = Genra.ConsultGen("filecab", "top(1) PROYECTO", "BL_MASTER='" + RtxtBL_MASTER.Text.Trim() + "' AND (PROYECTO IS NOT NULL AND PROYECTO <> '')", empresa);
                ds = Genra.ConsultGen("filecab", "top(1) PROYECTO", "BL_MASTER='" + RtxtBL_MASTER.Text.Trim() + "'", empresa);


                if (ds.Tables[0].Rows.Count > 0)
                {
                    proyecto = ds.Tables[0].Rows[0]["PROYECTO"].ToString().Trim();
                }
                else
                {
                    if (empresa == "ULS" || empresa == "ULSZF")
                    {
                        proyecto = RtxtCODIGO.Text.Trim().ToUpper();
                    }
                    else
                    {
                        ds = new DataSet();
                        ds = Genra.ConsultGen("filecab", "max(convert(int,PROYECTO))+1 as PROYECTO ", empresa);
                        proyecto = ds.Tables[0].Rows[0]["PROYECTO"].ToString().Trim();
                    }
                }

                if (proyecto != "")
                {
                    RtxtPROYECTO.Text = proyecto;
                }
            }
        }
      
        protected void LinkButtonClick(object sender, EventArgs e)
        {
            string ruta = LinkButton1.Text;
            string myScript = @"function openPopUp()
             {
               var popup;
               popup=window.open(""" + ruta + @""", ""My Window"");
             }";
            ScriptManager.RegisterStartupScript(this, typeof(Page), "script", myScript, true);
            ClientScript.RegisterStartupScript(GetType(), "MostrarVentana", "openPopUp();", true);               
        }
        protected void BtnCargaExcelFile(object sender, EventArgs e)
        {
            //if (RtxtNUMERO.Text != "")
            //{

            //    string numero = RtxtNUMERO.Text;
            //    string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
            //    string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
            //    string ruta = urlserver + "/ModLogi/frmCargaDetFileExcel.aspx?" + qsempresa + "&numero=" + numero;
            //    string myScript = @"function openPopUp()
            //         {
            //           var popup;
            //           popup=window.open(""" + ruta + @""", ""My Window"", ""height =700,width =800"");
            //         }";
            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "script", myScript, true);

            //    ClientScript.RegisterStartupScript(GetType(), "MostrarVentana", "openPopUp();", true);
            //}
            //else
            //{
            //    RNotifi.Title = "No se encuentra informacion del File: ";
            //    RNotifi.Show();

            //}
            UcGeneralControl.recargar();

        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            if (RtxtCODIGO.Text != string.Empty)
            {
                string codigo = $"CODIGO={RtxtCODIGO.Text.Trim()}"; 
                string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
                string QueryStringparam = $"{qsempresa}&{codigo}";                
                RadWindow1.NavigateUrl = "~/ModDocu/frmDatosAdicionalesFL.aspx?" + QueryStringparam;
                string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
            }

            
        }



        //protected void BtnAdjuntarArchivos(object sender, EventArgs e)
        //{
        //    Session["buscar"] = true;
        //    if (RtxtNUMERO.Text != "")
        //    {              
        //        string codigo = RtxtCODIGO.Text;
        //        string NombreRuta = Request.Url.Segments[Request.Url.Segments.Length - 1].Replace("frm", "").Replace(".aspx", "");
        //        string qsempresa = "EMPRESA=" + genraldat.EncriptarQurEmp(empresa);
        //        string urlserver = "http://" + HttpContext.Current.Request.Url.Authority;
        //        string emp = empresa.ToString().Trim();
        //        string ruta = urlserver + "/ModFact/frmAdjuntar.aspx?" + qsempresa + "&codigo=" + codigo + "&nombreruta=" + NombreRuta + "&empresa2=" + emp;
        //        string myScript = @"function openPopUp()
        //             {
        //               var popup;
        //               popup=window.open(""" + ruta + @""", ""My Window"", ""height =300,width =1000"");
        //             }";
        //    ScriptManager.RegisterStartupScript(this, typeof(Page), "script", myScript, true);

        //    ClientScript.RegisterStartupScript(GetType(), "MostrarVentana", "openPopUp();", true);
        //    }
        //    else
        //    {
        //        RNotifi.Title = "No se encuentra informacion del File: ";
        //        RNotifi.Show();

        //    }


        //}

    }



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
    //}
}
