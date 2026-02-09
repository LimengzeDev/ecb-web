using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003FC RID: 1020
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_PolarAdjustHandle
	{
		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x0600278A RID: 10122 RVA: 0x0006AF98 File Offset: 0x00069198
		// (set) Token: 0x0600278B RID: 10123 RVA: 0x0006AFA0 File Offset: 0x000691A0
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

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x0600278C RID: 10124 RVA: 0x0006AFA9 File Offset: 0x000691A9
		// (set) Token: 0x0600278D RID: 10125 RVA: 0x0006AFB1 File Offset: 0x000691B1
		[XmlAttribute(DataType = "token")]
		public string gdRefR
		{
			get
			{
				return this.gdRefRField;
			}
			set
			{
				this.gdRefRField = value;
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x0600278E RID: 10126 RVA: 0x0006AFBA File Offset: 0x000691BA
		// (set) Token: 0x0600278F RID: 10127 RVA: 0x0006AFC2 File Offset: 0x000691C2
		[XmlAttribute]
		public string minR
		{
			get
			{
				return this.minRField;
			}
			set
			{
				this.minRField = value;
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06002790 RID: 10128 RVA: 0x0006AFCB File Offset: 0x000691CB
		// (set) Token: 0x06002791 RID: 10129 RVA: 0x0006AFD3 File Offset: 0x000691D3
		[XmlAttribute]
		public string maxR
		{
			get
			{
				return this.maxRField;
			}
			set
			{
				this.maxRField = value;
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06002792 RID: 10130 RVA: 0x0006AFDC File Offset: 0x000691DC
		// (set) Token: 0x06002793 RID: 10131 RVA: 0x0006AFE4 File Offset: 0x000691E4
		[XmlAttribute(DataType = "token")]
		public string gdRefAng
		{
			get
			{
				return this.gdRefAngField;
			}
			set
			{
				this.gdRefAngField = value;
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06002794 RID: 10132 RVA: 0x0006AFED File Offset: 0x000691ED
		// (set) Token: 0x06002795 RID: 10133 RVA: 0x0006AFF5 File Offset: 0x000691F5
		[XmlAttribute]
		public string minAng
		{
			get
			{
				return this.minAngField;
			}
			set
			{
				this.minAngField = value;
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06002796 RID: 10134 RVA: 0x0006AFFE File Offset: 0x000691FE
		// (set) Token: 0x06002797 RID: 10135 RVA: 0x0006B006 File Offset: 0x00069206
		[XmlAttribute]
		public string maxAng
		{
			get
			{
				return this.maxAngField;
			}
			set
			{
				this.maxAngField = value;
			}
		}

		// Token: 0x04001A22 RID: 6690
		private CT_AdjPoint2D posField;

		// Token: 0x04001A23 RID: 6691
		private string gdRefRField;

		// Token: 0x04001A24 RID: 6692
		private string minRField;

		// Token: 0x04001A25 RID: 6693
		private string maxRField;

		// Token: 0x04001A26 RID: 6694
		private string gdRefAngField;

		// Token: 0x04001A27 RID: 6695
		private string minAngField;

		// Token: 0x04001A28 RID: 6696
		private string maxAngField;
	}
}
