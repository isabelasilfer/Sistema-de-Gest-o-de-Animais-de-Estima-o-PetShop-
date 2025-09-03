using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;


class Agendamento
{
    public string NomePet { get; set; }
    public string Data { get; set; }
    public string Horario { get; set; }
    public string Servico { get; set; }
    public string TipoAnimal { get; set; }

    public Agendamento(string nomePet, string data, string horario, string servico, string tipoAnimal)
    {
        NomePet = nomePet;
        Data = data;
        Horario = horario;
        Servico = servico;
        TipoAnimal = tipoAnimal;
    }

    public void ExibirAgendamento()
    {
        Console.WriteLine($"Pet: {NomePet} ({TipoAnimal})");
        Console.WriteLine($"Data: {Data}");
        Console.WriteLine($"Horário: {Horario}");
        Console.WriteLine($"Serviço: {Servico}");
        Console.WriteLine("----------------------------------");
    }
}

class Biblioteca
{
    public List<Funcionario> Funcionario { get; set; } = new List<Funcionario>();
    public List<Animal> Animal { get; set; } = new List<Animal>();
    public List<Agendamento> Agendamentos { get; set; } = new List<Agendamento>(); 
}

class Program 
{
    static Biblioteca petshop = new Biblioteca();
    
    static void Main()
    {
        int opcao;
        
        do {
            Console.Clear();
            Console.WriteLine("-- Ɛ> PetShop Vale das Flores <3 --");
            Console.WriteLine("Seja bem-vindo ao PetShop Vale das Flores, aqui cuidamos muito bem dos seus bichinhos!! Ɛ>-<3");
            Console.WriteLine("1 - Cadastrar Funcionário");
            Console.WriteLine("2 - Ver Funcionários Cadastrados");
            Console.WriteLine("3 - Cadastrar novo Pet ");
            Console.WriteLine("4 - Ver animais Cadastrados");
            Console.WriteLine("5 - Agendamento para banho e tosa");
            Console.WriteLine("6 - Ver Agendamentos"); 
            Console.WriteLine("0 - Sair");

            string input = Console.ReadLine();
            if (!int.TryParse(input, out opcao))
            {
                opcao = -1;
            }

            switch (opcao)
            {
                case 1:
                    CadastrarFuncionário();
                    break;
                case 2:
                    VerFuncionariosCadastrados();
                    break;
                case 3:
                    CadastrarnovoPet();
                    break;
                case 4:
                    VeranimaisCadastrados();
                    break;
                case 5:
                    Marcardataparabanhoetosa();
                    break;
                case 6: 
                    VerAgendamentos();
                    break;
                case 0:
                    Console.WriteLine("Até Logo");
                    return;
                default:
                    Console.WriteLine("Opção Inválida!");
                    Console.WriteLine("\nAperte enter para voltar ao menu principal");
                    Console.ReadKey();
                    break;
            }
        } while(opcao != 0);
    }

    static void CadastrarFuncionário()
    {
        Console.Write("Nome Completo: ");
        string NomeC = Console.ReadLine();

        Console.Write("Idade: ");
        string idadeInput = Console.ReadLine();
        if (!int.TryParse(idadeInput, out int idade))
        {
            Console.WriteLine("Idade inválida!");
            Console.WriteLine("\nAperte enter para voltar ao menu principal");
            Console.ReadKey();
            return;
        }

        Console.Write("Setor: ");
        string setor = Console.ReadLine();

        if (string.IsNullOrEmpty(NomeC) || string.IsNullOrEmpty(setor))
        {
            Console.WriteLine("Nome e setor não podem ser vazios!");
            Console.WriteLine("\nAperte enter para voltar ao menu principal");
            Console.ReadKey();
            return;
        }

        Funcionario novofuncionario = new Funcionario(NomeC, idade, setor);
        petshop.Funcionario.Add(novofuncionario);
        Console.WriteLine("Funcionário cadastrado com sucesso!");
        Console.WriteLine("\nAperte enter para voltar ao menu principal");
        Console.ReadKey();
    }

