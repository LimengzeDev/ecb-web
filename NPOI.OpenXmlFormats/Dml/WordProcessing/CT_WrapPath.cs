using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000190 RID: 400
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[Serializable]
	public class CT_WrapPath
	{
		// Token: 0x06000F87 RID: 3975 RVA: 0x00022166 File Offset: 0x00020366
		public CT_WrapPath()
		{
			this.lineToField = new List<CT_Point2D>();
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x00022179 File Offset: 0x00020379
		// (set) Token: 0x06000F89 RID: 3977 RVA: 0x00022181 File Offset: 0x00020381
		[XmlElement(Order = 0)]
		public CT_Point2D start
		{
			get
			{
				return this.startField;
			}
			set
			{
				this.startField = value;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06000F8A RID: 3978 RVA: 0x0002218A File Offset: 0x0002038A
		// (set) Token: 0x06000F8B RID: 3979 RVA: 0x00022192 File Offset: 0x00020392
		[XmlElement("lineTo", Order = 1)]
		public List<CT_Point2D> lineTo
		{
			get
			{
				return this.lineToField;
			}
			set
			{
				this.lineToField = value;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06000F8C RID: 3980 RVA: 0x0002219B File Offset: 0x0002039B
		// (set) Token: 0x06000F8D RID: 3981 RVA: 0x000221A3 File Offset: 0x000203A3
		[XmlAttribute]
		public bool edited
		{
			get
			{
				return this.editedField;
			}
			set
			{
				this.editedField = value;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x000221AC File Offset: 0x000203AC
		// (set) Token: 0x06000F8F RID: 3983 RVA: 0x000221B4 File Offset: 0x000203B4
		[XmlIgnore]
		public bool editedSpecified
		{
			get
			{
				return this.editedFieldSpecified;
			}
			set
			{
				this.editedFieldSpecified = value;
			}
		}

		// Token: 0x0400089D RID: 2205
		private CT_Point2D startField;

		// Token: 0x0400089E RID: 2206
		private List<CT_Point2D> lineToField;

		// Token: 0x0400089F RID: 2207
		private bool editedField;

		// Token: 0x040008A0 RID: 2208
		private bool editedFieldSpecified;
	}
}
