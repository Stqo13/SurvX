using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurvX.Infrastructure.Models.Enums
{
    public enum TaskSource
    {
        Manual = 0,       // потребителят сам е добавил
        Budget = 1,       // генерирано от бюджет (плати ток)
        Promotion = 2,    // от промоция (иди до Lidl)
        Service = 3,      // от услуги (иди до кухнята за бедни)
        Crisis = 4

    }
}
