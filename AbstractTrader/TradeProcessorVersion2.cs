using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AbstractTrader
{
    public class TradeProcessorVersion2 : ITradeProcessor
    {
        // Version 2 intentionally simulates each stage of trade processing.
        public void ProcessTrades(Stream stream)
        {
            var lines = ReadTradeData(stream);
            var trades = ParseTrades(lines);
            StoreTrades(trades);
        }

        private IEnumerable<string> ReadTradeData(Stream stream)
        {
            var tradeData = new List<string>();
            LogMessage("INFO: Simulating ReadTradeData version 2");
            return tradeData;
        }

        private IEnumerable<TradeRecord> ParseTrades(IEnumerable<string> tradeData)
        {
            var trades = new List<TradeRecord>();
            LogMessage("INFO: Simulating ParseTrades version 2");
            return trades;
        }

        private void StoreTrades(IEnumerable<TradeRecord> trades)
        {
            LogMessage("INFO: Simulating database connection in StoreTrades version 2");
            // Not really connecting to a database in this sample.
            LogMessage("INFO: {0} trades processed", trades.Count());
        }

        // Each implementation owns its logging instead of inheriting it.
        private void LogMessage(string message, params object[] args)
        {
            Console.WriteLine(message, args);
            using (StreamWriter logfile = File.AppendText("log.xml"))
            {
                logfile.WriteLine("<log>" + message + "</log>", args);
            }
        }
    }
}
