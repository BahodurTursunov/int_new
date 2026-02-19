using System.Xml.Serialization;

namespace IntegrationService.Models;

[XmlRoot("Data")]
public class DocumentData
{
    [XmlElement("Document")]
    public Document Document { get; set; } = new();
}

public class Document
{
    [XmlElement("ID")]
    public string ID { get; set; } = string.Empty;

    [XmlElement("ExternalID")]
    public string ExternalID { get; set; } = string.Empty;

    [XmlElement("DocumentKind")]
    public string DocumentKind { get; set; } = string.Empty;

    [XmlElement("DocumentGroup")]
    public string DocumentGroup { get; set; } = string.Empty;

    [XmlElement("Subject")]
    public string Subject { get; set; } = string.Empty;

    [XmlElement("Name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement("CounterpartySignatory")]
    public string CounterpartySignatory { get; set; } = string.Empty;

    [XmlElement("Department")]
    public string Department { get; set; } = string.Empty;

    [XmlElement("ResponsibleEmployee")]
    public string ResponsibleEmployee { get; set; } = string.Empty;

    [XmlElement("Author")]
    public string Author { get; set; } = string.Empty;

    [XmlElement("ResponsibleAccountant")]
    public string ResponsibleAccountant { get; set; } = string.Empty;

    [XmlElement("ResponsibleDepartment")]
    public string ResponsibleDepartment { get; set; } = string.Empty;

    [XmlElement("RBO")]
    public string RBO { get; set; } = string.Empty;

    [XmlElement("ValidFrom")]
    public string ValidFrom { get; set; } = string.Empty;

    [XmlElement("ValidTill")]
    public string ValidTill { get; set; } = string.Empty;

    [XmlElement("СhangeReason")]
    public string ChangeReason { get; set; } = string.Empty;

    [XmlElement("AccountDebtCredt")]
    public string AccountDebtCredt { get; set; } = string.Empty;

    [XmlElement("AccountFutureExpense")]
    public string AccountFutureExpense { get; set; } = string.Empty;

    [XmlElement("CorrAcc")]
    public string CorrAcc { get; set; } = string.Empty;

    [XmlElement("InternalAcc")]
    public string InternalAcc { get; set; } = string.Empty;

    [XmlElement("Bank")]
    public string Bank { get; set; } = string.Empty;

    [XmlElement("TotalAmount")]
    public decimal TotalAmount { get; set; }

    [XmlElement("Currency")]
    public string Currency { get; set; } = string.Empty;

    [XmlElement("OperationCurrency")]
    public string OperationCurrency { get; set; } = string.Empty;

    [XmlElement("VATApplicable")]
    public int VATApplicable { get; set; }

    [XmlElement("VATRate")]
    public decimal VATRate { get; set; }

    [XmlElement("VATAmount")]
    public decimal VATAmount { get; set; }

    [XmlElement("IncomeTaxRate")]
    public decimal IncomeTaxRate { get; set; }

    [XmlElement("PaymentRegion")]
    public string PaymentRegion { get; set; } = string.Empty;

    [XmlElement("PaymentTaxRegion")]
    public string PaymentTaxRegion { get; set; } = string.Empty;

    [XmlElement("BatchProcessing")]
    public bool BatchProcessing { get; set; }

    [XmlElement("PaymentMethod")]
    public string PaymentMethod { get; set; } = string.Empty;

    [XmlElement("PaymentFrequency")]
    public string PaymentFrequency { get; set; } = string.Empty;

    [XmlElement("IsPartialPayment")]
    public string IsPartialPayment { get; set; } = string.Empty;

    [XmlElement("IsEqualPayment")]
    public bool IsEqualPayment { get; set; }

    [XmlElement("AmountForPeriod")]
    public decimal AmountForPeriod { get; set; }

    [XmlElement("Note")]
    public string Note { get; set; } = string.Empty;

    [XmlElement("RegistrationNumber")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [XmlElement("RegistrationDate")]
    public string RegistrationDate { get; set; } = string.Empty;

    [XmlElement("CounterpartyExternalId")]
    public string CounterpartyExternalId { get; set; } = string.Empty;
}
