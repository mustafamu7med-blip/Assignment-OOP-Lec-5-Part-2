using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_Lec_5_Part_2
{
    internal interface ITrackable
    {
        public string GetTrackingStatus();

        public interface ITrackable
        {
            string GetTrackingStatus();
            void UpdateTrackingStatus(string status); 
        }
    }
}
