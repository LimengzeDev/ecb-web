using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000578 RID: 1400
	public class WebPartAddingEventArgs : WebPartCancelEventArgs
	{
		// Token: 0x06004730 RID: 18224 RVA: 0x000EA632 File Offset: 0x000E8832
		public WebPartAddingEventArgs(WebPart webPart, WebPartZoneBase zone, int zoneIndex) : base(webPart)
		{
			this._zone = zone;
			this._zoneIndex = zoneIndex;
		}

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x06004731 RID: 18225 RVA: 0x000EA649 File Offset: 0x000E8849
		// (set) Token: 0x06004732 RID: 18226 RVA: 0x000EA651 File Offset: 0x000E8851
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

		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x06004733 RID: 18227 RVA: 0x000EA65A File Offset: 0x000E885A
		// (set) Token: 0x06004734 RID: 18228 RVA: 0x000EA662 File Offset: 0x000E8862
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

		// Token: 0x040026E0 RID: 9952
		private WebPartZoneBase _zone;

		// Token: 0x040026E1 RID: 9953
		private int _zoneIndex;
	}
}
