using System.Collections.Generic;
using System.Linq;

static class Fila {
    public static List<Livro> Organizar(IEnumerable<Livro> cadastro) {
        var fila = new Queue<Livro>();
        foreach (var livro in cadastro)
            fila.Enqueue(livro);
        return fila.ToList();
    }
}
