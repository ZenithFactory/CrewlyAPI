using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("users")]
[Index("Username", Name = "Username", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    [StringLength(255)]
    public string Email { get; set; } = null!;

    [StringLength(255)]
    public string Password { get; set; } = null!;

    [Column("AvatarURL")]
    [StringLength(255)]
    public string AvatarUrl { get; set; } = null!;

    [StringLength(64)]
    public string Discord { get; set; } = null!;

    [StringLength(255)]
    public string? Description { get; set; }

    public int HighlightedPostCount { get; set; }

    public bool Disabled { get; set; }

    public float Blups { get; set; }

    public bool Verified { get; set; }

    [StringLength(255)]
    public string? Referral { get; set; }

    [Column()]
    public DateTime RegDate { get; set; }

    [StringLength(128)]
    public string? PartnerLink { get; set; }

    public sbyte Moderator { get; set; }

    [Column("GoogleID")]
    [StringLength(64)]
    public string? GoogleId { get; set; }

    [Column("DiscordID")]
    [StringLength(64)]
    public string? DiscordId { get; set; }

    [Column()]
    public string Authentication { get; set; } = null!;

    [InverseProperty("User")]
    public virtual ICollection<AdView> AdViews { get; set; } = new List<AdView>();

    [InverseProperty("User")]
    public virtual ICollection<AdRewardView> AdRewardViews { get; set; } = new List<AdRewardView>();

    [InverseProperty("User")]
    public virtual DcServer? DcServer { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<DcServerBlupGiven> DcServerBlupGivens { get; set; } = new List<DcServerBlupGiven>();

    [InverseProperty("User")]
    public virtual ICollection<DcServerClapGiven> DcServerClapGivens { get; set; } = new List<DcServerClapGiven>();

    [InverseProperty("User")]
    public virtual ICollection<DcServerCommentLike> DcServerCommentLikes { get; set; } = new List<DcServerCommentLike>();

    [InverseProperty("User")]
    public virtual ICollection<DcServerComment> DcServerComments { get; set; } = new List<DcServerComment>();



    [InverseProperty("User")]
    public virtual ICollection<EasterEggUserClaim> EasterEggUserClaims { get; set; } = new List<EasterEggUserClaim>();

    [InverseProperty("User")]
    public virtual ICollection<EventUserQuest> EventUserQuests { get; set; } = new List<EventUserQuest>();

    [InverseProperty("User")]
    public virtual ICollection<Forgotpassword> Forgotpasswords { get; set; } = new List<Forgotpassword>();

    [InverseProperty("User")]
    public virtual ICollection<GameserverAdministrator> GameserverAdministrators { get; set; } = new List<GameserverAdministrator>();

    [InverseProperty("User")]
    public virtual ICollection<GameserverComment> GameserverComments { get; set; } = new List<GameserverComment>();

    [InverseProperty("User")]
    public virtual ICollection<GameserverCommentsLike> GameserverCommentLikes { get; set; } = new List<GameserverCommentsLike>();

    [InverseProperty("User")]
    public virtual ICollection<GameserverBlupGiven> GameserverBlupGivens { get; set; } = new List<GameserverBlupGiven>();

    [InverseProperty("User")]
    public virtual ICollection<GameserverPointsGiven> GameserverPointsGivens { get; set; } = new List<GameserverPointsGiven>();

    [InverseProperty("User")]
    public virtual ICollection<GameserverRating> GameserverRatings { get; set; } = new List<GameserverRating>();

    [InverseProperty("User")]
    public virtual ICollection<Gameserver> Gameservers { get; set; } = new List<Gameserver>();

    [InverseProperty("User")]
    public virtual ICollection<PostCommentLike> PostCommentLikes { get; set; } = new List<PostCommentLike>();

    [InverseProperty("User")]
    public virtual ICollection<PostComment> PostComments { get; set; } = new List<PostComment>();

    [InverseProperty("User")]
    public virtual ICollection<PostLike> PostLikes { get; set; } = new List<PostLike>();

    [InverseProperty("User")]
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    [InverseProperty("User")]
    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();

    [InverseProperty("User")]
    public virtual ICollection<UserAward> UserAwards { get; set; } = new List<UserAward>();

    [InverseProperty("User")]
    public virtual ICollection<UserInviteLevel> UserInviteLevels { get; set; } = new List<UserInviteLevel>();

    [InverseProperty("User")]
    public virtual ICollection<UserPurchasedItem> UserPurchasedItems { get; set; } = new List<UserPurchasedItem>();

    [InverseProperty("User")]
    public virtual ICollection<DcServerRating> DcServerRatings { get; set; } = new List<DcServerRating>();

    [InverseProperty("User")]
    public virtual ICollection<GameserverLog> GameserverLogs { get; set; } = new List<GameserverLog>();

    [InverseProperty("User")]
    public virtual ICollection<PostShare> PostShares { get; set; } = new List<PostShare>();

    [InverseProperty("User")]
    public virtual ICollection<ReportedPost> ReportedPosts { get; set; } = new List<ReportedPost>();

    [InverseProperty("User")]
    public virtual ICollection<UserFavouriteGame> UserFavouriteGames { get; set; } = new List<UserFavouriteGame>();

    [InverseProperty("User")]
    public virtual ICollection<UserInvited> UserInvitedsByUserId { get; set; } = new List<UserInvited>();

    [InverseProperty("InvitedByUser")]
    public virtual ICollection<UserInvited> UserInvitedsByInvitedByUserId { get; set; } = new List<UserInvited>();

    [InverseProperty("User")]
    public virtual ICollection<UserNotification> UserNotifications { get; set; } = new List<UserNotification>();

    [InverseProperty("User")]
    public virtual ICollection<UserReport> UserReportsByUserId { get; set; } = new List<UserReport>();

    [InverseProperty("ReportedUser")]
    public virtual ICollection<UserReport> UserReportsByReportedId { get; set; } = new List<UserReport>();

    [InverseProperty("User")]
    public virtual ICollection<Verifyemail> Verifyemails { get; set; } = new List<Verifyemail>();

    [InverseProperty("User")]
    public virtual ICollection<UsernameChange> UsernameChanges { get; set; } = new List<UsernameChange>();

    [InverseProperty("User")]
    public virtual UserNotificationSetting? NotificationSetting { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<PushSubscription> PushSubscriptions { get; set; } = new List<PushSubscription>();

    [InverseProperty("User")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty("User")]
    public ICollection<UserTagInteraction> UserTagInteractions { get; set; } = new List<UserTagInteraction>();
    
    [InverseProperty("User")]
    public ICollection<UserSeenPost> UserSeenPosts { get; set; } = new List<UserSeenPost>();
}
