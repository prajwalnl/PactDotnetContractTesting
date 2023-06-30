using System;
using System.Collections.Generic;
using System.IO;
using PactNet;
using PactNet.Infrastructure.Outputters;
using PactNet.Verifier;
using SampleWebApplication_ProviderTest.ProviderPactConfiguration;
using Xunit;
using Xunit.Abstractions;

namespace SampleWebApplication_ProviderTest
{
    public class ProviderTests : IClassFixture<ProviderTestFixture>
    {
        private readonly ProviderTestFixture fixture;
        private readonly ITestOutputHelper output;
        private readonly PactVerifierConfig config;

        private readonly string providerName = "ReqRes";
        private readonly Uri providerUrl = new("https://reqres.in/");
        private readonly string customHeaderKey = "Authorzation";
        private readonly string customHeaderValue = "valid_token";


        public ProviderTests(ProviderTestFixture fixture, ITestOutputHelper output)
        {
            this.fixture = fixture;
            this.output = output;
            this.config = new PactVerifierConfig
            {
                LogLevel = PactLogLevel.Information,
                Outputters = new List<IOutput>
                {
                    new XunitOutput(this.output)
                }
            };
        }

        [Fact]
        public void Ensure_ReqRes_Honours_Pact_With_SampleWebApplication()
        {
            FileInfo pactFilePath = new FileInfo("pacts/SampleWebApplication-ReqRes.json");

            VerifyProvider(this.config, pactFilePath);
        }

        internal void VerifyProvider(PactVerifierConfig config, FileInfo pactFilePath)
        {
            IPactVerifier verifier = new PactVerifier(config);
            verifier
                .ServiceProvider(providerName, providerUrl)
                .WithFileSource(pactFilePath)
                .WithProviderStateUrl(new Uri(this.fixture.ServerUri, "/provider-states"))
                .WithCustomHeader(customHeaderValue, customHeaderKey)    // Add Authorization header for all requests
                .Verify();
        }
    }
}