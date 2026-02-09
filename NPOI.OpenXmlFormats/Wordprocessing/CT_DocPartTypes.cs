using System;
using System.Collections.Generic;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002DA RID: 730
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_DocPartTypes
	{
		// Token: 0x06001FBA RID: 8122 RVA: 0x0004FA4D File Offset: 0x0004DC4D
		public CT_DocPartTypes()
		{
			this.itemsField = new List<CT_DocPartType>();
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06001FBB RID: 8123 RVA: 0x0004FA60 File Offset: 0x0004DC60
		// (set) Token: 0x06001FBC RID: 8124 RVA: 0x0004FA68 File Offset: 0x0004DC68
		[XmlElement("type", Order = 0)]
		public List<CT_DocPartType> Items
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

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06001FBD RID: 8125 RVA: 0x0004FA71 File Offset: 0x0004DC71
		// (set) Token: 0x06001FBE RID: 8126 RVA: 0x0004FA79 File Offset: 0x0004DC79
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff all
		{
			get
			{
				return this.allField;
			}
			set
			{
				this.allField = value;
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06001FBF RID: 8127 RVA: 0x0004FA82 File Offset: 0x0004DC82
		// (set) Token: 0x06001FC0 RID: 8128 RVA: 0x0004FA8A File Offset: 0x0004DC8A
		[XmlIgnore]
		public bool allSpecified
		{
			get
			{
				return this.allFieldSpecified;
			}
			set
			{
				this.allFieldSpecified = value;
			}
		}

		// Token: 0x0400111F RID: 4383
		private List<CT_DocPartType> itemsField;

		// Token: 0x04001120 RID: 4384
		private ST_OnOff allField;

		// Token: 0x04001121 RID: 4385
		private bool allFieldSpecified;
	}
}
