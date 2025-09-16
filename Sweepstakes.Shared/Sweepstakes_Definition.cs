namespace Sweepstakes.Shared
{
  public class Sweepstakes_Definition
  {
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string UrlHomepage { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public uint EntryCount { get; set; }
  }
}
