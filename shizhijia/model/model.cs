
using System.Text.Json.Serialization;
namespace shizhijia.model;
public struct ResponseData
{
    [JsonPropertyName("return_code")]
    public int ReturnCode;

    [JsonPropertyName("error_type")]
    public int ErrorType;

    [JsonPropertyName("return_message")]
    public string ReturnMessage;

    [JsonPropertyName("data")]
    public PushData Data;
}

public struct PushData
{
    //验证码
    [JsonPropertyName("pushMsgSerialNum")]
    public string PushMsgSerialNum;
    //错误码
    [JsonPropertyName("mappedErrorCode")]
    public int MappedErrorCode;
    //错误信息
    [JsonPropertyName("failReason")]
    public string FailReason;
    
    [JsonPropertyName("appId")]
    public string AppId;
    [JsonPropertyName("areaId")]
    public string AreaId;
    [JsonPropertyName("nextAction")]
    public string NextAction;
    [JsonPropertyName("isNeedFullInfo")]
    public string IsNeedFullInfo;
    [JsonPropertyName("ticket")]
    public string Ticket;
}

public struct SerializableCookie
{
    [JsonPropertyName("name")]
    public string Name;
    [JsonPropertyName("value")] 
    public string Value;
    [JsonPropertyName("domain")]
    public string Domain;
    [JsonPropertyName("path")]
    public string Path;
    [JsonPropertyName("expires")]
    public DateTime Expires;
    [JsonPropertyName("secure")]
    public bool Secure;
    [JsonPropertyName("ttpOnly")]
    public bool HttpOnly;
}