using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004D4 RID: 1236
	public class CT_Users
	{
		// Token: 0x06003058 RID: 12376 RVA: 0x0007A306 File Offset: 0x00078506
		public CT_Users()
		{
			this.userInfoField = new List<CT_SharedUser>();
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x06003059 RID: 12377 RVA: 0x0007A319 File Offset: 0x00078519
		// (set) Token: 0x0600305A RID: 12378 RVA: 0x0007A321 File Offset: 0x00078521
		public List<CT_SharedUser> userInfo
		{
			get
			{
				return this.userInfoField;
			}
			set
			{
				this.userInfoField = value;
			}
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x0007A32A File Offset: 0x0007852A
		// (set) Token: 0x0600305C RID: 12380 RVA: 0x0007A332 File Offset: 0x00078532
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x0600305D RID: 12381 RVA: 0x0007A33B File Offset: 0x0007853B
		// (set) Token: 0x0600305E RID: 12382 RVA: 0x0007A343 File Offset: 0x00078543
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x04001F2C RID: 7980
		private List<CT_SharedUser> userInfoField;

		// Token: 0x04001F2D RID: 7981
		private uint countField;

		// Token: 0x04001F2E RID: 7982
		private bool countFieldSpecified;
	}
}
