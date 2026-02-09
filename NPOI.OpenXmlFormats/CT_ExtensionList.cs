using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000556 RID: 1366
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_ExtensionList
	{
		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x0600363D RID: 13885 RVA: 0x00086003 File Offset: 0x00084203
		// (set) Token: 0x0600363E RID: 13886 RVA: 0x0008600B File Offset: 0x0008420B
		[XmlElement("ext")]
		public CT_Extension[] ext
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

		// Token: 0x0400227F RID: 8831
		private CT_Extension[] extField;
	}
}
