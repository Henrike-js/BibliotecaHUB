using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Input;

partial class Estante {
    Canvas tela;
    ScrollViewer rolagem;
    double zoom;
    HashSet<Livro> resultados;
    List<Livro> encontrados;
    int indiceAtual;
    Dictionary<Livro,Border> caixas = new Dictionary<Livro,Border>();
    string[] cores={"#176657","#305E83","#96532F","#685182","#8C4054","#436B46"};
    Brush Cor(string valor){return (Brush)new BrushConverter().ConvertFromString(valor);}
    void IniciarDesenho(){
        tela=UI<Canvas>("Desenho");
        rolagem=UI<ScrollViewer>("Rolagem");
        rolagem.SizeChanged+=(s,e)=>{if(zoom==0)Escala();};
        rolagem.PreviewMouseWheel+=(s,e)=>{
            if(rolagem.ScrollableWidth>0 && (grupo==1 || Keyboard.Modifiers==ModifierKeys.Shift)){
                rolagem.ScrollToHorizontalOffset(rolagem.HorizontalOffset-e.Delta);
                e.Handled=true;
            }
        };
        Botao("Anterior").Click+=(s,e)=>Navegar(-1);
        Botao("Proximo").Click+=(s,e)=>Navegar(1);
        Campo("Busca").KeyDown+=(s,e)=>{
            if(e.Key==Key.Enter){Navegar(Keyboard.Modifiers==ModifierKeys.Shift?-1:1);e.Handled=true;}
        };
        Botao("Normal").Click+=(s,e)=>DefinirZoom(1);
        Botao("Mais").Click+=(s,e)=>Ampliar(1.2);
        Botao("Menos").Click+=(s,e)=>Ampliar(1/1.2);
        Botao("Ajustar").Click+=(s,e)=>{zoom=0;Escala();};
    }
    void Ampliar(double fator){
        DefinirZoom(Math.Max(.03,Math.Min(3,((ScaleTransform)tela.LayoutTransform).ScaleX*fator)));
    }
    void DefinirZoom(double valor){
        double fator=valor/((ScaleTransform)tela.LayoutTransform).ScaleX;
        double x=rolagem.HorizontalOffset+Math.Min(rolagem.ViewportWidth,tela.Width*valor/fator)/2;
        double y=rolagem.VerticalOffset+Math.Min(rolagem.ViewportHeight,tela.Height*valor/fator)/2;
        zoom=valor;
        Escala();
        rolagem.UpdateLayout();
        rolagem.ScrollToHorizontalOffset(x*fator-rolagem.ViewportWidth/2);
        rolagem.ScrollToVerticalOffset(y*fator-rolagem.ViewportHeight/2);
        if(selecionado!=null || Campo("Busca").Text.Trim().Length>0 || fator>1 && valor/fator<.5)Centralizar();
    }
    // Posições exibidas na tela começam em 1. O último livro também é uma parada.
    int PosicaoDestino(int direcao){
        int total = encontrados.Count;
        if(total == 0) return 0;
        int atual = indiceAtual + 1;
        if(atual == 0) return direcao > 0 ? 1 : total;
        if(direcao > 0 && atual == total) return 1;
        if(direcao < 0 && atual == 1) return total;

        if(grupo == 3 || total < 10 || !string.IsNullOrWhiteSpace(Campo("Busca").Text))
            return atual + direcao;

        if(direcao > 0) return Math.Min(total, (atual / 10 + 1) * 10);
        return Math.Max(1, (atual - 1) / 10 * 10);
    }
    void Navegar(int direcao){
        int destino = PosicaoDestino(direcao);
        if(destino == 0) return;
        Selecionar(encontrados[destino - 1]);
        Centralizar();
    }
    void Centralizar(){
        if(indiceAtual<0)return;
        var caixa=caixas[encontrados[indiceAtual]];
        double escala=((ScaleTransform)tela.LayoutTransform).ScaleX;
        rolagem.ScrollToHorizontalOffset((Canvas.GetLeft(caixa)+caixa.Width/2)*escala-rolagem.ViewportWidth/2);
        rolagem.ScrollToVerticalOffset((Canvas.GetTop(caixa)+caixa.Height/2)*escala-rolagem.ViewportHeight/2);
    }
    void Selecionar(Livro livro){
        selecionado=livro;
        indiceAtual=encontrados.IndexOf(livro);
        Marcar(); Selecao();
        UI<TextBlock>("Total").Text=livro.Nome+"  ·  "+livro.Autor+"  ·  "+livro.Ano+"  ·  "+livro.Tipo;
    }
    void Escala(){
        if(double.IsNaN(tela.Width))return; if(rolagem.ActualWidth<1){tela.LayoutTransform=new ScaleTransform(1,1);return;}
        double escala=Math.Min((rolagem.ActualWidth-12)/tela.Width,(rolagem.ActualHeight-12)/tela.Height);
        escala=zoom>0?zoom:Math.Max(.001,Math.Min(1,escala));
        Botao("Normal").Content=escala.ToString("0%");
        tela.LayoutTransform=new ScaleTransform(escala,escala);
    }
    void Posicionar(FrameworkElement e,double x,double y){
        Canvas.SetLeft(e,x); Canvas.SetTop(e,y); tela.Children.Add(e);
    }
    TextBlock Texto(string valor,double tamanho,string cor,bool forte=false){
        return new TextBlock{Text=valor,FontSize=tamanho,Foreground=Cor(cor),FontWeight=forte?FontWeights.SemiBold:FontWeights.Normal,TextAlignment=TextAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};
    }
    void Legenda(string s,double x,double y,double w,double tam=12){
        var t=Texto(s,tam,"#275D53",true); t.Width=w;Posicionar(t,x,y);
    }
    void Linha(double x,double y,double x2,double y2){
        Posicionar(new Line{X1=x,Y1=y,X2=x2,Y2=y2,Stroke=Cor("#548579"),StrokeThickness=2.5},0,0);
    }
    void LivroVisual(int i,double x,double y,double w,double h){
        var livro=livros[i];
        var cor=cores[i%cores.Length];
        bool escuro=grupo==1||grupo==2;
        var bloco=new StackPanel{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(7,0,7,0)};
        var codigo=Texto("#"+livro.Codigo,13,escuro?"#FFF0C8":cor,true);
        var titulo=Texto(livro.Nome,grupo==3?14:15,escuro?"White":"#153C35",true);
        var autor=Texto(livro.Autor,12,escuro?"#F2F6F2":"#506860");
        if(grupo==0||grupo==2){
            var linha=new DockPanel();
            codigo.Width=88; codigo.VerticalAlignment=VerticalAlignment.Center;
            linha.Children.Add(codigo);
            var dados=new StackPanel();
            titulo.TextAlignment=autor.TextAlignment=TextAlignment.Left;
            autor.Text+="  ·  "+livro.Ano+"  ·  "+livro.Tipo;
            dados.Children.Add(titulo); dados.Children.Add(autor);linha.Children.Add(dados);
            bloco.Children.Add(linha);
        }else{
            bloco.Children.Add(codigo);
            titulo.TextWrapping=TextWrapping.Wrap;
            titulo.MaxHeight=grupo==1?82:37;
            titulo.Margin=new Thickness(0,grupo==1?10:1,0,grupo==1?10:0);
            bloco.Children.Add(titulo);
            if(grupo==1){
                autor.TextWrapping=TextWrapping.Wrap;autor.MaxHeight=35;bloco.Children.Add(autor);
            }
        }
        var caixa=new Border{Width=w,Height=h,CornerRadius=new CornerRadius(grupo==3?18:8),
            BorderThickness=new Thickness(3),Background=escuro?Cor(cor):Brushes.White,Child=bloco,
            Cursor=Cursors.Hand,ToolTip=livro.Nome+"  •  "+livro.Codigo+"\n"+livro.Autor+"  ·  "+livro.Tipo+"  ·  "+livro.Ano};
        caixa.MouseLeftButtonDown+=(s,e)=>{
            Selecionar(livro);
            if(e.ClickCount==2)Editar();
        };
        caixas.Add(livro,caixa);Posicionar(caixa,x,y);
    }
    void Marcar(){
        UI<TextBlock>("Posicao").Text=(indiceAtual+1)+" / "+encontrados.Count;
        Botao("Anterior").IsEnabled=Botao("Proximo").IsEnabled=encontrados.Count>0;
        Botao("Anterior").ToolTip="Ir para a posição "+PosicaoDestino(-1)+" (Shift + Enter)";
        Botao("Proximo").ToolTip="Ir para a posição "+PosicaoDestino(1)+" (Enter)";
        foreach(var par in caixas){
            par.Value.Opacity=resultados.Contains(par.Key)?1:.32;
            bool atual=indiceAtual>=0 && par.Key==encontrados[indiceAtual];
            par.Value.BorderBrush=par.Key==selecionado?Cor("#EEA627"):Cor(atual?"#50BBA5":grupo==3?"#79A79A":"#00000000");
        }
    }
    void Desenhar(){
        tela.Children.Clear(); caixas.Clear();
        int n=livros.Count;
        encontrados=livros.Where(resultados.Contains).ToList();
        indiceAtual=encontrados.Count==0?-1:0;
        if(zoom==0 && Campo("Busca").Text.Trim().Length>0)zoom=1;
        tela.Width=540;tela.Height=340;
        if(n>0 && resultados.Count>0){
            if(grupo==0){
                tela.Height=n*78+6;
                for(int i=0;i<n;i++){
                    double y=8+i*78;
                    LivroVisual(i,64,y,450,56);
                    Legenda((i+1).ToString("00"),0,y+15,62,16);
                    if(i<n-1)Legenda("↕",262,y+52,54,19);
                }
            }else if(grupo==1){
                tela.Width=n*132+2;tela.Height=264;
                for(int i=0;i<n;i++){
                    double x=12+i*132;
                    Legenda(i==0?"FRENTE":i==n-1?"FIM":(i+1)+"º",x,4,110);
                    LivroVisual(i,x,32,110,190);
                    if(i>0) Legenda("←",x-24,110,26,19);
                }
                Legenda(n==1?"SAÍDA / ENTRADA":"←  SAÍDA",12,234,110);
                if(n>1)Legenda("ENTRADA  ←",tela.Width-122,234,110);
            }else if(grupo==2){
                tela.Height=65*n+67;
                Legenda("↑  TOPO  ↓",0,2,540,14);
                for(int i=0;i<n;i++)LivroVisual(i,60,32+65*i,420,62);
                Linha(45,65*n+34,495,65*n+34);
                Legenda("BASE",0,65*n+41,540);
            }else DesenharArvore();
        }
        Marcar();Escala();
        janela.Dispatcher.BeginInvoke(new Action(Centralizar),System.Windows.Threading.DispatcherPriority.Loaded);
    }

    void DesenharArvore(){
        var nos = Arvore.Montar(livros);
        var pontos = new Point[nos.Count];
        int pos = 0;
        foreach (var no in nos.OrderBy(t => livros[t.Indice].Codigo))
            pontos[no.Indice] = new Point(88 + pos++ * 85, 28 + no.Nivel * 88);

        tela.Width = 176 + 85 * (nos.Count - 1);
        tela.Height = pontos.Max(p => p.Y) + 76;
        Legenda("RAIZ", pontos[0].X - 55, 8, 110);
        foreach (var no in nos.Skip(1)) {
            var pai = pontos[no.Pai.Indice];
            var filho = pontos[no.Indice];
            Linha(pai.X, pai.Y + 65, filho.X, filho.Y);
        }
        for (int i = 0; i < pontos.Length; i++)
            LivroVisual(i, pontos[i].X - 78, pontos[i].Y, 156, 65);
    }
}
