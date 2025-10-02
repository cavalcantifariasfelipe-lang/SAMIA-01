using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Employee.API.Controllers;
using Employee.Domain.SeedWork;

namespace Employee.API.Tests.Controllers
{
    // A dummy controller that herits from BaseController to expose the protected Response method
    public class TestController : BaseController
    {
        public TestController(INotification notification) : base(notification) { }

        public IActionResult TestResponse<T>(T result)
        {
            return base.Response(result);
        }
    }

    public class BaseControllerTests
    {
        private readonly Mock<INotification> _notificationMock;
        private readonly TestController _controller;

        public BaseControllerTests()
        {
            _notificationMock = new Mock<INotification>();
            _controller = new TestController(_notificationMock.Object);
        }

        [Fact]
        public void Response_ReturnsOk_WhenNoNotification()
        {
            // Arrange
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);
            var expected = "TestResult";

            // Act
            var result = _controller.TestResponse(expected);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expected, okResult.Value);
        }

        [Fact]
        public void Response_ReturnsBadRequest_WhenNotificationExists()
        {
            // Arrange
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(true);
            var errors = new List<string> { "Error occurred" };
            _notificationMock.Setup(n => n.ObterNotificacoes()).Returns(errors);

            // Act
            var result = _controller.TestResponse("AnyResult");

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            // Using dynamic to examine the anonymous object
            dynamic responseValue = badRequestResult.Value;
            Assert.NotNull(responseValue);
            Assert.Equal(errors, responseValue.errors);
        }
    }
}