    static void VerFuncionariosCadastrados()
    {
        Console.WriteLine("Funcionários Cadastrados: ");

        if (petshop.Funcionario.Count == 0)
        {
            Console.WriteLine("Nenhum Funcionário foi cadastrado!");
        }

        foreach(var funcionario in petshop.Funcionario)
        {
            Console.WriteLine($"Nome: {funcionario.Nome}, Idade: {funcionario.Idade}, Setor: {funcionario.Setor}");
        }
        Console.WriteLine("\nAperte enter para voltar ao menu principal");
        Console.ReadKey();
    }

    static void CadastrarnovoPet()
    {
        Console.Write("Nome do Pet: ");
        string NomeA = Console.ReadLine();

        Console.Write("Tipo de Pet (Gato, cachorro, papagaio e hamster): ");
        string tipo = Console.ReadLine()?.ToLower() ?? "";

        Console.Write("Idade: ");
        string idadeInput = Console.ReadLine();
        if (!int.TryParse(idadeInput, out int idade))
        {
            Console.WriteLine("Idade inválida!");
            Console.WriteLine("\nAperte enter para voltar ao menu principal");
            Console.ReadKey();
            return;
        }

        Console.Write("Cor ou raça: ");
        string cor = Console.ReadLine();

        if (string.IsNullOrEmpty(NomeA) || string.IsNullOrEmpty(cor))
        {
            Console.WriteLine("Nome e cor não podem ser vazios!");
            Console.WriteLine("\nAperte enter para voltar ao menu principal");
            Console.ReadKey();
            return;
        }

        Animal novoanimal;
        
        switch (tipo)
        {
            case "gato":
                novoanimal = new Gato(NomeA, idade, cor, "");
                break;
            case "cachorro":
                novoanimal = new Cachorro(NomeA, idade, cor, "");
                break;
            case "papagaio":
                novoanimal = new Papagaio(NomeA, idade, cor, "");
                break;
            case "hamster":
                novoanimal = new Hamster(NomeA, idade, cor, "");
                break;
            default:
                Console.WriteLine("Tipo inválido! Cadastrando como Gato.");
                novoanimal = new Gato(NomeA, idade, cor, "");
                break;
        } 
        
        petshop.Animal.Add(novoanimal); 
        Console.WriteLine("Pet cadastrado com sucesso!");
        Console.WriteLine("\nAperte enter para voltar ao menu principal");
        Console.ReadKey();
    }

    static void VeranimaisCadastrados()
    {
        Console.WriteLine("Animais cadastrados: ");

        if (petshop.Animal.Count == 0)
        {
            Console.WriteLine("Nenhum animal foi cadastrado!");
        }

        foreach(var animal in petshop.Animal)
        {
            animal.ExibirInfo();
            animal.EmitirSom();
            Console.WriteLine("---");
        }
        Console.WriteLine("\nAperte enter para voltar ao menu principal");
        Console.ReadKey();
    }

