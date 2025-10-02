namespace Employee.Application.Common
{
    public class BaseResponse
    {
        public bool Sucesso { get; set; } = true;
        public string? Mensagem { get; set; }
    }
}
