using GrupoCargo.GenaralDao;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GrupoCargo.ModLogi
{
    public partial class frm_actuaizarTarifa : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        DataTable DtFCL = new DataTable();
        DataTable DtLCL = new DataTable();
        DataTable DtAEREO = new DataTable();
        DataTable DtTERRESTRE = new DataTable();
        DataTable DtAdicionales = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
        }

        protected void BtnBuscar_Click(object sender, EventArgs e)
        {
            if(drpModalidad.SelectedValue != null && drpModalidad.SelectedValue != "")
            {
                Session["DtFCL"] = null;
                DtFCL.Clear();

                Session["GridFCL"] = null;
                DtLCL.Clear();

                Session["DtAEREO"] = null;
                DtAEREO.Clear();

                DataTable DtQuery = new DataTable();
                string comando = "";

                string opcion = drpModalidad.SelectedValue.Trim();
                switch(opcion)
                {
                    case "FCL":
                        comando = "SELECT NUMERO_CT,CODIGO_CT,NOMBRE,PTO_ORI,PTO_DES,CNTR20,CNTR40,CNTR45,CNTR40H,COMODITY,MONEDA,F_VALIDA,OBSERVA,COMENTARIO,NUMERO_CT,DIASTRA FROM VALOR_MT_NEW WHERE CODIGO_CT='" + txtNumero.Text + "'";
                        DtFCL = GetData(comando);
                        if (DtFCL.Rows.Count>0)
                        {
                            GridFCL.DataSource = DtFCL;
                            GridFCL.DataBind();
                            GridFCL.Visible = true;
                            GridLCL.Visible = false;
                            GridAIR.Visible = false;
                            GridADI.Visible = false;
                            Session["DtFCL"] = DtFCL;
                        }
                        break;

                    case "LCL":
                        comando = "SELECT CODIGO_CT,NOMBRE,PTO_ORI,PTO_DES,W5_TON8,W6_TON14,WT_MAYOR_14,MINIMA,COMODITY,MONEDA,F_VALIDA,OBSERVA,COMENTARIOS,NUMERO_CT,DIASTRA FROM TARIFAS_LCL WHERE CODIGO_CT='" + txtNumero.Text + "'";
                        DtLCL = GetData(comando);
                        if (DtLCL.Rows.Count > 0)
                        {
                            GridLCL.DataSource = DtLCL;
                            GridLCL.DataBind();
                            GridLCL.Visible = true;
                            GridFCL.Visible = false;
                            GridAIR.Visible = false;
                            GridADI.Visible = false;
                            Session["DtLCL"] = DtLCL;
                        }
                        break;

                    case "AIR":
                        comando = "SELECT CODIGO_CT,NOMBRE,AER_ORI,AER_DES,KG100,KG1000,KG300,KG45,KG500,MINIMA,COMODITY,MONEDA,F_VALIDA,OBSERVA,COMENTARIO,NUMERO_CT,DIASTRA FROM VALOR_AT  WHERE CODIGO_CT='" + txtNumero.Text + "'";
                        DtAEREO = GetData(comando);
                        if (DtAEREO.Rows.Count > 0)
                        {
                            GridAIR.DataSource = DtAEREO;
                            GridAIR.DataBind();
                            GridAIR.Visible = true;
                            GridLCL.Visible = false;
                            GridFCL.Visible = false;
                            GridADI.Visible = false;
                            Session["DtAEREO"] = DtAEREO;
                        }
                        break;

                    case "TER":
                        comando = "select CODIGO_CT, CARRIER, ORIGEN, DESTINO, TIPO, TAMANO, PESO_HAST, MODO, TARIFA, F_VALIDA, MONEDA,NUMERO_CT from VALOR_TT  WHERE CODIGO_CT='" + txtNumero.Text + "'";
                        DtTERRESTRE = GetData(comando);
                        if (DtTERRESTRE.Rows.Count > 0)
                        {
                            GridTT.DataSource = DtTERRESTRE;
                            GridTT.DataBind();
                            GridTT.Visible = true;
                            GridLCL.Visible = false;
                            GridFCL.Visible = false;
                            GridAIR.Visible = false;
                            GridADI.Visible = false;
                            Session["DtTERRESTRE"] = DtTERRESTRE;
                        }
                        break;

                    case "ADI":
                        comando = "select NUMERO_CT,CODIGO_CT,NOMBRE,PTO_ORI,PTO_DES,VALOR,COMODITY,MONEDA,F_VALIDA,OBSERVA,COMENTARIO from TARIFA_ADICIONALES WHERE CODIGO_CT='" + txtNumero.Text + "'";
                        DtAdicionales = GetData(comando);
                        if (DtAdicionales.Rows.Count > 0)
                        {
                            GridADI.DataSource = DtAdicionales;
                            GridADI.DataBind();
                            GridADI.Visible = true;
                            GridTT.Visible = false;
                            GridLCL.Visible = false;
                            GridFCL.Visible = false;
                            GridAIR.Visible = false;
                            Session["DtAdicionales"] = DtAdicionales;
                        }
                        break;
                    default:
                        Label2.Text = "No se pudo eliminar el registro, VERIFIQUE !!";
                        Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                        break;

                }
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {

        }

        protected DataTable GetData(string query)
        {
            string sqlSelectCommand = query;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtConsulta = new DataTable();
            adapter.Fill(DtConsulta);
            return DtConsulta;
        }

        protected bool EjecutaComando(string query)
        {
            try
            {
                string cadena = ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString;
                SqlConnection connection = new SqlConnection(cadena);
                connection.Open();
                SqlCommand Sqlcommand = new SqlCommand(query, connection);
                Sqlcommand.ExecuteNonQuery();
                connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return false;
            }
        }

        protected void GridFCL_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                bool respuesta;

                DataRow[] Dr;

                if (Session["DtFCL"] != null)
                {
                    DtFCL = (DataTable)Session["DtFCL"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = GridFCL.Rows[index];

                            KeyValor = GridFCL.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtFCL.Select("CODIGO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                DtFCL.AcceptChanges();
                                Session["DtFCL"] = DtFCL;
                                GridFCL.DataSource = DtFCL;
                                GridFCL.DataBind();

                                respuesta = EjecutaComando("DELETE FROM VALOR_MT_NEW WHERE CODIGO_CT='" + KeyValor + "'");
                                if(respuesta)
                                {
                                    Label2.Text = "Registro Eliminado Exitosamente !!";
                                    //lblExample.ForeColor = System.Drawing.Color.Red;
                                    //Label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#33cc33");
                                    Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                                }
                                else
                                {
                                    Label2.Text = "No se pudo eliminar el registro, VERIFIQUE !!";
                                    Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);

                                }


                            }

                            break;

                        case "Actualizar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow item = GridFCL.Rows[index];

                            KeyValor = GridFCL.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            string NOMBRE = "", CNTR20 = "", CNTR40 = "", CNTR45 = "", CNTR40H = "", MONEDA = "", F_VALIDA = "", OBSERVA = "", COMENTARIO = "", cadena = "", DIASTRA = "", DIASLIBRES="";

                            Dr = DtFCL.Select("CODIGO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {
                                TextBox wnombre = (TextBox)item.FindControl("txtNOMBRE");
                                TextBox wcntr20 = (TextBox)item.FindControl("txtCNTR20");
                                TextBox wcntr40 = (TextBox)item.FindControl("txtCNTR40");
                                TextBox wcntr45 = (TextBox)item.FindControl("txtCNTR45");
                                TextBox wcntr40H = (TextBox)item.FindControl("txtCNTR40H");
                                TextBox wmoneda = (TextBox)item.FindControl("txtMONEDA");
                                TextBox wf_valida = (TextBox)item.FindControl("txtF_VALIDA");
                                TextBox wobserva = (TextBox)item.FindControl("txtOBSERVA");
                                TextBox wcomentario = (TextBox)item.FindControl("txtCOMENTARIO");
                                TextBox wdiastra = (TextBox)item.FindControl("txtDIASTRA");

                                NOMBRE = wnombre.Text.Trim();
                                CNTR20 = wcntr20.Text.Trim(); 
                                CNTR40 = wcntr40.Text.Trim(); 
                                CNTR45 = wcntr45.Text.Trim();
                                CNTR40H = wcntr40H.Text.Trim();
                                MONEDA = wmoneda.Text.Trim();
                                F_VALIDA = wf_valida.Text.Trim(); 
                                OBSERVA = wobserva.Text.Trim(); 
                                COMENTARIO = wcomentario.Text.Trim();
                                DIASTRA = wdiastra.Text.Trim();

                                DateTime lafecha = Convert.ToDateTime(F_VALIDA);
                                F_VALIDA = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');

                                cadena = "NOMBRE='" + NOMBRE + "',CNTR20=" + CNTR20 + ",CNTR40=" + CNTR40 + ",CNTR45=" + CNTR45 + ",CNTR40H=" + CNTR40H + ",MONEDA='" + MONEDA + "',F_VALIDA='" + F_VALIDA + "',OBSERVA='" + OBSERVA + "',COMENTARIO='" + COMENTARIO + "',DIASTRA=" + DIASTRA ;

                                respuesta = EjecutaComando("UPDATE VALOR_MT_NEW SET " + cadena + " WHERE CODIGO_CT='" + KeyValor + "'");

                                if (respuesta)
                                {
                                    Label2.Text = "Registro Actualizado Exitosamente !!";
                                    //lblExample.ForeColor = System.Drawing.Color.Red;
                                    //Label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#33cc33");
                                    Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                                }
                                else
                                {
                                    Label2.Text = "No se pudo actualizar el registro, VERIFIQUE !!";
                                    Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);

                                }
                            }

                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void GridAIR_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                bool respuesta;

                DataRow[] Dr;

                if (Session["DtAEREO"] != null)
                {
                    DtAEREO = (DataTable)Session["DtAEREO"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = GridAIR.Rows[index];

                            KeyValor = GridAIR.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtAEREO.Select("CODIGO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                DtAEREO.AcceptChanges();
                                Session["DtAEREO"] = DtAEREO;
                                GridAIR.DataSource = DtAEREO;
                                GridAIR.DataBind();

                                respuesta = EjecutaComando("DELETE FROM VALOR_AT WHERE CODIGO_CT='" + KeyValor + "'");
                                if (respuesta)
                                {
                                    Label2.Text = "Registro Eliminado Exitosamente !!";
                                    //lblExample.ForeColor = System.Drawing.Color.Red;
                                    //Label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#33cc33");
                                    Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                                }
                                else
                                {
                                    Label2.Text = "No se pudo eliminar el registro, VERIFIQUE !!";
                                    Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);

                                }


                            }

                            break;

                        case "Actualizar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow item = GridAIR.Rows[index];

                            KeyValor = GridAIR.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            string NOMBRE = "", KG100 = "", KG1000 = "", KG300 = "", KG45 = "", KG500="", MINIMA="",MONEDA = "", F_VALIDA = "", OBSERVA = "", COMENTARIO = "", cadena = "", DIASTRA = "";

                            Dr = DtAEREO.Select("CODIGO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {
                                TextBox wnombre = (TextBox)item.FindControl("txtNOMBRE");
                                TextBox wKG100 = (TextBox)item.FindControl("txtKG100");
                                TextBox wKG1000 = (TextBox)item.FindControl("txtKG1000");
                                TextBox wKG300 = (TextBox)item.FindControl("txtKG300");
                                TextBox wKG45 = (TextBox)item.FindControl("txtKG45");
                                TextBox wKG500 = (TextBox)item.FindControl("txtKG500");
                                TextBox wMINIMA = (TextBox)item.FindControl("txtMINIMA");
                                TextBox wmoneda = (TextBox)item.FindControl("txtMONEDA");
                                TextBox wf_valida = (TextBox)item.FindControl("txtF_VALIDA");
                                TextBox wobserva = (TextBox)item.FindControl("txtOBSERVA");
                                TextBox wcomentario = (TextBox)item.FindControl("txtCOMENTARIO");
                                TextBox wdiastra = (TextBox)item.FindControl("txtDIASTRA");

                                NOMBRE = wnombre.Text.Trim();
                                KG100 = wKG100.Text.Trim();
                                KG1000 = wKG1000.Text.Trim();
                                KG300 = wKG300.Text.Trim();
                                KG45 = wKG45.Text.Trim();
                                KG500 = wKG500.Text.Trim();
                                MINIMA = wMINIMA.Text.Trim();

                                MONEDA = wmoneda.Text.Trim();
                                F_VALIDA = wf_valida.Text.Trim();
                                OBSERVA = wobserva.Text.Trim();
                                COMENTARIO = wcomentario.Text.Trim();
                                DIASTRA = wdiastra.Text.Trim();

                                DateTime lafecha = Convert.ToDateTime(F_VALIDA);
                                F_VALIDA = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');

                                cadena = "NOMBRE='" + NOMBRE + "',KG100=" + KG100 + ",KG1000=" + KG1000 + ",KG300=" + KG300 + ",KG45=" + KG45 + ",KG500=" + KG500 + ",MINIMA=" + MINIMA + ",MONEDA='" + MONEDA + "',F_VALIDA='" + F_VALIDA + "',OBSERVA='" + OBSERVA + "',COMENTARIO='" + COMENTARIO + "',DIASTRA=" + DIASTRA ;

                                respuesta = EjecutaComando("UPDATE VALOR_AT SET " + cadena + " WHERE CODIGO_CT='" + KeyValor + "'");

                                if (respuesta)
                                {
                                    Label2.Text = "Registro Actualizado Exitosamente !!";
                                    //lblExample.ForeColor = System.Drawing.Color.Red;
                                    //Label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#33cc33");
                                    Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                                }
                                else
                                {
                                    Label2.Text = "No se pudo actualizar el registro, VERIFIQUE !!";
                                    Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);

                                }
                            }

                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void GridLCL_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                bool respuesta;

                DataRow[] Dr;

                if (Session["DtLCL"] != null)
                {
                    DtLCL = (DataTable)Session["DtLCL"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = GridLCL.Rows[index];

                            KeyValor = GridLCL.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtLCL.Select("CODIGO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                DtLCL.AcceptChanges();
                                Session["DtAEREO"] = DtLCL;
                                GridLCL.DataSource = DtLCL;
                                GridLCL.DataBind();

                                respuesta = EjecutaComando("DELETE FROM TARIFAS_LCL WHERE CODIGO_CT='" + KeyValor + "'");
                                if (respuesta)
                                {
                                    Label2.Text = "Registro Eliminado Exitosamente !!";
                                    //lblExample.ForeColor = System.Drawing.Color.Red;
                                    //Label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#33cc33");
                                    Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                                }
                                else
                                {
                                    Label2.Text = "No se pudo eliminar el registro, VERIFIQUE !!";
                                    Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);

                                }


                            }

                            break;


                        case "Actualizar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow item = GridLCL.Rows[index];

                            KeyValor = GridLCL.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            string NOMBRE = "", W5_TON8 = "", W6_TON14 = "", WT_MAYOR_14 = "", MINIMA = "", MONEDA = "", F_VALIDA = "", OBSERVA = "", COMENTARIO = "", cadena = "", DIASTRA = "";


                            Dr = DtLCL.Select("CODIGO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {
                                TextBox wnombre = (TextBox)item.FindControl("txtNOMBRE");
                                TextBox wW5_TON8 = (TextBox)item.FindControl("txtW5_TON8");
                                TextBox wW6_TON14 = (TextBox)item.FindControl("txtW6_TON14");
                                TextBox wWT_MAYOR_14 = (TextBox)item.FindControl("txtWT_MAYOR_14");
                                TextBox wMINIMA = (TextBox)item.FindControl("txtMINIMA");
                                TextBox wmoneda = (TextBox)item.FindControl("txtMONEDA");
                                TextBox wf_valida = (TextBox)item.FindControl("txtF_VALIDA");
                                TextBox wobserva = (TextBox)item.FindControl("txtOBSERVA");
                                TextBox wcomentario = (TextBox)item.FindControl("txtCOMENTARIOS");
                                TextBox wdiastra = (TextBox)item.FindControl("txtDIASTRA");

                                NOMBRE = wnombre.Text.Trim();
                                W5_TON8 = wW5_TON8.Text.Trim();
                                W6_TON14 = wW6_TON14.Text.Trim();
                                WT_MAYOR_14 = wWT_MAYOR_14.Text.Trim();
                                MINIMA = wMINIMA.Text.Trim();

                                MONEDA = wmoneda.Text.Trim();
                                F_VALIDA = wf_valida.Text.Trim();
                                OBSERVA = wobserva.Text.Trim();
                                COMENTARIO = wcomentario.Text.Trim();
                                DIASTRA = wdiastra.Text.Trim();

                                DateTime lafecha = Convert.ToDateTime(F_VALIDA);
                                F_VALIDA = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');

                                cadena = "NOMBRE='" + NOMBRE + "',W5_TON8=" + W5_TON8 + ",W6_TON14=" + W6_TON14 + ",WT_MAYOR_14=" + WT_MAYOR_14 + ",MINIMA=" + MINIMA + ",MONEDA='" + MONEDA + "',F_VALIDA='" + F_VALIDA + "',OBSERVA='" + OBSERVA + "',COMENTARIOS='" + COMENTARIO + "',DIASTRA=" + DIASTRA ;

                                respuesta = EjecutaComando("UPDATE TARIFAS_LCL SET " + cadena + " WHERE CODIGO_CT='" + KeyValor + "'");

                                if (respuesta)
                                {
                                    Label2.Text = "Registro Actualizado Exitosamente !!";
                                    //lblExample.ForeColor = System.Drawing.Color.Red;
                                    //Label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#33cc33");
                                    Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                                }
                                else
                                {
                                    Label2.Text = "No se pudo actualizar el registro, VERIFIQUE !!";
                                    Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);

                                }
                            }

                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void GridTT_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                bool respuesta;

                DataRow[] Dr;

                if (Session["DtTERRESTRE"] != null)
                {
                    DtTERRESTRE = (DataTable)Session["DtTERRESTRE"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = GridTT.Rows[index];

                            KeyValor = GridTT.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtTERRESTRE.Select("CODIGO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                DtTERRESTRE.AcceptChanges();
                                Session["DtTERRESTRE"] = DtTERRESTRE;
                                GridTT.DataSource = DtTERRESTRE;
                                GridTT.DataBind();

                                respuesta = EjecutaComando("DELETE FROM VALOR_TT WHERE CODIGO_CT='" + KeyValor + "'");
                                if (respuesta)
                                {
                                    Label2.Text = "Registro Eliminado Exitosamente !!";
                                    //lblExample.ForeColor = System.Drawing.Color.Red;
                                    //Label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#33cc33");
                                    Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                                }
                                else
                                {
                                    Label2.Text = "No se pudo eliminar el registro, VERIFIQUE !!";
                                    Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);

                                }


                            }

                            break;


                        case "Actualizar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow item = GridTT.Rows[index];

                            KeyValor = GridTT.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            string MONEDA = "", F_VALIDA = "";


                            Dr = DtTERRESTRE.Select("CODIGO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {
                                TextBox wCARRIER = (TextBox)item.FindControl("txtCARRIER");
                                TextBox wORIGEN = (TextBox)item.FindControl("txtORIGEN");
                                TextBox wDESTINO = (TextBox)item.FindControl("txtDESTINO");
                                TextBox wTIPO = (TextBox)item.FindControl("txtTIPO");
                                TextBox wTAMANO = (TextBox)item.FindControl("txtTAMANO");
                                TextBox wmoneda = (TextBox)item.FindControl("txtMONEDA");
                                TextBox wf_valida = (TextBox)item.FindControl("txtF_VALIDA");
                                TextBox wPESO_HAST = (TextBox)item.FindControl("txtPESO_HAST");
                                TextBox wMODO = (TextBox)item.FindControl("txtMODO");
                                TextBox wTARIFA = (TextBox)item.FindControl("txtTARIFA");

                                MONEDA = wmoneda.Text.Trim();
                                F_VALIDA = wf_valida.Text.Trim();

                                DateTime lafecha = Convert.ToDateTime(F_VALIDA);
                                F_VALIDA = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');

                                string cadena = "CARRIER='" + wCARRIER.Text.Trim().ToUpper() + "',ORIGEN='" + wORIGEN.Text.Trim().ToUpper() + "',DESTINO='" + wDESTINO.Text.Trim().ToUpper() + "',TIPO='" + wTIPO.Text.Trim().ToUpper() + "',TAMANO='" + wTAMANO.Text.Trim().ToUpper() + "',PESO_HAST='" + wPESO_HAST.Text.Trim().ToUpper() + "',F_VALIDA='" + F_VALIDA + "',MODO='" + wMODO.Text.Trim().ToUpper() + "',TARIFA=" + wTARIFA.Text.Trim() ;

                                respuesta = EjecutaComando("UPDATE VALOR_TT SET " + cadena + " WHERE CODIGO_CT='" + KeyValor + "'");

                                if (respuesta)
                                {
                                    Label2.Text = "Registro Actualizado Exitosamente !!";
                                    //lblExample.ForeColor = System.Drawing.Color.Red;
                                    //Label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#33cc33");
                                    Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                                }
                                else
                                {
                                    Label2.Text = "No se pudo actualizar el registro, VERIFIQUE !!";
                                    Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);

                                }
                            }

                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            bool respuesta = false;
            string opcion = drpModalidad.SelectedValue.Trim();
            switch (opcion)
            {
                case "FCL":
                     respuesta = EjecutaComando("DELETE FROM VALOR_MT_NEW WHERE NUMERO_CT='" + txtGrupo.Text.Trim() + "'");
                    if (respuesta)
                    {
                        Label2.Text = "Registro Eliminado Exitosamente !!";
                        Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                    }
                    else
                    {
                        Label2.Text = "No se pudo eliminar el registro, VERIFIQUE !!";
                        Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                    }
                    break;

                case "LCL":
                    respuesta = EjecutaComando("DELETE FROM TARIFAS_LCL WHERE NUMERO_CT='" + txtGrupo.Text.Trim() + "'");
                    if (respuesta)
                    {
                        Label2.Text = "Registro Eliminado Exitosamente !!";
                        Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                    }
                    else
                    {
                        Label2.Text = "No se pudo eliminar el registro, VERIFIQUE !!";
                        Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                    }
                    break;

                case "AIR":
                    respuesta = EjecutaComando("DELETE FROM VALOR_AT WHERE NUMERO_CT='" + txtGrupo.Text.Trim() + "'");
                    if (respuesta)
                    {
                        Label2.Text = "Registro Eliminado Exitosamente !!";
                        Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                    }
                    else
                    {
                        Label2.Text = "No se pudo eliminar el registro, VERIFIQUE !!";
                        Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                    }
                    break;

                case "ADI":
                    respuesta = EjecutaComando("DELETE FROM TARIFA_ADICIONALES WHERE NUMERO_CT='" + txtGrupo.Text.Trim() + "'");
                    if (respuesta)
                    {
                        Label2.Text = "Registro Eliminado Exitosamente !!";
                        Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                    }
                    else
                    {
                        Label2.Text = "No se pudo eliminar el registro, VERIFIQUE !!";
                        Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                    }
                    break;
                case "TER":

                    break;
            }
        }

        protected void GridADI_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string KeyValor = "";
                string campos = "";
                int index = 0;
                string value = "";
                bool respuesta;

                DataRow[] Dr;

                if (Session["DtAdicionales"] != null)
                {
                    DtAdicionales = (DataTable)Session["DtAdicionales"];

                    switch (e.CommandName)
                    {

                        case "Eliminar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow itemD = GridADI.Rows[index];

                            KeyValor = GridADI.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            Dr = DtAdicionales.Select("CODIGO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {

                                Dr[0].Delete();         // Solo marca el registro como eliminado
                                DtAdicionales.AcceptChanges();
                                Session["DtAdicionales"] = DtAdicionales;
                                GridADI.DataSource = DtAdicionales;
                                GridADI.DataBind();

                                respuesta = EjecutaComando("DELETE FROM TARIFA_ADICIONALES WHERE CODIGO_CT='" + KeyValor + "'");
                                if (respuesta)
                                {
                                    Label2.Text = "Registro Eliminado Exitosamente !!";
                                    //lblExample.ForeColor = System.Drawing.Color.Red;
                                    //Label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#33cc33");
                                    Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                                }
                                else
                                {
                                    Label2.Text = "No se pudo eliminar el registro, VERIFIQUE !!";
                                    Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);

                                }


                            }

                            break;


                        case "Actualizar":

                            index = Convert.ToInt32(e.CommandArgument);
                            GridViewRow item = GridADI.Rows[index];

                            KeyValor = GridADI.DataKeys[index].Value.ToString().Trim();
                            campos = string.Empty;
                            value = string.Empty;

                            string F_VALIDA = "";


                            string NOMBRE = "", VALOR = "", CNTR40 = "", CNTR45 = "", CNTR40H = "", MONEDA = "", OBSERVA = "", COMENTARIO = "", cadena = "", DIASTRA = "";

                            Dr = DtAdicionales.Select("CODIGO_CT='" + KeyValor + "'");
                            if (Dr.Length > 0)
                            {
                                TextBox wnombre = (TextBox)item.FindControl("txtNOMBRE");
                                TextBox wValor = (TextBox)item.FindControl("txtVALOR");
                                TextBox wmoneda = (TextBox)item.FindControl("txtMONEDA");
                                TextBox wf_valida = (TextBox)item.FindControl("txtF_VALIDA");
                                TextBox wobserva = (TextBox)item.FindControl("txtOBSERVA");
                                TextBox wcomentario = (TextBox)item.FindControl("txtCOMENTARIO");
                                TextBox wdiastra = (TextBox)item.FindControl("txtDIASTRA");

                                NOMBRE = wnombre.Text.Trim();
                                VALOR = wValor.Text.Trim();
                                MONEDA = wmoneda.Text.Trim();
                                F_VALIDA = wf_valida.Text.Trim();
                                OBSERVA = wobserva.Text.Trim();
                                COMENTARIO = wcomentario.Text.Trim();

                                DateTime lafecha = Convert.ToDateTime(F_VALIDA);
                                F_VALIDA = lafecha.Year.ToString() + lafecha.Month.ToString().PadLeft(2, '0') + lafecha.Day.ToString().PadLeft(2, '0');

                                cadena = "NOMBRE='" + NOMBRE + "',VALOR=" + VALOR + ",MONEDA='" + MONEDA + "',F_VALIDA='" + F_VALIDA + "',OBSERVA='" + OBSERVA + "',COMENTARIO='" + COMENTARIO + "'";

                                respuesta = EjecutaComando("UPDATE TARIFA_ADICIONALES SET " + cadena + " WHERE CODIGO_CT='" + KeyValor + "'");

                                if (respuesta)
                                {
                                    Label2.Text = "Registro Actualizado Exitosamente !!";
                                    //lblExample.ForeColor = System.Drawing.Color.Red;
                                    //Label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#33cc33");
                                    Label2.ForeColor = System.Drawing.Color.FromName("#33cc33");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);
                                }
                                else
                                {
                                    Label2.Text = "No se pudo actualizar el registro, VERIFIQUE !!";
                                    Label2.ForeColor = System.Drawing.Color.FromName("#cc0000");
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Notificacion", "$('#Notificacion').modal({backdrop: 'static', keyboard: false});", true);

                                }
                            }

                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;

            }
        }
    }
}