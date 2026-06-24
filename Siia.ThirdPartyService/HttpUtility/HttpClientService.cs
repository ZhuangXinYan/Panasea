using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Siia.AutofacIoc;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.HttpUtility
{
    public class HttpClientService : IHttpClientService, AutofacIoc.ITransientDependency
    {

        #region IOC
        private readonly IHttpClientFactory clientFactory;
        private readonly ILogger<HttpClientService> _logger;

        public HttpClientService(IHttpClientFactory clientFactory, ILogger<HttpClientService> _logger)
        {
            this.clientFactory = clientFactory;
            this._logger = _logger;
        }

        #endregion

        /// <summary>
        /// 公用PUT请求方法，使用json格式请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        public async Task<TResult> PutReponse<TRequest, TResult>(TRequest request, RequsetSetting setting)
        {
            if (setting == null || string.IsNullOrEmpty(setting.Address))
            {
                throw new Exception("请求接口地址参数错误");
            }

            var requestString = JsonConvert.SerializeObject(request);

            using (HttpClient httpClient = this.getHttpClient(setting?.HeadDic))
            {
                using (StringContent httpContent = new StringContent(requestString, Encoding.UTF8, "application/json"))
                {
                    var result = string.Empty;
                    var status = false;

                    DateTime? _requestTime = null;
                    DateTime? _responseTime = null;
                    double? _consumingTime = null;
                    try
                    {
                        Stopwatch sw = new Stopwatch();
                        sw.Start();
                        _requestTime = DateTime.Now;

                        var _response = await httpClient.PutAsync(setting.Address, httpContent);
                        result = await _response.Content.ReadAsStringAsync();

                        _responseTime = DateTime.Now;
                        sw.Stop();
                        _consumingTime = sw.Elapsed.TotalMilliseconds;

                        if (!_response.IsSuccessStatusCode)
                        {
                            //出错时返回具体错误
                            StringBuilder sb = new StringBuilder();
                            sb.AppendFormat("Status Code:{0}, Reason:{1}", _response.StatusCode,
                                _response.ReasonPhrase);
                            sb.AppendLine();
                            sb.AppendFormat("Content:{0}", _response.Content);
                            sb.AppendLine();
                            sb.Append(result);
                            result = sb.ToString();
                            throw new Exception(result);
                        }

                        status = true;

                        var response = JsonConvert.DeserializeObject<TResult>(result);
                        return response;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        _logger.LogInformation(JsonConvert.SerializeObject(new
                        {
                            CreateTime = DateTime.Now,
                            BaseAddress = setting.Address,
                            HeadInfo = setting.HeadDic,// JsonConvert.SerializeObject(setting.HeadDic),
                            ParContent = request,
                            ReturnContent = result,
                            Status = status,
                            Module = setting.Module,
                            RequestType = "PUT",
                            ResponseTime = _responseTime,
                            RequestTime = _requestTime,
                            ConsumingTime = _consumingTime
                        }));
                    }

                }
            }
        }

        /// <summary>
        /// 公用POST请求方法，使用json格式请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        public async Task<TResult> PostReponse<TRequest, TResult>(TRequest request, RequsetSetting setting)
        {
            if (setting == null || string.IsNullOrEmpty(setting.Address))
            {
                throw new Exception("请求接口地址参数错误");
            }

            var requestString = JsonConvert.SerializeObject(request);

            using (HttpClient httpClient = this.getHttpClient(setting?.HeadDic))
            {

                using (StringContent httpContent = new StringContent(requestString, Encoding.UTF8, "application/json"))
                {
                    var result = string.Empty;
                    var status = false;

                    DateTime? _requestTime = null;
                    DateTime? _responseTime = null;
                    double? _consumingTime = null;
                    try
                    {
                        Stopwatch sw = new Stopwatch();
                        sw.Start();
                        _requestTime = DateTime.Now;

                        var _response = await httpClient.PostAsync(setting.Address, httpContent);
                        result = await _response.Content.ReadAsStringAsync();

                        _responseTime = DateTime.Now;
                        sw.Stop();
                        _consumingTime = sw.Elapsed.TotalMilliseconds;

                        if (!_response.IsSuccessStatusCode)
                        {
                            //出错时返回具体错误
                            StringBuilder sb = new StringBuilder();
                            sb.AppendFormat("Status Code:{0}, Reason:{1}", _response.StatusCode,
                                _response.ReasonPhrase);
                            sb.AppendLine();
                            sb.AppendFormat("Content:{0}", _response.Content);
                            sb.AppendLine();
                            sb.Append(result);
                            result = sb.ToString();
                            throw new Exception(result);
                        }

                        status = true;

                        var response = JsonConvert.DeserializeObject<TResult>(result);
                        return response;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        _logger.LogInformation(JsonConvert.SerializeObject(new
                        {
                            CreateTime = DateTime.Now,
                            BaseAddress = setting.Address,
                            HeadInfo = setting.HeadDic,// JsonConvert.SerializeObject(setting.HeadDic),
                            ParContent = request,
                            ReturnContent = result,
                            Status = status,
                            Module = setting.Module,
                            RequestType = "POST",
                            ResponseTime = _responseTime,
                            RequestTime = _requestTime,
                            ConsumingTime = _consumingTime
                        }));
                    }
                }
            }
        }

        /// <summary>
		/// POST请求方法，使用json格式请求接口
		/// </summary>
		/// <param name="request"></param>
		/// <param name="UrlAddress"></param>
		/// <returns></returns>
		public async Task<TResult> PostReponse<TRequest, TResult>(string UrlAddress, TRequest request)
        {
            return await this.PostReponse<TRequest, TResult>(request, new RequsetSetting { Address = UrlAddress });
        }

        /// <summary>
        /// 公用POST请求方法，使用Form格式请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        public async Task<TResult> PostFormReponse<TResult>(RequsetSetting setting, Dictionary<string, string> FormDic)
        {
            if (setting == null || string.IsNullOrEmpty(setting.Address))
            {
                throw new Exception("请求接口地址参数错误");
            }

            using (HttpClient httpClient = clientFactory.CreateClient())
            {
                //添加头部信息
                if (setting != null && setting.HeadDic != null && setting.HeadDic.Any())
                {
                    foreach (var item in setting.HeadDic)
                    {
                        httpClient.DefaultRequestHeaders.Add(item.Key, item.Value);
                    }
                }

                using (FormUrlEncodedContent httpContent = new FormUrlEncodedContent(FormDic))
                {
                    var result = string.Empty;
                    var status = false;

                    DateTime? _requestTime = null;
                    DateTime? _responseTime = null;
                    double? _consumingTime = null;

                    try
                    {
                        Stopwatch sw = new Stopwatch();
                        sw.Start();
                        _requestTime = DateTime.Now;

                        var _response = await httpClient.PostAsync(setting.Address, httpContent);
                        result = await _response.Content.ReadAsStringAsync();

                        _responseTime = DateTime.Now;
                        sw.Stop();
                        _consumingTime = sw.Elapsed.TotalMilliseconds;

                        if (!_response.IsSuccessStatusCode)
                        {
                            //出错时返回具体错误
                            StringBuilder sb = new StringBuilder();
                            sb.AppendFormat("Status Code:{0}, Reason:{1}", _response.StatusCode,
                                _response.ReasonPhrase);
                            sb.AppendLine();
                            sb.AppendFormat("Content:{0}", _response.Content);
                            sb.AppendLine();
                            sb.Append(result);
                            result = sb.ToString();
                            throw new Exception(result);
                        }

                        status = true;

                        var response = JsonConvert.DeserializeObject<TResult>(result);
                        return response;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        _logger.LogInformation(JsonConvert.SerializeObject(new
                        {
                            CreateTime = DateTime.Now,
                            BaseAddress = setting.Address,
                            HeadInfo = setting.HeadDic,// JsonConvert.SerializeObject(setting.HeadDic),
                            ParContent = Newtonsoft.Json.JsonConvert.SerializeObject(FormDic),
                            ReturnContent = result,
                            Status = status,
                            Module = setting.Module,
                            RequestType = "POST",
                            ResponseTime = _responseTime,
                            RequestTime = _requestTime,
                            ConsumingTime = _consumingTime
                        }));
                    }
                }
            }
        }

        /// <summary>
        /// 公用POST请求方法，使用Form格式请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        public async Task<TResult> PostFormReponse<TResult>(string UrlAddress, Dictionary<string, string> FormDic, string module = null)
        {
            return await this.PostFormReponse<TResult>(new RequsetSetting() { Address = UrlAddress, Module = module?.ToString() }, FormDic);
        }

        /// <summary>
        /// 公用GET请求方法
        /// </summary>
        /// <param name="setting"></param>
        /// <returns></returns>
        public async Task<TResponse> GetReponse<TResponse>(RequsetSetting setting)
        {
            using (HttpClient httpClient = this.getHttpClient(setting?.HeadDic))
            {
                var result = string.Empty;
                var status = false;

                DateTime? _requestTime = null;
                DateTime? _responseTime = null;
                double? _consumingTime = null;

                try
                {
                    Stopwatch sw = new Stopwatch();
                    sw.Start();
                    _requestTime = DateTime.Now;

                    HttpResponseMessage _response = await httpClient.GetAsync(setting.Address);

                    result = await _response.Content.ReadAsStringAsync();

                    _responseTime = DateTime.Now;
                    sw.Stop();
                    _consumingTime = sw.Elapsed.TotalMilliseconds;

                    if (!_response.IsSuccessStatusCode)
                    {
                        //出错时返回具体错误
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat("Status Code:{0}, Reason:{1}", _response.StatusCode,
                            _response.ReasonPhrase);
                        sb.AppendLine();
                        sb.AppendFormat("Content:{0}", _response.Content);
                        sb.AppendLine();
                        sb.Append(result);
                        result = sb.ToString();
                        throw new Exception(result);
                    }
                    status = true;
                    TResponse response = JsonConvert.DeserializeObject<TResponse>(result);
                    return response;

                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    _logger.LogInformation(JsonConvert.SerializeObject(new
                    {
                        CreateTime = DateTime.Now,
                        BaseAddress = setting.Address,
                        HeadInfo = setting.HeadDic,// JsonConvert.SerializeObject(setting.HeadDic),
                        ReturnContent = result,
                        Status = status,
                        Module = setting.Module,
                        RequestType = "GET",
                        ResponseTime = _responseTime,
                        RequestTime = _requestTime,
                        ConsumingTime = _consumingTime
                    }));
                }
            }
        }

        /// <summary>
        /// GET请求方法
        /// </summary>
        /// <param name="setting">基础设置</param>
        /// <returns></returns>
        public async Task<string> GetReponse(RequsetSetting setting)
        {
            using (HttpClient httpClient = this.getHttpClient(setting?.HeadDic))
            {
                var result = string.Empty;
                var status = false;

                DateTime? _requestTime = null;
                DateTime? _responseTime = null;
                double? _consumingTime = null;

                try
                {
                    Stopwatch sw = new Stopwatch();
                    sw.Start();
                    _requestTime = DateTime.Now;

                    HttpResponseMessage _response = await httpClient.GetAsync(setting.Address);

                    result = await _response.Content.ReadAsStringAsync();

                    _responseTime = DateTime.Now;
                    sw.Stop();
                    _consumingTime = sw.Elapsed.TotalMilliseconds;

                    if (!_response.IsSuccessStatusCode)
                    {
                        //出错时返回具体错误
                        StringBuilder sb = new StringBuilder();
                        sb.AppendFormat("Status Code:{0}, Reason:{1}", _response.StatusCode,
                            _response.ReasonPhrase);
                        sb.AppendLine();
                        sb.AppendFormat("Content:{0}", _response.Content);
                        sb.AppendLine();
                        sb.Append(result);
                        result = sb.ToString();
                        throw new Exception(result);
                    }
                    status = true;

                    return result;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    _logger.LogInformation(JsonConvert.SerializeObject(new
                    {
                        CreateTime = DateTime.Now,
                        BaseAddress = setting.Address,
                        HeadInfo = setting.HeadDic,// JsonConvert.SerializeObject(setting.HeadDic),
                        ReturnContent = result,
                        Status = status,
                        Module = setting.Module,
                        RequestType = "GET",
                        ResponseTime = _responseTime,
                        RequestTime = _requestTime,
                        ConsumingTime = _consumingTime
                    }));
                }
            }
        }

        /// <summary>
		/// GET请求方法
		/// </summary>
		/// <param name="UrlAddress"></param>
		/// <returns></returns>
		public async Task<TResponse> GetReponse<TResponse>(string UrlAddress)
        {
            return await this.GetReponse<TResponse>(new RequsetSetting { Address = UrlAddress });
        }

        /// <summary>
        /// 公用POST请求方法，使用Form格式请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        public async Task<TResult> PostBinaryReponse<TResult>(RequsetSetting setting, Dictionary<string, UploadFileTO> Dic)
        {
            if (setting == null || string.IsNullOrEmpty(setting.Address))
            {
                throw new Exception("请求接口地址参数错误");
            }

            using (HttpClient httpClient = this.getHttpClient(setting?.HeadDic))
            {
                var content = new MultipartFormDataContent();

                if (Dic != null && Dic.Any())
                {
                    foreach (var item in Dic)
                    {
                        var binaryContent = new ByteArrayContent(item.Value.Content);
                        binaryContent.Headers.ContentType = new MediaTypeHeaderValue("multipart/form-data");
                        content.Add(binaryContent, item.Key, item.Value.fileName);
                    }
                }

                using (content)
                {
                    var result = string.Empty;
                    var status = false;

                    DateTime? _requestTime = null;
                    DateTime? _responseTime = null;
                    double? _consumingTime = null;

                    try
                    {
                        Stopwatch sw = new Stopwatch();
                        sw.Start();
                        _requestTime = DateTime.Now;

                        var _response = await httpClient.PostAsync(setting.Address, content);
                        result = await _response.Content.ReadAsStringAsync();

                        _responseTime = DateTime.Now;
                        sw.Stop();

                        _consumingTime = sw.Elapsed.TotalMilliseconds;

                        if (!_response.IsSuccessStatusCode)
                        {
                            //出错时返回具体错误
                            StringBuilder sb = new StringBuilder();
                            sb.AppendFormat("Status Code:{0}, Reason:{1}", _response.StatusCode,
                                _response.ReasonPhrase);
                            sb.AppendLine();
                            sb.AppendFormat("Content:{0}", _response.Content);
                            sb.AppendLine();
                            sb.Append(result);
                            result = sb.ToString();
                            throw new Exception(result);
                        }

                        status = true;

                        var response = JsonConvert.DeserializeObject<TResult>(result);
                        return response;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        _logger.LogInformation(JsonConvert.SerializeObject(new
                        {
                            CreateTime = DateTime.Now,
                            BaseAddress = setting.Address,
                            HeadInfo = setting.HeadDic,// JsonConvert.SerializeObject(setting.HeadDic),
                            ReturnContent = result,
                            Status = status,
                            Module = setting.Module,
                            RequestType = "POST",
                            ResponseTime = _responseTime,
                            RequestTime = _requestTime,
                            ConsumingTime = _consumingTime
                        }));
                    }
                }
            }
        }

        /// <summary>
        /// 获取httpclient
        /// </summary>
        /// <param name="dic"></param>
        /// <returns></returns>
        private HttpClient getHttpClient(Dictionary<string, string> dic)
        {

            var client = this.clientFactory.CreateClient();

            if (dic != null && dic.Any())
            {
                foreach (var item in dic)
                {
                    client.DefaultRequestHeaders.Add(item.Key, item.Value);
                }
            }

            return client;
        }
    }
}
