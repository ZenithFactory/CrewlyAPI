using Microsoft.EntityFrameworkCore;
using CrewlyAPI.Models;

namespace CrewlyAPI.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public virtual DbSet<AdView> AdViews { get; set; }

    public virtual DbSet<Award> Awards { get; set; }

    public virtual DbSet<DcServer> DcServers { get; set; }

    public virtual DbSet<DcServerBadge> DcServerBadges { get; set; }

    public virtual DbSet<DcServerBadge1> DcServerBadges1 { get; set; }

    public virtual DbSet<DcServerBlupGiven> DcServerBlupGivens { get; set; }

    public virtual DbSet<DcServerCategory> DcServerCategories { get; set; }

    public virtual DbSet<DcServerClapGiven> DcServerClapGivens { get; set; }

    public virtual DbSet<DcServerComment> DcServerComments { get; set; }

    public virtual DbSet<DcServerCommentLike> DcServerCommentLikes { get; set; }

    public virtual DbSet<DcServerRating> DcServerRatings { get; set; }
    
    public virtual DbSet<DcServerRatingLike> DcServerRatingLikes { get; set; }

    public virtual DbSet<ShopItemCategory> ShopItemCategories { get; set; }

    public virtual DbSet<DcServerTheme> DcServerThemes { get; set; }

    public virtual DbSet<DcServerTheme1> DcServerThemes1 { get; set; }

    public virtual DbSet<DcServerWealth> DcServerWealths { get; set; }

    public virtual DbSet<EasterEgg> EasterEggs { get; set; }

    public virtual DbSet<EasterEggUserClaim> EasterEggUserClaims { get; set; }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<EventDailyReward> EventDailyRewards { get; set; }

    public virtual DbSet<EventParticipant> EventParticipants { get; set; }

    public virtual DbSet<EventPoint> EventPoints { get; set; }

    public virtual DbSet<EventQuest> EventQuests { get; set; }

    public virtual DbSet<EventUserQuest> EventUserQuests { get; set; }

    public virtual DbSet<Forgotpassword> Forgotpasswords { get; set; }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<Gameserver> Gameservers { get; set; }

    public virtual DbSet<GameserverAdministrator> GameserverAdministrators { get; set; }

    public virtual DbSet<GameserverAnalytic> GameserverAnalytics { get; set; }

    public virtual DbSet<GameserverBlupGiven> GameserverBlupGivens { get; set; }

    public virtual DbSet<GameserverButton> GameserverButtons { get; set; }

    public virtual DbSet<GameserverComment> GameserverComments { get; set; }

    public virtual DbSet<GameserverCommentsLike> GameserverCommentsLikes { get; set; }

    public virtual DbSet<GameserverImage> GameserverImages { get; set; }

    public virtual DbSet<GameserverLog> GameserverLogs { get; set; }

    public virtual DbSet<GameserverPlayercount> GameserverPlayercounts { get; set; }

    public virtual DbSet<GameserverPoint> GameserverPoints { get; set; }

    public virtual DbSet<GameserverPointsGiven> GameserverPointsGivens { get; set; }

    public virtual DbSet<GameserverRating> GameserverRatings { get; set; }

    public virtual DbSet<GameserverRatingLike> GameserverRatingLikes { get; set; }

    public virtual DbSet<GameserverWealth> GameserverWealths { get; set; }

    public virtual DbSet<GameserverGalleryImage> GameserverGalleryImages { get; set; }

    public virtual DbSet<GameserverGrid> GameserverGrids { get; set; }

    public virtual DbSet<GameserverBadge> GameserverBadges { get; set; }

    public virtual DbSet<GameserverBadgeAward> GameserverBadgeAwards { get; set; }

    public virtual DbSet<InviteLevel> InviteLevels { get; set; }

    public virtual DbSet<LoginAttempt> LoginAttempts { get; set; }

    public virtual DbSet<Post> Posts { get; set; }

    public virtual DbSet<PostComment> PostComments { get; set; }

    public virtual DbSet<PostCommentLike> PostCommentLikes { get; set; }

    public virtual DbSet<PostLike> PostLikes { get; set; }

    public virtual DbSet<PostShare> PostShares { get; set; }

    public virtual DbSet<PostTag> PostTags { get; set; }

    public virtual DbSet<ReportedPost> ReportedPosts { get; set; }

    public virtual DbSet<PostFollow> PostFollows { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public virtual DbSet<ShopGiftTransfer> ShopGiftTransfers { get; set; }

    public virtual DbSet<ShopItem> ShopItems { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAward> UserAwards { get; set; }

    public virtual DbSet<UserFavouriteGame> UserFavouriteGames { get; set; }

    public virtual DbSet<UserInviteLevel> UserInviteLevels { get; set; }

    public virtual DbSet<UserInvited> UserInviteds { get; set; }

    public virtual DbSet<UserNotification> UserNotifications { get; set; }

    public virtual DbSet<UserPurchasedItem> UserPurchasedItems { get; set; }

    public virtual DbSet<UserReport> UserReports { get; set; }

    public virtual DbSet<Verifyemail> Verifyemails { get; set; }

    public virtual DbSet<UsernameChange> UsernameChanges { get; set; }
    
    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Advertiser> Advertisers { get; set; }
    
    public virtual DbSet<AdStatistic> AdStatistics { get; set; }

    public virtual DbSet<Ad> Ads { get; set; }

    public virtual DbSet<AdRewardView> AdRewardViews { get; set; }
    
    public virtual DbSet<DcServerGrid> DcServerGrids { get; set; }

    public virtual DbSet<MaintenanceWindow> MaintenanceWindows { get; set; }
    
    public virtual DbSet<Tag> Tags { get; set; }

    public virtual DbSet<UserNotificationSetting> UserNotificationSettings { get; set; }

    public virtual DbSet<PushSubscription> PushSubscriptions { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }
    
    public virtual DbSet<UserTagInteraction> UserTagInteractions { get; set; }
    
    public virtual DbSet<UserSeenPost> UserSeenPosts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MaintenanceWindow>()
            .HasIndex(m => new { m.StartTime, m.EndTime, m.IsActive });

        modelBuilder.Entity<AdView>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.User).WithMany(p => p.AdViews)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ad_views_ibfk_1");
        });

        modelBuilder.Entity<Award>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<DcServer>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.BannerUrl).HasDefaultValueSql("'DefaultServerBanner.webp'");

            entity.HasOne(d => d.Category).WithMany(p => p.DcServers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERS_CATEGORIES_TO_CATEGORIESID");

            entity.HasOne(d => d.User).WithOne(p => p.DcServer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERS_USERID_TO_USERS_ID");
        });

        modelBuilder.Entity<DcServerBadge>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.Badge).WithMany(p => p.DcServerBadges)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERBADGES_BADGEID_TO_BADGES_ID");

            entity.HasOne(d => d.Dcserver).WithMany(p => p.DcServerBadges)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERBADGES_DCSERVERID_TO_DCSERVER_ID");
        });

        modelBuilder.Entity<DcServerBadge1>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<DcServerBlupGiven>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.Dcserver).WithMany(p => p.DcServerBlupGivens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERBLUPGIVEN_DCSERVERID_TO_DCSERVER_ID");

            entity.HasOne(d => d.User).WithMany(p => p.DcServerBlupGivens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERBLUPGIVEN_USERID_TO_USERS_ID");
        });

        modelBuilder.Entity<DcServerCategory>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<DcServerClapGiven>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.Dcserver).WithMany(p => p.DcServerClapGivens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERCLAPGIVEN_DCSERVERID_TO_DCSERVER_ID");

            entity.HasOne(d => d.User).WithMany(p => p.DcServerClapGivens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERCLAPGIVEN_USERID_TO_USERS_ID");
        });

        modelBuilder.Entity<DcServerComment>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.Dcserver).WithMany(p => p.DcServerComments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERCOMMENTS_DCSERVERID_TO_DC_SERVERID");

            entity.HasOne(d => d.User).WithMany(p => p.DcServerComments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERCOMMENTS_USERID_TO_USERID");
        });

        modelBuilder.Entity<DcServerCommentLike>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.Comment).WithMany(p => p.DcServerCommentLikes)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("DC_SERVER_COMMENT_LIKES_COMMENTID_TO_DC_SERVER_COMMENTS_ID");

            entity.HasOne(d => d.User).WithMany(p => p.DcServerCommentLikes)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("DC_SERVER_COMMENT_LIKES_USERID_TO_USERS_ID");
        });

        modelBuilder.Entity<DcServerRating>(entity =>
        {
            entity.HasKey(e => e.Id);

        });



        modelBuilder.Entity<DcServerTheme>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.Dcserver).WithMany(p => p.DcServerThemes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DC_SERVER_THEME_DCSERVERID_TO_DC_SERVERS_ID");

            entity.HasOne(d => d.DcserverTheme).WithMany(p => p.DcServerThemes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DC_SERVER_THEME_DCSERVERTHEMEID_TO_DC_SERVER_THEMES_ID");
        });

        modelBuilder.Entity<DcServerTheme1>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<DcServerWealth>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.Dcserver).WithMany(p => p.DcServerWealths)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DCSERVERWEALTH_TO_DCSERVER_ID");
        });

        modelBuilder.Entity<EasterEgg>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<EasterEggUserClaim>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.Egg).WithMany(p => p.EasterEggUserClaims)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EASTER_EGG_EGGID_TO_EGGSID");

            entity.HasOne(d => d.User).WithMany(p => p.EasterEggUserClaims)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EASTER_EGG_USERID_TO_USERSID");
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<EventDailyReward>(entity =>
        {
            entity.HasKey(e => e.Id);

        });

        modelBuilder.Entity<EventParticipant>(entity =>
        {
            entity.HasKey(e => e.Id);

        });

        modelBuilder.Entity<EventPoint>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<EventQuest>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.GoalCount).HasDefaultValueSql("'1'");

            entity.HasOne(d => d.Event).WithMany(p => p.EventQuests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EVENT_QUESTS_EVENT_ID_TO_EVETSID");
        });

        modelBuilder.Entity<EventUserQuest>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.EventQuest).WithMany(p => p.EventUserQuests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EVENT_USER_QUESTS_QUESTID_TO_QUESTSID");

            entity.HasOne(d => d.User).WithMany(p => p.EventUserQuests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EVENT_USER_QUESTS_USERID_TO_USERSID");
        });

        modelBuilder.Entity<Forgotpassword>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.User).WithMany(p => p.Forgotpasswords)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FORGOT_PASSWORD_TO_USER");
        });

        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<Gameserver>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Motto).HasDefaultValueSql("''");

            entity.HasOne(d => d.Game).WithMany(p => p.Gameservers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("gameservers_ibfk_1");

            entity.HasOne(d => d.User).WithMany(p => p.Gameservers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("GAMESERVER_USERID_TO_USERSID");

            entity.HasOne(d => d.Grid).WithOne(p => p.Gameserver)
                .HasForeignKey<Gameserver>(d => d.GridId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GAMESERVER_GRIDID_TO_GAMESERVER_GRIDSID");
        });

        modelBuilder.Entity<GameserverAdministrator>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.AccessLevel).HasDefaultValueSql("'3'");

            entity.HasOne(d => d.GameServer).WithMany(p => p.GameserverAdministrators)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GAMESERVER_ADMINISTRATORS_GAMESERVERID_TO_GAMESERVERSID");

            entity.HasOne(d => d.User).WithMany(p => p.GameserverAdministrators)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("GAMESERVER_ADMINISTORS_USERID_TO_USERSID");
        });

        modelBuilder.Entity<GameserverAnalytic>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.GameServer).WithMany(p => p.GameserverAnalytics)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GAMESERVER_ANALYTICS_GAMESERVERID_TO_GAMESERVERSID");
        });

        modelBuilder.Entity<GameserverBlupGiven>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.GameServer).WithMany(p => p.GameserverBlupGivens)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GAMESERVER_BLUP_GIVEN_GAMESERVERID_TO_GAMESERVERS_ID");

            entity.HasOne(d => d.User).WithMany(p => p.GameserverBlupGivens)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("GAMESERVER_BLUP_GIVEN_USERIS_TO_USERSID");
        });

        modelBuilder.Entity<GameserverButton>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.GameServer).WithMany(p => p.GameserverButtons)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GAMESERVERBTNS_TO_GAMESERVERS_ID");
        });

        modelBuilder.Entity<GameserverComment>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.GameServer)
                .WithMany(p => p.GameserverComments)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GameserverCommentsLike>(entity =>
        {
            entity.HasKey(e => e.Id);

        });

        modelBuilder.Entity<GameserverImage>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.GameServer).WithMany(p => p.GameserverImages)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GAMESERVERIMGS_TO_GAMESERVERS_ID");
        });

        modelBuilder.Entity<GameserverLog>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.GameServer)
                .WithMany(p => p.GameserverLogs)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GameserverPlayercount>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<GameserverPoint>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.GameServer).WithMany(p => p.GameserverPoints)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GAMESERVERPOINTS_TO_GAMESERVER_ID");
        });

        modelBuilder.Entity<GameserverPointsGiven>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.GameServer).WithMany(p => p.GameserverPointsGivens)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GAMESERVERPONTSGIVEN_GAMESERVER_TO_GAMESERVERID");

            entity.HasOne(d => d.User).WithMany(p => p.GameserverPointsGivens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("GAMESERVERPONTSGIVEN_USERSID_TO_USERSID");
        });

        modelBuilder.Entity<GameserverRating>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.GameServer).WithMany(p => p.GameserverRatings)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GAMESERVER_RATINS_TO_GANESERVERS_ID");

            entity.HasOne(d => d.User).WithMany(p => p.GameserverRatings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("GAMESERVER_RATINS_TO_USERID");
        });

        modelBuilder.Entity<GameserverGrid>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<GameserverWealth>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.GameServer).WithMany(p => p.GameserverWealths)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("GAMESERVER_WEALTH_GAMESERVERID_TO_GAMESERVERSID");
        });

        modelBuilder.Entity<InviteLevel>(entity =>
        {
            entity.HasKey(e => e.Level);
        });

        modelBuilder.Entity<LoginAttempt>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.HighlightedTimestamp)
                .ValueGeneratedOnAddOrUpdate();
            entity.Property(e => e.Type).HasDefaultValueSql("'team-mate-finder'");

            entity.HasOne(d => d.Game).WithMany(p => p.Posts).HasConstraintName("posts_ibfk_1");

            entity.HasOne(d => d.Server).WithMany(p => p.Posts).OnDelete(DeleteBehavior.Cascade).HasConstraintName("POSTS_GAMESERVERS_TO_GAMESERVERSID");

            entity.HasOne(d => d.User).WithMany(p => p.Posts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("POSTS_USER_TO_USERS");
        });

        modelBuilder.Entity<PostComment>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.ParentComment).WithMany(p => p.InverseParentComment)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("post_comments_ibfk_1");

            entity.HasOne(d => d.Post).WithMany(p => p.PostComments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("POST_COMMENTS_POST_TO_POSTS");

            entity.HasOne(d => d.User).WithMany(p => p.PostComments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("POST_COMMENTS_USER_TO_USERS");
        });

        modelBuilder.Entity<PostCommentLike>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.Comment).WithMany(p => p.PostCommentLikes)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("POST_COMMENT_LIKES_COMMENTID_TO_COMMENTSID");

            entity.HasOne(d => d.User).WithMany(p => p.PostCommentLikes)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("POST_COMMENT_LIKES_USERID_TO_USERSID");
        });

        modelBuilder.Entity<PostLike>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.Post).WithMany(p => p.PostLikes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("POST_LIKES_POSTID_TO_POSTSID");

            entity.HasOne(d => d.User).WithMany(p => p.PostLikes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("POST_LIKES_USERID_TO_USERID");
        });

        modelBuilder.Entity<PostShare>(entity =>
        {
            entity.HasKey(e => e.Id);

        });

        modelBuilder.Entity<PostTag>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<ReportedPost>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<PostFollow>()
            .HasKey(pf => new { pf.PostId, pf.UserId });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.User).WithMany(p => p.Sessions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("session_userid_to_users_id");
        });

        modelBuilder.Entity<ShopGiftTransfer>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Status).HasDefaultValueSql("'pending'");

            entity.HasOne(d => d.PurchasedItem).WithOne(p => p.ShopGiftTransfer)
                .HasForeignKey<ShopGiftTransfer>(d => d.PurchasedItemId)
                .HasConstraintName("shop_gift_transfers_ibfk_1");
        });

        modelBuilder.Entity<ShopItem>(entity =>
        {
            entity.HasKey(e => e.Id);

        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Authentication).HasDefaultValueSql("'email'");
            entity.Property(e => e.AvatarUrl).HasDefaultValueSql("'DefaultProfilePicture.png'");
            entity.Property(e => e.Discord).HasDefaultValueSql("''");
            entity.Property(e => e.HighlightedPostCount).HasDefaultValueSql("'2'");
        });

        modelBuilder.Entity<UserAward>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.Award).WithMany(p => p.UserAwards)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("USER_AWARDS_AWARD_TO_AWARDS");

            entity.HasOne(d => d.User).WithMany(p => p.UserAwards)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("USER_AWARDS_USER_TO_USERS");
        });

        modelBuilder.Entity<UserFavouriteGame>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<UserInviteLevel>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.Level });

            entity.Property(e => e.AnimationShown).HasDefaultValueSql("'0'");

            entity.HasOne(d => d.LevelNavigation).WithMany(p => p.UserInviteLevels)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_invite_level");

            entity.HasOne(d => d.User).WithMany(p => p.UserInviteLevels)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_userid_invite_level");
        });

        modelBuilder.Entity<UserInvited>(entity =>
        {
            entity.HasKey(e => e.Id);

        });

        modelBuilder.Entity<UserNotification>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Type).HasComment("0 Info\r\n1 Warning\r\n2 Sanction\r\n3 Success");

            entity.HasOne(d => d.User).WithMany(p => p.UserNotifications)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_notifications_ibfk_1");
        });

        modelBuilder.Entity<UserPurchasedItem>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.IsActive).HasDefaultValueSql("'0'");

            entity.HasOne(d => d.ShopItem).WithMany(p => p.UserPurchasedItems).HasConstraintName("purchased_items_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.UserPurchasedItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchased_items_ibfk_1");
                
            entity.HasOne(d => d.Category).WithMany(p => p.PurchasedItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchased_items_ibfk_3");
        });

        modelBuilder.Entity<UserReport>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.User).WithMany(p => p.UserReportsByUserId)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_reports_ibfk_1");

            entity.HasOne(d => d.ReportedUser).WithMany(p => p.UserReportsByReportedId)
                .HasForeignKey(d => d.ReportedId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_reports_ibfk_2");
        });

        modelBuilder.Entity<Verifyemail>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<UsernameChange>(entity =>
        {
            entity.HasKey(e => e.Id);


            entity.HasOne(d => d.User).WithMany(p => p.UsernameChanges)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("username_changes_ibfk_1");
        });

        modelBuilder.Entity<PushSubscription>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.User)
                .WithMany(p => p.PushSubscriptions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_push_subscriptions_users_id");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(n => new { n.UserId, n.IsRead });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}