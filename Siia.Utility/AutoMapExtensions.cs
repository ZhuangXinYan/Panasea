using System;
using System.Collections;
using System.Collections.Generic;
using AutoMapper;

namespace Siia.Utility
{
    public static class AutoMapExtensions
    {
        /// <summary>
        /// Converts an object to another using AutoMapper library. Creates a new object of <typeparamref name="TDestination"/>.
        /// There must be a mapping between objects before calling this method.
        /// </summary>
        /// <typeparam name="TDestination">Type of the destination object</typeparam>
        /// <param name="source">Source object</param>
        public static TDestination MapTo<TDestination>(this object source)
        {
            if (source == null)
            {
                return default(TDestination);
            }
            var config = new MapperConfiguration(t =>
            {
                t.CreateMap(source.GetType(), typeof(TDestination));
            });
            var mapper = config.CreateMapper();
            var destination = mapper.Map<TDestination>(source);

            return destination;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TDestination"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static List<TDestination> MapTo<TDestination>(this IEnumerable source)
        {
            var type = source.GetType();
            if (!type.IsGenericType)
                return null;
            var mapper = GetMapper(type.GenericTypeArguments[0], typeof(TDestination));

            return mapper.Map<List<TDestination>>(source);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourceType"></param>
        /// <param name="desitinationType"></param>
        /// <returns></returns>
        private static IMapper GetMapper(Type sourceType, Type desitinationType)
        {
            var config = new MapperConfiguration(t =>
            {
                t.CreateMap(sourceType, desitinationType);
            });
            return config.CreateMapper();
        }


    }
}