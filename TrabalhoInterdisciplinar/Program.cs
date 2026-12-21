using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoInterdisciplinar
{
    class Program
    {
        #region Classe Livro
        class Livro
        {
            public int codigo;
            public int anoLancamento;
            public string nome;
            public string Tipo;
            public string autor;
            public Livro prox;
            public Livro ant;
        }
        #endregion

        #region Classe Lista

        class lista
        {
        private Livro inicio;
        private int tamanho;
        public lista()
        {
            inicio = null;
            tamanho = 0;
        }
        
        public bool vazia()
        {
            return (inicio == null);
        }

         public void inserirElemento(int num)
        {
            Livro novo = new Livro();

            if (!vazia())
            {
                inicio.ant = novo;
            }

            novo.codigo = num;
            Console.WriteLine("Digite o Nome de Seu Livro");
            novo.nome = Console.ReadLine();
            Console.WriteLine("Digite o Tipo de Seu Livro");
            novo.Tipo = Console.ReadLine();
            Console.WriteLine("Digite o Ano de Lançamento de Seu Livro");
            novo.anoLancamento = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o Autor de Seu Livro");
            novo.autor = Console.ReadLine();
            novo.prox = inicio;
            novo.ant = null;
            inicio = novo;
            tamanho++;
        }

         public void removerLivro(int num)
         {
             Livro aux;

             aux = inicio;
             while ((aux != null) && (aux.codigo != num))
             {
                 aux = aux.prox;
             }

             if (aux == null)
             {
                 Console.WriteLine("Livro {0} não encontrado na lista.", num);
             }
             else
             {
                 if (aux.prox != null)
                 {
                     aux.prox.ant = aux.ant;
                 }
                 if (aux.ant != null)
                 {
                     aux.ant.prox = aux.prox;
                 }
                 else
                 {
                     inicio = inicio.prox;
                 }
                 tamanho--;
                 Console.Clear();
                 Console.WriteLine("Elemento removido.");
             }
             Console.ReadKey();
         }

         public void exibirListaLivros()
         {
             Livro aux;
             aux = inicio;
             while (aux != null)
             {
                 Console.WriteLine(aux.codigo);
                 Console.WriteLine(aux.nome);
                 Console.WriteLine(aux.autor);
                 Console.WriteLine(aux.anoLancamento);
                 Console.WriteLine(aux.Tipo);
                 Console.WriteLine("----------");
                 aux = aux.prox;
             }

         }

        #endregion


        #region Classe Fila

         class fila
         {
             private Livro inicio, fim;
             public fila()
             {
                 inicio = null;
                 fim = null;
             }

             public bool vazia()
             {
                 return (inicio == null);
             }


             public void inserirFila(int num)
             {
                 Livro novo = new Livro();

                 novo.codigo = num;
                 novo.prox = null;
                 Console.WriteLine("Digite o Nome de Seu Livro");
                 novo.nome = Console.ReadLine();
                 Console.WriteLine("Digite o Tipo de Seu Livro");
                 novo.Tipo = Console.ReadLine();
                 Console.WriteLine("Digite o Ano de Lançamento de Seu Livro");
                 novo.anoLancamento = int.Parse(Console.ReadLine());
                 Console.WriteLine("Digite o Autor de Seu Livro");
                 novo.autor = Console.ReadLine();

                 if (vazia())
                 {
                     inicio = novo;
                 }
                 else
                 {
                     fim.prox = novo;
                 }

                 fim = novo;
             }

             public Livro removerFila()
             {
                 Livro aux;

                 if (vazia())
                 {
                     aux = null;
                 }
                 else
                 {
                     aux = inicio;
                     inicio = inicio.prox;
                     if (inicio == null)
                     {
                         fim = null;
                     }
                 }
                 return (aux);
             }

             public void exibirFila()
             {
                 Livro aux;
                 aux = inicio;
                 while (aux != null)
                 {
                     Console.WriteLine(aux.codigo);
                     Console.WriteLine(aux.nome);
                     Console.WriteLine(aux.autor);
                     Console.WriteLine(aux.anoLancamento);
                     Console.WriteLine(aux.Tipo);
                     Console.WriteLine("----------");
                     aux = aux.prox;
                 }
             }
         }
        
         #endregion


         static void Main(string[] args)
         {
             int menu, aux;
             lista lista = new lista();
             fila fila = new fila();
             do
             {
                 Console.Clear();
                 Console.WriteLine("1 - Inserir Elemento na Lista ");
                 Console.WriteLine("2 - Remover Elemento na Lista");
                 Console.WriteLine("3 - Exibir Lista");
                 Console.WriteLine("4 - Salvar Lista");
                 Console.WriteLine("5 - Inserir na Fila");
                 Console.WriteLine("6 - Remover da Fila");
                 Console.WriteLine("7 - Exibir a Fila");
                 Console.WriteLine("8 - Salvar Fila");
                 Console.WriteLine("9 - Inserir na Pilha");
                 Console.WriteLine("10 - Remover da Pilha ");
                 Console.WriteLine("11 - Exibir Pilha");
                 Console.WriteLine("12 - Salvar Pilha");
                 Console.WriteLine("13 - Inserir Elemento na Árvore");
                 Console.WriteLine("14 - Remover Elemento da Árvore");
                 Console.WriteLine("15 - Exibir Árvore");
                 Console.WriteLine("16 - Salvar Árvore no Banco");
                 Console.WriteLine("17 -------- Sair --------- ");
                 menu = Convert.ToInt16(Console.ReadLine());




                 switch (menu)
                 {

                     case 1:
                         Console.Clear();
                         Console.WriteLine("Digite o Código de seu Livro");
                         aux = int.Parse(Console.ReadLine());
                         lista.inserirElemento(aux);
                         break;

                     case 2:
                         Console.Clear();
                         Console.WriteLine("Digite o Código do Livro Que Deseja Remover");
                         aux = int.Parse(Console.ReadLine());
                         lista.removerLivro(aux);
                         break;

                     case 3:
                         Console.Clear();
                         lista.exibirListaLivros();
                         Console.ReadKey();
                         break;

                     case 4:

                         break;

                     case 5:
                         Console.Clear();
                         Console.WriteLine("Digite o Código de seu Livro");
                         aux = int.Parse(Console.ReadLine());
                         fila.inserirFila(aux);
                         break;

                     case 6:
                         Console.Clear();
                         Console.WriteLine("Digite o Código do Livro Que Deseja Remover");
                         aux = int.Parse(Console.ReadLine());
                         fila.removerFila();
                         break;

                     case 7:
                         Console.Clear();
                         fila.exibirFila();
                         Console.ReadKey();
                         break;
                 }



             }
             while (menu != 17);
             
           }
        }
    }
}
