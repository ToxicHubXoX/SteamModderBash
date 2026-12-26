using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModshopUI.Models
{
    public enum APILanguage
    {
        arabic = 0,
        bulgarian = 1,
        schinese = 2,
        tchinese = 3,
        czech = 4,
        danish = 5,
        dutch = 6,
        english = 7,
        finnish = 8,
        french = 9,
        german = 10,
        greek = 11,
        hungarian = 12,
        indonesian = 13,
        italian = 14,
        japanese = 15,
        koreana = 16,
        malay = 17,
        norwegian = 18,
        polish = 19,
        portuguese = 20,
        brazilian = 21,
        romanian = 22,
        russian = 23,
        spanish = 24,
        latam = 25,
        swedish = 26,
        thai = 27,
        turkish = 28,
        ukrainian = 29,
        vietnamese = 30
    }
    public struct APILanguageCode
    {
        private APILanguage _lang;

        public APILanguageCode(APILanguage lang)
        {
            this = default(APILanguageCode);
            this._lang = lang;
        }

        public static APILanguageCode defaultLanguage => new APILanguageCode(APILanguage.english);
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
        public static APILanguageCode FromString(string lang)
        {
            switch (lang)
            {
                case "arabic": { return new(APILanguage.arabic); }
                case "bulgarian": { return new(APILanguage.bulgarian); }
                case "schinese": { return new(APILanguage.schinese); }
                case "tchinese": { return new(APILanguage.tchinese); }
                case "czech": { return new(APILanguage.czech); }
                case "danish": { return new(APILanguage.danish); }
                case "dutch": { return new(APILanguage.dutch); }
                case "english": { return new(APILanguage.english); }
                case "finnish": { return new(APILanguage.finnish); }
                case "french": { return new(APILanguage.french); }
                case "german": { return new(APILanguage.german); }
                case "greek": { return new(APILanguage.greek); }
                case "hungarian": { return new(APILanguage.hungarian); }
                case "indonesian": { return new(APILanguage.indonesian); }
                case "italian": { return new(APILanguage.italian); }
                case "japanese": { return new(APILanguage.japanese); }
                case "koreana": { return new(APILanguage.koreana); }
                case "malay": { return new(APILanguage.malay); }
                case "norwegian": { return new(APILanguage.norwegian); }
                case "polish": { return new(APILanguage.polish); }
                case "portuguese": { return new(APILanguage.portuguese); }
                case "brazilian": { return new(APILanguage.brazilian); }
                case "romanian": { return new(APILanguage.romanian); }
                case "russian": { return new(APILanguage.russian); }
                case "spanish": { return new(APILanguage.spanish); }
                case "latam": { return new(APILanguage.latam); }
                case "swedish": { return new(APILanguage.swedish); }
                case "thai": { return new(APILanguage.thai); }
                case "turkish": { return new(APILanguage.turkish); }
                case "ukrainian": { return new(APILanguage.ukrainian); }
                case "vietnamese": { return new(APILanguage.vietnamese); }
            }
            throw new Exception("Unexpect Exception");
        }
    }
    public class Settings
    {
        private APILanguageCode _appLanguage;
        public APILanguageCode AppLanguage { get => _appLanguage; private set { _appLanguage = value; } }

        public Settings(string Language)
        {
            AppLanguage = APILanguageCode.FromString(Language);
        }
        public static Settings ReadSettings()
        {
            //Read Logical

            return new Settings("");
        }
        
    }
}
