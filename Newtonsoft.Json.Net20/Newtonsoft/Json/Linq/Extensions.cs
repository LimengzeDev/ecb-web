using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000037 RID: 55
	public static class Extensions
	{
		// Token: 0x060002C8 RID: 712 RVA: 0x0000C76C File Offset: 0x0000A96C
		public static IJEnumerable<JToken> Ancestors<T>(this IEnumerable<T> source) where T : JToken
		{
			ValidationUtils.ArgumentNotNull(source, "source");
			return source.SelectMany((T j) => j.Ancestors()).AsJEnumerable();
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000C790 File Offset: 0x0000A990
		public static IJEnumerable<JToken> Descendants<T>(this IEnumerable<T> source) where T : JContainer
		{
			ValidationUtils.ArgumentNotNull(source, "source");
			return source.SelectMany((T j) => j.Descendants()).AsJEnumerable();
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000C7B4 File Offset: 0x0000A9B4
		public static IJEnumerable<JProperty> Properties(this IEnumerable<JObject> source)
		{
			ValidationUtils.ArgumentNotNull(source, "source");
			return source.SelectMany((JObject d) => d.Properties()).AsJEnumerable<JProperty>();
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000C7EC File Offset: 0x0000A9EC
		public static IJEnumerable<JToken> Values(this IEnumerable<JToken> source, object key)
		{
			return source.Values(key).AsJEnumerable();
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000C7FC File Offset: 0x0000A9FC
		public static IJEnumerable<JToken> Values(this IEnumerable<JToken> source)
		{
			return source.Values(null);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000C808 File Offset: 0x0000AA08
		public static IEnumerable<U> Values<U>(this IEnumerable<JToken> source, object key)
		{
			return source.Values(key);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000C814 File Offset: 0x0000AA14
		public static IEnumerable<U> Values<U>(this IEnumerable<JToken> source)
		{
			return source.Values(null);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000C820 File Offset: 0x0000AA20
		public static U Value<U>(this IEnumerable<JToken> value)
		{
			return value.Value<JToken, U>();
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000C828 File Offset: 0x0000AA28
		public static U Value<T, U>(this IEnumerable<T> value) where T : JToken
		{
			ValidationUtils.ArgumentNotNull(value, "source");
			JToken jtoken = value as JToken;
			if (jtoken == null)
			{
				throw new ArgumentException("Source value must be a JToken.");
			}
			return jtoken.Convert<JToken, U>();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000C864 File Offset: 0x0000AA64
		internal static IEnumerable<U> Values<T, U>(this IEnumerable<T> source, object key) where T : JToken
		{
			ValidationUtils.ArgumentNotNull(source, "source");
			foreach (T t2 in source)
			{
				JToken token = t2;
				if (key == null)
				{
					if (token is JValue)
					{
						yield return ((JValue)token).Convert<JValue, U>();
					}
					else
					{
						foreach (JToken t in token.Children())
						{
							yield return t.Convert<JToken, U>();
						}
					}
				}
				else
				{
					JToken value = token[key];
					if (value != null)
					{
						yield return value.Convert<JToken, U>();
					}
				}
			}
			yield break;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000C88C File Offset: 0x0000AA8C
		public static IJEnumerable<JToken> Children<T>(this IEnumerable<T> source) where T : JToken
		{
			return source.Children<T, JToken>().AsJEnumerable();
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000C89C File Offset: 0x0000AA9C
		public static IEnumerable<U> Children<T, U>(this IEnumerable<T> source) where T : JToken
		{
			ValidationUtils.ArgumentNotNull(source, "source");
			return source.SelectMany((T c) => c.Children()).Convert<JToken, U>();
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000C8C0 File Offset: 0x0000AAC0
		internal static IEnumerable<U> Convert<T, U>(this IEnumerable<T> source) where T : JToken
		{
			ValidationUtils.ArgumentNotNull(source, "source");
			bool cast = typeof(JToken).IsAssignableFrom(typeof(U));
			foreach (T t in source)
			{
				JToken token = t;
				yield return token.Convert(cast);
			}
			yield break;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		internal static U Convert<T, U>(this T token) where T : JToken
		{
			bool cast = typeof(JToken).IsAssignableFrom(typeof(U));
			return token.Convert(cast);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000C918 File Offset: 0x0000AB18
		internal static U Convert<T, U>(this T token, bool cast) where T : JToken
		{
			if (cast)
			{
				return (U)((object)token);
			}
			if (token == null)
			{
				return default(U);
			}
			JValue jvalue = token as JValue;
			if (jvalue == null)
			{
				throw new InvalidCastException("Cannot cast {0} to {1}.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					token.GetType(),
					typeof(T)
				}));
			}
			Type type = typeof(U);
			if (ReflectionUtils.IsNullableType(type))
			{
				if (jvalue.Value == null)
				{
					return default(U);
				}
				type = Nullable.GetUnderlyingType(type);
			}
			return (U)((object)System.Convert.ChangeType(jvalue.Value, type, CultureInfo.InvariantCulture));
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000C9F0 File Offset: 0x0000ABF0
		public static IJEnumerable<JToken> AsJEnumerable(this IEnumerable<JToken> source)
		{
			return source.AsJEnumerable<JToken>();
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000C9F8 File Offset: 0x0000ABF8
		public static IJEnumerable<T> AsJEnumerable<T>(this IEnumerable<T> source) where T : JToken
		{
			if (source == null)
			{
				return null;
			}
			if (source is IJEnumerable<T>)
			{
				return (IJEnumerable<T>)source;
			}
			return new JEnumerable<T>(source);
		}
	}
}
