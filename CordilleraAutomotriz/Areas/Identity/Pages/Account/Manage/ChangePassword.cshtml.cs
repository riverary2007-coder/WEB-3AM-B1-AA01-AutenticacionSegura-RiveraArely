// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using CordilleraAutomotriz.Data;

namespace CordilleraAutomotriz.Areas.Identity.Pages.Account.Manage;

public class ChangePasswordModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<ChangePasswordModel> _logger;

    public ChangePasswordModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<ChangePasswordModel> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    [BindProperty]
    public InputModel Input { get; set; } = default!;

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    [TempData]
    public string? StatusMessage { get; set; }

    /// <summary>
    ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
    ///     directly from your code. This API may change or be removed in future releases.
    /// </summary>
    public class InputModel
    {
        [Required(ErrorMessage = "Ingresa tu contraseña actual.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string OldPassword { get; set; } = default!;

        [Required(ErrorMessage = "Ingresa una contraseña nueva.")]
        [StringLength(100,
            ErrorMessage = "La {0} debe tener al menos {2} y como máximo {1} caracteres.",
            MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña nueva")]
        public string NewPassword { get; set; } = default!;

        [Required(ErrorMessage = "Confirma la contraseña nueva.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña nueva")]
        [Compare(nameof(NewPassword),
            ErrorMessage = "La confirmación no coincide con la contraseña nueva.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("No se encontró la cuenta del usuario actual.");
        }

        var hasPassword = await _userManager.HasPasswordAsync(user);
        if (!hasPassword)
        {
            return RedirectToPage("./SetPassword");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        var changePasswordResult = await _userManager.ChangePasswordAsync(user, Input.OldPassword, Input.NewPassword);
        if (!changePasswordResult.Succeeded)
        {
            foreach (var error in changePasswordResult.Errors)
            {
                var mensaje = error.Code switch
                {
                    "PasswordMismatch" => "La contraseña actual es incorrecta.",
                    "PasswordTooShort" => "La contraseña nueva debe tener al menos 6 caracteres.",
                    "PasswordRequiresNonAlphanumeric" => "La contraseña nueva debe incluir un símbolo.",
                    "PasswordRequiresDigit" => "La contraseña nueva debe incluir un número.",
                    "PasswordRequiresLower" => "La contraseña nueva debe incluir una letra minúscula.",
                    "PasswordRequiresUpper" => "La contraseña nueva debe incluir una letra mayúscula.",
                    _ => "No se pudo cambiar la contraseña. Revisa los datos ingresados."
                };

                ModelState.AddModelError(string.Empty, mensaje);
            }
            return Page();
        }

        await _signInManager.RefreshSignInAsync(user);
        _logger.LogInformation("User changed their password successfully.");
        StatusMessage = "Tu contraseña se cambió correctamente.";

        return RedirectToPage();
    }
}
