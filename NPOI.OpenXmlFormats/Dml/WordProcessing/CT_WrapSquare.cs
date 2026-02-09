using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x0200018D RID: 397
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[Serializable]
	public class CT_WrapSquare
	{
		// Token: 0x06000F65 RID: 3941 RVA: 0x00022030 File Offset: 0x00020230
		public CT_WrapSquare()
		{
			this.effectExtentField = new CT_EffectExtent();
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x00022043 File Offset: 0x00020243
		// (set) Token: 0x06000F67 RID: 3943 RVA: 0x0002204B File Offset: 0x0002024B
		[XmlElement(Order = 0)]
		public CT_EffectExtent effectExtent
		{
			get
			{
				return this.effectExtentField;
			}
			set
			{
				this.effectExtentField = value;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x00022054 File Offset: 0x00020254
		// (set) Token: 0x06000F69 RID: 3945 RVA: 0x0002205C File Offset: 0x0002025C
		[XmlAttribute]
		public ST_WrapText wrapText
		{
			get
			{
				return this.wrapTextField;
			}
			set
			{
				this.wrapTextField = value;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x00022065 File Offset: 0x00020265
		// (set) Token: 0x06000F6B RID: 3947 RVA: 0x0002206D File Offset: 0x0002026D
		[XmlAttribute]
		public uint distT
		{
			get
			{
				return this.distTField;
			}
			set
			{
				this.distTField = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x00022076 File Offset: 0x00020276
		// (set) Token: 0x06000F6D RID: 3949 RVA: 0x0002207E File Offset: 0x0002027E
		[XmlIgnore]
		public bool distTSpecified
		{
			get
			{
				return this.distTFieldSpecified;
			}
			set
			{
				this.distTFieldSpecified = value;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x00022087 File Offset: 0x00020287
		// (set) Token: 0x06000F6F RID: 3951 RVA: 0x0002208F File Offset: 0x0002028F
		[XmlAttribute]
		public uint distB
		{
			get
			{
				return this.distBField;
			}
			set
			{
				this.distBField = value;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x00022098 File Offset: 0x00020298
		// (set) Token: 0x06000F71 RID: 3953 RVA: 0x000220A0 File Offset: 0x000202A0
		[XmlIgnore]
		public bool distBSpecified
		{
			get
			{
				return this.distBFieldSpecified;
			}
			set
			{
				this.distBFieldSpecified = value;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06000F72 RID: 3954 RVA: 0x000220A9 File Offset: 0x000202A9
		// (set) Token: 0x06000F73 RID: 3955 RVA: 0x000220B1 File Offset: 0x000202B1
		[XmlAttribute]
		public uint distL
		{
			get
			{
				return this.distLField;
			}
			set
			{
				this.distLField = value;
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x000220BA File Offset: 0x000202BA
		// (set) Token: 0x06000F75 RID: 3957 RVA: 0x000220C2 File Offset: 0x000202C2
		[XmlIgnore]
		public bool distLSpecified
		{
			get
			{
				return this.distLFieldSpecified;
			}
			set
			{
				this.distLFieldSpecified = value;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x000220CB File Offset: 0x000202CB
		// (set) Token: 0x06000F77 RID: 3959 RVA: 0x000220D3 File Offset: 0x000202D3
		[XmlAttribute]
		public uint distR
		{
			get
			{
				return this.distRField;
			}
			set
			{
				this.distRField = value;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x000220DC File Offset: 0x000202DC
		// (set) Token: 0x06000F79 RID: 3961 RVA: 0x000220E4 File Offset: 0x000202E4
		[XmlIgnore]
		public bool distRSpecified
		{
			get
			{
				return this.distRFieldSpecified;
			}
			set
			{
				this.distRFieldSpecified = value;
			}
		}

		// Token: 0x04000888 RID: 2184
		private CT_EffectExtent effectExtentField;

		// Token: 0x04000889 RID: 2185
		private ST_WrapText wrapTextField;

		// Token: 0x0400088A RID: 2186
		private uint distTField;

		// Token: 0x0400088B RID: 2187
		private bool distTFieldSpecified;

		// Token: 0x0400088C RID: 2188
		private uint distBField;

		// Token: 0x0400088D RID: 2189
		private bool distBFieldSpecified;

		// Token: 0x0400088E RID: 2190
		private uint distLField;

		// Token: 0x0400088F RID: 2191
		private bool distLFieldSpecified;

		// Token: 0x04000890 RID: 2192
		private uint distRField;

		// Token: 0x04000891 RID: 2193
		private bool distRFieldSpecified;
	}
}
