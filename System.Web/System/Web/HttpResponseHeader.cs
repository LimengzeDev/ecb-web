using System;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x020000B4 RID: 180
	[Serializable]
	internal class HttpResponseHeader
	{
		// Token: 0x06000BF5 RID: 3061 RVA: 0x0001F7BA File Offset: 0x0001D9BA
		internal HttpResponseHeader(int knownHeaderIndex, string value) : this(knownHeaderIndex, value, HttpRuntime.EnableHeaderChecking)
		{
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0001F7CC File Offset: 0x0001D9CC
		internal HttpResponseHeader(int knownHeaderIndex, string value, bool enableHeaderChecking)
		{
			this._unknownHeader = null;
			this._knownHeaderIndex = knownHeaderIndex;
			if (enableHeaderChecking)
			{
				string text;
				HttpEncoder.Current.HeaderNameValueEncode(this.Name, value, out text, out this._value);
				return;
			}
			this._value = value;
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0001F811 File Offset: 0x0001DA11
		internal HttpResponseHeader(string unknownHeader, string value) : this(unknownHeader, value, HttpRuntime.EnableHeaderChecking)
		{
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0001F820 File Offset: 0x0001DA20
		internal HttpResponseHeader(string unknownHeader, string value, bool enableHeaderChecking)
		{
			if (enableHeaderChecking)
			{
				HttpEncoder.Current.HeaderNameValueEncode(unknownHeader, value, out this._unknownHeader, out this._value);
				this._knownHeaderIndex = HttpWorkerRequest.GetKnownResponseHeaderIndex(this._unknownHeader);
				return;
			}
			this._unknownHeader = unknownHeader;
			this._knownHeaderIndex = HttpWorkerRequest.GetKnownResponseHeaderIndex(this._unknownHeader);
			this._value = value;
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0001F87F File Offset: 0x0001DA7F
		internal string Name
		{
			get
			{
				if (this._unknownHeader != null)
				{
					return this._unknownHeader;
				}
				return HttpWorkerRequest.GetKnownResponseHeaderName(this._knownHeaderIndex);
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x0001F89B File Offset: 0x0001DA9B
		internal string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0001F8A3 File Offset: 0x0001DAA3
		internal void Send(HttpWorkerRequest wr)
		{
			if (this._knownHeaderIndex >= 0)
			{
				wr.SendKnownResponseHeader(this._knownHeaderIndex, this._value);
				return;
			}
			wr.SendUnknownResponseHeader(this._unknownHeader, this._value);
		}

		// Token: 0x04000471 RID: 1137
		private string _unknownHeader;

		// Token: 0x04000472 RID: 1138
		private int _knownHeaderIndex;

		// Token: 0x04000473 RID: 1139
		private string _value;
	}
}
