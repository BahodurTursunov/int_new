using System.Text;

namespace XmlExporter;

internal class Program
{
    // ================== CONFIG ==================
    //private static readonly string ForwardUrl = "http://192.168.206.23/Integration/odata/Integration/ProcessResponseFromIS##";
    private static readonly string ForwardUrl = "http://10.10.2.53:9850"; // Production

    // private static readonly string ForwardUrl = "http://192.168.7.62:5150/api/Tms/AddTms"; // Alternative

    private static readonly long[] contractIds = new long[]
    {
        /*57227376326, 76733521958, 76075666319, 82317544435, 69857910867, 81559622395, 69130476865,
        77802499802, 35733172640, 63167682556, 61907589585, 60449322840, 77797991516, 1840886148,
        9697688878, 12969032762, 27051363972, 39291663179, 4695340469, 12487526163, 10846060607,
        1840876789, 1840878612, 1848633541, 1848634362, 39488424213, 61719849499, 63997493763,
        59466099513, 26090430823, 73024456932, 72704382656, 75537394341, 69855836419, 41602534099,
        78500824380, 82356433507*/

        /*83189945302, 83189638344, 61900568513, 90968433740, 84858394751, 90527851174, 83681775205, 82136816601, 96641260595,
        78511274504, 60449322840, 78510979300, 95996052401, 91915046057, 84821671252, 38050914835, 70512075296, 59227700939,
        21166452644, 84417124687, 81559622395, 84821297745, 79570488579, 98802780914, 72125094929, 59466099513, 81949367154,
        76593036260, 99570514236, 75423449488, 73071928546, 75422709932, 60447218379, 20858995360, 59303424734, 87531627722,
        87391501175, 86559063630, 90028939571, 75955093930, 51134632121, 52863775554, 12487526163, 78371548572, 12977146556,
        87572308941, 1848633541, 96689354063, 68704929152, 93941440650, 92372979882, 50039518142, 44428058494, 42157973806,
        40521953340, 40252577480, 39291663179, 39547178205, 38453771291, 35463761756, 35400577052, 32557729342, 33029390514,
        30182384107, 81209924255, 81557380602, 80485559948, 88120714496, 86131192427, 89215016519, 93876822626, 90144361919,
        92865629611, 90033244655, 92423692961, 91668673504, 90758647103, 96056465022, 96058622730, 98436978502, 96068714996,
        96626574015, 77853309214, 77797991516, 75778534014, 27747673640, 27051363972, 23156680889, 72831262216, 73270745048,
        72141298757, 69430991419, 69308094053, 17413075420, 64654187629, 65037188862, 16922208867, 59502504200, 13406147030,
        12969032762, 10690282241, 10811462516, 10678962806, 55492332490, 10007928916, 9914247955, 9697688878, 9947268050,
        9606102008, 54290340204, 50972243894, 51333052608, 2292795679, 1840893350, 1840886148, 62827183459, 91144399748,
        66301744525, 28092113408, 27261831425, 73304231832, 62998962964, 52861469626, 67996967664, 75958543054, 50670850223,
        57215055658, 98151192583, 89394541247, 79691999964, 98671253421, 21166452644 test*/

        75422709932, 75423449488, 81949367154, 83189638344, 83189945302, 99570514236, 60447218379, 76593036260, 73071928546,
        20858995360, 84417124687, 81559622395, 59303424734, 61900568513, 90028939571, 83681775205, 87531627722, 87391501175,
        86559063630, 84858394751, 90527851174, 90968433740, 82136816601, 90028939571, 96641260595, 60949235759, 60449322840,
        91915046057, 84821671252, 78510979300, 78511274504, 75955093930, 72125094929, 50039518142, 38050914835, 59227700939,
        51134632121, 52863775554, 98802780914, 84821297745, 79570488579, 79691999964, 1840886148, 73304231832, 65037188862,
        80485559948, 73270745048, 27261831425, 77853309214, 81209924255, 73270745048, 88120714496, 86131192427, 90033244655,
        89215016519, 90144361919, 90758647103, 75778534014, 30203489798, 96056465022, 96068714996, 98151192583, 62998962964,
        67996967664, 89394541247, 62827183459, 66301744525, 39291663179, 2292795679, 75958543054, 98436978502, 9606102008,
        9697688878, 9914247955, 9947268050, 10007928916, 10678962806, 10690282241, 10811462516, 96626574015, 12969032762,
        13406147030, 16922208867, 17413075420, 21166452644, 50670850223, 38453771291, 35463761756, 44428058494, 28092113408,
        91144399748, 30182384107, 55492332490, 51333052608, 59502504200, 42157973806, 98671253421, 57215055658, 23156680889,
        27051363972, 27747673640, 93876822626, 66249167104, 92423692961, 92865629611, 77797991516, 81557380602, 50972243894,
        54290340204, 64654187629, 69308094053, 69430991419, 72141298757, 72831262216, 33029390514, 32557729342, 35400577052,
        39547178205, 40252577480, 40521953340, 52861469626, 12487526163, 78371548572, 1848633541, 12977146556, 59466099513,
        87572308941, 96689354063, 93941440650, 68704929152
    };

