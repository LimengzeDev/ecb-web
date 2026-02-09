using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000470 RID: 1136
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_ColorMappingOverride
	{
		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x06002CD3 RID: 11475 RVA: 0x000760E0 File Offset: 0x000742E0
		// (set) Token: 0x06002CD4 RID: 11476 RVA: 0x000760E8 File Offset: 0x000742E8
		[XmlElement("masterClrMapping", typeof(CT_EmptyElement), Order = 0)]
		[XmlElement("overrideClrMapping", typeof(CT_ColorMapping), Order = 0)]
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

		// Token: 0x04001CA4 RID: 7332
		private object itemField;
	}
}
