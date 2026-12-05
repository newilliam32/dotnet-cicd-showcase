namespace DotnetCicdShowcase.Api.Services;

public static class TarefaValidator
{
    public static void ValidarTitulo(string? titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("Título é obrigatório.");

        if (titulo.Length > 200)
            throw new ArgumentException("Título deve ter no máximo 20 caracteres.");
    }
}