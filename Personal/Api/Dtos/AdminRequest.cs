namespace Personal.Api.Dtos;

public class AdminRequest<T>
{
    public T? Data { get; set; }
    public required string Key { get; set; }
}