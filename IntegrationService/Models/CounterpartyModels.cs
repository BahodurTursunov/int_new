using System.Xml.Serialization;

namespace IntegrationService.Models;

[XmlRoot("Counterparty")]
public class CounterpartyData
{
    [XmlElement("Company")]
    public Company? Company { get; set; }

    [XmlElement("Person")]
    public Person? Person { get; set; }
}

public class Company
{
    [XmlElement("ID")]
    public string ID { get; set; } = string.Empty;

    [XmlElement("ExternalID")]
    public string ExternalID { get; set; } = string.Empty;

    [XmlElement("Name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement("LONG_NAME")]
    public string LongName { get; set; } = string.Empty;

    [XmlElement("I_NAME")]
    public string InternationalName { get; set; } = string.Empty;

    [XmlElement("REZIDENT")]
    public bool Rezident { get; set; }

    [XmlElement("NU_REZIDENT")]
    public bool NuRezident { get; set; }

    [XmlElement("INN")]
    public string INN { get; set; } = string.Empty;

    [XmlElement("KPP")]
    public string KPP { get; set; } = string.Empty;

    [XmlElement("KOD_OKPO")]
    public string KodOkpo { get; set; } = string.Empty;

    [XmlElement("FORMA")]
    public string Forma { get; set; } = string.Empty;

    [XmlElement("OWNERSHIP")]
    public string Ownership { get; set; } = string.Empty;

    [XmlElement("CODE_OKONH")]
    public string CodeOkonh { get; set; } = string.Empty;

    [XmlElement("CODE_OKVED")]
    public CodeOkvedList CodeOkved { get; set; } = new();

    [XmlElement("IIN")]
    public string IIN { get; set; } = string.Empty;

    [XmlElement("REGIST_NUM")]
    public string RegistNum { get; set; } = string.Empty;

    [XmlElement("NUMBERS")]
    public string Numbers { get; set; } = string.Empty;

    [XmlElement("BUSINESS")]
    public string Business { get; set; } = string.Empty;

    [XmlElement("PS_REF")]
    public string PsRef { get; set; } = string.Empty;

    [XmlElement("COUNTRY")]
    public string Country { get; set; } = string.Empty;

    [XmlElement("PostAdress")]
    public string PostAdress { get; set; } = string.Empty;

    [XmlElement("LegalAdress")]
    public string LegalAdress { get; set; } = string.Empty;

    [XmlElement("Phone")]
    public string Phone { get; set; } = string.Empty;

    [XmlElement("City")]
    public string City { get; set; } = string.Empty;

    [XmlElement("AddressType")]
    public string AddressType { get; set; } = string.Empty;

    [XmlElement("Street")]
    public string Street { get; set; } = string.Empty;

    [XmlElement("BuildingNumber")]
    public string BuildingNumber { get; set; } = string.Empty;

    [XmlElement("Email")]
    public string Email { get; set; } = string.Empty;

    [XmlElement("WebSite")]
    public string WebSite { get; set; } = string.Empty;

    [XmlElement("TaxNonResident")]
    public string TaxNonResident { get; set; } = string.Empty;

    [XmlElement("VATPayer")]
    public string VATPayer { get; set; } = string.Empty;

    [XmlElement("Reliability")]
    public string Reliability { get; set; } = string.Empty;

    [XmlElement("CorrAcc")]
    public string CorrAcc { get; set; } = string.Empty;

    [XmlElement("InternalAcc")]
    public string InternalAcc { get; set; } = string.Empty;

    [XmlElement("Bank")]
    public string Bank { get; set; } = string.Empty;
}

public class Person
{
    [XmlElement("ID")]
    public string ID { get; set; } = string.Empty;

    [XmlElement("ExternalID")]
    public string ExternalID { get; set; } = string.Empty;

    [XmlElement("LastName")]
    public string LastName { get; set; } = string.Empty;

    [XmlElement("FirstName")]
    public string FirstName { get; set; } = string.Empty;

    [XmlElement("MiddleName")]
    public string MiddleName { get; set; } = string.Empty;

    [XmlElement("REZIDENT")]
    public bool Rezident { get; set; }

    [XmlElement("NU_REZIDENT")]
    public bool NuRezident { get; set; }

    [XmlElement("I_NAME")]
    public string InternationalName { get; set; } = string.Empty;

    [XmlElement("DATE_PERS")]
    public string DatePers { get; set; } = string.Empty;

    [XmlElement("SEX")]
    public string Sex { get; set; } = string.Empty;

    [XmlElement("MARIGE_ST")]
    public string MarigeSt { get; set; } = string.Empty;

    [XmlElement("INN")]
    public string INN { get; set; } = string.Empty;

    [XmlElement("CODE_OKONH")]
    public string CodeOkonh { get; set; } = string.Empty;

    [XmlElement("CODE_OKVED")]
    public string CodeOkved { get; set; } = string.Empty;

    [XmlElement("COUNTRY")]
    public string Country { get; set; } = string.Empty;

    [XmlElement("DOC_BIRTH_PLACE")]
    public string DocBirthPlace { get; set; } = string.Empty;

    [XmlElement("PostAdress")]
    public string PostAdress { get; set; } = string.Empty;

    [XmlElement("Email")]
    public string Email { get; set; } = string.Empty;

    [XmlElement("Phone")]
    public string Phone { get; set; } = string.Empty;

    [XmlElement("WebSite")]
    public string WebSite { get; set; } = string.Empty;

    [XmlElement("City")]
    public string City { get; set; } = string.Empty;

    [XmlElement("AddressType")]
    public string AddressType { get; set; } = string.Empty;

    [XmlElement("Street")]
    public string Street { get; set; } = string.Empty;

    [XmlElement("BuildingNumber")]
    public string BuildingNumber { get; set; } = string.Empty;

    [XmlElement("TaxNonResident")]
    public string TaxNonResident { get; set; } = string.Empty;

    [XmlElement("VATPayer")]
    public string VATPayer { get; set; } = string.Empty;

    [XmlElement("Reliability")]
    public string Reliability { get; set; } = string.Empty;

    [XmlElement("CorrAcc")]
    public string CorrAcc { get; set; } = string.Empty;

    [XmlElement("InternalAcc")]
    public string InternalAcc { get; set; } = string.Empty;

    [XmlElement("Bank")]
    public string Bank { get; set; } = string.Empty;

    [XmlElement("IdentityDocument")]
    public IdentityDocument? IdentityDocument { get; set; }
}

public class CodeOkvedList
{
    [XmlElement("element")]
    public List<string> Elements { get; set; } = new();
}

public class IdentityDocument
{
    [XmlElement("ID")]
    public string ID { get; set; } = string.Empty;

    [XmlElement("TYPE")]
    public string Type { get; set; } = string.Empty;

    [XmlElement("NAME")]
    public string Name { get; set; } = string.Empty;

    [XmlElement("DATE_BEGIN")]
    public string DateBegin { get; set; } = string.Empty;

    [XmlElement("DATE_END")]
    public string DateEnd { get; set; } = string.Empty;

    [XmlElement("NUM")]
    public string Num { get; set; } = string.Empty;

    [XmlElement("SER")]
    public string Ser { get; set; } = string.Empty;

    [XmlElement("WHO")]
    public string Who { get; set; } = string.Empty;
}
