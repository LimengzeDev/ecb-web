using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000537 RID: 1335
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_MetadataTypes
	{
		// Token: 0x0600351C RID: 13596 RVA: 0x0008526B File Offset: 0x0008346B
		public CT_MetadataTypes()
		{
			this.metadataTypeField = new List<CT_MetadataType>();
			this.countField = 0U;
		}

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x0600351D RID: 13597 RVA: 0x00085285 File Offset: 0x00083485
		// (set) Token: 0x0600351E RID: 13598 RVA: 0x0008528D File Offset: 0x0008348D
		[XmlElement("metadataType")]
		public List<CT_MetadataType> metadataType
		{
			get
			{
				return this.metadataTypeField;
			}
			set
			{
				this.metadataTypeField = value;
			}
		}

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x0600351F RID: 13599 RVA: 0x00085296 File Offset: 0x00083496
		// (set) Token: 0x06003520 RID: 13600 RVA: 0x0008529E File Offset: 0x0008349E
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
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

		// Token: 0x040021A8 RID: 8616
		private List<CT_MetadataType> metadataTypeField;

		// Token: 0x040021A9 RID: 8617
		private uint countField;
	}
}
