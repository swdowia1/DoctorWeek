using System.Text.Json.Serialization;

namespace DoctorPraca.OtherClass
{
    public class WlApiResponse
    {
        [JsonPropertyName("result")]
        public WlApiResult? Result { get; set; }
    }
}
