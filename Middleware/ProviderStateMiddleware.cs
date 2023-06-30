using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SampleWebApplication_ProviderTest.ProviderPactConfiguration;
using static System.String;

namespace SampleWebApplication_ProviderTest.Middleware
{
    public class ProviderStateMiddleware
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly IDictionary<string, Action<IDictionary<string, string>>> providerStates;
        private readonly RequestDelegate next;

        public ProviderStateMiddleware(RequestDelegate next)
        {
            this.next = next;

            this.providerStates = new Dictionary<string, Action<IDictionary<string, string>>>
            {
                {
                    "Invoking CreateUser to create user with valid data",
                    this.DummyMethod
                },
                {
                    "Invoking GetUserDetails to get user details with valid id",
                    this.DummyMethod
                }
            };
        }

        private void DummyMethod(IDictionary<string, string> parameters)
        {

        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!(context.Request.Path.Value?.StartsWith("/provider-states") ?? false))
            {
                await this.next.Invoke(context);
                return;
            }

            context.Response.StatusCode = (int)HttpStatusCode.OK;

            if (context.Request.Method == HttpMethod.Post.ToString())
            {
                string jsonRequestBody;
                using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8))
                {
                    jsonRequestBody = await reader.ReadToEndAsync();
                }

                var providerState = JsonSerializer.Deserialize<ProviderState>(jsonRequestBody, Options);

                //A null or empty provider state key must be handled
                if (!IsNullOrEmpty(providerState?.State))
                {
                    this.providerStates[providerState.State].Invoke(providerState.Params);
                }

                await context.Response.WriteAsync(Empty);
            }
        }
    }
}
