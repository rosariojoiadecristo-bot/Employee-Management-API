using System.Text.Json.Serialization;

namespace WebAPI_Video.Enums
{
    //Para alterar os indices pelo proprios nomes dos enums
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DepartamentoEnum
    {
        RH,
        Financeiro,
        Compras,
        Atendimento,
        Zeladoria
    }
}
