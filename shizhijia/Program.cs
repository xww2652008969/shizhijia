using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using Newtonsoft.Json;
using shizhijia.model;

namespace shizhijia;

public class Program
{
    public static void Main()
    {
        var client = new Client();
        client.LoadCookies();
        Console.WriteLine(client.KeepCookieAlive());
        client.LoginTe();
    }
}

public class Client
{
    private HttpClient httpClient;
    private CookieContainer cookieContainer=new();
    private static string path="cookie.json";
    public  Client()
    {
        var handler = new HttpClientHandler
        {
            CookieContainer = cookieContainer
        }; 
        httpClient=new HttpClient(handler);
        SetHeaders();
    }

    public void Login1()
    {
        var requestMessage = new HttpRequestMessage(HttpMethod.Get, "https://apiff14risingstones.web.sdo.com/api/home/GHome/login?redirectUrl=https://ff14risingstones.web.sdo.com/pc/index.html");
            _= httpClient.SendAsync(requestMessage).Result;
    }

    //保活?? 可以在有cookie登陆的时候自动 如果返回false 就手手机号登陆 (登陆状态时间短)
    public bool KeepCookieAlive()
    {
        var url = "https://w.cas.sdo.com/authen/ssoLogin.jsonp";
        var data = BuildKeep();
        var requestMessage=new HttpRequestMessage(HttpMethod.Get,$"{url}?{data}");
        var res = httpClient.SendAsync(requestMessage).Result;
        Console.WriteLine(GetJson(res.Content.ReadAsStringAsync().Result));
        var responseData = JsonConvert.DeserializeObject<ResponseData>(GetJson(res.Content.ReadAsStringAsync().Result));
        //
        if (responseData.Data.Ticket is { Length: > 5 })
        {
            Login2(responseData.Data.Ticket);
            return true;
        }
        return false;
    }
    //这里要用手机号登陆
    public bool PhoneLogin(string phoneNumber)
    {
        //先获取登陆框架??
        var baseUrl = "https://w.cas.sdo.com/authen/checkAccountType.jsonp";
        var restData = BuildRestData(phoneNumber);
        var resturl = $"{baseUrl}?{restData}";
        var requestMessage = new HttpRequestMessage(HttpMethod.Get,resturl);
        httpClient.SendAsync(requestMessage);
        //发送登陆
        var baseUrl2 = "https://w.cas.sdo.com/authen/sendPushMessage.jsonp";
        requestMessage = new HttpRequestMessage(HttpMethod.Get,$"{baseUrl2}?{restData}");
        var res = httpClient.SendAsync(requestMessage).Result;
        var responseData = JsonConvert.DeserializeObject<ResponseData>(GetJson(res.Content.ReadAsStringAsync().Result));
        if (responseData.Data.MappedErrorCode != 0)
        {
            Console.WriteLine(responseData.Data.FailReason);
            return false;
        }
        GetTicket(restData);
        return true;
    }

