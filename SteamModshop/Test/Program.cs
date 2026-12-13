// See https://aka.ms/new-console-template for more information

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
class Test
{
    static async Task Main(string[] args)
    {

        //string jsonString = File.ReadAllText("test.json");
        //string jsonString = "{\r\n  \"testInt\": 30,\r\n  \"testString\": \"Testing\"\n}";
        //var config = JsonSerializer.Deserialize <Dictionary<string, JsonElement>> (jsonString);
        //var config = JsonSerializer.Deserialize<JsonElement>(jsonString);
        /*
         Mistake example:
        Jstring = "{'Int':30, 'String':'Testing'}"
        JsonSerializer.Deserialize <Dictionary<string, string>> (Jstring)

         Mistake error:
        The json string had two type of value, but the receiving side just using a single type "string" to receive, and the string can't receive the int type.
        */

        //Console.WriteLine(config);
        /*
        foreach (string k in config.Keys)
        {
            Console.WriteLine(k + ":" + config[k]+"\t"+config[k].ValueKind);
        }
        */
        try
        {
            await AsyncTest();
        }
        catch (TimeoutException e)
        {
            Console.WriteLine($"Async Timeout {TimeZoneInfo.Local}");
            Console.WriteLine(e.Message);
        }
        Task.Delay(TimeSpan.FromSeconds(3));
    }
    static async Task AsyncTest()
    {
        var testTask = RValueTask();
        await testTask.WaitAsync(TimeSpan.FromSeconds(2));
        Console.WriteLine($"WaitAsync Output{await testTask.WaitAsync(TimeSpan.FromSeconds(2))}");
        Console.WriteLine($"Task Output{await testTask}");
        Console.WriteLine($"Async Complete {TimeZoneInfo.Local}");
    }
    static async Task<long> RValueTask()
    {
        Task.Delay(TimeSpan.FromSeconds(1));
        return 1;
    }
}