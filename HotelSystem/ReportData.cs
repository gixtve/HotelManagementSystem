using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelSystem
{
    internal class ReportData
    {
        public string Корпус { get; set; }
        public int Всего_номеров { get; set; }
        public int Занято { get; set; }
        public int Свободно { get; set; }
        public decimal Процент_загрузки { get; set; }
    }

}
