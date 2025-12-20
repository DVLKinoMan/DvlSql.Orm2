namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Entities;


public class Transfer : DvlSqlEntityBase
{
    [PrimaryKey]
    public string TransferId { get; set; }

    public DateTime SendTimeStamp { get; set; }

    public DateTime? ReceiveTimeStamp { get; set; }

    public User User { get; set; }

    public string UserId { get; set; }

    public string Platform { get; set; }

    public string DeviceToken { get; set; }

    public string SendingTransactionId { get; set; }

    public string ReceivingTransactionId { get; set; }

    public string DestinationExternalIdentifier { get; set; }

    public long Amount { get; set; }

    public bool IsCompleted { get; set; }

    public long Fee { get; set; }

    public Card SourceCard { get; set; }

    public string SourceCardId { get; set; }

    public Card DestinationCard { get; set; }

    public string DestinationCardId { get; set; }

    public string IpAddress { get; set; }

    public string DeviceId { get; set; }

    public bool IsBeingReceived { get; set; }

    public string Purpose { get; set; }

    public string MediaUrl { get; set; }

    public string LongMediaUrl { get; set; }

    public bool? FreeTransfer { get; set; }


    public Transfer()
    {
    }

    public long? CreditAmount { get; set; }


    public string CurrencyRateValueId { get; set; }

    public int CoreZoidStatus { get; set; }
}