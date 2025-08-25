using Bashkent_Api.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Windows;
using UnityObjects;
using static Bashkent_Api.Models.ResponseModel;

namespace Bashkent_Api
{
    public class LogoProsesleri
    {

        public static UnityApplication UnityApp = new UnityApplication();
        

        public static string LogoYoxlama()
        {
            // Logo-a daxil olmaq ucun web.config-den gelir:
            String FirmNr = System.Configuration.ConfigurationManager.AppSettings["company"]; // Logo firma nomresi.
            String UserName = System.Configuration.ConfigurationManager.AppSettings["user"]; // logo user adi
            String UserPass = System.Configuration.ConfigurationManager.AppSettings["pas"]; // logo password hisse
            String son = "";


            if (UnityApp.Connected == true)
            {
                son = "OK";
            }
            else
            {
                if (UnityApp.Login(UserName, UserPass, Convert.ToInt16(FirmNr)))
                {
                    son = "OK";
                }
                else
                {
                    son = UnityApp.GetLastError().ToString() + ":" + UnityApp.GetLastErrorString().ToString();
                }
            }

            return son;
        }


        public static ResponseModel LogoyaAtma(SalesInvoicesModel sifarish)
        {
            var response = new ResponseModel
            {
                ErrorList = new List<ResponseModel.Items>(),
                Success = 0,
                Error = 0
            };

            string yoxlamaNeticesi = LogoYoxlama();
            if (yoxlamaNeticesi != "OK")
            {
                response.Error++;
                response.ErrorList.Add(new ResponseModel.Items
                {
                    item_code = "LOGO",
                    Error_result = yoxlamaNeticesi
                });

                return response;
            }

            using (var db = new BASKENTEntities())
            {
                var ishyeri = db.BT_PM_ISHYERI_CARI_BAQLANTISI
                               .FirstOrDefault(m => m.ISH_YERI_NO == sifarish.SOURCE_WH);

                if (ishyeri == null)
                {
                    response.Error++;
                    response.ErrorList.Add(new ResponseModel.Items
                    {
                        item_code = sifarish.SOURCE_WH.ToString(),
                        Error_result = "İş yeri tapılmadı"
                    });

                    // Sonda Error olan hisseni error_log.txt Log faylina yaziriq:
                    Logger.Log($"ISH_YERI_NO: {sifarish.SOURCE_WH} | ERROR: İş yeri tapılmadı");

                    return response;
                }

                foreach (var item in sifarish.Transactions.Items)
                {
                    UnityObjects.Data invoice = UnityApp.NewDataObject(UnityObjects.DataObjectType.doSalesInvoice);
                    invoice.New();

                    try
                    {
                        invoice.DataFields.FieldByName("TYPE").Value = 7;
                        invoice.DataFields.FieldByName("NUMBER").Value = "~";
                        invoice.DataFields.FieldByName("DATE").Value = DateTime.Now;
                        invoice.DataFields.FieldByName("AUXIL_CODE").Value = sifarish.AUXIL_CODE;
                        invoice.DataFields.FieldByName("ARP_CODE").Value = ishyeri.CARI_KODU;
                        invoice.DataFields.FieldByName("GL_CODE").Value = ishyeri.CARI_KODU;

                        UnityObjects.Lines transactions_lines = invoice.DataFields.FieldByName("TRANSACTIONS").Lines;
                        transactions_lines.AppendLine();

                        transactions_lines[transactions_lines.Count - 1].FieldByName("TYPE").Value = 7;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("MASTER_CODE").Value = item.MASTER_CODE;
                        /*transactions_lines[transactions_lines.Count - 1].FieldByName("SOURCEINDEX").Value = item.SOURCEINDEX;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("SOURCECOSTGRP").Value = item.SOURCECOSTGRP;*/
                        transactions_lines[transactions_lines.Count - 1].FieldByName("QUANTITY").Value = item.QUANTITY;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("PRICE").Value = item.PRICE;
                        /*transactions_lines[transactions_lines.Count - 1].FieldByName("UNIT_CODE").Value = item.UNIT_CODE;*/

                        if (invoice.Post())
                        {
                            response.Success++;
                        }
                        else
                        {
                            string errorText = "";

                            if (invoice.ErrorCode != 0)
                            {
                                errorText = $"DBError({invoice.ErrorCode}) - {invoice.ErrorDesc} - {invoice.DBErrorDesc}";
                            }
                            else if (invoice.ValidateErrors.Count > 0)
                            {
                                for (int s = 0; s < invoice.ValidateErrors.Count; s++)
                                {
                                    errorText += $"(ID: {invoice.ValidateErrors[s].ID}) - {invoice.ValidateErrors[s].Error}; ";
                                }
                            }

                            response.Error++;
                            response.ErrorList.Add(new ResponseModel.Items
                            {
                                item_code = item.MASTER_CODE,
                                Error_result = errorText
                            });

                            // Sonda Error olan hisseni App_Data papqasinda olan error_log.txt Log faylina yaziriq:
                            Logger.Log($"MASTER_CODE: {item.MASTER_CODE} | ERROR: {errorText}");
                        }
                    }
                    catch (Exception ex)
                    {
                        response.Error++;
                        response.ErrorList.Add(new ResponseModel.Items
                        {
                            item_code = item.MASTER_CODE,
                            Error_result = $"Exception: {ex.Message}"
                        });
                    }
                }

                return response;
            }
        }

