$xml = @"
<?xml version="1.0" encoding="UTF-8"?>
<root>
    <head>
        <session_id>9fdd4649-bb94-4398-9b68-b484ef364c3e</session_id>
        <application_key>192.168.206.23:7878</application_key>
    </head>
    <request>
        <protocol-version></protocol-version>
        <request-type>R_DR_GET_DATA</request-type>
        <dictionary>R_DR_GET_CONTRACT</dictionary>
        <Data><Document>
            <ID></ID>
            <ExternalID>76733521958</ExternalID>
            <DocumentKind>82315786326</DocumentKind>
            <DocumentGroup>10332344957</DocumentGroup>
            <Subject>Тест JSON Base64</Subject>
            <Name>Сугуртаи ихтиёрии молу мулк</Name>
        </Document></Data>
        <lastId>0</lastId>
        <state>1</state>
    </request>
</root>
"@

# 1. Encode XML to Base64
$bytes = [System.Text.Encoding]::UTF8.GetBytes($xml)
$base64 = [Convert]::ToBase64String($bytes)

# 2. Create JSON payload
$payload = @{
    xmlData = $base64
}
$jsonPayload = $payload | ConvertTo-Json

# 3. Send Request
$url = "http://localhost:7878/Integration/odata/Integration/ProcessResponseFromIS"

Write-Host "Sending JSON request with Base64 XML to $url..."
try {
    $response = Invoke-RestMethod -Uri $url -Method Post -Body $jsonPayload -ContentType "application/json"
    $response | ConvertTo-Json -Depth 5
} catch {
    Write-Error $_.Exception.Message
    if ($_.ErrorDetails) {
        Write-Error $_.ErrorDetails.Message
    }
}
