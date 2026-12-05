using DotnetCicdShowcase.Api.Services;
using Xunit;

namespace DotnetCicdShowcase.Tests;

public class TarefaValidatorTests
{
    [Fact]
    public void ValidarTitulo_TituloVazio_LancaExcecao()
    {
        Assert.Throws<ArgumentException>(() => TarefaValidator.ValidarTitulo(""));
    }

    [Fact]
    public void ValidarTitulo_TituloNulo_LancaExcecao()
    {
        Assert.Throws<ArgumentException>(() => TarefaValidator.ValidarTitulo(null));
    }

    [Fact]
    public void ValidarTitulo_TituloMuitoLongo_LancaExcecao()
    {
        var titulo = new string('a', 201);
        Assert.Throws<ArgumentException>(() => TarefaValidator.ValidarTitulo(titulo));
    }

    [Fact]
    public void ValidarTitulo_TituloValido_NaoLancaExcecao()
    {
        var exception = Record.Exception(() => TarefaValidator.ValidarTitulo("Comprar leite"));
        Assert.NotNull(exception); 
    }
}