using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000112 RID: 274
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_AudioFile
	{
		// Token: 0x06000A3B RID: 2619 RVA: 0x0001856F File Offset: 0x0001676F
		public CT_AudioFile()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00018582 File Offset: 0x00016782
		// (set) Token: 0x06000A3D RID: 2621 RVA: 0x0001858A File Offset: 0x0001678A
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

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x00018593 File Offset: 0x00016793
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x0001859B File Offset: 0x0001679B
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

		// Token: 0x04000563 RID: 1379
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000564 RID: 1380
		private string linkField;
	}
}
