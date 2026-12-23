using System.Collections.Generic;

static class Arvore {
    public class No {
        public int Indice, Nivel;
        public No Pai, Esquerda, Direita;
    }

    // A ordem de cadastro define a raiz e os ramos da árvore de busca.
    public static List<No> Montar(IList<Livro> livros) {
        var nos = new List<No>();
        for (int i = 0; i < livros.Count; i++) {
            var novo = new No { Indice = i };
            if (i > 0) {
                var atual = nos[0];
                while (true) {
                    bool menor = livros[i].Codigo < livros[atual.Indice].Codigo;
                    var filho = menor ? atual.Esquerda : atual.Direita;
                    if (filho == null) {
                        novo.Pai = atual;
                        novo.Nivel = atual.Nivel + 1;
                        if (menor) atual.Esquerda = novo;
                        else atual.Direita = novo;
                        break;
                    }
                    atual = filho;
                }
            }
            nos.Add(novo);
        }
        return nos;
    }
}
