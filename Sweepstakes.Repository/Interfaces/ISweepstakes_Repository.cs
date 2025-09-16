using Sweepstakes.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sweepstakes.Repository.Interfaces
{
  internal interface ISweepstakes_Repository
  {

    // Define methods for the repository interface
    Task<IEnumerable<Sweepstakes_Definition>> GetAllSweepstakesAsync();
    Task<Sweepstakes_Definition> GetSweepstakesByIdAsync(int id);
    Task AddSweepstakesAsync(Sweepstakes_Definition sweepstakes);
    Task UpdateSweepstakesAsync(Sweepstakes_Definition sweepstakes);
    Task DeleteSweepstakesAsync(int id);

  }
}
