using System;
using System.Collections.Generic;

namespace com.igetui.api.openservice.igetui
{
	// Token: 0x0200003F RID: 63
	public class AppMessage : Message
	{
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0000C199 File Offset: 0x0000A399
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x0000C1A1 File Offset: 0x0000A3A1
		public List<string> TagList
		{
			get
			{
				return this.tagList;
			}
			set
			{
				this.tagList = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0000C1AA File Offset: 0x0000A3AA
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x0000C1B2 File Offset: 0x0000A3B2
		public List<string> AppIdList
		{
			get
			{
				return this.appIdList;
			}
			set
			{
				this.appIdList = value;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0000C1BB File Offset: 0x0000A3BB
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x0000C1C3 File Offset: 0x0000A3C3
		public List<string> PhoneTypeList
		{
			get
			{
				return this.phoneTypeList;
			}
			set
			{
				this.phoneTypeList = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0000C1CC File Offset: 0x0000A3CC
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
		public List<string> ProvinceList
		{
			get
			{
				return this.provinceList;
			}
			set
			{
				this.provinceList = value;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0000C1DD File Offset: 0x0000A3DD
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x0000C1E5 File Offset: 0x0000A3E5
		public int Speed
		{
			get
			{
				return this.speed;
			}
			set
			{
				this.speed = value;
			}
		}

		// Token: 0x040002E1 RID: 737
		private List<string> appIdList;

		// Token: 0x040002E2 RID: 738
		private List<string> phoneTypeList = new List<string>();

		// Token: 0x040002E3 RID: 739
		private List<string> provinceList = new List<string>();

		// Token: 0x040002E4 RID: 740
		private List<string> tagList = new List<string>();

		// Token: 0x040002E5 RID: 741
		private int speed;
	}
}
