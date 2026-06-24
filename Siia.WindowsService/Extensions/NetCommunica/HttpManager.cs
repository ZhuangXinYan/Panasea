using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Siia.WindowsServices.Extensions
{
    public  class HttpManager: IHttpManager
    {
        private readonly ILogger<HttpManager> _logger;

        public HttpManager(ILogger<HttpManager> logger)
        {
            _logger = logger;
        }

        public async Task<T> CallServiceAsync<T, TRequest>(TRequest request, string url, string token = null, string HttpVerb = "Post")
        {
            string requestString = JsonConvert.SerializeObject(request);
            try
            {
                using (var httpClient = new HttpClient())
                {
                    if (!string.IsNullOrEmpty(token))
                        httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);                   
                    using (var httpContent = new StringContent(requestString, Encoding.UTF8, "application/json"))
                    {
                        HttpResponseMessage response = null;
                        if (HttpVerb.Trim().ToLower() == "post")
                            response = await httpClient.PostAsync(url, httpContent);
                        else if (HttpVerb.Trim().ToLower() == "put")
                            response = await httpClient.PutAsync(url, httpContent);
                        else throw new ArgumentException();
                        if (response == null) throw new Exception("无响应");
                        var content = await response.Content.ReadAsStringAsync();
                        if (!response.IsSuccessStatusCode)
                        {
                            _logger.LogInformation($"请求失败，StatusCode:{response.StatusCode}，RequestContent：{requestString}，Url：{url}，Token：{token}，ResponseContent：{content}");
                            return default;
                        }
                        //_logger.LogInformation($"请求成功，RequestContent：{requestString}，Url：{url}，Token：{token}，ResponseContent：{content}");
                        return JsonConvert.DeserializeObject<T>(content);
                    }
                }               
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"请求发生异常，RequestContent：{requestString}，Url：{url}，Token：{token}");
                return default;
            }
        }
   
        public async Task<T> CallServiceAsync<T>(string url, string token = null, string HttpVerb = "GET")
        {
            try
            {
                using var httpClient = new HttpClient();                
                if (!string.IsNullOrEmpty(token)) httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                HttpResponseMessage response = null;
                if (HttpVerb.Trim().ToLower() == "get") response = await httpClient.GetAsync(url);                
                else if (HttpVerb.Trim().ToLower() == "delete") response = await httpClient.DeleteAsync(url);
                else throw new ArgumentException();
                var content = await response.Content.ReadAsStringAsync();         
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"请求失败，StatusCode：{response.StatusCode}，Url：{url}，Token：{token}，ResponseContent：{content}");
                    return default;
                }
                //_logger.LogInformation($"请求成功，Url：{url}，ResponseContent：{content}");
                return JsonConvert.DeserializeObject<T>(content);                
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"请求发生异常，Url：{url}，Token：{token}");
                return default;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        /// <param name="url"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<T> CallServiceAsync<T>(IEnumerable<KeyValuePair<string, string>> data, string url, string token = null)
        {
            try
            {
                using var httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromSeconds(30);
                if (!string.IsNullOrEmpty(token)) httpClient.DefaultRequestHeaders.Add("token", token);
                using var httpContent = new FormUrlEncodedContent(data);
                var response = await httpClient.PostAsync(url, httpContent);
                var content = await response.Content.ReadAsStringAsync(); ;
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"请求失败，StatusCode:{response.StatusCode}，FormUrlEncodedContent：{JsonConvert.SerializeObject(data)}，Url：{url}，Token：{token}，ResponseContent：{content}");
                    return default;
                }
                return JsonConvert.DeserializeObject<T>(content);
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"请求发生异常，RequestContent：{JsonConvert.SerializeObject(data)}，Url：{url}，Token：{token}");
                return default;
            }
        }

        /// <summary>
        ///  MultipartFormData
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fileKeyName"></param>
        /// <param name="filePath"></param>
        /// <param name="stringDict"></param>
        /// <param name="url"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public T FormDataFile<T>(string fileKeyName, string filePath, NameValueCollection stringDict, string url, string token)
        {
            try
            {
                var formData = new MultipartFormDataContent();   
                using var br = new BinaryReader(File.OpenRead(filePath));
                var data = br.ReadBytes((int)File.OpenRead(filePath).Length);
                ByteArrayContent imageContent = new ByteArrayContent(data);
                formData.Add(imageContent, "imgs", Path.GetFileName(filePath));
                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                var response = httpClient.PostAsync(url, formData).Result;
                var content = response.Content.ReadAsStringAsync().Result;
                var responseDto = JsonConvert.DeserializeObject<T>(content);                          
                return responseDto;                
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"请求发生异常，RequestContent：{JsonConvert.SerializeObject(stringDict)}，Url：{url}，Token：{token}，FilePath：{filePath}");
                return default;
            }
        }
    }
}
