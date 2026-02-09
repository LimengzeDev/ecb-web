using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002CB RID: 715
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_Document))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlInclude(typeof(CT_GlossaryDocument))]
	[Serializable]
	public class CT_DocumentBase
	{
		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06001F6F RID: 8047 RVA: 0x0004E669 File Offset: 0x0004C869
		// (set) Token: 0x06001F70 RID: 8048 RVA: 0x0004E671 File Offset: 0x0004C871
		[XmlElement(Order = 0)]
		public CT_Background background
		{
			get
			{
				return this.backgroundField;
			}
			set
			{
				this.backgroundField = value;
			}
		}

		// Token: 0x040010C2 RID: 4290
		private CT_Background backgroundField;
	}
}
