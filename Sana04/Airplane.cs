using Sana04;
using System;

namespace Sana04
{
    internal class Airplane
    {
        protected string StartCity;
        protected string FinishCity;
        protected MyDate StartDate;
        protected MyDate FinishDate;
        public Airplane()
        {
            StartCity = "";
            FinishCity = "";
            StartDate = new MyDate();
            FinishDate = new MyDate();
        }
        public Airplane(string startCity, string finishCity, MyDate startDate, MyDate finishDate)
        {
            StartCity = startCity;
            FinishCity = finishCity;
            StartDate = new MyDate(startDate);
            FinishDate = new MyDate(finishDate);
        }
        public Airplane(Airplane other)
        {
            StartCity = other.StartCity;
            FinishCity = other.FinishCity;
            StartDate = new MyDate(other.StartDate);
            FinishDate = new MyDate(other.FinishDate);
        }
        public int GetTotalTime()
        {
            DateTime start = new DateTime(StartDate.GetYear(), StartDate.GetMonth(), StartDate.GetDay(), StartDate.GetHours(), StartDate.GetMinutes(), 0);
            DateTime finish = new DateTime(FinishDate.GetYear(), FinishDate.GetMonth(), FinishDate.GetDay(), FinishDate.GetHours(), FinishDate.GetMinutes(), 0);
            TimeSpan duration = finish - start;
            return (int)duration.TotalMinutes;
        }
        public bool IsArrivingToday()
        {
            if (StartDate.GetYear() == FinishDate.GetYear() && StartDate.GetMonth() == FinishDate.GetMonth() && StartDate.GetDay() == FinishDate.GetDay())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string GetStartCity()
        {
            return StartCity;
        }
        public void SetStartCity(string startCity)
        {
            StartCity = startCity;
        }
        public string GetFinishCity()
        {
            return FinishCity;
        }
        public void SetFinishCity(string finishCity)
        {
            FinishCity = finishCity;
        }
        public MyDate GetStartDate()
        {
            return StartDate;
        }
        public void SetStartDate(MyDate startDate)
        {
            StartDate = new MyDate(startDate);
        }
        public MyDate GetFinishDate()
        {
            return FinishDate;
        }
        public void SetFinishDate(MyDate finishDate)
        {
            FinishDate = new MyDate(finishDate);
        }
    }
}
