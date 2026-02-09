using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200052D RID: 1325
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SmartTags
	{
		// Token: 0x060034E1 RID: 13537 RVA: 0x0008477B File Offset: 0x0008297B
		public CT_SmartTags()
		{
			this.cellSmartTagsField = new List<CT_CellSmartTags>();
		}

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x060034E2 RID: 13538 RVA: 0x0008478E File Offset: 0x0008298E
		// (set) Token: 0x060034E3 RID: 13539 RVA: 0x00084796 File Offset: 0x00082996
		public List<CT_CellSmartTags> cellSmartTags
		{
			get
			{
				return this.cellSmartTagsField;
			}
			set
			{
				this.cellSmartTagsField = value;
			}
		}

		// Token: 0x04002198 RID: 8600
		private List<CT_CellSmartTags> cellSmartTagsField;
	}
}
