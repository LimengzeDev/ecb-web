using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net.Http.Properties;
using System.Runtime.Serialization;
using System.Text;
using System.Web.Http;

namespace System.Net.Http.Formatting.Internal
{
	// Token: 0x0200002D RID: 45
	[Serializable]
	internal class HttpValueCollection : NameValueCollection
	{
		// Token: 0x0600013D RID: 317 RVA: 0x0000685D File Offset: 0x00004A5D
		private HttpValueCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000686A File Offset: 0x00004A6A
		public static NameValueCollection Create()
		{
			return new HttpValueCollection();
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00006874 File Offset: 0x00004A74
		public static NameValueCollection Create(IEnumerable<KeyValuePair<string, string>> pairs)
		{
			HttpValueCollection httpValueCollection = new HttpValueCollection();
			foreach (KeyValuePair<string, string> keyValuePair in pairs)
			{
				HttpValueCollection.ThrowIfMaxHttpCollectionKeysExceeded(httpValueCollection.Count);
				string text = keyValuePair.Key;
				if (text == null)
				{
					text = string.Empty;
				}
				string text2 = keyValuePair.Value;
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				httpValueCollection.Add(text, text2);
			}
			httpValueCollection.IsReadOnly = false;
			return httpValueCollection;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00006900 File Offset: 0x00004B00
		private static void ThrowIfMaxHttpCollectionKeysExceeded(int count)
		{
			if (count >= MediaTypeFormatter.MaxHttpCollectionKeys)
			{
				throw Error.InvalidOperation(Resources.MaxHttpCollectionKeyLimitReached, new object[]
				{
					MediaTypeFormatter.MaxHttpCollectionKeys,
					typeof(MediaTypeFormatter)
				});
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006942 File Offset: 0x00004B42
		protected HttpValueCollection(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000694C File Offset: 0x00004B4C
		public override string ToString()
		{
			return this.ToString(true);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00006958 File Offset: 0x00004B58
		private string ToString(bool urlEncode)
		{
			if (this.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool first = true;
			foreach (object obj in this)
			{
				string name = (string)obj;
				string[] values = this.GetValues(name);
				if (values == null || values.Length == 0)
				{
					first = HttpValueCollection.AppendNameValuePair(stringBuilder, first, urlEncode, name, string.Empty);
				}
				else
				{
					foreach (string value in values)
					{
						first = HttpValueCollection.AppendNameValuePair(stringBuilder, first, urlEncode, name, value);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00006A14 File Offset: 0x00004C14
		private static bool AppendNameValuePair(StringBuilder builder, bool first, bool urlEncode, string name, string value)
		{
			string text = name ?? string.Empty;
			string value2 = urlEncode ? UriQueryUtility.UrlEncode(text) : text;
			string text2 = value ?? string.Empty;
			string value3 = urlEncode ? UriQueryUtility.UrlEncode(text2) : text2;
			if (first)
			{
				first = false;
			}
			else
			{
				builder.Append("&");
			}
			builder.Append(value2);
			if (!string.IsNullOrEmpty(value3))
			{
				builder.Append("=");
				builder.Append(value3);
			}
			return first;
		}
	}
}
