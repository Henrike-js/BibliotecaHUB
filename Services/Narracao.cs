using System;
using System.Speech.Synthesis;

static class Narracao {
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
}
