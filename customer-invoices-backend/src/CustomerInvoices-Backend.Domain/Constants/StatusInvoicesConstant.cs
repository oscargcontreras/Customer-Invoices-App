namespace CustomerInvoices_Backend.Domain.Constants
{
    public class StatusInvoicesConstant
    {
        public const string FirstReminder = "primerrecordatorio";
        public const string SecondReminder = "segundorecordatorio";
        public const string DisabledReminder = "desactivado";

        public static readonly List<string> All = [FirstReminder, SecondReminder, DisabledReminder];
    }
}
