using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AbstractTrader
{
    public class TradeProcessorVersion1 : ITradeProcessor
    {
        // Previously implemented by the abstract TradeProcessor base class.
        public void ProcessTrades(Stream stream)
        {
            var lines = ReadTradeData(stream);
            var trades = ParseTrades(lines);
            StoreTrades(trades);
        }

        private IEnumerable<string> ReadTradeData(Stream stream)
        {
            LogMessage("INFO: ReadTradeData version 1");
            var tradeData = new List<string>();
            using (var reader = new StreamReader(stream))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    tradeData.Add(line);
                }
            }
            return tradeData;
        }

        private IEnumerable<TradeRecord> ParseTrades(IEnumerable<string> tradeData)
        {
            LogMessage("INFO: ParseTrades version 1");
            var trades = new List<TradeRecord>();
            foreach (var line in tradeData)
            {
                var fields = line.Split(',');
                var trade = MapTradeDataToTradeRecord(fields);
                trades.Add(trade);
            }
            return trades;
        }

        private TradeRecord MapTradeDataToTradeRecord(string[] fields)
        {
            var sourceCurrencyCode = fields[0].Substring(0, 3);
            var destinationCurrencyCode = fields[0].Substring(3, 3);
            var tradeAmount = int.Parse(fields[1]);
            var tradePrice = decimal.Parse(fields[2]);
            const float LotSize = 100000f;
            return new TradeRecord
            {
                SourceCurrency = sourceCurrencyCode,
                DestinationCurrency = destinationCurrencyCode,
                Lots = tradeAmount / LotSize,
                Price = tradePrice
            };
        }

        private void StoreTrades(IEnumerable<TradeRecord> trades)
        {
            LogMessage("INFO: Simulating database connection in StoreTrades");
            // Not really connecting to a database in this sample.
            LogMessage("INFO: {0} trades processed", trades.Count());
        }

        // Kept within this implementation rather than in an abstract parent.
        private void LogMessage(string message, params object[] args)
        {
            Console.WriteLine(message, args);
            // Retain the textbook example's original file logging behavior.
            using (StreamWriter logfile = File.AppendText("log.xml"))
            {
                logfile.WriteLine("<log>" + message + "</log>", args);
            }
        }
    }
}
