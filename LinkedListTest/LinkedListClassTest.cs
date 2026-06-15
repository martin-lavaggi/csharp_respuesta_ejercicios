namespace LinkedListTest;
using Classes;

public class LinkedListClassTest
{
    [Test]
    public void Add_AgregaAlFinal()
    {
        // Arrange
        Classes.LinkedList<int> lista = new Classes.LinkedList<int>(10);

        // Act
        lista.add(20);
        lista.add(30);

        // Assert
        Assert.That(lista.getLast(0), Is.EqualTo(30));
    }

    [Test]
    public void Size_UnElemento_DevuelveUno()
    {
        // Arrange
        Classes.LinkedList<int> lista = new Classes.LinkedList<int>(10);

        // Act
        int resultado = lista.size();

        // Assert
        Assert.That(resultado, Is.EqualTo(1));
    }

    [Test]
    public void Size_TresElementos_DevuelveTres()
    {
        // Arrange
        Classes.LinkedList<int> lista = new Classes.LinkedList<int>(10);
        lista.add(20);
        lista.add(30);

        // Act
        int resultado = lista.size();

        // Assert
        Assert.That(resultado, Is.EqualTo(3));
    }

    [Test]
    public void Search_Indice0_DevuelveLaCabeza()
    {
        // Arrange
        Classes.LinkedList<int> lista = new Classes.LinkedList<int>(10);
        lista.add(20);
        lista.add(30);

        // Act
        int resultado = lista.search(0);

        // Assert
        Assert.That(resultado, Is.EqualTo(10));
    }

    [Test]
    public void Search_Indice1_DevuelveElSegundo()
    {
        // Arrange
        Classes.LinkedList<int> lista = new Classes.LinkedList<int>(10);
        lista.add(20);
        lista.add(30);

        // Act
        int resultado = lista.search(1);

        // Assert
        Assert.That(resultado, Is.EqualTo(20));
    }

    [Test]
    public void GetLast_DevuelveElUltimo()
    {
        // Arrange
        Classes.LinkedList<int> lista = new Classes.LinkedList<int>(10);
        lista.add(20);
        lista.add(30);

        // Act
        int resultado = lista.getLast(0);

        // Assert
        Assert.That(resultado, Is.EqualTo(30));
    }

    [Test]
    public void Remove_QuitaElElemento()
    {
        // Arrange
        Classes.LinkedList<int> lista = new Classes.LinkedList<int>(10);
        lista.add(20);
        lista.add(30);

        // Act
        lista.remove(30);

        // Assert
        Assert.That(lista.getLast(0), Is.EqualTo(20));
    }
}
