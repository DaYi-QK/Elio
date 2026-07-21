using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    public class Now_date
    {
        public string Now_st()
        {

            TimeZoneInfo TPZone = TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");

            DateTime NOWTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TPZone);

            string date_st = NOWTime.ToString("yyyy/MM/dd HH:mm:ss");

            return date_st;
        }

        public string NowDate_st()
        {

            TimeZoneInfo TPZone = TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");

            DateTime NOWTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TPZone);

            string date_st = NOWTime.ToString("yyyy/MM/dd");

            return date_st;
        }

        public string Now_st_dash()
        {

            TimeZoneInfo TPZone = TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");

            DateTime NOWTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TPZone);

            string date_st = NOWTime.ToString("yyyy-MM-dd HH:mm:ss");

            return date_st;
        }
        public string NowDate_st_dash()
        {

            TimeZoneInfo TPZone = TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");

            DateTime NOWTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TPZone);

            string date_st = NOWTime.ToString("yyyy-MM-dd");

            return date_st;
        }
    }
