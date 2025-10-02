using System;
using System.Threading.Tasks;
using Employee.Domain.SeedWork;

namespace Employee.Application.Common
{
    public class BaseService
    {
        protected readonly INotification _notification;

        public BaseService(INotification notification)
        {
            _notification = notification;
        }

        protected async Task<T> ExecuteAsync<T>(Func<Task<T>> acao)
        {
            try
            {
                return await acao();
            }
            catch (Exception ex)
            {
                _notification.Add($"Ocorreu um erro: {ex.Message}");
                return default(T);
            }
        }
    }
}
