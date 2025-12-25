using System.Text.Json.Serialization;

namespace MauiApp1.Models;

public class Currency
{
    [JsonPropertyName("Cur_ID")]
    public int CurId { get; set; }

    [JsonPropertyName("Cur_ParentID")]
    public int CurParentId { get; set; }

    [JsonPropertyName("Cur_Code")]
    public string CurCode { get; set; }

    [JsonPropertyName("Cur_Abbreviation")]
    public string CurAbbreviation { get; set; }

    [JsonPropertyName("Cur_Name")]
    public string CurName { get; set; }

    [JsonPropertyName("Cur_Name_Bel")]
    public string CurNameBel { get; set; }

    [JsonPropertyName("Cur_Name_Eng")]
    public string CurNameEng { get; set; }

    [JsonPropertyName("Cur_QuotName")]
    public string CurQuotName { get; set; }

    [JsonPropertyName("Cur_QuotName_Bel")]
    public string CurQuotNameBel { get; set; }

    [JsonPropertyName("Cur_QuotName_Eng")]
    public string CurQuotNameEng { get; set; }

    [JsonPropertyName("Cur_NameMulti")]
    public string CurNameMulti { get; set; }

    [JsonPropertyName("Cur_Name_BelMulti")]
    public string CurNameBelMulti { get; set; }

    [JsonPropertyName("Cur_Name_EngMulti")]
    public string CurNameEngMulti { get; set; }

    [JsonPropertyName("Cur_Scale")]
    public int CurScale { get; set; }

    [JsonPropertyName("Cur_Periodicity")]
    public int CurPeriodicity { get; set; }

    [JsonPropertyName("Cur_DateStart")]
    public DateTime CurDateStart { get; set; }

    [JsonPropertyName("Cur_DateEnd")]
    public DateTime CurDateEnd { get; set; }
}