    private bool  GetTicket(string restData)
    {
        var baseurl = "https://w.cas.sdo.com/authen/pushMessageLogin.jsonp";
        var t = 0;
        while (true)
        {
            if (t > 10)
            {
                
                return false;
            }
            //持续检测
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"{baseurl}?{restData}");
            var res=httpClient.SendAsync(requestMessage).Result;
            var data = GetJson(res.Content.ReadAsStringAsync().Result);
            var responseData = JsonConvert.DeserializeObject<ResponseData>(data);
            if (responseData.Data.Ticket is { Length: > 5 })
            {
                Console.WriteLine(responseData.Data.Ticket);
                //登陆
                Login2(responseData.Data.Ticket);
                return true;
            }
            Thread.Sleep(3*1000);
            t++;
        }
    }

    private void Login2(string ticket)
    {
       var requestMessage = new HttpRequestMessage(HttpMethod.Get,$"https://apiff14risingstones.web.sdo.com/api/home/GHome/login?redirectUrl=https://ff14risingstones.web.sdo.com/pc/index.html&ticket={ticket}"); 
       _= httpClient.SendAsync(requestMessage).Result;
        SaveCookies();
    }

    public void LoginTe()
    {
        var requestMessage = new HttpRequestMessage(HttpMethod.Get, "https://apiff14risingstones.web.sdo.com/api/home/groupAndRole/getCharacterBindInfo?platform=2&tempsuid=231");
        var res= httpClient.SendAsync(requestMessage).Result;
        Console.WriteLine(res.Content.ReadAsStringAsync().Result);
    }
    
    private string BuildRestData(string phoneNumber)
    {
        var query = HttpUtility.ParseQueryString(string.Empty);
        query["callback"] = "checkAccountType_JSONPMethod";
        query["inputUserId"] = phoneNumber;
        query["appId"] = "6788";
        query["areaId"] = "1";
        query["serviceUrl"] = "https://apiff14risingstones.web.sdo.com/api/home/GHome/login?redirectUrl=https://ff14risingstones.web.sdo.com/pc/index.html";
        query["productVersion"] = "v5";
        query["frameType"] = "3";
        query["locale"] = "zh_CN";
        query["version"] = "21";
        query["tag"] = "20";
        query["authenSource"] = "2";
        query["productId"] = "2";
        query["scene"] = "login";
        query["usage"] = "aliCode";
        query["bizType"] = "";
        query["source"] = "pc";
        query["_"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
        return query.ToString();;
    }

    private string BuildKeep()
    {
        var query = HttpUtility.ParseQueryString(string.Empty);
        query["callback"] = "ssoLogin_JSONPMethod";
        query["serviceUrl"] =
            "https://apiff14risingstones.web.sdo.com/api/home/GHome/login?redirectUrl=https://ff14risingstones.web.sdo.com/pc/index.html";
        query["appId"] = "6788";
        query["areaId"] = "1";
        query["productVersion"]="v5";
        query["frameType"] = "3";       
        query["locale"] = "zh_CN";
        query["version"] = "21";
        query["tag"] = "20";
        query["authenSource"] = "2";
        query["productId"] = "2";
        query["scene"] = "login";
        query["usage"] = "aliCode";
        query["bizType"] = "";
        query["source"] = "pc";
        query["_"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
        return query.ToString();;
    }
    
    private void SetHeaders()
    {
        var headers = new Dictionary<string, string> {
            { "Accept", "application/json" },
            { "Accept-Language", "zh-CN,zh;q=0.9,en;q=0.8,en-GB;q=0.7,en-US;q=0.6" },
            { "Content-Type", "application/json" },
            { "Priority", "u=1, i" },
            { "Sec-Ch-Ua", "Microsoft Edge\";v=\"137\", \"Chromium\";v=\"137\", \"Not/A)Brand\";v=24" },
            { "Sec-Ch-Ua-Mobile", "?0" },
            { "Sec-Ch-Ua-Platform", "\"Windows\"" },
            { "Sec-Fetch-Dest", "empty" },
            { "Sec-Fetch-Mode", "cors" },
            { "Sec-Fetch-Site", "same-origin" },
            { "User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/137.0.0.0 Safari/537.36 Edg/137.0.0.0" }
        };
        foreach (var header in headers)
        {
            this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation(header.Key, header.Value);
        }
    }

    public void LoadCookies()
    {
        if (!File.Exists(path))
        {
            File.Create(path).Close();
            return;
        }
        var json = File.ReadAllText(path);
        var list = JsonConvert.DeserializeObject<List<SerializableCookie>>(json);
        if (list == null) return;
        foreach (var sc in list)
        {
            var cookie = new Cookie()
            {
                Name = sc.Name,
                Value = sc.Value,
                Domain = sc.Domain,
                Path = sc.Path,
                Expires = sc.Expires,
                Secure = sc.Secure,
                HttpOnly = sc.HttpOnly,
            };
            cookieContainer.Add(cookie);
        }
    }
    private void SaveCookies()
    {
        var l =new List<SerializableCookie>();
        foreach (Cookie cookie in cookieContainer.GetAllCookies())
        {
            l.Add(new SerializableCookie
            {
                Name = cookie.Name,
                Value = cookie.Value,
                Domain = cookie.Domain,
                Path = cookie.Path,
                Expires = cookie.Expires,
                Secure = cookie.Secure,
                HttpOnly = cookie.HttpOnly,
            });
        }
        var json = JsonConvert.SerializeObject(l, Formatting.Indented);
        File.WriteAllText(path, json);
    }

    private string GetJson( string input)
    {
        var match = Regex.Match(input, @"^[^(]*\((.*)\)$");
        if (!match.Success) return string.Empty;
        var json = match.Groups[1].Value;
        return json;
    }
}