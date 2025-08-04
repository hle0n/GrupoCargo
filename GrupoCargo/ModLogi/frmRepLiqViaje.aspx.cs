using Fam.Entidades;
using Fam.Negocio;
using Fam.Transversales;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using Telerik.Web.UI;
using System.Data;
using ClosedXML.Excel;
using System.Web;
using System.IO.Compression;
using System.Web.UI;

namespace GrupoCargo.ModLogi
{
    public partial class frmRepLiqViaje : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblLeyenda.Text = "LOGISTICA / PROCESOS / GENERACION Y ENVIO DE ARCHIVOS";
        }

        #region Combos

        /// <summary>
        /// Carga el combobox de los tipos de transmision
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void CbxProceso_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            CbxTipo.DataSource = obtenerTipoDeTransmision(CbxProceso.SelectedValue);
            CbxTipo.DataTextField = "NOMBRE";
            CbxTipo.DataValueField = "ID";
            CbxTipo.DataBind();
            CbxTipo.Text = "";
        }

        /// <summary>
        /// Carga el combobox de las líneas.
        /// </summary>
        protected void CbxLinea_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            //LogisticaNegocio logisticanegocio = new LogisticaNegocio();
            //CbxLinea.DataSource = logisticanegocio.TraerLinMar(e.Text);
            //CbxLinea.DataValueField = "LNA";
            //CbxLinea.DataTextField = "NOL";
            //CbxLinea.DataBind();
            DocuNegocio docuNegocio = new DocuNegocio();
            IList<LinMarDTO> lineas = docuNegocio.ListarLineaMaritima();
            IList<LinMarDTO> lineas2 = new List<LinMarDTO>();
            foreach (LinMarDTO lna in lineas)
            {
                lna.NOL = lna.LNA.Trim() + " - " + lna.NOL.Trim();
                lineas2.Add(lna);
            }
            CbxLinea.DataSource = lineas2.OrderBy(x => x.NOL);
            CbxLinea.DataValueField = "LNA";
            CbxLinea.DataTextField = "NOL";
            CbxLinea.DataBind();

        }

        /// <summary>
        /// Carga el combobox de la recalada.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void CbxVRecalada_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            if (CbxProceso.SelectedValue == "DIMAR" || CbxProceso.SelectedValue == "DIMARDIAN")
            {
                DocuNegocio documentacionNegocio = new DocuNegocio();
                CbxVRecalada.DataSource = documentacionNegocio.ListarRecaladaLineaTipo(CbxLinea.SelectedValue, CbxMovimiento.SelectedValue, e.Text);
                CbxVRecalada.DataTextField = "RCL";
                CbxVRecalada.DataValueField = "RCL";
                CbxVRecalada.DataBind();
                return;
            }

            if (CbxProceso.SelectedValue == "DIAN")
            {
                DocuNegocio documentacionNegocio = new DocuNegocio();
                CbxVRecalada.DataSource = documentacionNegocio.ListarRecaladaLineaTipo(CbxLinea.SelectedValue, CbxMovimiento.SelectedValue, e.Text);
                CbxVRecalada.DataTextField = "RCL";
                CbxVRecalada.DataValueField = "RCL";
                CbxVRecalada.DataBind();
            }
            else
            {
                LogisticaNegocio logisticanegocio = new LogisticaNegocio();
                CbxVRecalada.DataSource = logisticanegocio.RecaladaEdi(CbxLinea.SelectedValue, CbxMovimiento.SelectedValue, (CbxProceso.SelectedValue == "BUNC" ? "BUN" : CbxProceso.SelectedValue), e.Text);
                CbxVRecalada.DataTextField = "RCL";
                CbxVRecalada.DataValueField = "RCL";
                CbxVRecalada.DataBind();
            }

        }

        #endregion Combos

        #region Eventos

        /// <summary>
        /// Escribe y genera el archivo Edi para Buenaventura.
        /// </summary>
        /// <returns></returns>
        private bool GenerarSptBun()
        {
            try
            {
                ARCHIVOS_EDI_SPT Edi = new ARCHIVOS_EDI_SPT();
                System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
                customCulture.NumberFormat.NumberDecimalSeparator = ".";
                LogisticaNegocio logisticanegocio = new LogisticaNegocio();
                int numitem = 0;
                string consecutivo = logisticanegocio.ConsecutivoEDI(CbxProceso.SelectedValue);
                string consecutivonew = (Convert.ToInt32(consecutivo) + 1).ToString();
                string nombre;
                IList<RecaladaEdiBunDTO> DatosEdi = logisticanegocio.DatosEdiBun(CbxVRecalada.SelectedValue);
                if (DatosEdi.Count == 0)
                    RadNotificationMensajes.Show("No se encontro informacion para la recalada " + CbxVRecalada.SelectedValue.Trim());
                if (!TxtNombre.Text.Equals(string.Empty))
                    nombre = TxtNombre.Text + ".txt";
                else
                    nombre = "SptBun.txt";
                string rutaSalida = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaSalidaDIAN"]);
                Directory.CreateDirectory(rutaSalida);
                FileStream stream = new FileStream((rutaSalida + nombre), FileMode.OpenOrCreate, FileAccess.Write);
                StreamWriter writer = new StreamWriter(stream);
                writer.WriteLine("UNB+UNOA:2+" + CbxLinea.SelectedValue + (DatosEdi[0].PRT_RCL.Trim() == "16B" ? "+COBUNDSPB+" : "+SPBUN+") + DateTime.Now.Year.ToString().Substring(2, 2) + DateTime.Now.Month.ToString("00")
                + DateTime.Now.Day.ToString("00") + ":" + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00") + "+" + consecutivonew + "'");
                DateTime Hora = DateTime.Now;
                numitem++;
                writer.WriteLine("UNH+" + consecutivonew + "+COPRAR:D:95B:UN:ITG12'");
                numitem++;
                writer.WriteLine("BGM+" + (CbxMovimiento.SelectedValue == "E" ? "45" : "43") + "+" + consecutivonew + "+9'");
                numitem++;
                writer.WriteLine("RFF+XXX:1'");
                numitem++;
                string call_num_buque = logisticanegocio.NumBuqueEdi(DatosEdi[0].NAV.Trim());
                string nombrepuerto = string.Empty;
                if (call_num_buque != string.Empty)
                {
                    writer.WriteLine("TDT+20+" + DatosEdi[0].VJE.Trim().Substring(3, DatosEdi[0].VJE.Trim().Length - 3) + "+1++" + CbxLinea.SelectedValue + ":172:20+++" + call_num_buque + ":103::"
                    + DatosEdi[0].DESNAV.Trim() + "'");
                    numitem++;
                }
                else
                {
                    RadNotificationMensajes.Show("No existe equivalencia en buque :" + DatosEdi[0].NAV.Trim());
                    return false;
                }
                if (CbxMovimiento.SelectedValue == "E")
                {
                    nombrepuerto = logisticanegocio.PuertoEdi(DatosEdi[0].PRT.Trim());
                    if (nombrepuerto != string.Empty)
                    {
                        writer.WriteLine("LOC+9+" + nombrepuerto + ":139:6'");
                        numitem++;
                    }
                    else
                    {
                        RadNotificationMensajes.Show("No existe equivalencia en puerto :" + DatosEdi[0].PRT.Trim());
                        writer.Dispose();
                        return false;
                    }
                }
                else
                {
                    nombrepuerto = logisticanegocio.PuertoEdi(DatosEdi[0].DISCH.Trim());
                    if (nombrepuerto != string.Empty)
                    {
                        writer.WriteLine("LOC+11+" + nombrepuerto + ":139:6'");
                        numitem++;
                    }
                    else
                    {
                        RadNotificationMensajes.Show("No existe equivalencia en puerto :" + DatosEdi[0].DISCH.Trim());
                        writer.Dispose();
                        return false;
                    }
                }
                writer.WriteLine("DTM+132:" + DatosEdi[0].FCR.Year.ToString("00") + DatosEdi[0].FCR.Month.ToString("00") + DatosEdi[0].FCR.Day.ToString("00") + DatosEdi[0].FCR.Hour.ToString("00") + DatosEdi[0].FCR.Minute.ToString("00") + ":203'");
                numitem++;
                writer.WriteLine("DTM+133:" + DatosEdi[0].FCZ.Year.ToString("00") + DatosEdi[0].FCZ.Month.ToString("00") + DatosEdi[0].FCZ.Day.ToString("00") + DatosEdi[0].FCZ.Hour.ToString("00") + DatosEdi[0].FCZ.Minute.ToString("00") + ":203'");
                numitem++;
                writer.WriteLine("NAD+CA+" + CbxLinea.SelectedValue + ":172:20'");
                numitem++;
                int i = 0;
                bool flag = false;
                foreach (var item in DatosEdi)
                {
                    decimal pesocntr = 0;
                    for (int p = 0; p <= DatosEdi.Count - 1; p++)
                    {
                        if (item.IDEN == DatosEdi[p].IDEN)
                        {
                            pesocntr = pesocntr + DatosEdi[p].GRW;
                            new NumberFormatInfo() { NumberDecimalSeparator = "." };
                        }
                    }
                    if (i != 0)
                    {
                        if (item.IDEN == DatosEdi[i - 1].IDEN)
                            flag = true;
                        else
                            flag = false;
                    }
                    if (flag == false)
                    {
                        TContenedorDTO Tcontenedor = new TContenedorDTO();
                        Tcontenedor = logisticanegocio.ListarTContenedor(DatosEdi[i].IDEN.Trim());
                        pesocntr = (DatosEdi[i].TRL.Trim() == "E") ? pesocntr + Tcontenedor.TARA : pesocntr;
                        if (DatosEdi[i].TRANS)
                        {
                            writer.WriteLine("EQD+CN+" + DatosEdi[i].IDEN.Trim() + "+" + Tcontenedor.CODE_ISO.Trim() + ":102:5++6+" + (DatosEdi[i].ESTC.Trim() != "MTY/MTY" ? "5'" : "4'"));
                            numitem++;
                        }
                        else
                        {
                            writer.WriteLine("EQD+CN+" + DatosEdi[i].IDEN.Trim() + "+" + Tcontenedor.CODE_ISO.Trim() + ":102:5+++" + (DatosEdi[i].ESTC.Trim() != "MTY/MTY" ? "5'" : "4'"));
                            numitem++;
                        }

                        writer.WriteLine("RFF+BM:" + (DatosEdi[i].PRT_RCL.Trim() == "16B" ? "APLU" : "") + DatosEdi[i].BL_ORIG.Trim() + "'");
                        numitem++;
                        if (DatosEdi[i].ESTC.Trim() != "MTY/MTY")
                        {
                            writer.WriteLine("RFF+BN:" + (DatosEdi[i].PRT_RCL.Trim() == "16B" ? "APLU" : "") + DatosEdi[i].BOOKING.Trim() + "'");
                            numitem++;
                        }
                        else
                        {
                            writer.WriteLine("RFF+BN:" + (DatosEdi[i].PRT_RCL.Trim() == "16B" ? "APLU" : "") + DatosEdi[i].BL_ORIG.Trim() + "'");
                            numitem++;
                        }
                        string estc = DatosEdi[i].ESTC.Trim();
                        switch (estc)
                        {
                            case "LCL/LCL":
                                writer.WriteLine("TMD+2'");
                                numitem++;
                                break;

                            case "FCL/FCL":
                                writer.WriteLine("TMD+3'");
                                numitem++;
                                break;

                            case "FCL/LCL":
                                writer.WriteLine("TMD+4'");
                                numitem++;
                                break;

                            case "LCL/FCL":
                                writer.WriteLine("TMD+5'");
                                numitem++;
                                break;
                        }

                        if (DatosEdi[i].PRT_RCL.Trim() == "16B")
                        {
                            if (DatosEdi[i].TRL.Trim() == "I")
                            {
                                if (DatosEdi[i].TRANS)
                                {
                                    writer.WriteLine("LOC+9+" + logisticanegocio.PuertoEdi(DatosEdi[i].PRT.Trim()) + ":139:6'");
                                    numitem++;
                                    writer.WriteLine("LOC+7+" + logisticanegocio.PuertoEdi(DatosEdi[i].POV.Trim()) + ":139:6'");
                                    numitem++;
                                }
                                else
                                {
                                    writer.WriteLine("LOC+7+COBUN:139:6'");
                                    numitem++;
                                    writer.WriteLine("LOC+9+" + logisticanegocio.PuertoEdi(DatosEdi[i].PRT.Trim()) + ":139:6'");
                                    numitem++;
                                }
                            }
                            else
                            {
                                string aa = logisticanegocio.PuertoEdi(DatosEdi[i].DISCH.Trim());
                                writer.WriteLine("LOC+7+" + aa + ":139:6'");
                                numitem++;
                                writer.WriteLine("LOC+11+" + aa + ":139:6'");
                            }
                        }
                        else
                        {
                            if (DatosEdi[i].TRL.Trim() == "I")
                            {
                                string aa = logisticanegocio.PuertoEdi(DatosEdi[i].PRT.Trim());
                                writer.WriteLine("LOC+9+" + aa + ":139:6'");
                                numitem++;
                                if (DatosEdi[i].DISCH.Equals("BUN"))//AFSP 5/5/2017
                                    writer.WriteLine("LOC+7+COBUN:139:6'");
                                else
                                    writer.WriteLine("LOC+7+" + aa + ":139:6'");
                                numitem++;
                            }
                            else
                            {
                                string aa = logisticanegocio.PuertoEdi(DatosEdi[i].DISCH.Trim());
                                writer.WriteLine("LOC+7+" + aa + ":139:6'");
                                numitem++;
                                writer.WriteLine("LOC+11+" + aa + ":139:6'");
                            }
                        }
                        if (DatosEdi[i].ESTC.Trim() != "MTY/MTY")
                        {
                            writer.WriteLine(("MEA+WT+G+KGM:" + pesocntr + "'").Replace(",", "."));
                            numitem++;
                        }
                        else
                        {
                            writer.WriteLine(("MEA+WT+G+KGM:" + Tcontenedor.TARA + "'").Replace(",", "."));
                            numitem++;
                        }
                        if (DatosEdi[i].TYPO.Trim() == "RF")
                        {
                            writer.WriteLine("TMP+3+" + (string.IsNullOrEmpty(DatosEdi[i].TEMPERAT) ? "" : DatosEdi[i].TEMPERAT.Trim()) + "'");
                            numitem++;
                        }
                        if (DatosEdi[i].ESTC.Trim() != "MTY/MTY")
                        {
                            writer.WriteLine("SEL+" + DatosEdi[i].SELLO.Trim() + "+CU'");
                            numitem++;
                        }
                        writer.WriteLine("FTX+AAA+++" + DatosEdi[i].DESCRIP.Replace("\n", "").Trim() + "'");
                        numitem++;
                        if (DatosEdi[i].TRANS)
                            writer.WriteLine("TDT+20+003N+1++APL:172:20+++9HA4198:103::" + DatosEdi[i].DESNAV.Trim() + "'");
                        if (DatosEdi[i].IMO.Trim() == "S")
                        {
                            writer.WriteLine("DGS+IMD++" + DatosEdi[i].COD_IMO.ToString() + "'");
                            numitem++;
                        }
                        writer.WriteLine("NAD+CG+FAMSA:160:20'");
                        numitem++;
                        i++;
                    }
                    else
                    {
                        i++;
                    }
                }
                writer.WriteLine("CNT+16:" + DatosEdi.Count().ToString() + "'");
                numitem++;
                writer.WriteLine("UNT+" + numitem.ToString() + "+" + consecutivonew + "'");
                writer.WriteLine("UNZ+1" + "+" + consecutivonew + "'");
                writer.Close();
                Edi.VIAJE = DatosEdi[0].VJE;
                Edi.IMP_EXP = DatosEdi[0].TRL;
                Edi.SECUENCIA = Convert.ToDecimal(consecutivonew);
                Edi.FECHA = Hora;
                Edi.RECALADA = DatosEdi[0].RCL;
                Edi.ACTIVIDAD = "ORIGINAL";
                Edi.NUM_ITEM = Convert.ToDecimal(consecutivonew);
                Edi.PUERTO = "BUN";
                logisticanegocio.InsertarEdi(Edi);
                RadNotificationMensajes.Show("Archivo generado exitosamente");
                Response.Clear();
                Response.Charset = "";
                Response.ContentType = "application/txt";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + TxtNombre.Text + ".txt" + "; ");
                Response.TransmitFile(@rutaSalida + nombre);
                Response.Flush();
                File.Delete(@rutaSalida + nombre);
                Response.End();
                RadNotificationMensajes.Show("Archivo generado exitosamente");
                return true;
            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show("Error al guardar información " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Escribe y genera el archivo Edi para Cartagena.
        /// </summary>
        /// <returns></returns>
        private bool GenerarSptCtg()
        {
            try
            {
                LogisticaNegocio logisticanegocio = new LogisticaNegocio();
                ARCHIVOS_EDI_SPT Edi = new ARCHIVOS_EDI_SPT();
                int numitem = 0;
                string consecutivo = logisticanegocio.ConsecutivoEDI(CbxProceso.SelectedValue);
                string consecutivonew = (Convert.ToInt32(consecutivo) + 1).ToString();
                IList<RecaladaEdiCtgDTO> DatosEdi = logisticanegocio.DatosEdiCtg(CbxVRecalada.SelectedValue.Trim());
                if (DatosEdi.Count == 0)
                {
                    RadNotificationMensajes.Show("No se encontro informacion para la recalada " + CbxVRecalada.SelectedValue.Trim());
                }
                string nombre;
                if (!TxtNombre.Text.Equals(string.Empty))
                {
                    nombre = TxtNombre.Text + ".txt";
                }
                else
                {
                    nombre = "SptCtg.txt";
                }

                string rutaSalida = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaSalidaDIAN"]);
                Directory.CreateDirectory(rutaSalida);
                FileStream stream = new FileStream((rutaSalida + nombre), FileMode.OpenOrCreate, FileAccess.Write);
                StreamWriter writer = new StreamWriter(stream);
                writer.WriteLine("UNB+UNOA:2+" + CbxLinea.SelectedValue + "+SPBCTG+" + DateTime.Now.Year.ToString().Substring(2, 2) + DateTime.Now.Month.ToString("00")
                + DateTime.Now.Day.ToString("00") + ":" + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00") + "+" + consecutivonew + "'");
                numitem++;
                writer.WriteLine("UNH+" + consecutivonew + "+CUSCAR:D:95B:UN'");
                numitem++;
                writer.WriteLine("BGM+" + (CbxMovimiento.SelectedValue == "E" ? "85" : "43") + "+" + consecutivonew + "+9'");
                numitem++;
                writer.WriteLine("DTM+137:" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString("00") + DateTime.Now.Day.ToString("00") + DateTime.Now.Hour.ToString("00") + ":203'");
                numitem++;
                DateTime Hora = DateTime.Now;
                string call_num_buque = logisticanegocio.NumBuqueEdi(DatosEdi[0].NAV.Trim());
                if (call_num_buque != null)
                {
                    writer.WriteLine("TDT+20+" + DatosEdi[0].VJE.Trim().Substring(3, DatosEdi[0].VJE.Trim().Length - 3) + "+1++" + CbxLinea.SelectedValue + ":172:20+++" + call_num_buque + ":103::"
                    + DatosEdi[0].DESNAV.Trim() + "'");
                    numitem++;
                }
                else
                {
                    RadNotificationMensajes.Show("No existe equivalencia en buque :" + DatosEdi[0].NAV.Trim());
                    writer.Dispose();
                    return false;
                }
                string nombrepuerto = string.Empty;
                if (CbxMovimiento.SelectedValue == "E")
                {
                    nombrepuerto = logisticanegocio.PuertoEdi(DatosEdi[0].PRT.Trim());
                    if (nombrepuerto != null)
                    {
                        writer.WriteLine("LOC+9+" + nombrepuerto + "::5:CARTAGENA'");
                        numitem++;
                    }
                    else
                    {
                        RadNotificationMensajes.Show("No existe equivalencia en puerto :" + DatosEdi[0].PRT.Trim());
                        writer.Dispose();
                        return false;
                    }
                }
                else
                {
                    nombrepuerto = logisticanegocio.PuertoEdi((DatosEdi[0].DISCH == "1JW" ? "CTG" : DatosEdi[0].DISCH.Trim()));
                    if (nombrepuerto != null)
                    {
                        writer.WriteLine("LOC+11+" + nombrepuerto + "::5:CARTAGENA'");
                        numitem++;
                    }
                    else
                    {
                        RadNotificationMensajes.Show("No existe equivalencia en puerto :" + (DatosEdi[0].DISCH == "1JW" ? "CTG" : DatosEdi[0].DISCH.Trim()));
                        writer.Dispose();
                        return false;
                    }
                }

                writer.WriteLine("DTM+132:" + DatosEdi[0].FCR.Year.ToString("00") + DatosEdi[0].FCR.Month.ToString("00") + DatosEdi[0].FCR.Day.ToString("00") + DatosEdi[0].FCR.Hour.ToString("00") + DatosEdi[0].FCR.Minute.ToString("00") + ":102'");
                numitem++;
                writer.WriteLine("DTM+133:" + DatosEdi[0].FCZ.Year.ToString("00") + DatosEdi[0].FCZ.Month.ToString("00") + DatosEdi[0].FCZ.Day.ToString("00") + DatosEdi[0].FCZ.Hour.ToString("00") + DatosEdi[0].FCZ.Minute.ToString("00") + ":102'");
                numitem++;
                writer.WriteLine("GIS+" + (CbxMovimiento.SelectedValue == "E" ? "22" : "23") + "'");
                numitem++;

                int i = 0;
                foreach (var item in DatosEdi)
                {
                    decimal pesocntr = 0;
                    pesocntr = DatosEdi[i].GRW;
                    TContenedorDTO Tcontenedor = new TContenedorDTO();
                    Tcontenedor = logisticanegocio.ListarTContenedor(DatosEdi[i].IDEN.Trim());
                    pesocntr = (DatosEdi[i].TRL.Trim() == "E") ? pesocntr + Tcontenedor.TARA : pesocntr;
                    writer.WriteLine("EQD+CN+" + DatosEdi[i].IDEN.Trim() + "+" + Tcontenedor.CODE_ISO.Trim() + ":102:5+2+" + (DatosEdi[i].TRL.Trim() == "E" ? "2" : "3") + "+" + (DatosEdi[i].ESTC.Trim() == "MTY/MTY" ? "4'" : "5'"));
                    numitem++;
                    writer.WriteLine("TSR++2:::2'");
                    numitem++;

                    if (DatosEdi[i].ESTC.Trim() != "MTY/MTY")
                    {
                        writer.WriteLine(("MEA+WT+G+KGM:" + pesocntr + "'").Replace(",", "."));
                        numitem++;
                        writer.WriteLine("SEL+" + DatosEdi[i].SELLO.Trim() + "+CA'");
                        numitem++;

                        if (DatosEdi[i].TYPO.Trim() == "RF")
                        {
                            writer.WriteLine("TMP+2+" + (string.IsNullOrEmpty(DatosEdi[i].TEMPERAT) ? "" : DatosEdi[i].TEMPERAT.Trim()) + "'");
                            numitem++;
                        }
                    }
                    else
                    {

                    }
                    //{
                    //    writer.WriteLine(("MEA+WT+T+KGM:" + Tcontenedor.TARA.ToString() + "'").Replace(",", "."));
                    //numitem++;
                    //}
                    i++;
                }

                writer.WriteLine("CNT+8:" + DatosEdi.Count.ToString() + "'");
                numitem++;

                int j = 0;
                bool flag = false;
                int cuentaw = 1;
                int cuentax = 1;
                foreach (var item in DatosEdi)
                {
                    int cuentaz = 0;
                    for (int p = 0; p <= DatosEdi.Count - 1; p++)
                    {
                        if (item.BL_ORIG == DatosEdi[p].BL_ORIG)
                        {
                            cuentaz++;
                        }
                    }

                    if (j != 0)
                    {
                        if (item.BL_ORIG == DatosEdi[j - 1].BL_ORIG)
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                        }
                    }

                    if (flag == false)
                    {
                        cuentaw = 1;
                        writer.WriteLine("CNI+" + cuentax + "+" + DatosEdi[j].BL_ORIG.Trim() + "::'");
                        numitem++;
                        writer.WriteLine("CNT+8:" + cuentaz + "'");
                        numitem++;
                        writer.WriteLine("RFF+BM:" + DatosEdi[j].BL_ORIG.Trim() + "::'");
                        numitem++;
                        PUERTO puerto = logisticanegocio.PuertoEdiCtg(DatosEdi[j].POF.Trim());

                        if (puerto.PRT.ToString() == "XYZ")
                        {
                            if (puerto.NMB != null)
                            {
                                writer.WriteLine("LOC+76+" + puerto.CODEISO.ToString().Trim() + "::5:" + puerto.NMB.ToString().Trim() + "'");
                            }
                            else
                            {
                                writer.WriteLine("LOC+76+" + "" + "::5:" + "" + "'");
                            }
                            numitem++;
                        }
                        else
                        {
                            puerto = logisticanegocio.PuertoEdiCtg(DatosEdi[j].PRT.Trim());
                            writer.WriteLine("LOC+76+" + puerto.CODEISO.ToString().Trim() + "::5:" + puerto.NMB.ToString().Trim() + "'");
                            numitem++;
                        }

                        puerto = logisticanegocio.PuertoEdiCtg(DatosEdi[j].PRT.Trim());

                        if (puerto.PRT.ToString() != "XYZ")
                        {
                            if (puerto.NMB != null)
                            {
                                writer.WriteLine("LOC+9+" + puerto.CODEISO.ToString().Trim() + "::5:" + puerto.NMB.ToString().Trim() + "'");
                            }
                            else
                            {
                                writer.WriteLine("LOC+9+" + "" + "::5:" + "" + "'");
                            }
                            numitem++;
                        }

                        puerto = logisticanegocio.PuertoEdiCtg(DatosEdi[j].POV.Trim());

                        if (puerto.PRT.ToString() != "XYZ")
                        {
                            if (puerto.NMB != null)
                            {
                                writer.WriteLine("LOC+8+" + puerto.CODEISO.ToString().Trim() + "::5:" + puerto.NMB.ToString().Trim() + "'");
                            }
                            else
                            {
                                writer.WriteLine("LOC+8+" + "" + "::5:" + "" + "'");
                            }
                            numitem++;
                        }
                        else
                        {
                            puerto = logisticanegocio.PuertoEdiCtg((DatosEdi[j].DISCH == "1JW" ? "CTG" : DatosEdi[j].DISCH.Trim()));
                            writer.WriteLine("LOC+8+" + puerto.CODEISO.ToString().Trim() + "::5:" + puerto.NMB.ToString().Trim() + "'");
                            numitem++;
                        }

                        puerto = logisticanegocio.PuertoEdiCtg((DatosEdi[j].DISCH == "1JW" ? "CTG" : DatosEdi[j].DISCH.Trim()));

                        if (puerto.PRT.ToString() != "XYZ")
                        {
                            if (puerto.NMB != null)
                            {
                                writer.WriteLine("LOC+11+" + puerto.CODEISO.ToString().Trim() + "::5:" + puerto.NMB.ToString().Trim() + "'");
                            }
                            else
                            {
                                writer.WriteLine("LOC+11+" + "" + "::5:" + "" + "'");
                            }
                            numitem++;
                        }
                        writer.WriteLine("NAD+CN++" + DatosEdi[j].CONSIGNEE.Replace("/", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim() + "++++++'");
                        numitem++;
                        writer.WriteLine("NAD+CZ++" + DatosEdi[j].CLT.Replace("/", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim() + "++++++'");
                        numitem++;
                        writer.WriteLine("NAD+FW++" + DatosEdi[j].FWD.Replace("/", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim() + "++++++'");
                        numitem++;
                        writer.WriteLine("NAD+N1++" + DatosEdi[j].NTF.Replace("/", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim() + "++++++'");
                        numitem++;
                        writer.WriteLine("GID+" + cuentaw + "+" + Convert.ToInt32(DatosEdi[j].PQT) + ":" + DatosEdi[j].TIPOCARGA.Trim() + "'");
                        numitem++;
                        writer.WriteLine("FTX+AAA+++" + DatosEdi[j].DESCRIP.Replace("/", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim() + "'");
                        numitem++;
                        writer.WriteLine(("MEA+AAY+G+KGM:" + DatosEdi[j].GRW.ToString() + "'").Replace(",", "."));
                        numitem++;
                        writer.WriteLine("SGP+" + DatosEdi[j].IDEN.Trim() + "+" + Convert.ToInt32(DatosEdi[j].PQT) + "'");
                        numitem++;

                        if (DatosEdi[j].IMO.Trim() == "S")
                        {
                            writer.WriteLine("DGS+IMD++" + DatosEdi[j].COD_IMO, ToString() + "'");
                            numitem++;
                        }
                        writer.WriteLine("PCI++NA'");
                        numitem++;
                        cuentax++;
                    }
                    else
                    {
                        cuentaw++;
                        writer.WriteLine("GID+" + cuentaw + "+" + Convert.ToInt32(DatosEdi[j].PQT) + ":" + DatosEdi[j].TIPOCARGA.Trim() + "'");
                        numitem++;
                        writer.WriteLine("FTX+AAA+++" + DatosEdi[j].DESCRIP.Replace("/", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim() + "'");
                        numitem++;
                        writer.WriteLine(("MEA+AAY+G+KGM:" + DatosEdi[j].GRW.ToString() + "'").Replace(",", "."));
                        numitem++;
                        writer.WriteLine("SGP+" + DatosEdi[j].IDEN.Trim() + "+" + Convert.ToInt32(DatosEdi[j].PQT) + "'");
                        numitem++;

                        if (DatosEdi[j].IMO.Trim() == "S")
                        {
                            writer.WriteLine("DGS+IMD++" + DatosEdi[j].COD_IMO, ToString() + "'");
                            numitem++;
                        }
                        writer.WriteLine("PCI++NA'");
                        numitem++;
                    }
                    j++;
                }

                writer.WriteLine("UNT+" + numitem.ToString() + "+" + consecutivonew + "'");
                writer.WriteLine("UNZ+1" + "+" + consecutivonew + "'");
                writer.Close();
                Edi.VIAJE = DatosEdi[0].VJE;
                Edi.IMP_EXP = DatosEdi[0].TRL;
                Edi.SECUENCIA = Convert.ToDecimal(consecutivonew);
                Edi.FECHA = Hora;
                Edi.RECALADA = DatosEdi[0].RCL;
                Edi.ACTIVIDAD = "ORIGINAL";
                Edi.NUM_ITEM = Convert.ToDecimal(consecutivonew);
                Edi.PUERTO = "CTG";
                logisticanegocio.InsertarEdi(Edi);

                Response.Clear();
                Response.Charset = "";
                Response.ContentType = "application/txt";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + TxtNombre.Text + ".txt" + "; ");
                Response.TransmitFile(@rutaSalida + nombre);
                Response.Flush();
                File.Delete(@rutaSalida + nombre);
                Response.End();
                RadNotificationMensajes.Show("Archivo generado exitosamente");
                return true;
            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show("Error al guardar información" + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Escribe y genera los archivos de excel para el
        /// manifiesto de la DIAN.
        /// </summary>
        /// <returns></returns>
        private bool GenerarManifiestoDIAN()
        {
            try
            {
                LogisticaNegocio logisticanegocio = new LogisticaNegocio();
                //Configuración del separador de decimales
                System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
                customCulture.NumberFormat.NumberDecimalSeparator = ".";
                //Ruta que contiene las plantillas a leer
                string span = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second).Ticks.ToString();
                string ruta = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaPlantillasDIAN"]);
                string rutaSalida = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaSalidaDIAN"]);
                //Ruta del zip
                string rutaZip = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaSalidaZip"]);
                rutaSalida += @"\" + span;
                Directory.CreateDirectory(@rutaSalida);
                if (CbxMovimiento.SelectedValue == "I" && CbxTipo.SelectedValue == "M") //Importacion y manifiesto de carga
                {
                    //Se retorna la lista con los datos de importación de la DIAN
                    IList<RecaladaManDianDTO> DatosDianImp = logisticanegocio.DatosManifiestoDianImp(CbxVRecalada.SelectedValue);
                    IList<RecaladaManDianDetDTO> DatosDianImpDet = logisticanegocio.DatosManifiestoDianImpDet(CbxVRecalada.SelectedValue);
                    //Se crean los archivos de excel
                    GenerarExcelPlantilla1165(ruta, rutaSalida, DatosDianImp);
                    GenerarExcelPlantilla1166(ruta, rutaSalida, DatosDianImp);
                    GenerarExcelPlantillaDt1165(ruta, rutaSalida, DatosDianImpDet);
                    GenerarExcelPlantillaDt1166(ruta, rutaSalida, DatosDianImpDet);
                    GenerarExcelPlantillaDt11662(ruta, rutaSalida, DatosDianImpDet);
                    //Se crea el zip con la informacion 
                    ZipFile.CreateFromDirectory(@rutaSalida, @rutaZip + @"\zip" + span + ".zip", CompressionLevel.Fastest, true);
                }
                else //Exportación y manifiesto de carga
                {
                    //Se retorna la lista con los datos de exportación de la DIAN
                    IList<RecaladaManDianDTO> DatosDianExp = logisticanegocio.DatosManifiestoDianImp(CbxVRecalada.SelectedValue);
                    IList<RecaladaManDianDetDTO> DatosDianExpDet = logisticanegocio.DatosManifiestoDianImpDet(CbxVRecalada.SelectedValue);
                    ////Se crean los archivos de excel
                    GenerarExcelPlantillaEXP11653_(ruta, rutaSalida, DatosDianExp, DatosDianExpDet);
                    ZipFile.CreateFromDirectory(@rutaSalida, @rutaZip + @"\zip" + span + ".zip", CompressionLevel.Fastest, true);
                }
                hdfSpan.Value = span;
                string script = "function f(){finalizar(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                RadNotificationMensajes.Show("Archivos generados exitosamente");
                return true;
            }
            catch (Exception ex)
            {
                if ("Subproceso anulado." != ex.Message)
                {
                    RadNotificationMensajes.Show("Error al generar los archivos");
                    return false;
                }
                else
                    return true;
            }
        }

        private bool GenerarCOPARNptBun()
        {
            try
            {
                ARCHIVOS_EDI_SPT Edi = new ARCHIVOS_EDI_SPT();
                System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
                customCulture.NumberFormat.NumberDecimalSeparator = ".";
                LogisticaNegocio logisticanegocio = new LogisticaNegocio();
                int numitem = 0;
                int cuentacntr = 0;
                string consecutivo = logisticanegocio.ConsecutivoEDI("BUN");//preguntar
                string consecutivonew = (Convert.ToInt32(consecutivo) + 1).ToString();
                string nombre;
                IList<COPARNBUNDTO> DatosEdi = logisticanegocio.DatosCOPRANBun(CbxVRecalada.SelectedValue, txtViaje.Text);
                if (DatosEdi.Count == 0)
                {
                    RadNotificationMensajes.Show("No se encontro informacion para la recalada " + CbxVRecalada.SelectedValue.Trim());
                    return false;
                }
                if (!TxtNombre.Text.Equals(string.Empty))
                {
                    nombre = TxtNombre.Text + ".txt";
                }
                else
                {
                    nombre = "SptBun.txt";
                }
                string rutaSalida = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaSalidaDIAN"]);
                Directory.CreateDirectory(rutaSalida);
                FileStream stream = new FileStream((rutaSalida + nombre), FileMode.OpenOrCreate, FileAccess.Write);
                StreamWriter writer = new StreamWriter(stream);
                //FileStream stream = new FileStream((ConfigurationManager.AppSettings["CarpetaEdis"].ToString() + @"\" + nombre), FileMode.OpenOrCreate, FileAccess.Write);
                //StreamWriter writer = new StreamWriter(stream);
                writer.WriteLine("UNB+UNOA:2+" + CbxLinea.SelectedValue + "PROD" + (DatosEdi[0].PRT_RCL.Trim() == "16B" ? "+TCBUE+" : "+TCBUN+") + DateTime.Now.Year.ToString().Substring(2, 2) + DateTime.Now.Month.ToString("00")
                + DateTime.Now.Day.ToString("00") + ":" + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00") + "+" + consecutivonew + "'");
                DateTime Hora = DateTime.Now;
                numitem++;
                writer.WriteLine("UNH+" + consecutivonew + "+COREOR:D:95B:UN:ITG12'");
                numitem++;
                writer.WriteLine("BGM+12+" + DateTime.Now.Year.ToString().Substring(2, 2) + DateTime.Now.Month.ToString("00")
                                  + DateTime.Now.Day.ToString("00") + ":" + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00") + "+" + consecutivonew + "+9'");
                numitem++;
                writer.WriteLine("RFF+REO:'");
                numitem++;
                string call_num_buque = logisticanegocio.NumBuqueEdi(DatosEdi[0].NAV.Trim());
                string nombrepuerto = string.Empty;
                if (call_num_buque != string.Empty)
                {
                    writer.WriteLine("TDT+20+" + DatosEdi[0].VIAJE.Trim().Substring(3, DatosEdi[0].VIAJE.Trim().Length - 3) + "+1++" + CbxLinea.SelectedValue + ":172:20+++" + call_num_buque + ":146:11:"
                    + DatosEdi[0].VIAJE.Trim() + "'");
                    numitem++;
                }
                else
                {
                    RadNotificationMensajes.Show("No existe equivalencia en buque :" + DatosEdi[0].NAV.Trim());
                    return false;
                }
                writer.WriteLine("RFF+BM:APLU" + DatosEdi[0].BL_ORIG.Trim() + "'");
                numitem++;
                //writer.WriteLine("DTM+132:" + DatosEdi[0].FCR.Year.ToString("00") + DatosEdi[0].FCR.Month.ToString("00") + DatosEdi[0].FCR.Day.ToString("00") + DatosEdi[0].FCR.Hour.ToString("00") + DatosEdi[0].FCR.Minute.ToString("00") + ":203'");
                //numitem++;
                //writer.WriteLine("DTM+133:" + DatosEdi[0].FCZ.Year.ToString("00") + DatosEdi[0].FCZ.Month.ToString("00") + DatosEdi[0].FCZ.Day.ToString("00") + DatosEdi[0].FCZ.Hour.ToString("00") + DatosEdi[0].FCZ.Minute.ToString("00") + ":203'");
                //numitem++;
                //writer.WriteLine("NAD+CA+" + CbxLinea.SelectedValue + ":172:20'");
                //numitem++;
                List<CNTR_ISO> cntrsIso = logisticanegocio.TraerCntrISO(null, null);
                foreach (var item in DatosEdi)
                {
                    if (cntrsIso.Where(t => t.TIPO == item.TYPO.Trim() && t.TAMANO == item.CNTRSIZE.Trim()).Count() > 0)
                    {

                        CNTR_ISO cntr = cntrsIso.Where(t => t.TIPO == item.TYPO.Trim() && t.TAMANO == item.CNTRSIZE.Trim()).FirstOrDefault();
                        if (item.TRANS)
                        {
                            writer.WriteLine("EQD+CN+" + item.IDEN.Trim() + "+" + cntr.CODE_ISO.Trim() + ":102:5++6+" + (item.ESTC != "MTY/MTY" ? "5'" : "4'"));


                        }
                        else
                        {
                            writer.WriteLine("EQD+CN+" + item.IDEN.Trim() + "+" + cntr.CODE_ISO.Trim() + ":102:5+++" + (item.ESTC != "MTY/MTY" ? "5'" : "4'"));
                        }
                        numitem++;
                        cuentacntr++;
                        writer.WriteLine("RFF + SQ:" + (item.PRT_RCL == "16B" ? "APLU" : "") + (item.BL_ORIG.Trim()) + "'");
                        numitem++;
                        //if (item.ESTC != "MTY/MTY")
                        //{
                        //    writer.WriteLine("RFF+BN:" + (item.BOOKING.Trim()) + "'");
                        //}
                        //else
                        //{
                        //    writer.WriteLine("RFF+BN:" + (item.BOOKING.Trim()) + "'");
                        //}
                        //numitem++;
                        //writer.WriteLine("EQN +" + item.CAN_CONT + "'");
                        //numitem++;

                        //switch (item.ESTC)
                        //{
                        //    case "LCL/LCL":
                        //        writer.WriteLine("TMD+2'");
                        //        break;
                        //    case "FCL/FCL":
                        //        writer.WriteLine("TMD+3'");
                        //        break;
                        //    case "FCL/LCL":
                        //        writer.WriteLine("TMD+4'");
                        //        break;
                        //    case "LCL/FCL":
                        //        writer.WriteLine("TMD+5'");
                        //        break;
                        //    default:
                        //        break;
                        //}
                        //numitem++;
                        //writer.WriteLine("LOC+9+COBUN:139:6'");
                        //numitem++;
                        //if (item.DISCH == "16B")
                        //{
                        //    item.DISCH = "BUN";
                        //}

                        //if (item.DISCH == "1JW")
                        //{
                        //    item.DISCH = "CTG";

                        //}

                        //string aa = logisticanegocio.PuertoEdi(item.DISCH.Trim());
                        //if (!string.IsNullOrEmpty(aa))
                        //{
                        //    writer.WriteLine("LOC+11+" + aa + ":139:6'");
                        //    numitem++;
                        //}
                        //string bb = "";
                        //if (!string.IsNullOrEmpty(item.LGE))
                        //{
                        //    bb = logisticanegocio.PuertoEdi(item.LGE.Trim());
                        //}
                        //if (!string.IsNullOrEmpty(bb))
                        //{
                        //    writer.WriteLine("LOC+163+" + bb + ":139:6'");
                        //    numitem++;
                        //}

                        //if (item.ESTC != "MTY/MTY")
                        //{
                        //    writer.WriteLine("MEA+WT+G+KGM:" + cntr.TARA + "'");
                        //    numitem++;
                        //    writer.WriteLine("SEL+" + item.SELLO.Trim() + "+CU'");
                        //    numitem++;
                        //}
                        //else
                        //{
                        //    writer.WriteLine("MEA+WT+G+KGM:" + cntr.TARA + "'");
                        //    numitem++;
                        //}
                        //writer.WriteLine("FTX+AAA+++" + item.DESCRIP.Replace("/", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim() + "'");
                        //numitem++;
                        //if (item.IMO == "S")
                        //{
                        //    writer.WriteLine("DGS+IMD++" + item.COD_IMO + "'");
                        //    numitem++;
                        //}
                        //writer.WriteLine("NAD+CG+FAMSA:160:20'");
                        //numitem++;
                    }
                    else
                    {
                        RadNotificationMensajes.Show("NO EXISTE EQUIVALENCIA EN EL CONTENEDOR");
                        return false;
                    }
                }
                writer.WriteLine("CNT+16:" + cuentacntr + "'");
                writer.WriteLine("UNT+" + numitem + "+" + consecutivonew + "'");
                writer.WriteLine("UNZ+1" + "+" + consecutivonew + "'");
                writer.Close();
                Edi.VIAJE = DatosEdi[0].VIAJE;
                Edi.IMP_EXP = DatosEdi[0].EXP_IMP;
                Edi.SECUENCIA = Convert.ToDecimal(consecutivonew);
                Edi.FECHA = Hora;
                Edi.RECALADA = DatosEdi[0].RCL;
                Edi.ACTIVIDAD = "ORIGINAL";
                Edi.NUM_ITEM = Convert.ToDecimal(consecutivonew);
                Edi.PUERTO = "BUN";
                logisticanegocio.InsertarEdi(Edi);
                //RadNotificationMensajes.Show("Archivo generado exitosamente");

                HttpResponse response = HttpContext.Current.Response;
                Response.Clear();
                Response.Charset = "";
                Response.ContentType = "application/txt";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + TxtNombre.Text + ".txt" + "; ");
                Response.TransmitFile(@rutaSalida + nombre);
                Response.Flush();
                File.Delete(@rutaSalida + nombre);
                Response.End();
                RadNotificationMensajes.Show("Archivo generado exitosamente");
                return true;
            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show("Error al guardar información " + ex.Message);
                //string mydocpath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                //FileStream stream = new FileStream((mydocpath + @"\SptBun.txt"), FileMode.OpenOrCreate, FileAccess.Write);
                //StreamWriter writer = new StreamWriter(stream);
                //writer.Dispose();
                return false;
            }
        }
        #endregion Eventos

        #region Botones
        /// <summary>
        /// Genera los archivos
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            switch (CbxProceso.SelectedValue)
            {
                case "BUN":
                    GenerarSptBun();
                    break;
                case "CTG":
                    GenerarSptCtg();
                    break;
                case "DIAN":
                    GenerarManifiestoDIAN();
                    break;
                case "BUNC":
                    GenerarCOPARNptBun();
                    break;
                case "DIMAR":
                    generarDimar();
                    break;
                case "DIMARDIAN":
                    generarDimar();
                    break;
            }
        }

        /// <summary>
        /// Genera la descarga del archivo zip
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnOculto_Click(object sender, EventArgs e)
        {
            string ruta = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaPlantillasDIAN"]);
            string rutaSalida = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaSalidaDIAN"]);
            string rutaZip = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaSalidaZip"]);
            HttpResponse response = HttpContext.Current.Response;
            Response.Clear();
            Response.Charset = "";
            Response.ContentType = "application/zip";
            Response.AppendHeader("Content-Disposition", "attachment; filename=" + TxtNombre.Text + ".zip");
            Response.TransmitFile(@rutaZip + @"\zip" + hdfSpan.Value + ".zip");
            Response.Flush();
            File.Delete(@rutaZip + @"\zip" + hdfSpan.Value + ".zip");
            Directory.Delete(@rutaSalida, true);
            Response.End();
        }
        #endregion Eventos

        #region Metodos

        /// <summary>
        /// Retorna un dataTable con los tipos de transmision
        /// de acuerdo al proceso
        /// </summary>
        /// <param name="proceso"></param>
        /// <returns></returns>
        private DataTable obtenerTipoDeTransmision(string proceso)
        {
            DataTable dsTipoTransmision = new DataTable();
            DataRow tipoTransmision = null;

            dsTipoTransmision.Columns.Add("ID", typeof(string));
            dsTipoTransmision.Columns.Add("NOMBRE", typeof(string));

            switch (CbxProceso.SelectedValue)
            {
                case "DIAN":
                case "DIMARDIAN":
                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "M";
                    tipoTransmision["NOMBRE"] = "Manifiesto de Carga";
                    dsTipoTransmision.Rows.Add(tipoTransmision);

                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "D";
                    tipoTransmision["NOMBRE"] = "Detalle de Carga";
                    dsTipoTransmision.Rows.Add(tipoTransmision);

                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "C";
                    tipoTransmision["NOMBRE"] = "Correccion de Inconsistencias";
                    dsTipoTransmision.Rows.Add(tipoTransmision);
                    break;
                case "DIMAR":
                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "M";
                    tipoTransmision["NOMBRE"] = "Manifiesto de Carga";
                    dsTipoTransmision.Rows.Add(tipoTransmision);

                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "D";
                    tipoTransmision["NOMBRE"] = "Detalle de Carga";
                    dsTipoTransmision.Rows.Add(tipoTransmision);

                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "C";
                    tipoTransmision["NOMBRE"] = "Correccion de Inconsistencias";
                    dsTipoTransmision.Rows.Add(tipoTransmision);
                    break;
                default:
                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "1";
                    tipoTransmision["NOMBRE"] = "Transbordos.";
                    dsTipoTransmision.Rows.Add(tipoTransmision);

                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "2";
                    tipoTransmision["NOMBRE"] = "Eliminar items de la transmisión enviada.";
                    dsTipoTransmision.Rows.Add(tipoTransmision);

                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "3";
                    tipoTransmision["NOMBRE"] = "Cambiar datos de la transmisión.";
                    dsTipoTransmision.Rows.Add(tipoTransmision);

                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "5";
                    tipoTransmision["NOMBRE"] = "Reemplazar la transmisión original";
                    dsTipoTransmision.Rows.Add(tipoTransmision);

                    tipoTransmision = dsTipoTransmision.NewRow();
                    tipoTransmision["ID"] = "9";
                    tipoTransmision["NOMBRE"] = "Transmisión original. 9";
                    dsTipoTransmision.Rows.Add(tipoTransmision);
                    break;
            }


            return dsTipoTransmision;
        }

        /// <summary>
        /// Genera archivo de excel a partir de la consulta de 
        /// recaladas manifiesto DIAN. Se lee la plantilla 1165_.xlsx
        /// </summary>
        private void GenerarExcelPlantilla1165(string rutaRaiz, string rutaSalidaExcel, IList<RecaladaManDianDTO> DatosDianImp)
        {
            //Declaración y asignación de variables
            int filaInicial = 15;
            int cuenta = 1;
            string rutaCompleta;
            string rutaAGuardar;
            string viaje = "";
            bool primerRegistro = true;

            try
            {

                //Creación ruta de lectura de la plantilla y ruta de salida archivo
                rutaCompleta = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaPlantillasDIAN"] + "/1165_.xlsx");
                rutaAGuardar = "";//Path.GetPathRoot(Server.MapPath(""));

                //Crear libro de excel a partir de la plantilla 1165_
                XLWorkbook libro1165 = new XLWorkbook(rutaCompleta);

                //Leer la primer hoja de calculo que contiene el libro
                IXLWorksheet hojaDeCalculo = libro1165.Worksheet(1);

                //Escribir la información de las recaladas en la hoja actual
                foreach (var item in DatosDianImp)
                {
                    //Recuperar el numero del viaje
                    if (primerRegistro)
                    {
                        viaje = item.VJE.ToString().Trim();
                        primerRegistro = false;
                    }

                    //Llenar cada una de las celdas por recalada leida
                    hojaDeCalculo.Cell(filaInicial, 1).Value = cuenta;
                    hojaDeCalculo.Cell(filaInicial, 2).Value = "0";
                    hojaDeCalculo.Cell(filaInicial, 3).Value = item.TRL == "I" ? "1" : "2";
                    hojaDeCalculo.Cell(filaInicial, 4).Value = item.TRL == "I" ? "1" : "2";
                    hojaDeCalculo.Cell(filaInicial, 5).Value = item.RECPUERTO == "BOG" ? "03" : item.RECPUERTO == "BUN" ? "35" : item.RECPUERTO == "BRQ" ? "87" : item.RECPUERTO == "CTG" ? "48" : item.RECPUERTO == "SMT" ? "19" : ""; //Codigo Admon
                    hojaDeCalculo.Cell(filaInicial, 6).Value = item.RECPUERTO == "BOG" ? "03" : item.RECPUERTO == "BUN" ? "1039" : item.RECPUERTO == "BRQ" ? "1004" : item.RECPUERTO == "CTG" ? "1015" : item.RECPUERTO == "SMT" ? "1083" : ""; //Codigo Arribo y Despacho
                    hojaDeCalculo.Cell(filaInicial, 7).Value = "1"; //Responsable
                    hojaDeCalculo.Cell(filaInicial, 12).Value = "AMERICAN PRESIDENT LINE";
                    hojaDeCalculo.Cell(filaInicial, 13).Value = "1";
                    hojaDeCalculo.Cell(filaInicial, 14).Value = item.MATRICULA.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 15).Value = item.NAL.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 16).Value = item.DESNAV.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 17).Value = "1";
                    hojaDeCalculo.Cell(filaInicial, 18).Value = item.VJE.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 19).Value = item.TOM == "MTY/MTY" ? "5" : "1";
                    hojaDeCalculo.Cell(filaInicial, 20).Value = item.PAISORG.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 21).Value = item.PAISDST.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 22).Value = ""; //paises 2 origen destino
                    hojaDeCalculo.Cell(filaInicial, 23).Value = "";
                    hojaDeCalculo.Cell(filaInicial, 24).Value = "";
                    hojaDeCalculo.Cell(filaInicial, 25).Value = "";
                    hojaDeCalculo.Cell(filaInicial, 26).Value = "";
                    hojaDeCalculo.Cell(filaInicial, 27).Value = ""; //paises 4 origen destino
                    hojaDeCalculo.Cell(filaInicial, 28).Value = item.FCR.Year.ToString().Trim() + "-" + item.FCR.Month.ToString().Trim() + "-" + item.FCR.Day.ToString().Trim(); //Ajustar 0 para mes y dia
                    hojaDeCalculo.Cell(filaInicial, 29).Value = "";
                    hojaDeCalculo.Cell(filaInicial, 30).Value = "";
                    hojaDeCalculo.Cell(filaInicial, 31).Value = "";
                    hojaDeCalculo.Cell(filaInicial, 32).Value = "";
                    hojaDeCalculo.Cell(filaInicial, 33).Value = "";
                    hojaDeCalculo.Cell(filaInicial, 34).Value = item.TOM == "MTY/MTY" ? item.CAN_CONT.ToString() : "1"; ;
                    hojaDeCalculo.Cell(filaInicial, 35).Value = item.TOM == "MTY/MTY" ? item.CAN_CONT.ToString() : "1"; ;
                    hojaDeCalculo.Cell(filaInicial, 36).Value = "";
                    //hojaDeCalculo.Cell(filaInicial, 37).Value = item.TPAQUETES;
                    //hojaDeCalculo.Cell(filaInicial, 38).Value = item.KG_CNTR;
                    hojaDeCalculo.Cell(filaInicial, 39).Value = "0";
                    hojaDeCalculo.Cell(filaInicial, 40).Value = "0";
                    hojaDeCalculo.Cell(filaInicial, 41).Value = "0";
                    hojaDeCalculo.Cell(filaInicial, 42).Value = "1";
                    hojaDeCalculo.Cell(filaInicial, 43).Value = DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Day.ToString() + "-" + DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString(); //Ajustar 0 para mes y dia

                    //Incrementar variables de conteo filaInicial y cuenta.
                    filaInicial += 1;
                    cuenta += 1;
                }

                //Guardar el archivo de excel en la ruta de salida por defecto
                rutaAGuardar += rutaSalidaExcel + "/1165_" + viaje + ".xlsx";
                libro1165.SaveAs(rutaAGuardar);
            }
            catch (Exception ex)
            {
                //AdministrarError(ex, TipoManejoErrorEnum.EventViewer);
                RadNotificationMensajes.Show("Error al generar el archivo 1165 " + ex.Message);
            }
        }

        /// <summary>
        /// Genera archivo de excel a partir de la consulta de 
        /// recaladas manifiesto DIAN. Se lee la plantilla 1166_.xlsx
        /// </summary>
        private void GenerarExcelPlantilla1166(string rutaRaiz, string rutaSalidaExcel, IList<RecaladaManDianDTO> DatosDianImp)
        {
            //Declaración y asignación de variables
            int filaInicial = 15;
            int cuenta = 1;
            string rutaCompleta;
            string rutaAGuardar;
            string viaje = "";
            bool primerRegistro = true;
            string dispCarga;
            string datosCsg;

            try
            {
                LogisticaNegocio logisticanegocio = new LogisticaNegocio();
                EmpresaDTO empres = (EmpresaDTO)Session["EmpresaDTO"];
                //Creación ruta de lectura de la plantilla y ruta de salida archivo
                rutaCompleta = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaPlantillasDIAN"] + "/1166_.xlsx");
                rutaAGuardar = "";

                //Crear libro de excel a partir de la plantilla 1166_
                XLWorkbook libro1166 = new XLWorkbook(rutaCompleta);

                //Leer la primer hoja de calculo que contiene el libro
                IXLWorksheet hojaDeCalculo = libro1166.Worksheet(1);

                //Escribir la información de las recaladas en la hoja actual
                foreach (var item in DatosDianImp)
                {
                    //Recuperar el numero del viaje
                    if (primerRegistro)
                    {
                        viaje = item.VJE.ToString().Trim();
                        primerRegistro = false;
                    }

                    dispCarga = CodigoDisposicionCarga(item.CONSIG);
                    if (!item.TER_FACT.ToString().Trim().Equals(string.Empty))
                    {
                        if (logisticanegocio.TerceroRazonSocial(item.TER_FACT.ToString().Trim()) != null)
                        {
                            datosCsg = logisticanegocio.TerceroRazonSocial(item.TER_FACT.ToString().Trim()).ToString();
                        }
                    }

                    //Llenar cada una de las celdas por recalada leida
                    hojaDeCalculo.Cell(filaInicial, 3).Value = item.RECPUERTO == "BOG" ? "1" : item.RECPUERTO == "BUN" ? "1" : item.RECPUERTO == "BRQ" ? "2" : item.RECPUERTO == "CTG" ? "1" : item.RECPUERTO == "SMT" ? "1" : ""; //Tipo documento viaje
                    hojaDeCalculo.Cell(filaInicial, 4).Value = 1;
                    hojaDeCalculo.Cell(filaInicial, 5).Value = "1";
                    hojaDeCalculo.Cell(filaInicial, 6).Value = "1";
                    hojaDeCalculo.Cell(filaInicial, 7).Value = item.RECPUERTO == "BOG" ? "03" : item.RECPUERTO == "BUN" ? "35" : item.RECPUERTO == "BRQ" ? "87" : item.RECPUERTO == "CTG" ? "48" : item.RECPUERTO == "SMT" ? "19" : ""; //Codigo Admon
                    hojaDeCalculo.Cell(filaInicial, 8).Value = dispCarga; //Disposicion de la Carga                    
                    hojaDeCalculo.Cell(filaInicial, 9).Value = item.RECPUERTO == "BOG" ? "03" : item.RECPUERTO == "BUN" ? "76" : item.RECPUERTO == "BRQ" ? "08" : item.RECPUERTO == "CTG" ? "13" : item.RECPUERTO == "SMT" ? "47" : ""; //Departamento
                    hojaDeCalculo.Cell(filaInicial, 10).Value = item.RECPUERTO == "BOG" ? "11" : item.RECPUERTO == "BUN" ? "109" : item.RECPUERTO == "BRQ" ? "001" : item.RECPUERTO == "CTG" ? "001" : item.RECPUERTO == "SMT" ? "001" : ""; //Departamento
                    hojaDeCalculo.Cell(filaInicial, 11).Value = "CO";
                    hojaDeCalculo.Cell(filaInicial, 12).Value = item.RECPUERTO == "BOG" ? "11" : item.RECPUERTO == "BUN" ? "2366" : item.RECPUERTO == "BRQ" ? "001" : item.RECPUERTO == "CTG" ? "2261" : item.RECPUERTO == "SMT" ? "001" : ""; //Departamento
                    hojaDeCalculo.Cell(filaInicial, 13).Value = CbxLinea.SelectedValue == "APL" ? "APLU" + item.BL_ORIG.ToString().Trim() : item.BL_ORIG.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 14).Value = item.FCB.Year.ToString().Trim() + item.FCB.Month.ToString().Trim() + item.FCB.Day.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 15).Value = "0"; //Cantidad Documento hijo
                    hojaDeCalculo.Cell(filaInicial, 16).Value = "1";

                    hojaDeCalculo.Cell(filaInicial, 18).Value = "31"; //nit
                    hojaDeCalculo.Cell(filaInicial, 19).Value = (item.PRT == "CTG" || item.PRT == "BRQ" && !empres.nombre.Equals("AGP") ? "800220366" : empres.nombre.Equals("AGP") ? "830035850" : "800159356"); //nit FAM Revisar XP_CIUDAD
                    hojaDeCalculo.Cell(filaInicial, 20).Value = item.PRT == "CTG" || item.PRT == "BRQ" ? "6" : "2"; //dIG VERFI Revisar XP_CIUDAD

                    hojaDeCalculo.Cell(filaInicial, 26).Value = "43";
                    hojaDeCalculo.Cell(filaInicial, 32).Value = item.REMITENTE.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 33).Value = "31";

                    datosCsg = BuscaConsig(item.CONSIG.ToString().Trim());
                    if (!datosCsg.Equals(string.Empty))
                    {
                        string[] cadena = datosCsg.Split(',');
                        if (cadena.Length == 4)
                        {
                            hojaDeCalculo.Cell(filaInicial, 34).Value = cadena[0];
                            hojaDeCalculo.Cell(filaInicial, 35).Value = cadena[1];
                            hojaDeCalculo.Cell(filaInicial, 40).Value = cadena[2];
                            hojaDeCalculo.Cell(filaInicial, 41).Value = cadena[3];
                        }
                    }

                    hojaDeCalculo.Cell(filaInicial, 42).Value = "11";
                    hojaDeCalculo.Cell(filaInicial, 43).Value = "001";
                    hojaDeCalculo.Cell(filaInicial, 52).Value = "1"; //Condiciones UNICO
                    hojaDeCalculo.Cell(filaInicial, 53).Value = "S";
                    hojaDeCalculo.Cell(filaInicial, 54).Value = item.TOM == "FCL/FCL" ? 1 : item.TOM == "FCL/LCL" ? 2 : item.TOM == "LCL/FCL" ? 3 : 4;
                    hojaDeCalculo.Cell(filaInicial, 55).Value = "2";
                    hojaDeCalculo.Cell(filaInicial, 56).Value = "N";
                    hojaDeCalculo.Cell(filaInicial, 57).Value = 0;
                    hojaDeCalculo.Cell(filaInicial, 58).Value = 0;
                    hojaDeCalculo.Cell(filaInicial, 60).Value = item.TOM != "MTY/MTY" ? item.CAN_CONT : 0;
                    hojaDeCalculo.Cell(filaInicial, 63).Value = 0;
                    hojaDeCalculo.Cell(filaInicial, 64).Value = item.PAISORG.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 65).Value = item.CODEISO.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 66).Value = "8784511255";
                    hojaDeCalculo.Cell(filaInicial, 67).Value = 1;
                    hojaDeCalculo.Cell(filaInicial, 68).Value = DateTime.Now.Year.ToString() + "-" + (DateTime.Now.Month < 10 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString()) + "-" + (DateTime.Now.Day < 10 ? "0" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString()) + "-" + DateTime.Now.Hour.ToString() + ":" + DateTime.Now.Minute.ToString(); //Ajustar 0 para mes y dia;

                    //Incrementar variables de conteo filaInicial y cuenta.
                    filaInicial += 1;
                    cuenta += 1;
                }

                //Guardar el archivo de excel en la ruta de salida por defecto
                rutaAGuardar += rutaSalidaExcel + "/1166_" + viaje + ".xlsx";
                libro1166.SaveAs(rutaAGuardar);

            }
            catch (Exception ex)
            {
                //AdministrarError(ex, TipoManejoErrorEnum.EventViewer);
                RadNotificationMensajes.Show("Error al generar el archivo 1166");
            }

        }

        /// <summary>
        /// Genera archivo de excel a partir de la consulta de 
        /// recaladas manifiesto DIAN. Se lee la plantilla DT1165_.xlsx
        /// </summary>
        private void GenerarExcelPlantillaDt1165(string rutaRaiz, string rutaSalidaExcel, IList<RecaladaManDianDetDTO> DatosDianImp)
        {
            //Declaración y asignación de variables
            int filaInicial = 15;
            int cuenta = 1;
            string rutaCompleta;
            string rutaAGuardar;
            string viaje = "";
            bool primerRegistro = true;

            try
            {

                //Creación ruta de lectura de la plantilla y ruta de salida archivo 
                rutaCompleta = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaPlantillasDIAN"] + "/DT1165_.xlsx");
                rutaAGuardar = "";

                //Crear libro de excel a partir de la plantilla DT1165_
                XLWorkbook librodt1165 = new XLWorkbook(rutaCompleta);

                //Leer la primer hoja de calculo que contiene el libro
                IXLWorksheet hojaDeCalculo = librodt1165.Worksheet(1);

                //Escribir la información de las recaladas en la hoja actual
                foreach (var item in DatosDianImp)
                {
                    //Recuperar el numero del viaje
                    if (primerRegistro)
                    {
                        viaje = item.VIAJE.ToString().Trim();
                        primerRegistro = false;
                    }

                    //Llenar cada una de las celdas por recalada leida
                    hojaDeCalculo.Cell(filaInicial, 1).Value = cuenta;
                    hojaDeCalculo.Cell(filaInicial, 2).Value = "8784511255"; //Numero de formulario del 1166
                    hojaDeCalculo.Cell(filaInicial, 3).Value = "1";
                    hojaDeCalculo.Cell(filaInicial, 4).Value = "1";
                    hojaDeCalculo.Cell(filaInicial, 5).Value = CbxLinea.SelectedValue == "APL" ? "APLU" + item.BL_ORIG.ToString().Trim() : item.BL_ORIG.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 6).Value = item.FCB.Year.ToString().Trim() + item.FCB.Month.ToString().Trim() + item.FCB.Day.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 7).Value = item.IDEN.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 8).Value = "1";
                    hojaDeCalculo.Cell(filaInicial, 9).Value = "0";
                    hojaDeCalculo.Cell(filaInicial, 10).Value = item.GRW;
                    hojaDeCalculo.Cell(filaInicial, 11).Value = item.PQT;

                    if (!item.DCP.Equals(string.Empty))
                    {
                        string detalle = item.DCP.ToString().Trim();
                        hojaDeCalculo.Cell(filaInicial, 12).Value = detalle.Replace("/", "").Replace(";", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim();
                    }
                    else
                    {
                        hojaDeCalculo.Cell(filaInicial, 12).Value = item.DESCRIP.ToString().Replace("/", "").Replace(";", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim();
                    }

                    //Incrementar variables de conteo filaInicial y cuenta.
                    filaInicial += 1;
                    cuenta += 1;
                }

                //Guardar el archivo de excel en la ruta de salida por defecto
                rutaAGuardar += rutaSalidaExcel + "/DT1165_" + viaje + ".xlsx";
                librodt1165.SaveAs(rutaAGuardar);

            }
            catch (Exception ex)
            {
                //AdministrarError(ex, TipoManejoErrorEnum.EventViewer);
                RadNotificationMensajes.Show("Error al generar el archivo de detalle 1165");
            }

        }

        /// <summary>
        /// Genera archivo de excel a partir de la consulta de 
        /// recaladas manifiesto DIAN. Se lee la plantilla DT1166_.xlsx
        /// </summary>
        private void GenerarExcelPlantillaDt1166(string rutaRaiz, string rutaSalidaExcel, IList<RecaladaManDianDetDTO> DatosDianImp)
        {
            //Declaración y asignación de variables
            int filaInicial = 15;
            int cuenta = 1;
            string rutaCompleta;
            string rutaAGuardar;
            string viaje = "";
            bool primerRegistro = true;

            try
            {

                //Creación ruta de lectura de la plantilla y ruta de salida archivo
                rutaCompleta = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaPlantillasDIAN"] + "/DT1166_.xlsx");
                rutaAGuardar = Path.GetPathRoot(Server.MapPath(""));

                //Crear libro de excel a partir de la plantilla DT1166_
                XLWorkbook librodt1166 = new XLWorkbook(rutaCompleta);

                //Leer la primer hoja de calculo que contiene el libro
                IXLWorksheet hojaDeCalculo = librodt1166.Worksheet(1);

                //Escribir la información de las recaladas en la hoja actual
                foreach (var item in DatosDianImp)
                {
                    //Recuperar el numero del viaje
                    if (primerRegistro)
                    {
                        viaje = item.VIAJE.ToString().Trim();
                        primerRegistro = false;
                    }

                    //Llenar cada una de las celdas por recalada leida
                    hojaDeCalculo.Cell(filaInicial, 1).Value = cuenta;
                    hojaDeCalculo.Cell(filaInicial, 2).Value = CbxLinea.SelectedValue == "APL" ? "APLU" + item.BL_ORIG.ToString().Trim() : item.BL_ORIG.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 3).Value = item.FCB.Year.ToString().Trim() + item.FCB.Month.ToString().Trim() + item.FCB.Day.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 4).Value = 2;
                    hojaDeCalculo.Cell(filaInicial, 5).Value = 2;
                    hojaDeCalculo.Cell(filaInicial, 6).Value = item.IDEN.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 7).Value = item.TIPO.Trim() == "HC" ? 1 : item.TIPO.Trim() == "DC" ? 1 : item.TIPO.Trim() == "RF" ? 8 : item.TIPO.Trim() == "FR" ? 2 : item.TIPO.Trim() == "OT" ? 3 : item.TIPO.Trim() == "TK" ? 6 : 5;
                    hojaDeCalculo.Cell(filaInicial, 8).Value = item.TIPO.Trim() == "HC" ? 2 : item.TAMANO.Trim() == "20" ? 1 : item.TAMANO.Trim() == "40" ? 3 : 4;
                    hojaDeCalculo.Cell(filaInicial, 9).Value = item.SELLO.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 14).Value = item.TIPO.Trim() == "HC" ? 4400 : item.TAMANO.Trim() == "20" ? 2200 : 4400;
                    hojaDeCalculo.Cell(filaInicial, 15).Value = 1;

                    //Incrementar variables de conteo filaInicial y cuenta.
                    filaInicial += 1;
                    cuenta += 1;
                }

                //Guardar el archivo de excel en la ruta de salida por defecto
                rutaAGuardar = rutaSalidaExcel + "/DT1166_" + viaje + ".xlsx";
                librodt1166.SaveAs(rutaAGuardar);

            }
            catch (Exception ex)
            {
                //AdministrarError(ex, TipoManejoErrorEnum.EventViewer);
                RadNotificationMensajes.Show("Error al generar el archivo de detalle 1166");
            }

        }

        /// <summary>
        /// Genera archivo de excel a partir de la consulta de 
        /// recaladas manifiesto DIAN. Se lee la plantilla DT11662_.xlsx
        /// </summary>
        private void GenerarExcelPlantillaDt11662(string rutaRaiz, string rutaSalidaExcel, IList<RecaladaManDianDetDTO> DatosDianImp)
        {
            //Declaración y asignación de variables
            int filaInicial = 15;
            int cuenta = 1;
            string rutaCompleta;
            string rutaAGuardar;
            string viaje = "";
            bool primerRegistro = true;
            string detalle = "";

            try
            {

                //Creación ruta de lectura de la plantilla y ruta de salida archivo
                rutaCompleta = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaPlantillasDIAN"] + "/DT11662_.xlsx");
                rutaAGuardar = "";

                //Crear libro de excel a partir de la plantilla DT11662_
                XLWorkbook librodt11662 = new XLWorkbook(rutaCompleta);

                //Leer la primer hoja de calculo que contiene el libro
                IXLWorksheet hojaDeCalculo = librodt11662.Worksheet(1);

                //Escribir la información de las recaladas en la hoja actual
                foreach (var item in DatosDianImp)
                {
                    //Recuperar el numero del viaje
                    if (primerRegistro)
                    {
                        viaje = item.VIAJE.ToString().Trim();
                        primerRegistro = false;
                    }

                    //Llenar cada una de las celdas por recalada leida
                    hojaDeCalculo.Cell(filaInicial, 1).Value = CbxLinea.SelectedValue == "APL" ? "APLU" + item.BL_ORIG.ToString().Trim() : item.BL_ORIG.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 2).Value = item.FCB.Year.ToString().Trim() + item.FCB.Month.ToString().Trim() + item.FCB.Day.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 3).Value = item.IDEN.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 4).Value = 1;
                    hojaDeCalculo.Cell(filaInicial, 5).Value = 1;
                    hojaDeCalculo.Cell(filaInicial, 6).Value = "YY";
                    hojaDeCalculo.Cell(filaInicial, 7).Value = item.PQT;
                    hojaDeCalculo.Cell(filaInicial, 8).Value = item.GRW;
                    hojaDeCalculo.Cell(filaInicial, 9).Value = item.MSM;

                    if (!item.DCP.Equals(string.Empty))
                    {
                        detalle = item.DCP.ToString().Replace("/", "").Replace("+", "").Replace("&", "").Replace(";", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim(); //Eliminar saltos de linea y tabulador
                    }

                    hojaDeCalculo.Cell(filaInicial, 10).Value = item.DCP.Equals(string.Empty) ? item.DESCRIP.ToString().Replace(";", "").Replace("/", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim() : detalle;
                    hojaDeCalculo.Cell(filaInicial, 14).Value = "N";

                    //Incrementar variables de conteo filaInicial y cuenta.
                    filaInicial += 1;
                    cuenta += 1;
                }

                //Guardar el archivo de excel en la ruta de salida por defecto
                rutaAGuardar += rutaSalidaExcel + "/DT11662_" + viaje + ".xlsx";
                librodt11662.SaveAs(rutaAGuardar);

            }
            catch (Exception ex)
            {
                //AdministrarError(ex, TipoManejoErrorEnum.EventViewer);
                RadNotificationMensajes.Show("Error al generar el archivo de detalle 11662");
            }

        }

        /// <summary>
        /// Genera archivo de excel a partir de la consulta de 
        /// recaladas manifiesto DIAN. Se lee la plantilla EXP11653__.xlsx
        /// </summary>
        private void GenerarExcelPlantillaEXP11653_(string rutaRaiz, string rutaSalidaExcel, IList<RecaladaManDianDTO> DatosDianExp, IList<RecaladaManDianDetDTO> DatosDianExpDet)
        {
            //Declaración y asignación de variables
            int filaInicial = 2;
            int cuenta = 1;
            string rutaCompleta;
            string rutaAGuardar;
            string viaje = "";
            bool primerRegistro = true;
            string detalle = "";
            decimal totalCan_Cont;
            decimal totalTPaquetes;
            decimal totalKg_Cntr;

            try
            {
                //Creación ruta de lectura de la plantilla y ruta de salida archivo
                rutaCompleta = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaPlantillasDIAN"] + "/DT1163_.xlsx");
                rutaAGuardar = "";//HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaSalidaDIAN"]);

                //Crear libro de excel a partir de la plantilla EXP11653_
                XLWorkbook libroexp11653 = new XLWorkbook(rutaCompleta);

                //Leer la hoja de calculo #3 que contiene el libro
                IXLWorksheet hojaDeCalculo3 = libroexp11653.Worksheet(3);

                //Totalizar por columna
                totalCan_Cont = TotalizarColumnas(DatosDianExp, "CAN_CONT");
                totalTPaquetes = TotalizarColumnas(DatosDianExp, "TPAQUETES");
                totalKg_Cntr = TotalizarColumnas(DatosDianExp, "KG_CNTR");

                //Escribir la información de las recaladas en la hoja actual
                foreach (var item in DatosDianExp)
                {
                    //Recuperar el numero del viaje
                    if (primerRegistro)
                    {
                        viaje = item.VJE.ToString().Trim();
                        primerRegistro = false;
                    }

                    //Llenar cada una de las celdas por recalada leida
                    hojaDeCalculo3.Cell(filaInicial, 1).Value = cuenta;
                    hojaDeCalculo3.Cell(filaInicial, 2).Value = "0";
                    hojaDeCalculo3.Cell(filaInicial, 3).Value = item.TRL == "I" ? "1" : "2";
                    hojaDeCalculo3.Cell(filaInicial, 4).Value = "1";
                    hojaDeCalculo3.Cell(filaInicial, 5).Value = item.RECPUERTO == "BOG" ? "03" : item.RECPUERTO == "BUN" ? "35" : item.RECPUERTO == "BRQ" ? "87" : item.RECPUERTO == "CTG" ? "48" : item.RECPUERTO == "SMT" ? "19" : ""; //Codigo Admon
                    hojaDeCalculo3.Cell(filaInicial, 6).Value = item.RECPUERTO == "BOG" ? "03" : item.RECPUERTO == "BUN" ? "1039" : item.RECPUERTO == "BRQ" ? "1004" : item.RECPUERTO == "CTG" ? "1015" : item.RECPUERTO == "SMT" ? "1083" : ""; //Codigo Arribo y Despacho
                    hojaDeCalculo3.Cell(filaInicial, 7).Value = "1"; //Responsable
                    hojaDeCalculo3.Cell(filaInicial, 12).Value = "AMERICAN PRESIDENT LINE"; //Razon Social del transportador
                    hojaDeCalculo3.Cell(filaInicial, 13).Value = "1";
                    hojaDeCalculo3.Cell(filaInicial, 14).Value = item.MATRICULA.ToString().Trim();
                    hojaDeCalculo3.Cell(filaInicial, 15).Value = item.NAL.ToString().Trim();
                    hojaDeCalculo3.Cell(filaInicial, 16).Value = item.DESNAV.ToString().Trim();
                    hojaDeCalculo3.Cell(filaInicial, 17).Value = "1";
                    hojaDeCalculo3.Cell(filaInicial, 18).Value = item.VJE.ToString().Trim();
                    hojaDeCalculo3.Cell(filaInicial, 19).Value = item.TOM.ToString().Trim() == "MTY/MTY" ? "5" : "1";
                    hojaDeCalculo3.Cell(filaInicial, 20).Value = item.PAISORG.ToString().Trim();
                    hojaDeCalculo3.Cell(filaInicial, 21).Value = item.PAISDST.ToString().Trim();
                    hojaDeCalculo3.Cell(filaInicial, 22).Value = ""; //paises 2 origen destino
                    hojaDeCalculo3.Cell(filaInicial, 23).Value = "";
                    hojaDeCalculo3.Cell(filaInicial, 24).Value = "";
                    hojaDeCalculo3.Cell(filaInicial, 25).Value = "";
                    hojaDeCalculo3.Cell(filaInicial, 26).Value = "";
                    hojaDeCalculo3.Cell(filaInicial, 27).Value = ""; //paises 4 origen destino
                    hojaDeCalculo3.Cell(filaInicial, 28).Value = item.FCR.Year.ToString().Trim() + "-" + item.FCR.Month.ToString().Trim() + "-" + item.FCR.Day.ToString().Trim(); //Ajustar 0 para mes y dia;
                    hojaDeCalculo3.Cell(filaInicial, 29).Value = "";
                    hojaDeCalculo3.Cell(filaInicial, 30).Value = "";
                    hojaDeCalculo3.Cell(filaInicial, 31).Value = "";
                    hojaDeCalculo3.Cell(filaInicial, 32).Value = "";
                    hojaDeCalculo3.Cell(filaInicial, 33).Value = "";
                    hojaDeCalculo3.Cell(filaInicial, 34).Value = "";
                    hojaDeCalculo3.Cell(filaInicial, 35).Value = totalCan_Cont;
                    hojaDeCalculo3.Cell(filaInicial, 37).Value = totalTPaquetes;
                    hojaDeCalculo3.Cell(filaInicial, 38).Value = totalKg_Cntr;

                    //Incrementar variables de conteo filaInicial y cuenta.
                    filaInicial += 1;
                    cuenta += 1;
                }

                //Leer la hoja de calculo #1 que contiene el libro
                IXLWorksheet hojaDeCalculo = libroexp11653.Worksheet(1);
                filaInicial = 4;
                cuenta = 1;

                //Escribir la información de las recaladas en la hoja actual
                foreach (var item in DatosDianExp)
                {
                    hojaDeCalculo.Cell(filaInicial, 2).Value = "99999999"; //Numero de formulario del 1166
                    hojaDeCalculo.Cell(filaInicial, 3).Value = "1";
                    hojaDeCalculo.Cell(filaInicial, 4).Value = "1";
                    hojaDeCalculo.Cell(filaInicial, 5).Value = CbxLinea.SelectedValue == "APL" ? "APLU" + item.BL_ORIG.ToString().Trim() : item.BL_ORIG.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 6).Value = item.FCB.Year.ToString().Trim() + item.FCB.Month.ToString().Trim() + item.FCB.Day.ToString().Trim();
                    hojaDeCalculo.Cell(filaInicial, 7).Value = item.TPAQUETES;
                    hojaDeCalculo.Cell(filaInicial, 8).Value = item.KG_CNTR;
                    hojaDeCalculo.Cell(filaInicial, 9).Value = "N";
                    hojaDeCalculo.Cell(filaInicial, 13).Value = 2;

                    if (!item.DCP.Equals(string.Empty))
                    {
                        detalle = item.DCP.ToString().Trim();
                    }

                    hojaDeCalculo.Cell(filaInicial, 14).Value = item.DCP.Equals(string.Empty) ? item.DESCRIP.ToString().Replace(";", "").Replace("/", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace("\n", "").Trim() : detalle.Replace("/", "").Replace("+", "").Replace("&", "").Replace("-", "").Replace("'", "").Replace(";", "").Replace("\n", ""); //Descrip no existe

                    //Incrementar variables de conteo filaInicial y cuenta.
                    filaInicial += 1;
                    cuenta += 1;
                }

                //Leer la hoja de calculo #2 que contiene el libro
                IXLWorksheet hojaDeCalculo2 = libroexp11653.Worksheet(2);
                filaInicial = 5;
                cuenta = 1;

                //Escribir la información de las recaladas en la hoja actual
                foreach (var item in DatosDianExpDet)
                {
                    hojaDeCalculo2.Cell(filaInicial, 3).Value = item.IDEN.ToString().Trim();
                    hojaDeCalculo2.Cell(filaInicial, 4).Value = item.TIPO.Trim() == "HC" ? 2 : item.TAMANO.Trim() == "20" ? 1 : item.TAMANO.Trim() == "40" ? 3 : 4; ;
                    hojaDeCalculo2.Cell(filaInicial, 5).Value = item.TIPO.Trim() == "HC" ? 1 : item.TIPO.Trim() == "DC" ? 1 : item.TIPO.Trim() == "RF" ? 8 : item.TIPO.Trim() == "FR" ? 2 : item.TIPO.Trim() == "OT" ? 3 : item.TIPO.Trim() == "TK" ? 6 : 5;
                    hojaDeCalculo2.Cell(filaInicial, 6).Value = item.TIPO.Trim() == "HC" ? 4400 : item.TAMANO.Trim() == "20" ? 2200 : 4400; ;
                    hojaDeCalculo2.Cell(filaInicial, 7).Value = "99999999";
                    hojaDeCalculo2.Cell(filaInicial, 8).Value = CbxLinea.SelectedValue == "APL" ? "APLU" + item.BL_ORIG.ToString().Trim() : item.BL_ORIG.ToString().Trim(); ;

                    //Incrementar variables de conteo filaInicial y cuenta.
                    filaInicial += 1;
                    cuenta += 1;
                }

                //Guardar el archivo de excel en la ruta de salida por defecto
                rutaAGuardar += rutaSalidaExcel + "/DT11653_" + viaje + ".xlsx";
                libroexp11653.SaveAs(rutaAGuardar);

            }
            catch (Exception ex)
            {
                //AdministrarError(ex, TipoManejoErrorEnum.EventViewer);
                RadNotificationMensajes.Show("Error al generar el archivo EXP11653");
            }

        }

        /// <summary>
        /// Metodo para calcular la suma de los elementos por columna
        /// del dto RecaladaManDianDTO
        /// </summary>
        /// <param name="DatosDianExp"></param>
        /// <param name="columna"></param>
        /// <returns></returns>
        private decimal TotalizarColumnas(IList<RecaladaManDianDTO> DatosDianExp, string columna)
        {
            decimal totalColumna = 0;

            switch (columna)
            {
                case "CAN_CONT":
                    foreach (var recalada in DatosDianExp)
                    {
                        totalColumna += recalada.CAN_CONT;
                    }
                    break;
                case "TPAQUETES":
                    foreach (var recalada in DatosDianExp)
                    {
                        totalColumna += recalada.TPAQUETES;
                    }
                    break;
                case "KG_CNTR":
                    foreach (var recalada in DatosDianExp)
                    {
                        totalColumna += recalada.KG_CNTR;
                    }
                    break;
            }
            return totalColumna;
        }

        /// <summary>
        /// Metodo para retornar el codigo de disposicion
        /// de la carga
        /// </summary>
        /// <param name="consig"></param>
        /// <returns></returns>
        private string CodigoDisposicionCarga(string consig)
        {
            string codigoCarga = "";

            if (consig.Contains("ENTREGA EN LUGAR DE ARRIBO") || consig.Contains("DESCARGUE DIRECTO")) { codigoCarga = "21"; }
            else if (consig.Contains("INGRESO A DEPOSITO")) { codigoCarga = "10"; }
            else if (consig.Contains("OTM") || consig.Contains("CONTINUACION DE VIAJE")) { codigoCarga = "12"; }
            else if (consig.Contains("DTA") || consig.Contains("TRANSITO NACIONAL")) { codigoCarga = "16"; }
            else if (consig.Contains("INGRESO ZONA FRANCA") || consig.Contains("PLANILLA DE ENVIO")) { codigoCarga = "11"; }
            else { codigoCarga = "21"; }

            return codigoCarga;
        }

        /// <summary>
        /// Metodo para retornar los datos del tercero por consig
        /// </summary>
        /// <returns></returns>
        private string BuscaConsig(string consig)
        {
            int posicion = 0, posicion1, posicion2, posicion3, posicion4;
            string valor, wnit = "", datosTercero = "";
            bool encontro = false;
            LogisticaNegocio logisticanegocio = new LogisticaNegocio();

            posicion1 = consig.IndexOf("NIT NO");
            posicion2 = consig.IndexOf("RUT NO");

            if (posicion1 != -1)
            {
                posicion = posicion1 + 7;
                if ((consig.Length - posicion) > 11)
                {
                    valor = consig.Substring(posicion, 11);
                    valor = valor.Replace("-", "");
                    valor = valor.Replace(".", "");
                    valor = valor.Replace(",", "");
                    wnit = valor.Substring(0, 9);
                    encontro = true;
                }
            }
            else
            {
                if (posicion2 != -1)
                {
                    posicion = posicion2 + 7;
                    if ((consig.Length - posicion) > 11)
                    {
                        valor = consig.Substring(posicion, 11);
                        valor = valor.Replace("-", "");
                        valor = valor.Replace(".", "");
                        valor = valor.Replace(",", "");
                        wnit = valor.Substring(0, 9);
                        encontro = true;
                    }
                }
            }

            if (!encontro)
            {
                posicion3 = consig.IndexOf("NIT");
                posicion4 = consig.IndexOf("RUT");

                if (posicion3 != -1)
                {
                    posicion = posicion3 + 4;
                    if ((consig.Length - posicion) > 11)
                    {
                        valor = consig.Substring(posicion, 11);
                        valor = valor.Replace("-", "");
                        valor = valor.Replace(".", "");
                        valor = valor.Replace(",", "");
                        valor = valor.Replace("\n", "");
                        wnit = valor.Substring(0, (valor.Length < 9 ? valor.Length : 9));
                    }
                }
                else
                {
                    if (posicion4 != -1)
                    {
                        posicion = posicion4 + 4;
                        if ((consig.Length - posicion) > 11)
                        {
                            valor = consig.Substring(posicion, 11);
                            valor = valor.Replace("-", "");
                            valor = valor.Replace(".", "");
                            valor = valor.Replace(",", "");
                            wnit = valor.Substring(0, 9);
                        }
                    }
                }
            }

            if (!wnit.Equals(string.Empty))
            {
                IList<TercerosDTO> Tercero = logisticanegocio.TraerDatosTerceroPorNit(wnit);
                foreach (var item in Tercero)
                {
                    datosTercero = item.TERCERO + "," + item.TER_DIGVER + "," + item.TER_RAZONS + "," + item.TER_DIRECC;
                }
            }

            return datosTercero;
        }
        /// <summary>
        /// Generar el archivo  dimar y su descarga
        /// </summary> 
        private void generarDimar()
        {
            try
            {
                LogisticaNegocio logisticanegocio = new LogisticaNegocio();
                EmpresaDTO empres = (EmpresaDTO)Session["EmpresaDTO"];
                string empresa = empres.nombreConexion.Split(';')[1];

                string conexion = ConfigurationManager.ConnectionStrings[empresa].ToString();
                string rutaSalida = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaSalidaDIAN"]);
                string rutaZip = HttpContext.Current.Server.MapPath(@"~" + ConfigurationManager.AppSettings["RutaSalidaZip"]);
                string span = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second).Ticks.ToString();

                rutaSalida += @"\" + span;
                Directory.CreateDirectory(@rutaSalida);

                DataTable dt = Comun.adaptadorConsultasSPTabla("Sp_consultaDIMAR", "@rcl = " + CbxVRecalada.SelectedValue.Trim(), conexion, null);
                DataTable dtCntr = Comun.adaptadorConsultasSPTabla("Sp_consultaDIMARContenedores", "@rcl = " + CbxVRecalada.SelectedValue.Trim(), conexion, null);
                Dictionary<int, object> obj = new Dictionary<int, object>();
                obj.Add(1, "string");
                Comun.GenerarExcel(dt, "Manifiesto_" + CbxMovimiento.SelectedValue + "_" + TxtNombre.Text, 1, 1, rutaSalida + "/", null, 1, true, null, "1", false, false, obj);
                Comun.GenerarExcel(dtCntr, "Contenedores_" + CbxMovimiento.SelectedValue + "_" + TxtNombre.Text, 1, 1, rutaSalida + "/", null, 1, true, null, "1", false, false);

                ZipFile.CreateFromDirectory(@rutaSalida, @rutaZip + @"\zip" + span + ".zip", CompressionLevel.Fastest, true);
                hdfSpan.Value = span;
                string script = "function f(){finalizar(); Sys.Application.remove_load(f);}Sys.Application.add_load(f);";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "key", script, true);
                RadNotificationMensajes.Show("Archivos generados exitosamente");
            }
            catch (Exception ex)
            {
                RadNotificationMensajes.Show("Se presento un error al generar el archivo DIMAR. Error: " + Comun.MostrarMensaje(ex.Message, true));
            }
        }
        /// <summary>
        /// Generar el archivo  dimar para la dian y su descarga
        /// </summary>
        private void generarDimarDian()
        {
            LogisticaNegocio logisticanegocio = new LogisticaNegocio();
            string empresa = Session["Empresa"].ToString();
            if (empresa.Equals("FAM"))
                empresa = "FAMConnection";

            string conexion = ConfigurationManager.ConnectionStrings[empresa].ToString();
            DataTable dt = Comun.adaptadorConsultasSPTabla("Sp_consultaDIMARDian", "@rcl = " + CbxVRecalada.SelectedValue, conexion, null);
            Comun.GenerarExcel(dt, "Manifiesto" + CbxTipo.SelectedValue + TxtNombre.Text, 1, 1, null, null, 1, true, null, "1");
        }
        #endregion Metodos

        #region Recaldas
        /// <summary>
        /// Método para verificar que la recalada seleccionada se encuentra en la base de datos
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void CbxVRecalada_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            string recal = CbxVRecalada.SelectedValue;
            if (!recal.Equals(string.Empty))
            {
                CargarRecalada(recal);
            }
            else
            {
                RadNotificationMensajes.Show("La recalada ingresada no existe");
                CbxVRecalada.Text = string.Empty;
                txtViaje.Text = string.Empty;
            }
        }

        /// <summary>
        /// Carga el campo del viaje de acuerdo a la recalada seleccionada
        /// </summary>
        private void CargarRecalada(string reca)
        {
            DocuNegocio documentacionNegocio = new DocuNegocio();
            IList<RecaCntrVaciosDTO> resultado = documentacionNegocio.ListarRecaCntrVacios(reca);
            if (resultado.Count > 0)
            {
                txtViaje.Text = resultado[0].VJE.Trim();
            }
        }
        #endregion
    }
}