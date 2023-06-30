using System.Collections.Generic;

namespace SampleWebApplication_ProviderTest.ProviderPactConfiguration
{
    public class ProviderState
    {
        public string State { get; set; }

        public IDictionary<string, string> Params { get; set; }
    }
}
