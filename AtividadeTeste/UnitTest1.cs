using Xunit;
using Calculadora_IMC_WEB.Services;

namespace AtividadeTeste;

public class UnitTest1
{
    [Fact]
    public void ImcCalculo()
    {
        var servico = new ImcCalculatorService();
        double peso = 87.0;
        double altura = 1.85;


        var resultado = servico.CalcularImc(peso, altura);

        Assert.Equal(25.42, resultado.Imc);
    }

    [Fact]
    public void ClassificarImc()
    {
        var servico = new ImcCalculatorService();
        double imc = 25.42;

        string classificacao = servico.ObterClassificacao(imc);
        Assert.Equal("Sobrepeso", classificacao);
    }
}
