namespace CrewlyAPI.Shared.Utils.ResponseMessages;

public sealed class ResponseMessagesContainer
{
    public ErrorMessages Error { get; } = new();
    public InfoMessages Info { get; } = new();
}

public sealed class ErrorMessages
{
    public string ADMIN_ALREADY_ADDED => nameof(ADMIN_ALREADY_ADDED);
    public string ACCESS_DENIED => nameof(ACCESS_DENIED);
    public string ALREADY_EXISTS => nameof(ALREADY_EXISTS);
    public string DC_SERVER_INVITE_LINK_ALREADY_EXISTS => nameof(DC_SERVER_INVITE_LINK_ALREADY_EXISTS);
    public string DESCRIPTION_TOO_LONG_255 => nameof(DESCRIPTION_TOO_LONG_255);
    public string EMAIL_ALREADY_REGISTERED => nameof(EMAIL_ALREADY_REGISTERED);
    public string FORGOT_PASSWORD_TOKEN_ALREADY_SENT => nameof(FORGOT_PASSWORD_TOKEN_ALREADY_SENT);
    public string GAME_SERVER_REQUIRED => nameof(GAME_SERVER_REQUIRED);
    public string INVALID_CATEGORY => nameof(INVALID_CATEGORY);
    public string INVALID_TARGET => nameof(INVALID_TARGET);
    public string INVALID_CREDENTIALS => nameof(INVALID_CREDENTIALS);
    public string INVALID_DISCORD_INVITE => nameof(INVALID_DISCORD_INVITE);
    public string INVALID_DISCORD_INVITE_LINK => nameof(INVALID_DISCORD_INVITE_LINK);
    public string INVALID_GOOGLE_TOKEN => nameof(INVALID_GOOGLE_TOKEN);
    public string INVALID_PASSWORD => nameof(INVALID_PASSWORD);
    public string INVALID_THEME => nameof(INVALID_THEME);
    public string INVALID_TOKEN => nameof(INVALID_TOKEN);
    public string MAXIMUM_3_FAVOURITE_GAME => nameof(MAXIMUM_3_FAVOURITE_GAME);
    public string BADGE_NOT_FOUND => nameof(BADGE_NOT_FOUND);
    public string NOT_FOUND => nameof(NOT_FOUND);
    public string DC_SERVER_NOT_FOUND => nameof(DC_SERVER_NOT_FOUND);
    public string INVITE_ALREADY_EXISTS => nameof(INVITE_ALREADY_EXISTS);
    public string GUILD_ALREADY_EXISTS => nameof(GUILD_ALREADY_EXISTS);
    public string GAME_SERVER_NOT_FOUND => nameof(GAME_SERVER_NOT_FOUND);
    public string COMMENT_NOT_FOUND => nameof(COMMENT_NOT_FOUND);
    public string GAME_NOT_FOUND => nameof(GAME_NOT_FOUND);
    public string USER_NOT_FOUND => nameof(USER_NOT_FOUND);
    public string ADMIN_NOT_FOUND => nameof(ADMIN_NOT_FOUND);
    public string POST_NOT_FOUND => nameof(POST_NOT_FOUND);
    public string PURCHASED_ITEM_NOT_FOUND => nameof(PURCHASED_ITEM_NOT_FOUND);
    public string NOT_YOURS => nameof(NOT_YOURS);
    public string UNABLE_TO_GENERATE_UNIQUE_USERNAME => nameof(UNABLE_TO_GENERATE_UNIQUE_USERNAME);
    public string UNEXPECTED_ERROR_HAPPEND => nameof(UNEXPECTED_ERROR_HAPPEND);
    public string USER_ALREADY_HAS_DISCORD_SERVER => nameof(USER_ALREADY_HAS_DISCORD_SERVER);
    public string USER_DISABLED => nameof(USER_DISABLED);
    public string USER_UNVERIFIED => nameof(USER_UNVERIFIED);
    public string USERNAME_TAKEN => nameof(USERNAME_TAKEN);
    public string YOU_ALREADY_GAVE_BLUP_IN_THIS_MONTH => nameof(YOU_ALREADY_GAVE_BLUP_IN_THIS_MONTH);
    public string YOU_ALREADY_HAVE_GAME_SERVER => nameof(YOU_ALREADY_HAVE_GAME_SERVER);
    public string YOU_CANT_ADD_YOURSELF => nameof(YOU_CANT_ADD_YOURSELF);
    public string ALREADY_RATED => nameof(ALREADY_RATED);
    public string FIELD_REQUIRED => nameof(FIELD_REQUIRED);
    public string FIELD_NOT_REQUIRED => nameof(FIELD_NOT_REQUIRED);
    public string INVALID_LENGTH => nameof(INVALID_LENGTH);
    public string INVALID_LENGTH_MIN => nameof(INVALID_LENGTH_MIN);
    public string INVALID_LENGTH_MAX => nameof(INVALID_LENGTH_MAX);
    public string INVALID_URL => nameof(INVALID_URL);
    public string PASSWORDS_NOT_EQUAL => nameof(PASSWORDS_NOT_EQUAL);
    public string ONLY_GMAIL_REGISTRATION_ALLOWED => nameof(ONLY_GMAIL_REGISTRATION_ALLOWED);
    public string INVALID_URL_FORMAT => nameof(INVALID_URL_FORMAT);
    public string MUST_BETWEEN_1_TO_5 => nameof(MUST_BETWEEN_1_TO_5);
    public string MUST_BE_GREATER_THAN_0 => nameof(MUST_BE_GREATER_THAN_0);
    public string NO_AVAILABLE_AD => nameof(NO_AVAILABLE_AD);
    public string AD_VIEWING_IS_ALREADY_UNDERWAY => nameof(AD_VIEWING_IS_ALREADY_UNDERWAY);
    public string AD_DAILY_LIMIT_REACHED => nameof(AD_DAILY_LIMIT_REACHED);
    public string AD_COOLDOWN_ACTIVE => nameof(AD_COOLDOWN_ACTIVE);
    public string AD_VIEWING_NOT_FINISHED_OR_NOT_FOUND => nameof(AD_VIEWING_NOT_FINISHED_OR_NOT_FOUND);
    public string ALREADY_ACTIVE => nameof(ALREADY_ACTIVE);
    public string ALREADY_OWNED => nameof(ALREADY_OWNED);
    public string NOT_ENOUGH_BLUP => nameof(NOT_ENOUGH_BLUP);
    public string CANNOT_GIVE_BLUP_TO_OWN_SERVER => nameof(CANNOT_GIVE_BLUP_TO_OWN_SERVER);
    public string CUSTOM_DATA_REQUIRED => nameof(CUSTOM_DATA_REQUIRED);
    public string INVALID_CUSTOM_DATA => nameof(INVALID_CUSTOM_DATA);
    public string FILE_TOO_LARGE => nameof(FILE_TOO_LARGE);
    public string INVALID_FILE_TYPE => nameof(INVALID_FILE_TYPE);
    public string NO_IMAGE_PROVIDED => nameof(NO_IMAGE_PROVIDED);
    public string SHOP_ITEM_NOT_FOUND => nameof(SHOP_ITEM_NOT_FOUND);
    public string YOU_NEED_TO_LOGIN_TO_USE_THIS_FUNCTION => nameof(YOU_NEED_TO_LOGIN_TO_USE_THIS_FUNCTION);
    public string MAX_SLOTS_REACHED => nameof(MAX_SLOTS_REACHED);
    public string DC_SERVER_CARD_POSITIONS_MUST_BE_BETWEEN_1_AND_5 => nameof(DC_SERVER_CARD_POSITIONS_MUST_BE_BETWEEN_1_AND_5);
    public string DC_SERVER_CARD_POSITIONS_MUST_BE_UNIQUE => nameof(DC_SERVER_CARD_POSITIONS_MUST_BE_UNIQUE);
    public string INVALID_BLUP_AMOUNT => nameof(INVALID_BLUP_AMOUNT);
    public string INVALID_GRID_ORDER => nameof(INVALID_GRID_ORDER);
    public string INVALID_FILE_FORMAT => nameof(INVALID_FILE_FORMAT);
    public string FILE_NOT_FOUND => nameof(FILE_NOT_FOUND);
}

