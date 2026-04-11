namespace UrlShortener
{
    public class UrlValidator
    {
        public  bool valid(string longurl)
        {
            return !string.IsNullOrWhiteSpace(longurl)&& Uri.TryCreate(longurl, UriKind.Absolute, out var urlstorage)
                         && (urlstorage.Scheme == Uri.UriSchemeHttp || urlstorage.Scheme == Uri.UriSchemeHttps);
        }
    }
}
