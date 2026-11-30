using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DoctorPraca.OtherClass
{

    public class WlCompany
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("nip")]
        public string? Nip { get; set; }

        [JsonPropertyName("regon")]
        public string? Regon { get; set; }

        [JsonPropertyName("residenceAddress")]
        public string? ResidenceAddress { get; set; }

        [JsonPropertyName("workingAddress")]
        public string? WorkingAddress { get; set; }
    }
}
