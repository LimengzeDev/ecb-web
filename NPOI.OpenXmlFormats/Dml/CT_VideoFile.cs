using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000113 RID: 275
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_VideoFile
	{
		// Token: 0x06000A40 RID: 2624 RVA: 0x000185A4 File Offset: 0x000167A4
		public CT_VideoFile()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x000185B7 File Offset: 0x000167B7
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x000185BF File Offset: 0x000167BF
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

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x000185C8 File Offset: 0x000167C8
		// (set) Token: 0x06000A44 RID: 2628 RVA: 0x000185D0 File Offset: 0x000167D0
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

		// Token: 0x04000565 RID: 1381
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000566 RID: 1382
		private string linkField;
	}
}
