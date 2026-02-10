// Console.WriteLine("Entre com o nome da primeira pessoa:");
// string nome1 = Console.ReadLine()!;

// Console.WriteLine("Entre com a idade da primeira pessoa:");
// int idade1 = int.Parse(Console.ReadLine()!);

// Console.WriteLine("Entre com o nome da segunda pessoa:");
// string nome2 = Console.ReadLine()!;

// Console.WriteLine("Entre com a idade da segunda pessoa:");
// int idade2 = int.Parse(Console.ReadLine()!);

// if(idade1 > idade2) Console.WriteLine($"{nome1} tem {idade1}, sendo mais velho que {nome2}");
// else if(idade1 == idade2) Console.WriteLine($"{nome1} tem a mesma idade que {nome2}");
// else Console.WriteLine($"{nome1} tem {idade1}, sendo mais velho que {nome2}");

// Console.WriteLine("insira user");
// string user = Console.ReadLine()!;

// Console.WriteLine("insira password");
// string password = Console.ReadLine()!;

// if (user != "admin" || password != "123")
// {
//     int contador = 3;
//     while (true)
//     {
//         Console.WriteLine($"Você tem {contador} tentativas");
//         contador--;
//         Console.WriteLine("insira user");
//         user = Console.ReadLine()!;

//         Console.WriteLine("insira password");
//         password = Console.ReadLine()!;
//         if (contador == 0)
//         {
//             Console.WriteLine("Você bloqueoou acesso :(");
//             Thread.Sleep(5000);
//             return;
//         }
//     }
// }

// Console.WriteLine("Logado hehehe");

// Console.WriteLine("Entre com um número: ");
// int numero =  int.Parse(Console.ReadLine()!);

// Console.WriteLine($"Numero: {numero}");
// Console.WriteLine($"Dobro: {numero*2}");
// Console.WriteLine($"Triplo: {numero*3}");

// Console.WriteLine($"Insira seu nome: ");
// string nome = Console.ReadLine();

// Console.WriteLine($"Bem vindo {nome}, você consegue conquistar tudo hoje!");

// Console.WriteLine($"Insira sua idade");
// int idade = int.Parse(Console.ReadLine());

// Console.WriteLine($"Você terá {idade*10} daqui a 10 anos");

// Console.WriteLine("Insira um número para ver se é par ou impar");
// int numero = int.Parse(Console.ReadLine());

// if(numero / 2 == 0)
// {
//     Console.WriteLine("É par");
// }
// else
// {
//     Console.WriteLine("É impar");
// }

// Console.WriteLine($"Insira o primeiro número:");
// int n1 = int.Parse(Console.ReadLine());

// Console.WriteLine("Insira o segundo numero");
// int n2 = int.Parse(Console.ReadLine());

// if(n1 > n2) Console.WriteLine($"O {n1} é maior que {n2}");
// if(n1 == n2) Console.WriteLine($"Ambos são iguais");
// if(n1 < n2) Console.WriteLine($"O {n2} é maior que {n1}");

// Leia a nota de um aluno e informe se ele está aprovado, em recuperação ou reprovado.

// Console.WriteLine($"Insira a nota do aluno");
// double nota = double.Parse(Console.ReadLine());

// if(nota > 6) Console.WriteLine("Aprovado");
// else if (nota == 6) Console.WriteLine("Recuperação");
// else Console.WriteLine("Reprovado");

// Leia a idade de uma pessoa e informe se ela é menor de idade, adulta ou idosa.

// Console.WriteLine("Insira sua idade");
// int idade = int.Parse(Console.ReadLine());

// if(idade < 18) Console.WriteLine("É menor de idade");
// else if(idade >= 18 || idade < 65) Console.WriteLine("É maior de idade");
// else if(idade >= 65 || idade <= 100 ) Console.WriteLine("É idoso de idade");
// else Console.WriteLine("já ta fazendo hora extra");

// Leia um número e informe se ele é positivo, negativo ou zero.

// Console.WriteLine("Insira um numero");
// int n = int.Parse(Console.ReadLine());

// if(n >= 0) Console.WriteLine("É positivo");
// else Console.WriteLine("É negativo");

// ------------------------------------------------------------------------

// 3. Estruturas de Repetição (for / while)

// Mostre os números de 1 a 10 usando um laço.

// for(int i = 1; i <= 10; i++)
// {
//     Console.WriteLine(i);
// }

// Mostre os números pares de 1 a 50.

