using Microsoft.EntityFrameworkCore;

namespace NetCorePal.Extensions.Repository.EntityFrameworkCore.UnitTests;

public class EntityFrameworkVersionTests
{
    [Fact]
    public void EntityFrameworkCoreMatchesTargetFramework()
    {
#if NET11_0
        const int expectedMajor = 11;
#elif NET10_0
        const int expectedMajor = 10;
#else
#error Update the expected EF Core version for this target framework.
#endif
        Assert.Equal(expectedMajor, typeof(DbContext).Assembly.GetName().Version!.Major);
        Assert.Equal(expectedMajor, typeof(RelationalDatabaseFacadeExtensions).Assembly.GetName().Version!.Major);
    }
}
