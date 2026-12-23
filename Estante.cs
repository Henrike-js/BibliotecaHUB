using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Reflection;

partial class Estante {
    public Window janela;
    Banco banco;
    int grupo;
    bool editando; Window formulario;
    List<Livro> livros;
    string[] nomes={"Lista","Fila","Pilha","Árvore"};
    string[] regras={"Lista dupla. Cada livro aponta para o anterior e o próximo.","O primeiro a entrar é o primeiro a sair. Novos livros entram pela direita.","O último livro cadastrado fica no topo e sai primeiro.","Árvore binária de busca por código. Menores à esquerda, maiores à direita."};
    public T UI<T>(string nome) where T:class {return (T)(janela.FindName(nome) ?? (formulario==null?null:formulario.FindName(nome)));}
    TextBox Campo(string n){return UI<TextBox>(n);}
    Button Botao(string n){return UI<Button>(n);}
    Livro selecionado;
    public Estante(Banco b){
        banco=b;
        using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("Janela.xaml"))
            janela=(Window)XamlReader.Load(s);
        IniciarDesenho();
        Botao("VerDemonstracao").Click+=(s,e)=>new Aula(janela,grupo,nomes[grupo]).ShowDialog();
        var menu=UI<StackPanel>("Menu");
        for(int i=0;i<4;i++){
            int g=i;
            var btn=new Button{Content=nomes[i],Margin=new Thickness(0,3,0,3),HorizontalContentAlignment=HorizontalAlignment.Left};
            btn.Click+=(s,e)=>Trocar(g);
            menu.Children.Add(btn);
        }
        Campo("Busca").TextChanged+=(s,e)=>Filtrar();

        Botao("Editar").Click+=(s,e)=>Editar();
        Botao("Novo").Click+=(s,e)=>Abrir(null);

