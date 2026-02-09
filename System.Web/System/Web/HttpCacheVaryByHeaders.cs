using System;
using System.Text;

namespace System.Web
{
	// Token: 0x0200008B RID: 139
	public sealed class HttpCacheVaryByHeaders
	{
		// Token: 0x06000890 RID: 2192 RVA: 0x00013014 File Offset: 0x00011214
		public HttpCacheVaryByHeaders()
		{
			this.Reset();
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00013022 File Offset: 0x00011222
		internal void Reset()
		{
			this._isModified = false;
			this._varyStar = false;
			this._headers = null;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0001303C File Offset: 0x0001123C
		public void SetHeaders(string[] headers)
		{
			if (headers == null)
			{
				this._isModified = false;
				this._varyStar = false;
				this._headers = null;
				return;
			}
			this._isModified = true;
			if (headers[0].Equals("*"))
			{
				this._varyStar = true;
				this._headers = null;
				return;
			}
			this._varyStar = false;
			this._headers = new HttpDictionary();
			int i = 0;
			int num = headers.Length;
			while (i < num)
			{
				this._headers.SetValue(headers[i], headers[i]);
				i++;
			}
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x000130BA File Offset: 0x000112BA
		internal bool IsModified()
		{
			return this._isModified;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x000130C4 File Offset: 0x000112C4
		internal string ToHeaderString()
		{
			if (this._varyStar)
			{
				return "*";
			}
			if (this._headers != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int i = 0;
				int size = this._headers.Size;
				while (i < size)
				{
					object value = this._headers.GetValue(i);
					if (value != null)
					{
						HttpCachePolicy.AppendValueToHeader(stringBuilder, (string)value);
					}
					i++;
				}
				if (stringBuilder.Length > 0)
				{
					return stringBuilder.ToString();
				}
			}
			return null;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00013134 File Offset: 0x00011334
		public string[] GetHeaders()
		{
			string[] array = null;
			if (this._varyStar)
			{
				return new string[]
				{
					"*"
				};
			}
			if (this._headers != null)
			{
				int size = this._headers.Size;
				int num = 0;
				for (int i = 0; i < size; i++)
				{
					object value = this._headers.GetValue(i);
					if (value != null)
					{
						num++;
					}
				}
				if (num > 0)
				{
					array = new string[num];
					int num2 = 0;
					for (int i = 0; i < size; i++)
					{
						object value = this._headers.GetValue(i);
						if (value != null)
						{
							array[num2] = (string)value;
							num2++;
						}
					}
				}
			}
			return array;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x000131CF File Offset: 0x000113CF
		public void VaryByUnspecifiedParameters()
		{
			this._isModified = true;
			this._varyStar = true;
			this._headers = null;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x000131E6 File Offset: 0x000113E6
		internal bool GetVaryByUnspecifiedParameters()
		{
			return this._varyStar;
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x000131EE File Offset: 0x000113EE
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x000131FB File Offset: 0x000113FB
		public bool AcceptTypes
		{
			get
			{
				return this["Accept"];
			}
			set
			{
				this._isModified = true;
				this["Accept"] = value;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x00013210 File Offset: 0x00011410
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x0001321D File Offset: 0x0001141D
		public bool UserLanguage
		{
			get
			{
				return this["Accept-Language"];
			}
			set
			{
				this._isModified = true;
				this["Accept-Language"] = value;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00013232 File Offset: 0x00011432
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x0001323F File Offset: 0x0001143F
		public bool UserAgent
		{
			get
			{
				return this["User-Agent"];
			}
			set
			{
				this._isModified = true;
				this["User-Agent"] = value;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00013254 File Offset: 0x00011454
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x00013261 File Offset: 0x00011461
		public bool UserCharSet
		{
			get
			{
				return this["Accept-Charset"];
			}
			set
			{
				this._isModified = true;
				this["Accept-Charset"] = value;
			}
		}

		// Token: 0x17000363 RID: 867
		public bool this[string header]
		{
			get
			{
				if (header == null)
				{
					throw new ArgumentNullException("header");
				}
				if (header.Equals("*"))
				{
					return this._varyStar;
				}
				return this._headers != null && this._headers.GetValue(header) != null;
			}
			set
			{
				if (header == null)
				{
					throw new ArgumentNullException("header");
				}
				if (!value)
				{
					return;
				}
				this._isModified = true;
				if (header.Equals("*"))
				{
					this.VaryByUnspecifiedParameters();
					return;
				}
				if (!this._varyStar)
				{
					if (this._headers == null)
					{
						this._headers = new HttpDictionary();
					}
					this._headers.SetValue(header, header);
				}
			}
		}

		// Token: 0x0400031C RID: 796
		private bool _isModified;

		// Token: 0x0400031D RID: 797
		private bool _varyStar;

		// Token: 0x0400031E RID: 798
		private HttpDictionary _headers;
	}
}
