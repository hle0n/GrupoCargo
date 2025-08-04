using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
namespace GrupoCargo.ModContab
{
    public partial class FrmAgrupaCuenConcept : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            llenarcomboxmanu();
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");

        }


        void llenarcomboxmanu()
        {
            //cboTOM.Items.Clear();

            if (cboTIP_CPTO.Items.Count == 0)
            {
                RadComboBoxItem P = new RadComboBoxItem();
                P.Text = "PAGO DE TERCERO";
                P.Value = "P";
                cboTIP_CPTO.Items.Add(P);
                P.DataBind();
                RadComboBoxItem I = new RadComboBoxItem();
                I.Text = "IVA / RETENCION";
                I.Value = "I";
                cboTIP_CPTO.Items.Add(I);
                I.DataBind();
                RadComboBoxItem O = new RadComboBoxItem();
                O.Text = "OTROS";
                O.Value = "OTROS";
                cboTIP_CPTO.Items.Add(O);
                O.DataBind();
                cboTIP_CPTO.DataBind();
            }
        }

    }
}