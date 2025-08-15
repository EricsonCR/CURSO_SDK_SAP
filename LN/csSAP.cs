using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using BE;
using SAPbobsCOM;
using Frame;

namespace LN
{
    public class csSAP
    {
        public static Company oCompany;
        public static int iRet;
        public static int iErrCod;
        public static string sErrMsg;

        public static bool LoginSAP(csCompanny objCompanny)
        {
            try
            {
                if (oCompany == null || !oCompany.Connected)
                {
                    oCompany = new Company();
                    oCompany.Server = objCompanny.ServerBD;
                    oCompany.DbUserName = objCompanny.UserBD;
                    oCompany.DbPassword = objCompanny.PassBD;
                    if (objCompanny.ServerLicense != "") oCompany.LicenseServer = objCompanny.ServerLicense;
                    oCompany.CompanyDB = objCompanny.NameBD;
                    oCompany.UserName = objCompanny.UserSAP;
                    oCompany.Password = objCompanny.PassSAP;
                    switch (objCompanny.ServerType)
                    {
                        case 1:
                            oCompany.DbServerType = BoDataServerTypes.dst_MSSQL2014;
                            break;
                        default: break;
                    }
                    oCompany.language = BoSuppLangs.ln_Spanish_La;
                    iRet = oCompany.Connect();
                    if (iRet == 0)
                        return true;
                    else
                    {
                        oCompany.GetLastError(out iErrCod, out sErrMsg);
                        throw new Exception(String.Concat(iErrCod.ToString(), ": ", sErrMsg));
                    }
                }
                else
                {
                    return true;
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        public static bool AddItems(csOITM objOITM, ref bool bExiste)
        {
            SAPbobsCOM.Items oItems = oCompany.GetBusinessObject(BoObjectTypes.oItems);
            try
            {
                bExiste = oItems.GetByKey(objOITM.ItemCode);

                oItems.ItemCode = objOITM.ItemCode;
                oItems.ItemName = objOITM.ItemName;
                oItems.ItemsGroupCode = objOITM.ItemGroupCode;
                oItems.Manufacturer = objOITM.ItemFabricante;

                oItems.InventoryItem = objOITM.ItemInventory == 1 ? BoYesNoEnum.tYES : BoYesNoEnum.tNO;
                oItems.SalesItem = objOITM.ItemSales == 1 ? BoYesNoEnum.tYES : BoYesNoEnum.tNO;
                oItems.PurchaseItem = objOITM.ItemPurchase == 1 ? BoYesNoEnum.tYES : BoYesNoEnum.tNO;

                //oItems.UserFields.Fields.Item("").Value = objOITM.U_PRUEBA;
                iRet = bExiste ? oItems.Update() : oItems.Add();
                if (iRet == 0) return true;
                else
                {
                    oCompany.GetLastError(out iErrCod, out sErrMsg);
                    throw new Exception(String.Concat(iErrCod.ToString(), ": ", sErrMsg));
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Globals.Release(oItems);
            }
        }

        public static bool GetItems(ref csOITM objOITM)
        {
            SAPbobsCOM.Items oItems = oCompany.GetBusinessObject(BoObjectTypes.oItems);
            try
            {
                if (oItems.GetByKey(objOITM.ItemCode))
                {
                    objOITM.ItemCode = oItems.ItemCode;
                    objOITM.ItemName = oItems.ItemName;
                    objOITM.ItemGroupCode = oItems.ItemsGroupCode;
                    objOITM.ItemFabricante = oItems.Manufacturer;
                    objOITM.ItemInventory = oItems.InventoryItem == BoYesNoEnum.tYES ? 1 : 0;
                    objOITM.ItemSales = oItems.SalesItem == BoYesNoEnum.tYES ? 1 : 0;
                    objOITM.ItemPurchase = oItems.PurchaseItem == BoYesNoEnum.tYES ? 1 : 0;
                    return true;
                }
                else
                {
                    throw new Exception("Articulo no existe en SAP");
                }
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                Globals.Release(oItems);
            }
        }

        public static bool RemoveItems(string ItemCode)
        {
            SAPbobsCOM.Items oItems = oCompany.GetBusinessObject(BoObjectTypes.oItems);
            try
            {
                if (oItems.GetByKey(ItemCode))
                {
                    iRet = oItems.Remove();
                    if (iRet == 0) return true;
                    else
                    {
                        oCompany.GetLastError(out iErrCod, out sErrMsg);
                        throw new Exception(String.Concat(iErrCod.ToString(), ": ", sErrMsg));
                    }
                }
                else { throw new Exception("Articulo no existe en SAP"); }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Globals.Release(oItems);
            }
        }

        public static bool AddBusinessPartners(csOCRD objOCRD, ref bool bExiste)
        {
            SAPbobsCOM.BusinessPartners oBP = oCompany.GetBusinessObject(BoObjectTypes.oBusinessPartners);
            try
            {
                bExiste = oBP.GetByKey(objOCRD.CardCode);
                oBP.CardCode = objOCRD.CardCode;
                oBP.CardName = objOCRD.CardName;
                oBP.CardType = objOCRD.CardType == "C" ? BoCardTypes.cCustomer : objOCRD.CardType == "S" ? BoCardTypes.cSupplier : BoCardTypes.cLid;
                oBP.FederalTaxID = objOCRD.FederalTaxID;
                oBP.DebitorAccount = "42120011";
                oBP.GroupCode = Int32.Parse(objOCRD.GroupCode.ToString());
                //campo Usuario
                //oBP.UserFields.Fields.Item("").Value = "prueba1";
                int iContAddress = 0;
                foreach (csCRD1 objCRD1 in objOCRD.BPAddresses)
                {
                    bool bExisteDir = false;

                    for (int i = 0; i < oBP.Addresses.Count; i++)
                    {
                        oBP.Addresses.SetCurrentLine(i);
                        if (oBP.Addresses.AddressName == objCRD1.AddressName)
                        {
                            //si se cumple significa que la dirección existe y la debo actualizar
                            oBP.Addresses.AddressName = objCRD1.AddressName;
                            oBP.Addresses.AddressName2 = objCRD1.AddressName2;
                            oBP.Addresses.Street = objCRD1.Street;
                            oBP.Addresses.Block = objCRD1.Block;
                            oBP.Addresses.ZipCode = objCRD1.ZipCode;
                            oBP.Addresses.City = objCRD1.City;
                            oBP.Addresses.County = objCRD1.Country;
                            if (objCRD1.County != null && objCRD1.County != "") oBP.Addresses.Country = objCRD1.Country;
                            oBP.Addresses.AddressType = objCRD1.AddressType == "B" ? BoAddressType.bo_BillTo : BoAddressType.bo_ShipTo;
                            //campo usuario
                            //oBP.Addresses.UserFields.Fields.Item("").Value = "";
                            bExisteDir = true;
                            break;
                        }
                        if (oBP.Addresses.AddressName != "") iContAddress++;
                    }
                    if (!bExisteDir)
                    {
                        if (iContAddress > 0) oBP.Addresses.Add();
                        oBP.Addresses.AddressName = objCRD1.AddressName;
                        oBP.Addresses.AddressName2 = objCRD1.AddressName2;
                        oBP.Addresses.Street = objCRD1.Street;
                        oBP.Addresses.Block = objCRD1.Block;
                        oBP.Addresses.ZipCode = objCRD1.ZipCode;
                        oBP.Addresses.City = objCRD1.City;
                        oBP.Addresses.County = objCRD1.Country;
                        if (objCRD1.County != null && objCRD1.County != "") oBP.Addresses.Country = objCRD1.Country;
                        oBP.Addresses.AddressType = objCRD1.AddressType == "B" ? BoAddressType.bo_BillTo : BoAddressType.bo_ShipTo;
                        //campo usuario
                        //oBP.Addresses.UserFields.Fields.Item("").Value = "";
                        iContAddress++;
                    }

                }
                int iContContact = 0;
                foreach (csOCPR objOCPR in objOCRD.ContactEmployees)
                {
                    bool bExisteCont = false;
                    for (int i = 0; i < oBP.ContactEmployees.Count; i++)
                    {
                        oBP.ContactEmployees.SetCurrentLine(i);
                        if (oBP.ContactEmployees.Name == objOCPR.Name)
                        {
                            oBP.ContactEmployees.Name = objOCPR.FirstName;
                            oBP.ContactEmployees.MiddleName = objOCPR.MiddleName;
                            oBP.ContactEmployees.LastName = objOCPR.LastName;
                            oBP.ContactEmployees.Position = objOCPR.Position;
                            oBP.ContactEmployees.Address = objOCPR.Address;
                            oBP.ContactEmployees.Phone1 = objOCPR.Phone1;
                            oBP.ContactEmployees.Phone2 = objOCPR.Phone2;
                            oBP.ContactEmployees.MobilePhone = objOCPR.MobilePhone;
                            //campo usuario
                            //oBP.ContactEmployees.UserFields.Fields.Item("").Value="";
                            bExisteCont = true;
                        }
                        if (oBP.ContactEmployees.Name != "") iContContact++;
                    }
                    if (!bExisteCont)
                    {
                        if (iContContact > 0) oBP.ContactEmployees.Add();
                        oBP.ContactEmployees.Name = objOCPR.FirstName;
                        oBP.ContactEmployees.MiddleName = objOCPR.MiddleName;
                        oBP.ContactEmployees.LastName = objOCPR.LastName;
                        oBP.ContactEmployees.Position = objOCPR.Position;
                        oBP.ContactEmployees.Address = objOCPR.Address;
                        oBP.ContactEmployees.Phone1 = objOCPR.Phone1;
                        oBP.ContactEmployees.Phone2 = objOCPR.Phone2;
                        oBP.ContactEmployees.MobilePhone = objOCPR.MobilePhone;
                        //campo usuario
                        //oBP.ContactEmployees.UserFields.Fields.Item("").Value="";
                        iContContact++;
                    }

                }
                iRet = bExiste ? oBP.Update() : oBP.Add();
                if (iRet == 0) return true;
                else
                {
                    oCompany.GetLastError(out iErrCod, out sErrMsg);
                    throw new Exception(String.Concat(iErrCod.ToString(), ": ", sErrMsg));
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                Globals.Release(oBP);

            }
        }
        public static bool AddJournalEntry(csOJDT objOJDT, ref string sTrasnsID)
        {
            JournalEntries oJE = oCompany.GetBusinessObject(BoObjectTypes.oJournalEntries);

            try
            {
                oJE.ReferenceDate = Globals.GetFecha(objOJDT.ReferenceDate);
                oJE.TaxDate = Globals.GetFecha(objOJDT.TaxDate);
                oJE.DueDate = Globals.GetFecha(objOJDT.DueDate);
                oJE.Memo = objOJDT.Memo;

                foreach (csJDT1 objJDT1 in objOJDT.JournalEntryLines)
                {
                    if (objJDT1.BPLID != null && objJDT1.BPLID != 0) oJE.Lines.BPLID = Int32.Parse(objJDT1.BPLID.ToString());
                    if (objJDT1.AccountCode != null && objJDT1.AccountCode != "") oJE.Lines.AccountCode = objJDT1.AccountCode;
                    if (objJDT1.ShortName != null && objJDT1.ShortName != "") oJE.Lines.ShortName = objJDT1.ShortName;
                    if (objJDT1.Debit != null && objJDT1.Debit != 0) oJE.Lines.Debit = Double.Parse(objJDT1.Debit.ToString());
                    if (objJDT1.Credit != null && objJDT1.Credit != 0) oJE.Lines.Credit = Double.Parse(objJDT1.Credit.ToString());
                    if (objJDT1.FCDebit != null && objJDT1.FCDebit != 0) oJE.Lines.FCDebit = Double.Parse(objJDT1.FCDebit.ToString());
                    if (objJDT1.FCCredit != null && objJDT1.FCCredit != 0) oJE.Lines.FCCredit = Double.Parse(objJDT1.FCCredit.ToString());
                    if (objJDT1.FCCurrency != null && objJDT1.FCCurrency != "") oJE.Lines.FCCurrency = objJDT1.FCCurrency;
                    if (objJDT1.LineMemo != null && objJDT1.LineMemo != "") oJE.Lines.LineMemo = objJDT1.LineMemo;
                    if (objJDT1.Project != null && objJDT1.Project != "") oJE.Lines.ProjectCode = objJDT1.Project;
                    if (objJDT1.CostingCode != null && objJDT1.CostingCode != "") oJE.Lines.CostingCode = objJDT1.CostingCode;
                    if (objJDT1.CostingCode2 != null && objJDT1.CostingCode2 != "") oJE.Lines.CostingCode2 = objJDT1.CostingCode2;
                    if (objJDT1.CostingCode3 != null && objJDT1.CostingCode3 != "") oJE.Lines.CostingCode3 = objJDT1.CostingCode3;
                    if (objJDT1.CostingCode4 != null && objJDT1.CostingCode4 != "") oJE.Lines.CostingCode4 = objJDT1.CostingCode4;
                    if (objJDT1.CostingCode5 != null && objJDT1.CostingCode5 != "") oJE.Lines.CostingCode5 = objJDT1.CostingCode5;
                    oJE.Lines.Add();
                }
                iRet = oJE.Add();
                if (iRet == 0)
                {
                    sTrasnsID = oCompany.GetNewObjectKey();
                    return true;
                }
                else
                {
                    oCompany.GetLastError(out iErrCod, out sErrMsg);
                    throw new Exception(String.Concat(iErrCod.ToString(), ": ", sErrMsg));

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                Globals.Release(oJE);
            }

        }

        public static bool CancelJournalEntry(string sTransIdBase, ref string sCancelTransId)
        {
            SAPbobsCOM.JournalEntries oJE = oCompany.GetBusinessObject(BoObjectTypes.oJournalEntries);
            try
            {
                if (oJE.GetByKey(Int32.Parse(sTransIdBase)))
                {
                    iRet = oJE.Cancel();
                    if (iRet == 0)
                    {
                        sCancelTransId = oCompany.GetNewObjectKey();
                        return true;
                    }
                    else
                    {
                        oCompany.GetLastError(out iErrCod, out sErrMsg);
                        throw new Exception(String.Concat(iErrCod.ToString(), ": ", sErrMsg));
                    }
                }
                else
                {
                    throw new Exception("Registro no existe en SAP");
                }

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                Globals.Release(oJE);
            }
        }
    }
}
