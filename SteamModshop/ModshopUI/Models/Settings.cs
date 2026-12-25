using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModshopUI.Models
{
    public enum APILanguage
    {
        arabic, bulgarian, schinese, tchinese, czech,
        danish, dutch, english, finnish, french,
        german, greek, hungarian, indonesian, italian,
        japanese, koreana, malay, norwegian, polish, 
        portuguese, brazilian, romanian, russian, spanish,
        latam, swedish, thai, turkish, ukrainian, vietnamese
    }
    public struct APILanguageCode
    {
        private APILanguage _lang;

        public APILanguageCode(APILanguage lang)
        {
            this = default(APILanguageCode);
            this._lang = lang;
        }
        public APILanguageCode Change(APILanguage lang)
        {
            this._lang = lang;
            return this;
        }
        public override string ToString()
        {
            return ForAPI();
        }
        public string ForAPI()
        {
            switch (this._lang)
            {
                case APILanguage.arabic: { return "arabic"; }
                case APILanguage.bulgarian: { return "bulgarian"; }
                case APILanguage.schinese: { return "schinese"; }
                case APILanguage.tchinese: { return "tchinese"; }
                case APILanguage.czech: { return "czech"; }
                case APILanguage.danish: { return "danish"; }
                case APILanguage.dutch: { return "dutch"; }
                case APILanguage.english: { return "english"; }
                case APILanguage.finnish: { return "finnish"; }
                case APILanguage.french: { return "french"; }
                case APILanguage.german: { return "german"; }
                case APILanguage.greek: { return "greek"; }
                case APILanguage.hungarian: { return "hungarian"; }
                case APILanguage.indonesian: { return "indonesian"; }
                case APILanguage.italian: { return "italian"; }
                case APILanguage.japanese: { return "japanese"; }
                case APILanguage.koreana: { return "koreana"; }
                case APILanguage.malay: { return "malay"; }
                case APILanguage.norwegian: { return "norwegian"; }
                case APILanguage.polish: { return "polish"; }
                case APILanguage.portuguese: { return "portuguese"; }
                case APILanguage.brazilian: { return "brazilian"; }
                case APILanguage.romanian: { return "romanian"; }
                case APILanguage.russian: { return "russian"; }
                case APILanguage.spanish: { return "spanish"; }
                case APILanguage.latam: { return "latam"; }
                case APILanguage.swedish: { return "swedish"; }
                case APILanguage.thai: { return "thai"; }
                case APILanguage.turkish: { return "turkish"; }
                case APILanguage.ukrainian: { return "ukrainian"; }
                case APILanguage.vietnamese: { return "vietnamese"; }
            }
            throw new Exception("Unexpect Exception");
        }
        public string ForWebAPI()
        {
            switch (this._lang)
            {
                case APILanguage.arabic: { return "ar"; }
                case APILanguage.bulgarian: { return "bg"; }
                case APILanguage.schinese: { return "zh-CN"; }
                case APILanguage.tchinese: { return "zh-TW"; }
                case APILanguage.czech: { return "cs"; }
                case APILanguage.danish: { return "da"; }
                case APILanguage.dutch: { return "nl"; }
                case APILanguage.english: { return "en"; }
                case APILanguage.finnish: { return "fi"; }
                case APILanguage.french: { return "fr"; }
                case APILanguage.german: { return "de"; }
                case APILanguage.greek: { return "el"; }
                case APILanguage.hungarian: { return "hu"; }
                case APILanguage.indonesian: { return "id"; }
                case APILanguage.italian: { return "it"; }
                case APILanguage.japanese: { return "ja"; }
                case APILanguage.koreana: { return "ko"; }
                case APILanguage.malay: { return "ms"; }
                case APILanguage.norwegian: { return "no"; }
                case APILanguage.polish: { return "pl"; }
                case APILanguage.portuguese: { return "pt"; }
                case APILanguage.brazilian: { return "pt-BR"; }
                case APILanguage.romanian: { return "ro"; }
                case APILanguage.russian: { return "ru"; }
                case APILanguage.spanish: { return "es"; }
                case APILanguage.latam: { return "es-419"; }
                case APILanguage.swedish: { return "sv"; }
                case APILanguage.thai: { return "th"; }
                case APILanguage.turkish: { return "tr"; }
                case APILanguage.ukrainian: { return "uk"; }
                case APILanguage.vietnamese: { return "vi"; }
            }
            throw new Exception("Unexpect Exception");
        }
    }
    public class Settings
    {
        private APILanguageCode _language;

        public APILanguageCode AppLanguage { get => _language; private set { _language = value; } }
    }
}
