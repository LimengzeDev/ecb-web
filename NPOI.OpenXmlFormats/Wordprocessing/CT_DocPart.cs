using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002D1 RID: 721
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocPart
	{
		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06001F9C RID: 8092 RVA: 0x0004F918 File Offset: 0x0004DB18
		// (set) Token: 0x06001F9D RID: 8093 RVA: 0x0004F920 File Offset: 0x0004DB20
		[XmlElement(Order = 0)]
		public CT_DocPartPr docPartPr
		{
			get
			{
				return this.docPartPrField;
			}
			set
			{
				this.docPartPrField = value;
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06001F9E RID: 8094 RVA: 0x0004F929 File Offset: 0x0004DB29
		// (set) Token: 0x06001F9F RID: 8095 RVA: 0x0004F931 File Offset: 0x0004DB31
		[XmlElement(Order = 1)]
		public CT_Body docPartBody
		{
			get
			{
				return this.docPartBodyField;
			}
			set
			{
				this.docPartBodyField = value;
			}
		}

		// Token: 0x040010E8 RID: 4328
		private CT_DocPartPr docPartPrField;

		// Token: 0x040010E9 RID: 4329
		private CT_Body docPartBodyField;
	}
}
