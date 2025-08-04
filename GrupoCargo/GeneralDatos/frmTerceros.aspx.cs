using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

using Telerik.Web.UI;
using GrupoCargo.GenaralDao;
using System.Web.UI.HtmlControls;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace GrupoCargo.GeneralDatos
{
    public partial class frmTerceros : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO GenDAO = new GeneralDAO();
        DataSet datos;
        string dpto;
        string ciudad;        
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            CargarPropiedades();
           

            if (RdteTER_FECHA.SelectedDate == null)
            {
                RdteTER_FECHA.SelectedDate = DateTime.Now;
            }
            RadAjaxManager manager = new RadAjaxManager();
            manager = RadAjaxManager.GetCurrent(Page);
            manager.AjaxSettings.AddAjaxSetting(div1, cboletra);
            manager.AjaxSettings.AddAjaxSetting(div1, RtxtDirGen);
            manager.AjaxSettings.AddAjaxSetting(div1, RNtxtnumero);
            manager.AjaxSettings.AddAjaxSetting(div1, RtxtnombreClat);
            manager.AjaxSettings.AddAjaxSetting(div1, cbonomenclat);
            manager.AjaxSettings.AddAjaxSetting(div1, Ibtnquitarcrarater);
        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("SUCURSAL", "DESCRIP", "SUCURSAL", cboTER_CIUDAD, "SUCURSAL", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "DESCRIP", "TIP_TER", cboTIPOTERCER, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "DESCRIP", "TIPACTIV", cboACT_ECO, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "TIPO_DCTO", cboTER_TIPOID, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "TIPO_EMPRESA", cboTIPO_ENT, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "TIPO_CONTRIBUYENTE", cboTER_TIPCON, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "TIPO_REGIMEN", cboTER_REGIVA, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "DESCRIPCION", "TIPO_PERSONA", cboTER_JURI,"CODIGO", "");
            UcGeneralControl.Cargarlista("Valor", "Estado", "Tbl_EstadoGen", cboACTIVO);
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "TIPO_RESP_FISCAL", cboTER_RESFIS, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "TIPO_REG_FISCAL", cboTER_REGFIS, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("Idtributo", "Cnomresfis", "RESTRIBUTO", cboTER_TRIBUTO, "Idtributo", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "DESCRIPCION", "TIPO_NIT", cboTER_NITIPO, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("NCODPAIS", "CNOMPAIS", "PAISES_DIAN", cboTER_CODPAI, "NCODPAIS", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "Departamento_DIAN", cboTER_CODDPT, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("CODUNICO", "NOMBRE", "MUNICIPIO_DIAN", cboTER_CODUNICO, "CODUNICO", "");



            UcGeneralControl.Cargarlistapor("NOMENCLATU", "DESCRIPCIO", "NOMENCLAT", cbonomenclat, "NOMENCLATU", "");
            llenarcomboxmanu();
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
        }


        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }


        void llenarcomboxmanu()
        {
           

        }

        protected void RTxtTER_RAZONS_TextChanged(object sender, EventArgs e)
        {
            GeneralDAO genraldat = new GeneralDAO();
            string wdigv = "";
            wdigv=genraldat.CalcularDigitoVerificacion(RNtxTERCERO.Value.ToString());
            RTxnTER_DIGVER.Value = Convert.ToInt32(wdigv);
            validarClie();
            
        }

        void validarClie()
        {
            DataSet DS = new DataSet();

            if (Session["buscar"] == null)
            {
                DS = GenDAO.ConsultQuery("select * from TERCEROS1 where tercero = '" + RNtxTERCERO.Text.Trim() + "'", empresa);
                if (DS.Tables[0].Rows.Count > 0)
                {
                    RadNotificationMensajesgrd.Show("YA EXISTE EL TERCERO ...  !!!");

                    Button BtnGuardar = (Button)UcGeneralGrid.FindControl("BtnGuardar");
                    BtnGuardar.Enabled = false;

                    return;
                }
                else
                {
                    Button BtnGuardar = (Button)UcGeneralGrid.FindControl("BtnGuardar");
                    BtnGuardar.Enabled = true;

                }
            }
        }


        protected void BtnGenerar_Click(object sender, EventArgs e)
        {
            RTxtTER_DIR_DI.Text = RtxtDirGen.Text; ;
        }

        protected void Ibntdir_Click(object sender, ImageClickEventArgs e)
        {
            string script = "function f(){openRadWindow(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
        }

        protected void cboletra_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtDirGen.Text += " " + e.Text;
            cboletra.SelectedValue = "";
        }

        protected void RNtxtnumero_TextChanged(object sender, EventArgs e)
        {
            RtxtDirGen.Text += " " + RNtxtnumero.Text;
            RNtxtnumero.Text = "";
        }

        protected void RtxtnombreClat_TextChanged(object sender, EventArgs e)
        {
            RtxtDirGen.Text += " " + RtxtnombreClat.Text;
            RtxtnombreClat.Text = "";
        }

        protected void cbonomenclat_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RtxtDirGen.Text += " " + e.Value;
            cbonomenclat.SelectedValue = "";
        }

        protected void Ibtnquitarcrarater_Click(object sender, ImageClickEventArgs e)
        {
            string dirval = RtxtDirGen.Text.Trim().Replace(" ", ",").Trim();
            var dat = dirval.Split(',');
            dat = dat.Where(w => w != dat[dat.Count() - 1]).ToArray();
            RtxtDirGen.Text = "";
            foreach (string datos in dat)
            {
                RtxtDirGen.Text += " " + datos.Trim();
            }
        }

        protected void coddpto_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cboTER_CODUNICO.DataValueField = "ProductID";
            cboTER_CODUNICO.DataTextField = "ProductName";
            cboTER_CODUNICO.DataSource = GetSampleSource();
            cboTER_CODUNICO.DataBind();            
        }

        protected void cboGeneral_ItemsRequested_codciu(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            cboTER_CODUNICO.DataValueField = "ProductID";
            cboTER_CODUNICO.DataTextField = "ProductName";
            cboTER_CODUNICO.DataSource = GetSampleSource();
            cboTER_CODUNICO.DataBind();

        }

        protected void codciu_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            string dato = cboTER_CODUNICO.SelectedValue;

        }

        private DataTable GetSampleSource()
        {
            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            dpto = cboTER_CODDPT.SelectedValue;
            DataTable dataTable = new DataTable();
            if (dpto != null && dpto != "")
            {
                string sql = "select NOMBRE, CODUNICO from MUNICIPIO_DIAN WHERE CODDPTO='" + dpto + "'";
                datos = GenDAO.ConsultQuery(sql, empresa);
                int validar = datos.Tables[0].Rows.Count;
                if (validar > 0)
                {
                    DataColumn column = new DataColumn();
                    column.DataType = Type.GetType("System.Int32");
                    column.ColumnName = "ProductID";
                    dataTable.Columns.Add(column);

                    column = new DataColumn();
                    column.DataType = Type.GetType("System.String");
                    column.ColumnName = "ProductName";
                    dataTable.Columns.Add(column);

                    DataColumn[] PrimaryKeyColumns = new DataColumn[1];
                    PrimaryKeyColumns[0] = dataTable.Columns["ProductID"];
                    dataTable.PrimaryKey = PrimaryKeyColumns;

                    for (int i = 0; i<validar; i++)
                    {
                        DataRow row = dataTable.NewRow();
                        row["ProductID"] = datos.Tables[0].Rows[i]["CODUNICO"].ToString().Trim();
                        row["ProductName"] = datos.Tables[0].Rows[i]["NOMBRE"].ToString().Trim();

                        dataTable.Rows.Add(row);
                    }

                }
            }
            return dataTable;

        }

        protected void AgregarCorreos_Click(object sender, EventArgs e)
        {
            Hashtable datos = datosEmails(Request);
            EmailAddressAttribute email = new EmailAddressAttribute();
            hdfTERCERO.Value = RNtxTERCERO.Text;
            datos.Add("TERCERO", hdfTERCERO.Value);
            datos.Add("EMPRESA", empresa);                 
            bool datosincorrectos = false;
            IDictionaryEnumerator i = datos.GetEnumerator();
            string emailForm = "";
            while (i.MoveNext())
            {
                if ((!i.Value.ToString().Trim().Equals("") && !i.Key.Equals("TERCERO") && !i.Key.Equals("EMPRESA")) || i.Key.Equals("MAIL_FACTURACION"))
                {
                    if(i.Key.ToString().Trim().Contains("FACTURACION") && i.Value.ToString().Trim().Equals(""))
                        datosincorrectos = true;
                    else if (!email.IsValid(i.Value.ToString().Trim()) && !i.Key.ToString().Contains("FACTURACION"))
                        datosincorrectos = true;
                    if(i.Key.ToString().Contains("FACTURACION"))
                       emailForm = $"{emailForm}{i.Value.ToString().Trim()}";
                }
            }
            if (datosincorrectos)
            {
                hdfVALIDACIONFORMATO.Value = "True";
                AbrirVentanaEmails(datos);
                emailForm = "";
                hdfVALIDACIONFORMATO.Value = "False";
            }
            else if(!emailForm.Equals(""))
            {
                //emailForm = emailForm.Remove(emailForm.Length - 1);
                hdfEMAILTERCERO.Value = emailForm;
                RTxtTER_EMAIL.Text = hdfEMAILTERCERO.Value;
                Session["datos"] = datos;
            }
            else
            {
                RTxtTER_EMAIL.Text = "";
                Session["datos"] = datos;
            }

        }

        protected void AbrirVentanaEmails(Hashtable hs)
        {
            if (!string.IsNullOrEmpty(RNtxTERCERO.Text))
            {
                string script = "function f(){openRadWindowEmails(); Sys.Application.remove_load(f)}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                CrearCamposVentana(hs);               
            }
            else
            {
                RadNotificationMensajesgrd.Show("El campo NIT se encuentra vacio");
            }
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            Hashtable datos = new Hashtable();
            datos = (Hashtable)Session["datos"];
            AbrirVentanaEmails(datos);            
        }

        protected void CrearCamposVentana(Hashtable datos)
        {
            HtmlGenericControl fila;
            EmailAddressAttribute email = new EmailAddressAttribute();
            RadTextBox textbox;
            Label label;
            Label formato = new Label();
            string[] numColumnas= TraerColumnas("TERCEROS_MAIL");    
            for(int i = 0; i < numColumnas.Length; i++)
            {
                if (numColumnas[i].Contains("MAIL"))
                {
                    string ID = numColumnas[i];
                    bool validacionFormato = false;
                    fila = CrearDiv("100%", "row");
                    label = CrearLabel("lbl" + i, ID);
                    textbox = CrearTxt(numColumnas[i].ToString());
                    if (hdfTERCERO.Value != RNtxTERCERO.Text || datos==null)
                        datos=CrearColeccion();
                    if (datos.Count>0)
                    {
                        if (ID.Contains("FACTURACION") && hdfVALIDACIONFORMATO.Value == "True" && datos[numColumnas[i]].ToString().Trim() == "")
                        {
                            textbox.Style.Add("Border-color", "#FF3333");
                            formato = CrearLabel("lblred" + i, "* Campo Obligatorio");
                            formato.Attributes.Add("style", "margin-left:15px");
                            validacionFormato = true;
                        }
                        else if (datos[numColumnas[i]].ToString().Trim() != "" && datos[numColumnas[i]] != null)
                        {                            
                            if (!email.IsValid(datos[numColumnas[i]]) && hdfVALIDACIONFORMATO.Value=="True" && !ID.Contains("FACTURACION"))                            
                            {
                                textbox.Text = datos[ID].ToString();
                                textbox.Style.Add("Border-color", "#FF3333");
                                formato = CrearLabel("lblred" + i, "* Formato incorrecto");
                                formato.Attributes.Add("style", "margin-left:15px");
                                validacionFormato = true;
                            }                            
                            else
                                textbox.Text = datos[ID].ToString();
                        }                            
                        else
                            textbox.Text = "";
                    }
                    fila.Controls.Add(label);                    
                    fila.Controls.Add(textbox);
                    if (validacionFormato)
                        fila.Controls.Add(formato);
                    placeholder.Controls.Add(fila);
                }
            }
           
                     

        }

        protected HtmlGenericControl CrearDiv(string width,string clase)
        {
            HtmlGenericControl div = new HtmlGenericControl("div");        
            div.Attributes.Add("width", width);
            div.Attributes.Add("class", clase);
            div.Attributes.Add("style", "margin: 20px");
            return div;
        }

        protected RadTextBox CrearTxt(string id)
        {
            RadTextBox textbox = new RadTextBox();
            textbox.ID = id;
            textbox.Width = 300;
            textbox.Height = 30;
            textbox.Attributes["type"] = "email";
            return textbox;
        }

        protected Label CrearLabel(string id, string texto)
        {
            Label label = new Label();
            label.ID = id;
            label.Width = 200;
            label.Height = 30;
            label.Text = texto;            
            return label;
        }



        protected string[] TraerColumnas(string tabla)
        {
            int numColumnas = 0;           
            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            DataSet dataSet = new DataSet();
            string consulta = $"select * from {tabla}";
            dataSet = GenDAO.ConsultQuery(consulta, empresa);
            string[] columnas = new string[dataSet.Tables[0].Columns.Count];
            int i = 0;
            foreach (DataColumn column in dataSet.Tables[0].Columns) {
                string columnName = column.ColumnName.ToString().Trim();
                columnas[i] = columnName;
                i++;                              
            }            
            return columnas;
        }  

        protected Hashtable CrearColeccion()
        {
            Hashtable hs = new Hashtable();
            string consulta = $"select * from TERCEROS_MAIL where TERCERO='{RNtxTERCERO.Text}'";
            DataSet DS = new DataSet();
            DS = GenDAO.ConsultQuery(consulta, empresa);
            if (DS.Tables[0].Rows.Count > 0)
            {
                foreach (DataColumn column in DS.Tables[0].Columns)
                {
                   if (column.ColumnName.Contains("MAIL"))
                   {
                      hs.Add(column.ColumnName, DS.Tables[0].Rows[0][column].ToString());                        
                   }
                }
            }
            return hs;
        }
        
        protected Hashtable datosEmails(HttpRequest requestObject)
        {
            Hashtable atributosObjeto = new Hashtable();
            
            string texto = "";
            string[] columnas = TraerColumnas("TERCEROS_MAIL");
            for (int i = 0; i < columnas.Length; i++)
            {
                Func<string, bool> validarColumna = (columna) => columna.Contains("MAIL");
                bool validacion = validarColumna(columnas[i]);
                if (validacion)
                {
                    int j = 0;
                    while (j < requestObject.Form.Keys.Count - 1)
                    {
                        string key = requestObject.Form.Keys[j].ToString();
                        RadTextBox textbox = new RadTextBox();
                        if (key.Contains(columnas[i]) && !key.Contains("ClientState"))
                            atributosObjeto.Add(columnas[i], requestObject.Form[key].ToString().Trim());
                        j++;
                    }
                }
            }
            return atributosObjeto;
        }

        protected void RNtxTERCERO_TextChanged(object sender, EventArgs e)
        {
            string wdigv = GenDAO.CalcularDigitoVerificacion(RNtxTERCERO.Text.Trim());   //Modifico HL 20240216
            RTxnTER_DIGVER.Value = Convert.ToInt32(wdigv);
        }
    }
}