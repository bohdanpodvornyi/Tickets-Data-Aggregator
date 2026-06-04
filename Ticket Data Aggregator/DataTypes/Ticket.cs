namespace Ticket_Data_Aggregator.DataTypes
{
    internal record struct Ticket(string Title, DateTime Date, DateTime Time)
    {
        public override string ToString()
        {
            return $"{Title,-40}| {Date.ToString("dd/MM/yyyy")} | {Time.ToString("HH:mm")}";
        }
    }
}
