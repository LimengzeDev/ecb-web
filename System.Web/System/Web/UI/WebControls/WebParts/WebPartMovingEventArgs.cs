using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005A8 RID: 1448
	public class WebPartMovingEventArgs : WebPartCancelEventArgs
	{
		// Token: 0x06004957 RID: 18775 RVA: 0x000F3E12 File Offset: 0x000F2012
		public WebPartMovingEventArgs(WebPart webPart, WebPartZoneBase zone, int zoneIndex) : base(webPart)
		{
			this._zone = zone;
			this._zoneIndex = zoneIndex;
		}

		// Token: 0x17001587 RID: 5511
		// (get) Token: 0x06004958 RID: 18776 RVA: 0x000F3E29 File Offset: 0x000F2029
		// (set) Token: 0x06004959 RID: 18777 RVA: 0x000F3E31 File Offset: 0x000F2031
		public WebPartZoneBase Zone
		{
			get
			{
				return this._zone;
			}
			set
			{
				this._zone = value;
			}
		}

		// Token: 0x17001588 RID: 5512
		// (get) Token: 0x0600495A RID: 18778 RVA: 0x000F3E3A File Offset: 0x000F203A
		// (set) Token: 0x0600495B RID: 18779 RVA: 0x000F3E42 File Offset: 0x000F2042
		public int ZoneIndex
		{
			get
			{
				return this._zoneIndex;
			}
			set
			{
				this._zoneIndex = value;
			}
		}

		// Token: 0x04002799 RID: 10137
		private WebPartZoneBase _zone;

		// Token: 0x0400279A RID: 10138
		private int _zoneIndex;
	}
}
