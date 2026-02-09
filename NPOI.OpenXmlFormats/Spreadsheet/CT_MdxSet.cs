using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000540 RID: 1344
	public class CT_MdxSet
	{
		// Token: 0x0600357C RID: 13692 RVA: 0x000856A5 File Offset: 0x000838A5
		public CT_MdxSet()
		{
			this.nField = new List<CT_MetadataStringIndex>();
			this.cField = 0U;
			this.oField = ST_MdxSetOrder.u;
		}

		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x0600357D RID: 13693 RVA: 0x000856C6 File Offset: 0x000838C6
		// (set) Token: 0x0600357E RID: 13694 RVA: 0x000856CE File Offset: 0x000838CE
		public List<CT_MetadataStringIndex> n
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

		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x0600357F RID: 13695 RVA: 0x000856D7 File Offset: 0x000838D7
		// (set) Token: 0x06003580 RID: 13696 RVA: 0x000856DF File Offset: 0x000838DF
		public uint ns
		{
			get
			{
				return this.nsField;
			}
			set
			{
				this.nsField = value;
			}
		}

		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x06003581 RID: 13697 RVA: 0x000856E8 File Offset: 0x000838E8
		// (set) Token: 0x06003582 RID: 13698 RVA: 0x000856F0 File Offset: 0x000838F0
		[DefaultValue(typeof(uint), "0")]
		public uint c
		{
			get
			{
				return this.cField;
			}
			set
			{
				this.cField = value;
			}
		}

		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x06003583 RID: 13699 RVA: 0x000856F9 File Offset: 0x000838F9
		// (set) Token: 0x06003584 RID: 13700 RVA: 0x00085701 File Offset: 0x00083901
		[DefaultValue(ST_MdxSetOrder.u)]
		public ST_MdxSetOrder o
		{
			get
			{
				return this.oField;
			}
			set
			{
				this.oField = value;
			}
		}

		// Token: 0x040021DB RID: 8667
		private List<CT_MetadataStringIndex> nField;

		// Token: 0x040021DC RID: 8668
		private uint nsField;

		// Token: 0x040021DD RID: 8669
		private uint cField;

		// Token: 0x040021DE RID: 8670
		private ST_MdxSetOrder oField;
	}
}
