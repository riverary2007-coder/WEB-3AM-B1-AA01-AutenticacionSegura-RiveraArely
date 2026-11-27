using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using CordilleraAutomotriz.Data;

namespace CordilleraAutomotriz.Areas.Identity.Pages.Account.Manage;

public class DownloadPersonalDataModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<DownloadPersonalDataModel> _logger;

    public DownloadPersonalDataModel(
        UserManager<ApplicationUser> userManager,
        ILogger<DownloadPersonalDataModel> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public IActionResult OnGet()
    {
        return NotFound();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return NotFound("No se encontró la cuenta del usuario actual.");
        }

        _logger.LogInformation(
            "El usuario con ID {UserId} solicitó una copia de sus datos personales.",
            _userManager.GetUserId(User));

        // Incluye únicamente los datos personales marcados para descarga.
        var personalData = new Dictionary<string, string?>();

        var personalDataProps = typeof(ApplicationUser)
            .GetProperties()
            .Where(prop =>
                Attribute.IsDefined(prop, typeof(PersonalDataAttribute)));

        foreach (var propiedad in personalDataProps)
        {
            personalData.Add(
                propiedad.Name,
                propiedad.GetValue(user)?.ToString() ?? "null");
        }

        var logins = await _userManager.GetLoginsAsync(user);

        foreach (var acceso in logins)
        {
            personalData.Add(
                $"{acceso.LoginProvider} - clave del proveedor externo",
                acceso.ProviderKey);
        }

        personalData.Add(
            "Clave del autenticador",
            await _userManager.GetAuthenticatorKeyAsync(user));

        Response.Headers.TryAdd(
            "Content-Disposition",
            "attachment; filename=DatosPersonales.json");

        return new FileContentResult(
            JsonSerializer.SerializeToUtf8Bytes(personalData),
            "application/json");
    }
}