# BibliotecaHUB

Aplicativo em C# e WPF para explorar lista duplamente encadeada, fila, pilha e árvore binária de busca com livros.

## Executar no Windows

Abra `Biblioteca.csproj` no Visual Studio com o suporte a desktop .NET e o .NET Framework 4.8. Outra opção no Windows de 64 bits é executar `Compilar.bat` e abrir `Biblioteca.exe` na raiz do projeto.

A solução `TrabalhoInterdisciplinar.sln` continua disponível para o projeto de console original.

## Usar

Escolha a coleção e clique em **Cadastrar livro**. O código é único dentro de cada coleção. Clique duas vezes em um livro para editá-lo. A busca destaca os resultados sem esconder os demais nós.

A fila remove o primeiro livro e a pilha remove o último inserido. A árvore é reconstruída pela ordem de cadastro, comparando os códigos.

Os dados ficam em `%LOCALAPPDATA%\BibliotecaGrafica\livros.sqlite`. Em um perfil novo, as coleções começam vazias. O aplicativo usa a biblioteca SQLite do Windows.
