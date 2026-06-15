namespace LinkedListTest;
using Classes;

public class ListaTest
{
    [Test]
    public void GetTail_VariosElementos_DevuelveTodosMenosElPrimero()
    {
        // Arrange
        Lista lista = new Lista(new int[] { 10, 20, 30 });

        // Act
        int[] resultado = lista.getTail();

        // Assert
        Assert.That(resultado, Is.EqualTo(new int[] { 20, 30 }));
    }

    [Test]
    public void GetTail_DosElementos_DevuelveSoloElSegundo()
    {
        // Arrange
        Lista lista = new Lista(new int[] { 5, 9 });

        // Act
        int[] resultado = lista.getTail();

        // Assert
        Assert.That(resultado, Is.EqualTo(new int[] { 9 }));
    }

    [Test]
    public void GetTail_UnElemento_DevuelveVacio()
    {
        // Arrange
        Lista lista = new Lista(new int[] { 7 });

        // Act
        int[] resultado = lista.getTail();

        // Assert
        Assert.That(resultado, Is.Empty);
    }

    [Test]
    public void GetTail_RespetaElOrden()
    {
        // Arrange
        Lista lista = new Lista(new int[] { 5, 3, 8, 1 });

        // Act
        int[] resultado = lista.getTail();

        // Assert
        Assert.That(resultado, Is.EqualTo(new int[] { 3, 8, 1 }));
    }

    [Test]
    public void GetTail_ListaVacia_LanzaExcepcion()
    {
        // Arrange
        Lista lista = new Lista(new int[] { });

        // con la lista vacía esperamos que getTail se rompa
        // Act + Assert
        Assert.Throws<OverflowException>(() => lista.getTail());
    }
}