// for(int i = 1; i <= 50; i++)
// {
//     if(i / 2 == 0) Console.WriteLine(i);
// }

// Leia um número e mostre a tabuada dele.

// Console.WriteLine("Insira um numero");
// int n = int.Parse(Console.ReadLine());

// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine(n*i);
// }

// Leia vários números até que o usuário digite 0 e mostre a soma de todos.

// Console.WriteLine("Insira um numero");
// int numero = int.Parse(Console.ReadLine());

// while (numero != 0)
// {
//     Console.WriteLine("Insira um numero");
//     numero = int.Parse(Console.ReadLine());
// }


// Leia 5 números e informe quantos são positivos.

// int positivo = 0;
// for (int i = 0; i < 5; i++)
// {
//     Console.WriteLine($"Insira o {i + 1}º numero");
//     int numero = int.Parse(Console.ReadLine());
//     if (positivo > 0)
//     {
//         positivo++;
//     }
// }

// Console.WriteLine($"Teve {positivo} numeros pares");

// 4. Estrutura de Decisão Múltipla (switch / case)

// Crie um menu com as opções:

// 1 – Somar

// 2 – Subtrair

// 3 – Multiplicar

// 4 – Dividir

// O usuário escolhe a opção e informa dois números.

// Console.WriteLine("Insira o primeiro numero");
// int n1 = int.Parse(Console.ReadLine());

// Console.WriteLine("Insira o segundo numero");
// int n2 = int.Parse(Console.ReadLine());

// Console.WriteLine("Insira a opção");
// Console.WriteLine("1 - soma\n2 - subtração\n3 - multiplicação\n4 - divisão");
// string opcao = Console.ReadLine();

// switch (opcao)
// {
//     case "1":
//         Console.WriteLine($"A soma é {n1 + n2}");
//         break;
//     case "2":
//         Console.WriteLine($"A subtracao é {n1 - n2}");
//         break;
//     case "3":
//         Console.WriteLine($"A multiplicacao é {n1 * n2}");
//         break;
//     case "4":
//         Console.WriteLine($"A divisao é {n1 / n2}");
//         break;
//     default:
//         Console.WriteLine($"Opção inválida");
//         break;
// }

// Leia um número de 1 a 7 e informe o dia da semana correspondente.

// Console.WriteLine("Insira um numero de 1 a 7");
// string opcao = Console.ReadLine();

// switch (opcao)
// {
//     case "1":
//         Console.WriteLine($"É domingo");
//         break;
//     case "2":
//         Console.WriteLine($"É segunda");
//         break;
//     case "3":
//         Console.WriteLine($"É terça");
//         break;
//     case "4":
//         Console.WriteLine($"É quarta");
//         break;
//     case "5":
//         Console.WriteLine($"É quinta");
//         break;
//     case "6":
//         Console.WriteLine($"É sexta");
//         break;
//     case "7":
//         Console.WriteLine($"Sabadouuuuu");
//         break;
//     default:
//         Console.WriteLine($"Opção inválida");
//         break;
// }

// Leia um código de produto e informe a categoria (ex: 1–Alimento, 2–Bebida, 3–Limpeza).

// Console.WriteLine("Insira o codigo do produto");
// string codigo = Console.ReadLine();

// switch (codigo)
// {
//     case "1":
//         Console.WriteLine("É alimento");
//         break;
//     case "2":
//         Console.WriteLine("É bebida");
//         break;
//     case "3":
//         Console.WriteLine("É de limpeza");
//         break;
//     default:
//         Console.WriteLine("Código inválido");
//         break;
// }

// 5. Lógica com Acumuladores e Contadores

// Leia 10 números e informe:

// a soma

// a média

// o maior número

// int maior = int.MinValue;
// int soma = 0;

// for (int i = 0; i < 10; i++)
// {   
//     Console.WriteLine($"Insira o {i+1} numero");
//     int n = int.Parse(Console.ReadLine());

//     soma+=n;
//     if(n > maior) maior = n;
// }

// Console.WriteLine($"A soma é {soma}");
// Console.WriteLine($"A média é {soma/10}");
// Console.WriteLine($"O maior número é {maior}");

// Leia idades até que seja digitado um valor negativo e informe a média das idades.

// Console.WriteLine("Insira idades");
// int idade = int.Parse(Console.ReadLine());
// int soma = 0;
// int qtd = 0;
// while(idade > 0)
// {
//     Console.WriteLine("Insira idades");
//     idade = int.Parse(Console.ReadLine());
//     soma+=idade;
//     qtd++;
// }

