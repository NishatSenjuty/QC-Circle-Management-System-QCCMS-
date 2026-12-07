using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using QCCircleProject.Context;
using QCCircleProject.Gateway;
using QCCircleProject.Models;
using QCCircleProject.Models.ViewModel;
using QCCircleProject.Utilities;
using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace QCCircleProject.Controllers
{
    public class SyncPeoplesHRdataController : Controller
    {
        private readonly PeoplesHRDataSyncGateway _peoplesHRDataSync = new PeoplesHRDataSyncGateway();

        private bool IsAuthorized()
        {
            return MySession.Current.UserNo > 0
                && MySession.Current.UserRoleId > 0
                && MySession.Current.NavList.Contains("peoplesHRsync");
        }

        // MVC 5 Json() returns PascalCase; the JS expects camelCase (data.data, x.empId, data.success)
        private ContentResult JsonCamel(object value, int statusCode = 200)
        {
            Response.StatusCode = statusCode;
            Response.TrySkipIisCustomErrors = true;

            return Content(
                JsonConvert.SerializeObject(value, new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                }),
                "application/json");
        }

        [Route("a/peoplesHRsync")]
        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("peoplesHRsync"))
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/BasicSetup/Views/PeoplesHRdataSync/Index.cshtml");
        }

        [HttpPost]
        [Route("api/peoplesHR/excel/data/preview")]
        public async Task<ActionResult> Preview(HttpPostedFileBase file)
        {
            if (!IsAuthorized())
            {
                return JsonCamel(new PeoplesHRReadExcelApiResponse
                {
                    Success = false,
                    Message = "You are not authorized."
                }, 401);
            }

            try
            {
                if (file == null || file.ContentLength == 0)
                {
                    return JsonCamel(new PeoplesHRReadExcelApiResponse
                    {
                        Success = false,
                        Message = "Invalid request"
                    }, 400);
                }

                var result = await _peoplesHRDataSync.ReadDataFromExcelAsync(file);

                return JsonCamel(result, result.Success ? 200 : 400);
            }
            catch (Exception)
            {
                // TODO: log exception
                return JsonCamel(new PeoplesHRReadExcelApiResponse
                {
                    Success = false,
                    Message = "An error occurred while processing your request."
                }, 500);
            }
        }

        [HttpPost]
        [Route("api/peoplesHR/excel/data/sync")]
        public async Task<ActionResult> Sync(PeoplesHRDataSyncResponse model)
        {
            if (!IsAuthorized())
            {
                return JsonCamel(new PeoplesHRReadExcelApiResponse
                {
                    Success = false,
                    Message = "You are not authorized."
                }, 401);
            }

            try
            {
                if (model == null || model.Data == null || model.Data.Count == 0)
                {
                    return JsonCamel(new PeoplesHRReadExcelApiResponse
                    {
                        Success = false,
                        Message = "Invalid request. User data is required."
                    }, 400);
                }

                var result = await _peoplesHRDataSync.SyncPeoplesHRData(model);

                return JsonCamel(result, result.Success ? 200 : 400);
            }
            catch (Exception ex)
            {
                // TODO: log exception
                return JsonCamel(new PeoplesHRReadExcelApiResponse
                {
                    Success = false,
                    Message = ex.GetBaseException().Message
                }, 500);
            }
        }


        [Route("a/peoplesHRsync/demo-file")]
        public ActionResult DownloadDemoFile()
        {
            if (!IsAuthorized())
                return Redirect("~/admin/sign_in");

            var path = Server.MapPath("~/Content/PeoplesHR_Demo.xlsx");
            if (!System.IO.File.Exists(path))
                return HttpNotFound("Demo file not found on server.");

            return File(path,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "PeoplesHR_Demo.xlsx");
        }
    }
}