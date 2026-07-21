using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CalendarEventModel
/// </summary>
public class CalendarEventModel
{
    public CalendarEventModel()
    {
        //
        // TODO: Add constructor logic here
        //
         
    }

    //public string Title { get; set; }
    //public DateTime Start { get; set; }
    //public DateTime End { get; set; }
    //public string Location { get; set; }
    //public string Description { get; set; }


    public string BookingCode { get; set; }

    //public string Title { get; set; }        // [Meeting] Mục đích – Phòng
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }

    public string Purpose { get; set; }
    public string Room { get; set; }
    public string MeetPeople { get; set; }

    public string TimeZone { get; set; }     // "Asia/Taipei"

    // dữ liệu build ra cho Calendar (computed)
    public string Title
        => $"[Meeting] {Purpose}" + (string.IsNullOrEmpty(Room) ? "" : $" – {Room}");

    public string Description
        => $"Booking ID: {BookingCode}\nMeet: {MeetPeople}";

}