using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.WMModel.Infrastructure
{

    public interface IRespond
    {

        /// <summary>
        /// 
        /// </summary>
        int code { get; set; }

        /// <summary>
        /// 
        /// </summary>
        string message { get; set; }

        /// <summary>
        /// 
        /// </summary>
        dynamic errorMessage { get; set; }

    }

    public class VMRespondView<T> : IRespond
    {

        public VMRespondView()
        {

        }

        public VMRespondView(bool? status, string message)
        {
            this.code = (status ?? false) ? 1 : 0;
            this.message = message;
        }

        public VMRespondView(bool? status, string message, dynamic data)
        {
            this.code = (status ?? false) ? 1 : 0;
            this.message = message;
            this.data = data;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual int code { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual string message { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual T data { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual dynamic errorMessage { get; set; }

    }

    public class VMRespondInfo : VMRespondView<dynamic>
    {
        public VMRespondInfo(bool? status, string message)
        {
            this.code = (status ?? false) ? 1 : 0;
            this.message = message;
        }

        public VMRespondInfo(bool? status, string message, dynamic data)
        {
            this.code = (status ?? false) ? 1 : 0;
            this.message = message;
            this.data = data;
        }

        /// <summary>
        /// 
        /// </summary>
        public override int code { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public override string message { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public override dynamic data { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public override dynamic errorMessage { get; set; }

    }
}
