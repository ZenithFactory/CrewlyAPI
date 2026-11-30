using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CrewlyAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "advertisers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(55)", maxLength: 55, nullable: false),
                    ProfilePath = table.Column<string>(type: "character varying(155)", maxLength: 155, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_advertisers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "awards",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Description = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Subdescription = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    Image = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_awards", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dc_server_badges",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    ClassName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Color = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    imgPath = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_badges", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dc_server_categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dc_server_grid",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    server_info_card = table.Column<int>(type: "integer", nullable: false),
                    news_card = table.Column<int>(type: "integer", nullable: false),
                    rating_card = table.Column<int>(type: "integer", nullable: false),
                    send_blup_card = table.Column<int>(type: "integer", nullable: false),
                    comments_card = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_grid", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dc_server_themes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ClassName = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_themes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "easter_egg",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    page = table.Column<string>(type: "text", nullable: false),
                    LocationClass = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    AvailableFrom = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AvailableUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_easter_egg", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "event_daily_rewards",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EventId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_daily_rewards", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "event_participants",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EventId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_participants", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "event_points",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EventId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_points", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "events",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "games",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    SupportServer = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_games", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_badges",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    imgPath = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_badges", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_grids",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    server_status_position = table.Column<int>(type: "integer", nullable: false),
                    about_server_position = table.Column<int>(type: "integer", nullable: false),
                    news_position = table.Column<int>(type: "integer", nullable: false),
                    gallery_position = table.Column<int>(type: "integer", nullable: false),
                    send_blups_panel_position = table.Column<int>(type: "integer", nullable: false),
                    links_position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_grids", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_playercount",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    gameserver_id = table.Column<int>(type: "integer", nullable: false),
                    playercount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_playercount", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "invite_levels",
                columns: table => new
                {
                    Level = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Threshold = table.Column<int>(type: "integer", nullable: false),
                    Reward = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invite_levels", x => x.Level);
                });

            migrationBuilder.CreateTable(
                name: "login_attempts",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Identifier = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Success = table.Column<bool>(type: "boolean", nullable: false),
                    UserAgent = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Message = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Ip = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_login_attempts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "maintenance_windows",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    startTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    endTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    isActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_maintenance_windows", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "shop_item_categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    category = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shop_item_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tags",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    usage_count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tags", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Password = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    AvatarURL = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValueSql: "'DefaultProfilePicture.png'"),
                    Discord = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false, defaultValueSql: "''"),
                    Description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    HighlightedPostCount = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "'2'"),
                    Disabled = table.Column<bool>(type: "boolean", nullable: false),
                    Blups = table.Column<float>(type: "real", nullable: false),
                    Verified = table.Column<bool>(type: "boolean", nullable: false),
                    Referral = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    RegDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PartnerLink = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    Moderator = table.Column<short>(type: "smallint", nullable: false),
                    GoogleID = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    DiscordID = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    Authentication = table.Column<string>(type: "text", nullable: false, defaultValueSql: "'email'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AdvertiserId = table.Column<int>(type: "integer", nullable: false),
                    ImgPath = table.Column<string>(type: "character varying(155)", maxLength: 155, nullable: false),
                    RedirectUrl = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Tier = table.Column<int>(type: "integer", nullable: false),
                    ViewTime = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AvailableTo = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ads_advertisers_AdvertiserId",
                        column: x => x.AdvertiserId,
                        principalTable: "advertisers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "event_quests",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EventId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    type = table.Column<string>(type: "text", nullable: false),
                    GoalCount = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "'1'"),
                    Reward = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_quests", x => x.id);
                    table.ForeignKey(
                        name: "EVENT_QUESTS_EVENT_ID_TO_EVETSID",
                        column: x => x.EventId,
                        principalTable: "events",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "shop_items",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    category_id = table.Column<int>(type: "integer", nullable: false),
                    type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    price = table.Column<int>(type: "integer", nullable: false),
                    item_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_custom = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shop_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_shop_items_shop_item_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "shop_item_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ad_views",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: true),
                    Viewed = table.Column<short>(type: "smallint", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ad_views", x => x.id);
                    table.ForeignKey(
                        name: "ad_views_ibfk_1",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dc_server",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DiscordInvite = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    DiscordGuildId = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    DiscordGuildName = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    DiscordGuildIcon = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    CategoryID = table.Column<int>(type: "integer", nullable: false),
                    BannerURL = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false, defaultValueSql: "'DefaultServerBanner.webp'"),
                    PartnerCode = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    Highlighted = table.Column<bool>(type: "boolean", nullable: false),
                    HighlightedUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Verified = table.Column<bool>(type: "boolean", nullable: false),
                    Disabled = table.Column<bool>(type: "boolean", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    purchased_badge_slots = table.Column<int>(type: "integer", nullable: false),
                    purchased_link_slots = table.Column<int>(type: "integer", nullable: false),
                    grid_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server", x => x.id);
                    table.ForeignKey(
                        name: "DCSERVERS_CATEGORIES_TO_CATEGORIESID",
                        column: x => x.CategoryID,
                        principalTable: "dc_server_categories",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "DCSERVERS_USERID_TO_USERS_ID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_dc_server_dc_server_grid_grid_id",
                        column: x => x.grid_id,
                        principalTable: "dc_server_grid",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "easter_egg_user_claims",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    EggId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_easter_egg_user_claims", x => x.id);
                    table.ForeignKey(
                        name: "EASTER_EGG_EGGID_TO_EGGSID",
                        column: x => x.EggId,
                        principalTable: "easter_egg",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "EASTER_EGG_USERID_TO_USERSID",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "forgotpasswords",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Token = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_forgotpasswords", x => x.id);
                    table.ForeignKey(
                        name: "FORGOT_PASSWORD_TO_USER",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "gameservers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    GameId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Motto = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true, defaultValueSql: "''"),
                    Description = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    Ip = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    DiscordServerId = table.Column<int>(type: "integer", nullable: true),
                    DiscordInvite = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    Logo = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    Banner = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Authenticated = table.Column<bool>(type: "boolean", nullable: false),
                    PurchasedGallerySlots = table.Column<int>(type: "integer", nullable: false),
                    purchased_badge_slots = table.Column<int>(type: "integer", nullable: false),
                    purchased_link_slots = table.Column<int>(type: "integer", nullable: false),
                    grid_id = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameservers", x => x.id);
                    table.ForeignKey(
                        name: "GAMESERVER_GRIDID_TO_GAMESERVER_GRIDSID",
                        column: x => x.grid_id,
                        principalTable: "gameserver_grids",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "GAMESERVER_USERID_TO_USERSID",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "gameservers_ibfk_1",
                        column: x => x.GameId,
                        principalTable: "games",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Body = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Data = table.Column<string>(type: "text", nullable: true),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_notifications_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "push_subscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    DeviceToken = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_push_subscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_push_subscriptions_users_id",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    token = table.Column<string>(type: "text", nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_refresh_tokens", x => x.id);
                    table.ForeignKey(
                        name: "FK_refresh_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sessions",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Token = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Ip = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sessions", x => x.id);
                    table.ForeignKey(
                        name: "session_userid_to_users_id",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "user_awards",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    AwardID = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_awards", x => x.id);
                    table.ForeignKey(
                        name: "USER_AWARDS_AWARD_TO_AWARDS",
                        column: x => x.AwardID,
                        principalTable: "awards",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "USER_AWARDS_USER_TO_USERS",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "user_favourite_games",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameID = table.Column<int>(type: "integer", nullable: false),
                    UserID = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_favourite_games", x => x.id);
                    table.ForeignKey(
                        name: "FK_user_favourite_games_games_GameID",
                        column: x => x.GameID,
                        principalTable: "games",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_favourite_games_users_UserID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_invite_level",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false),
                    AnimationShown = table.Column<bool>(type: "boolean", nullable: true, defaultValueSql: "'0'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_invite_level", x => new { x.UserId, x.Level });
                    table.ForeignKey(
                        name: "FK_invite_level",
                        column: x => x.Level,
                        principalTable: "invite_levels",
                        principalColumn: "Level");
                    table.ForeignKey(
                        name: "FK_userid_invite_level",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "user_invited",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    InvitedByUserID = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_invited", x => x.id);
                    table.ForeignKey(
                        name: "FK_user_invited_users_InvitedByUserID",
                        column: x => x.InvitedByUserID,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_invited_users_UserID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_notification_settings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    EnablePushNotifications = table.Column<bool>(type: "boolean", nullable: false),
                    EnableEmailNotifications = table.Column<bool>(type: "boolean", nullable: false),
                    EnableCommentNotifications = table.Column<bool>(type: "boolean", nullable: false),
                    EnableLikeNotifications = table.Column<bool>(type: "boolean", nullable: false),
                    EnableSystemNotifications = table.Column<bool>(type: "boolean", nullable: false),
                    EnableWeeklyStatNotifications = table.Column<bool>(type: "boolean", nullable: false),
                    EnableAdInteractions = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_notification_settings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_user_notification_settings_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_notifications",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false, comment: "0 Info\r\n1 Warning\r\n2 Sanction\r\n3 Success"),
                    Title = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Reason = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Message = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    AdminID = table.Column<int>(type: "integer", nullable: true),
                    Distributed = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Status = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Viewed = table.Column<bool>(type: "boolean", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_notifications", x => x.id);
                    table.ForeignKey(
                        name: "user_notifications_ibfk_1",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "user_reports",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ReportedId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_reports", x => x.id);
                    table.ForeignKey(
                        name: "user_reports_ibfk_1",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "user_reports_ibfk_2",
                        column: x => x.ReportedId,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "user_tag_interactions",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    TagId = table.Column<int>(type: "integer", nullable: false),
                    Weight = table.Column<float>(type: "real", nullable: false),
                    LastInteractedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_tag_interactions", x => new { x.UserId, x.TagId });
                    table.ForeignKey(
                        name: "FK_user_tag_interactions_tags_TagId",
                        column: x => x.TagId,
                        principalTable: "tags",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_tag_interactions_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "username_changes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    from_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    to_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_username_changes", x => x.id);
                    table.ForeignKey(
                        name: "username_changes_ibfk_1",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "verifyemails",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Token = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_verifyemails", x => x.id);
                    table.ForeignKey(
                        name: "FK_verifyemails_users_UserID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "adRewardViews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    AdId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_adRewardViews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_adRewardViews_ads_AdId",
                        column: x => x.AdId,
                        principalTable: "ads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_adRewardViews_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "adStatistics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AdId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Views = table.Column<int>(type: "integer", nullable: false),
                    Clicks = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_adStatistics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_adStatistics_ads_AdId",
                        column: x => x.AdId,
                        principalTable: "ads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "event_user_quests",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    EventQuestId = table.Column<int>(type: "integer", nullable: false),
                    Progress = table.Column<int>(type: "integer", nullable: false),
                    Completed = table.Column<bool>(type: "boolean", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_user_quests", x => x.id);
                    table.ForeignKey(
                        name: "EVENT_USER_QUESTS_QUESTID_TO_QUESTSID",
                        column: x => x.EventQuestId,
                        principalTable: "event_quests",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "EVENT_USER_QUESTS_USERID_TO_USERSID",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "purchased_items",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    shop_item_id = table.Column<int>(type: "integer", nullable: false),
                    category_id = table.Column<int>(type: "integer", nullable: false),
                    target_id = table.Column<int>(type: "integer", nullable: false),
                    purchased_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: true, defaultValueSql: "'0'"),
                    custom_data = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchased_items", x => x.id);
                    table.ForeignKey(
                        name: "purchased_items_ibfk_1",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "purchased_items_ibfk_2",
                        column: x => x.shop_item_id,
                        principalTable: "shop_items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "purchased_items_ibfk_3",
                        column: x => x.category_id,
                        principalTable: "shop_item_categories",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "dc_server_badge",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DCServerID = table.Column<int>(type: "integer", nullable: false),
                    BadgeID = table.Column<int>(type: "integer", nullable: false),
                    Visible = table.Column<bool>(type: "boolean", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_badge", x => x.id);
                    table.ForeignKey(
                        name: "DCSERVERBADGES_BADGEID_TO_BADGES_ID",
                        column: x => x.BadgeID,
                        principalTable: "dc_server_badges",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "DCSERVERBADGES_DCSERVERID_TO_DCSERVER_ID",
                        column: x => x.DCServerID,
                        principalTable: "dc_server",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "dc_server_blup_given",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DCServerID = table.Column<int>(type: "integer", nullable: false),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_blup_given", x => x.id);
                    table.ForeignKey(
                        name: "DCSERVERBLUPGIVEN_DCSERVERID_TO_DCSERVER_ID",
                        column: x => x.DCServerID,
                        principalTable: "dc_server",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "DCSERVERBLUPGIVEN_USERID_TO_USERS_ID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "dc_server_clap_given",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DCServerID = table.Column<int>(type: "integer", nullable: false),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_clap_given", x => x.id);
                    table.ForeignKey(
                        name: "DCSERVERCLAPGIVEN_DCSERVERID_TO_DCSERVER_ID",
                        column: x => x.DCServerID,
                        principalTable: "dc_server",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "DCSERVERCLAPGIVEN_USERID_TO_USERS_ID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "dc_server_comments",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    DCServerID = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_comments", x => x.id);
                    table.ForeignKey(
                        name: "DCSERVERCOMMENTS_DCSERVERID_TO_DC_SERVERID",
                        column: x => x.DCServerID,
                        principalTable: "dc_server",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "DCSERVERCOMMENTS_USERID_TO_USERID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "dc_server_rating",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DiscordServerId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_rating", x => x.id);
                    table.ForeignKey(
                        name: "FK_dc_server_rating_dc_server_DiscordServerId",
                        column: x => x.DiscordServerId,
                        principalTable: "dc_server",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_dc_server_rating_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dc_server_theme",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DCServerID = table.Column<int>(type: "integer", nullable: false),
                    DCServerThemeID = table.Column<int>(type: "integer", nullable: false),
                    Visible = table.Column<bool>(type: "boolean", nullable: false),
                    Datet = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_theme", x => x.id);
                    table.ForeignKey(
                        name: "DC_SERVER_THEME_DCSERVERID_TO_DC_SERVERS_ID",
                        column: x => x.DCServerID,
                        principalTable: "dc_server",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "DC_SERVER_THEME_DCSERVERTHEMEID_TO_DC_SERVER_THEMES_ID",
                        column: x => x.DCServerThemeID,
                        principalTable: "dc_server_themes",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "dc_server_wealth",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DCServerID = table.Column<int>(type: "integer", nullable: false),
                    Claps = table.Column<int>(type: "integer", nullable: false),
                    Blups = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_wealth", x => x.id);
                    table.ForeignKey(
                        name: "DCSERVERWEALTH_TO_DCSERVER_ID",
                        column: x => x.DCServerID,
                        principalTable: "dc_server",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "gameserver_administrators",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    AccessLevel = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "'3'"),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_administrators", x => x.id);
                    table.ForeignKey(
                        name: "GAMESERVER_ADMINISTORS_USERID_TO_USERSID",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "GAMESERVER_ADMINISTRATORS_GAMESERVERID_TO_GAMESERVERSID",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_analytics",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Views = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_analytics", x => x.id);
                    table.ForeignKey(
                        name: "GAMESERVER_ANALYTICS_GAMESERVERID_TO_GAMESERVERSID",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_badge_awards",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    gameserverId = table.Column<int>(type: "integer", nullable: false),
                    badgeId = table.Column<int>(type: "integer", nullable: false),
                    awardedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    isActive = table.Column<bool>(type: "boolean", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_badge_awards", x => x.id);
                    table.ForeignKey(
                        name: "FK_gameserver_badge_awards_gameserver_badges_badgeId",
                        column: x => x.badgeId,
                        principalTable: "gameserver_badges",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_gameserver_badge_awards_gameservers_gameserverId",
                        column: x => x.gameserverId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_blup_given",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_blup_given", x => x.id);
                    table.ForeignKey(
                        name: "GAMESERVER_BLUP_GIVEN_GAMESERVERID_TO_GAMESERVERS_ID",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "GAMESERVER_BLUP_GIVEN_USERIS_TO_USERSID",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_buttons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Url = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_buttons", x => x.Id);
                    table.ForeignKey(
                        name: "GAMESERVERBTNS_TO_GAMESERVERS_ID",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_comments",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    Likes = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_comments", x => x.id);
                    table.ForeignKey(
                        name: "FK_gameserver_comments_gameservers_GameServerId",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_gameserver_comments_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_gallery_images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    Path = table.Column<string>(type: "text", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_gallery_images", x => x.Id);
                    table.ForeignKey(
                        name: "FK_gameserver_gallery_images_gameservers_GameServerId",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    Url = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_images", x => x.Id);
                    table.ForeignKey(
                        name: "GAMESERVERIMGS_TO_GAMESERVERS_ID",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_logs",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    Action = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_logs", x => x.id);
                    table.ForeignKey(
                        name: "FK_gameserver_logs_gameservers_GameServerId",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_gameserver_logs_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_points",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_points", x => x.Id);
                    table.ForeignKey(
                        name: "GAMESERVERPOINTS_TO_GAMESERVER_ID",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_points_given",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_points_given", x => x.id);
                    table.ForeignKey(
                        name: "GAMESERVERPONTSGIVEN_GAMESERVER_TO_GAMESERVERID",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "GAMESERVERPONTSGIVEN_USERSID_TO_USERSID",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "gameserver_ratings",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_ratings", x => x.id);
                    table.ForeignKey(
                        name: "GAMESERVER_RATINS_TO_GANESERVERS_ID",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "GAMESERVER_RATINS_TO_USERID",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "gameserver_wealth",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameServerId = table.Column<int>(type: "integer", nullable: false),
                    Blups = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_wealth", x => x.id);
                    table.ForeignKey(
                        name: "GAMESERVER_WEALTH_GAMESERVERID_TO_GAMESERVERSID",
                        column: x => x.GameServerId,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "posts",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Body = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    Type = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, defaultValueSql: "'team-mate-finder'"),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModified = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Highlighted = table.Column<bool>(type: "boolean", nullable: false),
                    Highlighted_Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    Suspended = table.Column<bool>(type: "boolean", nullable: false),
                    GameID = table.Column<int>(type: "integer", nullable: true),
                    ServerID = table.Column<int>(type: "integer", nullable: true),
                    DiscordID = table.Column<int>(type: "integer", nullable: true),
                    Title = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    Likes = table.Column<int>(type: "integer", nullable: true),
                    HideDiscord = table.Column<bool>(type: "boolean", nullable: false),
                    Attachment = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Views = table.Column<int>(type: "integer", nullable: false),
                    BaseScore = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_posts", x => x.id);
                    table.ForeignKey(
                        name: "FK_posts_dc_server_DiscordID",
                        column: x => x.DiscordID,
                        principalTable: "dc_server",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "POSTS_GAMESERVERS_TO_GAMESERVERSID",
                        column: x => x.ServerID,
                        principalTable: "gameservers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "POSTS_USER_TO_USERS",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "posts_ibfk_1",
                        column: x => x.GameID,
                        principalTable: "games",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "shop_gift_transfers",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    purchased_item_id = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "text", nullable: true, defaultValueSql: "'pending'"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    transferred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shop_gift_transfers", x => x.id);
                    table.ForeignKey(
                        name: "shop_gift_transfers_ibfk_1",
                        column: x => x.purchased_item_id,
                        principalTable: "purchased_items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dc_server_comment_likes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CommentID = table.Column<int>(type: "integer", nullable: false),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_comment_likes", x => x.id);
                    table.ForeignKey(
                        name: "DC_SERVER_COMMENT_LIKES_COMMENTID_TO_DC_SERVER_COMMENTS_ID",
                        column: x => x.CommentID,
                        principalTable: "dc_server_comments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "DC_SERVER_COMMENT_LIKES_USERID_TO_USERS_ID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dc_server_rating_likes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    DcServerRatingId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dc_server_rating_likes", x => x.id);
                    table.ForeignKey(
                        name: "FK_dc_server_rating_likes_dc_server_rating_DcServerRatingId",
                        column: x => x.DcServerRatingId,
                        principalTable: "dc_server_rating",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_comments_likes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CommentID = table.Column<int>(type: "integer", nullable: false),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_comments_likes", x => x.id);
                    table.ForeignKey(
                        name: "FK_gameserver_comments_likes_gameserver_comments_CommentID",
                        column: x => x.CommentID,
                        principalTable: "gameserver_comments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_gameserver_comments_likes_users_UserID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gameserver_rating_likes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    GameserverRatingId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gameserver_rating_likes", x => x.id);
                    table.ForeignKey(
                        name: "FK_gameserver_rating_likes_gameserver_ratings_GameserverRating~",
                        column: x => x.GameserverRatingId,
                        principalTable: "gameserver_ratings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_gameserver_rating_likes_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "post_comments",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    PostID = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Deleted = table.Column<bool>(type: "boolean", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    parent_comment_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_post_comments", x => x.id);
                    table.ForeignKey(
                        name: "POST_COMMENTS_POST_TO_POSTS",
                        column: x => x.PostID,
                        principalTable: "posts",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "POST_COMMENTS_USER_TO_USERS",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "post_comments_ibfk_1",
                        column: x => x.parent_comment_id,
                        principalTable: "post_comments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "post_follows",
                columns: table => new
                {
                    PostId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_post_follows", x => new { x.PostId, x.UserId });
                    table.ForeignKey(
                        name: "FK_post_follows_posts_PostId",
                        column: x => x.PostId,
                        principalTable: "posts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_post_follows_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "post_likes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PostID = table.Column<int>(type: "integer", nullable: false),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_post_likes", x => x.id);
                    table.ForeignKey(
                        name: "POST_LIKES_POSTID_TO_POSTSID",
                        column: x => x.PostID,
                        principalTable: "posts",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "POST_LIKES_USERID_TO_USERID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "post_shares",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    PostId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_post_shares", x => x.id);
                    table.ForeignKey(
                        name: "FK_post_shares_posts_PostId",
                        column: x => x.PostId,
                        principalTable: "posts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_post_shares_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "post_tags",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    post_id = table.Column<int>(type: "integer", nullable: false),
                    tag_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_post_tags", x => x.id);
                    table.ForeignKey(
                        name: "FK_post_tags_posts_post_id",
                        column: x => x.post_id,
                        principalTable: "posts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_post_tags_tags_tag_id",
                        column: x => x.tag_id,
                        principalTable: "tags",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "reported_posts",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PostId = table.Column<int>(type: "integer", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reported_posts", x => x.id);
                    table.ForeignKey(
                        name: "FK_reported_posts_posts_PostId",
                        column: x => x.PostId,
                        principalTable: "posts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reported_posts_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_seen_posts",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    PostId = table.Column<int>(type: "integer", nullable: false),
                    SeenAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_seen_posts", x => new { x.UserId, x.PostId });
                    table.ForeignKey(
                        name: "FK_user_seen_posts_posts_PostId",
                        column: x => x.PostId,
                        principalTable: "posts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_seen_posts_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "post_comment_likes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CommentID = table.Column<int>(type: "integer", nullable: false),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_post_comment_likes", x => x.id);
                    table.ForeignKey(
                        name: "POST_COMMENT_LIKES_COMMENTID_TO_COMMENTSID",
                        column: x => x.CommentID,
                        principalTable: "post_comments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "POST_COMMENT_LIKES_USERID_TO_USERSID",
                        column: x => x.UserID,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "UserID",
                table: "ad_views",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_adRewardViews_AdId",
                table: "adRewardViews",
                column: "AdId");

            migrationBuilder.CreateIndex(
                name: "IX_adRewardViews_UserId",
                table: "adRewardViews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ads_AdvertiserId",
                table: "ads",
                column: "AdvertiserId");

            migrationBuilder.CreateIndex(
                name: "IX_adStatistics_AdId",
                table: "adStatistics",
                column: "AdId");

            migrationBuilder.CreateIndex(
                name: "DCSERVERS_CATEGORIES_TO_CATEGORIESID",
                table: "dc_server",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "DiscordInvite",
                table: "dc_server",
                column: "DiscordInvite",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dc_server_grid_id",
                table: "dc_server",
                column: "grid_id");

            migrationBuilder.CreateIndex(
                name: "UserID1",
                table: "dc_server",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "DCSERVERBADGES_BADGEID_TO_BADGES_ID",
                table: "dc_server_badge",
                column: "BadgeID");

            migrationBuilder.CreateIndex(
                name: "DCSERVERBADGES_DCSERVERID_TO_DCSERVER_ID",
                table: "dc_server_badge",
                column: "DCServerID");

            migrationBuilder.CreateIndex(
                name: "DCSERVERBLUPGIVEN_DCSERVERID_TO_DCSERVER_ID",
                table: "dc_server_blup_given",
                column: "DCServerID");

            migrationBuilder.CreateIndex(
                name: "DCSERVERBLUPGIVEN_USERID_TO_USERS_ID",
                table: "dc_server_blup_given",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "Name",
                table: "dc_server_categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "DCSERVERCLAPGIVEN_DCSERVERID_TO_DCSERVER_ID",
                table: "dc_server_clap_given",
                column: "DCServerID");

            migrationBuilder.CreateIndex(
                name: "DCSERVERCLAPGIVEN_USERID_TO_USERS_ID",
                table: "dc_server_clap_given",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "DC_SERVER_COMMENT_LIKES_COMMENTID_TO_DC_SERVER_COMMENTS_ID",
                table: "dc_server_comment_likes",
                column: "CommentID");

            migrationBuilder.CreateIndex(
                name: "DC_SERVER_COMMENT_LIKES_USERID_TO_USERS_ID",
                table: "dc_server_comment_likes",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "DCSERVERCOMMENTS_DCSERVERID_TO_DC_SERVERID",
                table: "dc_server_comments",
                column: "DCServerID");

            migrationBuilder.CreateIndex(
                name: "DCSERVERCOMMENTS_USERID_TO_USERID",
                table: "dc_server_comments",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_dc_server_rating_DiscordServerId",
                table: "dc_server_rating",
                column: "DiscordServerId");

            migrationBuilder.CreateIndex(
                name: "IX_dc_server_rating_UserId",
                table: "dc_server_rating",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_dc_server_rating_likes_DcServerRatingId",
                table: "dc_server_rating_likes",
                column: "DcServerRatingId");

            migrationBuilder.CreateIndex(
                name: "DC_SERVER_THEME_DCSERVERID_TO_DC_SERVERS_ID",
                table: "dc_server_theme",
                column: "DCServerID");

            migrationBuilder.CreateIndex(
                name: "DC_SERVER_THEME_DCSERVERTHEMEID_TO_DC_SERVER_THEMES_ID",
                table: "dc_server_theme",
                column: "DCServerThemeID");

            migrationBuilder.CreateIndex(
                name: "DCSERVERWEALTH_TO_DCSERVER_ID",
                table: "dc_server_wealth",
                column: "DCServerID");

            migrationBuilder.CreateIndex(
                name: "EASTER_EGG_EGGID_TO_EGGSID",
                table: "easter_egg_user_claims",
                column: "EggId");

            migrationBuilder.CreateIndex(
                name: "EASTER_EGG_USERID_TO_USERSID",
                table: "easter_egg_user_claims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "EVENT_QUESTS_EVENT_ID_TO_EVETSID",
                table: "event_quests",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "EVENT_USER_QUESTS_QUESTID_TO_QUESTSID",
                table: "event_user_quests",
                column: "EventQuestId");

            migrationBuilder.CreateIndex(
                name: "EVENT_USER_QUESTS_USERID_TO_USERSID",
                table: "event_user_quests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "FORGOT_PASSWORD_TO_USER",
                table: "forgotpasswords",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_ADMINISTORS_USERID_TO_USERSID",
                table: "gameserver_administrators",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_ADMINISTRATORS_GAMESERVERID_TO_GAMESERVERSID",
                table: "gameserver_administrators",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_ANALYTICS_GAMESERVERID_TO_GAMESERVERSID",
                table: "gameserver_analytics",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "GS_BADGE_AWARD_BADGEID",
                table: "gameserver_badge_awards",
                column: "badgeId");

            migrationBuilder.CreateIndex(
                name: "GS_BADGE_AWARD_GAMESERVERID",
                table: "gameserver_badge_awards",
                column: "gameserverId");

            migrationBuilder.CreateIndex(
                name: "GS_BADGE_AWARD_UNIQUE",
                table: "gameserver_badge_awards",
                columns: new[] { "gameserverId", "badgeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_BADGE_KEY",
                table: "gameserver_badges",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_BLUP_GIVEN_GAMESERVERID_TO_GAMESERVERS_ID",
                table: "gameserver_blup_given",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_BLUP_GIVEN_USERIS_TO_USERSID",
                table: "gameserver_blup_given",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVERBTNS_TO_GAMESERVERS_ID",
                table: "gameserver_buttons",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_COMMENTS_GAMESERVERID_TO_GAMESERVERSID",
                table: "gameserver_comments",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_COMMENTS_USERID_TO_USERSID",
                table: "gameserver_comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_gameserver_comments_likes_CommentID",
                table: "gameserver_comments_likes",
                column: "CommentID");

            migrationBuilder.CreateIndex(
                name: "IX_gameserver_comments_likes_UserID",
                table: "gameserver_comments_likes",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_gameserver_gallery_images_GameServerId",
                table: "gameserver_gallery_images",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVERIMGS_TO_GAMESERVERS_ID",
                table: "gameserver_images",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "IX_gameserver_logs_GameServerId",
                table: "gameserver_logs",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "IX_gameserver_logs_UserId",
                table: "gameserver_logs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVERPOINTS_TO_GAMESERVER_ID",
                table: "gameserver_points",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVERPONTSGIVEN_GAMESERVER_TO_GAMESERVERID",
                table: "gameserver_points_given",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVERPONTSGIVEN_USERSID_TO_USERSID",
                table: "gameserver_points_given",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_gameserver_rating_likes_GameserverRatingId",
                table: "gameserver_rating_likes",
                column: "GameserverRatingId");

            migrationBuilder.CreateIndex(
                name: "IX_gameserver_rating_likes_UserId_GameserverRatingId",
                table: "gameserver_rating_likes",
                columns: new[] { "UserId", "GameserverRatingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_RATINS_TO_GANESERVERS_ID",
                table: "gameserver_ratings",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_RATINS_TO_USERID",
                table: "gameserver_ratings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_WEALTH_GAMESERVERID_TO_GAMESERVERSID",
                table: "gameserver_wealth",
                column: "GameServerId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_GAMEID_TO_GAMESID",
                table: "gameservers",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_GRIDID_TO_GAMESERVER_GRIDSID",
                table: "gameservers",
                column: "grid_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "GAMESERVER_USERID_TO_USERSID",
                table: "gameservers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "Name1",
                table: "gameservers",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_maintenance_windows_startTime_endTime_isActive",
                table: "maintenance_windows",
                columns: new[] { "startTime", "endTime", "isActive" });

            migrationBuilder.CreateIndex(
                name: "IX_notifications_UserId_IsRead",
                table: "notifications",
                columns: new[] { "UserId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "POST_COMMENT_LIKES_COMMENTID_TO_COMMENTSID",
                table: "post_comment_likes",
                column: "CommentID");

            migrationBuilder.CreateIndex(
                name: "POST_COMMENT_LIKES_USERID_TO_USERSID",
                table: "post_comment_likes",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "parent_comment_id",
                table: "post_comments",
                column: "parent_comment_id");

            migrationBuilder.CreateIndex(
                name: "POST_COMMENTS_POST_TO_POSTS",
                table: "post_comments",
                column: "PostID");

            migrationBuilder.CreateIndex(
                name: "POST_COMMENTS_USER_TO_USERS",
                table: "post_comments",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_post_follows_UserId",
                table: "post_follows",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "POST_LIKES_POSTID_TO_POSTSID",
                table: "post_likes",
                column: "PostID");

            migrationBuilder.CreateIndex(
                name: "POST_LIKES_USERID_TO_USERID",
                table: "post_likes",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_post_shares_PostId",
                table: "post_shares",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_post_shares_UserId",
                table: "post_shares",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PostTags_PostId",
                table: "post_tags",
                column: "post_id");

            migrationBuilder.CreateIndex(
                name: "IX_PostTags_TagId",
                table: "post_tags",
                column: "tag_id");

            migrationBuilder.CreateIndex(
                name: "IX_posts_DiscordID",
                table: "posts",
                column: "DiscordID");

            migrationBuilder.CreateIndex(
                name: "POST_GAME_TO_GAMES",
                table: "posts",
                column: "GameID");

            migrationBuilder.CreateIndex(
                name: "POSTS_GAMESERVERS_TO_GAMESERVERSID",
                table: "posts",
                column: "ServerID");

            migrationBuilder.CreateIndex(
                name: "POSTS_USER_TO_USERS",
                table: "posts",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "category_id",
                table: "purchased_items",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "shop_item_id",
                table: "purchased_items",
                column: "shop_item_id");

            migrationBuilder.CreateIndex(
                name: "user_id",
                table: "purchased_items",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_push_subscriptions_UserId",
                table: "push_subscriptions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UX_push_subscriptions_DeviceToken",
                table: "push_subscriptions",
                column: "DeviceToken",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_refresh_tokens_user_id",
                table: "refresh_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_reported_posts_PostId",
                table: "reported_posts",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_reported_posts_UserId",
                table: "reported_posts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "session_userid_to_users_id",
                table: "sessions",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "purchased_item_id",
                table: "shop_gift_transfers",
                column: "purchased_item_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "item_key",
                table: "shop_items",
                column: "item_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_shop_items_category_id",
                table: "shop_items",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_Name",
                table: "tags",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tags_UsageCount",
                table: "tags",
                column: "usage_count");

            migrationBuilder.CreateIndex(
                name: "USER_AWARDS_AWARD_TO_AWARDS",
                table: "user_awards",
                column: "AwardID");

            migrationBuilder.CreateIndex(
                name: "USER_AWARDS_USER_TO_USERS",
                table: "user_awards",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "USER_FAVOURITE_GAMES_GAMES_ID",
                table: "user_favourite_games",
                column: "GameID");

            migrationBuilder.CreateIndex(
                name: "USER_FAVOURITE_GAMES_USER_ID",
                table: "user_favourite_games",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "FK_invite_level",
                table: "user_invite_level",
                column: "Level");

            migrationBuilder.CreateIndex(
                name: "USER_INVITED_TO_USERSID",
                table: "user_invited",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "USERS_INVITE_INVITEDBY_TO_USERSID",
                table: "user_invited",
                column: "InvitedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_user_notification_settings_UserId",
                table: "user_notification_settings",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "USERS_NOTIFICATIONS_ADMIN_ID",
                table: "user_notifications",
                column: "AdminID");

            migrationBuilder.CreateIndex(
                name: "USERS_NOTIFICATIONS_USERS_USERID",
                table: "user_notifications",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_user_reports_ReportedId",
                table: "user_reports",
                column: "ReportedId");

            migrationBuilder.CreateIndex(
                name: "IX_user_reports_UserId",
                table: "user_reports",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_user_seen_posts_PostId",
                table: "user_seen_posts",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_user_tag_interactions_TagId",
                table: "user_tag_interactions",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_username_changes_user_id",
                table: "username_changes",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "Username",
                table: "users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "VERIFYEMAILS_USER_TO_USERS",
                table: "verifyemails",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ad_views");

            migrationBuilder.DropTable(
                name: "adRewardViews");

            migrationBuilder.DropTable(
                name: "adStatistics");

            migrationBuilder.DropTable(
                name: "dc_server_badge");

            migrationBuilder.DropTable(
                name: "dc_server_blup_given");

            migrationBuilder.DropTable(
                name: "dc_server_clap_given");

            migrationBuilder.DropTable(
                name: "dc_server_comment_likes");

            migrationBuilder.DropTable(
                name: "dc_server_rating_likes");

            migrationBuilder.DropTable(
                name: "dc_server_theme");

            migrationBuilder.DropTable(
                name: "dc_server_wealth");

            migrationBuilder.DropTable(
                name: "easter_egg_user_claims");

            migrationBuilder.DropTable(
                name: "event_daily_rewards");

            migrationBuilder.DropTable(
                name: "event_participants");

            migrationBuilder.DropTable(
                name: "event_points");

            migrationBuilder.DropTable(
                name: "event_user_quests");

            migrationBuilder.DropTable(
                name: "forgotpasswords");

            migrationBuilder.DropTable(
                name: "gameserver_administrators");

            migrationBuilder.DropTable(
                name: "gameserver_analytics");

            migrationBuilder.DropTable(
                name: "gameserver_badge_awards");

            migrationBuilder.DropTable(
                name: "gameserver_blup_given");

            migrationBuilder.DropTable(
                name: "gameserver_buttons");

            migrationBuilder.DropTable(
                name: "gameserver_comments_likes");

            migrationBuilder.DropTable(
                name: "gameserver_gallery_images");

            migrationBuilder.DropTable(
                name: "gameserver_images");

            migrationBuilder.DropTable(
                name: "gameserver_logs");

            migrationBuilder.DropTable(
                name: "gameserver_playercount");

            migrationBuilder.DropTable(
                name: "gameserver_points");

            migrationBuilder.DropTable(
                name: "gameserver_points_given");

            migrationBuilder.DropTable(
                name: "gameserver_rating_likes");

            migrationBuilder.DropTable(
                name: "gameserver_wealth");

            migrationBuilder.DropTable(
                name: "login_attempts");

            migrationBuilder.DropTable(
                name: "maintenance_windows");

            migrationBuilder.DropTable(
                name: "notifications");

            migrationBuilder.DropTable(
                name: "post_comment_likes");

            migrationBuilder.DropTable(
                name: "post_follows");

            migrationBuilder.DropTable(
                name: "post_likes");

            migrationBuilder.DropTable(
                name: "post_shares");

            migrationBuilder.DropTable(
                name: "post_tags");

            migrationBuilder.DropTable(
                name: "push_subscriptions");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "reported_posts");

            migrationBuilder.DropTable(
                name: "sessions");

            migrationBuilder.DropTable(
                name: "shop_gift_transfers");

            migrationBuilder.DropTable(
                name: "user_awards");

            migrationBuilder.DropTable(
                name: "user_favourite_games");

            migrationBuilder.DropTable(
                name: "user_invite_level");

            migrationBuilder.DropTable(
                name: "user_invited");

            migrationBuilder.DropTable(
                name: "user_notification_settings");

            migrationBuilder.DropTable(
                name: "user_notifications");

            migrationBuilder.DropTable(
                name: "user_reports");

            migrationBuilder.DropTable(
                name: "user_seen_posts");

            migrationBuilder.DropTable(
                name: "user_tag_interactions");

            migrationBuilder.DropTable(
                name: "username_changes");

            migrationBuilder.DropTable(
                name: "verifyemails");

            migrationBuilder.DropTable(
                name: "ads");

            migrationBuilder.DropTable(
                name: "dc_server_badges");

            migrationBuilder.DropTable(
                name: "dc_server_comments");

            migrationBuilder.DropTable(
                name: "dc_server_rating");

            migrationBuilder.DropTable(
                name: "dc_server_themes");

            migrationBuilder.DropTable(
                name: "easter_egg");

            migrationBuilder.DropTable(
                name: "event_quests");

            migrationBuilder.DropTable(
                name: "gameserver_badges");

            migrationBuilder.DropTable(
                name: "gameserver_comments");

            migrationBuilder.DropTable(
                name: "gameserver_ratings");

            migrationBuilder.DropTable(
                name: "post_comments");

            migrationBuilder.DropTable(
                name: "purchased_items");

            migrationBuilder.DropTable(
                name: "awards");

            migrationBuilder.DropTable(
                name: "invite_levels");

            migrationBuilder.DropTable(
                name: "tags");

            migrationBuilder.DropTable(
                name: "advertisers");

            migrationBuilder.DropTable(
                name: "events");

            migrationBuilder.DropTable(
                name: "posts");

            migrationBuilder.DropTable(
                name: "shop_items");

            migrationBuilder.DropTable(
                name: "dc_server");

            migrationBuilder.DropTable(
                name: "gameservers");

            migrationBuilder.DropTable(
                name: "shop_item_categories");

            migrationBuilder.DropTable(
                name: "dc_server_categories");

            migrationBuilder.DropTable(
                name: "dc_server_grid");

            migrationBuilder.DropTable(
                name: "gameserver_grids");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "games");
        }
    }
}
