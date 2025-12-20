namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Entities;

public class Card : DvlSqlEntityBase
{
    [PrimaryKey]
    public string CardId { get; set; }

    public string CorrelationId { get; set; }

    public User User { get; set; }

    public string UserId { get; set; }

    public string Mask { get; set; }

    public string Expiry { get; set; }

    public DateTime TimeStamp { get; set; }

    public string ExternalIdentifier { get; set; }

    public string Title { get; set; }

    public bool IsDefault { get; set; }

    public string PhoneNumber { get; set; }

    public string UzTokenCorrelationId { get; set; }

    public string CardHolderName { get; set; }

    public string IBAN { get; set; }

    public string CMSCardId { get; set; }

    public bool? AllowHrmAccess { get; set; }

    public int TryCount { get; set; }

    public string AccountId { get; set; }

    // only for digital cards in uzbekistan. Used to determine if card is activated in Humo.
    // should be moved to CardStatus after Card architecture development
    public bool? NeedsActivation { get; set; }

    public bool PinSent { get; set; }


    public bool IsCorporateCard { get; set; }

    public DateTime? DeleteTimeStamp { get; set; }

    public string CardBin { get; set; }

    public int? BankId { get; set; }

    public DateTime? ActivationDate { get; set; }

    public string AccountGUID { get; set; } = Guid.NewGuid().ToString();
}