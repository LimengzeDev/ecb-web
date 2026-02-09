using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000589 RID: 1417
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_OleItems
	{
		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x0600381C RID: 14364 RVA: 0x00088125 File Offset: 0x00086325
		// (set) Token: 0x0600381D RID: 14365 RVA: 0x0008812D File Offset: 0x0008632D
		[XmlElement("oleItem")]
		public CT_OleItem[] oleItem
		{
			get
			{
				return this.oleItemField;
			}
			set
			{
				this.oleItemField = value;
			}
		}

		// Token: 0x04002375 RID: 9077
		private CT_OleItem[] oleItemField;
	}
}