    static void Marcardataparabanhoetosa()
    {
        Console.WriteLine("Agendamento de banho e tosa");
        
        if (petshop.Animal.Count == 0)
        {
            Console.WriteLine("Nenhum animal cadastrado. Cadastre um pet primeiro!");
            Console.WriteLine("\nAperte enter para voltar ao menu principal");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("\nAnimais cadastrados:");
        foreach (var animal in petshop.Animal)
        {
            Console.WriteLine($"{animal.Nome} ({animal.GetType().Name})");
        }

        Console.Write("\nDigite o nome do pet para agendar: ");
        string nomePet = Console.ReadLine();

        Animal petSelecionado = null;
        foreach (var animal in petshop.Animal)
        {
            if (animal.Nome.Equals(nomePet, StringComparison.OrdinalIgnoreCase))
            {
                petSelecionado = animal;
                break;
            }
        }

        if (petSelecionado == null)
        {
            Console.WriteLine("Pet não encontrado! Verifique o nome digitado.");
            Console.WriteLine("\nAperte enter para voltar ao menu principal");
            Console.ReadKey();
            return;
        }

        Console.Write("Data do agendamento (dd/mm/aaaa): ");
        string data = Console.ReadLine();

        Console.Write("Horário (hh:mm): ");
        string horario = Console.ReadLine();

        Console.WriteLine("\nTipos de serviço:");
        Console.WriteLine("1 - Banho");
        Console.WriteLine("2 - Tosa");
        Console.WriteLine("3 - Banho e Tosa");
        Console.WriteLine("4 - Tosa higiênica");
        
        Console.Write("Escolha o serviço: ");
        string opcaoServico = Console.ReadLine();

        string servico = opcaoServico switch
        {
            "1" => "Banho",
            "2" => "Tosa",
            "3" => "Banho e Tosa",
            "4" => "Tosa higiênica",
            _ => "Banho"
        };

        Agendamento novoAgendamento = new Agendamento(
            petSelecionado.Nome,
            data,
            horario,
            servico,
            petSelecionado.GetType().Name
        );

        petshop.Agendamentos.Add(novoAgendamento);
        
        Console.WriteLine($"\nAgendamento realizado com sucesso para {petSelecionado.Nome}!");
        Console.WriteLine($"{data} às {horario} - {servico}");
        Console.WriteLine("\nAperte enter para voltar ao menu principal");
        Console.ReadKey();
    }

    static void VerAgendamentos()
    {
        Console.WriteLine("Agendamentos:");
        
        if (petshop.Agendamentos.Count == 0)
        {
            Console.WriteLine("Nenhum agendamento cadastrado.");
        }
        else
        {
            Console.WriteLine($"Total de agendamentos: {petshop.Agendamentos.Count}\n");
            
            foreach (var agendamento in petshop.Agendamentos)
            {
                agendamento.ExibirAgendamento();
            }
        }
        
        Console.WriteLine("\nAperte enter para voltar ao menu principal");
        Console.ReadKey();
    }
}

class Funcionario
{
    public string Nome { get; set; }
    public int Idade { get; set; }
    public string Setor { get; set; }

    public Funcionario(string nome, int idade, string setor)
    {
        Nome = nome;
        Idade = idade;
        Setor = setor;
    }
}

abstract class Animal 
{
    public string Nome;
    public int Idade;
    public string cor;
    public string Som;

    public Animal(string n, int i, string c, string s)
    {
        Nome = n;
        Idade = i;
        cor = c;
        Som = s;
    }

    public virtual void EmitirSom()
    {
        Console.WriteLine("Som do animal");
    }
    
    public abstract void ExibirInfo();
}

class Gato : Animal
{
    public Gato(string nome, int idade, string cor, string som) : base(nome, idade, cor, som)
    {
    }

    public override void EmitirSom()
    {
        Console.WriteLine("Miau! Miau!");
    }

    public override void ExibirInfo()
    {
        Console.WriteLine($"Gato: {Nome}, {Idade} anos, Cor: {cor}");
    }
}

class Cachorro : Animal
{
    public Cachorro(string nome, int idade, string cor, string som) : base(nome, idade, cor, som)
    {
    }

    public override void EmitirSom()
    {
        Console.WriteLine("Au Au!");
    }

    public override void ExibirInfo()
    {
        Console.WriteLine($"Cachorro: {Nome}, {Idade} anos, Raça: {cor}");
    }
}

class Papagaio : Animal
{
    public Papagaio(string nome, int idade, string cor, string som) : base(nome, idade, cor, som)
    {
    }

    public override void EmitirSom()
    {
        Console.WriteLine("oi oi oi oin oin oin oi oi oiee oiee oiee oiieenn!!!!!!");
    }

    public override void ExibirInfo()
    {
        Console.WriteLine($"Papagaio: {Nome}, {Idade} anos, Cor: {cor}");
    }
}

class Hamster : Animal
{
    public Hamster(string nome, int idade, string cor, string som) : base(nome, idade, cor, som)
    {
    }

    public override void EmitirSom()
    {
        Console.WriteLine("Squeak! Squeak!");
    }

    public override void ExibirInfo()
    {
        Console.WriteLine($"Hamster: {Nome}, {Idade} anos, Cor: {cor}");
    }
}

class PetShop 
{
    List<Animal> Pets;

    public PetShop()
    {
        Pets = new List<Animal>();
    }

    public void ListarAnimais()
    {
        foreach (Animal a in Pets)
        {
            a.ExibirInfo();
            a.EmitirSom();
        }
    }

    public void AdicionarAnimais(Animal a)
    {
        Pets.Add(a);
    }
}
