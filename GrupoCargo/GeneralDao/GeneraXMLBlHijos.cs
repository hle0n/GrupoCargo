using System;
using System.Data;
using System.Xml;
using GrupoCargo.GenaralDao;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Http;
using System.Web;

namespace GrupoCargo.GeneralDao
{
    public class GeneraXMLBlHijos
    {

        string rutaAGuardar = "";
       GeneralDAO GenDAO = new GeneralDAO();

        public string GeneraXMLDIAN(string Negocio, string empresa, string codDIAN)
        {
            rutaAGuardar = System.Configuration.ConfigurationManager.AppSettings["RutaArchivosXML"];
            int secArchivo = 0;
            string wwppto = "";

            DataSet DSSecXML = new DataSet();
            DataSet DSMaster = new DataSet();
            DSSecXML = GenDAO.ConsultQuery("SELECT CASE WHEN MAX(SECUENCIA)IS NULL THEN 1 ELSE MAX(SECUENCIA) + 1 END NUMERO FROM  ARCHIVOS_XMLDIAN ", empresa);
            secArchivo = Convert.ToInt32(DSSecXML.Tables[0].Rows[0]["NUMERO"]);
            DSMaster = GenDAO.ConsultQuery("select BL_ORIG, BLMASTER, EXP_IMP, DISCH, TER_FACT, FCB, LINEA, PRT, RTRIM(SUBSTRING(CLT, 1, 100)) CLT, KG_CNTR, M3_CNTR, CAN_CONT, PESO_ORIG AS PQT, FCB, BQ_MADRE AS disposicion, T.TERCERO, T.TER_DIGVER FROM BL,TERCEROS T WHERE BLMASTER IN (" + Negocio + ") AND BL_ORIG = BLMASTER AND TER_FACT = T.TERCERO ", empresa);

            string sqlSelectCommand = "SELECT T.TERCERO,T.TER_RAZONS,T.TER_DIGVER,T.TER_DIR_DI FROM ULS.DBO.EMPRESA E, TERCEROS T WHERE E.nombre = '" + empresa + "' AND E.NIT = T.TERCERO";
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
            DataTable DtAgente = new DataTable();
            adapter.Fill(DtAgente);

            DataRow rgAg = DtAgente.Rows[0];

            string wnombrefile = "";        // devuelve el nombre del archivo generado

            if (DSMaster.Tables[0].Rows.Count > 0)
            {
                string fecha = DateTime.Now.Year.ToString().Trim() + "-" + DateTime.Now.Month.ToString().Trim().PadLeft(2, '0') + "-" + DateTime.Now.Day.ToString().Trim().PadLeft(2, '0') + "T" + DateTime.Now.TimeOfDay.Hours.ToString().Trim().PadLeft(2, '0') + ":" + DateTime.Now.TimeOfDay.Minutes.ToString().Trim().PadLeft(2, '0') + ":" + DateTime.Now.TimeOfDay.Seconds.ToString().Trim().PadLeft(2, '0');
                //string fechaIn = DateTime.Now.Year.ToString().Trim() + "-" + DateTime.Now.Month.ToString().Trim().PadLeft(2, '0') + "-" + DateTime.Now.Day.ToString().Trim().PadLeft(2, '0');
                string fechaIn = DateTime.Now.Year.ToString().Trim() + "-01-01";
                string fechaFin = DateTime.Now.Year.ToString().Trim() + "-12-31";
                int cuantos = 0;
                int cantT = 0;
                int cuentacod = 0;

                string[] codigosDIAN = codDIAN.Split(',');
                DataSet DsCodigos = new DataSet();
                DsCodigos = GenDAO.ConsultQuery("SELECT *  FROM CODIGOS_DIAN_RSV WHERE 1=2", empresa);
                //if (DsCodigos.Tables[0].Rows.Count > 0)
                if(codigosDIAN.Length > 0)
                {
                    int nitem = 0;
                    DataRow rgt = DSMaster.Tables[0].Rows[0];
                    if (DSMaster.Tables[0].Rows.Count > 0)
                    {
                        cuantos = DSMaster.Tables[0].Rows.Count;
                        cantT = cuantos * 10;
                        wwppto = DSMaster.Tables[0].Rows[0]["DISCH"].ToString();
                    }
                    
                    XmlDocument XmlDoc = new XmlDocument();
                    XmlElement root = XmlDoc.DocumentElement;
                    XmlDeclaration xmlDeclaration = XmlDoc.CreateXmlDeclaration("1.0", null, null);
                    xmlDeclaration.Encoding= "ISO-8859-1";
                    XmlDoc.InsertBefore(xmlDeclaration, root);

                    XmlElement cabmas = XmlDoc.CreateElement("mas");
                    cabmas.SetAttribute("xsi:noNamespaceSchemaLocation", "../xsd/1166.xsd");
                    cabmas.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
                    XmlDoc.AppendChild(cabmas);

                    XmlElement cabxml = XmlDoc.CreateElement("Cab");
                    cabmas.AppendChild(cabxml);

                    XmlElement element1 = XmlDoc.CreateElement(string.Empty, "Ano", string.Empty);
                    XmlText text1 = XmlDoc.CreateTextNode(DateTime.Now.Year.ToString());
                    element1.AppendChild(text1);
                    cabxml.AppendChild(element1);

                    XmlElement element2 = XmlDoc.CreateElement(string.Empty, "CodCpt", string.Empty);
                    XmlText text2 = XmlDoc.CreateTextNode("1");
                    element2.AppendChild(text2);
                    cabxml.AppendChild(element2);

                    XmlElement element3 = XmlDoc.CreateElement(string.Empty, "Formato", string.Empty);
                    XmlText text3 = XmlDoc.CreateTextNode("1166");
                    element3.AppendChild(text3);
                    cabxml.AppendChild(element3);

                    XmlElement element4 = XmlDoc.CreateElement(string.Empty, "Version", string.Empty);
                    XmlText text4 = XmlDoc.CreateTextNode("7");
                    element4.AppendChild(text4);
                    cabxml.AppendChild(element4);

                    XmlElement element5 = XmlDoc.CreateElement(string.Empty, "NumEnvio", string.Empty);
                    XmlText text5 = XmlDoc.CreateTextNode(secArchivo.ToString().Trim());
                    element5.AppendChild(text5);
                    cabxml.AppendChild(element5);

                    XmlElement element6 = XmlDoc.CreateElement(string.Empty, "FecEnvio", string.Empty);
                    XmlText text6 = XmlDoc.CreateTextNode(fecha);
                    element6.AppendChild(text6);
                    cabxml.AppendChild(element6);

                    XmlElement element7 = XmlDoc.CreateElement(string.Empty, "FecInicial", string.Empty);
                    XmlText text7 = XmlDoc.CreateTextNode(fechaIn);
                    element7.AppendChild(text7);
                    cabxml.AppendChild(element7);

                    XmlElement element8 = XmlDoc.CreateElement(string.Empty, "FecFinal", string.Empty);
                    XmlText text8 = XmlDoc.CreateTextNode(fechaFin);
                    element8.AppendChild(text8);
                    cabxml.AppendChild(element8);

                    XmlElement element9 = XmlDoc.CreateElement(string.Empty, "ValorTotal", string.Empty);
                    XmlText text9 = XmlDoc.CreateTextNode(cantT.ToString());
                    element9.AppendChild(text9);
                    cabxml.AppendChild(element9);

                    XmlElement element10 = XmlDoc.CreateElement(string.Empty, "CantReg", string.Empty);
                    XmlText text10 = XmlDoc.CreateTextNode(cuantos.ToString());
                    element10.AppendChild(text10);
                    cabxml.AppendChild(element10);


                    //cabxml["Ano"].InnerText = DateTime.Now.Year.ToString();
                    //cabxml["CodCpt"].InnerText = "1";
                    //cabxml["Formato"].InnerText = "1166";
                    //cabxml["Version"].InnerText = "7";
                    //cabxml["NumEnvio"].InnerText = "1";
                    //cabxml["FecEnvio"].InnerText = fecha;
                    //cabxml["FecInicial"].InnerText = fechaIn;
                    //cabxml["FecFinal"].InnerText = fechaFin;
                    //cabxml["ValorTotal"].InnerText = cantT.ToString();
                    //cabxml["CantReg"].InnerText = cuantos.ToString();

                    //XmlDoc.AppendChild(cabxml);


                    decimal totkg = 0;
                    decimal totM3 = 0;
                    decimal totPq = 0;
                    decimal totCn = 0;

                    foreach (DataRow drBL in DSMaster.Tables[0].Rows)
                    {
                        totkg = 0;
                        totM3 = 0;
                        totPq = 0;
                        totCn = 0;

                        string numcod = "";
                        string wdispocs = "";
                        DataSet DSDet = new DataSet();            //  Tabla de detalles de Master

                        DataSet DSTot = new DataSet();

                        //DataRow Drcod = DsCodigos.Tables[0].Rows[cuentacod];

                        DSTot = GenDAO.ConsultQuery("select BL_ORIG, BLMASTER, DISCH, PRT, RTRIM(SUBSTRING(CLT, 1, 100)) CLT, SUM(D.GRW) AS KG_CNTR, SUM(D.MSM) AS M3_CNTR, COUNT(IDEN) AS CAN_CONT, SUM(D.PQT) AS PQT, FCB, MAX(SUBSTRING(D.DCP, 0, 50)) AS DESCRT, BL.BQ_MADRE AS DISPOSICION, T.TERCERO, T.TER_DIGVER, Z.CODIGO AS DEPOSITO, Z.CODADMON, Z.TIPODEPOSITO, Z.CODDPTO, Z.CODMNCPIO FROM BL inner join TERCEROS T on BL.TER_FACT = T.TERCERO inner join DETCARGA D on BL.BLS = D.BLS left join DEPOSITOS_ZFRANCA Z on BL.PAYA = Z.CODIGO WHERE BLMASTER = '" + drBL["BLMASTER"].ToString().Trim() + "' AND BL_ORIG <> BLMASTER GROUP BY BL_ORIG, BLMASTER, DISCH, PRT, RTRIM(SUBSTRING(CLT, 1, 100)), FCB, BL.BQ_MADRE, T.TERCERO, T.TER_DIGVER, Z.CODIGO, Z.CODADMON, Z.TIPODEPOSITO, Z.CODDPTO, Z.CODMNCPIO", empresa);
                        if (DSTot.Tables[0].Rows.Count > 0)
                        {
                            cuantos = DSTot.Tables[0].Rows.Count;      //  para saber cuantos hijos tiene el master
                            totkg = Math.Round(Convert.ToDecimal(DSTot.Tables[0].Compute("SUM(KG_CNTR)", "")),2);
                            totM3 = Math.Round(Convert.ToDecimal(DSTot.Tables[0].Compute("SUM(M3_CNTR)", "")), 2);
                            totPq = Math.Round(Convert.ToDecimal(DSTot.Tables[0].Compute("SUM(PQT)", "")), 2);
                            totCn = Math.Round(Convert.ToDecimal(DSTot.Tables[0].Compute("SUM(CAN_CONT)", "")),2);

                            wdispocs = DSTot.Tables[0].Rows[0]["DISPOSICION"].ToString().Trim();
                        }

                        sqlSelectCommand = "SELECT TERCERO,TER_RAZONS,TER_DIGVER,TER_DIRECC FROM TERCEROS WHERE TERCERO ='" + drBL["TER_FACT"].ToString().Trim() + "'";
                        adapter = new SqlDataAdapter(sqlSelectCommand, ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString);
                        DataTable DtCliente = new DataTable();
                        adapter.Fill(DtCliente);
                        string nomTer = "";
                        string nitter = "";
                        string dirter = "";
                        string dgvter = "";
                        string ptobl = "";

                        string codciudad = "";
                        string coddpto = "";
                        string elpto = "";

                        //if (wdispocs == "21")
                        //{
                            if(drBL["EXP_IMP"].ToString().Trim()=="I")
                            {
                                elpto = drBL["DISCH"].ToString().Trim().ToUpper();
                            }
                            else
                            {
                                elpto = drBL["PRT"].ToString().Trim().ToUpper();
                            }

                            switch (elpto)
                            {
                                case "COBAQ":
                                    codciudad = "001";
                                    coddpto = "8";
                                    break;
                                case "COBRQ":
                                    codciudad = "001";
                                    coddpto = "8";
                                    break;
                                case "COBUN":
                                    codciudad = "109";
                                    coddpto = "76";
                                    break;
                                case "COCTG":
                                    codciudad = "001";
                                    coddpto = "13";
                                    break;
                                case "COSMA":
                                    codciudad = "001";
                                    coddpto = "47";
                                    break;
                            }
                        //}

                        string fechaBL = Convert.ToDateTime(drBL["FCB"]).Year.ToString().Trim() + "-" + Convert.ToDateTime(drBL["FCB"]).Month.ToString().Trim().PadLeft(2, '0') + "-" + Convert.ToDateTime(drBL["FCB"]).Day.ToString().Trim().PadLeft(2, '0');

                        if (DtAgente.Rows.Count > 0)
                        {
                            nomTer = DtAgente.Rows[0]["TER_RAZONS"].ToString().Trim();
                            nitter = DtAgente.Rows[0]["TERCERO"].ToString().Trim();
                            dirter = DtAgente.Rows[0]["TER_DIR_DI"].ToString().Trim();

                            if (DtAgente.Rows[0]["TER_DIGVER"].ToString().Trim() == "")
                            {
                                dgvter = CalcularDigitoVerificacion(DtAgente.Rows[0]["TER_DIGVER"].ToString().Trim());
                            }
                            else
                            {
                                dgvter = DtAgente.Rows[0]["TER_DIGVER"].ToString().Trim();
                            }

                        }

                        if (drBL["BL_ORIG"].ToString().Trim() == drBL["BLMASTER"].ToString().Trim())
                        {
                            
                            XmlElement NuevoBL = XmlDoc.CreateElement("pal66");
                            cabmas.AppendChild(NuevoBL);

                            ptobl = drBL["PRT"].ToString().Trim();

                            NuevoBL.SetAttribute("cpt", "1");

                            //string numcod = Drcod["CODIGO"].ToString().Trim();
                            numcod = codigosDIAN[nitem];        //   AQUI ASIGNA LOS CODIGO DE LA DIAN

                            nitem++;

                            NuevoBL.SetAttribute("ideDoc", numcod);

                            //cuentacod++;
                            DataRow Drcod;
                            Drcod = DsCodigos.Tables[0].NewRow();

                            Drcod["CODIGO"] = numcod;
                            Drcod["RESERVADO"] = "S";
                            Drcod["BL_ORIG"] = drBL["BL_ORIG"].ToString().Trim();
                            Drcod["FECHA_RESERVADO"] = DateTime.Now.Date;
                            Drcod["ASIGNADO"] = "S";
                            Drcod["FECHA_SOLICITUD"] = DateTime.Now.Date;
                            Drcod["FECHA_ASIGNADO"] = DateTime.Now.Date;
                            Drcod["NOMBREXML"] = "";
                            DsCodigos.Tables[0].Rows.Add(Drcod);

                            string nitTranp = "";
                            string dvfTranp = "";
                            string codadm = "";
                            string tipoCrg = "";

                            if (cuantos > 2)
                            {
                                NuevoBL.SetAttribute("tdv", "11");
                            }
                            else
                            {
                                NuevoBL.SetAttribute("tdv", "10");
                            }

                            DataSet DsTransp = new DataSet();

                            DsTransp = GenDAO.ConsultQuery(" select * from TRANSPORTADOR_LINEA WHERE PUERTO = '" + drBL["DISCH"].ToString().Trim() + "' AND LINEA = '" + drBL["LINEA"].ToString().Trim() + "'", empresa);
                            if (DsTransp.Tables[0].Rows.Count > 0)
                            {
                                nitTranp = DsTransp.Tables[0].Rows[0]["NIT"].ToString().Trim();
                                dvfTranp = DsTransp.Tables[0].Rows[0]["DIG_VERIF"].ToString().Trim();
                            }


                            DSDet = GenDAO.ConsultQuery("SELECT D.* FROM BL B,DETCARGA D WHERE B.BL_ORIG = '" + drBL["BL_ORIG"].ToString().Trim() + "' and B.BLS=D.BLS", empresa);

                            if (DSDet.Tables[0].Rows.Count > 0)
                            {
                                tipoCrg = DSDet.Tables[0].Rows[0]["FLAG"].ToString().Trim();
                            }

                            DataSet DsAdmon = new DataSet();
                            DsAdmon = GenDAO.ConsultQuery(" select * from CODIGO_ADMINISTRACION WHERE COD_ISO = '" + drBL["DISCH"].ToString().Trim() + "'", empresa);

                            if (DsAdmon.Tables[0].Rows.Count > 0)
                            {
                                codadm = DsAdmon.Tables[0].Rows[0]["CODIGO"].ToString().Trim();
                            }

                            NuevoBL.SetAttribute("cope", "1");
                            NuevoBL.SetAttribute("calo", "1");
                            NuevoBL.SetAttribute("cres", "3");
                            NuevoBL.SetAttribute("cadm", codadm);
                            NuevoBL.SetAttribute("dica", "21");
                            NuevoBL.SetAttribute("cdde", coddpto);
                            NuevoBL.SetAttribute("ccd", codciudad);
                            NuevoBL.SetAttribute("cpa", "CO");
                            NuevoBL.SetAttribute("ndv", drBL["BLMASTER"].ToString().Trim());
                            NuevoBL.SetAttribute("fdv", fechaBL);
                            NuevoBL.SetAttribute("cdhi", cuantos.ToString().Trim());
                            NuevoBL.SetAttribute("mtr", "1");
                            NuevoBL.SetAttribute("doc1", "31");
                            NuevoBL.SetAttribute("nid1", nitTranp);                                    // TRANSPORTADOR
                            NuevoBL.SetAttribute("dv1", dvfTranp);
                            NuevoBL.SetAttribute("doc2", "43");
                            NuevoBL.SetAttribute("raz2", drBL["CLT"].ToString().Trim().ToUpper());         // shipper BL master
                            NuevoBL.SetAttribute("doc3", "31");
                            NuevoBL.SetAttribute("nid3", rgAg["TERCERO"].ToString().Trim());                  // AGENTE DE CARGA
                            NuevoBL.SetAttribute("dv3", rgAg["TER_DIGVER"].ToString().Trim());
                            // NuevoBL.SetAttribute("dir3", dirter;
                            NuevoBL.SetAttribute("cde3", "11");
                            NuevoBL.SetAttribute("ccd3", "001");
                            NuevoBL.SetAttribute("cond", "1");
                            NuevoBL.SetAttribute("rtr", "N");
                            NuevoBL.SetAttribute("tneg", "1");
                            NuevoBL.SetAttribute("tcar", tipoCrg);
                            NuevoBL.SetAttribute("pre", "N");
                            NuevoBL.SetAttribute("vfle", "0");
                            NuevoBL.SetAttribute("ntc", totCn.ToString());
                            NuevoBL.SetAttribute("ntb", totPq.ToString("###"));
                            NuevoBL.SetAttribute("mar", "N/M");
                            NuevoBL.SetAttribute("cmon", "0");
                            NuevoBL.SetAttribute("tpb", totkg.ToString("###.##"));
                            NuevoBL.SetAttribute("tvol", totM3.ToString("###.##"));
                            NuevoBL.SetAttribute("pemb", ptobl.Substring(0, 2));
                            NuevoBL.SetAttribute("lemb", ptobl);

                            if (DSTot.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow rgHijo in DSTot.Tables[0].Rows)
                                {
                                    decimal blkg = 0;
                                    decimal blM3 = 0;
                                    decimal blPq = 0;
                                    string dvr = "";

                                    if(rgHijo["TER_DIGVER"].ToString().Trim() == "")
                                    {
                                        dvr = CalcularDigitoVerificacion(rgHijo["TERCERO"].ToString().Trim());
                                    }
                                    else
                                    {
                                        dvr = rgHijo["TER_DIGVER"].ToString().Trim();
                                    }
                                    blPq = Convert.ToDecimal(rgHijo["PQT"].ToString().Trim());
                                    blkg = Convert.ToDecimal(rgHijo["KG_CNTR"].ToString().Trim());
                                    blM3 = Convert.ToDecimal(rgHijo["M3_CNTR"].ToString().Trim());
                                    

                                    string fechaHj = Convert.ToDateTime(rgHijo["FCB"]).Year.ToString().Trim() + "-" + Convert.ToDateTime(rgHijo["FCB"]).Month.ToString().Trim().PadLeft(2, '0') + "-" + Convert.ToDateTime(rgHijo["FCB"]).Day.ToString().Trim().PadLeft(2, '0');

                                    XmlElement Xnodo = XmlDoc.CreateElement("hijo");

                                    numcod = codigosDIAN[nitem];        // AQUI ASIGNA EL CODIGO DE LA DIAN

                                    nitem++;

                                    Drcod = DsCodigos.Tables[0].NewRow();

                                    Drcod["CODIGO"] = numcod;
                                    Drcod["RESERVADO"] = "S";
                                    Drcod["BL_ORIG"] = rgHijo["BL_ORIG"].ToString().Trim();
                                    Drcod["FECHA_RESERVADO"] = DateTime.Now.Date;
                                    Drcod["ASIGNADO"] = "S";
                                    Drcod["FECHA_SOLICITUD"] = DateTime.Now.Date;
                                    Drcod["FECHA_ASIGNADO"] = DateTime.Now.Date;
                                    Drcod["NOMBREXML"] = "";
                                    DsCodigos.Tables[0].Rows.Add(Drcod);

                                    if (wdispocs != "21")
                                    {
                                        codciudad = DSTot.Tables[0].Rows[0]["CODMNCPIO"].ToString().Trim().Substring(2, 3);
                                        coddpto = DSTot.Tables[0].Rows[0]["CODDPTO"].ToString().Trim();
                                    }

                                    Xnodo.SetAttribute("ideDoc", numcod);
                                    Xnodo.SetAttribute("hdca", wdispocs);
                                    Xnodo.SetAttribute("hdpt", coddpto);
                                    Xnodo.SetAttribute("hciu", codciudad);
                                    Xnodo.SetAttribute("hpa", "CO");

                                    if(wdispocs != "21")
                                    {
                                        Xnodo.SetAttribute("hdep", rgHijo["DEPOSITO"].ToString().Trim());
                                    }

                                    Xnodo.SetAttribute("tdv2", "3");
                                    Xnodo.SetAttribute("hijo", rgHijo["BL_ORIG"].ToString().Trim());
                                    Xnodo.SetAttribute("hfe", fechaHj);
                                    Xnodo.SetAttribute("hdo2", "43");
                                    Xnodo.SetAttribute("hrs2", rgHijo["CLT"].ToString().Trim());
                                    Xnodo.SetAttribute("hdo3", "31");
                                    Xnodo.SetAttribute("hni3", rgHijo["TERCERO"].ToString().Trim());
                                    Xnodo.SetAttribute("hdv3", dvr);
                                    Xnodo.SetAttribute("hcon", "1");
                                    Xnodo.SetAttribute("hrt", "S");
                                    Xnodo.SetAttribute("htn", "1");
                                    Xnodo.SetAttribute("htc", "1");            //  Siempre va 1 en el hijo y en el primer h167 en el tipo de carga
                                    Xnodo.SetAttribute("hpre", "N");
                                    Xnodo.SetAttribute("hvf", "0");
                                    Xnodo.SetAttribute("htco", rgHijo["CAN_CONT"].ToString().Trim());
                                    Xnodo.SetAttribute("htb", blPq.ToString("###").Trim());
                                    Xnodo.SetAttribute("htpb", blkg.ToString("###.##").Trim());
                                    Xnodo.SetAttribute("htvo", blM3.ToString("###.##").Trim());
                                    Xnodo.SetAttribute("hmar", "N/M");
                                    Xnodo.SetAttribute("hmon", "0");
                                    Xnodo.SetAttribute("hcpe", ptobl.Substring(0, 2));
                                    Xnodo.SetAttribute("hcle", ptobl);

                                    NuevoBL.AppendChild(Xnodo);

                                    DataSet DSDetH = new DataSet();
                                    DSDetH = GenDAO.ConsultQuery("SELECT D.* FROM BL B,DETCARGA D WHERE B.BL_ORIG = '" + rgHijo["BL_ORIG"].ToString().Trim() + "' and B.BLS=D.BLS", empresa);

                                    if (totCn > 0)
                                    {

                                        XmlElement XNdhijo = XmlDoc.CreateElement("h167");

                                        XNdhijo.SetAttribute("cont", "1");
                                        XNdhijo.SetAttribute("vpb", blkg.ToString("###.##").Trim());
                                        XNdhijo.SetAttribute("nbul", blPq.ToString("###").Trim());
                                        XNdhijo.SetAttribute("vol1", blM3.ToString("###.##").Trim());
                                        XNdhijo.SetAttribute("nreg", "1");

                                        Xnodo.AppendChild(XNdhijo);

                                        XmlElement XNdHh267 = XmlDoc.CreateElement("h267");

                                        XNdHh267.SetAttribute("grp", "1");
                                        XNdHh267.SetAttribute("bul", blPq.ToString("###").Trim());
                                        XNdHh267.SetAttribute("peso", blkg.ToString("###.##").Trim());
                                        XNdHh267.SetAttribute("vol2", blM3.ToString("###.##").Trim());

                                        XNdhijo.AppendChild(XNdHh267);

                                        XmlElement XNdHitem = XmlDoc.CreateElement("item");

                                        XNdHitem.SetAttribute("item", "1");
                                        XNdHitem.SetAttribute("cemb", DSDetH.Tables[0].Rows[0]["TIPOCARGA"].ToString().Trim());
                                        XNdHitem.SetAttribute("idg", rgHijo["DESCRT"].ToString().Trim());
                                        XNdHitem.SetAttribute("cuf", blPq.ToString("###").Trim());

                                        decimal codpeli = Convert.ToDecimal(DSDetH.Tables[0].Rows[0]["COD_IMO"]);
                                        if (codpeli > 0)
                                        {
                                            XNdHitem.SetAttribute("mpel", "S");
                                            XNdHitem.SetAttribute("ipel", DSDetH.Tables[0].Rows[0]["IMO"].ToString().Trim());
                                            XNdHitem.SetAttribute("ries", codpeli.ToString());
                                        }
                                        else
                                        {
                                            XNdHitem.SetAttribute("mpel", "N");
                                        }

                                        XNdHh267.AppendChild(XNdHitem);         // Adiciona el item


                                        if (DSDetH.Tables[0].Rows.Count > 0)
                                        {
                                            foreach (DataRow rgh in DSDetH.Tables[0].Rows)
                                            {

                                                XmlElement XNdHCntr = XmlDoc.CreateElement("contenedor");

                                                XNdHCntr.SetAttribute("contp", rgh["IDEN"].ToString().Trim());

                                                XNdhijo.AppendChild(XNdHCntr);
                                            }
                                        }
                                    }

                                }

                                foreach (DataRow rgCntr in DSDet.Tables[0].Rows)
                                {

                                    XmlElement XNdh167 = XmlDoc.CreateElement("h167");

                                    decimal blkg = 0;
                                    decimal blM3 = 0;
                                    decimal blPq = 0;

                                    blPq = Convert.ToDecimal(rgCntr["PQT"].ToString().Trim());
                                    blkg = Convert.ToDecimal(rgCntr["GRW"].ToString().Trim());
                                    blM3 = Convert.ToDecimal(rgCntr["MSM"].ToString().Trim());


                                    XNdh167.SetAttribute("cont", "2");
                                    XNdh167.SetAttribute("vpb", blkg.ToString("###.##").Trim());
                                    XNdh167.SetAttribute("nbul", blPq.ToString("###").Trim());
                                    XNdh167.SetAttribute("vol1", blM3.ToString("###.##").Trim());
                                    XNdh167.SetAttribute("nreg", "1");
                                    XNdh167.SetAttribute("tun", "2");
                                    XNdh167.SetAttribute("idu", rgCntr["IDEN"].ToString().Trim());
                                    XNdh167.SetAttribute("tam", rgCntr["TAMANO"].ToString().Trim());
                                    XNdh167.SetAttribute("teq", rgCntr["TYPO"].ToString().Trim());
                                    XNdh167.SetAttribute("npr", rgCntr["SELLO"].ToString().Trim());

                                    NuevoBL.AppendChild(XNdh167);

                                    XmlElement XNdh267 = XmlDoc.CreateElement("h267");

                                    XNdh267.SetAttribute("grp", "1");
                                    XNdh267.SetAttribute("bul", blPq.ToString("###").Trim());
                                    XNdh267.SetAttribute("peso", blkg.ToString("###.##").Trim());
                                    XNdh267.SetAttribute("vol2", blM3.ToString("###.##").Trim());

                                    XNdh167.AppendChild(XNdh267);

                                    XmlElement XNditem = XmlDoc.CreateElement("item");

                                    XNditem.SetAttribute("item", "1");

                                    decimal codpeli = Convert.ToDecimal(rgCntr["COD_IMO"]);
                                    if (codpeli > 0)
                                    {
                                        XNditem.SetAttribute("mpel", "S");
                                        XNditem.SetAttribute("ipel", rgCntr["IMO"].ToString().Trim());
                                        XNditem.SetAttribute("ries", codpeli.ToString());
                                    }
                                    else
                                    {
                                        XNditem.SetAttribute("mpel", "N");
                                    }
                                    XNditem.SetAttribute("cemb", rgCntr["TIPOCARGA"].ToString().Trim());
                                    XNditem.SetAttribute("idg", rgCntr["DCP"].ToString().Trim());

                                    XNdh267.AppendChild(XNditem);

                                }
                            }

                        }
                    }


                    wnombrefile = "Dmuisca_010116607" + DateTime.Now.Year.ToString() + secArchivo.ToString().Trim().PadLeft(8,'0');
                    string ruta = rutaAGuardar + wnombrefile + @".XML";
                    XmlDoc.Save(ruta);

                    foreach (DataRow rsv in DsCodigos.Tables[0].Rows)
                    {
                        rsv["NOMBREXML"] = wnombrefile;
                    }

                    //DataRow[] wreservados = DsCodigos.Tables[0].Select("RESERVADO = 'S'", "");
                    //if(wreservados.Length > 0)
                    //{

                    using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[empresa + "Connection"].ConnectionString))
                        {
                            
                            string sqlUpdateCommand = "INSERT INTO ARCHIVOS_XMLDIAN VALUES('" + wnombrefile + "','I'," + secArchivo.ToString().Trim() + ",GETDATE(),'ARCHIVO XML','" + wwppto + "')";

                            SqlCommand Sqlcommand = new SqlCommand(sqlUpdateCommand, connection);
                            Sqlcommand.Connection.Open();
                            Sqlcommand.ExecuteNonQuery();
                            Sqlcommand.Connection.Close();
                            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection.ConnectionString, SqlBulkCopyOptions.Default))
                            {
                                bulkCopy.DestinationTableName = "CODIGOS_DIAN_RSV";
                                bulkCopy.WriteToServer(DsCodigos.Tables[0]);
                            }
                        }

                    //}

                    //  ******************** Envia el archivo a ala maquina del cliente para descargar  *****************
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.ContentType = "xml";
                    HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment; filename=" + wnombrefile + ".XML");
                    HttpContext.Current.Response.TransmitFile(ruta);
                    HttpContext.Current.Response.End();
                    //  ******************** FIN Envia el archivo a ala maquina del cliente para descargar  *****************

                    return wnombrefile;
                }
                else
                {
                    return "ERROR";
                }
            }
            else
            {
                return "ERROR";
            }
        }
        private string CalcularDigitoVerificacion(string nit)
        {
            var digitos = new byte[9];
            for (int i = 0; i < nit.Length; i++)
            {
                if (!char.IsDigit(nit[i]))
                {
                    return 0.ToString();
                }
                digitos[i] = byte.Parse(nit[i].ToString());
            }
            var v = 41 * digitos[0] +
                    37 * digitos[1] +
                    29 * digitos[2] +
                    23 * digitos[3] +
                    19 * digitos[4] +
                    17 * digitos[5] +
                    13 * digitos[6] +
                    7 * digitos[7] +
                    3 * digitos[8];
            v = v % 11;
            if (v >= 2)
                v = 11 - v;

            return v.ToString();
        }
    }
}