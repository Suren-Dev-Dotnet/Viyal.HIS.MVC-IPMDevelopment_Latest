using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IHolidayRepo
    {
        bool InsertHoliday(HolidayMaster holidayMaster);
        bool UpdateHoliday(HolidayMaster holidayMaster);
        bool DeleteHoliday(int HolidayId,bool IsActive);
        bool Check_HolidayExist(string HolidayName);
        List<HolidayMaster> BindHolidayDetails();
    }
}
