using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000191 RID: 401
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[Serializable]
	public class CT_WrapTight
	{
		// Token: 0x06000F90 RID: 3984 RVA: 0x000221BD File Offset: 0x000203BD
		public CT_WrapTight()
		{
			this.wrapPolygonField = new CT_WrapPath();
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x000221D0 File Offset: 0x000203D0
		// (set) Token: 0x06000F92 RID: 3986 RVA: 0x000221D8 File Offset: 0x000203D8
		[XmlElement(Order = 0)]
		public CT_WrapPath wrapPolygon
		{
			get
			{
				return this.wrapPolygonField;
			}
			set
			{
				this.wrapPolygonField = value;
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x000221E1 File Offset: 0x000203E1
		// (set) Token: 0x06000F94 RID: 3988 RVA: 0x000221E9 File Offset: 0x000203E9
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

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x000221F2 File Offset: 0x000203F2
		// (set) Token: 0x06000F96 RID: 3990 RVA: 0x000221FA File Offset: 0x000203FA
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

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x00022203 File Offset: 0x00020403
		// (set) Token: 0x06000F98 RID: 3992 RVA: 0x0002220B File Offset: 0x0002040B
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

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x00022214 File Offset: 0x00020414
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x0002221C File Offset: 0x0002041C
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

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x00022225 File Offset: 0x00020425
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x0002222D File Offset: 0x0002042D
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

		// Token: 0x040008A1 RID: 2209
		private CT_WrapPath wrapPolygonField;

		// Token: 0x040008A2 RID: 2210
		private ST_WrapText wrapTextField;

		// Token: 0x040008A3 RID: 2211
		private uint distLField;

		// Token: 0x040008A4 RID: 2212
		private bool distLFieldSpecified;

		// Token: 0x040008A5 RID: 2213
		private uint distRField;

		// Token: 0x040008A6 RID: 2214
		private bool distRFieldSpecified;
	}
}
