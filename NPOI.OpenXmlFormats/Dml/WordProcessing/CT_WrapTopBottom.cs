using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000192 RID: 402
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[Serializable]
	public class CT_WrapTopBottom
	{
		// Token: 0x06000F9D RID: 3997 RVA: 0x00022236 File Offset: 0x00020436
		public CT_WrapTopBottom()
		{
			this.effectExtentField = new CT_EffectExtent();
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x00022249 File Offset: 0x00020449
		// (set) Token: 0x06000F9F RID: 3999 RVA: 0x00022251 File Offset: 0x00020451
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

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x0002225A File Offset: 0x0002045A
		// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x00022262 File Offset: 0x00020462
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

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x0002226B File Offset: 0x0002046B
		// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x00022273 File Offset: 0x00020473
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

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0002227C File Offset: 0x0002047C
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x00022284 File Offset: 0x00020484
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

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x0002228D File Offset: 0x0002048D
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x00022295 File Offset: 0x00020495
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

		// Token: 0x040008A7 RID: 2215
		private CT_EffectExtent effectExtentField;

		// Token: 0x040008A8 RID: 2216
		private uint distTField;

		// Token: 0x040008A9 RID: 2217
		private bool distTFieldSpecified;

		// Token: 0x040008AA RID: 2218
		private uint distBField;

		// Token: 0x040008AB RID: 2219
		private bool distBFieldSpecified;
	}
}
