@echo off
cd /d "%~dp0"
set "fx=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
"%fx%\csc.exe" /nologo /target:winexe /out:Biblioteca.exe /resource:Cadastro.xaml,Cadastro.xaml /resource:Janela.xaml,Janela.xaml /lib:"%fx%\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll Banco.cs Estante.cs Visual.cs
