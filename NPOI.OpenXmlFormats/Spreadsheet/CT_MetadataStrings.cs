using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000547 RID: 1351
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_MetadataStrings
	{
		// Token: 0x060035B1 RID: 13745 RVA: 0x000858C5 File Offset: 0x00083AC5
		public CT_MetadataStrings()
		{
			this.sField = new List<CT_XStringElement>();
			this.countField = 0U;
		}

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x060035B2 RID: 13746 RVA: 0x000858DF File Offset: 0x00083ADF
		// (set) Token: 0x060035B3 RID: 13747 RVA: 0x000858E7 File Offset: 0x00083AE7
		public List<CT_XStringElement> s
		{
			get
			{
				return this.sField;
			}
			set
			{
				this.sField = value;
			}
		}

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x060035B4 RID: 13748 RVA: 0x000858F0 File Offset: 0x00083AF0
		// (set) Token: 0x060035B5 RID: 13749 RVA: 0x000858F8 File Offset: 0x00083AF8
		[DefaultValue(typeof(uint), "0")]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x04002203 RID: 8707
		private List<CT_XStringElement> sField;

		// Token: 0x04002204 RID: 8708
		private uint countField;
	}
}
