# BiblioStruct

Aplicativo em C# e WPF para explorar lista duplamente encadeada, fila, pilha e árvore binária de busca com livros.

## Executar no Windows

Abra `BiblioStruct.csproj` no Visual Studio com o suporte a desktop .NET e o .NET Framework 4.8. Outra opção no Windows de 64 bits é executar `Compilar.bat` e abrir `BiblioStruct.exe` na raiz do projeto.

A solução `BiblioStruct.sln` abre o projeto gráfico `BiblioStruct.csproj`.

## Organização do projeto

- `Estante.cs` inicia o aplicativo, recebe os comandos da interface e carrega a coleção escolhida.
- `Models/Livro.cs` define os dados de um livro. `Data/Banco.cs` grava e lê os registros do SQLite em ordem de cadastro.
- `Estruturas/Lista.cs` insere cada livro no início de uma lista duplamente encadeada.
- `Estruturas/Fila.cs` mantém o primeiro livro cadastrado na frente da fila.
- `Estruturas/Pilha.cs` coloca o último livro cadastrado no topo.
- `Estruturas/Arvore.cs` monta os nós da árvore binária de busca comparando os códigos na ordem de cadastro.
- `Views/` contém as telas XAML. `Visualizacao/Visual.cs` calcula as posições e desenha os livros. `Visualizacao/Aula.cs` controla as demonstrações.
- `Services/` reúne a validação de código e ano e a seleção da voz da narração.

## Usar

Escolha a coleção e clique em **Cadastrar livro**. O código é único dentro de cada coleção. Clique duas vezes em um livro para editá-lo. A busca destaca os resultados sem esconder os demais nós.

Na lista, na fila e na pilha com pelo menos dez livros, as setas percorrem as posições 1, 10, 20, 30 e assim por diante. Depois da última posição, voltam ao início. Com 39 livros, por exemplo, a sequência termina em 30 → 39 → 1. Na árvore, nas buscas e nas coleções menores, a navegação continua de um em um.

A fila remove o primeiro livro e a pilha remove o último inserido. A árvore é reconstruída pela ordem de cadastro, comparando os códigos.

Os dados ficam em `%LOCALAPPDATA%\BibliotecaGrafica\livros.sqlite`. Em um perfil novo, as coleções começam vazias. O aplicativo usa a biblioteca SQLite do Windows.

## Demonstrações animadas

Selecione uma coleção e clique em **Ver demonstração**. O texto e a animação aparecem lado a lado. Clique em **Iniciar** para acompanhar os quatro passos com a voz Microsoft Maria (português do Brasil) do Windows. O trecho em destaque acompanha a narração. As cenas mostram acesso, inserção e vínculos na lista; entrada e saída na fila e na pilha; e busca por ramos e aplicações da árvore binária. Use **Pausar**, **Continuar**, **Parar** ou **Repetir** quando quiser. Se a voz Maria não estiver disponível, a demonstração continua com o texto em destaque. A demonstração não altera os livros cadastrados.
