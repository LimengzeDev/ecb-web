using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200053B RID: 1339
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FutureMetadataBlock
	{
		// Token: 0x06003564 RID: 13668 RVA: 0x000855B3 File Offset: 0x000837B3
		public CT_FutureMetadataBlock()
		{
			this.extLstField = new CT_ExtensionList();
		}

		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x06003565 RID: 13669 RVA: 0x000855C6 File Offset: 0x000837C6
		// (set) Token: 0x06003566 RID: 13670 RVA: 0x000855CE File Offset: 0x000837CE
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x040021CA RID: 8650
		private CT_ExtensionList extLstField;
	}
}
