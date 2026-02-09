using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002D3 RID: 723
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocPartBehaviors
	{
		// Token: 0x06001FA5 RID: 8101 RVA: 0x0004F97C File Offset: 0x0004DB7C
		public CT_DocPartBehaviors()
		{
			this.itemsField = new List<CT_DocPartBehavior>();
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06001FA6 RID: 8102 RVA: 0x0004F98F File Offset: 0x0004DB8F
		// (set) Token: 0x06001FA7 RID: 8103 RVA: 0x0004F997 File Offset: 0x0004DB97
		[XmlElement("behavior", Order = 0)]
		public List<CT_DocPartBehavior> Items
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

		// Token: 0x040010EC RID: 4332
		private List<CT_DocPartBehavior> itemsField;
	}
}
