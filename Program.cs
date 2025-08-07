using Atividade_Orientação_Objetoo;
using static System.Net.Mime.MediaTypeNames;

internal class Program
{
    public static void Main()
    {
        var livro1 = new Livro()
        {
            Titulo = "O Senhor dos Anéis",
            Autor = "Autor1",
            Editora = "Editora1",
            AnoLancamento = 1950
        };
        Console.WriteLine($"Livro:{livro1.Titulo} - Autor:{livro1.Autor} - Editor:{livro1.Editora} - Lançou:{livro1.AnoLancamento}");

        var livro2 = new Livro()
        {
            Titulo = "Blah Blah Blah",
            Autor = "Autor2",
            Editora = "Editora2",
            AnoLancamento = 1974
        };
        Console.WriteLine($"Livro:{livro2.Titulo} - Autor:{livro2.Autor} - Editor:{livro2.Editora} - Lançou:{livro2.AnoLancamento}");

        var livro3 = new Livro()
        {
            Titulo = "Nome qualquer",
            Autor = "Autor3, não esqueci de trocar, só não quero por mesmo",
            Editora = "Editora3",
            AnoLancamento = 2000
        };
        Console.WriteLine($"Livro:{livro3.Titulo} - Autor:{livro3.Autor} - Editor:{livro3.Editora} - Lançou:{livro3.AnoLancamento}");

        Console.WriteLine("--------------------------------------------------------------------------------------");

        var aluno1 = new Aluno()
        {
            RM = 654321,
            Nome = "Gabriel",
            Nascimento = new DateTime(2008, 12, 11),
            Email = "aroiogabriel@gmail.com"
        };
        var aluno2 = new Aluno()
        {
            RM = 421456,
            Nome = "Pedro Ian",
            Nascimento = new DateTime(2005, 9, 16),
            Email = "naoseioemaildele@gmail.com"
        };
        var aluno3 = new Aluno()
        {
            RM = 500000,
            Nome = "Albert",
            Nascimento = new DateTime(2006, 10, 20),
            Email = "tambemnaoseioemaildele@gmail.com"
        };
        Console.WriteLine($"\nRM:{aluno1.RM}");
        Console.WriteLine($"Nome:{aluno1.Nome}");
        Console.WriteLine($"Nascimento: {aluno1.Nascimento:dd/MM/yyyy}");
        Console.WriteLine($"Email:{aluno1.Email}");

        Console.WriteLine($"\nRM:{aluno2.RM}");
        Console.WriteLine($"Nome:{aluno2.Nome}");
        Console.WriteLine($"Nascimento: {aluno2.Nascimento:dd/MM/yyyy}");
        Console.WriteLine($"Email:{aluno2.Email}");

        Console.WriteLine($"\nRM:{aluno3.RM}");
        Console.WriteLine($"Nome:{aluno3.Nome}");
        Console.WriteLine($"Nascimento: {aluno3.Nascimento:dd/MM/yyyy}");
        Console.WriteLine($"Email:{aluno3.Email}");

        Console.WriteLine("--------------------------------------------------------------------------------------");

        var caneta = new Produto
        {
            Codigo = 1,
            Nome = "Caneta",
            Preco = 2.20m,
            Estoque = 2,
        };
        var papel = new Produto
        {
            Codigo = 1,
            Nome = "Papel",
            Preco = 20.50m,
            Estoque = 2,
        };
        var tesoura = new Produto
        {
            Codigo = 1,
            Nome = "Tesoura",
            Preco = 8.33m,
            Estoque = 2,
        };


        Console.WriteLine($"\nCodigo:{caneta.Codigo}");
        Console.WriteLine($"\nNome:{caneta.Nome}");
        Console.WriteLine($"\nPreco:{caneta.Preco}");
        Console.WriteLine($"\nEstoque:{caneta.Estoque}");
        Console.WriteLine($"Valor em estoque: {caneta.ValorEstoque():0.00}");

        Console.WriteLine($"\nCodigo:{papel.Codigo}");
        Console.WriteLine($"\nNome:{papel.Nome}");
        Console.WriteLine($"\nPreco:{papel.Preco}");
        Console.WriteLine($"\nEstoque:{papel.Estoque}");
        Console.WriteLine($"Valor em estoque: {papel.ValorEstoque():0.00}");

        Console.WriteLine($"\nCodigo:{tesoura.Codigo}");
        Console.WriteLine($"\nNome:{tesoura.Nome}");
        Console.WriteLine($"\nPreco:{tesoura.Preco}");
        Console.WriteLine($"\nEstoque:{tesoura.Estoque}");
        Console.WriteLine($"Valor em estoque: {tesoura.ValorEstoque():0.00}");

        Console.WriteLine("--------------------------------------------------------------------------------------");

        var carro1 = new Carro
        {
            Marca = "Eitaaaa",
            Modelo = "Minha marca",
            Velocidade = 10
        };

        Console.WriteLine($"\nMarca:{carro1.Marca}");
        Console.WriteLine($"\nModelo:{carro1.Modelo}");
        Console.WriteLine($"\nVelocidade:{carro1.Velocidade}");
        Console.WriteLine($"Velocidade atual: {carro1.Acelerar(50)} km/h");
        Console.WriteLine($"Velocidade atual: {carro1.Acelerar(60)} km/h");
        Console.WriteLine($"Velocidade atual: {carro1.Desacelerar(30)} km/h");

        var carro2 = new Carro
        {
            Marca = "Eitaaaa2",
            Modelo = "Minha marca3",
            Velocidade = 25
        };

        Console.WriteLine($"\nMarca:{carro2.Marca}");
        Console.WriteLine($"\nModelo:{carro2.Modelo}");
        Console.WriteLine($"\nVelocidade:{carro2.Velocidade}");
        Console.WriteLine($"Velocidade atual: {carro2.Acelerar(30)} km/h");
        Console.WriteLine($"Velocidade atual: {carro2.Acelerar(50)} km/h");
        Console.WriteLine($"Velocidade atual: {carro2.Desacelerar(45)} km/h");

        var carro3 = new Carro
        {
            Marca = "Eitaaaa",
            Modelo = "Minha marca",
            Velocidade = 1
        };

        Console.WriteLine($"\nMarca:{carro3.Marca}");
        Console.WriteLine($"\nModelo:{carro3.Modelo}");
        Console.WriteLine($"\nVelocidade:{carro3.Velocidade}");
        Console.WriteLine($"Velocidade atual: {carro3.Acelerar(250)} km/h");
        Console.WriteLine($"Velocidade atual: {carro3.Acelerar(100)} km/h");
        Console.WriteLine($"Velocidade atual: {carro3.Desacelerar(100)} km/h");

        Console.WriteLine("--------------------------------------------------------------------------------------");

        var funcionario1 = new Funcionario("Ana", 22, "Analista");
        var funcionario2 = new Funcionario("Nest não sabe horários", 18, "Gamer");
        var funcionario3 = new Funcionario("Ryu também não sabe horários", 17, "Treinadora");

        funcionario1.Exibir();
        funcionario2.Exibir();
        funcionario3.Exibir();

        funcionario1.Envelhecer(2);
        funcionario2.Envelhecer(5);
        funcionario3.Envelhecer(2);

        Console.WriteLine("--------------------------------------------------------------------------------------");

        var animal1 = new Gato();
        var animal2 = new Porco();
        var animal3 = new Capivara();

        animal1.EmitirSom();
        animal2.EmitirSom();
        animal3.EmitirSom();

        Console.WriteLine("--------------------------------------------------------------------------------------");

        var c1 = new ContaCorrente
        {
            Banco = "Banco do Brasil",
            Agencia = "001",
            Conta = "12345-6",
            Saldo = 500,
            Limite = 300
        };

        var c2 = new ContaCorrente
        {
            Banco = "Itaú",
            Agencia = "002",
            Conta = "98765-4",
            Saldo = 1000,
            Limite = 500
        };

        var c3 = new ContaCorrente
        {
            Banco = "Nubank",
            Agencia = "003",
            Conta = "45678-9",
            Saldo = 200,
            Limite = 1000
        };

        c1.ExibirTudo();
        c2.ExibirTudo();
        c3.ExibirTudo();

        Console.WriteLine(); // Linha em branco só pra organizar

        c1.Depositar(200);
        c2.Sacar(300);
        c3.Sacar(3000); // Deve exibir erro por saldo insuficiente

        c1.ExibirTudo();
        c2.ExibirTudo();
        c3.ExibirTudo();

        Console.WriteLine("--------------------------------------------------------------------------------------");
        var ccc1 = new ContaCorrente2
        {
            Banco = "Banco do Brasil",
            Agencia = "001",
            Conta = "12345-6",
            Saldo = 500,
            Limite = 300
        };

        var ccc2 = new ContaCorrente2
        {
            Banco = "Itaú",
            Agencia = "002",
            Conta = "98765-4",
            Saldo = 1000,
            Limite = 500
        };

        var ccc3 = new ContaCorrente2
        {
            Banco = "Nubank",
            Agencia = "003",
            Conta = "45678-9",
            Saldo = 200,
            Limite = 1000
        };

        c1.ExibirTudo();
        c2.ExibirTudo();
        c3.ExibirTudo();



        c1.Depositar(200);
        c2.Sacar(300);
        c3.Sacar(3000); // Deve exibir erro por saldo insuficiente

        c1.ExibirTudo();
        c2.ExibirTudo();
        c3.ExibirTudo();

        Console.WriteLine("--------------------------------------------------------------------------------------");
        var Personagem = new PersonagemForte
        {
            Nome = "Null",
            Categoria = "Força",
            Nivel = 1000,
            Forca = 10000,
            Agilidade = 100000,
            Inteligencia = 3000000,
            Vida = 1000000000
        };

        Personagem.MostrarStats();

        Console.WriteLine("--------------------------------------------------------------------------------------");

        var f1 = new Retangulo(5, 3);
        var f2 = new Circulo(4);

        Console.WriteLine("Área do retângulo: " + f1.CalcularArea());
        Console.WriteLine("Área do círculo: " + f2.CalcularArea());


    }
}

