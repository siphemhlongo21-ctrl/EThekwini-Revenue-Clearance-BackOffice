using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RCS_BackOffice.Models
{
    public class ApplicationDetailsModel
    {
        public Info info { get; set; }
    }
    public class Transfer
    {
        public string trans_info_id { get; set; }
        public string propertyType { get; set; }
        public string transferType { get; set; }
        public string ratesNumber { get; set; }
        public string sellingPrice { get; set; }
        public string propertyKey { get; set; }
        public string organOfState { get; set; }
        public object dateOfFinal { get; set; }
        public object newSubConfirm { get; set; }
        public object consolidation { get; set; }
        public object Division_dec { get; set; }
        public object Portion_dec { get; set; }
        public object deeds_info { get; set; }
        public object executorName { get; set; }
        public object executorID { get; set; }
        public object executorCell { get; set; }
        public object executorEmail { get; set; }
        public object executorDeceased { get; set; }
        public object executorDeceasedID { get; set; }
        public object followOnLinked { get; set; }
        public string erfDescription { get; set; }
        public string extent { get; set; }
        public string category { get; set; }
        public object Real_Rights { get; set; }
        public object Exclusive_UserArea { get; set; }
        public string physicalAddress { get; set; }
        public object realRightConfirm { get; set; }
        public object schemeName { get; set; }
        public object originalSsNo { get; set; }
        public object newSsNo { get; set; }
        public object realRightDescription { get; set; }
        public object deedsTown { get; set; }
        public string propertyOwnerConfirm { get; set; }
        public string AppNumber { get; set; }
        public string Property_info { get; set; }
        public string rate_numEntered { get; set; }
        public string sub_AgentData { get; set; }
        public string App_Status { get; set; }
        public string firm_owner { get; set; }
        public object con_Com { get; set; }
        public DateTime saleDate { get; set; }
        public string VolumeNumber { get; set; }
        public string useCode { get; set; }
    }

    public class Purchaser
    {
        public string id_ofPur { get; set; }
        public string Pur_Type { get; set; }
        public string Pur_Gender { get; set; }
        public string Pur_Title { get; set; }
        public string Pur_Marital { get; set; }
        public string Pur_Initial { get; set; }
        public string Pur_First { get; set; }
        public string Pur_Last { get; set; }
        public string Pur_ID_Num { get; set; }
        public DateTime Pur_DOB { get; set; }
        public string Pur_Age { get; set; }
        public object Pur_Passport { get; set; }
        public object Pur_Country_OI { get; set; }
        public string Pur_Nationality { get; set; }
        public object Pur_Date_Expiry { get; set; }
        public string Pur_Res_Status { get; set; }
        public string Pur_Cell { get; set; }
        public object Pur_Home { get; set; }
        public object Pur_Work { get; set; }
        public string Pur_Email { get; set; }
        public object JuristicType { get; set; }
        public object DeemedName { get; set; }
        public object DeemedID { get; set; }
        public object DeemedTradName { get; set; }
        public object Res_Addresses { get; set; }
        public object Res_Sub { get; set; }
        public object Res_Postal { get; set; }
        public object Post_Addresses { get; set; }
        public object Post_Sub { get; set; }
        public object Post_Postal { get; set; }
        public object Dom_Addresses { get; set; }
        public object Dom_Sub { get; set; }
        public string AppNumber { get; set; }
        public string Property_info { get; set; }
        public string rate_numEntered { get; set; }
        public string sub_AgentData { get; set; }
        public string App_Status { get; set; }
        public object con_Com { get; set; }
        public string firm_owner { get; set; }
    }

    public class Adress
    {
        public string Address_id { get; set; }
        public string Residential_Street_Address { get; set; }
        public string Residential_City_town { get; set; }
        public string Residential_Suburb_Postal_Area { get; set; }
        public string Residential_Postal_code { get; set; }
        public string Postal_Street_Address { get; set; }
        public string Postal_City_town { get; set; }
        public string Postal_Suburb_Postal_Area { get; set; }
        public string Postal_Postal_code { get; set; }
        public string Domicilium_Street_Address { get; set; }
        public string Domicilium_City_town { get; set; }
        public string Domicilium_Suburb_Postal_Area { get; set; }
        public string AppNumber { get; set; }
        public string rate_numEntered { get; set; }
        public string sub_AgentData { get; set; }
        public string App_Status { get; set; }
        public string firm_owner { get; set; }
        public object DeemedName { get; set; }
        public object DeemedID { get; set; }
        public object DeemedTradName { get; set; }
        public string Pur_Type { get; set; }
        public object JuristicType { get; set; }
    }

    public class PayNumber
    {
        public string PAYINSLIP_NO_IN { get; set; }
        public string App_Fee { get; set; }
    }

    public class Info
    {
        public Transfer Transfer { get; set; }
        public List<Purchaser> Purchaser { get; set; }
        public List<Adress> adresses { get; set; }
        public PayNumber payNumber { get; set; }
    }
}