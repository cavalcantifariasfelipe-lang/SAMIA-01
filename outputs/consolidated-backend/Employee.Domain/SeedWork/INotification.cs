using System.Collections.Generic;

namespace Employee.Domain.SeedWork
{
    public interface INotification
    {
        void Add(string mensagem);
        bool PossuiNotificacoes();
        List<string> ObterNotificacoes();
    }
}
