using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002F9 RID: 761
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FramesetSplitbar
	{
		// Token: 0x0600208B RID: 8331 RVA: 0x00051738 File Offset: 0x0004F938
		public CT_FramesetSplitbar()
		{
			this.flatBordersField = new CT_OnOff();
			this.noBorderField = new CT_OnOff();
			this.colorField = new CT_Color();
			this.wField = new CT_TwipsMeasure();
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x0600208C RID: 8332 RVA: 0x0005176C File Offset: 0x0004F96C
		// (set) Token: 0x0600208D RID: 8333 RVA: 0x00051774 File Offset: 0x0004F974
		[XmlElement(Order = 0)]
		public CT_TwipsMeasure w
		{
			get
			{
				return this.wField;
			}
			set
			{
				this.wField = value;
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x0005177D File Offset: 0x0004F97D
		// (set) Token: 0x0600208F RID: 8335 RVA: 0x00051785 File Offset: 0x0004F985
		[XmlElement(Order = 1)]
		public CT_Color color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x0005178E File Offset: 0x0004F98E
		// (set) Token: 0x06002091 RID: 8337 RVA: 0x00051796 File Offset: 0x0004F996
		[XmlElement(Order = 2)]
		public CT_OnOff noBorder
		{
			get
			{
				return this.noBorderField;
			}
			set
			{
				this.noBorderField = value;
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x0005179F File Offset: 0x0004F99F
		// (set) Token: 0x06002093 RID: 8339 RVA: 0x000517A7 File Offset: 0x0004F9A7
		[XmlElement(Order = 3)]
		public CT_OnOff flatBorders
		{
			get
			{
				return this.flatBordersField;
			}
			set
			{
				this.flatBordersField = value;
			}
		}

		// Token: 0x040011B2 RID: 4530
		private CT_TwipsMeasure wField;

		// Token: 0x040011B3 RID: 4531
		private CT_Color colorField;

		// Token: 0x040011B4 RID: 4532
		private CT_OnOff noBorderField;

		// Token: 0x040011B5 RID: 4533
		private CT_OnOff flatBordersField;
	}
}
