using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GrupoCargo.GenaralDao;
using System.Data;
using GrupoCargo.GeneralDatos;
using System.Configuration;
using Telerik.Web.UI;
using System.Collections;


namespace GrupoCargo.ModContab
{
    public partial class FrmActivarConcepto : System.Web.UI.Page
    {
        DataSet DS = new DataSet();
        GeneralDAO genraldat = new GeneralDAO();
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {

            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            string valuecolor = ConfigurationManager.AppSettings[empresa];
            RgFileDet.HeaderStyle.BackColor = System.Drawing.ColorTranslator.FromHtml(valuecolor);
            string val = ConfigurationManager.AppSettings[empresa];
            panelcabezagen.Style.Add("background-color", val);
            BtnGuardar.Style.Add("background-color", val);

        }


        protected void RadGrid1_ItemUpdated(object sender, Telerik.Web.UI.GridUpdatedEventArgs e)
        {

        }

        protected void RadGrid1_BatchEditCommand(object sender, Telerik.Web.UI.GridBatchEditingEventArgs e)
        {

        }

        protected void cboNUMERO_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DS = genraldat.ConsultGen("FILECAB AS fc RIGHT OUTER JOIN FILEDET AS fd ON fc.NUMERO = fd.NUMERO", "fd.NUMERO,fd.NUM_ITEM,  fd.DOCUMEN,DATE_CRT AS FECHA,MONEDA,  fd.DESCRIP, fd.FACTURA,  convert(bit, fd.FACTURADO)as FACTURADO", "(fd.NUMERO =  '" + e.Text.Trim() + "') order by fd.NUM_ITEM", empresa);
            RgFileDet.DataSource = DS;
            RgFileDet.DataBind();
            cboCODIGO.Text = "";
        }


        protected void cboCODIGO_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DS = genraldat.ConsultGen("FILECAB AS fc RIGHT OUTER JOIN FILEDET AS fd ON fc.NUMERO = fd.NUMERO", "fd.NUMERO,fd.NUM_ITEM,  fd.DOCUMEN,DATE_CRT AS FECHA,MONEDA,  fd.DESCRIP, fd.FACTURA,  convert(bit, fd.FACTURADO)as FACTURADO", "(fc.CODIGO =  '" + e.Value.Trim() + "') order by fd.NUM_ITEM", empresa);
            RgFileDet.DataSource = DS;
            RgFileDet.DataBind();
            cboNUMERO.Text = "";
        }


        protected void cboNUMERO_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            DS = genraldat.ConsultGen("FILEDET", "distinct TOP(5)NUMERO AS DESCRIP,NUMERO AS VAL", "NUMERO LIKE '%" + e.Text + "%'" + "", empresa);
            cboNUMERO.DataSource = DS;
            cboNUMERO.DataTextField = "DESCRIP";
            cboNUMERO.DataValueField = "VAL";
            cboNUMERO.DataBind();
        }

        protected void cboCODIGO_ItemsRequested(object sender, Telerik.Web.UI.RadComboBoxItemsRequestedEventArgs e)
        {
            DS = genraldat.ConsultGen("FILECAB", "TOP(5) CODIGO AS DESCRIP,CODIGO AS VAL", "CODIGO LIKE '%" + e.Text + "%'" + "", empresa);
            cboCODIGO.DataSource = DS;
            cboCODIGO.DataTextField = "DESCRIP";
            cboCODIGO.DataValueField = "VAL";
            cboCODIGO.DataBind();
        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            
            //string ITEMS = "";
            //string sep = "";
            if (RgFileDet.Items.Count > 0)
            {
               
                //GridDataItem fila = RgFileDet.Items[0];
                foreach (GridDataItem fila in RgFileDet.Items)
                {
                    int facturado = 0;
                    GridEditableItem editedItem = fila as GridEditableItem;
                   

                    CheckBox chk = (CheckBox)fila.Cells[8].FindControl("FACTURADO");
                    if (chk.Checked == true)
                    {
                        //ITEMS += sep + fila.Cells[2].Text.Trim();
                        //sep = ",";
                        facturado = 1;
                    }

                    string update = "UPDATE FILEDET set  facturado="+ facturado+"  WHERE NUMERO = '" + fila.GetDataKeyValue(RgFileDet.MasterTableView.DataKeyNames[0].ToString()).ToString().Trim() + "' and num_item = " + fila.Cells[2].Text.Trim() + "";

                    genraldat.ActualizaDatos(update, empresa);
                }

                string mensaje = "La Informacion fue Actualizada:";
                RadNotificationMensajesgrd.Title = "Ok";
                RadNotificationMensajesgrd.ContentIcon = "ok";
                RadNotificationMensajesgrd.Text = mensaje;
                RadNotificationMensajesgrd.Show();

                //GridDataItem fila = RgFileDet.Items[0];
                //foreach (bool chke in fila)
                //{
                //                    GridEditableItem editedItem = fila as GridEditableItem;

                //CheckBox chk =(CheckBox)fila.Cells[8].FindControl("FACTURADO"); ;


                //Hashtable newValues = new Hashtable();
                //var prueba = fila.OwnerTableView;//.GetBatchColumnEditor("DIAS_ANTES");

            }
        }
    }
}