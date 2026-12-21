using System;
using System.Diagnostics;
using System.Speech.Synthesis;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

class Aula : Window {
    sealed class Marco {
        public readonly string Palavra,Legenda;
        public Marco(string palavra,string legenda){Palavra=palavra;Legenda=legenda;}
    }
    static readonly Marco[][][] cenas = {
        new[]{
            new[]{new Marco("","Lista: uma coleção com ordem definida.")},
            new[]{new Marco("","Acesso pelo índice"),new Marco("ler por índice","Leia um item sem mudar a sequência."),new Marco("inserir no meio","Insira B entre A e C."),new Marco("remover por posição","Remova B da posição 1."),new Marco("percorrer","Percorra a lista do início ao fim.")},
            new[]{new Marco("","Vetor: posições consecutivas."),new Marco("encadeada","Lista encadeada: os nós guardam ligações.")},
            new[]{new Marco("","Carrinho: itens em sequência."),new Marco("playlist","Playlist: músicas na ordem de reprodução."),new Marco("lista de tarefas","Tarefas: percorra e reorganize a sequência.")}
        },
        new[]{
            new[]{new Marco("","Fila: FIFO — primeiro a entrar, primeiro a sair.")},
            new[]{new Marco("","A frente da fila é atendida primeiro."),new Marco("impressão","Na impressora, o primeiro documento sai primeiro.")},
            new[]{new Marco("","A entra antes de B."),new Marco("enqueue","Enqueue: C entra no fim."),new Marco("dequeue","Dequeue: A sai pela frente.")},
            new[]{new Marco("","Servidor: requisições na ordem de chegada."),new Marco("spool","Impressora: trabalhos aguardam sua vez."),new Marco("mensagens","Mensagens: as primeiras recebidas são processadas primeiro.")}
        },
        new[]{
            new[]{new Marco("","Pilha: LIFO — último a entrar, primeiro a sair.")},
            new[]{new Marco("","O item mais novo fica no topo."),new Marco("pilha de pratos","Para pegar um prato de baixo, retire primeiro o de cima.")},
            new[]{new Marco("","O acesso acontece pelo topo."),new Marco("push","Push: adicione C no topo."),new Marco("pop","Pop: retire C do topo.")},
            new[]{new Marco("","Desfazer: a ação mais recente é a primeira a ser desfeita."),new Marco("histórico","Voltar: remova a página atual do topo do histórico."),new Marco("call stack","Chamadas: a última função que entrou é a primeira a retornar.")}
        },
        new[]{
            new[]{new Marco("","Árvore binária: uma estrutura hierárquica.")},
            new[]{new Marco("","Os nós são organizados em níveis."),new Marco("raiz","A raiz é o primeiro nó."),new Marco("dois filhos","Cada nó tem até dois filhos: esquerdo e direito.")},
            new[]{new Marco("","Escolha um ramo em vez de percorrer todos os nós."),new Marco("Árvore Binária de Busca","Busque 35: compare primeiro com a raiz 50."),new Marco("menores","35 < 50: siga para a esquerda."),new Marco("maiores","35 > 25: vire à direita e encontre o 35.")},
            new[]{new Marco("","Índice: encontre uma chave na árvore."),new Marco("expressões","Expressão: os operadores conectam os operandos."),new Marco("compactação","Compactação: os caminhos 0 e 1 formam códigos."),new Marco("decisões","Decisão: cada resposta leva ao ramo correspondente.")}
        }
    };
    static readonly string[][] explicacoes = {
        new[]{
            "1. Lista",
            "É uma sequência ordenada de elementos em que você tem **acesso flexível**: pode ler por índice, inserir no meio, remover por posição ou percorrer do início ao fim.",
            "**Como funciona:** pode ser contígua na memória (como um *array* / vetor) ou encadeada por ponteiros (*linked list*, onde cada nó aponta para o próximo).",
            "**Exemplo prático:** carrinho de compras, playlist de músicas ou lista de tarefas."},
        new[]{
            "2. Fila (FIFO — *First In, First Out*)",
            "O **primeiro** elemento que entra é o **primeiro** que sai — exatamente como uma fila de banco ou de impressão.",
            "**Operações principais:** `enqueue` (entrar no fim) e `dequeue` (sair pela frente).",
            "**Exemplo prático:** fila de requisições em um servidor, *spool* de impressão ou processamento de mensagens em ordem de chegada."},
        new[]{
            "3. Pilha (LIFO — *Last In, First Out*)",
            "O **último** elemento que entra é o **primeiro** que sai — como uma pilha de pratos.",
            "**Operações principais:** `push` (empilhar no topo) e `pop` (desempilhar do topo).",
            "**Exemplo prático:** botão **Desfazer (Ctrl+Z)**, histórico de navegação \"Voltar\" e a *call stack* (pilha de chamadas de funções)."},
        new[]{
            "4. Árvore binária",
            "Deixa de ser uma linha e passa a ser uma **hierarquia** composta por **nós**. Começa em um nó **raiz** e cada nó pode ter, no máximo, **dois filhos**: um à esquerda e outro à direita.",
            "**Como funciona:** permite navegar por ramificações em vez de varrer tudo em sequência. Em variações como a **Árvore Binária de Busca (BST)**, valores menores vão para a esquerda e maiores para a direita, acelerando buscas.",
            "**Exemplo prático:** índices de banco de dados, expressões matemáticas, compactação de dados e decisões encadeadas."}
    };
    readonly int grupo;
    readonly Canvas quadro=new Canvas{Width=760,Height=325,ClipToBounds=true};
    readonly TextBlock legenda=new TextBlock{FontSize=18,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,14,0,10),MinHeight=78};
    readonly TextBlock etapa=new TextBlock{FontWeight=FontWeights.SemiBold,FontSize=14};
    readonly Button pausa=new Button{Content="Pausar",MinWidth=120};
    readonly Button parar=new Button{Content="Parar",Margin=new Thickness(10,0,10,0)};
    readonly DispatcherTimer timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(32)};
    readonly Stopwatch tempo=new Stopwatch();
    readonly Button repetir=new Button{Content="Iniciar",MinWidth=110,Margin=new Thickness(0,0,10,0)};
    readonly TextBlock[] paragrafos=new TextBlock[4];
    SpeechSynthesizer voz;
    Prompt falaAtual;
    bool vozIndisponivel,terminouFala,encerrada;
    double duracao;

    int passo,fase;
    double inicioCena;
    string textoDaCena="";
    int[] posicoes=new int[0];
    bool pausada,finalizada;
    static Brush Tinta(string c){return (Brush)new BrushConverter().ConvertFromString(c);}
    const string verde="#16594C", laranja="#A54B24", tinta="#193F38", azul="#325F82";
    public Aula(Window dona,int g,string nome){
        grupo=g;Owner=dona;Title=nome+"  •  Explicação animada";
        Resources.MergedDictionaries.Add(dona.Resources);
        Width=1060;Height=660;MinWidth=690;MinHeight=500;
        WindowStartupLocation=WindowStartupLocation.CenterOwner;
        Background=Tinta("#FAFAF6");Foreground=Tinta(tinta);
        var layout=new DockPanel{Margin=new Thickness(22)};
        Content=layout;
        var topo=new StackPanel{Margin=new Thickness(0,0,0,15)};
        topo.Children.Add(new TextBlock{Text=nome+"  ·  Explicação animada",FontFamily=new FontFamily("Georgia"),FontSize=28,Margin=new Thickness(0,0,0,7)});
        topo.Children.Add(etapa);
        DockPanel.SetDock(topo,Dock.Top);layout.Children.Add(topo);
        var colunas=new Grid();
        colunas.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1.12,GridUnitType.Star)});
        colunas.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(14)});
        colunas.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        layout.Children.Add(colunas);
        var ilustracao=new DockPanel();
        colunas.Children.Add(ilustracao);
        var baseAula=new StackPanel();
        baseAula.Children.Add(legenda);
        var botoes=new WrapPanel();
        botoes.Children.Add(repetir);botoes.Children.Add(pausa);botoes.Children.Add(parar);
        baseAula.Children.Add(botoes);
        DockPanel.SetDock(baseAula,Dock.Bottom);ilustracao.Children.Add(baseAula);
        ilustracao.Children.Add(new Border{Background=Tinta("#E8F0EB"),CornerRadius=new CornerRadius(14),Child=new Viewbox{Child=quadro}});
        var leitura=new Border{Background=Tinta("#FFFFFF"),BorderBrush=Tinta("#DAE6DF"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(14),Child=CriarExplicacao()};
        Grid.SetColumn(leitura,2);colunas.Children.Add(leitura);
        pausa.Click+=(s,e)=>Pausar();
        parar.Click+=(s,e)=>Parar();
        repetir.Click+=(s,e)=>Iniciar(0);
        timer.Tick+=(s,e)=>Avancar();
        Closed+=(s,e)=>{encerrada=true;timer.Stop();tempo.Stop();DescartarVoz();};
        etapa.Text="Leia no seu ritmo ou clique em Iniciar para acompanhar com a voz Maria.";
        legenda.Text=cenas[grupo][0][0].Legenda;
        pausa.IsEnabled=parar.IsEnabled=false;
        finalizada=true;
        Desenhar(0,1);
    }
    ScrollViewer CriarExplicacao(){
        var cartao=new StackPanel{Margin=new Thickness(22,18,22,18)};
        string[] texto=explicacoes[grupo];
        for(int i=0;i<texto.Length;i++){
            bool titulo=i==0;
            var bloco=new TextBlock{
                TextWrapping=TextWrapping.Wrap,
                FontSize=titulo?26:18,
                FontWeight=titulo?FontWeights.SemiBold:FontWeights.Normal,
                FontFamily=titulo?new FontFamily("Georgia"):FontFamily,
                Foreground=Tinta(tinta),
                Padding=new Thickness(5,3,5,3),
                Margin=new Thickness(0,0,0,titulo?14:12)
            };
            if(i>=2){
                var linha=new DockPanel();
                var marcador=new TextBlock{Text="•",FontSize=18,Foreground=Tinta(verde),Margin=new Thickness(0,0,9,0)};
                DockPanel.SetDock(marcador,Dock.Left);
                linha.Children.Add(marcador);linha.Children.Add(bloco);cartao.Children.Add(linha);
            }else cartao.Children.Add(bloco);
            paragrafos[i]=bloco;
            AdicionarTrechos(bloco,texto[i]);
        }
        return new ScrollViewer{
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
            Content=cartao
        };
    }
    const string Marcacao=@"\*\*([^*]+)\*\*|\*([^*]+)\*|\x60([^\x60]+)\x60";
    static void AdicionarTrechos(TextBlock bloco,string texto){
        int pos=0;
        foreach(Match m in Regex.Matches(texto,Marcacao)){
            if(m.Index>pos)bloco.Inlines.Add(new Run(texto.Substring(pos,m.Index-pos)));
            if(m.Groups[1].Success)bloco.Inlines.Add(new Bold(new Run(m.Groups[1].Value)));
            else if(m.Groups[2].Success)bloco.Inlines.Add(new Italic(new Run(m.Groups[2].Value)));
            else bloco.Inlines.Add(new Run(m.Groups[3].Value){FontFamily=new FontFamily("Consolas")});
            pos=m.Index+m.Length;
        }
        if(pos<texto.Length)bloco.Inlines.Add(new Run(texto.Substring(pos)));
    }
    internal static bool SelecionarMaria(SpeechSynthesizer sintetizador){
        foreach(var instalada in sintetizador.GetInstalledVoices()){
            var info=instalada.VoiceInfo;
            if(instalada.Enabled && info.Culture.Name=="pt-BR" &&
               info.Name.IndexOf("Maria",StringComparison.OrdinalIgnoreCase)>=0){
                sintetizador.SelectVoice(info.Name);
                return true;
            }
        }
        return false;
    }
    void PrepararVoz(){
        if(voz!=null || vozIndisponivel)return;
        try{
            voz=new SpeechSynthesizer();
            if(!SelecionarMaria(voz)){FalhaNaVoz();return;}
            voz.Rate=0;
            voz.SetOutputToDefaultAudioDevice();
            voz.SpeakCompleted+=(s,e)=>Dispatcher.BeginInvoke(new Action(()=>{
                if(encerrada || e.Prompt!=falaAtual)return;
                falaAtual=null;
                if(e.Error!=null || e.Cancelled)FalhaNaVoz();
                else terminouFala=true;
            }));
            voz.SpeakProgress+=(s,e)=>Dispatcher.BeginInvoke(new Action(()=>{
                if(!encerrada && falaAtual!=null && e.Prompt==falaAtual)
                    AtualizarPelaFala(e.CharacterPosition);
            }));
        }catch{FalhaNaVoz();}
    }
    void DescartarVoz(){
        falaAtual=null;
        var anterior=voz;voz=null;
        if(anterior==null)return;
        try{anterior.SpeakAsyncCancelAll();}catch{}
        try{anterior.Dispose();}catch{}
    }
    void FalhaNaVoz(){
        vozIndisponivel=true;
        terminouFala=false;
        DescartarVoz();
        AtualizarEtapa();
    }
    void CancelarFala(){
        falaAtual=null;
        if(voz==null)return;
        try{
            voz.SpeakAsyncCancelAll();
            if(voz.State==SynthesizerState.Paused)voz.Resume();
        }catch{FalhaNaVoz();}
    }
    static string TextoFalado(string texto){
        return Regex.Replace(texto,Marcacao,m=>{
            for(int i=1;i<=3;i++)if(m.Groups[i].Success)return m.Groups[i].Value;
            return m.Value;
        });
    }
    void AtualizarEtapa(){
        etapa.Text="Passo "+(passo+1)+" de 4  •  "+
            (vozIndisponivel?"Voz Maria indisponível. A explicação continua em texto.":"Narração: Maria (Windows)");
    }
    void Destacar(int p){
        for(int i=0;i<paragrafos.Length;i++){
            paragrafos[i].Background=i==p?Tinta("#DDEFE5"):Brushes.Transparent;
        }
        if(p>=0)paragrafos[p].BringIntoView();
    }
    void Iniciar(int p){
        CancelarFala();
        passo=p;finalizada=pausada=terminouFala=false;
        pausa.Content="Pausar";repetir.Content="Repetir";
        pausa.IsEnabled=parar.IsEnabled=true;
        textoDaCena=TextoFalado(explicacoes[grupo][passo]);
        var marcos=cenas[grupo][passo];
        posicoes=new int[marcos.Length];
        for(int i=1;i<marcos.Length;i++){
            int pos=textoDaCena.IndexOf(marcos[i].Palavra,StringComparison.OrdinalIgnoreCase);
            posicoes[i]=pos>=0?pos:Math.Max(posicoes[i-1],textoDaCena.Length*i/marcos.Length);
        }
        duracao=Math.Max(4500,textoDaCena.Length*64);
        Destacar(passo);
        PrepararVoz();
        AtualizarEtapa();
        tempo.Restart();
        MarcarCena(0);
        if(voz!=null){
            try{falaAtual=voz.SpeakAsync(textoDaCena);}catch{FalhaNaVoz();}
        }
        timer.Start();
    }
    void MarcarCena(int novaFase){
        if(novaFase<0 || novaFase>=cenas[grupo][passo].Length)return;
        fase=novaFase;
        inicioCena=tempo.Elapsed.TotalMilliseconds;
        legenda.Text=cenas[grupo][passo][fase].Legenda;
        Desenhar(passo,0);
    }
    void AtualizarPelaFala(int posicao){
        while(fase+1<posicoes.Length && posicao>=posicoes[fase+1])MarcarCena(fase+1);
    }
    void Avancar(){
        double ms=tempo.Elapsed.TotalMilliseconds;
        if(voz==null && textoDaCena.Length>0)
            AtualizarPelaFala((int)(Math.Min(1,ms/duracao)*textoDaCena.Length));
        if(ms-inicioCena<1050)Desenhar(passo,Math.Min(1,(ms-inicioCena)/900));
        if(voz!=null ? (!terminouFala || ms-inicioCena<980 || ms<1050) : (ms<duracao || ms-inicioCena<980))return;
        if(fase+1<cenas[grupo][passo].Length){MarcarCena(fase+1);return;}
        Desenhar(passo,1);
        if(passo<3)Iniciar(passo+1);
        else{
            timer.Stop();tempo.Stop();finalizada=true;pausa.IsEnabled=parar.IsEnabled=false;
            etapa.Text="Explicação concluída  •  Nenhum cadastro foi alterado";
        }
    }
    void Pausar(){
        if(finalizada)return;
        pausada=!pausada;
        if(pausada){tempo.Stop();timer.Stop();}else{tempo.Start();timer.Start();}
        pausa.Content=pausada?"Continuar":"Pausar";
        if(voz!=null && falaAtual!=null){
            try{if(pausada)voz.Pause();else voz.Resume();}catch{FalhaNaVoz();}
        }
    }
    void Parar(){
        timer.Stop();tempo.Reset();CancelarFala();
        finalizada=true;pausa.IsEnabled=parar.IsEnabled=false;
        etapa.Text="Demonstração interrompida";legenda.Text="Clique em Repetir para começar de novo.";
        fase=0;Destacar(-1);Desenhar(0,1);
    }
    void Por(FrameworkElement e,double x,double y){
        Canvas.SetLeft(e,x);Canvas.SetTop(e,y);quadro.Children.Add(e);
    }
    void Nota(string s,double x,double y,double largura,double tamanho=21){
        Por(new TextBlock{Text=s,Width=largura,FontSize=tamanho,FontWeight=FontWeights.SemiBold,
            TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,Foreground=Tinta(tinta)},x,y);
    }
    void Cartao(string s,double x,double y,double w,double h,string cor,bool foco=false){
        var texto=new TextBlock{Text=s,FontSize=w<=175?20:26,TextAlignment=TextAlignment.Center,
            TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center,
            Foreground=Brushes.White,FontWeight=FontWeights.SemiBold,Margin=new Thickness(7,1,7,1)};
        Por(new Border{Width=w,Height=h,CornerRadius=new CornerRadius(11),Background=Tinta(cor),
            BorderBrush=foco?Tinta("#F3B446"):Brushes.Transparent,BorderThickness=new Thickness(4),Child=texto},x,y);
    }
    void Seta(double x,double y,double x2,double y2,bool foco=false,bool dupla=false){
        var cor=Tinta(foco?laranja:"#567B70");
        var largura=foco?5.0:3.0;
        Por(new Line{X1=x,Y1=y,X2=x2,Y2=y2,Stroke=cor,StrokeThickness=largura},0,0);
        var angulo=Math.Atan2(y2-y,x2-x);
        Ponta(x2,y2,angulo,cor,largura);
        if(dupla)Ponta(x,y,angulo+Math.PI,cor,largura);
    }
    void Ponta(double x,double y,double rumo,Brush cor,double largura){
        for(int sentido=-1;sentido<=1;sentido+=2){
            double a=rumo+sentido*.55;
            Por(new Line{X1=x,Y1=y,X2=x-12*Math.Cos(a),Y2=y-12*Math.Sin(a),Stroke=cor,StrokeThickness=largura},0,0);
        }
    }
    void Desenhar(int p,double t){
        quadro.Children.Clear();
        double u=t*t*(3-2*t);
        int q=fase;
        if(grupo==0)CenaLista(p,q,u);
        else if(grupo==1)CenaFila(p,q,u);
        else if(grupo==2)CenaPilha(p,q,u);
        else CenaArvore(p,q,u);
    }
    void CenaLista(int p,int q,double u){
        if(p==2 && q==1){
            Nota("Lista encadeada",0,30,760,29);
            for(int i=0;i<3;i++){
                Cartao("Nó "+(i+1),94+208*i,123,151,75,verde,i==1);
                if(i<2)Seta(250+208*i,161,294+208*i,161,i==0,true);
            }
            Nota("Nesta lista dupla, cada nó liga o anterior e o próximo",40,249,680);
            return;
        }
        if(p==3){
            string titulo=q==0?"Carrinho de compras":q==1?"Playlist":"Lista de tarefas";
            string[] itens=q==0?new[]{"Pão","Leite","Café"}:q==1?new[]{"Música A","Música B","Música C"}:new[]{"Estudar","Ler","Revisar"};
            Nota(titulo,0,30,760,29);
            for(int i=0;i<3;i++){
                double y=83+i*69;
                Nota((i+1)+".",119,y+14,60);
                Cartao(itens[i],190+(i==2?18*(1-u):0),y,395,57,i==2?laranja:verde,i==2);
            }
            return;
        }
        string tituloLista=p==2?"Vetor":p==0?"Lista ordenada":q<=1?"Acesso pelo índice":q==2?"Inserir no meio":q==3?"Remover por posição":"Percorrer do início ao fim";
        Nota(tituloLista,0,30,760,29);
        if(p==2){
            for(int i=0;i<3;i++){
                Nota("["+i+"]",159+i*147,93,146);
                Cartao(((char)('A'+i)).ToString(),159+i*147,128,146,84,i==1?azul:verde,i==1);
            }
            Nota("Posições contíguas na memória",0,250,760);
            return;
        }
        double a=91,b=309,c=527;
        bool mover=p==1 && (q==2 || q==3);
        double bx=b,by=128;
        if(mover){
            by=q==2?75+53*u:128+95*u;
            c=q==2?461+66*u:527-141*u;
            if(q==3)b=309;
        }
        int ativo=p==1 && q==4?Math.Min(2,(int)(u*3)):p==1 && q==1?1:-1;
        double cx=c;
        Cartao("A",a,128,142,73,ativo==0?laranja:verde,ativo==0);
        if(!(p==1 && q==3 && u>.83))
            Cartao("B",bx,by,142,73,ativo==1||mover?laranja:verde,ativo==1||mover);
        Cartao("C",cx,128,142,73,ativo==2?laranja:verde,ativo==2);
        Nota("[0]",a,218,142);Nota(p==1 && q==3?"[1] após remover":"[2]",cx,218,142);
        if(!mover)Nota("[1]",b,218,142);
        if(p==1 && q==4){Seta(115,269,647,269,true);Nota("Sentido do percurso",0,282,760,18);}
        else if(p==1 && q==1)Nota("lista[1] → B",0,271,760);
        else if(p==0)Nota("Início   →   fim",0,271,760);
    }
    void CenaFila(int p,int q,double u){
        string titulo=p==0?"Fila · FIFO":p==2?(q==1?"Enqueue · entrar no fim":q==2?"Dequeue · sair pela frente":"Ordem de chegada"):
            p==1?(q==1?"Fila de impressão":"Fila de atendimento"):q==0?"Requisições do servidor":q==1?"Spool de impressão":"Processamento de mensagens";
        Nota(titulo,0,25,760,29);
        string unidade=p==1?(q==1?"Doc. ":"Pessoa "):p==3?(q==0?"Req. ":q==1?"Doc. ":"Msg. "):"";
        bool entrada=p==2 && q==1;
        bool saida=(p==2 && q==2) || p==1 || p==3;
        double y=127;
        if(!saida || u<.90)Cartao(unidade+"A",109-(saida?86*u:0),y,145,77,saida?laranja:verde,saida);
        Cartao(unidade+"B",310-(saida?201*u:0),y,145,77,verde);
        if(p!=2 || q>=1)Cartao(unidade+"C",511+(entrada?91*(1-u):saida?-201*u:0),y,145,77,entrada?laranja:azul,entrada);
        Nota("Frente · saída",32,231,231);
        Nota("Fim · entrada",495,231,231);
        Seta(639,276,122,276,entrada||saida);
        Nota("Primeiro a entrar, primeiro a sair",0,289,760,18);
    }
    void CenaPilha(int p,int q,double u){
        string titulo=p==0?"Pilha · LIFO":p==2?(q==1?"Push · empilhar":q==2?"Pop · desempilhar":"Acesso pelo topo"):
            p==1?"Pilha de pratos":q==0?"Desfazer (Ctrl+Z)":q==1?"Histórico · Voltar":"Pilha de chamadas";
        Nota(titulo,0,25,760,29);
        string[] itens=p==1?new[]{"Prato A","Prato B","Prato C"}:p==3?(q==0?new[]{"Digitar","Formatar","Colar"}:
            q==1?new[]{"Início","Catálogo","Detalhes"}:new[]{"Main()","Buscar()","Ler()"}):new[]{"A","B","C"};
        bool push=p==2 && q==1;
        bool pop=(p==2 && q==2)||(p==1 && q==1)||p==3;
        double x=232;
        Cartao(itens[0],x,241,296,58,azul);
        Cartao(itens[1],x,175,296,58,verde,pop&&u>=.90);
        if((p!=2 || q>0) && (!pop || u<.90)){
            Cartao(itens[2],x+(pop?147*u:0),109-(push?43*(1-u):pop?37*u:0),296,58,laranja,true);
        }
        if(push)Seta(184,83,184,145,true);
        if(pop)Seta(184,144,184,83,true);
        Nota("Topo",70,pop&&u>=.90?193:129,123);
        Nota("Base",69,257,123);
    }
    void CenaArvore(int p,int q,double u){
        if(p==3 && q>0){
            string titulo=q==1?"Expressão matemática":q==2?"Compactação por prefixos":"Decisões encadeadas";
            Nota(titulo,0,18,760,29);
            string[] no=q==1?new[]{"+","2","×","3","4"}:q==2?new[]{"Início","A","1","B","C"}:new[]{"Está chovendo?","Ficar em casa","Vai esfriar?","Levar casaco","Sair sem casaco"};
            Diagrama(no,q==1?"":q==2?"0":"Sim",q==1?"":q==2?"1":"Não",q==1?"":q==2?"10":"Sim",q==1?"":q==2?"11":"Não",
                q==1?2:q==2?(u<.5?2:3):u<.5?0:2);
            return;
        }
        string tituloArvore=p==0?"Árvore binária":p==1?(q==0?"Nós e níveis":q==1?"Raiz":"Até dois filhos por nó"):
            p==3?"Índice · localizar a chave 35":q==0?"Busca por ramos":q==1?"Comparar com a raiz":q==2?"35 < 50 · siga à esquerda":"35 > 25 · siga à direita";
        Nota(tituloArvore,0,18,760,29);
        bool busca=p==2 || p==3;
        int foco=p==1?(q==1?0:-1):busca?(p==3?(u<.32?0:u<.65?1:3):q<=1?0:q==2?1:3):-1;
        Seta(346,112,201,166,foco==1||foco==3);
        Seta(416,112,558,166,p==1&&q==2);
        Seta(162,220,82,262,false);
        Seta(197,220,282,262,foco==3);
        Cartao("50",324,60,112,55,foco==0?laranja:verde,foco==0);
        Cartao("25",121,168,112,55,foco==1?laranja:verde,foco==1);
        Cartao("75",529,168,112,55,verde,p==1&&q==2);
        Cartao("10",27,263,112,50,azul);
        Cartao("35",229,263,112,50,foco==3?laranja:azul,foco==3);
        if(p==1&&q==1)Nota("Raiz",451,74,134);
        if(p==1&&q==2){Nota("Filho esquerdo",4,134,212,17);Nota("Filho direito",539,131,212,17);}
        if(busca)Nota(foco==3?"Chave 35 encontrada":"Chave procurada: 35",402,254,318,20);
    }
    void Diagrama(string[] no,string ramoE,string ramoD,string subE,string subD,int foco){
        Seta(344,115,195,168,foco==1);
        Seta(416,115,553,168,foco>=2);
        Seta(542,221,463,264,foco==3);
        Seta(586,221,669,264,foco==4);
        if(ramoE!="")Nota(ramoE,211,126,91,17);
        if(ramoD!="")Nota(ramoD,469,126,91,17);
        if(subE!="")Nota(subE,443,229,64,17);
        if(subD!="")Nota(subD,625,230,66,17);
        Cartao(no[0],275,61,210,56,foco==0?laranja:verde,foco==0);
        Cartao(no[1],65,169,221,54,foco==1?laranja:azul,foco==1);
        Cartao(no[2],455,169,221,54,foco==2?laranja:verde,foco==2);
        Cartao(no[3],382,265,160,57,foco==3?laranja:azul,foco==3);
        Cartao(no[4],592,265,160,57,foco==4?laranja:azul,foco==4);
    }
}
