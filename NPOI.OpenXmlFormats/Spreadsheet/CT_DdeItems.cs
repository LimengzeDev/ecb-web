using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000588 RID: 1416
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DdeItems
	{
		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x06003819 RID: 14361 RVA: 0x0008810C File Offset: 0x0008630C
		// (set) Token: 0x0600381A RID: 14362 RVA: 0x00088114 File Offset: 0x00086314
		[XmlElement("ddeItem")]
		public CT_DdeItem[] ddeItem
		{
			get
			{
				return this.ddeItemField;
			}
			set
			{
				this.ddeItemField = value;
			}
		}

		// Token: 0x04002374 RID: 9076
		private CT_DdeItem[] ddeItemField;
	}
}
