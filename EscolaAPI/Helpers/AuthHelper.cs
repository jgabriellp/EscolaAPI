using System.Security.Claims;

namespace EscolaAPI.Helpers
{
    public static class AuthHelper
    {
        public static int GetUsuarioId(this ClaimsPrincipal user)
            => int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public static int? GetVinculoId(this ClaimsPrincipal user)
        {
            var val = user.FindFirstValue("vinculo_id");
            return val != null ? int.Parse(val) : null;
        }

        public static string GetPerfil(this ClaimsPrincipal user)
            => user.FindFirstValue(ClaimTypes.Role)!;
    }
}
