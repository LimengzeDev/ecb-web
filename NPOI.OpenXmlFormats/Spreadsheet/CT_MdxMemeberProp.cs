using System;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200053F RID: 1343
	public class CT_MdxMemeberProp
	{
		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x06003577 RID: 13687 RVA: 0x0008567B File Offset: 0x0008387B
		// (set) Token: 0x06003578 RID: 13688 RVA: 0x00085683 File Offset: 0x00083883
		public uint n
		{
			get
			{
				return this.nField;
			}
			set
			{
				this.nField = value;
			}
		}

		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x06003579 RID: 13689 RVA: 0x0008568C File Offset: 0x0008388C
		// (set) Token: 0x0600357A RID: 13690 RVA: 0x00085694 File Offset: 0x00083894
		public uint np
		{
			get
			{
				return this.npField;
			}
			set
			{
				this.npField = value;
			}
		}

		// Token: 0x040021D9 RID: 8665
		private uint nField;

		// Token: 0x040021DA RID: 8666
		private uint npField;
	}
}
