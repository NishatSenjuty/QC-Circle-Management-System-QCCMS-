using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QCCircleProject.Utilities
{
    public static class DateParse
    {
        public static DateTime StringToDateTime(this string any)
        {
            DateTime parsedDate;
            DateTime.TryParseExact(any,
                  "dd/MM/yyyy",
                  System.Globalization.CultureInfo.InvariantCulture,
                  System.Globalization.DateTimeStyles.None,
                  out parsedDate);
            return parsedDate;
        }

        public static bool IsEndBeforeStart(string start, string end)
        {
            DateTime startDate = start.StringToDateTime();
            DateTime endDate = end.StringToDateTime();
            return startDate != DateTime.MinValue && endDate != DateTime.MinValue && endDate < startDate;
        }
    }
}