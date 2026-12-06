using Newtonsoft.Json;
using System.Net.Http;
using TqkLibrary.Net;

namespace TqkLibrary.AppScript.LicenceChecker
{
    public class AppScriptApi : BaseApi
    {
        readonly string _apiUrl;
        public AppScriptApi(string apiUrl)
        {
            _apiUrl = apiUrl;
        }
        public AppScriptApi(string apiUrl, HttpMessageHandler httpMessageHandler) : base(httpMessageHandler)
        {
            _apiUrl = apiUrl;
        }



        public Task<BaseResponse> RegisterAsync(Account account, CancellationToken cancellationToken = default)
            => RequestAsync(new PostData()
            {
                Action = "register",
                Username = account.Username,
                Password = account.Password,
            }, cancellationToken);

        public Task<BaseResponse> ChangePassAsync(Account account, string newPassword, CancellationToken cancellationToken = default)
            => RequestAsync(new PostData()
            {
                Action = "changePass",
                Username = account.Username,
                Password = account.Password,
                NewPassword = newPassword,
            }, cancellationToken);

        public Task<BaseResponse> VerifyAsync(Account account, string app, CancellationToken cancellationToken = default)
            => RequestAsync(new PostData()
            {
                Action = "verify",
                Username = account.Username,
                Password = account.Password,
                App = app,
            }, cancellationToken);

        async Task<BaseResponse> RequestAsync(PostData postData, CancellationToken cancellationToken = default)
        {
            using HttpResponseMessage httpResponseMessage = await Build()
               .WithUrlPostJson(_apiUrl, postData)
               .ExecuteAsync(cancellationToken);
            if (httpResponseMessage.Headers.Location is not null)
            {
                return await Build()
                   .WithUrlGet(httpResponseMessage.Headers.Location)
                   .ExecuteAsync<BaseResponse>(cancellationToken);
            }
            string data = await httpResponseMessage.Content.ReadAsStringAsync();
            throw new ApiException<string>()
            {
                Body = data,
                StatusCode = httpResponseMessage.StatusCode,
            };
        }


        public class Account
        {

            [JsonProperty("username")]
            public required string Username { get; set; }

            [JsonProperty("password")]
            public required string Password { get; set; }

        }

        class PostData : Account
        {
            [JsonProperty("action")]
            public required string Action { get; set; }
            [JsonProperty("newPassword")]
            public string? NewPassword { get; set; }

            [JsonProperty("app")]
            public string? App { get; set; }
        }

        public class BaseResponse
        {
            [JsonProperty("success")]
            public bool Success { get; set; }

            [JsonProperty("message")]
            public required string Message { get; set; }
        }
    }
}
