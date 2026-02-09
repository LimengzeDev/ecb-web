using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000558 RID: 1368
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_XStringElement
	{
		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x06003645 RID: 13893 RVA: 0x000860A9 File Offset: 0x000842A9
		// (set) Token: 0x06003646 RID: 13894 RVA: 0x000860B1 File Offset: 0x000842B1
		[XmlAttribute]
		public string v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x04002281 RID: 8833
		private string vField;
	}
}
