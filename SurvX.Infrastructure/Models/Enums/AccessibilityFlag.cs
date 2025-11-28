using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurvX.Infrastructure.Models.Enums
{
    public enum AccessibilityFlag
    {
        None = 0,
        WheelChair = 1,
        BlindFriendly = 2,
        DeafFriendly = 4,
        CognitiveSupport = 8
    }
}
