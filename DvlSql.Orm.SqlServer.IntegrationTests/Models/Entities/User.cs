namespace DvlSql.Orm.SqlServer.IntegrationTests.Models.Entities;

public class User : DvlSqlEntityBase<string>
{
    public User()
    {
    }

    public List<Transfer> Transfers { get; set; }
    public List<Card> Cards { get; set; }
    public string LocalAuthenticationId { get; set; }

    public string ReferralUrl { get; set; }

    public string ReferralCode { get; set; }

    public int ReferralCount { get; set; }

    public string ReferrerUserName { get; set; }

    public string ReferrerUserId { get; set; }

    public DateTime? ReferrerSetTimestamp { get; set; }

    public DateTime TimeStamp { get; set; }


    public DateTime AgreementDate { get; set; }


    public int? LanguageId { get; set; }

    public string ImageId { get; set; }

    public int PasswordLength { get; set; }

    public DateTime PasswordTimeStamp { get; set; }

    public int ResetPasswordFailedCount { get; set; }


    public int LockoutCount { get; set; }


    public string SecretWord { get; set; }

    public DateTime? SecretWordLastUpdateDate { get; set; }

    public bool IsBlocked { get; set; }

    public DateTime? ChangePhoneNumberLastUnblockedDateTime { get; set; }


    public string CheckSecretWordBlocker { get; set; }

    public DateTime? AddSecretWordBLockTime { get; set; }

    public int AddSecretRetrie { get; set; }


    public int LoginAttemptRow { get; set; }

    public DateTime? LoginAttemptTimestamp { get; set; }

    public bool IsDublicate { get; set; }
}