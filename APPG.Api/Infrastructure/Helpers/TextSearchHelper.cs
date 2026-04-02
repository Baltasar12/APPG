using System.Linq.Expressions;
using APPG.Api.Core.Entities;

namespace APPG.Api.Infrastructure.Helpers;

public static class TextSearchHelper
{
    public static Expression<Func<ProfessionalProfile, bool>> BuildSearchExpression(string search)
    {
        var searchLower = search.ToLower().Trim();

        return p =>
            p.User.FirstName.ToLower().Contains(searchLower) ||
            p.User.LastName.ToLower().Contains(searchLower);
    }
}
