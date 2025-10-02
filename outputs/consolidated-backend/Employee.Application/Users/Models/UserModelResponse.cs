using Employee.Application.Common;
using Employee.Domain.Users;

namespace Employee.Application.Users.Models
{
    public class UserModelResponse : BaseResponse
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }

        public static implicit operator UserModelResponse(User user)
        {
            if (user == null) return new UserModelResponse();
            return new UserModelResponse
            {
                Id = user.Id,
                Name = user.Name,
                Age = user.Age
            };
        }
    }
}
