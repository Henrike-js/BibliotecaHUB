using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

class Banco : IDisposable {
    const string Lib="winsqlite3.dll";
    [DllImport(Lib, CallingConvention=CallingConvention.Cdecl, CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int sqlite3_open16(string path,out IntPtr db);
    [DllImport(Lib, CallingConvention=CallingConvention.Cdecl, CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int sqlite3_prepare16_v2(IntPtr db,string sql,int size,out IntPtr stmt,IntPtr tail);
    [DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_step(IntPtr stmt);
    [DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_finalize(IntPtr stmt);
    [DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern IntPtr sqlite3_column_text16(IntPtr stmt,int col);
    [DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern IntPtr sqlite3_errmsg16(IntPtr db);
    [DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern int sqlite3_close(IntPtr db);
    IntPtr db;
    public Banco(string path) {
        if(sqlite3_open16(path,out db)!=0) throw new Exception("Não foi possível abrir o banco de dados.");
        Executar("CREATE TABLE IF NOT EXISTS livros(id INTEGER PRIMARY KEY, grupo INTEGER, codigo INTEGER, nome TEXT, autor TEXT, tipo TEXT, ano INTEGER, UNIQUE(grupo,codigo))");
    }
    void Executar(string sql,Action<IntPtr> ler=null) {
        IntPtr st;
        if(sqlite3_prepare16_v2(db,sql,-1,out st,IntPtr.Zero)!=0) throw Erro();
        try {
            int rc;
            while((rc=sqlite3_step(st))==100) if(ler!=null) ler(st);
            if(rc!=101) throw Erro();
        } finally { sqlite3_finalize(st); }
    }
    Exception Erro(){ return new Exception(Marshal.PtrToStringUni(sqlite3_errmsg16(db))); }
    static string Texto(IntPtr st,int i){return Marshal.PtrToStringUni(sqlite3_column_text16(st,i));}
    static string Valor(string s){return "'"+s.Replace("'","''")+"'";}
    public void Salvar(int grupo,Livro l,bool editar){
        string campos=Valor(l.Nome)+","+Valor(l.Autor)+","+Valor(l.Tipo)+","+l.Ano;
        if(editar) Executar("UPDATE livros SET nome="+Valor(l.Nome)+",autor="+Valor(l.Autor)+",tipo="+Valor(l.Tipo)+",ano="+l.Ano+" WHERE grupo="+grupo+" AND codigo="+l.Codigo);
        else Executar("INSERT INTO livros(grupo,codigo,nome,autor,tipo,ano) VALUES("+grupo+","+l.Codigo+","+campos+")");
    }
    public void Excluir(int grupo,int codigo){Executar("DELETE FROM livros WHERE grupo="+grupo+" AND codigo="+codigo);}
    public List<Livro> LerPorCadastro(int grupo){
        var insercao=new List<Livro>();
        Executar("SELECT codigo,nome,autor,tipo,ano FROM livros WHERE grupo="+grupo+" ORDER BY id", st=>{
            var l=new Livro{Codigo=int.Parse(Texto(st,0)),Nome=Texto(st,1),Autor=Texto(st,2),Tipo=Texto(st,3),Ano=int.Parse(Texto(st,4))};
            insercao.Add(l);
        });
        return insercao;
    }
    public void Dispose(){sqlite3_close(db);}
}
