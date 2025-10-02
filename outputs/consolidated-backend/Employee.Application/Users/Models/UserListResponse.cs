using System.Collections.Generic;
using Employee.Application.Common;
using Employee.Domain.Users;

namespace Employee.Application.Users.Models
{
    public class UserListResponse : BaseResponse
    {
        public List<UserModelResponse> Usuarios { get; set; } = new List<UserModelResponse>();

        public static implicit operator UserListResponse(List<User> usuarios)
        {
            var response = new UserListResponse();
            foreach (var usuario in usuarios)
            {
                response.Usuarios.Add(usuario);
            }
            return response;
        }
    }
}
