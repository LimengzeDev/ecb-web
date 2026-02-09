using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002CC RID: 716
	[XmlRoot("glossaryDocument", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_GlossaryDocument : CT_DocumentBase
	{
		// Token: 0x06001F71 RID: 8049 RVA: 0x0004E67A File Offset: 0x0004C87A
		public CT_GlossaryDocument()
		{
			this.docPartsField = new CT_DocParts();
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x0004E68D File Offset: 0x0004C88D
		// (set) Token: 0x06001F73 RID: 8051 RVA: 0x0004E695 File Offset: 0x0004C895
		[XmlElement(Order = 0)]
		public CT_DocParts docParts
		{
			get
			{
				return this.docPartsField;
			}
			set
			{
				this.docPartsField = value;
			}
		}

		// Token: 0x040010C3 RID: 4291
		private CT_DocParts docPartsField;
	}
}
