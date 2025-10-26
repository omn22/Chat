namespace ChatApp.Application.Response
{
    public enum ErrorCode
    {
        None = 0,
        ServerError=1,
        UnexpectedError=2,
        UnAuthorize=3,

        // Auth
        EmailExist = 101,
        EmailNotExist = 102,
        IncorrectPassword = 103,

        // User
        UserNotExist = 200,
        IdentityError = 201,
        ValidationError = 202,
       
        UserNotFound = 203,
        LoginFailed = 210,
        InvalidPassword = 211,
        NoUsers = 217,
        Userexist = 218,
        ChatDoNotExist = 219,
        ChatNotFound = 220,
    }
}
