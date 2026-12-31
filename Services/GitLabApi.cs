using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace GhorgBackup.Services
{
    /// <summary>
    /// 轻量的 GitLab API 探测（用于“验证令牌”）。
    /// </summary>
    public static class GitLabApi
    {
        private static HttpClient CreateClient(bool insecureTls)
        {
            var handler = new HttpClientHandler();
            if (insecureTls)
            {
                handler.ServerCertificateCustomValidationCallback = (request, cert, chain, errors) => true;
            }

            var client = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(20)
            };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("GhorgBackup/1.0");
            return client;
        }

        /// <summary>
        /// 调用 GET /api/v4/user 验证令牌。
        /// </summary>
        public static async Task<TokenCheckResult> VerifyTokenAsync(
            string baseUrl,
            string token,
            bool insecureTls,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                return TokenCheckResult.Fail("请先填写 GitLab 地址");
            }

            if (!Uri.TryCreate(baseUrl.Trim(), UriKind.Absolute, out Uri? uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return TokenCheckResult.Fail("GitLab 地址格式不正确，应为 http(s)://host");
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                return TokenCheckResult.Fail("请先填写访问令牌");
            }

            string url = uri.GetLeftPart(UriPartial.Authority) + uri.AbsolutePath.TrimEnd('/') + "/api/v4/user";
            try
            {
                using (var client = CreateClient(insecureTls))
                using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                {
                    request.Headers.Add("PRIVATE-TOKEN", token.Trim());
                    using (var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        {
                            return TokenCheckResult.Fail("令牌无效或已过期（HTTP 401）");
                        }

                        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                        {
                            return TokenCheckResult.Fail("令牌没有访问权限（HTTP 403）");
                        }

                        if (!response.IsSuccessStatusCode)
                        {
                            return TokenCheckResult.Fail("服务器返回 HTTP " + (int)response.StatusCode);
                        }

                        string json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                        string username = "";
                        string displayName = "";
                        try
                        {
                            using (var doc = JsonDocument.Parse(json))
                            {
                                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                                {
                                    if (doc.RootElement.TryGetProperty("username", out var u) && u.ValueKind == JsonValueKind.String)
                                    {
                                        username = u.GetString() ?? "";
                                    }

                                    if (doc.RootElement.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String)
                                    {
                                        displayName = n.GetString() ?? "";
                                    }
                                }
                            }
                        }
                        catch (JsonException)
                        {
                            // 返回内容不是 JSON，忽略，仅视为连接成功
                        }

                        string who = string.IsNullOrEmpty(displayName)
                            ? username
                            : (string.IsNullOrEmpty(username) ? displayName : displayName + "（" + username + "）");
                        return TokenCheckResult.Ok("连接成功" + (string.IsNullOrEmpty(who) ? "" : "：" + who));
                    }
                }
            }
            catch (OperationCanceledException)
            {
                return TokenCheckResult.Fail("连接超时");
            }
            catch (HttpRequestException ex)
            {
                return TokenCheckResult.Fail("连接失败：" + ex.Message);
            }
            catch (Exception ex)
            {
                return TokenCheckResult.Fail("连接失败：" + ex.Message);
            }
        }
    }

    public sealed class TokenCheckResult
    {
        public bool Success { get; private set; }
        public string Message { get; private set; } = "";

        public static TokenCheckResult Ok(string message)
        {
            return new TokenCheckResult { Success = true, Message = message };
        }

        public static TokenCheckResult Fail(string message)
        {
            return new TokenCheckResult { Success = false, Message = message };
        }
    }
}
