using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000132 RID: 306
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot("tblStyleLst", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = false)]
	[Serializable]
	public class CT_TableStyleList
	{
		// Token: 0x06000BC5 RID: 3013 RVA: 0x0001A211 File Offset: 0x00018411
		public CT_TableStyleList()
		{
			this.tblStyleField = new List<CT_TableStyle>();
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x0001A224 File Offset: 0x00018424
		// (set) Token: 0x06000BC7 RID: 3015 RVA: 0x0001A22C File Offset: 0x0001842C
		[XmlElement("tblStyle", Order = 0)]
		public List<CT_TableStyle> tblStyle
		{
			get
			{
				return this.tblStyleField;
			}
			set
			{
				this.tblStyleField = value;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x0001A235 File Offset: 0x00018435
		// (set) Token: 0x06000BC9 RID: 3017 RVA: 0x0001A23D File Offset: 0x0001843D
		[XmlAttribute(DataType = "token")]
		public string def
		{
			get
			{
				return this.defField;
			}
			set
			{
				this.defField = value;
			}
		}

		// Token: 0x04000608 RID: 1544
		private List<CT_TableStyle> tblStyleField;

		// Token: 0x04000609 RID: 1545
		private string defField;
	}
}
