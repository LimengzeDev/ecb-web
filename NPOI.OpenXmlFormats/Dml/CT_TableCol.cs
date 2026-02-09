using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000124 RID: 292
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TableCol
	{
		// Token: 0x06000B0A RID: 2826 RVA: 0x0001998D File Offset: 0x00017B8D
		public CT_TableCol()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x000199A0 File Offset: 0x00017BA0
		// (set) Token: 0x06000B0C RID: 2828 RVA: 0x000199A8 File Offset: 0x00017BA8
		[XmlElement(Order = 0)]
		public CT_OfficeArtExtensionList extLst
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

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x000199B1 File Offset: 0x00017BB1
		// (set) Token: 0x06000B0E RID: 2830 RVA: 0x000199B9 File Offset: 0x00017BB9
		[XmlAttribute]
		public long w
		{
			get
			{
				return this.wField;
			}
			set
			{
				this.wField = value;
			}
		}

		// Token: 0x040005AD RID: 1453
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040005AE RID: 1454
		private long wField;
	}
}
