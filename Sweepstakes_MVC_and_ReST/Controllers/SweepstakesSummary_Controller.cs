using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Sweepstakes.MVC_and_ReST.Controllers
{
  public class SweepstakesSummary_Controller : Controller
  {
    // GET: SweepstakesSummary_Controller
    public ActionResult Index()
    {
      // list of sweepstakes for the user
      return View();
    }

    // GET: SweepstakesSummary_Controller/Details/5
    public ActionResult Details(int id)
    {
      return View();
    }

    // GET: SweepstakesSummary_Controller/Create
    public ActionResult Create()
    {
      return View();
    }

    // POST: SweepstakesSummary_Controller/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(IFormCollection collection)
    {
      try
      {
        return RedirectToAction(nameof(Index));
      }
      catch
      {
        return View();
      }
    }

    // GET: SweepstakesSummary_Controller/Edit/5
    public ActionResult Edit(int id)
    {
      return View();
    }

    // POST: SweepstakesSummary_Controller/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int id, IFormCollection collection)
    {
      try
      {
        return RedirectToAction(nameof(Index));
      }
      catch
      {
        return View();
      }
    }

    // GET: SweepstakesSummary_Controller/Delete/5
    public ActionResult Delete(int id)
    {
      return View();
    }

    // POST: SweepstakesSummary_Controller/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Delete(int id, IFormCollection collection)
    {
      try
      {
        return RedirectToAction(nameof(Index));
      }
      catch
      {
        return View();
      }
    }
  }
}
