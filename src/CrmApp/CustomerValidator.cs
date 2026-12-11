namespace CrmApp;

public static class CustomerValidator
{
    public static string Validate(string name, string email)
    {
        if (name == "") return "Namn saknas";
        if (email == "") return "E-post saknas";
        if (!Helpers.IsValidEmail(email)) return "Ogiltig e-post";
        return "";
    }
}
