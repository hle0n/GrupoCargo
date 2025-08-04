using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using GrupoCargo.GenaralDao;
using System.Data;
namespace GrupoCargo.ModParametros
{
    public partial class frmBuque : System.Web.UI.Page
    {
        private GeneralDAO genraldat;
        string empresa = "";
        string nombuque = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            genraldat = new GeneralDAO();
            empresa = genraldat.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            nombuque = Convert.ToString(Request.QueryString["NMQ"].Replace("'", ""));

            RtxtNMQ.Text = nombuque;
        }


        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
                genraldat = new GeneralDAO();
                DataSet DS = new DataSet();
                DS = genraldat.ConsultGen("LINEAMAR", "TOP(10) LNA,NOL", "NOL LIKE '%" + e.Text + "%'", empresa);
                cboLNA.DataSource = DS;
                cboLNA.DataTextField = "NOL";
                cboLNA.DataValueField = "LNA";
                cboLNA.DataBind();            
        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (RtxtNAV.Text!= "")
            {
                 genraldat = new GeneralDAO();
                string mensaje = genraldat.ActualizaDatos("INSERT INTO BUQUES (NAV, NMQ, LNA, SRV, PROPIO, NAL, CALL_NUM, MATRICULA, ACTIVO, BLOQUEAR)  VALUES('"+RtxtNAV.Text+"','"+RtxtNMQ.Text+"','"+cboLNA.SelectedValue.Trim()+"','','0','"+RtxtNAL.Text+"','"+RtxtCALL_NUM.Text+"','"+RtxtMATRICULA.Text+"','1','0') ", empresa);

                if (mensaje=="")
                {

                    RadNoti.Text = "El buque fue creado con Exito";
                    RadNoti.ContentIcon = "warning";
                    RadNoti.Show();
                }
                else
                {
                    RadNoti.Text = mensaje;
                    RadNoti.ContentIcon = "ok";
                    RadNoti.Show();
                }
               
            }
            else
            {
                RadNoti.Text = "Debe ingresar CODIGO:";
                RadNoti.ContentIcon = "warning";
                RadNoti.Show();
            }
        }


    }
}