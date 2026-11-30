using System.Text.Json.Serialization;

namespace DoctorPraca.OtherClass
{
    public class WlApiResult
    {
        [JsonPropertyName("subject")]
        public WlCompany? Subject { get; set; }
    }
}
