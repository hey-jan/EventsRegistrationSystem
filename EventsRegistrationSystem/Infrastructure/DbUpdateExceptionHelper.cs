using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EventsRegistrationSystem.Infrastructure
{
    public static class DbUpdateExceptionHelper
    {
        public static bool IsUniqueConstraintViolation(DbUpdateException exception)
        {
            return exception.InnerException is SqlException sqlException &&
                   (sqlException.Number == 2601 || sqlException.Number == 2627);
        }
    }
}