        public static ResponseModel LogoyaIstahsalAtma(int anbarkodu, int miqdar, string itemcode)
        {
            var response = new ResponseModel
            {
                ErrorList = new List<ResponseModel.Items>(),
                Success = 0,
                Error = 0
            };

            string yoxlamaNeticesi = LogoYoxlama();
            if (yoxlamaNeticesi != "OK")
            {
                response.Error++;
                response.ErrorList.Add(new ResponseModel.Items
                {
                    item_code = "LOGO",
                    Error_result = yoxlamaNeticesi
                });

                return response;
            }

            using (var db = new BASKENTEntities())
            {
                var reseptler = db.BT_PM_RESEPTLER(anbarkodu, miqdar, itemcode).ToList();

                if (reseptler == null)
                {
                    response.Error++;
                    response.ErrorList.Add(new ResponseModel.Items
                    {
                        item_code = itemcode,
                        Error_result = "İş yeri tapılmadı"
                    });

                    // Sonda Error olan hisseni error_log.txt Log faylina yaziriq:
                    //Logger.Log($"ISH_YERI_NO: {sifarish.SOURCE_WH} | ERROR: İş yeri tapılmadı");

                    return response;
                }

                UnityObjects.Data oproduc = UnityApp.NewDataObject(UnityObjects.DataObjectType.doQProduction);

                oproduc.New();

                try
                {
                    oproduc.DataFields.FieldByName("FICHENO").Value = "3048"; // burada sonuncu ficheno goturub ustune bir gelecek.                        
                    oproduc.DataFields.FieldByName("DATE").Value = DateTime.Now;
                    oproduc.DataFields.FieldByName("FTIME").Value = "16777216"; 
                    oproduc.DataFields.FieldByName("CAPIBLOCK_CREADEDDATE").Value = DateTime.Now;
                    oproduc.DataFields.FieldByName("ITEM_CODE").Value = itemcode;
                    oproduc.DataFields.FieldByName("UEDIT").Value = reseptler.FirstOrDefault().VAHID_MEHSUL;
                    oproduc.DataFields.FieldByName("UUNIT").Value = reseptler.FirstOrDefault().VAHID_MEHSUL;
                    oproduc.DataFields.FieldByName("AMOUNT").Value = miqdar;
                    oproduc.DataFields.FieldByName("SOURCEINDEX").Value = anbarkodu; 
                    oproduc.DataFields.FieldByName("PRODTYPE").Value = 1; 

                    UnityObjects.Lines transactions_lines = oproduc.DataFields.FieldByName("TRANSACTIONS").Lines;

                    int index = 1;
                    foreach (var item in reseptler)
                    {
                        transactions_lines.AppendLine();

                        transactions_lines[transactions_lines.Count - 1].FieldByName("AMNT").Value = item.MIGDAR;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("LINENO").Value = index++;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("SOURCEINDEX").Value = anbarkodu;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("UOMREF").Value = item.UOMREF_MEHSUL;
                        //transactions_lines[transactions_lines.Count - 1].FieldByName("CARDTYPE").Value = 10;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("SCODE").Value = item.XAMMAL_KODU;
                        //transactions_lines[transactions_lines.Count - 1].FieldByName("SDEF").Value = UN 1;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("UEDIT").Value = item.VAHID_XAMMAL;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("UUNIT").Value = "003,INSAAT";
                    }
                    

                    if (oproduc.Post())
                    {
                        response.Success++;
                    }
                    else
                    {
                        string errorText = "";

                        if (oproduc.ErrorCode != 0)
                        {
                            errorText = $"DBError({oproduc.ErrorCode}) - {oproduc.ErrorDesc} - {oproduc.DBErrorDesc}";
                        }
                        else if (oproduc.ValidateErrors.Count > 0)
                        {
                            for (int s = 0; s < oproduc.ValidateErrors.Count; s++)
                            {
                                errorText += $"(ID: {oproduc.ValidateErrors[s].ID}) - {oproduc.ValidateErrors[s].Error}; ";
                            }
                        }

                        response.Error++;
                        response.ErrorList.Add(new ResponseModel.Items
                        {
                            item_code = itemcode,
                            Error_result = errorText
                        });

                        // Sonda Error olan hisseni error_log.txt Log faylina yaziriq:
                        Logger.Log($"MASTER_CODE: {itemcode} | ERROR: {errorText}");
                    }
                }
                catch (Exception ex)
                {
                    response.Error++;
                    response.ErrorList.Add(new ResponseModel.Items
                    {
                        item_code = itemcode,
                        Error_result = $"Exception: {ex.Message}"
                    });
                }

                

                return response;
            }
        }

