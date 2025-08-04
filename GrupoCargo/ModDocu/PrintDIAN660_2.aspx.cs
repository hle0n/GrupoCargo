using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GrupoCargo.ModDocu
{
    public partial class PrintDIAN660_2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["cntrs"] != null)
                {
                    string wcntr = Request.QueryString["cntrs"];
                    string[] contn = wcntr.Split(',');
                    int cuenta = 1;
                    string cad = "";
                    if (contn.Length > 6)
                    {
                        foreach (string jj in contn)
                        {
                            cad = cad + jj + ", ";
                            cuenta++;
                            if (cuenta == 6)
                            {
                                cuenta = 1;
                                cad = cad + ", " + "\n";
                            }
                        }

                        lbl_descripcion_56.Text = cad;
                    }
                    else
                    {
                        lbl_descripcion_56.Text = wcntr;
                    }
                    
                }
            }
        }
    }
}