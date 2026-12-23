static class Validacao {
    public static int? Codigo(string texto) {
        int codigo;
        if (int.TryParse(texto, out codigo)) return codigo;
        return null;
    }

    public static bool Ano(string texto, out int ano) {
        return int.TryParse(texto, out ano) && ano >= 1 && ano <= 9999;
    }
}
