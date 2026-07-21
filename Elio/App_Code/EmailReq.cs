using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for EmailReq
/// </summary>
//public class EmailReq
//{
//    public EmailReq()
//    {
//        //
//        // TODO: Add constructor logic here
//        //
//    }
//}

public class EmailReq
{
    public string To { get; set; }
    public string ToName { get; set; }
    public string Subject { get; set; }
    public string RecipientName { get; set; }
    public string BookingCode { get; set; }
    public string StatusText { get; set; }
    public string Company { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    public string Purpose { get; set; }
    public string DateStr { get; set; }
    public string TimeStr { get; set; }
    public string MeetPeople { get; set; }
    public string Room { get; set; }
    public int ParticipantCount { get; set; }
    public string ParticipantList { get; set; }
    public string LogoUrl { get; set; }
    public string QrImageUrl { get; set; }
    public string QrCaption { get; set; }
    public string InfoUrl { get; set; }
    public string SendMode { get; set; }
    public List<MiniPerson> Participants { get; set; }
    public string Lang { get; set; }

    public string BaseUrl { get; set; }
    public string NotifyUrl { get; set; }


}

public class MiniPerson
{
    public string name { get; set; }
    public string email { get; set; }
}