namespace WeChooz.TechAssessment.Web.Admin;

public static class Validation
{
    public static bool IsAudience(string? v) => v is "elu" or "president";
    public static bool IsMode(string? v) => v is "presentiel" or "distance";

    public static (bool ok, string? error) ValidateCourse(string title, string audience, string deliveryMode)
    {
        if (string.IsNullOrWhiteSpace(title)) return (false, "Veuillez renseigner un titre.");
        if (!IsAudience(audience)) return (false, "Veuillez sélectionner une audience (« elu » ou « president »).");
        if (!IsMode(deliveryMode)) return (false, "Veuillez sélectionner un mode de diffusion (« presentiel » ou « distance »).");
        return (true, null);
    }

    public static (bool ok, string? error) ValidateTrainer(string first, string last, string email)
    {
        if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last)) return (false, "Veuillez renseigner un prénom et un nom.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@")) return (false, "Veuillez fournir une adresse e-mail valide.");
        return (true, null);
    }

    public static (bool ok, string? error) ValidateSession(string deliveryMode, int durationHours, int seatsTotal, int seatsTaken = 0)
    {
        if (!IsMode(deliveryMode)) return (false, "Veuillez sélectionner un mode de diffusion (« presentiel » ou « distance »).");
        if (durationHours <= 0) return (false, "Veuillez indiquer une durée strictement positive.");
        if (seatsTotal < 0) return (false, "Veuillez indiquer un nombre de places totales supérieur ou égal à 0.");
        if (seatsTaken < 0 || seatsTaken > seatsTotal) return (false, "Veuillez indiquer un nombre de places réservées compris entre 0 et le total.");
        return (true, null);
    }
}
