using GrupoCargo.GenaralDao;
using GrupoCargo.GeneralEntid;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GrupoCargo.Adjuntos
{
    public partial class CrearAgente : System.Web.UI.Page
    {
        string empresa = "";
        private GeneralDAO genraldat;
        protected void Page_Load(object sender, EventArgs e)
        {

            empresa = (string)Session["emp"];
        }

        protected void btn_add_agente_Click(object sender, EventArgs e)
        {      
           
            try
            {
                genraldat = new GeneralDAO();
                AGENTE_ADUANA agente_aduana = new AGENTE_ADUANA
                {
                    ID_AGENTE = "0",
                    NOMBRE_AGENTE = rdtxtNOM_AGENTE.Text.ToString().Trim(),
                    NIT_AGENTE = rdtxtNIT_AGENTE.Text.ToString().Trim()
                };
                DataSet ds = genraldat.ConsultQuery($"SELECT 1 FROM AGENTE_ADUANA WHERE NIT_AGENTE='{agente_aduana.NIT_AGENTE}'", empresa);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    RNotifi.Show("El agente ya existe, debe seleccionarlo en la lista");             
                    agente_aduana = null;
                    Session["id_agente"] = null;
                }
                else
                {
                    genraldat.InsertarRegistro(agente_aduana, "Key_agencia.dbo.AGENTE_ADUANA");
                    string id_agente = genraldat.ConsultQuery("SELECT MAX(CONVERT(INT,ID_AGENTE)) ID_AGENTE FROM AGENTE_ADUANA", empresa).Tables[0].Rows[0]["ID_AGENTE"].ToString().Trim();
                    Session["id_agente"] = id_agente;
                    rdtxtNOM_AGENTE.Text = string.Empty;
                    rdtxtNIT_AGENTE.Text = string.Empty;
                    RNotifi.Show("Agente creado correctamente");
                }
            }
            catch (Exception ex)
            {
                RNotifi.Show($"Error al guardar los datos: {ex.Message}");

            }

        }
    }
}