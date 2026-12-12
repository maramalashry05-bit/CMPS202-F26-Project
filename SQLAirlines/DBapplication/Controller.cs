using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace DBapplication
{
    // The Controller is one class split into one file per member (partial class):
    //   Controller.cs            shared part (this file)
    //   Controller_Accounts.cs   Member A: accounts and airport setup
    //   Controller_Flights.cs    Member B: flight operations
    //   Controller_Passenger.cs  Member C: search, booking, my bookings
    //   Controller_Ground.cs     Member D: duties, baggage, parking, reports
    // Each member edits only their own file.
    public partial class Controller
    {
        DBManager dbMan;

        public Controller()
        {
            dbMan = new DBManager();
        }

        public string LastError
        {
            get { return dbMan.LastError; }
        }

        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }
    }
}
