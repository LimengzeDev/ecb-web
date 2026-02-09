using System;
using System.Collections;

namespace System.Web
{
	// Token: 0x020000AA RID: 170
	internal class HttpRawResponse
	{
		// Token: 0x06000A71 RID: 2673 RVA: 0x00018064 File Offset: 0x00016264
		internal HttpRawResponse(int statusCode, string statusDescription, ArrayList headers, ArrayList buffers, bool hasSubstBlocks)
		{
			this._statusCode = statusCode;
			this._statusDescr = statusDescription;
			this._headers = headers;
			this._buffers = buffers;
			this._hasSubstBlocks = hasSubstBlocks;
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00018091 File Offset: 0x00016291
		internal int StatusCode
		{
			get
			{
				return this._statusCode;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00018099 File Offset: 0x00016299
		internal string StatusDescription
		{
			get
			{
				return this._statusDescr;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x000180A1 File Offset: 0x000162A1
		internal ArrayList Headers
		{
			get
			{
				return this._headers;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x000180A9 File Offset: 0x000162A9
		internal ArrayList Buffers
		{
			get
			{
				return this._buffers;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x000180B1 File Offset: 0x000162B1
		internal bool HasSubstBlocks
		{
			get
			{
				return this._hasSubstBlocks;
			}
		}

		// Token: 0x040003CB RID: 971
		private int _statusCode;

		// Token: 0x040003CC RID: 972
		private string _statusDescr;

		// Token: 0x040003CD RID: 973
		private ArrayList _headers;

		// Token: 0x040003CE RID: 974
		private ArrayList _buffers;

		// Token: 0x040003CF RID: 975
		private bool _hasSubstBlocks;
	}
}
