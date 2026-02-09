using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200056D RID: 1389
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DeletedField
	{
		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06003742 RID: 14146 RVA: 0x00086B03 File Offset: 0x00084D03
		// (set) Token: 0x06003743 RID: 14147 RVA: 0x00086B0B File Offset: 0x00084D0B
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x04002318 RID: 8984
		private string nameField;
	}
}