public sealed class InfoMessages
{
    public string DISCORD_CONNECTED => nameof(DISCORD_CONNECTED);
    public string POST_SHARED => nameof(POST_SHARED);
    public string SUCCESSFUL_EMAIL_ALREADY_SENT => nameof(SUCCESSFUL_EMAIL_ALREADY_SENT);
    public string SUCCESSFUL_LOGIN => nameof(SUCCESSFUL_LOGIN);
    public string SUCCESSFUL_LOGOUT => nameof(SUCCESSFUL_LOGOUT);
    public string SUCCESSFUL_REGISTRATION => nameof(SUCCESSFUL_REGISTRATION);
    public string SUCCESSFULLY_COMMENTED => nameof(SUCCESSFULLY_COMMENTED);
    public string SUCCESSFULLY_CREATED_DISCORD_SERVER => nameof(SUCCESSFULLY_CREATED_DISCORD_SERVER);
    public string SUCCESSFULLY_DELETED => nameof(SUCCESSFULLY_DELETED);
    public string SUCCESSFULLY_GAVED_BLUP_TO_DISCORD_SERVER => nameof(SUCCESSFULLY_GAVED_BLUP_TO_DISCORD_SERVER);
    public string SUCCESSFULLY_GAVED_BLUP_TO_GAME_SERVER => nameof(SUCCESSFULLY_GAVED_BLUP_TO_GAME_SERVER);
    public string SUCCESSFULLY_LIKED_COMMENT => nameof(SUCCESSFULLY_LIKED_COMMENT);
    public string SUCCESSFULLY_PASSWORD_RESET => nameof(SUCCESSFULLY_PASSWORD_RESET);
    public string SUCCESSFULLY_CHANGED_PASSWORD => nameof(SUCCESSFULLY_CHANGED_PASSWORD);
    public string SUCCESSFULLY_POST_CREATED => nameof(SUCCESSFULLY_POST_CREATED);
    public string SUCCESSFULLY_RATED_DISCORD_SERVER => nameof(SUCCESSFULLY_RATED_DISCORD_SERVER);
    public string SUCCESSFULLY_RATED_GAME_SERVER => nameof(SUCCESSFULLY_RATED_GAME_SERVER);
    public string SUCCESSFULLY_UNLIKED_COMMENT => nameof(SUCCESSFULLY_UNLIKED_COMMENT);
    public string SUCCESSFULLY_UPDATED => nameof(SUCCESSFULLY_UPDATED);
    public string VALID_TOKEN => nameof(VALID_TOKEN);
    public string SUCCESSFULLY_REGISTERED_DEVICE => nameof(SUCCESSFULLY_REGISTERED_DEVICE);
}

public static class ResponseMessages
{
    private static readonly ResponseMessagesContainer _instance = new();

    public static ResponseMessagesContainer Get()
    {
        return _instance;
    }
}