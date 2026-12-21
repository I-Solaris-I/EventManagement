
using EventManagement.Application.DTOs;
using EventManagement.Application.Validations;
using FluentValidation.TestHelper;
namespace EventManagement.Tests
{
    /// <summary>
    /// Тесты валидаторов
    /// </summary>
    public class ValidatorTests
    {
        EventFilterDTOValidation validatorEF;

        CreateEventDTOValidation validatorCE;
        UpdateEventDTOValidation validatorUE;
        RegisterDTOValidation validatorR;
        public ValidatorTests()
        {
            validatorEF = new();
            validatorCE = new();
            validatorUE = new();
            validatorR = new();

        }

        [Fact]
        [Trait("Category", nameof(UpdateEventDTOValidation))]

        public void UpdateEventDTO_Title_EmtyTitle_ShouldHaveValidationError()
        {
            //Arrange
            var title = string.Empty;
            var startAt = DateTime.Parse("2026-09-09");
            var endAt = DateTime.Parse("2025-09-10");
            var model = new UpdateEventDTO(title, startAt, endAt);
            //Act
            var result = validatorUE.TestValidate(model);
            //Assert
            result.ShouldHaveValidationErrorFor(a => a.Title);
        }

        [Theory]
        [InlineData(-100)]
        [InlineData(-1)]
        [InlineData(0)]
        [Trait("Category", nameof(CreateEventDTOValidation))]

        public void UpdateEventDTO_TotalSeats_LessThanOne_ShouldHaveValidationError(int totalSeats)
        {
            //Arrange
            var title = "Название";
            var startAt = DateTime.UtcNow;
            var endAt = DateTime.UtcNow.AddHours(1);
            var model = new CreateEventDTO(title, startAt, endAt, totalSeats);
            //Act
            var result = validatorCE.TestValidate(model);
            //Assert
            result.ShouldHaveValidationErrorFor(a => a.TotalSeats);
        }


        [Fact]
        [Trait("Category", nameof(UpdateEventDTO))]
        public void CreateEventDTO_EndAt_EarlierThanStartAt_ShouldHaveValidationError()
        {

            //Arrange
            var title = "Новое мероприятие";
            var startAt = DateTime.Parse("2026-09-09");
            var endAt = DateTime.Parse("2025-03-05");
            var model = new UpdateEventDTO(title, startAt, endAt);
            //Act
            var result = validatorUE.TestValidate(model);
            //Assert
            result.ShouldHaveValidationErrorFor(a => a.EndAt);
        }

        [Fact]
        [Trait("Category", nameof(CreateEventDTOValidation))]

        public void CreateEventDTO_StartAt_MinValue_ShouldHaveValidationError()
        {

            //Arrange
            var title = "Новое мероприятие";
            var startAt = DateTime.MinValue;
            var endAt = DateTime.Parse("2026-03-05");
            var model = new CreateEventDTO(title, startAt, endAt, 10);
            //Act
            var result = validatorCE.TestValidate(model);
            //Assert
            result.ShouldHaveValidationErrorFor(a => a.StartAt).WithErrorMessage("Не указана дата начала мероприятия");
        }
        [Fact]
        [Trait("Category", nameof(CreateEventDTOValidation))]

        public void CreateUpdateEventDTO_CorrectValues_ShouldNotHaveAnyValidationError()
        {
            //Arrange
            var model = new CreateEventDTO("Новое мероприятие", DateTime.Parse("2025-03-04"), DateTime.Parse("2025-03-05"), 10);
            //Act
            var result = validatorCE.TestValidate(model);
            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
        [Theory]
        [InlineData(-100)]
        [InlineData(-50)]
        [InlineData(0)]
        [Trait("Category", nameof(CreateEventDTOValidation))]
        public void EventFilterDTO_Page_InvalidValues_ShouldHaveValidationError(int page)
        {
            //Arrange
            var model = new EventFilterDTO(Page: page);
            //Act
            var result = validatorEF.TestValidate(model);
            //Assert
            result.ShouldHaveValidationErrorFor(a => a.Page).WithErrorMessage("Номер страницы должен быть неотрицательным");
        }

        [Theory]
        [InlineData(-100)]
        [InlineData(-20)]
        [InlineData(1001)]
        [Trait("Category", nameof(EventFilterDTOValidation))]
        public void EventFilterDTO_PageSize_InvalidValues_ShouldHaveValidationError(int pageSize)
        {
            //Arrange
            var model = new EventFilterDTO(PageSize: pageSize);
            //Act
            var result = validatorEF.TestValidate(model);
            //Assert
            result.ShouldHaveValidationErrorFor(a => a.PageSize);

        }
        [Fact]
        [Trait("Category", nameof(EventFilterDTOValidation))]
        public void EventFilterDTO_Title_EmtyTitle_ShouldHaveValidationError()
        {
            //Arrange
            var title = "";
            var model = new EventFilterDTO(Title: title);
            //Act
            var result = validatorEF.TestValidate(model);
            //Assert
            result.ShouldHaveValidationErrorFor(a => a.Title);

        }
        [Fact]
        [Trait("Category", nameof(EventFilterDTOValidation))]
        public void EventFilterDTO_To_EarlierThanFrom_ShouldHaveValidationError()
        {
            //Arrange
            var from = DateTime.Parse("2024-01-01");
            var to = DateTime.Parse("2023-02-02");
            var model = new EventFilterDTO(From: from, To: to);
            //Act
            var result = validatorEF.TestValidate(model);
            //Assert
            result.ShouldHaveValidationErrorFor(a => a.To);

        }
        [Fact]
        [Trait("Category", nameof(EventFilterDTOValidation))]
        public void EventFilterDTO_CorrectValues_ShouldNotHaveAnyValidationError()
        {
            //Arrange
            var title = "Заголовок фильтрации";
            var from = DateTime.Parse("2026-09-01");
            var to = DateTime.Parse("2026-09-02");
            var page = 1;
            var pageSize = 50;
            var model = new EventFilterDTO(title, from, to, page, pageSize);
            //Act
            var result = validatorEF.TestValidate(model);
            //Assert
            result.ShouldNotHaveAnyValidationErrors();

        }

        [Theory]
        [Trait("Category", nameof(RegisterDTO))]
        [InlineData("")]
        [InlineData(null)]

        public void RegisterDTO_EmptyLogin_ShouldHaveValidationError(string? login)
        {

            //Arrange

            var model = new RegisterDTO(login!, "pas");
            //Act
            var result = validatorR.TestValidate(model);
            //Assert
            result.ShouldHaveValidationErrorFor(a => a.Login);
        }
        [Theory]
        [Trait("Category", nameof(RegisterDTO))]
        [InlineData("")]
        [InlineData(null)]
        public void RegisterDTO_EmptyPassword_ShouldHaveValidationError(string? password)
        {

            //Arrange

            var model = new RegisterDTO("login", password!);
            //Act
            var result = validatorR.TestValidate(model);
            //Assert
            result.ShouldHaveValidationErrorFor(a => a.Password);
        }
    }
}
