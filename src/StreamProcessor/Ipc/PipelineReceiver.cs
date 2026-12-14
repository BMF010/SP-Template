namespace StreamProcessor.Ipc;

using System.ComponentModel;

using System.IO.Pipes;
using System.Net.Security;
using System.Text.Json;
using StreamProcessor.Infrastructure;
using StreamProcessor.Models;
using StreamProcessor.Pipeline;

public sealed class PipelineReceiver
{
    /*
     * ┌─────────────────────────────────────────────────────────────────────┐
     * │ TODO-7.1  Named pipe server                             [5 pts]    │
     * ├─────────────────────────────────────────────────────────────────────┤
     * │ 1. Create a NamedPipeServerStream on PipelineConfig.PipeName.     │
     * │ 2. Call WaitForConnection() — blocks until the client connects.   │
     * │ 3. Wrap a StreamReader around the stream.                         │
     * │ 4. Loop: read a line, deserialise with JsonSerializer, Add to buf.│
     * │ 5. Call inputBuffer.Complete() when the loop ends (client closed).│
     * │ Hint: the classes are NamedPipeServerStream and StreamReader.     │
     * └─────────────────────────────────────────────────────────────────────┘
     */
    public void Receive(IPipelineBuffer<SensorReading> inputBuffer) =>
        throw new NotImplementedException("TODO-7.1");
    public void Receive(IPipelineBuffer<SensorReading> inputBuffer)
    {
        using var server = new NamedPipeServerStream(PipelineConfig.PipeName, PipeDirection.In);
        server.WaitForConnection();
        using var reader = new StreamReader(server);
        string? line;
        while((line = reader.ReadLine()) != null)
        {
            SensorReading? reading = JsonSerializer.Deserialize<SensorReading>(line);
            if (reading !=null){inputBuffer.Add(reading);}
            
        }
        inputBuffer.Complete();

    }
        
        //throw new NotImplementedException("TODO-7.1");

}
