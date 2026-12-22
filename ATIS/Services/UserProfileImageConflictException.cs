using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ATIS.Services;

internal sealed class UserProfileImageConflictException(Exception innerException)
    : InvalidOperationException("A user profile can have only one picture.", innerException)
{
    internal static bool IsConstraintViolation(DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 2601 or 2627 } sqlException &&
        sqlException.Message.Contains("UX_Tbl81Images_UserProfileID", StringComparison.OrdinalIgnoreCase);
}
