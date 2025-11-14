using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persentation.Attributes
{
    public class Cashe(int DurationInSec=90):ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string CashKey=CreateCasheKey(context.HttpContext.Request);

            ICasheService CasheService=context.HttpContext.RequestServices.GetRequiredService<ICasheService>();
            var CashValue=await CasheService.GetAsync(CashKey);
            if (CashValue is not null)
            {
                context.Result = new ContentResult()
                {

                    Content = CashValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK

                };

            }

            var ExecutedContext =await next.Invoke();
            if (ExecutedContext.Result is OkObjectResult result)
            {
                await CasheService.SetAsync(CashKey,result.Value,TimeSpan.FromSeconds(DurationInSec));

            }


        }

        private string CreateCasheKey(HttpRequest request)
        {
            StringBuilder Key = new StringBuilder();
            Key.Append(request.Path + '?');

            foreach (var item in request.Query.OrderBy(Q => Q.Key) ){
                Key.Append($"{item.Key}={item.Value}&"); }
            return Key.ToString();

        }
    }
}