    private static readonly long[] clientIds = new long[]
  {
      /*11174432495, 994063168, 1878093, 2652667284, 13625915682, 18142163, 18142163,26090824663, 66482774, 18141658, 12732361206,
      388141079, 388141079, 18141658, 1239953735, 768650537, 1239953735, 18131552, 1239953735, 1490286223, 13435454724,
      849552295, 18135682, 108387720, 18136220, 56963769002, 84515994, 38727249223, 12026441771, 77304601509, 75426857,
      362913210, 4741230487, 9096075146, 18142163, 18142163, 8002063286*/

     /* 33655116561, 74721428844, 56963769002, 78017148152, 19370294121, 56484355207, 59107577912, 2611666253, 362913210,
      79570424599, 1997458905, 66482774, 79620405788, 413099306, 3349926331, 3349926331, 3349926331, 52744431398, 20859003503,
      13079529876, 3826230907, 51134606148, 52863707578, 18131552, 18141658, 11270054676, 18141658, 43869494183, 50039440838,
      18147238, 42157618099, 40521947454, 40252421085, 1490286223, 12270843532, 2187217918, 35463729423, 927229593, 1235328352,
      33028479233, 30183911683, 66614159827, 793493478, 43677433101, 42341206863, 18136220, 41220720698, 27746214619, 13435454724,
      1150293344, 65792972493, 1176962323, 72141262622, 24579839612, 67078014068, 3852033678, 57229740859, 60312426015, 8938879890,
      59502477582, 18131552, 849552295, 12498895923, 18136470, 165551142, 36894633066, 1885894342, 403804662, 18135682, 415670154,
      18145743, 18238625754, 50972214628, 51134830054, 165540052, 18133787, 108387720, 76179769101, 1578898148, 27896509031, 18147238,
      29326157976, 11243953758, 67996597966, 75492188659, 132629265, 57214911100, 79691607961, 2611666253 test*/
  };

    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(60) };

    private static async Task Main(string[] args)
    {
        //await SendRequestForCounterparties();
        await SendRequestForContracts();
    }

    private static async Task<string?> PostXmlAsync(string url, string xml)
    {
        int maxRetries = 10;
        int delay = 1000;

        for (int i = 0; i < maxRetries; i++)
        {
            try
            {
                var content = new StringContent(xml, Encoding.UTF8, "application/xml");
                var response = await Client.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Attempt {i + 1} failed: {ex.Message}");
                if (i < maxRetries - 1)
                {
                    Console.WriteLine($"  Retrying in {delay / 1000} seconds...");
                    await Task.Delay(delay);
                    delay *= 2;
                }
                else
                {
                    Console.WriteLine("  Max retries exceeded.");
                }
            }
        }
        return null;
    }

    private static string BuildRequestForContracts(string requestType, Dictionary<string, string> tags)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<root>");
        sb.AppendLine("    <head>");
        sb.AppendLine($"        <session_id>{Guid.NewGuid()}</session_id>");
        sb.AppendLine("        <application_key>172.20.70.84:7878/Migration##</application_key>");
        sb.AppendLine("    </head>");
        sb.AppendLine("    <request>");
        sb.AppendLine("        <protocol-version>1.00</protocol-version>");
        sb.AppendLine("        <request-type>R_DR_GET_DATA</request-type>");
        sb.AppendLine($"        <dictionary>{requestType}</dictionary>");
        foreach (var kvp in tags)
        {
            sb.AppendLine($"        <{kvp.Key}>{System.Net.WebUtility.HtmlEncode(kvp.Value)}</{kvp.Key}>");
        }
        sb.AppendLine("    </request>");
        sb.AppendLine("</root>");

        return sb.ToString();
    }

    private static string BuildRequestForCounterparties(string requestType, Dictionary<string, string> tags)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<root>");
        sb.AppendLine("    <head>");
        sb.AppendLine($"        <session_id>{Guid.NewGuid()}</session_id>");
        sb.AppendLine("        <application_key>172.20.70.84:7878/Migration##</application_key>");
        sb.AppendLine("    </head>");
        sb.AppendLine("    <request>");
        sb.AppendLine("        <protocol-version>1.00</protocol-version>");
        sb.AppendLine("        <request-type>R_DR_GET_DATA</request-type>");
        sb.AppendLine($"        <dictionary>{requestType}</dictionary>");
        foreach (var kvp in tags)
        {
            sb.AppendLine($"        <{kvp.Key}>{System.Net.WebUtility.HtmlEncode(kvp.Value)}</{kvp.Key}>");
        }
        sb.AppendLine("    </request>");
        sb.AppendLine("</root>");

        return sb.ToString();
    }

    public static async Task SendRequestForContracts()
    {
        Console.WriteLine("Starting XML Export Contracts (Sender Mode)...");
        Console.WriteLine($"Target Bus URL: {ForwardUrl}");

        // ============= MAIN LOOP =============
        int count = 0;
        foreach (var id in contractIds)
        {
            await Task.Delay(1000); // Wait 3 seconds before each request
            count++;
            Console.WriteLine($"Processing ID {id} ({count}/{contractIds.Length})...");

            try
            {
                var contractDict = new Dictionary<string, string> { { "ExternalID", id.ToString() } };
                string contractReq = BuildRequestForContracts("R_DR_GET_CONTRACT", contractDict);

                Console.WriteLine($"  Sending request for Contract {id}...");
                string? contractResp = await PostXmlAsync(ForwardUrl, contractReq);

                if (string.IsNullOrEmpty(contractResp))
                {
                    Console.WriteLine($"  Failed to get response for {id} (or empty response)");
                }
                else
                {
                    Console.WriteLine($"  Request sent successfully for {id}");
                }

                Thread.Sleep(1000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error processing {id}: {ex.Message}");
            }
        }

        Console.WriteLine("All requests sent.");
    }

    public static async Task SendRequestForCounterparties()
    {
        Console.WriteLine("Starting XML Export Counterparty (Sender Mode)...");
        Console.WriteLine($"Target Bus URL: {ForwardUrl}");

        int count = 0;
        foreach (var id in clientIds)
        {
            await Task.Delay(1000);
            count++;
            Console.WriteLine($"Processing ID {id} ({count}/{clientIds.Length})...");

            try
            {
                var counterpartyDict = new Dictionary<string, string> { { "CounterpartyId", id.ToString() } };

                string counterpartyReq = BuildRequestForCounterparties("R_DR_GET_COUNTERPARTY", counterpartyDict);

                Console.WriteLine($"  Sending request for Counterparty {id}...");
                string? counterpartyResp = await PostXmlAsync(ForwardUrl, counterpartyReq);

                if (string.IsNullOrEmpty(counterpartyResp))
                {
                    Console.WriteLine($"  Failed to get response for {id} (or empty response)");
                }
                else
                {
                    Console.WriteLine($"  Request sent successfully for {id}");
                }

                Thread.Sleep(1000);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error processing {id}: {ex.Message}");
            }
        }

        Console.WriteLine("All requests sent.");
    }
}