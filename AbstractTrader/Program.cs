using System;
using System.Reflection;

namespace AbstractTrader
{
    class Program
    {
        static void Main(string[] args)
        {
            var tradeStream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("AbstractTrader.trades4.txt")
                ?? throw new InvalidOperationException("The embedded trades4.txt file is missing.");

            // Both versions implement ITradeProcessor. Switching versions does
            // not require changing the processing code below.
            // ITradeProcessor tradeProcessor = new TradeProcessorVersion1();
            ITradeProcessor tradeProcessor = new TradeProcessorVersion2();

            // ============= do not change anything below this line =============
            tradeProcessor.ProcessTrades(tradeStream);

            Console.ReadKey();
        }
    }
}
