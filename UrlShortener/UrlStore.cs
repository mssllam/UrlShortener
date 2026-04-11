namespace UrlShortener
{
    public class UrlStore
    {
        private Dictionary<string, string> urlMap;

        public UrlStore()
        {
                urlMap = new Dictionary<string, string>();
        }


        public void save(string code,string longurl)
        {
            urlMap[code] = longurl;
        }
        public bool TryGet(string code,out string longurl)
        {
            return urlMap.TryGetValue(code, out longurl);
        }
       public  string GenerateCode(string chars, int length)
        {

            char[] Gcode = new char[length];
            for (int i = 0; i < length; i++)
            {
                Gcode[i] = chars[Random.Shared.Next(chars.Length)];
            }
            return new string(Gcode);
        }

      
    }
}
