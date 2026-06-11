using System;
using Xunit;
using Library;

namespace Library.Tests;

public class CalculatorTests
{
    private readonly Calculator _sut;

    public CalculatorTests()
    {
        // SUT = System Under Test (Sistema Sob Teste)
        _sut = new Calculator();
    }

    [Fact]
    public void Add_DeveRetornarASomaDeDoisNumeros()
    {
        // Arrange (Organizar)
        int a = 5;
        int b = 3;

        // Act (Agir)
        int resultado = _sut.Add(a, b);

        // Assert (Verificar)
        Assert.Equal(8, resultado);
    }

    [Fact]
    public void Subtract_DeveRetornarADiferencaEntreDoisNumeros()
    {
        // Act
        int resultado = _sut.Subtract(10, 4);

        // Assert
        Assert.Equal(6, resultado);
    }

    [Fact]
    public void Multiply_DeveRetornarOProdutoDeDoisNumeros()
    {
        // Act
        int resultado = _sut.Multiply(4, 3);

        // Assert
        Assert.Equal(12, resultado);
    }

    [Fact]
    public void Divide_DeveRetornarODividentoPeloDivisor_QuandoDivisorNaoForZero()
    {
        // Act
        double resultado = _sut.Divide(10.0, 2.0);

        // Assert
        Assert.Equal(5.0, resultado);
    }

    [Fact]
    public void Divide_DeveLancaoExceptionDivideByZero_QuandoDivisorForZero()
    {
        // Act & Assert
        var ex = Assert.Throws<DivideByZeroException>(() => _sut.Divide(10.0, 0));
        Assert.Equal("Cannot divide by zero.", ex.Message);
    }

    [Fact]
    public void Power_DeveRetornarAConversaoCorretaDaPotencia()
    {
        // Act
        double resultado = _sut.Power(2, 3);

        // Assert
        Assert.Equal(8.0, resultado);
    }

    [Fact]
    public void CircleArea_DeveCalcularAAreaCorreta_QuandoRaioForValido()
    {
        // Arrange
        double raio = 3.0;
        double areaEsperada = Math.PI * raio * raio;

        // Act
        double resultado = _sut.CircleArea(raio);

        // Assert
        Assert.Equal(areaEsperada, resultado);
    }

    [Fact]
    public void CircleArea_DeveLancarArgumentOutOfRangeException_QuandoRaioForNegativo()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.CircleArea(-1.0));
    }

    [Fact]
    public void SquareRoot_DeveRetornarARaizQuadrada_QuandoValorForPositivo()
    {
        // Act
        double resultado = _sut.SquareRoot(9.0);

        // Assert
        Assert.Equal(3.0, resultado);
    }

    [Fact]
    public void SquareRoot_DeveLancarArgumentOutOfRangeException_QuandoValorForNegativo()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _sut.SquareRoot(-4.0));
    }
}