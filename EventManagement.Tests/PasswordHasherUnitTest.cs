using EventManagement.Infrastructure.Services;
using Npgsql.EntityFrameworkCore.PostgreSQL.Query.Expressions.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.Tests
{
    public class PasswordHasherUnitTests
    {
        public PasswordHasher Sut()
        {
            return new PasswordHasher();
        }

        [Fact]
        public void HashPassword_ReturnsNonEmptyHexString()
        {
            ///Arrange()
            var service = Sut();
            ///Act
            var hash = service.HashPassword("secret");
            ///Assert
            Assert.False(string.IsNullOrWhiteSpace(hash));
            Assert.Equal(64, hash.Length);
            Assert.Matches("^[0-9A-F]+$", hash);
        }
        [Fact]
        public void VerifyHash_TrueData_SholudReturmTrue()
        {
            ///Arrange()
            var ph = "C78E4D4490525662E8E11248A589916A726333B1D151B0B19F2FD67A92A078A4";
            var service = Sut();
            ///Act
            var result = service.VerifyPassword("privet", ph);

            ///Assert
            Assert.True(result);

        }
    }
}
