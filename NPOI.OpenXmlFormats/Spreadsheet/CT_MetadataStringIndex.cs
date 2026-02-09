using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000541 RID: 1345
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_MetadataStringIndex
	{
		// Token: 0x06003585 RID: 13701 RVA: 0x0008570A File Offset: 0x0008390A
		public CT_MetadataStringIndex()
		{
			this.sField = false;
		}

		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x06003586 RID: 13702 RVA: 0x00085719 File Offset: 0x00083919
		// (set) Token: 0x06003587 RID: 13703 RVA: 0x00085721 File Offset: 0x00083921
		public uint x
		{
			get
			{
				return this.xField;
			}
			set
			{
				this.xField = value;
			}
		}

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x06003588 RID: 13704 RVA: 0x0008572A File Offset: 0x0008392A
		// (set) Token: 0x06003589 RID: 13705 RVA: 0x00085732 File Offset: 0x00083932
		[DefaultValue(false)]
		public bool s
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

		// Token: 0x040021DF RID: 8671
		private uint xField;

		// Token: 0x040021E0 RID: 8672
		private bool sField;
	}
}
