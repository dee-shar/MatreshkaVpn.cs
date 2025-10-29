# MatreshkaVpn.cs
Mobile-API for [Matreshka VPN](https://matreshkavpn.com/) which is fast, reliable, and uses AI. It encrypts data, doesn't store traffic, and provides fast connections, with one-click encryption

```cs
using MatreshkaVpnApi;

namespace Application
{
    internal class Program
    {
        static async Task Main()
        {
            var api = new MatreshkaVpn();
            string servers = await api.GetServers();
            Console.WriteLine(servers);
        }
    }
}
```
