namespace Monitor.API.Api.Interfaces;

public interface IProcessApi
{
    public ICollection<ProcessData?> Get();
}