using System.Diagnostics;
using B2B_Supply_Web.Models;
using B2B_Supply_Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace B2B_Supply_Web.Controllers;

public class HomeController : Controller
{
    private readonly B2BApiClient _api;

    public HomeController(B2BApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(string? busca = null)
    {
        var vm = new HomeIndexVm { Busca = busca };

        var catalogoEndpoint = string.IsNullOrWhiteSpace(busca)
            ? "api/publico/catalogo"
            : $"api/publico/catalogo?busca={Uri.EscapeDataString(busca)}";

        var catResp = await _api.GetAsync<List<CatalogoPublicoItemVm>>(catalogoEndpoint);
        if (catResp.Sucesso && catResp.Dados is not null)
            vm.Catalogo = catResp.Dados;
        else if (!catResp.Sucesso)
            TempData["Erro"] = catResp.Erro;

        var fornResp = await _api.GetAsync<List<FornecedorPublicoVm>>("api/publico/fornecedores");
        if (fornResp.Sucesso && fornResp.Dados is not null)
            vm.FornecedoresQualificados = fornResp.Dados;

        return View(vm);
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginFormVm());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginFormVm model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var resp = await _api.PostAsync<LoginResponseVm>("api/auth/login", new
        {
            Email = model.Email.Trim(),
            Senha = model.Senha
        });

        if (!resp.Sucesso || resp.Dados is null)
        {
            ModelState.AddModelError(string.Empty, resp.Erro ?? "E-mail ou senha inválidos.");
            return View(model);
        }

        HttpContext.Session.SetString("JwtToken", resp.Dados.Token);
        HttpContext.Session.SetString("UserName", resp.Dados.Nome);
        HttpContext.Session.SetString("UserEmail", resp.Dados.Email);
        HttpContext.Session.SetString("UserRole", resp.Dados.Perfil);
        HttpContext.Session.SetString("UserAlcada", resp.Dados.LimiteAlcada?.ToString("N2") ?? "");
        HttpContext.Session.SetString("UserFornecedorId", resp.Dados.FornecedorId?.ToString() ?? "");

        TempData["Sucesso"] = $"Bem-vindo(a), {resp.Dados.Nome} ({resp.Dados.Perfil}).";
        return resp.Dados.Perfil switch
        {
            "Comprador" => RedirectToAction("Index", "Fornecedores"),
            "Fornecedor" => RedirectToAction("Index", "Catalogo"),
            "Aprovador" => RedirectToAction("Index", "Pedidos"),
            "Administrador" => RedirectToAction("Index", "Fornecedores"),
            _ => RedirectToAction(nameof(Index))
        };
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Sucesso"] = "Sessão encerrada com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult AcessoNegado()
    {
        Response.StatusCode = 403;
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
