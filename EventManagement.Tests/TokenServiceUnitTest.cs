using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Models;
using EventManagement.Infrastructure.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;


namespace EventManagement.Tests
{
    public class TokenServiceUnitTest
    {
        public static readonly JwtOptions jwtOptions = new JwtOptions
        {
            ExpiryMinutes = 5,
            Audience = "MyServiceAudience",
            Issuer = "MyServiceIssuer",
            SecretKey = "vLKp2G4KcV2aEykaSDW0cAQGluaHrjcePsYOQ01TFts=",

        };

        CancellationToken ct => TestContext.Current.CancellationToken;
        public JwtTokenService Sut()
        {


            var options = Options.Create(jwtOptions);
            return new JwtTokenService(options);
        }

   
        [Fact]
        public void GenerateToken_ValidUserId_ProducesNonEmptyWellFormedToken()
        {
            ///Arrange
            var userId=Guid.NewGuid();
            var service = Sut();


            ///Act
            var result = service.GenerateToken(userId, Domain.Entities.UserRole.Admin);
 
            Assert.False(string.IsNullOrWhiteSpace(result));

            var handler = new JsonWebTokenHandler();
            var jwt = handler.ReadJsonWebToken(result);

            Assert.NotEmpty(jwt.Claims);
    
        }

        public static IEnumerable<object[]> Data1 => new List<object[]>
        {
            new object[] {jwtOptions.SecretKey,true},
            new object[] {jwtOptions.SecretKey.Replace('v','t'), false},
        };
        [Theory]
        [MemberData(nameof(Data1))]
        public async Task GenerateToken_CanBeValidatedWithSameOptions(string sKey, bool valid)
        {

            ///Arrange
            var service = Sut();
            ///Act
            var token = service.GenerateToken(Guid.NewGuid(), UserRole.User);
            ///Asserty
            var validation = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtOptions.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtOptions.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Convert.FromBase64String(sKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, validation);

            Assert.Equal(valid, result.IsValid);
        }
        [Fact]
        public void GenerateToken_ExpiresAfterConfiguredMinutes()
        {
            //Arrange
            var before = DateTime.UtcNow;
            var service = Sut();

            ///Act
            var token = service.GenerateToken(Guid.NewGuid(), UserRole.User);
            ///Assert
            var jwt = new JsonWebTokenHandler().ReadJsonWebToken(token);


            var expectedExpiry = before.AddMinutes(jwtOptions.ExpiryMinutes);

            Assert.InRange(jwt.ValidTo,
                expectedExpiry.AddSeconds(-5),
                expectedExpiry.AddSeconds(5));
        }

        [Fact]
        public void GenerateToken_ValidInput_SetsExpectedClaims()
        {
            ///Arrange
            var userId = Guid.NewGuid();
            var service = Sut();


            ///Act
            var result = service.GenerateToken(userId, Domain.Entities.UserRole.Admin);

            ///Assert
            var jwt = new JsonWebTokenHandler().ReadJsonWebToken(result);
            Assert.Equal(jwtOptions.Issuer, jwt.Issuer);
            Assert.Equal(jwtOptions.Audience, jwt.Audiences.First());
            Assert.Equal(userId.ToString(), jwt.Subject);
            Assert.Equal(UserRole.Admin.ToString(), jwt.Claims.First(a => a.Type == "role").Value);

        }
        [Theory]
        [InlineData(UserRole.Admin)]
        [InlineData(UserRole.User)]
        public void GenerateToken_AllRoles_AreEncodedCorrectly(UserRole role)
        {
            ///Arrange
            var service = Sut();

            ///Act
            var token = service.GenerateToken(Guid.NewGuid(), role);
            //Assert
            var jwt = new JsonWebTokenHandler().ReadJsonWebToken(token);

            Assert.Equal(role.ToString(), jwt.GetClaim("role").Value);
        }

    }
}
