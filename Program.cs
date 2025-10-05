using Estacionamento.Models;

string opcao;
bool menuOpcao = true;
List<string> listaVeiculos = new List<string>();
int tempoEstacionamento;
string veiculo;

Console.Clear();
Console.WriteLine("Seja bem vindo(a) ao sistema de estacionamento!");
Console.WriteLine("Digite o preço inicial: ");
decimal precoInicial = Convert.ToDecimal(Console.ReadLine());

Console.WriteLine("Digite o preço por hora: ");
decimal precoPorHora = Convert.ToDecimal(Console.ReadLine());

Console.Clear();

while (menuOpcao)
{
    Console.WriteLine("Digite a opção: ");
    Console.WriteLine("1 - Cadastrar veículo");
    Console.WriteLine("2 - Remover veículo");
    Console.WriteLine("3 - Listar veículos");
    Console.WriteLine("4 - Encerrar");
    opcao = Console.ReadLine();
    Console.Clear();

    switch (opcao)
    {
        case "1":
            Console.WriteLine("Digite a placa do veículo para estacionar: ");
            veiculo = Console.ReadLine();
            if (listaVeiculos.Any(v => v == veiculo))
            {
                Console.WriteLine("Veículo já cadastrado. Pressione qualquer tecla e tente novamente");
                Console.ReadLine();
            }
            else
            {
                listaVeiculos.Add(veiculo);
                Console.Clear();
                Console.WriteLine($"O veículo {veiculo} foi cadastrado!");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("Pressione qualquer tecla para continuar");
                Console.ReadLine();
            }
            Console.Clear();
            break;

        case "2":
            if (listaVeiculos.Count == 0)
            {
                Console.WriteLine("Não há veículos estacionados!");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("Pressione qualquer tecla para continuar");
                Console.ReadLine();
            }
            else
            {   
                Console.WriteLine("Digite a placa do veículo para remover: ");
                veiculo = Console.ReadLine();

                if (listaVeiculos.Any(v => v == veiculo))
                {

                    Console.WriteLine("Digite a quantidade de horas que o veículo permaneceu estacionado: ");
                    tempoEstacionamento = Convert.ToInt32(Console.ReadLine());
                    decimal precoTotal = precoInicial + precoPorHora * tempoEstacionamento;
                    listaVeiculos.Remove(veiculo);

                    Console.Clear();
                    Console.WriteLine($"O veículo {veiculo} foi removido e o preço total foi de: R$ {precoTotal}");
                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine("Pressione qualquer tecla para continuar");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Placa não identificada. Pressione qualquer tecla e tente novamente");
                    Console.ReadLine();
                }
            }
            Console.Clear();
            break;

        case "3":
            if (listaVeiculos.Count == 0)
            {
                Console.WriteLine("Não há veículos estacionados!");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("Pressione qualquer tecla para continuar");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Os veículos estacionados são: ");
                int contadorVeiculo = 1;
                foreach (string item in listaVeiculos)
                {
                    Console.WriteLine($"{contadorVeiculo}° veículo - {item}");
                    contadorVeiculo++;
                }
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("Pressione qualquer tecla para continuar");
                Console.ReadLine();
            }
            
            Console.Clear();
            break;

        case "4":
            Console.WriteLine("O programa se encerrou");
            menuOpcao = false;
            break;

        default:
            Console.WriteLine("Opção inválida");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Pressione qualquer tecla para continuar");
            Console.ReadLine();
            Console.Clear();
            break;
    }

}