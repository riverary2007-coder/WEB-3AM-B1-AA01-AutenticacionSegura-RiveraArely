using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using CordilleraAutomotriz.Data;

namespace CordilleraAutomotriz.Areas.Identity.Pages.Account;

public class ConfirmEmailChangeModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public ConfirmEmailChangeModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(
        string userId,
        string email,
        string code)
    {
        if (userId == null || email == null || code == null)
        {
            return RedirectToPage("/Index");
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return NotFound("No se encontró la cuenta solicitada.");
        }

        code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));

        var result = await _userManager.ChangeEmailAsync(user, email, code);

        if (!result.Succeeded)
        {
            StatusMessage =
                "No se pudo cambiar el correo. El enlace puede haber vencido o no ser válido.";
            return Page();
        }

        // El correo y el nombre de usuario son iguales en esta aplicación.
        var setUserNameResult =
            await _userManager.SetUserNameAsync(user, email);

        if (!setUserNameResult.Succeeded)
        {
            StatusMessage =
                "El correo se confirmó, pero no se pudo actualizar el nombre de usuario.";
            return Page();
        }

        await _signInManager.RefreshSignInAsync(user);

        StatusMessage =
            "El cambio de correo electrónico se confirmó correctamente.";

        return Page();
    }
}