        Botao("Excluir").Click+=(s,e)=>Excluir();
        Trocar(0);
    }
    void Aviso(string msg,bool erro=false){
        var t=UI<TextBlock>(erro && formulario!=null?"Erro":"Estado");
        t.Foreground=erro?Brushes.Firebrick:Brushes.SeaGreen;
        t.Text=msg;
    }
    void Trocar(int g){
        grupo=g;
        var menu=UI<StackPanel>("Menu");
        for(int i=0;i<4;i++) menu.Children[i].SetValue(Control.BackgroundProperty,i==g?new SolidColorBrush(Color.FromRgb(43,103,89)):Brushes.Transparent);
        UI<TextBlock>("Titulo").Text=nomes[g];
        UI<TextBlock>("Regra").Text=regras[g];
        Botao("Excluir").Content=new[]{"Remover","Retirar primeiro","Retirar do topo","Remover"}[g];
        Aviso("");
        Atualizar();
    }
    void Atualizar(){
        var cadastro = banco.LerPorCadastro(grupo);
        switch (grupo) {
            case 0: livros = Lista.Organizar(cadastro); break;
            case 1: livros = Fila.Organizar(cadastro); break;
            case 2: livros = Pilha.Organizar(cadastro); break;
            case 3: livros = cadastro; break;
            default: throw new ArgumentOutOfRangeException("grupo");
        }
        zoom=1;
        Campo("Busca").Clear();
        Filtrar();
    }
    void Filtrar(){
        var termo=Campo("Busca").Text.Trim();
        var itens=livros.Where(l=>System.Globalization.CultureInfo.CurrentCulture.CompareInfo.IndexOf(
            string.Join(" ",l.Codigo,l.Nome,l.Autor,l.Tipo,l.Ano),termo,
            System.Globalization.CompareOptions.IgnoreCase|System.Globalization.CompareOptions.IgnoreNonSpace)>=0).ToList();
        selecionado=null; resultados=new HashSet<Livro>(itens); Desenhar();
        UI<StackPanel>("Vazio").Visibility=itens.Count==0?Visibility.Visible:Visibility.Collapsed;
        UI<TextBlock>("Mensagem").Text=livros.Count==0?"Cadastre seu primeiro livro":"Nenhum resultado";
        UI<TextBlock>("Total").Text=itens.Count+" de "+livros.Count+(livros.Count==1?" livro":" livros");
        Selecao();
    }
    bool Sequencial {get{return grupo==1||grupo==2;}}
    void Selecao(){
        Botao("Editar").IsEnabled=selecionado!=null;
        Botao("Excluir").IsEnabled=Sequencial?livros.Count>0 && resultados.Contains(livros[0]):selecionado!=null;
    }
    void Editar(){
        if(selecionado!=null) Abrir(selecionado);
    }
    void Abrir(Livro livro){
        Aviso("");
        editando=livro!=null;
        using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("Cadastro.xaml"))
            formulario=(Window)XamlReader.Load(s);
        try{
            formulario.Owner=janela;
            formulario.Resources.MergedDictionaries.Add(janela.Resources);
            formulario.Title=(editando?"Editar livro":"Cadastrar livro")+" — "+nomes[grupo];
            UI<TextBlock>("FormTitulo").Text=formulario.Title;
            if(editando){
                Campo("Codigo").Text=livro.Codigo.ToString();
                Campo("Codigo").IsEnabled=false;
                Campo("Nome").Text=livro.Nome;
                Campo("Autor").Text=livro.Autor;
                Campo("Tipo").Text=livro.Tipo;
                Campo("Ano").Text=livro.Ano.ToString();
            }else{
                Campo("Codigo").TextChanged+=(s,e)=>ValidarCodigo();
            }
            Botao("Salvar").Content=editando?"Salvar alterações":"Salvar livro";
            Botao("Salvar").Click+=(s,e)=>Salvar();
            formulario.Loaded+=(s,e)=>Campo(editando?"Nome":"Codigo").Focus();
            formulario.ShowDialog();
        }finally{formulario=null;editando=false;}
    }
    int? ValidarCodigo(bool aoSalvar=false){
        string texto=Campo("Codigo").Text.Trim();
        int? codigo=Validacao.Codigo(texto);
        var erro=UI<TextBlock>("ErroCodigo");
        erro.Visibility=Visibility.Collapsed;
        if(codigo.HasValue)return codigo;
        if(texto.Length==0 && !aoSalvar)return null;
        erro.Text=texto.Length==0?"Informe o código do livro.":
            "O código deve ser um número inteiro. Exemplo: 123.";
        erro.Visibility=Visibility.Visible;
        return null;
    }
    void Salvar(){
        int? codigo=ValidarCodigo(true);
        if(!codigo.HasValue){Campo("Codigo").Focus();return;}
        int cod=codigo.Value,ano;
        if(!editando && livros.Any(l=>l.Codigo==cod)){Aviso("Código já usado nesta coleção.",true);return;}
        if(!Validacao.Ano(Campo("Ano").Text,out ano)){Aviso("Informe um ano entre 1 e 9999.",true);return;}
        var livro=new Livro{Codigo=cod,Ano=ano,Nome=Campo("Nome").Text.Trim(),Autor=Campo("Autor").Text.Trim(),Tipo=Campo("Tipo").Text.Trim()};
        if(livro.Nome==""||livro.Autor==""||livro.Tipo==""){Aviso("Preencha título, autor e tipo.",true);return;}
        try{
            banco.Salvar(grupo,livro,editando); formulario.DialogResult=true;
            Atualizar();
            Aviso("Livro salvo na "+nomes[grupo].ToLower()+".");
        }catch(Exception ex){Aviso(ex.Message,true);}
    }
    void Excluir(){
        var l=Sequencial?livros.FirstOrDefault():selecionado;
        if(l==null)return;
        if(MessageBox.Show(janela,"Remover “"+l.Nome+"” (código "+l.Codigo+") da "+nomes[grupo].ToLower()+"?","Confirmar remoção",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
        try{banco.Excluir(grupo,l.Codigo);Atualizar();Aviso("Livro removido.");}
        catch(Exception ex){Aviso(ex.Message,true);}
    }
    [STAThread] static void Main(){
        try{
            bool primeira;
            using(var trava=new System.Threading.Mutex(true,"Local\\EstanteBibliotecaGrafica",out primeira)){
                if(!primeira){MessageBox.Show("A biblioteca já está aberta.");return;}
                var pasta=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BibliotecaGrafica");
                Directory.CreateDirectory(pasta);
                var app=new Application();
                using(var banco=new Banco(Path.Combine(pasta,"livros.sqlite"))) app.Run(new Estante(banco).janela);
            }
        }catch(Exception ex){MessageBox.Show(ex.Message,"Biblioteca gráfica");}
    }
}
