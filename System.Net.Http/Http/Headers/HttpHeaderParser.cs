using System;
using System.Collections;
using System.Globalization;

namespace System.Net.Http.Headers
{
	// Token: 0x0200000E RID: 14
	internal abstract class HttpHeaderParser
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00003B2A File Offset: 0x00001D2A
		public bool SupportsMultipleValues
		{
			get
			{
				return this.supportsMultipleValues;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00003B32 File Offset: 0x00001D32
		public string Separator
		{
			get
			{
				return this.separator;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00003B3A File Offset: 0x00001D3A
		public virtual IEqualityComparer Comparer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003B3D File Offset: 0x00001D3D
		protected HttpHeaderParser(bool supportsMultipleValues)
		{
			this.supportsMultipleValues = supportsMultipleValues;
			if (supportsMultipleValues)
			{
				this.separator = ", ";
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00003B5A File Offset: 0x00001D5A
		protected HttpHeaderParser(bool supportsMultipleValues, string separator)
		{
			this.supportsMultipleValues = supportsMultipleValues;
			this.separator = separator;
		}

		// Token: 0x0600009F RID: 159
		public abstract bool TryParseValue(string value, object storeValue, ref int index, out object parsedValue);

		// Token: 0x060000A0 RID: 160 RVA: 0x00003B70 File Offset: 0x00001D70
		public object ParseValue(string value, object storeValue, ref int index)
		{
			object result = null;
			if (!this.TryParseValue(value, storeValue, ref index, out result))
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					(value == null) ? "<null>" : value.Substring(index)
				}));
			}
			return result;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00003BBF File Offset: 0x00001DBF
		public virtual string ToString(object value)
		{
			return value.ToString();
		}

		// Token: 0x0400001B RID: 27
		internal const string DefaultSeparator = ", ";

		// Token: 0x0400001C RID: 28
		private bool supportsMultipleValues;

		// Token: 0x0400001D RID: 29
		private string separator;
	}
}
