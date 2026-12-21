using System;
using System.Diagnostics;
using System.Linq;
using System.Media;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

class Aula : Window {
    static readonly string[][] falas = {
        new[]{
            "Olha só! Duna abre a lista. E essas setas aí? Dá pra ir e voltar.",
            "Bora colocar Iracema bem no começo da lista?",
            "Iracema aponta pra Duna. E Duna aponta de volta pra Iracema.",
            "Pronto! Iracema virou o primeiro livro. Antes dele não tem ninguém."},
        new[]{
            "Sabe aquela fila do cinema? Aqui é igual. Duna chegou primeiro.",
            "Chegou mais um livro! Iracema entra lá no fim da fila.",
            "Reparou? Ninguém passou na frente de ninguém.",
            "E quem sai primeiro? Duna! Na fila, quem chega primeiro sai primeiro."},
        new[]{
            "Imagina essa pilha na sua mesa. Duna tá bem no topo.",
            "Agora, coloca Iracema em cima de Duna. Viu como é simples?",
            "Quer pegar Duna? Então, primeiro você tira Iracema.",
            "É assim que a pilha funciona. O último livro que entra é o primeiro que sai."},
        new[]{
            "Onde será que entra Iracema? O código é trinta e cinco. Vamos começar pela raiz.",
            "Trinta e cinco é menor que cinquenta. Então, vamos pra esquerda.",
            "Agora olha só! Trinta e cinco é maior que vinte e cinco. Vamos pra direita.",
            "Achamos um espaço livre! Iracema fica à direita do nó vinte e cinco."}
    };
    readonly int grupo;
    readonly Canvas quadro=new Canvas{Width=760,Height=325,ClipToBounds=true};
    readonly TextBlock legenda=new TextBlock{FontSize=18,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,14,0,10),MinHeight=78};
    readonly TextBlock etapa=new TextBlock{FontWeight=FontWeights.SemiBold,FontSize=14};
    readonly Button pausa=new Button{Content="Pausar",MinWidth=120};
    readonly Button parar=new Button{Content="Parar",Margin=new Thickness(10,0,10,0)};
    readonly DispatcherTimer timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(32)};
    readonly Stopwatch tempo=new Stopwatch();
    SoundPlayer voz;
    byte[] onda;
    double duracao;

    int passo;
    bool pausada,finalizada;
    static Brush Tinta(string c){return (Brush)new BrushConverter().ConvertFromString(c);}
    const string verde="#16594C", laranja="#A54B24", tinta="#193F38", azul="#325F82";
    public Aula(Window dona,int g,string nome){
        grupo=g;Owner=dona;Title=nome+"  •  Como inserir um livro";
        Resources.MergedDictionaries.Add(dona.Resources);
        Width=820;Height=630;MinWidth=550;MinHeight=520;
        WindowStartupLocation=WindowStartupLocation.CenterOwner;
        Background=Tinta("#FAFAF6");Foreground=Tinta(tinta);
        var layout=new DockPanel{Margin=new Thickness(24)};
        Content=layout;
        var topo=new StackPanel{Margin=new Thickness(0,0,0,12)};
        topo.Children.Add(new TextBlock{Text=nome+"  ·  Inclusão de um livro",FontFamily=new FontFamily("Georgia"),FontSize=26,Margin=new Thickness(0,0,0,8)});
        topo.Children.Add(etapa);
        DockPanel.SetDock(topo,Dock.Top);layout.Children.Add(topo);
        var baseAula=new StackPanel();
        baseAula.Children.Add(legenda);
        var botoes=new StackPanel{Orientation=Orientation.Horizontal};
        var repetir=new Button{Content="Repetir"};
        botoes.Children.Add(pausa);botoes.Children.Add(parar);botoes.Children.Add(repetir);
        baseAula.Children.Add(botoes);
        DockPanel.SetDock(baseAula,Dock.Bottom);layout.Children.Add(baseAula);
        layout.Children.Add(new Border{Background=Tinta("#E8F0EB"),CornerRadius=new CornerRadius(14),Child=new Viewbox{Child=quadro}});
        pausa.Click+=(s,e)=>Pausar();
        parar.Click+=(s,e)=>Parar();
        repetir.Click+=(s,e)=>{Parar();Iniciar(0);};
        timer.Tick+=(s,e)=>Avancar();
        Loaded+=(s,e)=>{Iniciar(0);};
        Closed+=(s,e)=>{Parar();};
    }
    void EncerrarAudio(){
        if(voz!=null){voz.Stop();voz.Dispose();voz=null;}
    }
    // Cada gravação incorporada é PCM mono de 24 kHz e 16 bits.
    // Na retomada, recria o cabeçalho WAV a partir da amostra pausada.
    void Tocar(int inicio){
        EncerrarAudio();
        try{
            if(inicio==0){
                string nome="audio"+(grupo*4+passo)+".wav";
                using(var fluxo=Assembly.GetExecutingAssembly().GetManifestResourceStream(nome))
                using(var leitor=new BinaryReader(fluxo))onda=leitor.ReadBytes((int)fluxo.Length);
                duracao=(onda.Length-44)/48.0;
            }
            int bytes=onda.Length-44-inicio;
            if(bytes<2)return;
            var trecho=new byte[bytes+44];
            Buffer.BlockCopy(onda,0,trecho,0,44);
            Buffer.BlockCopy(onda,inicio+44,trecho,44,bytes);
            BitConverter.GetBytes(bytes+36).CopyTo(trecho,4);
            BitConverter.GetBytes(bytes).CopyTo(trecho,40);
            voz=new SoundPlayer(new MemoryStream(trecho));
            voz.Load();
            voz.Play();
        }catch{EncerrarAudio();duracao=Math.Max(4500,legenda.Text.Length*68);onda=null;}
    }
    void Estado(){
        etapa.Text="Passo "+(passo+1)+" de 4    •    Exemplo sem alterar o acervo"+(voz==null?"    •    Áudio indisponível":"");
    }
    void Iniciar(int p){
        passo=p;finalizada=pausada=false;pausa.Content="Pausar";
        pausa.IsEnabled=parar.IsEnabled=true;
        legenda.Text=falas[grupo][passo];
        Desenhar(passo,0);
        Tocar(0);Estado();tempo.Restart();
        timer.Start();
    }
    void Avancar(){
        double ms=tempo.Elapsed.TotalMilliseconds;
        if(ms<1900)Desenhar(passo,Math.Min(1,ms/1700));
        if(ms<duracao+120)return;
        Desenhar(passo,1);
        if(passo<3)Iniciar(passo+1);
        else{
            timer.Stop();tempo.Stop();finalizada=true;pausa.IsEnabled=parar.IsEnabled=false;
            etapa.Text="Inclusão concluída    •    Nenhum cadastro foi alterado";
        }
    }
    void Pausar(){
        if(finalizada)return;
        pausada=!pausada;
        if(pausada){tempo.Stop();timer.Stop();}else{tempo.Start();timer.Start();}
        pausa.Content=pausada?"Continuar":"Pausar";
        if(pausada)EncerrarAudio();
        else if(onda!=null)Tocar(48*(int)tempo.ElapsedMilliseconds);
    }
    void Parar(){
        timer.Stop();tempo.Reset();EncerrarAudio();
        finalizada=true;pausa.IsEnabled=parar.IsEnabled=false;
        etapa.Text="Demonstração interrompida";legenda.Text="Clique em Repetir para começar de novo.";
        Desenhar(0,0);
    }
    void Por(FrameworkElement e,double x,double y){
        Canvas.SetLeft(e,x);Canvas.SetTop(e,y);quadro.Children.Add(e);
    }
    void Texto(string s,double x,double y,double largura){
        Por(new TextBlock{Text=s,Width=largura,TextAlignment=TextAlignment.Center,FontSize=17,FontWeight=FontWeights.SemiBold,Foreground=Tinta(verde)},x,y);
    }
    void Livro(string nome,double x,double y,double w,double h,string cor,bool destaque=false){
        var titulo=new TextBlock{Text=nome,FontSize=19,TextAlignment=TextAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Foreground=Brushes.White,FontWeight=FontWeights.SemiBold};
        Por(new Border{Width=w,Height=h,CornerRadius=new CornerRadius(9),Background=Tinta(cor),BorderBrush=destaque?Tinta("#F5BC45"):Brushes.Transparent,BorderThickness=new Thickness(4),Child=titulo},x,y);
    }
    void Ramo(double x,double y,double x2,double y2,bool ativo){
        Por(new Line{X1=x,Y1=y,X2=x2,Y2=y2,Stroke=Tinta(ativo?laranja:"#73958B"),StrokeThickness=ativo?5:3},0,0);
    }
    void Desenhar(int p,double t){
        quadro.Children.Clear();
        double u=t*t*(3-2*t);
        double entrada=p==0?0:p==1?u:1;
        if(grupo==0){
            double y=64+74*Math.Min(1,entrada*2);
            Livro("50   Duna",225,y,310,52,verde,p==0);
            Livro("25   O Hobbit",225,y+80,310,52,azul);
            Texto("↕",350,y+53,60);
            if(p>0)Livro("35   Iracema",225,-54+112*entrada,310,52,laranja,true);
            if(p>=2)Texto(p==2 && u<.5?"↓":"↕",350,111,60);
            Texto("INÍCIO  →",70,p==0?78:73,145);
            Texto("FIM",555,y+93,80);
        }else if(grupo==1){
            double x=171-95*entrada;
            Livro("50\nDuna",x,90,175,140,verde,p==0||p==3);
            Texto("←",x+175,146,47);
            Livro("25\nO Hobbit",x+222,90,175,140,azul);
            Texto("SAÍDA",x,54,175);
            if(p>0){
                Livro("35\nIracema",582-62*entrada,8+82*entrada,175,140,laranja,p<3);
                if(p>=2)Texto("←",473,146,47);
            }
            Texto("FIM DA FILA",p==0?x+222:520,244,175);
        }else if(grupo==2){
            Ramo(159,264,601,264,false);
            Texto("BASE",300,274,160);
            Livro("25   O Hobbit",190,199,380,61,azul);
            Livro("50   Duna",190,134,380,61,verde,p==0);
            if(p>0)Livro("35   Iracema",190,5+64*entrada,380,61,laranja,true);
            Texto("←  TOPO",580,p<2?151:86,125);
        }else{
            if(p==3)u=1;
            Ramo(380,76,205,126,false);
            if(p==1)Ramo(380,76,380-175*u,76+50*u,true);
            Ramo(380,76,555,126,false);
            if(p>=2)Ramo(205,185,205+130*u,185+55*u,p==2);
            Livro("50   Duna",275,17,210,60,verde,p==0);
            Livro("25   O Hobbit",100,126,210,60,azul,p==1);
            Livro("75   O Ateneu",450,126,210,60,azul);
            if(p==0)Texto("Inserir 35",10,35,240);
            if(p==1)Texto("35 < 50   ↙",15,79,200);
            if(p==2)Texto("35 > 25   ↘",15,201,200);
            if(p>=2)Livro("35   Iracema",535-305*u,240,210,60,laranja,true);
        }
    }
}
