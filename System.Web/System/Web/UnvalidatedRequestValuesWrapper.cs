using System;
using System.Collections.Specialized;

namespace System.Web
{
	// Token: 0x0200004F RID: 79
	public class UnvalidatedRequestValuesWrapper : UnvalidatedRequestValuesBase
	{
		// Token: 0x060005A2 RID: 1442 RVA: 0x00007A6F File Offset: 0x00005C6F
		public UnvalidatedRequestValuesWrapper(UnvalidatedRequestValues requestValues)
		{
			if (requestValues == null)
			{
				throw new ArgumentNullException("requestValues");
			}
			this._requestValues = requestValues;
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00007A8C File Offset: 0x00005C8C
		public override NameValueCollection Form
		{
			get
			{
				return this._requestValues.Form;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x00007A99 File Offset: 0x00005C99
		public override NameValueCollection QueryString
		{
			get
			{
				return this._requestValues.QueryString;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00007AA6 File Offset: 0x00005CA6
		public override NameValueCollection Headers
		{
			get
			{
				return this._requestValues.Headers;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x00007AB3 File Offset: 0x00005CB3
		public override HttpCookieCollection Cookies
		{
			get
			{
				return this._requestValues.Cookies;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00007AC0 File Offset: 0x00005CC0
		public override HttpFileCollectionBase Files
		{
			get
			{
				return new HttpFileCollectionWrapper(this._requestValues.Files);
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00007AD2 File Offset: 0x00005CD2
		public override string RawUrl
		{
			get
			{
				return this._requestValues.RawUrl;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00007ADF File Offset: 0x00005CDF
		public override string Path
		{
			get
			{
				return this._requestValues.Path;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x00007AEC File Offset: 0x00005CEC
		public override string PathInfo
		{
			get
			{
				return this._requestValues.PathInfo;
			}
		}

		// Token: 0x17000275 RID: 629
		public override string this[string field]
		{
			get
			{
				return this._requestValues[field];
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x00007B07 File Offset: 0x00005D07
		public override Uri Url
		{
			get
			{
				return this._requestValues.Url;
			}
		}

		// Token: 0x04000153 RID: 339
		private readonly UnvalidatedRequestValues _requestValues;
	}
}
