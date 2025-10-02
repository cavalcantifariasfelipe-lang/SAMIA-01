using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Employee.API.Controllers;
using Employee.Application.Users.Models;
using Employee.Application.Users.Services;
using Employee.Domain.SeedWork;

namespace Employee.API.Tests.Controllers
{
    public class UserControllerTests
    {
        private readonly Mock<IUserService> _userServiceMock;
        private readonly Mock<INotification> _notificationMock;
        private readonly UserController _controller;

        public UserControllerTests()
        {
            _userServiceMock = new Mock<IUserService>();
            _notificationMock = new Mock<INotification>();
            _controller = new UserController(_userServiceMock.Object, _notificationMock.Object);
        }

        [Fact]
        public async Task Get_ReturnsOkResult_WhenNoNotification()
        {
            // Arrange
            var userListResponse = new UserListResponse();
            _userServiceMock.Setup(s => s.GetAsync()).ReturnsAsync(userListResponse);
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);

            // Act
            var result = await _controller.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(userListResponse, okResult.Value);
        }

        [Fact]
        public async Task Get_ReturnsBadRequest_WhenNotificationExists()
        {
            // Arrange
            var userListResponse = new UserListResponse();
            _userServiceMock.Setup(s => s.GetAsync()).ReturnsAsync(userListResponse);
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(true);
            var errors = new List<string> { "Error occurred" };
            _notificationMock.Setup(n => n.ObterNotificacoes()).Returns(errors);

            // Act
            var result = await _controller.Get();

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            dynamic responseValue = badRequestResult.Value;
            Assert.NotNull(responseValue);
            Assert.Equal(errors, responseValue.errors);
        }

        [Fact]
        public async Task GetById_ReturnsOkResult_WhenNoNotification()
        {
            // Arrange
            int userId = 1;
            var userResponse = new UserModelResponse { Id = userId, Name = "John", Age = 30 };
            _userServiceMock.Setup(s => s.GetAsync(userId)).ReturnsAsync(userResponse);
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);

            // Act
            var result = await _controller.Get(userId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(userResponse, okResult.Value);
        }

        [Fact]
        public async Task Post_ReturnsOkResult_WhenNoNotification()
        {
            // Arrange
            var userRequest = new UserRequest { Name = "John", Age = 30 };
            var userResponse = new UserModelResponse { Id = 1, Name = "John", Age = 30 };
            _userServiceMock.Setup(s => s.AddAsync(userRequest)).ReturnsAsync(userResponse);
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);

            // Act
            var result = await _controller.Post(userRequest);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(userResponse, okResult.Value);
        }

        [Fact]
        public async Task Put_ReturnsOkResult_WhenNoNotification()
        {
            // Arrange
            int userId = 1;
            var userRequest = new UserRequest { Name = "Johnny", Age = 31 };
            var userResponse = new UserModelResponse { Id = userId, Name = "Johnny", Age = 31 };
            _userServiceMock.Setup(s => s.UpdateAsync(userId, userRequest)).ReturnsAsync(userResponse);
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);

            // Act
            var result = await _controller.Put(userId, userRequest);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(userResponse, okResult.Value);
        }

        [Fact]
        public async Task Delete_ReturnsOkResult_WhenNoNotification()
        {
            // Arrange
            int userId = 1;
            var baseResponse = new Employee.Application.Common.BaseResponse { Sucesso = true, Mensagem = "Deleted successfully" };
            _userServiceMock.Setup(s => s.DeleteAsync(userId)).ReturnsAsync(baseResponse);
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);

            // Act
            var result = await _controller.Delete(userId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(baseResponse, okResult.Value);
        }
    }
}
