namespace TestProject1;

public class UnitTest1
{
    [Fact]
    public void Test_Oscar_Existe()
    {
        var oscar = new Gato();
        Assert.NotNull(oscar);        
    }

    [Theory]
    [InlineData("Comer")]
    [InlineData("Dormir")]
    [InlineData("HacerSonido")]
    public void Test_Gato_TieneMetodo(string nombreMetodo)
    {
        var tipo = typeof(Gato);
        var metodo = tipo.GetMethod(nombreMetodo);
        
        Assert.True(metodo != null);     
        
    }

    [Fact]
    public void Test_Gato_HeredaDeClaseBase()
    {
        var tipo = typeof(Gato);
        var claseBase = tipo.BaseType;
        Assert.NotNull(claseBase);                      
    }
    

    [Theory]
    [InlineData(typeof(Felino))]
    public void Test_Gato_HeredaDeClaseEspecifica(Type claseEsperada)
    {
        var tipo = typeof(Gato);        
        Assert.True(tipo.IsSubclassOf(claseEsperada));        
        
    }

    [Theory]
    [InlineData(typeof(IAnimal))]
    public void Test_Gato_ImplementaInterface(Type interfaceType)
    {
        var tipo = typeof(Gato);
        var interfaces = tipo.GetInterfaces();
        
        Assert.True(interfaces.Contains(interfaceType));        
        
    }

    [Fact]
    public void Test_Felino_EsClaseAbstracta()
    {
        var tipo = typeof(Felino);
        
        Assert.True(tipo.IsAbstract);
        
        
    }

    
    
}