        // Errorlari Log-a atmaq ucun:
        public static class Logger
        {
            private static readonly string logPath = HttpContext.Current.Server.MapPath("~/App_Data/error_log.txt");

            public static void Log(string message)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(logPath, true))
                    {
                        writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
                    }
                }
                catch (Exception ex)
                {
                    // Əgər loglama da uğursuz olarsa, bura alternativ tədbir yaza bilərsən (optional)
                }
            }
        }


        /*public static JsonResult LogoyaAtma(SalesInvoicesModel sifarish)
        {

            string yoxlamaNeticesi = LogoYoxlama();
            if (yoxlamaNeticesi == "OK")
            {
                string result = "";
                using (var db = new BASKENTEntities())
                {
                    var ishyeri = db.BT_PM_ISHYERI_CARI_BAQLANTISI.FirstOrDefault(m => m.ISH_YERI_NO == sifarish.SOURCE_WH);

                    var response = new ResponseModel();
                    response.ErrorList = new List<ResponseModel.Items>();


                    foreach (var item in sifarish.Transactions.Items)
                    {

                        // Logo-un saytindan xml-i C# codlara convert etmek ucun bu saytdan etmek lazimdir: https://kodcu.logo.com.tr/KodcuAnasayfa.aspx

                        UnityObjects.Data invoice = UnityApp.NewDataObject(UnityObjects.DataObjectType.doSalesInvoice);
                        invoice.New();

                        invoice.DataFields.FieldByName("TYPE").Value = 7;
                        invoice.DataFields.FieldByName("NUMBER").Value = "~";
                        invoice.DataFields.FieldByName("DATE").Value = DateTime.Now;// Ferib.b verdiyi Taksit Tarixi
                        invoice.DataFields.FieldByName("AUXIL_CODE").Value = sifarish.AUXIL_CODE;

                        invoice.DataFields.FieldByName("ARP_CODE").Value = ishyeri.CARI_KODU; // Mushteri kodu tam formada verilsin
                        invoice.DataFields.FieldByName("GL_CODE").Value = ishyeri.CARI_KODU; // Mushteri kodu tam formada verilsin

                        *//*invoice.DataFields.FieldByName("VAT_RATE").Value = VAT_RATE;*//* // Bu liste elave olunsunki EDV olsun ya olmasin
                                                                                         //invoice.DataFields.FieldByName("TOTAL_NET").Value = 200;
                                                                                         //invoice.DataFields.FieldByName("PAYMENT_CODE").Value = "AYLIQ";

                        UnityObjects.Lines transactions_lines = invoice.DataFields.FieldByName("TRANSACTIONS").Lines;
                        transactions_lines.AppendLine();

                        transactions_lines[transactions_lines.Count - 1].FieldByName("TYPE").Value = 7;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("MASTER_CODE").Value = item.MASTER_CODE;// cari hesab kodu ve adi lazimdir
                        transactions_lines[transactions_lines.Count - 1].FieldByName("SOURCEINDEX").Value = item.SOURCEINDEX;
                        transactions_lines[transactions_lines.Count - 1].FieldByName("SOURCECOSTGRP").Value = item.SOURCECOSTGRP;

                        transactions_lines[transactions_lines.Count - 1].FieldByName("QUANTITY").Value = item.QUANTITY; // Ferid bey verecek
                        transactions_lines[transactions_lines.Count - 1].FieldByName("PRICE").Value = item.PRICE;

                        transactions_lines[transactions_lines.Count - 1].FieldByName("UNIT_CODE").Value = item.UNIT_CODE;


                        if (invoice.Post() == true)
                        {
                            //MessageBox.Show("POST OK !");
                            response.Success++;
                            result = "POST OK !";
                        }
                        else
                        {
                            if (invoice.ErrorCode != 0)
                            {

                                // MessageBox.Show("DBError(" + invoice.ErrorCode.ToString() + ")-" + invoice.ErrorDesc + invoice.DBErrorDesc);
                                result = "DBError(" + invoice.ErrorCode.ToString() + ")-" + invoice.ErrorDesc + invoice.DBErrorDesc;

                                response.Error++;
                                response.ErrorList.Add(new ResponseModel.Items
                                {
                                    item_code = item.MASTER_CODE,
                                    Error_result = result
                                });
                            }
                            else if (invoice.ValidateErrors.Count > 0)
                            {
                                result = "XML ErrorList:";
                                for (int s = 0; s < invoice.ValidateErrors.Count; s++)
                                {
                                    result += "(" + invoice.ValidateErrors[s].ID.ToString() + ") - " + invoice.ValidateErrors[s].Error;
                                }

                                response.Error++;
                                response.ErrorList.Add(new ResponseModel.Items
                                {
                                    item_code = item.MASTER_CODE,
                                    Error_result = result
                                });


                                // MessageBox.Show(result);
                            }


                        }

                    }

                    return Json(response, JsonRequestBehavior.AllowGet);

                }

                return result;
            }
            else
            {
                return yoxlamaNeticesi;
            }

        }*/

    }
}