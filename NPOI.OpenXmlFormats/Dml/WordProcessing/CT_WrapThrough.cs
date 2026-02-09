using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x0200018F RID: 399
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[Serializable]
	public class CT_WrapThrough
	{
		// Token: 0x06000F7A RID: 3962 RVA: 0x000220ED File Offset: 0x000202ED
		public CT_WrapThrough()
		{
			this.wrapPolygonField = new CT_WrapPath();
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x00022100 File Offset: 0x00020300
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x00022108 File Offset: 0x00020308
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

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x00022111 File Offset: 0x00020311
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x00022119 File Offset: 0x00020319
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

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x00022122 File Offset: 0x00020322
		// (set) Token: 0x06000F80 RID: 3968 RVA: 0x0002212A File Offset: 0x0002032A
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

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x00022133 File Offset: 0x00020333
		// (set) Token: 0x06000F82 RID: 3970 RVA: 0x0002213B File Offset: 0x0002033B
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

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x00022144 File Offset: 0x00020344
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x0002214C File Offset: 0x0002034C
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

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x00022155 File Offset: 0x00020355
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x0002215D File Offset: 0x0002035D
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

		// Token: 0x04000897 RID: 2199
		private CT_WrapPath wrapPolygonField;

		// Token: 0x04000898 RID: 2200
		private ST_WrapText wrapTextField;

		// Token: 0x04000899 RID: 2201
		private uint distLField;

		// Token: 0x0400089A RID: 2202
		private bool distLFieldSpecified;

		// Token: 0x0400089B RID: 2203
		private uint distRField;

		// Token: 0x0400089C RID: 2204
		private bool distRFieldSpecified;
	}
}
