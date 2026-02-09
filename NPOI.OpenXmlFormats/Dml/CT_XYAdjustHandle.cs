using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003FB RID: 1019
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_XYAdjustHandle
	{
		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x0600277B RID: 10107 RVA: 0x0006AF19 File Offset: 0x00069119
		// (set) Token: 0x0600277C RID: 10108 RVA: 0x0006AF21 File Offset: 0x00069121
		[XmlElement(Order = 0)]
		public CT_AdjPoint2D pos
		{
			get
			{
				return this.posField;
			}
			set
			{
				this.posField = value;
			}
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x0600277D RID: 10109 RVA: 0x0006AF2A File Offset: 0x0006912A
		// (set) Token: 0x0600277E RID: 10110 RVA: 0x0006AF32 File Offset: 0x00069132
		[XmlAttribute(DataType = "token")]
		public string gdRefX
		{
			get
			{
				return this.gdRefXField;
			}
			set
			{
				this.gdRefXField = value;
			}
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x0600277F RID: 10111 RVA: 0x0006AF3B File Offset: 0x0006913B
		// (set) Token: 0x06002780 RID: 10112 RVA: 0x0006AF43 File Offset: 0x00069143
		[XmlAttribute]
		public string minX
		{
			get
			{
				return this.minXField;
			}
			set
			{
				this.minXField = value;
			}
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06002781 RID: 10113 RVA: 0x0006AF4C File Offset: 0x0006914C
		// (set) Token: 0x06002782 RID: 10114 RVA: 0x0006AF54 File Offset: 0x00069154
		[XmlAttribute]
		public string maxX
		{
			get
			{
				return this.maxXField;
			}
			set
			{
				this.maxXField = value;
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06002783 RID: 10115 RVA: 0x0006AF5D File Offset: 0x0006915D
		// (set) Token: 0x06002784 RID: 10116 RVA: 0x0006AF65 File Offset: 0x00069165
		[XmlAttribute(DataType = "token")]
		public string gdRefY
		{
			get
			{
				return this.gdRefYField;
			}
			set
			{
				this.gdRefYField = value;
			}
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06002785 RID: 10117 RVA: 0x0006AF6E File Offset: 0x0006916E
		// (set) Token: 0x06002786 RID: 10118 RVA: 0x0006AF76 File Offset: 0x00069176
		[XmlAttribute]
		public string minY
		{
			get
			{
				return this.minYField;
			}
			set
			{
				this.minYField = value;
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06002787 RID: 10119 RVA: 0x0006AF7F File Offset: 0x0006917F
		// (set) Token: 0x06002788 RID: 10120 RVA: 0x0006AF87 File Offset: 0x00069187
		[XmlAttribute]
		public string maxY
		{
			get
			{
				return this.maxYField;
			}
			set
			{
				this.maxYField = value;
			}
		}

		// Token: 0x04001A1B RID: 6683
		private CT_AdjPoint2D posField;

		// Token: 0x04001A1C RID: 6684
		private string gdRefXField;

		// Token: 0x04001A1D RID: 6685
		private string minXField;

		// Token: 0x04001A1E RID: 6686
		private string maxXField;

		// Token: 0x04001A1F RID: 6687
		private string gdRefYField;

		// Token: 0x04001A20 RID: 6688
		private string minYField;

		// Token: 0x04001A21 RID: 6689
		private string maxYField;
	}
}
