using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPtask4
{
    internal class Duration
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public Duration(int hrs, int mins, int secs)
        {

            Hours = hrs;
            Minutes = mins;
            Seconds = secs;
        }
        public Duration() { }
        public Duration(int secs)
        {
            Hours = secs / 3600;
            Minutes = (secs % 3600) / 60;
            Seconds = secs % 60;

        }
        public override string ToString()
        {
            return $"Hours: {Hours}, Minutes :{Minutes}, Seconds :{Seconds}";
        }

        public static Duration operator +(Duration a, Duration b)
        {
            return new Duration()
            {
                Hours = a.Hours + b.Hours,
                Minutes = a.Minutes + b.Minutes,
                Seconds = a.Seconds + b.Seconds

            };
        }
        public static Duration operator +(Duration a, int secs)
        {
            return new Duration()
            {
                Hours = a.Hours + secs / 3600,
                Minutes = a.Minutes + (secs % 3600) / 60,
                Seconds = a.Seconds + secs % 60

            };
        }
        public static Duration operator +(int secs, Duration a)
        {
            return new Duration()
            {
                Hours = a.Hours + secs / 3600,
                Minutes = a.Minutes + (secs % 3600) / 60,
                Seconds = a.Seconds + secs % 60

            };
        }
        public static Duration operator ++(Duration a)
        {
            return new Duration()
            {

                Hours = a.Hours,
                Minutes = a.Minutes++,
                Seconds = a.Seconds

            };


        }
        public static Duration operator --(Duration a)
        {
            return new Duration()
            {

                Hours = a.Hours,
                Minutes = a.Minutes--,
                Seconds = a.Seconds

            };


        }

        public static Duration operator -(Duration a, Duration b)
        {
            return new Duration()
            {
                Hours = a.Hours - b.Hours,
                Minutes = a.Minutes - b.Minutes,
                Seconds = a.Seconds - b.Seconds

            };
        }

        public static bool operator >(Duration left, Duration right)
        {

            if (left.Hours == right.Hours)
            {
                if (left.Minutes == right.Minutes)
                    return left.Seconds > right.Seconds;
                else
                    return left.Minutes > right.Minutes;
            }
            else
                return left.Hours > right.Hours;
        }

        public static bool operator <(Duration left, Duration right)
        {

            if (left.Hours == right.Hours)
            {
                if (left.Minutes == right.Minutes)
                    return left.Seconds <right.Seconds;
                else
                    return left.Minutes < right.Minutes;
            }
            else
                return left.Hours < right.Hours;
        }

        public static bool operator <=(Duration left, Duration right)
        {

            if (left.Hours == right.Hours)
            {
                if (left.Minutes == right.Minutes)
                    return left.Seconds <= right.Seconds;
                else
                    return left.Minutes <= right.Minutes;
            }
            else
                return left.Hours <= right.Hours;
        }
        public static bool operator >=(Duration left, Duration right)
        {

            if (left.Hours == right.Hours)
            {
                if (left.Minutes == right.Minutes)
                    return left.Seconds <= right.Seconds;
                else
                    return left.Minutes <= right.Minutes;
            }
            else
                return left.Hours <= right.Hours;
        }

        public static explicit operator DateTime(Duration d)
        {
            DateTime today = DateTime.Today; 
            return new DateTime(today.Year, today.Month, today.Day, d.Hours, d.Minutes, d.Seconds);
        }





    }
}
