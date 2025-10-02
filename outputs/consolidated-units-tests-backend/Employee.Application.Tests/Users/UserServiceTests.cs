using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using Xunit;
using Employee.Application.Users.Models;
using Employee.Application.Users.Services;
using Employee.Domain.SeedWork;
using Employee.Domain.Users;
using Employee.Infra.Data.Users.Repository;

namespace Employee.Application.Tests.Users
{
    public class UserServiceTests
    {
        private readonly Mock<INotification> _notificationMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _notificationMock = new Mock<INotification>();
            _userRepositoryMock = new Mock<IUserRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _userService = new UserService(_notificationMock.Object, _userRepositoryMock.Object, _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task AddAsync_ShouldAddUserSuccessfully()
        {
            // Arrange
            var userRequest = new UserRequest { Name = "John", Age = 30 };
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);
            _userRepositoryMock.Setup(r => r.InsertAsync(It.IsAny<User>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _userService.AddAsync(userRequest);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("John", result.Name);
            Assert.Equal(30, result.Age);
            _userRepositoryMock.Verify(r => r.InsertAsync(It.Is<User>(u => u.Name == "John" && u.Age == 30)), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAsync_ById_ShouldReturnUser_WhenFound()
        {
            // Arrange
            int userId = 1;
            var user = new User("John", 30) { Id = userId };
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);
            _userRepositoryMock.Setup(r => r.GetByIDAsync(userId)).ReturnsAsync(user);

            // Act
            var result = await _userService.GetAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userId, result.Id);
            Assert.Equal("John", result.Name);
        }

        [Fact]
        public async Task GetAsync_ById_ShouldAddNotification_WhenUserNotFound()
        {
            // Arrange
            int userId = 1;
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(true);
            _userRepositoryMock.Setup(r => r.GetByIDAsync(userId)).ReturnsAsync((User)null);

            // Act
            var result = await _userService.GetAsync(userId);

            // Assert
            Assert.Null(result);
            _notificationMock.Verify(n => n.Add("Usuário não encontrado."), Times.Once);
        }

        [Fact]
        public async Task GetAsync_ShouldReturnUserList()
        {
            // Arrange
            var users = new List<User>
            {
                new User("John", 30) { Id = 1 },
                new User("Jane", 25) { Id = 2 }
            };
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);
            _userRepositoryMock.Setup(r => r.GetAll()).Returns(users.AsQueryable());

            // Act
            var result = await _userService.GetAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Usuarios.Count);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateUser_WhenFound()
        {
            // Arrange
            int userId = 1;
            var existingUser = new User("John", 30) { Id = userId };
            var userRequest = new UserRequest { Name = "Johnny", Age = 31 };
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);
            _userRepositoryMock.Setup(r => r.GetByIDAsync(userId)).ReturnsAsync(existingUser);
            _userRepositoryMock.Setup(r => r.UpdateAsync(existingUser)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _userService.UpdateAsync(userId, userRequest);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Johnny", result.Name);
            Assert.Equal(31, result.Age);
            _userRepositoryMock.Verify(r => r.UpdateAsync(existingUser), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldAddNotification_WhenUserNotFound()
        {
            // Arrange
            int userId = 1;
            var userRequest = new UserRequest { Name = "Johnny", Age = 31 };
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(true);
            _userRepositoryMock.Setup(r => r.GetByIDAsync(userId)).ReturnsAsync((User)null);

            // Act
            var result = await _userService.UpdateAsync(userId, userRequest);

            // Assert
            Assert.Null(result);
            _notificationMock.Verify(n => n.Add("Usuário não encontrado."), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteUser_WhenFound()
        {
            // Arrange
            int userId = 1;
            var user = new User("John", 30) { Id = userId };
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(false);
            _userRepositoryMock.Setup(r => r.GetByIDAsync(userId)).ReturnsAsync(user);
            _userRepositoryMock.Setup(r => r.DeleteAsync(user)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _userService.DeleteAsync(userId);

            // Assert
            Assert.True(result.Sucesso);
            Assert.Equal("Usuário excluído com sucesso.", result.Mensagem);
            _userRepositoryMock.Verify(r => r.DeleteAsync(user), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldAddNotification_WhenUserNotFound()
        {
            // Arrange
            int userId = 1;
            _notificationMock.Setup(n => n.PossuiNotificacoes()).Returns(true);
            _userRepositoryMock.Setup(r => r.GetByIDAsync(userId)).ReturnsAsync((User)null);

            // Act
            var result = await _userService.DeleteAsync(userId);

            // Assert
            Assert.False(result.Sucesso);
            Assert.Equal("Usuário não encontrado.", result.Mensagem);
            _notificationMock.Verify(n => n.Add("Usuário não encontrado."), Times.Once);
        }
    }
}
