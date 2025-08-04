using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModCXC
{
    public partial class frmHojaVidaCliente : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO GenDAO = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = GenDAO.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            llenarcomboxmanu();
            CargarPropiedades();
            if (RdteFECHA.SelectedDate == null)
            {
                RdteFECHA.SelectedDate = DateTime.Now;
            }

        }

        private void CargarPropiedades()
        {
            //UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS1", cboTERCERO, "TER_RAZONS", "");
            UcGeneralControl.Cargarlistapor("SUCURSAL", "DESCRIP", "SUCURSAL", cboSUCURSAL, "SUCURSAL", "");
            UcGeneralControl.Cargarlistapor("TIPO_PAGO", "NOM_TIPO", "PAGOS",cboTIPO_PAGO, "TIPO_PAGO", "");
            UcGeneralControl.Cargarlistapor("SUCURSAL", "DESCRIP", "SUCURSAL", cboCIUDAD, "SUCURSAL", "");
            UcGeneralControl.Cargarlistapor("COD_VEND", "NOMBRE", "VENDEDOR", cboVENDEDOR, "COD_VEND", "");
            UcGeneralControl.Cargarlistapor("COD_ZONA", "DESCRPC", "ZONA", CboZONA, "COD_ZONA", "");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            
        }


        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cboTERCERO.SelectedValue != null && cboTERCERO.SelectedValue != "")
            {
                if (RTxtDIRECCI.Text.Trim() == "")
                {
                    UcGeneralControl.SPConsulta("Sp_busca_terceroHJCL", empresa);
                    UcGeneralControl.AddParamConsulta("TERCERO", cboTERCERO.SelectedValue.Trim(), DbType.String);

                }
            }
        }

        protected void cboSUCURSAL_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            validarClie();
        }


        protected void Page_PreRender(object sender, EventArgs e)
        {
           
        }


        void llenarcomboxmanu()
        {

            string consult = "";

            if (Session["ConsulWher"]!=null)
            {
                consult = Session["ConsulWher"].ToString();
            }
  
            DataSet DS = new DataSet();
            if (consult.Trim() != "")
            {
                DS = GenDAO.ConsultGen("hojaclie", "DOCUMENTOS", consult, empresa);
            }
            //cboTOM.Items.Clear();
            string[] arr = { };
            if (DS.Tables.Count > 0)
            {
                if (DS.Tables[0].Rows[0]["DOCUMENTOS"].ToString() != "")
                {
                    arr = DS.Tables[0].Rows[0]["DOCUMENTOS"].ToString().Split(',');
                }
            }



            if (cboDOCUMENTOS.Items.Count == 0)
            {

                SqlDataAdapter adapter = new SqlDataAdapter("select * from  Tbl_Lista_DOCUMENTOS" ,
                ConfigurationManager.ConnectionStrings[empresa+ "Connection"].ConnectionString);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                cboDOCUMENTOS.Items.Clear();
                foreach (DataRow dataRow in dataTable.Rows)
                {
                    RadComboBoxItem item2 = new RadComboBoxItem();
                    item2.Text = (string)dataRow["Nombre"].ToString().Trim();
                    item2.Value = dataRow["Nombre"].ToString().Trim();
                    cboDOCUMENTOS.Items.Add(item2);
                    cboDOCUMENTOS.DataBind();
                }


                //RadComboBoxItem item = new RadComboBoxItem();
                //item.Text = "Rut";
                //item.Value = "Rut";
                //if (arr.Contains(item.Value))
                //{
                //    item.Checked = true;
                //}
                //else
                //{
                //    item.Checked = false;
                //}
                //cboDOCUMENTOS.Items.Add(item);
                //item.DataBind();

                //item = new RadComboBoxItem();
                //item.Text = "Cámara de comercio";
                //item.Value = "Cámara de comercio";
                //if (arr.Contains(item.Value))
                //{
                //    item.Checked = true;
                //}
                //else
                //{
                //    item.Checked = false;
                //}
                //cboDOCUMENTOS.Items.Add(item);
                //item.DataBind();


                //item = new RadComboBoxItem();
                //item.Text = "Fotocopia CC Rep. Legal";
                //item.Value = "Fotocopia CC Rep. Legal";
                //if (arr.Contains(item.Value))
                //{
                //    item.Checked = true;
                //}
                //else
                //{
                //    item.Checked = false;
                //}
                //cboDOCUMENTOS.Items.Add(item);
                //item.DataBind();

                //item = new RadComboBoxItem();
                //item.Text = "Estados financieros";
                //item.Value = "Estados financieros";
                //if (arr.Contains(item.Value))
                //{
                //    item.Checked = true;
                //}
                //else
                //{
                //    item.Checked = false;
                //}
                //cboDOCUMENTOS.Items.Add(item);
                //item.DataBind();
           


                //item = new RadComboBoxItem();
                //item.Text = "Circular 170";
                //item.Value = "Circular 170";
                //if (arr.Contains(item.Value))
                //{
                //    item.Checked = true;
                //}
                //else
                //{
                //    item.Checked = false;
                //}
                //cboDOCUMENTOS.Items.Add(item);
                //item.DataBind();



                //item = new RadComboBoxItem();
                //item.Text = "Formato de registro y actualización de clientes";
                //item.Value = "Formato de registro y actualización de clientes";
                //if (arr.Contains(item.Value))
                //{
                //    item.Checked = true;
                //}
                //else
                //{
                //    item.Checked = false;
                //}
                //cboDOCUMENTOS.Items.Add(item);
                //item.DataBind();


                //item = new RadComboBoxItem();
                //item.Text = "Acuerdo de seguridad";
                //item.Value = "Acuerdo de seguridad";
                //if (arr.Contains(item.Value))
                //{
                //    item.Checked = true;
                //}
                //else
                //{
                //    item.Checked = false;
                //}
                //cboDOCUMENTOS.Items.Add(item);
                //item.DataBind();



                //item = new RadComboBoxItem();
                //item.Text = "Declaración de origen de fondos";
                //item.Value = "Declaración de origen de fondos";
                //if (arr.Contains(item.Value))
                //{
                //    item.Checked = true;
                //}
                //else
                //{
                //    item.Checked = false;
                //}
                //cboDOCUMENTOS.Items.Add(item);
                //item.DataBind();



                //item = new RadComboBoxItem();
                //item.Text = "Visita de seguridad";
                //item.Value = "Visita de seguridad";
                //if (arr.Contains(item.Value))
                //{
                //    item.Checked = true;
                //}
                //else
                //{
                //    item.Checked = false;
                //}
                //cboDOCUMENTOS.Items.Add(item);
                //item.DataBind();
   

                //item = new RadComboBoxItem();
                //item.Text = "Carta de garantía";
                //item.Value = "Carta de garantía";
                //if (arr.Contains(item.Value))
                //{
                //    item.Checked = true;
                //}
                //else
                //{
                //    item.Checked = false;
                //}
                //cboDOCUMENTOS.Items.Add(item);
                //item.DataBind();
                ////cboDOCUMENTOS.DataBind();
               
            }
        }



        void validarClie()
        {
            DataSet DS = new DataSet();

            if (Session["buscar"] == null)
            {
                DS = GenDAO.ConsultQuery("select * from HOJACLIE where tercero = '" + cboTERCERO.SelectedValue.Trim() + "' and SUCURSAL ='" + cboSUCURSAL.SelectedValue.Trim() + "'", empresa);
                if (DS.Tables[0].Rows.Count > 0)
                {
                    RadNotificationMensajesgrd.Show("YA EXISTE EL CLIENTE Y LA SUCURSAL ...  !!!");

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

        protected void cboDOCUMENTOS_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            llenarcomboxmanu();
        }

        protected void cboTERCERO_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            SqlDataAdapter adapter = new SqlDataAdapter("select TOP(15) TERCERO, RTRIM(TERCERO) +' - '+ RTRIM(TER_RAZONS) AS TER_RAZONS from  TERCEROS WHERE TERCERO +'-'+ TER_RAZONS LIKE '%" + e.Text+"%' ",
            ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
           cboTERCERO.Items.Clear();
            foreach (DataRow dataRow in dataTable.Rows)
            {
                RadComboBoxItem item2 = new RadComboBoxItem();
                item2.Text = (string)dataRow["TER_RAZONS"].ToString().Trim();
                item2.Value = dataRow["TERCERO"].ToString().Trim();
                cboTERCERO.Items.Add(item2);
                cboTERCERO.DataBind();
            }
        }
    }
}