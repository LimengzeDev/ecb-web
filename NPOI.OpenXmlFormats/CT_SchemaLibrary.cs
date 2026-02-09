using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x020003B6 RID: 950
	[XmlType(Namespace = "http://schemas.openxmlformats.org/schemaLibrary/2006/main")]
	[Serializable]
	public class CT_SchemaLibrary
	{
		// Token: 0x060025EA RID: 9706 RVA: 0x00066405 File Offset: 0x00064605
		public CT_SchemaLibrary()
		{
			this.schemaField = new List<CT_Schema>();
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x060025EB RID: 9707 RVA: 0x00066418 File Offset: 0x00064618
		// (set) Token: 0x060025EC RID: 9708 RVA: 0x00066420 File Offset: 0x00064620
		[XmlElement("schema")]
		public List<CT_Schema> schema
		{
			get
			{
				return this.schemaField;
			}
			set
			{
				this.schemaField = value;
			}
		}

		// Token: 0x04001771 RID: 6001
		private List<CT_Schema> schemaField;
	}
}
