using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using GrupoCargo.GenaralDao;
namespace GrupoCargo.ModCXP
{


   
    public partial class frmhojaobligprov : System.Web.UI.Page
    {

        string empresa = "";
        //DataSet DswVendedor;
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {

            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            //if (IsPostBack == false)
            //{

            //BaseDAO Ret_Dataset = new BaseDAO();

            //DswVendedor = Ret_Dataset.Execute_QueryDataset("select V.COD_VEND,T.TER_RAZONS from VENDEDOR V,TERCEROS T WHERE V.CEDULA=T.TERCERO ORDER BY 2", "VENDEDOR");
            //CboVENDEDOR.DataSource = DswVendedor.Tables["VENDEDOR"];
            //CboVENDEDOR.DataValueField = "COD_VEND";
            //CboVENDEDOR.DataTextField = "TER_RAZONS";
            //CboVENDEDOR.DataBind();
            ////CargarPropiedades();
            //}


            string QueryStringparam = "";
            string qsempresa = "EMPRESA=" + empresa;
            if (Session["DatakeyCabeza"] != null)
            {
                QueryStringparam = Session["DatakeyCabeza"].ToString().Trim();

                QueryStringparam = QueryStringparam + "&" + qsempresa;
            }
            else
            {
                QueryStringparam = "?" + qsempresa;
            }


            RadAjaxManager manager = new RadAjaxManager();
            manager = RadAjaxManager.GetCurrent(Page);
            manager.AjaxSettings.AddAjaxSetting(div1, cboletra);
            manager.AjaxSettings.AddAjaxSetting(div1, RtxtDirGen);
            manager.AjaxSettings.AddAjaxSetting(div1, RNtxtnumero);
            manager.AjaxSettings.AddAjaxSetting(div1, RtxtnombreClat);
            manager.AjaxSettings.AddAjaxSetting(div1, cbonomenclat);
            manager.AjaxSettings.AddAjaxSetting(div1,  Ibtnquitarcrarater);

            CargarPropiedades();
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            //UcGeneralControl.CargarControles((ContentPlaceHolder)Master.FindControl("MainContent"));
            UcGeneralGrid.AddControls();

        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlista("V.COD_VEND", "T.TER_RAZONS", "VENDEDOR V,TERCEROS T ", CboVENDEDOR);
            UcGeneralControl.Cargarlista("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO);
            UcGeneralControl.Cargarlista("SUCURSAL", "DESCRIP", "SUCURSAL", cboSUCURSAL);
            UcGeneralControl.Cargarlista("TIPO_PAGO", "NOM_TIPO", "PAGOS", cboTIPO_PAGO);
            UcGeneralControl.Cargarlista("SUCURSAL", "CIUDAD", "DESCRIP", "SUCURSAL", CboCIUDAD);
            //UcGeneralControl.Cargarlista("TERCERO", "TER_RAZONS", "TERCEROS", CboVendedor);
            UcGeneralControl.Cargarlista("COD_ZONA", "ZONA", "DESCRPC", "ZONA", CboZONA);
            //UcGeneralControl.SPConsulta("SP_TraerCliente");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.Cargarlista("NOMENCLATU", "NOMENCLAT", "DESCRIPCIO", "NOMENCLAT", cbonomenclat);

        }


        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }





        protected void BtnGenerar_Click(object sender, EventArgs e)
        {
            RTxtDIRECCI.Text = RtxtDirGen.Text; ;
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
    }
}