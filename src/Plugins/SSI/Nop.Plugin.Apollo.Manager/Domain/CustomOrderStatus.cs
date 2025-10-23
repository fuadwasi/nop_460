using System;
using System.Drawing;
using System.Threading.Tasks;

using Nop.Core.Infrastructure;
using Nop.Services.Configuration;

using Nop.Plugin.Apollo.Manager.Settings;

namespace Nop.Plugin.Apollo.Manager.Domain.Orders
{
    /// <summary>
    /// Represents an order status enumeration
    /// </summary>
    public enum CustomOrderStatus
    {
        /// <summary>
        /// Pending
        /// </summary>
        Pending = 10,

        /// <summary>
        /// Processing
        /// </summary>
        Processing = 20,

        /// <summary>
        /// Complete
        /// </summary>
        Complete = 30,

        /// <summary>
        /// Complete
        /// </summary>
        Cancelled = 40,

        /// <summary>
        /// Quote
        /// </summary>
        Quote = 200,

        /// <summary>
        /// Pick
        /// </summary>
        Pick = 210,

        /// <summary>
        /// Pack
        /// </summary>
        Pack = 220,

        /// <summary>
        /// PendingPickup
        /// </summary>
        PendingPickup = 230,

        /// <summary>
        /// PendingPickup
        /// </summary>
        PendingDispatch = 240,

        /// <summary>
        /// Dispatch
        /// </summary>
        Dispatch = 250,

        /// <summary>
        /// OnHold
        /// </summary>
        OnHold = 260,

        /// <summary>
        /// NewBackorder
        /// </summary>
        NewBackorder = 270,

        /// <summary>
        /// Backorder
        /// </summary>
        Backorder = 280,

    }

    public enum CustomOrderStatusColor
    {
        Yellow = 10,
        Blue = 20,
        Green = 30,
        Red = 40,
        Purple = 200,
        IndianRed = 210,
        Brown = 220,
        DarkRed = 230,
        Crimson = 240,
        DarkGreen = 250,        
        Olive = 260,
        Aqua = 270,
        DarkCyan = 280,
    }

    public class CustomOrderStatusExtensions
    {

        /// <summary>
        /// Gets the Custom Order Status Colour
        /// </summary>
        ///

        public static async Task<string> CustomOrderStatusColour(int status)
        {

            var settingService = EngineContext.Current.Resolve<ISettingService>();
            var apolloManagerOrderStatusColorSettings = await settingService.LoadSettingAsync<ApolloManagerOrderStatusColorSettings>();

            Color color;

            switch (status)
            {

                case 10:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusPending);
                    break;

                case 20:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusProcessing);
                    break;

                case 30:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusComplete);
                    break;

                case 40:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusCancelled);
                    break;

                case 200:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusQuote);
                    break;

                case 210:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusPick);
                    break;

                case 220:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusPack);
                    break;

                case 230:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusPendingPickup);
                    break;

                case 240:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusPendingDispatch);
                    break;

                case 250:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusDispatch);
                    break;

                case 260:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusOnHold);
                    break;

                case 270:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusNewBackorder);
                    break;

                case 280:
                    color = ColorTranslator.FromHtml(apolloManagerOrderStatusColorSettings.CustomOrderStatusBackorder);
                    break;

                case 0:
                    default:
                        color = ColorTranslator.FromHtml("#FFFFFF");
                        break;
            }

            string colour = System.Drawing.ColorTranslator.ToHtml(color);

            return colour.ToLowerInvariant();
        }

        /// <summary>
        /// Gets the status from the color
        /// </summary>
        public static CustomOrderStatus CustomOrderStatusForColour(string status)
        {
            CustomOrderStatus result = 0;

            switch (status)
            {
                case "Yellow": 
                    result = CustomOrderStatus.Pending;
                    break;
                case "Blue": 
                    result = CustomOrderStatus.Processing;
                    break;
                case "Green":
                    result = CustomOrderStatus.Complete;
                    break;
                case "Red":
                    result = CustomOrderStatus.Cancelled;
                    break;
                case "Purple":
                    result = CustomOrderStatus.Quote;
                    break;
                case "IndianRed":
                    result = CustomOrderStatus.Pick;
                    break;
                case "Brown":
                    result = CustomOrderStatus.Pack;
                    break;
                case "DarkRed":
                    result = CustomOrderStatus.PendingDispatch;
                    break;
                case "Crimson":
                    result = CustomOrderStatus.PendingPickup;
                    break;
                case "DarkGreen":
                    result = CustomOrderStatus.Dispatch;
                    break;
                case "Olive":
                    result = CustomOrderStatus.OnHold;
                    break;
                case "Aqua":
                    result = CustomOrderStatus.NewBackorder;
                    break;
                case "DarkCyan":
                    result = CustomOrderStatus.Backorder;
                    break;
            }

            return (result);
        }

    }

}
