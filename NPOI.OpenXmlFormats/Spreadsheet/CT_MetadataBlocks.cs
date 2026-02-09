using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200053A RID: 1338
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_MetadataBlocks
	{
		// Token: 0x0600355F RID: 13663 RVA: 0x00085577 File Offset: 0x00083777
		public CT_MetadataBlocks()
		{
			this.bkField = new List<CT_MetadataRecord>();
			this.countField = 0U;
		}

		// Token: 0x170013A1 RID: 5025
		// (get) Token: 0x06003560 RID: 13664 RVA: 0x00085591 File Offset: 0x00083791
		// (set) Token: 0x06003561 RID: 13665 RVA: 0x00085599 File Offset: 0x00083799
		[XmlArrayItem("rc", typeof(CT_MetadataRecord), IsNullable = false)]
		[XmlArray(Order = 0)]
		public List<CT_MetadataRecord> bk
		{
			get
			{
				return this.bkField;
			}
			set
			{
				this.bkField = value;
			}
		}

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x06003562 RID: 13666 RVA: 0x000855A2 File Offset: 0x000837A2
		// (set) Token: 0x06003563 RID: 13667 RVA: 0x000855AA File Offset: 0x000837AA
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

		// Token: 0x040021C8 RID: 8648
		private List<CT_MetadataRecord> bkField;

		// Token: 0x040021C9 RID: 8649
		private uint countField;
	}
}
