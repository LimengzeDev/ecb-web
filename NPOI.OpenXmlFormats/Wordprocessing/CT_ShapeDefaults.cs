using System;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000650 RID: 1616
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ShapeDefaults
	{
		// Token: 0x06004444 RID: 17476 RVA: 0x000A26C3 File Offset: 0x000A08C3
		public CT_ShapeDefaults()
		{
			this.itemsField = new XmlElement[0];
		}

		// Token: 0x17001A06 RID: 6662
		// (get) Token: 0x06004445 RID: 17477 RVA: 0x000A26D7 File Offset: 0x000A08D7
		// (set) Token: 0x06004446 RID: 17478 RVA: 0x000A26DF File Offset: 0x000A08DF
		[XmlAnyElement(Namespace = "urn:schemas-microsoft-com:office:office", Order = 0)]
		public XmlElement[] Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x04002B27 RID: 11047
		private XmlElement[] itemsField;
	}
}
