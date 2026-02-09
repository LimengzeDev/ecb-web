using System;

namespace System.Net.Http
{
	// Token: 0x0200003F RID: 63
	public class HttpMethod : IEquatable<HttpMethod>
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000EA8C File Offset: 0x0000CC8C
		public static HttpMethod Get
		{
			get
			{
				return HttpMethod.getMethod;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000EA93 File Offset: 0x0000CC93
		public static HttpMethod Put
		{
			get
			{
				return HttpMethod.putMethod;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000EA9A File Offset: 0x0000CC9A
		public static HttpMethod Post
		{
			get
			{
				return HttpMethod.postMethod;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000EAA1 File Offset: 0x0000CCA1
		public static HttpMethod Delete
		{
			get
			{
				return HttpMethod.deleteMethod;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000EAA8 File Offset: 0x0000CCA8
		public static HttpMethod Head
		{
			get
			{
				return HttpMethod.headMethod;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x0000EAAF File Offset: 0x0000CCAF
		public static HttpMethod Options
		{
			get
			{
				return HttpMethod.optionsMethod;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000EAB6 File Offset: 0x0000CCB6
		public static HttpMethod Trace
		{
			get
			{
				return HttpMethod.traceMethod;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x0000EABD File Offset: 0x0000CCBD
		public string Method
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000EAC8 File Offset: 0x0000CCC8
		public HttpMethod(string method)
		{
			if (string.IsNullOrEmpty(method))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "method");
			}
			if (HttpRuleParser.GetTokenLength(method, 0) != method.Length)
			{
				throw new FormatException(SR.net_http_httpmethod_format_error);
			}
			this.method = method;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000EB14 File Offset: 0x0000CD14
		public bool Equals(HttpMethod other)
		{
			return other != null && (object.ReferenceEquals(this.method, other.method) || string.Compare(this.method, other.method, StringComparison.OrdinalIgnoreCase) == 0);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000EB45 File Offset: 0x0000CD45
		public override bool Equals(object obj)
		{
			return this.Equals(obj as HttpMethod);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000EB53 File Offset: 0x0000CD53
		public override int GetHashCode()
		{
			return this.method.ToUpperInvariant().GetHashCode();
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000EB65 File Offset: 0x0000CD65
		public override string ToString()
		{
			return this.method.ToString();
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000EB72 File Offset: 0x0000CD72
		public static bool operator ==(HttpMethod left, HttpMethod right)
		{
			if (left == null)
			{
				return right == null;
			}
			if (right == null)
			{
				return left == null;
			}
			return left.Equals(right);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000EB8B File Offset: 0x0000CD8B
		public static bool operator !=(HttpMethod left, HttpMethod right)
		{
			return !(left == right);
		}

		// Token: 0x04000109 RID: 265
		private string method;

		// Token: 0x0400010A RID: 266
		private static readonly HttpMethod getMethod = new HttpMethod("GET");

		// Token: 0x0400010B RID: 267
		private static readonly HttpMethod putMethod = new HttpMethod("PUT");

		// Token: 0x0400010C RID: 268
		private static readonly HttpMethod postMethod = new HttpMethod("POST");

		// Token: 0x0400010D RID: 269
		private static readonly HttpMethod deleteMethod = new HttpMethod("DELETE");

		// Token: 0x0400010E RID: 270
		private static readonly HttpMethod headMethod = new HttpMethod("HEAD");

		// Token: 0x0400010F RID: 271
		private static readonly HttpMethod optionsMethod = new HttpMethod("OPTIONS");

		// Token: 0x04000110 RID: 272
		private static readonly HttpMethod traceMethod = new HttpMethod("TRACE");
	}
}
