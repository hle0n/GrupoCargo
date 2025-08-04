using System;
using Telerik.Web.UI;
using System.Transactions;
using Fam.DAL;
using System.Data;
using System.Collections.Generic;
using GrupoCargo.GeneralEntid;
using System.Linq;
using System.Web.Services;

namespace GrupoCargo.UserControl
{
    [Serializable()]
    public partial class CustomGeneralGrid : GeneralGrid
    {
       
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        protected override void BtnGuardar_Click(object sender, EventArgs e)
        {   
            GuardarDatosContabilidad();
        }       

        [WebMethod]
        protected void GuardarDatosContabilidad()
        {
            
            var generalDAO = GetgeneralDAO();
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    string[] llaves = (string[])Session["llaves_caus"];

                    GuardarInfoform();
                    generalDAO.Graba_conta_cxp(llaves[0], llaves[1]);
                    scope.Complete();
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    RadNotificationMensajesgrd.Animation = NotificationAnimation.Slide;
                    RadNotificationMensajesgrd.Title = "Validar datos";
                    RadNotificationMensajesgrd.ContentIcon = "warning";
                    RadNotificationMensajesgrd.Text = $"Error al guardar los datos: {ex.Message}";
                    RadNotificationMensajesgrd.Show();
                }


            }
        }

       

        //protected override void RadgvGeneralGrid_NeedDataSource(object sender, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        //{
        //    var genraldat = GetgeneralDAO();
        //    RadGrid rgv = new RadGrid();
        //    rgv = ((Telerik.Web.UI.RadGrid)(sender));
        //    string nongrid = rgv.ID.ToString();


        //    string tabla = rgv.ID.Substring(3).ToString().Trim();
        //    string idca = rgv.MasterTableView.Columns[0].HeaderText.ToString();

        //    string valgrid = "";
        //    string valgridNoSQL = "";
        //    if (Session["TabGrill"] != null)
        //    {
        //        valgrid = Session["TabGrill"].ToString();
        //    }

        //    if (Session["TabGrillNoSQL"] != null)
        //    {
        //        valgridNoSQL = "1";
        //    }
        //    //else
        //    //{

        //    if (e.RebindReason != GridRebindReason.NotSpecified)
        //    {

        //        //GridDataItem fila = rgv.Items[0];
        //        if (rgv.Items.Count == 0)
        //        {
        //            var prueba = Session["idCabeza"];
        //            if (limpiar == true || Session["ConsulWher"] == null || Session["ConsulWher"].ToString() == "" && dtItemplate.Rows.Count == 0 && valgridNoSQL == "")
        //            {
        //                rgv.DataSource = new string[] { };
        //                rgv.DataSource = genraldat.ConsultaSelected("select top(0)* from " + tabla, Empresa);
        //            }
        //            else if (dtItemplate.Rows.Count > 0)
        //            {
        //                rgv.DataSource = dtItemplate;
        //            }

        //            else
        //            {
        //                //if (Session["gridcar"] != null || NotRequested == true)
        //                //{
        //                rgv.MasterTableView.ClearEditItems();
        //                rgv.MasterTableView.EnableColumnsViewState = false;
        //                rgv.MasterTableView.ClearSelectedItems();
        //                rgv.MasterTableView.ClearChildEditItems();
        //                rgv.MasterTableView.ClearChildSelectedCells();
        //                rgv.MasterTableView.ClearSelectedItems();


        //                var listallaves = obtenerDtollave(contr);


        //                relagrid = Session["ConsulWher"].ToString().Trim();

        //                if (listallaves.Count > 0)
        //                {
        //                    string lisllaves = listallaves[0].Where.ToString();
        //                    if (lisllaves != relagrid)
        //                    {
        //                        relagrid = lisllaves;
        //                    }
        //                }



        //                if (valgrid == "" && valgridNoSQL == "")//|| !valgrid.Contains(tabla))
        //                {
        //                    var ConsulKey = Session["ConsulWher"].ToString().Replace(" AND ", ",").Split(',');
        //                    string filt = "";
        //                    if (ConsulKey.Length > 1)
        //                    {
        //                        filt = ConsulKey[0].ToString() + " AND " + ConsulKey[1].ToString();
        //                        if (tabla == "FILEFECH")
        //                        {
        //                            TablaFech = "FILEFECH";
        //                            if (Filtcod == "FILTFILE")
        //                                filt = ConsulKey[0].ToString() + " AND " + ConsulKey[1].ToString() + "ORDER BY DESCRIP ASC";
        //                            else if (Filtcod == "FILTKEY")
        //                                filt = ConsulKey[0].ToString() + " AND " + ConsulKey[1].ToString() + " ORDER BY DESCRIP ASC";
        //                        }
        //                    }
        //                    else
        //                    {
        //                        filt = ConsulKey[0].ToString();
        //                    }
        //                    Convert.ToString(ConsulKey);
        //                    rgv.DataSource = genraldat.ConsultaInfo(tabla, filt, Empresa);
        //                    //string filt = ConsulKey[0].ToString()+" AND " + ConsulKey[1].ToString();
        //                    //rgv.DataSource = genraldat.ConsultaInfo(tabla, filt, empresa);
        //                    //rgv.DataSource = genraldat.ConsultaInfo(tabla, relagrid, empresa); 
        //                }
        //                else
        //                {
        //                    if (valgrid != "")
        //                    {
        //                        var Arrtba = valgrid.Split(';');


        //                        foreach (string tab in Arrtba)
        //                        {
        //                            var tbl = tab.Split('/');
        //                            if (tabla == tbl[1].ToString())
        //                            {
        //                                rgv.DataSource = genraldat.ConsultaSelected(tbl[0].ToString(), Empresa);
        //                            }
        //                            //else
        //                            //{
        //                            //    rgv.DataSource = genraldat.ConsultaInfo(tabla, relagrid, empresa);
        //                            //}
        //                        }
        //                    }
        //                    else if (valgridNoSQL != "")
        //                    {
        //                        DataTable dt = new DataTable();
        //                        dt = (DataTable)Session["TabGrillNoSQL"];
        //                        if (dt.TableName.ToString() == rgv.ID.Substring(3))
        //                        {
        //                            rgv.DataSource = dt;// (DataTable)Session["TabGrillNoSQL"];
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        //rgv.DataSource = dtItemplate;
        //    }



        //    if (!string.IsNullOrEmpty(copygrilla) && cbocopiargrid.SelectedValue.ToString() != "0" && rgv.ID.ToString() == "rgv" + copygrilla && Session["TabGrillCopy"] != null)
        //    {
        //        var evencbo = Request.Form["__EVENTTARGET"];
        //        if (evencbo != "ctl00$MainContent$UcCustomGeneralGrid$cbocopiargrid")
        //        {
        //            rgv.DataSource = (DataTable)Session["TabGrillCopy"];
        //        }
        //    }

        //    if (dtTvalgrid.Rows.Count > 0)
        //    {
        //        rgv.DataSource = dtTvalgrid;
        //    }


        //    //}
        //    RadgvGeneralGrid = rgv;
        //    Separ = ",";
        //}

        //        protected override void RadgvGeneralGrid_PreRender(object sender, EventArgs e)
        //        {
        //            Contpagevie += 1;
        //            RadGrid rgrid = (RadGrid)sender;
        //            RadAjaxManager manager = new RadAjaxManager();
        //            manager = RadAjaxManager.GetCurrent(Page);
        //            manager.AjaxSettings.Clear();  //lo comentareo ya que al registrar un control con scripmanager en otro pagina este borra los controles registrados y sales error hay que verificar si coloca inconveniente con la grilla de detalle LCC

        //            RadGrid rg = (RadGrid)FindControl(rgrid.ID);
        //            Session[rgrid.ID] = rg;
        //            RadGrid RGEN = new RadGrid();
        //            RGEN = rgrid;


        //            if (rgrid.GetType().ToString().Equals("Telerik.Web.UI.RadGrid"))
        //            {
        //                foreach (var lstcamposbk in GeneralGrid.Globales.listaCboposbakAjaxSetting)
        //                {
        //                    if (lstcamposbk.Tipo == "D")
        //                    {
        //                        //TODOS LOS CONTROLES PARA QUE ENTREN DENTRO DE UNA VALIDACION SE DEBEN AGREGAR A  manager.AjaxSettings.AddAjaxSetting SI SE DESEA COLOCAR EL  RadAjaxLoadingPanel1 PARA QUE LOS CAMPOS NO HAGAN POSBACK Y SE BORREN
        //                        if (rgrid.Items.Count == 0)
        //                        {
        //                            var a = (rgrid.MasterTableView.GetBatchColumnEditor(lstcamposbk.NombreCampo) as GridTemplateColumnEditor).ContainerControl.Controls[0];                                                                                                                                       //RadComboBox txt = (RadComboBox)c;
        //                            RadComboBox rcv = (RadComboBox)a;
        //                            if (rcv != null)
        //                            {
        //                                if (lstcamposbk.ResqSelechag == ("(D)") || lstcamposbk.ResqSelechag == ("(X)"))
        //                                {
        //                                    manager.AjaxSettings.AddAjaxSetting(rgrid.MasterTableView, rcv);
        //                                }
        //                                else
        //                                {
        //                                    string PRUEBA = rcv.ID;
        //                                    manager.AjaxSettings.AddAjaxSetting(RadMultiPage1, rcv);
        //                                }
        //                            }
        //                        }
        //                        else if (rgrid.Items.Count > 0)
        //                        {
        //                            for (int i = 0; i <= rgrid.Items.Count - 1; i++)
        //                            {
        //                                var l = (rgrid.MasterTableView);// GetBatchEditorContainer(dc.ColumnName)).Controls[0];//as GridTemplateColumn).ColumnEditor.ContainerControl.Controls[0];
        //                                GridTableView tvw = (GridTableView)l;
        //                                GridDataItem ditem = (GridDataItem)tvw.Items[i];
        //                                var c = ditem[lstcamposbk.NombreCampo].Controls[0];
        //                                RadComboBox ctrlcbo = (RadComboBox)c;
        //                                manager.AjaxSettings.AddAjaxSetting(RGEN.MasterTableView, ctrlcbo);
        //                            }
        //                            //manager.AjaxSettings.AddAjaxSetting(ctrlcbo,rgrid.MasterTableView);
        //                        }
        //                    }
        //                    if (lstcamposbk.Tipo == "C")
        //                    {

        //                        if (rgrid.Items.Count == 0)
        //                        {
        //                            var a = (rgrid.MasterTableView.GetBatchColumnEditor(lstcamposbk.NombreCampo) as GridTemplateColumnEditor).ContainerControl.Controls[0];                                                                                                                                       //RadComboBox txt = (RadComboBox)c;
        //                                                                                                                                                                                                                                                                                                          //RadComboBox rcv = (RadComboBox)a;
        //                            RadTextBox ctrltxt = (RadTextBox)a;
        //                            if (ctrltxt != null)
        //                            {
        //                                if (lstcamposbk.ResqSelechag == ("(D)") || lstcamposbk.ResqSelechag == ("(X)"))
        //                                {
        //                                    manager.AjaxSettings.AddAjaxSetting(rgrid.MasterTableView, ctrltxt);
        //                                }
        //                                else
        //                                {
        //                                    string PRUEBA = ctrltxt.ID.ToString();
        //                                    manager.AjaxSettings.AddAjaxSetting(RadMultiPage1, ctrltxt);
        //                                }

        //                            }
        //                        }
        //                        else if (rgrid.Items.Count > 0)
        //                        {
        //                            for (int i = 0; i <= rgrid.Items.Count - 1; i++)
        //                            {
        //                                var l = (rgrid.MasterTableView);// GetBatchEditorContainer(dc.ColumnName)).Controls[0];//as GridTemplateColumn).ColumnEditor.ContainerControl.Controls[0];
        //                                GridTableView tvw = (GridTableView)l;
        //                                GridDataItem ditem = (GridDataItem)tvw.Items[i];
        //                                var c = ditem[lstcamposbk.NombreCampo].Controls[0];
        //                                RadTextBox ctrltxt = (RadTextBox)c;
        //                                manager.AjaxSettings.AddAjaxSetting(RGEN.MasterTableView, ctrltxt);
        //                            }
        //                        }
        //                    }
        //                    if (lstcamposbk.Tipo == "N")
        //                    {
        //                        if (rgrid.Items.Count == 0)
        //                        {
        //                            var a = (rgrid.MasterTableView.GetBatchColumnEditor(lstcamposbk.NombreCampo) as GridTemplateColumnEditor).ContainerControl.Controls[0];                                                                                                                                       //RadComboBox txt = (RadComboBox)c;
        //                                                                                                                                                                                                                                                                                                          //RadComboBox rcv = (RadComboBox)a;
        //                            RadNumericTextBox ctrlNtxt = (RadNumericTextBox)a;
        //                            if (ctrlNtxt != null)
        //                            {
        //                                if (lstcamposbk.ResqSelechag == ("(D)") || lstcamposbk.ResqSelechag == ("(X)"))
        //                                {
        //                                    manager.AjaxSettings.AddAjaxSetting(rgrid.MasterTableView, ctrlNtxt);
        //                                }
        //                                else
        //                                {
        //                                    string PRUEBA = ctrlNtxt.ID.ToString();
        //                                    manager.AjaxSettings.AddAjaxSetting(RadMultiPage1, ctrlNtxt);
        //                                }

        //                            }
        //                        }
        //                        else if (rgrid.Items.Count > 0)
        //                        {
        //                            for (int i = 0; i <= rgrid.Items.Count - 1; i++)
        //                            {
        //                                var l = (rgrid.MasterTableView);// GetBatchEditorContainer(dc.ColumnName)).Controls[0];//as GridTemplateColumn).ColumnEditor.ContainerControl.Controls[0];
        //                                GridTableView tvw = (GridTableView)l;
        //                                GridDataItem ditem = (GridDataItem)tvw.Items[i];
        //                                var c = ditem[lstcamposbk.NombreCampo].Controls[0];
        //                                RadNumericTextBox ctrlNtxt = (RadNumericTextBox)c;
        //                                manager.AjaxSettings.AddAjaxSetting(RGEN.MasterTableView, ctrlNtxt);
        //                            }
        //                        }
        //                    }
        //                }

        //                DataSet ds = new DataSet();
        //                ds = Globales.DScaposvalidados;
        //                int controw = 0;

        //                if (ds != null)
        //                {
        //                    foreach (DataTable dt in ds.Tables)
        //                    {
        //                        foreach (DataColumn dc in dt.Columns)
        //                        {
        //                            foreach (DataRow dr in dc.Table.Rows)
        //                            {

        //                                if (rgrid.Items.Count == 0)
        //                                {
        //                                    var V = (rgrid.MasterTableView.GetBatchColumnEditor(dc.ColumnName).ContainerControl.Controls[0]);

        //                                    if (V.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
        //                                    {
        //                                        RadTextBox rtb = (RadTextBox)V;
        //                                        if (rtb.Text.Trim() == "")
        //                                        {
        //                                            rtb.Text = dr[dc.ColumnName].ToString();
        //                                            rtb.DataBind();
        //                                        }
        //                                    }
        //                                    if (V.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
        //                                    {

        //                                        RadNumericTextBox rtbn = (RadNumericTextBox)V;
        //                                        if (rtbn.Text.Trim() == "")
        //                                        {
        //                                            rtbn.Text = dr[dc.ColumnName].ToString();
        //                                            rtbn.Value = double.Parse(dr[dc.ColumnName].ToString());
        //                                            rtbn.DataBind();
        //                                        }
        //                                    }

        //                                    else if (V.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
        //                                    {
        //                                        RadComboBox rcb = (RadComboBox)V;


        //                                        if (rcb.Text.Trim() == "")
        //                                        {
        //                                            var sepvalor = dr[dc.ColumnName].ToString().Split('-');
        //                                            RadComboBoxItem item = new RadComboBoxItem();
        //                                            if (sepvalor[0].ToString().Trim() != sepvalor[1].ToString().Trim())
        //                                            {
        //                                                item.Text = dr[dc.ColumnName].ToString();
        //                                            }
        //                                            else
        //                                            {
        //                                                item.Text = sepvalor[1].ToString();
        //                                            }

        //                                            item.Value = sepvalor[0].ToString();
        //                                            rcb.Items.Add(item);
        //                                            rcb.SelectedValue = sepvalor[0].ToString();
        //                                            // item.DataBind();
        //                                            //var PRUEBA = dr[dc.ColumnName];


        //                                            if (sepvalor[0].ToString().Trim() != sepvalor[1].ToString().Trim())
        //                                            {
        //                                                rcb.Text = dr[dc.ColumnName].ToString();
        //                                            }
        //                                            else
        //                                            {
        //                                                rcb.Text = sepvalor[1].ToString();
        //                                            }

        //                                            rcb.DataBind();
        //                                        }
        //                                    }
        //                                }
        //                                else if (rgrid.Items.Count > 0)
        //                                {
        //                                    var l = (RGEN);// GetBatchEditorContainer(dc.ColumnName)).Controls[0];//as GridTemplateColumn).ColumnEditor.ContainerControl.Controls[0];
        //                                                   //var V = (l.MasterTableView.GetBatchColumnEditor(dc.ColumnName).ContainerControl.Controls[0]);
        //                                                   //GridTableView tvw = (GridTableView)l;                      
        //                                    GridDataItem ditem = (GridDataItem)l.Items[controw];
        //                                    var c = ditem[dc.ColumnName].Controls[0];
        //                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadTextBox"))
        //                                    {
        //                                        RadTextBox ctrlcbo = (RadTextBox)c;
        //                                        ctrlcbo.Text = dr[dc.ColumnName].ToString().Trim();
        //                                    }
        //                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadComboBox"))
        //                                    {
        //                                        RadComboBox ctrlcbo = (RadComboBox)c;
        //                                        ctrlcbo.Text = dr[dc.ColumnName].ToString().Trim();
        //                                    }
        //                                    if (c.GetType().ToString().Equals("Telerik.Web.UI.RadNumericTextBox"))
        //                                    {
        //                                        RadNumericTextBox ctrlctxtn = (RadNumericTextBox)c;
        //                                        ctrlctxtn.Text = dr[dc.ColumnName].ToString().Trim();
        //                                        ctrlctxtn.Value = double.Parse(dr[dc.ColumnName].ToString().Trim());
        //                                    }

        //                                    //ctrlcbo.DataBind();
        //                                    //rgrid.DataBind();

        //                                }
        //                            }
        //                        }
        //                        controw += 1;
        //                    }
        //                    rgrid.DataSource = RGEN.DataSource;
        //                }

        //            }


        //            GridActual = rgrid.ID.ToString();

        //            if (GridActual != null)
        //            {
        //                RadGrid rge = (RadGrid)FindControl(GridActual);
        //                Session["GridActual"] = rge;
        //            }


        //            if (!string.IsNullOrEmpty(formula))
        //            {
        //                int index = 4;
        //                string myScript4 = "";
        //                string controvar = "";
        //                string controdemo = "";
        //                string controdefini = "";
        //                string resultfinal = "";
        //                string nuevoitem = "";

        //                rgrid.AllowCustomPaging = true;
        //                rgrid.VirtualItemCount = 1000;
        //                rgrid.DataSource = new List<object>();
        //                var arrcampos = campoformula.Split(',');


        //                foreach (GridItem item in rgrid.Items)
        //                {
        //                    foreach (FormulaDTO list in listFormula)
        //                    {
        //                        string imputcmb = "";
        //                        if (list.tipo == "D")
        //                        {
        //                            imputcmb = "_Input";
        //                        }

        //                        var arrcam = list.Campos.Split(',');
        //                        //se  añade controles a variables
        //                        foreach (string variable in arrcam)
        //                        {
        //                            //string variablid = "";
        //                            string varial = "";

        //                            if (variable.Substring(0, 1) == "?")
        //                            {
        //                                //aqui se valida para que cargue el id de los controles de la cabeza
        //                                controvar += "var " + variable.Replace("?", "") + index + " =$get('ctl00_MainContent_" + variable.Replace("?", "") + "');";
        //                                varial = variable.Replace("?", "");
        //                            }
        //                            else
        //                            {
        //                                controvar += "var " + variable + index + " =$get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_ctl" + index.ToString().PadLeft(2, '0') + "_" + variable + "');";
        //                                varial = variable;
        //                            }

        //                            //se definen los controles con nuevas variables
        //                            controdefini += "Rtx" + varial + index + " = " + varial + index + ";";
        //                            string result1 = "";
        //                            //var form = list.Formula.Split(';');

        //                            var form = list.Formula.Split('§');
        //                            foreach (string frml in form)
        //                            {
        //                                string nfrml = frml;
        //                                string elseQ = "";
        //                                if (frml.Substring(0, 2) == "if")
        //                                {
        //                                    var elseindex = frml.Split('¬');
        //                                    if (elseindex.Count() > 1)
        //                                    {
        //                                        string mensaje = @"else {
        //                                var div = document.getElementById('Divmensaje');
        //                                div.textContent = '" + elseindex[1] + @"';
        //                                var text = div.textContent;
        //                                div.style.visibility = 'visible';}";
        //                                        elseQ = mensaje;
        //                                        nfrml = elseindex[0].ToString();
        //                                    }
        //                                    int Iniindex = nfrml.IndexOf("i") + 1;
        //                                    int abrecor = nfrml.LastIndexOf("{");
        //                                    int cierrcor = nfrml.LastIndexOf("}");


        //                                    var frmlstr = nfrml.Split('{');
        //                                    string condic = frmlstr[0].ToString().Replace(".", index + ".");
        //                                    string value = frmlstr[1].Replace("}", "");

        //                                    string[] operadores = { "+", "*", "-", "/" };
        //                                    string[] Cmpvalores = value.Split(operadores, StringSplitOptions.RemoveEmptyEntries);



        //                                    foreach (string ValCamp in Cmpvalores)
        //                                    {

        //                                        if (ValCamp.Contains("_Input"))
        //                                        {
        //                                            int poisciprefi = 3;
        //                                            if (ValCamp.Substring(0, 1) == "N")
        //                                            {
        //                                                poisciprefi = 4;
        //                                            }

        //                                            if (ValCamp.Substring(poisciprefi, 1) == "?")
        //                                            {

        //                                                value = ValCamp.Substring(poisciprefi + 1).Replace("_Input.value", "");
        //                                                RadComboBox ctrld = (RadComboBox)contr.FindControl(value);
        //                                                value = "'" + ctrld.SelectedValue.ToString() + "'";
        //                                            }
        //                                            else
        //                                            {
        //                                                value = ValCamp.Substring(poisciprefi).Replace("_Input.value", "");
        //                                                var a = (rgrid.MasterTableView.GetBatchColumnEditor(value) as GridTemplateColumnEditor).ContainerControl.Controls[0];                                                                                                                                       //RadComboBox txt = (RadComboBox)c;
        //                                                RadComboBox rcv = (RadComboBox)a;
        //                                                value = "'" + rcv.SelectedValue.ToString() + "'";
        //                                            }

        //                                            if (value.Trim() == "''")
        //                                            {
        //                                                value = "'0'";
        //                                            }
        //                                            value = frmlstr[1].Replace("}", "").Replace(ValCamp, value);
        //                                        }
        //                                    }
        //                                    if (value.Substring(3, 1) == "?")
        //                                    {
        //                                        value = value.Substring(4).Replace("_Input.value", "");
        //                                        RadComboBox ctrld = (RadComboBox)contr.FindControl(value);

        //                                        value = "'" + ctrld.SelectedValue.ToString() + "'";
        //                                    }

        //                                    result1 += condic + "{" + "document.getElementById('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_ctl" + index.ToString().PadLeft(2, '0') + "_" + list.Resultado + imputcmb + "').value = " + value.Replace(".value", index + ".value").Replace("?", "") + ";}" + elseQ + ";";
        //                                }
        //                                else
        //                                {
        //                                    result1 += "document.getElementById('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_ctl" + index.ToString().PadLeft(2, '0') + "_" + list.Resultado + imputcmb + "').value = " + frml.Replace(".value", index + ".value").Replace("?", "") + "; ";
        //                                }
        //                            }
        //                            controdemo += @"if (document.getElementById('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_ctl" + index.ToString().PadLeft(2, '0') + "_" + list.Resultado + imputcmb + @"') != null)
        //                            {" + result1 + "};";

        //                        }
        //                    }
        //                    index += 1;
        //                }

        //                string resultcondi = "";
        //                string result = "";
        //                string varibresult = "";

        //                //************----INICIO ---- EN ESTE ESPACIO SE VALIDAN SOLO LAS FORMULAS QUE VIENEN DESDE TAB VALIDA///***********
        //                foreach (FormulaDTO list in listFormula)
        //                {
        //                    string variabledef = "";
        //                    string varasig = "";


        //                    string condipanel = "ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + "panel";
        //                    nuevoitem = "var cell; var id=sender._clientID;  var conpanel =sender.get_element().parentNode.parentNode;  if('ctl00_MainContent_UcCustomGeneralGrid_'+id+'Panel'== conpanel.id){cell = sender.get_element().parentNode.parentNode.parentNode.parentNode.parentNode;}else{cell = sender.get_element().parentNode.parentNode.parentNode.parentNode;}  " + @"
        //                    var index = '-1'; 

        //                    if (index = '-1')
        //                    {
        //                        cont = ''
        //                    };";
        //                    var arrcam = list.Campos.Split(',');
        //                    string imputcmb = "";
        //                    if (list.tipo == "D")
        //                    {
        //                        imputcmb = "_Input";
        //                    }
        //                    foreach (string variable in arrcam)
        //                    {
        //                        //string variablid = "";
        //                        string varial = "";

        //                        if (variable.Substring(0, 1) == "?")
        //                        {
        //                            varial = "'ctl00_MainContent_" + variable.Replace("?", "") + "'";
        //                        }
        //                        else
        //                        {
        //                            varial = "'ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + variable.Replace("?", "") + "_" + variable.Replace(" ? ", "") + "'";
        //                        }


        //                        variabledef += " if ($get(" + varial + "+ cont) != null)" + @"{
        //                     $get(" + varial + ").id = " + varial + @" + index;
        //                        };";
        //                    }


        //                    varibresult += " if ($get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado.Replace("_Input", "") + "_" + list.Resultado + imputcmb + "' + cont) != null)" + @"{
        //                     $get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado.Replace("_Input", "") + "_" + list.Resultado + imputcmb + "').id = 'ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + imputcmb + @"' + index;
        //                        };";


        //                    foreach (string variable in arrcam)
        //                    {
        //                        string varial = "";

        //                        if (variable.Substring(0, 1) == "?")
        //                        {
        //                            varial = "'ctl00_MainContent_" + variable.Replace("?", "") + "'";
        //                        }
        //                        else
        //                        {
        //                            varial = "'ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + variable.Replace("?", "").Replace("_Input", "") + "_" + variable.Replace(" ? ", "") + "'";
        //                        }


        //                        varasig += " var " + variable.Replace("?", "") + " = $get(" + varial + " + index);" + @"
        //                        if (" + variable.Replace("?", "") + " == null)" + @"
        //                        {
        //                            var " + variable.Replace("?", "") + @" = $get(" + varial + ");" + @"
        //                        };
        //                        Rtx" + variable.Replace("?", "") + @" = " + variable.Replace("?", "") + ";";
        //                    }


        //                    var form = list.Formula.Split('§');
        //                    foreach (string frml in form)
        //                    {
        //                        string nfrml = frml;
        //                        string elseQ = "";
        //                        if (frml.Substring(0, 2) == "if")
        //                        {
        //                            var elseindex = frml.Split('¬');
        //                            if (elseindex.Count() > 1)
        //                            {
        //                                string mensaje = @"else {
        //                                            var div = document.getElementById('Divmensaje');
        //                                            div.textContent = '" + elseindex[1] + @"';
        //                                            var text = div.textContent;
        //                                            div.style.visibility = 'visible';}";
        //                                elseQ = mensaje;
        //                                nfrml = elseindex[0].ToString();
        //                            }

        //                            int Iniindex = nfrml.IndexOf("i") + 1;
        //                            int abrecor = nfrml.LastIndexOf("{");
        //                            int cierrcor = nfrml.LastIndexOf("}");
        //                            var frmlstr = nfrml.Split('{');

        //                            string condic = frmlstr[0].ToString() + "{";


        //                            string value = "";
        //                            if (frmlstr.Count() > 1)
        //                            {
        //                                if (frmlstr[1].Contains("}"))
        //                                {
        //                                    value = frmlstr[1].Replace("}", "");
        //                                }
        //                                else
        //                                {
        //                                    value = frmlstr[1].ToString();
        //                                }
        //                            }


        //                            string[] operadores = { "+", "*", "-", "/" };
        //                            string[] Cmpvalores = value.Split(operadores, StringSplitOptions.RemoveEmptyEntries);

        //                            if (value.Contains("_Input"))//Substring(3, 1) == "?" ||value.Substring(3, 1) == "¿")
        //                            {

        //                                //foreach (string ValCamp in Cmpvalores)
        //                                //{

        //                                //    if (ValCamp.Contains("_Input"))
        //                                //    {
        //                                //        value = ValCamp.Substring(2 + 1).Replace("_Input.value", "");
        //                                //        var a = (rgrid.MasterTableView.GetBatchColumnEditor(value) as GridTemplateColumnEditor).ContainerControl.Controls[0];
        //                                //        RadComboBox rcv = (RadComboBox)a;
        //                                //        value = "'" + rcv.SelectedValue.ToString() + "'";

        //                                //        if (value.Trim() == "''")
        //                                //        {
        //                                //            value = "0";
        //                                //        }
        //                                //        value = frmlstr[1].Replace("}", "").Replace(ValCamp, value);
        //                                //    }
        //                                //}

        //                                foreach (string ValCamp in Cmpvalores)
        //                                {

        //                                    if (ValCamp.Contains("_Input"))
        //                                    {
        //                                        int poisciprefi = 3;
        //                                        if (ValCamp.Substring(0, 1) == "N")
        //                                        {
        //                                            poisciprefi = 4;
        //                                        }

        //                                        if (ValCamp.Substring(poisciprefi, 1) == "?")
        //                                        {

        //                                            value = ValCamp.Substring(poisciprefi + 1).Replace("_Input.value", "");
        //                                            RadComboBox ctrld = (RadComboBox)contr.FindControl(value);
        //                                            value = "'" + ctrld.SelectedValue.ToString() + "'";
        //                                        }
        //                                        else
        //                                        {
        //                                            value = ValCamp.Substring(poisciprefi).Replace("_Input.value", "");
        //                                            var a = (rgrid.MasterTableView.GetBatchColumnEditor(value) as GridTemplateColumnEditor).ContainerControl.Controls[0];                                                                                                                                       //RadComboBox txt = (RadComboBox)c;
        //                                            RadComboBox rcv = (RadComboBox)a;
        //                                            value = "'" + rcv.SelectedValue.ToString() + "'";
        //                                        }

        //                                        if (value.Trim() == "''")
        //                                        {
        //                                            value = "'0'";
        //                                        }
        //                                        value = frmlstr[1].Replace("}", "").Replace(ValCamp, value);
        //                                    }
        //                                }



        //                                if (list.validacampo != null)
        //                                {
        //                                    var SepTabla = list.validacampo.Split(';');
        //                                    foreach (string i in SepTabla)
        //                                    {
        //                                        string divid = ":";
        //                                        string cmp = "";
        //                                        string sep = ",";
        //                                        string listacampo = "";
        //                                        string alias = "";
        //                                        int iniindex = i.IndexOf(divid);
        //                                        int finindex = i.LastIndexOf(divid);
        //                                        int iniciar = finindex - iniindex;
        //                                        int length = i.Length - finindex;
        //                                        string tbl = i.Substring(iniciar, iniindex);
        //                                        cmp = i.Substring(iniindex + 1, length - 1);
        //                                        listacampo += sep + tbl;
        //                                        var campovis = cmp.Split(',');
        //                                        var campoalias = campovis[1].ToString();

        //                                        alias = campoalias;

        //                                        if (value.ToString().Trim() != "")
        //                                        {
        //                                            string consulta = "select " + campoalias.ToString() + " from " + tbl.Substring(3) + " where " + campovis[0].ToString() + "=" + value;

        //                                            var genraldat = GetgeneralDAO();
        //                                            DataSet ds = genraldat.ConsultaSelected(consulta, Empresa);
        //                                            DataTable dtselec = ds.Tables[0];

        //                                            DataTable dt = dtselec;
        //                                            if (dt.Rows.Count == 1)
        //                                            {
        //                                                //for (int j = 0; j <= dt.Rows.Count - 1; j++)
        //                                                //{
        //                                                DataColumn colum = dt.Columns[0];
        //                                                DataRow row = dt.Rows[0];
        //                                                value = row[0].ToString();
        //                                                string ncolumna = colum.ColumnName.ToString();
        //                                                //}
        //                                            }
        //                                            else
        //                                            {
        //                                                value = "''";
        //                                            }
        //                                        }
        //                                    }
        //                                }
        //                            }

        //                            result += " var resul" + list.Resultado + " = document.getElementById('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + imputcmb + "'+index);" + @"
        //                            if (resul" + list.Resultado + @" == null)
        //                            {
        //                                var resul" + list.Resultado + " = document.getElementById('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + imputcmb + "'+index);" + @"
        //                            }";

        //                            if (value == "")
        //                            {
        //                                resultcondi += condic + ";}" + elseQ;
        //                            }
        //                            else
        //                            {


        //                                if (list.tipo_valid != null)
        //                                {
        //                                    value = list.tipo_valid + "(" + value + ")";
        //                                }

        //                                resultcondi += condic + "resul" + list.Resultado + ".value = " + value.Replace("?", "") + ";}" + elseQ + ";";
        //                            }

        //                        }
        //                        else
        //                        {

        //                            var frmlstr = nfrml;
        //                            string value = frmlstr;

        //                            result += " var resul" + list.Resultado + "  = document.getElementById('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + imputcmb + "'+index);" + @"
        //                            if (resul" + list.Resultado + @" == null)
        //                            {
        //                                var resul" + list.Resultado + " = document.getElementById('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + list.Resultado + "_" + list.Resultado + imputcmb + "'+index);" + @"
        //                            }";

        //                            string resulgen = "";


        //                            if (value.Contains("_Input") && !value.Contains(";"))
        //                            {
        //                                resulgen =
        //                               "resul" + list.Resultado + ".parentNode.parentNode.parentNode.parentNode.parentNode.control._value = " + value.Replace("?", "").Replace(".value", ".parentNode.parentNode.parentNode.parentNode.parentNode.control._value") + ";" + @"
        //                                resul" + list.Resultado + ".parentNode.parentNode.parentNode.parentNode.parentNode.control._text = " + value.Replace("?", "").Replace(".value", ".parentNode.parentNode.parentNode.parentNode.parentNode.control._text") + @";  
        //                                resul" + list.Resultado + ".parentNode.parentNode.parentNode.parentNode.parentNode.control._clientState = " + value.Replace("?", "").Replace(".value", @".parentNode.parentNode.parentNode.parentNode.parentNode.control._clientState") + @";
        //                                var combo =resul" + list.Resultado + @".parentNode.parentNode.parentNode.parentNode.parentNode.control; 
        //                                combo.requestItems(" + value.Replace("?", "").Replace(".value", ".parentNode.parentNode.parentNode.parentNode.parentNode.control._text") + @", true);";
        //                            }

        //                            resultcondi += resulgen + " resul" + list.Resultado + ".value = " + value.Replace("?", "") + ";";
        //                        }
        //                    }
        //                    resultfinal = nuevoitem + variabledef + varibresult + varasig + result + resultcondi;
        //                }
        //                ///************----FIN ----   AQUI FINALIZA VALIDACION DE FORMULAS QUE VIENEN DESDE TAB VALIDA///***********



        //                //-------------------------------------------------------------------------------------------------------------------


        //                ///*********INICIO ---EN ESTE ESPACIO INICIA EL PROCESO PARA TOTALIZAR LA GRILLA///************************

        //                // Aqui se valida si la grilla se totaliza///***********************************//////// 
        //                string mytotal = "";
        //                if (!string.IsNullOrEmpty(totalizar))
        //                {

        //                    var condiciones = totalizar.Trim().Split(':');



        //                    foreach (string cond in condiciones)
        //                    {
        //                        string[] separcond = new string[2];// = totliz[2].ToString().Split('=');
        //                        var totliz = cond.Trim().Split(';');
        //                        string condiontot = "";
        //                        string condiosele = "";
        //                        string condivarial = "";
        //                        string condivarialEDIT = "";
        //                        if (totliz.Count() > 2)
        //                        {
        //                            //string toli = totliz[2].ToString().Replace("=", ",");

        //                            string operador = " == ";
        //                            //SE DEBE IDENTIFICAR LAS OPERACIONES MATEMATICAS PARA SEPARAR LOS CAMPOS

        //                            //string[] separcondw= new string[2];


        //                            if (totliz[2].ToString().Contains("!="))
        //                            {
        //                                operador = " != ";
        //                                separcond = totliz[2].ToString().Split('=');
        //                            }
        //                            else if (totliz[2].ToString().Contains("="))
        //                            {
        //                                operador = " == ";
        //                                separcond = totliz[2].ToString().Split('=');
        //                            }
        //                            else if (totliz[2].ToString().Contains(">"))
        //                            {
        //                                operador = " > ";
        //                                separcond = totliz[2].ToString().Split('>');
        //                            }
        //                            else if (totliz[2].ToString().Contains("<"))
        //                            {
        //                                operador = " < ";
        //                                separcond = totliz[2].ToString().Split('<');
        //                            }


        //                            //SE AGREGA PROCEDIMIENTO PARA SUMAR CUANDO ES EDICION

        //                            //foreach (GridItem item in rgrid.Items)
        //                            //{
        //                            //    foreach (FormulaDTO list in listformul)
        //                            //    {

        //                            if (rgrid.Items.Count > 0)
        //                            {
        //                                condivarialEDIT = @" 
        //for (var ei = 0; ei < " + rgrid.Items.Count + @"; ei++)
        //{
        //var indexgri= ei+4;
        //var lon = indexgri.toString();
        //var ncara=lon.length;
        //var ini='0';
        //if (ncara>1)
        //{
        //var ini='';
        //}
        //                                    var " + separcond[0].Replace("!", "").ToString() + " = $get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_ctl'+ini + indexgri +'_" + separcond[0].Replace("!", "").ToString() + @"');

        //                         var consul =" + separcond[0].Replace("!", "").ToString() + ".value" + @"

        //                        if (consul " + operador + " '" + separcond[1].ToString() + @"')
        //                        {
        //                            var value = $get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_ctl'+ini + indexgri +'_" + totliz[0].ToString() + @"').value;
        //                            value = value.replace("","", """");
        //                            if (isNaN(value))
        //                            {
        //                                value = 0;
        //                            }
        //                            var valorfin= value.toString().replace(',','');
        //                            suma = parseInt(suma) + parseInt(valorfin);
        //                        };
        //};";

        //                            }

        //                            //FIN PROCEDIMIENTO PARA SUMAR CUANDO ES EDICION



        //                            //var separcond = totliz[2].ToString().Split('=');

        //                            condivarial = "var " + separcond[0].Replace("!", "").ToString() + " = $get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_" + separcond[0].Replace("!", "").ToString() + "_" + separcond[0].Replace("!", "").ToString() + @"' + index);
        //                            txt" + separcond[0].Replace("!", "").ToString() + " = " + separcond[0].Replace("!", "").ToString() + @";";
        //                            condiontot = @"
        //                            var consul = dataItems[i].get_cell(""" + separcond[0].Replace("!", "").ToString() + @""").innerText.replace(""\n"", """");

        //                        if (consul " + operador + " '" + separcond[1].ToString() + @"')
        //                        {
        //                            var value = dataItems[i].get_cell(""" + totliz[0].ToString() + @""").innerText.replace(""\n"", """");
        //                            value = value.replace("","", """");
        //                            if (isNaN(value))
        //                            {
        //                                value = 0;
        //                            }
        //                            var valorfin= value.toString().replace(',','');
        //                            suma = parseInt(suma) + parseInt(valorfin);
        //                        };
        //                    ";

        //                            condiosele = @"if (txt" + totliz[0].ToString() + @".value != """")
        //                             {
        //                                if (" + separcond[0].Replace("!", "").ToString() + @".value " + operador + " '" + separcond[1].ToString() + @"')
        //                                {
        //                                     var valorfinsel= txt" + totliz[0].ToString() + @".value.replace(',','').toString().replace(',','');
        //                                    suma = parseInt(suma) + parseInt(valorfinsel)
        //                                 }
        //                              }";
        //                        }
        //                        else
        //                        {
        //                            condiontot = @"var value =dataItems[i].get_cell(""" + totliz[0].ToString() + @""").innerText.replace(""\n"", """");
        //                            value = value.replace("","", """");
        //                            if (isNaN(value))
        //                            {
        //                                value = 0;
        //                            }
        //                            var valorfin= value.toString().replace(',','');
        //                            suma = parseInt(suma) + parseInt(valorfin);";
        //                        }
        //                        mytotal += @" 
        //                var suma = 0;
        //                        if ($get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + totliz[0].ToString() + "_" + totliz[0].ToString() + @"' + cont) != null) {
        //                            $get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + totliz[0].ToString() + "_" + totliz[0].ToString() + "').id = 'ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + totliz[0].ToString() + "_" + totliz[0].ToString() + @"' + index;
        //                        };

        //                        if ($get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + separcond[0].Replace("!", "").ToString() + "_" + separcond[0].Replace("!", "").ToString() + @"' + cont) != null) {
        //                            $get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + separcond[0].Replace("!", "").ToString() + "_" + separcond[0].Replace("!", "").ToString() + "').id = 'ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + "_ctl00_" + separcond[0].Replace("!", "").ToString() + "_" + separcond[0].Replace("!", "").ToString() + @"' + index;
        //                        }





        //                var dataItems = $find('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + @"').get_masterTableView().get_dataItems();
        //                var " + totliz[0].ToString() + " = $get('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + @"_ctl00_" + totliz[0].ToString() + "_" + totliz[0].ToString() + @"' + index);
        //                txt" + totliz[0].ToString() + " = " + totliz[0].ToString() + @";
        //                " + condivarial + condivarialEDIT + @"
        //                for (var i = 0; i < dataItems.length; i++)
        //                {" +
        //                   condiontot + @"
        //                }           
        //               " + condiosele + @"
        //                document.getElementById('ctl00_MainContent_" + totliz[1].ToString() + "').value = parseInt(suma); ";
        //                    }
        //                }

        //                ///*********FIN ---AQUI FINALIZAR LA VALIDACION PARA TOTALIZAR  LA GRILLA///*****************************************





        //                myScript4 = @"<script type='text/javascript'>

        //        function pageLoad() {

        //            " + controvar + controdefini + @"
        //        };

        //        (function () {
        //            var demo = window.demo = {};
        //            demo.valueChanged = function (sender, args) {" +
        //                                    @"var div = document.getElementById('Divmensaje');
        //                div.style.visibility = 'hidden';" +
        //                                    controdemo + nuevoitem + resultfinal + mytotal + @"

        //            };" + @" demo.selectedIndexChanged = function(sender, args) {
        //                    " +
        //                                    @"var div = document.getElementById('Divmensaje');
        //                div.style.visibility = 'hidden';" +
        //                                     controdemo + nuevoitem + resultfinal + mytotal + @"
        //        }

        //     })();
        //    </script>";
        //                Page.ClientScript.RegisterStartupScript(this.GetType(), "pageLoad", myScript4.Replace("?", ""));
        //            }


        //            string scrptbatch = "";

        //            varjsbath += "G" + rgrid.ID.ToString() + "= $find('ctl00_MainContent_UcCustomGeneralGrid_" + rgrid.ID.ToString() + @"');";
        //            grillajsbath += separgridjs + "G" + rgrid.ID.ToString() + ".get_masterTableView()";
        //            separgridjs = ",";
        //            int prueba = RadMultiPage1.Controls.Count;
        //            varvalnew += "val" + rgrid.ID.ToString() + " = G" + rgrid.ID.ToString() + ".MasterTableView._dataItemsCreated; ";
        //            vcondivalnew += signoII + "val" + rgrid.ID.ToString() + " == true";
        //            signoII = " || ";

        //            if (RadMultiPage1.Controls.Count == Contpagevie)
        //            {

        //                scrptbatch = @"<script type='text/javascript'>
        //            function onSaveButtonClick() {" + varjsbath + @"               
        //                 " + varvalnew + @"
        //                        var valinew;
        //                        if (" + vcondivalnew + @") {
        //                            valinew = false;
        //                            G" + rgrid.ID.ToString() + ".get_batchEditingManager().saveTableChanges([" + grillajsbath + @"]);
        //                        }
        //                        else {
        //                            valinew = true;
        //                        }
        //                        return valinew;
        //            };
        //             </script>";
        //                Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "onSaveButtonClick", scrptbatch);

        //            }
        //        }

    }
}















