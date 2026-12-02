using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace B2B_Supply_Web.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class RoleAuthorizeAttribute : ActionFilterAttribute
{
    private readonly string[] _roles;

    public RoleAuthorizeAttribute(params string[] roles)
    {
        _roles = roles;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session;
        var token = session.GetString("JwtToken");
        var role = session.GetString("UserRole");

        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(role))
        {
            if (context.Controller is Controller ctrl)
                ctrl.TempData["Erro"] = "Faça login com suas credenciais para acessar esta seção.";

            context.Result = new RedirectToActionResult("Login", "Home", null);
            return;
        }

        if (_roles.Length > 0 && !_roles.Contains(role, StringComparer.OrdinalIgnoreCase))
        {
            context.Result = new RedirectToActionResult("AcessoNegado", "Home", null);
            return;
        }

        base.OnActionExecuting(context);
    }
}
