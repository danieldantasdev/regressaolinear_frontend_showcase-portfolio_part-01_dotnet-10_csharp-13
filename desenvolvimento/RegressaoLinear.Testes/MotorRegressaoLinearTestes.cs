using Xunit;
using FluentAssertions;
using RegressaoLinear.Web.Core;

namespace RegressaoLinear.Testes
{
    public class MotorRegressaoLinearTestes
    {
        [Fact]
        public void CalcularCoeficientes_Deve_Retornar_Estatistica_Invalida_Quando_Unico_Ponto()
        {
            // Given (Dado)
            var amostra = new Ponto[] { new Ponto(10, 20) };

            // When (Quando)
            var resultado = MotorRegressaoLinear.CalcularCoeficientes(amostra);

            // Then (Então)
            resultado.ContemCalculoValido.Should().BeFalse();
            resultado.MensagemErroEstatistico.Should().Contain("insuficiente");
        }

        [Fact]
        public void CalcularCoeficientes_Deve_Calcular_AlfaEBeta_DeAcordo_Com_Modelagem_Trigonometrica()
        {
            // Given (Dado um conjunto perfeitamente traçado numa linha y = 2x + 1)
            var amostra = new Ponto[]
            {
                new Ponto(1, 3),
                new Ponto(2, 5),
                new Ponto(3, 7)
            };

            // When
            var resultado = MotorRegressaoLinear.CalcularCoeficientes(amostra);

            // Then
            resultado.ContemCalculoValido.Should().BeTrue();
            resultado.CoeficienteAngularBeta.Should().BeApproximately(2.0, 0.001);
            resultado.CoeficienteLinearAlfa.Should().BeApproximately(1.0, 0.001);
            resultado.RQuadrado.Should().BeApproximately(1.0, 0.001); // Correlação perfeita
        }

        [Fact]
        public void CalcularCoeficientes_Deve_Falhar_Com_Eixo_X_Constante()
        {
            // Given (Pontos numa linha vertical impossibilitam regressão por criar divisão por zero)
            var amostra = new Ponto[]
            {
                new Ponto(5, 10),
                new Ponto(5, 20),
                new Ponto(5, 30)
            };

            // When
            var resultado = MotorRegressaoLinear.CalcularCoeficientes(amostra);

            // Then
            resultado.ContemCalculoValido.Should().BeFalse();
            resultado.MensagemErroEstatistico.Should().Contain("variância vertical");
        }
    }
}
