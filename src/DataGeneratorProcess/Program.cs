// DataGeneratorProcess — Stage 7 companion
// Run: dotnet run --project src/DataGeneratorProcess
// (Start the pipeline with --pipe first, then run this)
// (Start the pipeline with --pipe first, then run this)/
 
//  dotnet run --project src/StreamProcessor -- --pipe
//  dotnet run --project src/DataGeneratorProcess

using System.IO.Pipes;
using System.Text.Json;

/*
 * ┌─────────────────────────────────────────────────────────────────────────┐
 * │ TODO-7.2  Named pipe client                                  [5 pts]   │
 * ├─────────────────────────────────────────────────────────────────────────┤
 * │ 1. Connect as a named pipe CLIENT to "StreamProcessorPipe".           │
 * │ 2. Generate 100 SensorReadings using Random(seed:42) — same logic    │
 * │    as DataGenerator: value = NextDouble()*200-50, 5 sensor IDs.      │
 * │ 3. Write each as one JSON line and flush.                             │
 * │ 4. Close the connection when done.                                    │
 * │ Hint: the client class is NamedPipeClientStream.                      │
 * └─────────────────────────────────────────────────────────────────────────┘
 */

throw new NotImplementedException("TODO-7.2: implement this Program.cs");
//throw new NotImplementedException("TODO-7.2: implement this Program.cs");
using var client = new NamedPipeClientStream(".", "StreamProcessorPipe", PipeDirection.Out);
client.Connect();
using var writer = new StreamWriter(client){AutoFlush = true};
var random = new Random(42);
//double v = random.NextDouble()*200.0-50.0;
string [] _ids = {"S01","S02","S03","S04","S05"};
for (int i = 1; i <=100; i++)
{
    double v = random.NextDouble()*200.0-50.0;
    var reading = new
    {
        Id = i,
        SensorId = _ids[random.Next(_ids.Length)],
        Value =  Math.Round(v,2),
        imestamp=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
    };
    string json = JsonSerializer.Serialize(reading);
    writer.WriteLine(json);

}