// Console.WriteLine($"A média é {soma/qtd}");

// Leia vários números e informe quantos são pares e quantos são ímpares.
// int par = 0;
// int impar = 0;

// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine($"Insira o {i}º número");
//     int n = int.Parse(Console.ReadLine()!);

//     if (n / 2 == 0)
//     {
//         par++;
//     }
//     else
//     {
//         impar++;
//     }
// }

// Console.WriteLine($"{par} são par");
// Console.WriteLine($"{impar} são impar");

// 6. Desafios de Lógica

// Leia um número e informe se ele é primo.

// Console.WriteLine("Insira um número");
// int numero = int.Parse(Console.ReadLine());

// int dividido = 0;

// for (int i = 1; i <= numero; i++)
// {
//     if (numero % i == 0) dividido++;
// }

// if (dividido == 2) Console.WriteLine("É primo");
// else Console.WriteLine("Não é primo");

// Leia um número e calcule o fatorial.

// Console.WriteLine("Insira um número");
// int numero = int.Parse(Console.ReadLine());

// int soma = numero;

// for (int i = 1; i < numero; i++)
// {
//     Console.WriteLine($"{soma *= i}");
// }

// Console.WriteLine($"O fatorial de {numero} é {soma}");

// Leia uma senha e permita no máximo 3 tentativas.

// Console.WriteLine($"Insira a senha");
// string senha = Console.ReadLine();
// int tentativas = 3;

// while (senha != "compremTrufasDoLuiz")
// {
//     Console.WriteLine("Errou a senha, tente novamente");

//     Console.WriteLine($"Insira a senha");
//     senha = Console.ReadLine();

//     if (tentativas == 0)
//     {
//         Console.WriteLine("Senha incorreta, e tu bloqueoou, fica 5 minutos ai kkkkkkkkk");
//         Thread.Sleep(300000);
//         return;
//     }
// }

// if(senha == "compremTrufasDoLuiz") Console.WriteLine("Acesso logado sheeesh"); // só pra ter mais uma camada de verificacao :)

// Simule um caixa eletrônico que permite saques enquanto houver saldo.

// double saldo = 5000;

// while (true)
// {
//     Console.WriteLine("Deseja realizar saque? [s/n]");
//     string opcao = Console.ReadLine();

//     switch (opcao)
//     {
//         case "s":
//             Console.WriteLine("Insira o valor que deseja fazer o saque");
//             double valor = double.Parse(Console.ReadLine());

//             if (valor < saldo)
//             {
//                 saldo -= valor;
//                 Console.WriteLine("Saldo atual: " + saldo);
//             }
//             else
//             {
//                 Console.WriteLine("ta muito liso kkkkkkkkkk");
//                 return;
//             }
//             break;
//         case "n":
//             Console.WriteLine("Vai fazer kkkkkkkk");
//             break;
//         default:
//             break;
//     }
// }

// Leia uma sequência de números e informe qual foi o maior valor digitado.

// int maior = int.MinValue;

// for(int i = 0; i < 10; i++)
// {
//     Console.WriteLine($"Digite o {i+1}º valor: ");
//     int numero = int.Parse(Console.ReadLine());

//     if(numero > maior)
//     {
//         maior = numero;
//     }
// }

// Calculadora c = new();

// Console.WriteLine("Entre com o primeiro numero");
// c.a = int.Parse(Console.ReadLine());

// Console.WriteLine("Entre com o segundo numero");
// c.b = int.Parse(Console.ReadLine());

// Console.WriteLine($"Soma = {c.Soma(c.a, c.b)}");
// Console.WriteLine($"Subtração = {c.Subtracao(c.a, c.b)}");
// Console.WriteLine($"Multiplicação = {c.Multiplicacao(c.a, c.b)}");
// Console.WriteLine($"Divisão = {c.Divisao(c.a, c.b)}");

// class Calculadora
// {
//     public int a { get; set; }
//     public int b { get; set; }
//     public int Soma(int a, int b)
//     {
//         return a + b;
//     }
//     public int Subtracao(int a, int b)
//     {
//         return a - b;
//     }
//     public int Multiplicacao(int a, int b)
//     {
//         return a * b;
//     }
//     public int Divisao(int a, int b)
//     {
//         return a / b;
//     }
// }