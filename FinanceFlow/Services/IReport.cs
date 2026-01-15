using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceFlow.Services
{
    /// Интерфейс для всех типов отчетов (Factory Method)
    public interface IReport
    {
        string Title { get; }
        string Generate();
        Dictionary<string, decimal> GetChartData();
    }
}