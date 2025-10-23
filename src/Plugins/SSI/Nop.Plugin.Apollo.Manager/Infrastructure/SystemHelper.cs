using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Security.Cryptography;

using Nop.Core.Domain.Security;

namespace Nop.Plugin.Apollo.Manager
{
    /// <summary>
    /// Represents System helper
    /// </summary>
    public class SystemHelper
    {

        #region Constants

        /// <summary>
        /// Represents pluign access mode
        /// </summary>
        public enum AccessMode
        {
            /// <summary>
            /// Testing
            /// </summary>
            NoAccess = 0,

            /// <summary>
            /// Testing
            /// </summary>
            Testing = 1,

            /// <summary>
            /// Configure 
            /// </summary>
            Configure = 2,

            /// <summary>
            /// Manage 
            /// </summary>
            Manage = 3,

            /// <summary>
            /// Operate 
            /// </summary>
            Operate = 4,

            /// <summary>
            /// Supervisor 
            /// </summary>
            Supervisor = 5

        }

        /// <summary>
        /// Represents pluign system mode
        /// </summary>
        public enum SystemMode
        {
            /// <summary>
            /// Testing
            /// </summary>
            NoAccess = 0,

            /// <summary>
            /// Calendar
            /// </summary>
            Calendar = 1,

            /// <summary>
            /// Booking Calendar 
            /// </summary>
            CalendarBooking = 2,

            /// <summary>
            /// Appointments 
            /// </summary>
            Appointment = 3,

            /// <summary>
            /// Rentals 
            /// </summary>
            Rental = 4,

            /// <summary>
            /// Order Workflow 
            /// </summary>
            OrderWorkflow = 5,

            /// <summary>
            /// EventTickets 
            /// </summary>
            EventTickets = 6,

            /// <summary>
            /// AccommodationOption 
            /// </summary>
            AccommodationOption = 7,

            /// <summary>
            /// Information 
            /// </summary>
            Information = 8,

            /// <summary>
            /// System 
            /// </summary>
            System = 9,

            /// <summary>
            /// Rental Calendar 
            /// </summary>
            CalendarRental = 10,

            /// <summary>
            /// Manager System
            /// </summary>
            ManagerSystem = 20,
        }

        #endregion

        #region Methods

        PermissionRecord _noAccess = new PermissionRecord
        {
            Name = "Admin area. No Access",
            SystemName = "NoAccess",
            Category = "Access"
        };

        PermissionRecord _managePlugins = new PermissionRecord
        {
            Name = "Admin area.Manage Plugins",
            SystemName = "ManagePlugins",
            Category = "Configuration"
        };

        PermissionRecord _managePayments = new PermissionRecord
        {
            Name = "Admin area. Manage Payment Methods",
            SystemName = "ManagePaymentMethods",
            Category = "Configuration"
        };

        PermissionRecord _mangeApolloSupervisor = new PermissionRecord
        {
            Name = "Admin area. System Supervisor",
            SystemName = "ManageSystemSupervisor",
            Category = "Apollo System"
        };

        PermissionRecord _mangeApolloManager = new PermissionRecord
        {
            Name = "Admin area. System Manager",
            SystemName = "ManageSystemManager",
            Category = "Apollo System"
        };

        PermissionRecord _mangeApolloOperator = new PermissionRecord
        {
            Name = "Admin area. System Operator",
            SystemName = "OperateSystemManager",
            Category = "Apollo System"
        };


        public PermissionRecord GetAccessPermission(AccessMode accessMode)
        {
            switch (accessMode)
            {
                case AccessMode.Testing:
                    return _managePlugins;

                case AccessMode.Configure:
                    return _managePlugins;

                case AccessMode.Supervisor:
                    return _mangeApolloSupervisor;

                case AccessMode.Manage:
                    return _mangeApolloManager;

                case AccessMode.Operate:
                    return _mangeApolloOperator;

            }

            return _noAccess;

        }

        public Guid DateToGuid(DateTime accessDate)
        {
            var date = new DateTime(accessDate.Year, accessDate.Month, accessDate.Day, accessDate.Hour, accessDate.Minute, 00);
            var guid = date.ToGuid();
            return guid;
        }

        public DateTime GuidToDate(Guid accessGuid)
        {
            var date = accessGuid.ToDateTime();
            return date;
        }

        public string GetDomainNameFromHost(string url)
        {
            string domain = string.Empty;
            if (url != null)
            {
                string[] names = url.Split(".");
                for (int count = 1; count < names.Count(); count++)
                {
                    domain += names[count];
                    if (count + 1 < names.Count())
                        domain += ".";
                }
            }

            domain = domain.Replace("/", "");
            return domain;
        }

        #endregion
    }

    public static class StringExtension
    {
        public static string Truncate(this string s, int length)
        {
            return string.IsNullOrEmpty(s) || s.Length <= length ? s
                : length <= 0 ? string.Empty
                : s.Substring(0, length);
        }
    }

    public static class DateTimeExtensions
    {
        public static Guid ToGuid(this DateTime dt)
        {
            var bytes = BitConverter.GetBytes(dt.Ticks);

            Array.Resize(ref bytes, 16);

            return new Guid(bytes);
        }
    }

    public static class GuidExtensions
    {
        public static DateTime ToDateTime(this Guid guid)
        {
            var bytes = guid.ToByteArray();

            Array.Resize(ref bytes, 8);

            return new DateTime(BitConverter.ToInt64(bytes));
        }
    }
}

