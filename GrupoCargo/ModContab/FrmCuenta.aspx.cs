using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModContab
{



    public partial class FrmCuenta : System.Web.UI.Page
    {
        GeneralDAO gendao = new GeneralDAO();
        bool SWNovalida = false;
        string empresa="";
        public bool SWNoValidarCuenta
        {
            get { return SWNovalida; }
            set { SWNovalida = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            CargarPropiedades();
           empresa =gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (RNTxCUE_TASI_R.Text.Trim() == "")
            {
                RNTxCUE_TASI_R.Value = 0;
            }

            if (!IsPostBack)
            {
                RdteCUE_FECHCR.SelectedDate = DateTime.Now;
            }

        }


        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlista("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO);
            UcGeneralControl.Cargarlista("Valor", "TIP_FLU", "DescCondic", "Tbl_EstadoGen", cboTIP_FLU);
            UcGeneralControl.Cargarlista("CODIGO", "CUE_MONEDA", "NOMBRE", "TIPO_MONED_CUENTAS", cboCUE_MONEDA);
            UcGeneralControl.Cargarlista("CODIGO", "CUE_IVRETO", "DESCRIPCION", "TIPO_IMPUESTO", cboCUE_IVRETO);
            UcGeneralControl.Cargarlista("COD_CUENTA", "NIIF", "CUE_DESCRI", "CUENTAS_NIIF", cboNIIF);
            llenarcomboxmanu();
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        void llenarcomboxmanu()
        {

            //LLENAR CUE_INTERF -- Interfase con Modulo

            RadComboBoxItem item = new RadComboBoxItem();
            string[] itfmod = new string[] {"", "NINGUNO", "BANCOS","CUENTAS X PAGAR", "CUANTAS X COBRAR", "DIFERIDOS" ,"OBLIGA ITE","DEMOR/DEPOS"};
            if (cboCUE_INTERF.Items.Count == 0)
            {
                for (int i = 1; i <= 7; i++)
                {
                    item = new RadComboBoxItem();
                    item.Text = i.ToString() + " - "+itfmod[i].ToString();
                    item.Value = i.ToString();
                    cboCUE_INTERF.Items.Add(item);
                }
            }

            cboCUE_INTERF.DataBind();

            //LLENAR CUE_MONEDA --- Maneja Dolares
            //if (cboCUE_MONEDA.Items.Count == 0)
            //{
            //    item = new RadComboBoxItem();
            //    item.Text = "SI";
            //    item.Value = "S";
            //    cboCUE_MONEDA.Items.Add(item);
            //    item = new RadComboBoxItem();
            //    item.Text = "NO";
            //    item.Value = "N";
            //    cboCUE_MONEDA.Items.Add(item);

            //}
            //LLENAR cboTIP_FLU --- Tipo Flujo
            //if (cboTIP_FLU.Items.Count == 0)
            //{
            //    item = new RadComboBoxItem();
            //    item.Text = "SI";
            //    item.Value = "1";
            //    cboTIP_FLU.Items.Add(item);

            //    item = new RadComboBoxItem();
            //    item.Text = "NO";
            //    item.Value = "0";
            //    cboTIP_FLU.Items.Add(item);

            //}

            //LLENAR CUE_IVRETO --- Cuenta Impuestos
            //if (cboCUE_IVRETO.Items.Count == 0)
            //{
            //    item = new RadComboBoxItem();
            //    item.Text = "IVA";
            //    item.Value = "I";
            //    cboCUE_IVRETO.Items.Add(item);

            //    item = new RadComboBoxItem();
            //    item.Text = "RETENCION";
            //    item.Value = "R";
            //    cboCUE_IVRETO.Items.Add(item);

            //    item = new RadComboBoxItem();
            //    item.Text = "CRE";
            //    item.Value = "C";
            //    cboCUE_IVRETO.Items.Add(item);
            //}
        }


        protected void cboGeneral_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            validacuenta();
            // UcGeneralControl.CargarDatosSelect(e.Value, ((Telerik.Web.UI.RadComboBox)(sender)));
        }


        private void validacuenta()
        {


            if (ChkCUE_TERMIN.Checked == false)
            {
                ChkCUE_TEROBL.Enabled = false;
                ChkCUE_OBLDR1.Enabled = false;
                ChkCUE_OBLDR2.Enabled = false;
                ChkCUE_OBLFLU.Enabled = false;
                ChkCUE_OBLLNA.Enabled = false;
                ChkCUE_ACUTER.Enabled = false;
                ChkCUE_ACUCCO.Enabled = false;
                cboTERCERO.Enabled = false;
                cboTIP_FLU.Enabled = false;
                cboCUE_INTERF.Enabled = false;
                cboCUE_IVRETO.Enabled = false;

                RNTxBASEMINIMA.Enabled = false;


                ChkCUE_TEROBL.Checked = false;
                ChkCUE_OBLDR1.Checked = false;
                ChkCUE_OBLDR2.Checked = false;
                ChkCUE_OBLFLU.Checked = false;
                ChkCUE_OBLLNA.Checked = false;
                ChkCUE_ACUTER.Checked = false;
                ChkCUE_ACUCCO.Checked = false;

            }
            else if (ChkCUE_TERMIN.Checked == true)
            {
                ChkCUE_TEROBL.Enabled = true;
                ChkCUE_OBLDR1.Enabled = true;
                ChkCUE_OBLDR2.Enabled = true;
                ChkCUE_OBLFLU.Enabled = true;
                ChkCUE_OBLLNA.Enabled = true;
                ChkCUE_ACUTER.Enabled = true;
                ChkCUE_ACUCCO.Enabled = true;
                cboTERCERO.Enabled = true;
                cboTIP_FLU.Enabled = true;
                cboCUE_INTERF.Enabled = true;
                cboCUE_IVRETO.Enabled = true;

                RNTxBASEMINIMA.Enabled = true;
            }



            if (cboCUE_IVRETO.SelectedValue == "N" || cboCUE_IVRETO.SelectedValue == "O")
            {
                RNTxBASEMINIMA.Enabled = false;
            }
            else
            {
                RNTxBASEMINIMA.Enabled = true;
            }


            // se valida los digitos del campo codigo

            //int Diginicial = 1;
            //string codigocuenta = RtxtCOD_CUENTA.Text;
            //var revicuenta = codigocuenta.Substring(1, Diginicial);




            //foreach (string i in revicuenta)
            //{
            //    //LO QUE HARE ES ENVIAR TODO EL CODIGO Y IR QUITANDO LOS ULTIMOS DIGITOS HASTA QUE ENCUENTRE EL CODIGO QUE VA QUEDANDO ASI ENCONTRARE EL ULTIMO CODIGO Y OBTENGO LA INFORMACION  DEL NIVEL  Y NATURAL  
            //}
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!SWNoValidarCuenta)
            {
                UcGeneralControl.SPConsulta("Sp_validaCodigoCuenta",empresa);
                UcGeneralControl.AddParamConsulta("COD_CUENTA", RNtxCOD_CUENTA.Text, DbType.String);
            }



            if (RNTxCUE_TASI_R.Text.Trim() == "")
            {
                RNTxCUE_TASI_R.Value = 0;
            }
            if (RNTxBASEMINIMA.Text.Trim() == "")
            {
                RNTxBASEMINIMA.Value = 0;
            }

            if (RNTxCUE_DIGSNI.Text.Trim() == "")
            {
                RNTxCUE_DIGSNI.Value = 0;
            }

            if (RNTxCUE_NIVEL.Text.Trim() == "")
            {
                RNTxCUE_NIVEL.Value = 0;
            }


        }
        protected void RtxtCOD_CUENTA_PreRender(object sender, EventArgs e)
        {
            validacuenta();
        }

        protected void ChkCUE_TERMIN_CheckedChanged(object sender, EventArgs e)
        {
            SWNoValidarCuenta = true;
            //validacuenta();
        }

        //protected void Page_PreRenderComplete(object sender, EventArgs e)
        //{

        //}

    }
}