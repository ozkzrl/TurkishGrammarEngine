using TurkishApp.Web.Models;

namespace TurkishApp.Web.Services
{
    public class TurkishGrammarEngine
    {
        private readonly string _vowels = "aeıioöuü";
        private readonly Dictionary<char, char> _softeningMap = new() {
            { 'p', 'b' }, { 'ç', 'c' }, { 't', 'd' }, { 'k', 'ğ' }
        };

        public string BuildSentence(string pronoun, string adjective, SentenceMod mod)
        {
            if (string.IsNullOrWhiteSpace(adjective)) return "";
            
            string word = adjective.ToLower().Trim();
            string p = pronoun.ToLower().Trim();
            string result = "";

            switch (mod)
            {
                case SentenceMod.Positive:
                    // Kural: Sadece ünlüyle başlayan eklerde (Ben) yumuşama olur.
                    string baseWord = (p == "ben") ? ApplySoftening(word) : word;
                    result = $"{pronoun} {baseWord}{GetPersonSuffix(word, pronoun)}";
                    break;

                case SentenceMod.Negative:
                    // Olumsuzlukta ek her zaman "değil" kelimesine gelir, sıfata dokunulmaz.
                    result = $"{pronoun} {word} değil{GetPersonSuffix("değil", pronoun)}";
                    break;

                case SentenceMod.Question:
                    // Soru eki sıfatın ünlüsüne göre belirlenir (mı/mi/mu/mü)
                    string qParticle = GetInterrogativeParticle(word);
                    result = $"{pronoun} {word} {qParticle}{GetPersonSuffix(qParticle, pronoun)}?";
                    break;

                case SentenceMod.NegativeQuestion:
                    // Olumsuz soruda ek her zaman "mi" olur (değil mi...)
                    string nqParticle = "mi";
                    result = $"{pronoun} {word} değil {nqParticle}{GetPersonSuffix(nqParticle, pronoun)}?";
                    break;
            }

            return char.ToUpper(result[0]) + result.Substring(1);
        }

        private string ApplySoftening(string word)
        {
            if (string.IsNullOrEmpty(word)) return word;
            char lastChar = word.Last();
            
            if (_softeningMap.ContainsKey(lastChar))
            {
                return word.Substring(0, word.Length - 1) + _softeningMap[lastChar];
            }
            return word;
        }

        private string GetPersonSuffix(string word, string pronoun)
        {
            if (string.IsNullOrEmpty(word)) return "";
            
            char lastChar = word.Last();
            char lastVowel = word.LastOrDefault(c => _vowels.Contains(c));
            bool endsWithVowel = _vowels.Contains(lastChar);
            string p = pronoun.ToLower().Trim();

            // 1. Şahıs: Ben (-ım, -im, -um, -üm) + Kaynaştırma (y)
            if (p == "ben")
            {
                string suffix = GetHarmonySuffix(lastVowel, "ım", "im", "um", "üm");
                return endsWithVowel ? "y" + suffix : suffix;
            }
            
            // 2. Şahıs: Sen (-sın, -sin, -sun, -sün)
            if (p == "sen")
            {
                return GetHarmonySuffix(lastVowel, "sın", "sin", "sun", "sün");
            }

            // 3. Şahıs: O (Ek almaz)
            if (p == "o") return "";

            return ""; 
        }

        private string GetHarmonySuffix(char lastVowel, string a1, string e1, string o1, string u1)
        {
            if ("aı".Contains(lastVowel)) return a1;
            if ("ei".Contains(lastVowel)) return e1;
            if ("ou".Contains(lastVowel)) return o1;
            if ("öü".Contains(lastVowel)) return u1;
            return e1;
        }

        private string GetInterrogativeParticle(string word)
        {
            char lastVowel = word.LastOrDefault(c => _vowels.Contains(c));
            return GetHarmonySuffix(lastVowel, "mı", "mi", "mu", "mü");
        }
    }
}