using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000114 RID: 276
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_QuickTimeFile
	{
		// Token: 0x06000A45 RID: 2629 RVA: 0x000185D9 File Offset: 0x000167D9
		public CT_QuickTimeFile()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x000185EC File Offset: 0x000167EC
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x000185F4 File Offset: 0x000167F4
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

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x000185FD File Offset: 0x000167FD
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x00018605 File Offset: 0x00016805
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string link
		{
			get
			{
				return this.linkField;
			}
			set
			{
				this.linkField = value;
			}
		}

		// Token: 0x04000567 RID: 1383
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000568 RID: 1384
		private string linkField;
	}
}
