using System;

namespace System.Web.WebSockets
{
	// Token: 0x020001B8 RID: 440
	public sealed class AspNetWebSocketOptions
	{
		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060016AC RID: 5804 RVA: 0x00048041 File Offset: 0x00046241
		// (set) Token: 0x060016AD RID: 5805 RVA: 0x00048049 File Offset: 0x00046249
		public bool RequireSameOrigin { get; set; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060016AE RID: 5806 RVA: 0x00048052 File Offset: 0x00046252
		// (set) Token: 0x060016AF RID: 5807 RVA: 0x0004805A File Offset: 0x0004625A
		public string SubProtocol
		{
			get
			{
				return this._subProtocol;
			}
			set
			{
				if (value != null && !SubProtocolUtil.IsValidSubProtocolName(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._subProtocol = value;
			}
		}

		// Token: 0x040016BB RID: 5819
		private string _subProtocol;
	}
}
