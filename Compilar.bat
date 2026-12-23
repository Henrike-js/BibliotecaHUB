@echo off
cd /d "%~dp0"
set "fx=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "fala=%SystemRoot%\Microsoft.NET\assembly\GAC_MSIL\System.Speech\v4.0_4.0.0.0__31bf3856ad364e35\System.Speech.dll"
"%fx%\csc.exe" /nologo /r:"%fala%" /target:winexe /out:BiblioStruct.exe /resource:Views\Cadastro.xaml,Cadastro.xaml /resource:Views\Janela.xaml,Janela.xaml /lib:"%fx%\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll Estante.cs Models\Livro.cs Data\Banco.cs Estruturas\Lista.cs Estruturas\Fila.cs Estruturas\Pilha.cs Estruturas\Arvore.cs Services\Validacao.cs Services\Narracao.cs Visualizacao\Visual.cs Visualizacao\Aula.cs
