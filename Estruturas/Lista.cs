using System.Collections.Generic;
using System.Linq;

static class Lista {
    public static List<Livro> Organizar(IEnumerable<Livro> cadastro) {
        var lista = new LinkedList<Livro>();
        foreach (var livro in cadastro)
            lista.AddFirst(livro);
        return lista.ToList();
    }
}
