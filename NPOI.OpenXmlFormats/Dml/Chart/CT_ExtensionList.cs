using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000FF RID: 255
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ExtensionList
	{
		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x00017934 File Offset: 0x00015B34
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x0001793C File Offset: 0x00015B3C
		[XmlElement("ext", Order = 0)]
		public List<CT_Extension> ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x04000528 RID: 1320
		private List<CT_Extension> extField;
	}
}
