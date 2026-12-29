using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Chart_Generator.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult GenerateChart(string chartType, string[] xAxis, double[] yAxis, string chartTitle)
        {
            if (xAxis == null || yAxis == null || xAxis.Length == 0)
            {
                return Json(new { success = false, message = "No data provided." });
            }

            var chart = new Chart(width: 600, height: 400)
                .AddTitle(chartTitle)
                .AddSeries(
                    chartType: chartType,
                    xValue: xAxis,
                    yValues: yAxis
                );

            byte[] imageBytes = chart.GetBytes("png");
            string base64Image = Convert.ToBase64String(imageBytes);

            return Json(new { success = true, imageBase64 = base64Image });
        }
        
    }
}