namespace Siia.Model
{
    /// <summary>
    /// 基础请求
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BaseRequest<T> where T : IBaseBody
    {
        /// <summary>
        /// 请求头
        /// </summary>
        public PDARequestHeader Head { get; set; }

        /// <summary>
        /// 请求内容
        /// </summary>
        public T Body { get; set; }

    }

    /// <summary>
    /// 通用请求
    /// </summary>
    public class CommonRequest : BaseRequest<BaseBody>
    {

    }


    /// <summary>
    /// 请求头
    /// </summary>
    public class PDARequestHeader
    {
        /// <summary>
        /// key
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Secret
        /// </summary>
        public string Secret { get; set; }

        /// <summary>
        /// token
        /// </summary>
        public string Token { get; set; }

    }

    /// <summary>
    /// 基础
    /// </summary>
    public interface IBaseBody
    {

    }

    public class BaseBody: IBaseBody
    { 
    
    }
}
