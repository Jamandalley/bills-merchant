namespace BillsMerchant.Shared.Enums;

public enum ResponseCode
{
    Success = 0,
    UnknownError = 1,
    BadRequest = 21,
    Conflict = 22,

    InvalidCredentials = 1000,
    Unauthorized = 1001,

    ValidationError = 2000,
    MissingField = 2001,

    NotFound = 3000,
    AlreadyExists = 3001
}