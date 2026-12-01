using System;
using System.IO;
using System.Linq;
using System.Text;
using AbstractTrader;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AbstractTraderTests;

[TestClass]
[DoNotParallelize]
public class TradeProcessorInterfaceTests
{
    [TestMethod]
    public void InterfaceExposesOnlyProcessTrades()
    {
        var methods = typeof(ITradeProcessor).GetMethods().Select(m => m.Name).ToArray();

        CollectionAssert.AreEqual(new[] { "ProcessTrades" }, methods);
    }

    [TestMethod]
    public void Version1ProcessesProvidedTradesThroughInterface()
    {
        ITradeProcessor processor = new TradeProcessorVersion1();

        string output = RunAndCapture(processor,
            "GBPUSD,1000,1.25\nEURUSD,2000,1.30\n");

        StringAssert.Contains(output, "INFO: ReadTradeData version 1");
        StringAssert.Contains(output, "INFO: ParseTrades version 1");
        StringAssert.Contains(output, "INFO: 2 trades processed");
    }

    [TestMethod]
    public void Version2StillRunsSimulatedStagesThroughInterface()
    {
        ITradeProcessor processor = new TradeProcessorVersion2();

        string output = RunAndCapture(processor, "GBPUSD,1000,1.25\n");

        StringAssert.Contains(output, "INFO: Simulating ReadTradeData version 2");
        StringAssert.Contains(output, "INFO: Simulating ParseTrades version 2");
        StringAssert.Contains(output, "INFO: 0 trades processed");
    }

    private static string RunAndCapture(ITradeProcessor processor, string trades)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(trades));
        using var output = new StringWriter();
        var originalOutput = Console.Out;
        try
        {
            Console.SetOut(output);
            processor.ProcessTrades(stream);
            return output.ToString();
        }
        finally
        {
            Console.SetOut(originalOutput);
        }
    }
}
