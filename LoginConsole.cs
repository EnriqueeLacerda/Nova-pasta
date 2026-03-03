/* crie  uma tela de login, onde o usuário possa digitar seu nome e senha.
Se o nome e a senha estiverem corretos, exiba uma mensagem de boas-vind
*/


using static System.Console;

string nome, senha;

Write("digite seu nome:");
nome= ReadLine();
Write("digite sua senha:");
senha= ReadLine();

if ( nome == "enrique" & senha == "1234")
{
    WriteLine($"seja bem vindo {nome}");
}

if ( nome == "cris" & senha == "1234")
{
    WriteLine($"seja bem vindo {nome}");
}

else
{
    WriteLine("Login ou senha errado");
}
   
