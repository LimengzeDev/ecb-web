using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000548 RID: 1352
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_MetadataBlock
	{
		// Token: 0x060035B6 RID: 13750 RVA: 0x00085901 File Offset: 0x00083B01
		public CT_MetadataBlock()
		{
			this.rcField = new List<CT_MetadataRecord>();
		}

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x060035B7 RID: 13751 RVA: 0x00085914 File Offset: 0x00083B14
		// (set) Token: 0x060035B8 RID: 13752 RVA: 0x0008591C File Offset: 0x00083B1C
		public List<CT_MetadataRecord> rc
		{
			get
			{
				return this.rcField;
			}
			set
			{
				this.rcField = value;
			}
		}

		// Token: 0x04002205 RID: 8709
		private List<CT_MetadataRecord> rcField;
	}
}
