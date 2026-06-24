using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;
using System.Threading.Tasks;

namespace Siia.WindowsServices.Extensions
{
    public interface IHttpManager
    {
        /// <summary>
        /// Post or Put
        /// application/json
        /// </summary>
        /// <typeparam name="T">Response type</typeparam>
        /// <typeparam name="TRequest">Request type</typeparam>
        /// <param name="request"></param>
        /// <param name="url">Url</param>
        /// <param name="token">Bearer Token,Optional Parameters</param>
        /// <param name="HttpVerb">Post or Put,Default:Post</param>
        /// <returns></returns>
        Task<T> CallServiceAsync<T, TRequest>(TRequest request, string url, string token = null, string HttpVerb = "Post");

        /// <summary>
        /// Post
        /// application/x-www-from-urlencoded
        /// </summary>
        /// <typeparam name="T">Response type</typeparam>
        /// <param name="data">Form KeyValuePair</param>
        /// <param name="url">Url</param>
        /// <param name="token">Bearer Token,Optional Parameters</param>
        /// <param name="HttpVerb">Post or Put,Default:Post</param>
        /// <returns></returns>
        Task<T> CallServiceAsync<T>(IEnumerable<KeyValuePair<string, string>> data, string url, string token = null);

        /// <summary>
        /// Get
        /// </summary>
        /// <typeparam name="T">Response type</typeparam>
        /// <param name="url">Url</param>
        /// <param name="token">Bearer Token,Optional Parameters</param>
        /// <returns></returns>
        Task<T> CallServiceAsync<T>(string url, string token = null, string HttpVerb = "GET");

        /// <summary>
        /// FormData
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fileKeyName"></param>
        /// <param name="filePath"></param>
        /// <param name="stringDict"></param>
        /// <param name="url"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public T FormDataFile<T>(string fileKeyName, string filePath, NameValueCollection stringDict, string url, string token);
    }
}
