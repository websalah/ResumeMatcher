using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using ServiceContracts;
using ServiceContracts.DTO;
using System;
using System.Linq;
using System.Collections.Generic;

namespace ResumeMatcher.Controllers
{
    [Route("[controller]")]
    public class MatcherController : Controller
    {
        //private fields for services
        private readonly IMatcherService _matcherService;
        private readonly IReportExportService _reportExportService;
        private readonly IMemoryCache _memoryCache;

        //constructor
        public MatcherController(IMatcherService matcherService, IReportExportService reportExportService, IMemoryCache memoryCache)
        {
            _matcherService = matcherService;
            _reportExportService = reportExportService;
            _memoryCache = memoryCache;
        }

        [Route("[action]")]
        [Route("/")]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [Route("[action]")]
        [HttpPost]
        public IActionResult Match(ResumeUploadRequest resumeRequest, JobDescriptionRequest jobRequest)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return View("Index");
            }

            try
            {
                //perform matching
                using var stream = resumeRequest.ResumeFile!.OpenReadStream();
                MatchResultResponse result = _matcherService.Match(
                    stream,
                    resumeRequest.ResumeFile.FileName,
                    jobRequest.JobDescriptionText);

                //store result in memory cache instead of TempData due to size limits
                string resultId = Guid.NewGuid().ToString();
                _memoryCache.Set(resultId, result, TimeSpan.FromMinutes(30));
                
                ViewBag.ResultId = resultId;

                return View("Result", result);
            }
            catch (ArgumentException ex)
            {
                ViewBag.Errors = new List<string> { ex.Message };
                return View("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Errors = new List<string> { "An error occurred during analysis: " + ex.Message };
                return View("Index");
            }
        }

        [Route("[action]")]
        [HttpPost]
        public IActionResult ExportPdf(string resultId)
        {
            //retrieve result from Cache
            if (string.IsNullOrEmpty(resultId) || !_memoryCache.TryGetValue(resultId, out MatchResultResponse? matchResult))
            {
                return RedirectToAction("Index");
            }

            if (matchResult == null)
            {
                return RedirectToAction("Index");
            }

            byte[] pdfBytes = _reportExportService.ExportToPdf(matchResult);

            return File(pdfBytes, "application/pdf", "ResumeMatchReport.pdf");
        }
    }
}
