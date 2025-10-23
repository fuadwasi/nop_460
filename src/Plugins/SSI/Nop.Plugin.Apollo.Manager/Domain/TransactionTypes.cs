using System.Drawing;
using System.Threading.Tasks;
using Nop.Core.Infrastructure;
using Nop.Plugin.Apollo.Manager.Settings;
using Nop.Services.Configuration;

namespace Nop.Plugin.Apollo.Manager.Domain.Accounts
{
    /// <summary>
    /// Represents a account record type
    /// </summary>
    public enum AccountTypes
    {
        /// <summary>
        /// Asset
        /// </summary>
        Asset = 10,

        /// <summary>
        /// Liability
        /// </summary>
        Liability = 20,

        /// <summary>
        /// Equity
        /// </summary>
        Equity = 30,

        /// <summary>
        /// Income
        /// </summary>
        Income = 40,

        /// <summary>
        /// Cost of sales
        /// </summary>
        CostOfSales = 50,

        /// <summary>
        /// Expense
        /// </summary>
        Expense = 60,

    }

    /// <summary>
    /// Represents a transaction type record
    /// </summary>
    public enum TransactionTypes
    {
        /// <summary>
        /// Adjustment
        /// </summary>
        Adjustment = 10,

        /// <summary>
        /// Cancel
        /// </summary>
        Cancel = 20,

        /// <summary>
        /// Credit
        /// </summary>
        Credit = 30,

        /// <summary>
        /// Debit
        /// </summary>
        Debit = 40,

        /// <summary>
        /// Discount
        /// </summary>
        Discount = 50,

        /// <summary>
        /// Purchase
        /// </summary>
        Purchase = 60,

        /// <summary>
        /// Payment
        /// </summary>
        Payment = 70,

        /// <summary>
        /// Receipt
        /// </summary>
        Receipt = 80,

        /// <summary>
        /// Refund
        /// </summary>
        Refund = 90,

        /// <summary>
        /// Sale
        /// </summary>
        Sale = 100,

        /// <summary>
        /// Tax
        /// </summary>
        Tax = 110,

        /// <summary>
        /// Transfer
        /// </summary>
        Transfer = 120,

        /// <summary>
        /// Void
        /// </summary>
        Void = 130,

    }

    /// <summary>
    /// Represents a reconcile status record
    /// </summary>
    public enum ReconcileTypes
    {
        /// <summary>
        /// NotReconciled
        /// </summary>
        NotReconciled = 10,

        /// <summary>
        /// Reconciled
        /// </summary>
        Reconciled = 20,
    }

    public enum TransactionStatusColor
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

    public class TransactionStatusExtensions
    {

        /// <summary>
        ///     Gets the Custom Order Status Colour
        /// </summary>
        ///

        public static async Task<string> TransactionStatusColour(int status)
        {

            var settingService = EngineContext.Current.Resolve<ISettingService>();
            var apolloManagerTransactiontatusColorSettings = await settingService.LoadSettingAsync<ApolloManagerTransactionStatusColorSettings>();

            Color color;

            switch (status)
            {

                case 10:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Adjustment);
                    break;

                case 20:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Cancel);
                    break;

                case 30:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Credit);
                    break;

                case 40:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Debit);
                    break;

                case 50:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Discount);
                    break;

                case 60:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Payment);
                    break;

                case 70:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Purchase);
                    break;

                case 80:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Receipt);
                    break;

                case 90:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Refund);
                    break;

                case 100:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Sale);
                    break;

                case 110:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Tax);
                    break;

                case 120:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Transfer);
                    break;

                case 130:
                    color = ColorTranslator.FromHtml(apolloManagerTransactiontatusColorSettings.Void);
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
        ///     Gets the status from the color
        /// </summary>
        public static TransactionTypes TransactionStatusForColour(string status)
        {
            TransactionTypes result = 0;

            switch (status)
            {
                case "Yellow":
                    result = TransactionTypes.Adjustment;
                    break;
                case "Blue":
                    result = TransactionTypes.Cancel;
                    break;
                case "Green":
                    result = TransactionTypes.Credit;
                    break;
                case "Red":
                    result = TransactionTypes.Debit;
                    break;
                case "Purple":
                    result = TransactionTypes.Discount;
                    break;
                case "IndianRed":
                    result = TransactionTypes.Payment;
                    break;
                case "Brown":
                    result = TransactionTypes.Purchase;
                    break;
                case "DarkRed":
                    result = TransactionTypes.Receipt;
                    break;
                case "Crimson":
                    result = TransactionTypes.Refund;
                    break;
                case "DarkGreen":
                    result = TransactionTypes.Sale;
                    break;
                case "Olive":
                    result = TransactionTypes.Tax;
                    break;
                case "Aqua":
                    result = TransactionTypes.Transfer;
                    break;
                case "DarkCyan":
                    result = TransactionTypes.Void;
                    break;
            }

            return (result);
        }

    }
}