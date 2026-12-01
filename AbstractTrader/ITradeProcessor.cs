using System.IO;

namespace AbstractTrader
{
    // A stable interface allows callers to use either trade processor version.
    public interface ITradeProcessor
    {
        void ProcessTrades(Stream stream);
    }
}
