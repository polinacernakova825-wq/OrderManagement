using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.Domain.Enums
{
    public enum OrderStatus
    {
        NotProcessed = 0,  // Не обработан
        Cancelled = 1,     // Отменен
        Completed = 2      // Выполнен
    }
}
