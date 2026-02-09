using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000BF RID: 191
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_BuiltInUnit
	{
		// Token: 0x06000732 RID: 1842 RVA: 0x00010D6E File Offset: 0x0000EF6E
		public CT_BuiltInUnit()
		{
			this.valField = ST_BuiltInUnit.thousands;
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x00010D7D File Offset: 0x0000EF7D
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x00010D85 File Offset: 0x0000EF85
		[DefaultValue(ST_BuiltInUnit.thousands)]
		[XmlAttribute]
		public ST_BuiltInUnit val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x04000405 RID: 1029
		private ST_BuiltInUnit valField;
	}
}
