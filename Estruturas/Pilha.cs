using System.Collections.Generic;
using System.Linq;

static class Pilha {
    public static List<Livro> Organizar(IEnumerable<Livro> cadastro) {
        var pilha = new Stack<Livro>();
        foreach (var livro in cadastro)
            pilha.Push(livro);
        return pilha.ToList();
    }
}
