namespace TechnicalSupport.Service
{
    // Единый результат для сервисных методов, которым не нужно возвращать данные.
    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public void Fail()
        {
            
        }
        // Создаёт успешный результат без дополнительного значения.
        public static ServiceResult Ok() =>
            new() { Success = true};
        // Создаёт ошибочный результат с сообщением для контроллера.
        public static ServiceResult Fail(string msg) =>
            new() { Success = false, Message = msg };
    }
    // Универсальный результат для сервисных методов, возвращающих объект.
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ServiceResult<T> Ok(T data) =>
            new() { Success = true, Data = data };

        public static ServiceResult<T> Fail(string message) =>
            new() { Success = false, Message = message };
    }
}
