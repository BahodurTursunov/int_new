using System.Xml.Serialization;

namespace IntegrationService.Models;

[XmlRoot("root")]
public class XmlRequest
{
    [XmlElement("head")]
    public XmlHead Head { get; set; } = new();

    [XmlElement("request")]
    public XmlRequestBody Request { get; set; } = new();
}

public class XmlHead
{
    [XmlElement("session_id")]
    public string SessionId { get; set; } = string.Empty;

    [XmlElement("application_key")]
    public string ApplicationKey { get; set; } = string.Empty;
}

public class XmlRequestBody
{
    [XmlElement("protocol-version")]
    public string ProtocolVersion { get; set; } = string.Empty;

    [XmlElement("request-type")]
    public string RequestType { get; set; } = string.Empty;

    [XmlElement("dictionary")]
    public string Dictionary { get; set; } = string.Empty;

    [XmlElement("ExternalID")]
    public string? ExternalID { get; set; }

    [XmlElement("CounterpartyId")]
    public string? CounterpartyId { get; set; }
}

[XmlRoot("root")]
public class XmlResponse
{
    [XmlElement("head")]
    public XmlHead Head { get; set; } = new();

    [XmlElement("response")]
    public XmlResponseBody Response { get; set; } = new();
}

public class XmlResponseBody
{
    [XmlElement("status")]
    public string Status { get; set; } = "success";

    [XmlElement("Data")]
    public ResponseData? Data { get; set; }
}

public class ResponseData
{
    [XmlElement("Data")]
    public DocumentData? DocumentData { get; set; }

    [XmlElement("Counterparty")]
    public CounterpartyData? CounterpartyData { get; set; }
}
