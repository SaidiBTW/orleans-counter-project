using Orleans;

namespace GrainsInterfaces;

public interface ICounterGrain : IGrainWithStringKey
{
  Task<int> Increment();
  Task<int> GetCount();
}