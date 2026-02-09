using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200054D RID: 1357
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot("singleXmlCells", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SingleXmlCells
	{
		// Token: 0x060035C6 RID: 13766 RVA: 0x00085B61 File Offset: 0x00083D61
		public CT_SingleXmlCells()
		{
			this.singleXmlCellField = new List<CT_SingleXmlCell>();
		}

		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x060035C7 RID: 13767 RVA: 0x00085B74 File Offset: 0x00083D74
		// (set) Token: 0x060035C8 RID: 13768 RVA: 0x00085B7C File Offset: 0x00083D7C
		[XmlElement]
		public List<CT_SingleXmlCell> singleXmlCell
		{
			get
			{
				return this.singleXmlCellField;
			}
			set
			{
				this.singleXmlCellField = value;
			}
		}

		// Token: 0x04002248 RID: 8776
		private List<CT_SingleXmlCell> singleXmlCellField;
	}
}
