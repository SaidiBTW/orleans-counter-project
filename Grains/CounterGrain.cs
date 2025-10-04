using Orleans;
using GrainsInterfaces;
using System.Threading.Tasks;

namespace Grains;

public class CounterGrain : Grain, ICounterGrain
{
  private int count = 0;
  public Task<int> GetCount()
  {

    return Task.FromResult(count);
  }

  public Task<int> Increment()
  {
    count++;
    return Task.FromResult(count);
  }
}

