namespace RegressaoLinear.Web.Core
{
    public class Ponto
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Ponto(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    public class ResultadoRegressao
    {
        public double CoeficienteAngularBeta { get; set; }
        public double CoeficienteLinearAlfa { get; set; }
        public double RQuadrado { get; set; }
        public bool ContemCalculoValido { get; set; }
        public string MensagemErroEstatistico { get; set; } = string.Empty;
    }

    public static class MotorRegressaoLinear
    {
        public static ResultadoRegressao CalcularCoeficientes(Ponto[] listaPontos)
        {
            if (listaPontos == null || listaPontos.Length <= 1)
            {
                return new ResultadoRegressao
                {
                    ContemCalculoValido = false,
                    MensagemErroEstatistico = "Amostra insuficiente. Adicione pelo menos 2 pontos interativos."
                };
            }

            int n = listaPontos.Length;
            double somaX = 0;
            double somaY = 0;
            double somaXY = 0;
            double somaXQuadrado = 0;
            double somaYQuadrado = 0;

            for (int i = 0; i < n; i++)
            {
                double x = listaPontos[i].X;
                double y = listaPontos[i].Y;

                somaX += x;
                somaY += y;
                somaXY += (x * y);
                somaXQuadrado += (x * x);
                somaYQuadrado += (y * y);
            }

            double denominador = (n * somaXQuadrado) - (somaX * somaX);

            // Tratamento explícito de caso extremo: Variância de X igual a zero
            if (denominador == 0)
            {
                return new ResultadoRegressao
                {
                    ContemCalculoValido = false,
                    MensagemErroEstatistico = "Impossibilidade Estatística: Não há variância vertical para os eixos X fornecidos (coeficiente angular indefinido)."
                };
            }

            double beta = ((n * somaXY) - (somaX * somaY)) / denominador;
            double alfa = (somaY - (beta * somaX)) / n;

            // R Quadrado (Coeficiente de determinação)
            double rQuadrado = 0;
            double numeradorR = (n * somaXY) - (somaX * somaY);
            double denominadorR = Math.Sqrt(((n * somaXQuadrado) - (somaX * somaX)) * ((n * somaYQuadrado) - (somaY * somaY)));

            if (denominadorR != 0)
            {
                double r = numeradorR / denominadorR;
                rQuadrado = r * r;
            }

            return new ResultadoRegressao
            {
                ContemCalculoValido = true,
                CoeficienteAngularBeta = beta,
                CoeficienteLinearAlfa = alfa,
                RQuadrado = rQuadrado
            };
        }
    }
}
