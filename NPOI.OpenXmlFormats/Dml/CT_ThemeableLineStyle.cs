using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200012A RID: 298
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ThemeableLineStyle
	{
		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x00019D19 File Offset: 0x00017F19
		// (set) Token: 0x06000B5F RID: 2911 RVA: 0x00019D21 File Offset: 0x00017F21
		[XmlElement("lnRef", typeof(CT_StyleMatrixReference), Order = 0)]
		[XmlElement("ln", typeof(CT_LineProperties), Order = 0)]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x040005D4 RID: 1492
		private object itemField;
	}
}
