using Sweepstakes.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sweepstakes.Models.SweepstakesService
{
  internal interface ISweepstakesService
  {
    Task<IEnumerable<Sweepstakes_Definition>> GetActiveAsync();

    Task<IEnumerable<Sweepstakes_Definition>> GetActiveAsync(
      Guid userId);
  }
}
