using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace KvizWebAplikacija.Filters
{
    public class UlogaAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly int[] _dozvoljeneUloge;

        public UlogaAuthorizeAttribute(params int[] dozvoljeneUloge)
        {
            _dozvoljeneUloge = dozvoljeneUloge;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var uloga = session.GetInt32("Uloga");

            if (uloga == null)
            {
                context.Result = new RedirectToActionResult("Index", "Prijava", null);
                return;
            }

            if (!_dozvoljeneUloge.Contains(uloga.Value))
            {
                if (uloga.Value == 1)
                {
                    context.Result = new RedirectToActionResult("AdminDashboard", "AdminDashboard", null);
                }
                else if (uloga.Value == 2)
                {
                    context.Result = new RedirectToActionResult("KorisnikDashboard", "KorisnikDashboard", null);
                }

                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
