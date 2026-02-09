using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002D2 RID: 722
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocPartPr
	{
		// Token: 0x06001FA0 RID: 8096 RVA: 0x0004F93A File Offset: 0x0004DB3A
		public CT_DocPartPr()
		{
			this.itemsElementNameField = new ItemsChoiceType11[0];
			this.itemsField = new object[0];
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06001FA1 RID: 8097 RVA: 0x0004F95A File Offset: 0x0004DB5A
		// (set) Token: 0x06001FA2 RID: 8098 RVA: 0x0004F962 File Offset: 0x0004DB62
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("types", typeof(CT_DocPartTypes), Order = 0)]
		[XmlElement("behaviors", typeof(CT_DocPartBehaviors), Order = 0)]
		[XmlElement("category", typeof(CT_DocPartCategory), Order = 0)]
		[XmlElement("description", typeof(CT_String), Order = 0)]
		[XmlElement("guid", typeof(CT_Guid), Order = 0)]
		[XmlElement("name", typeof(CT_DocPartName), Order = 0)]
		[XmlElement("style", typeof(CT_String), Order = 0)]
		public object[] Items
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

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06001FA3 RID: 8099 RVA: 0x0004F96B File Offset: 0x0004DB6B
		// (set) Token: 0x06001FA4 RID: 8100 RVA: 0x0004F973 File Offset: 0x0004DB73
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
		public ItemsChoiceType11[] ItemsElementName
		{
			get
			{
				return this.itemsElementNameField;
			}
			set
			{
				this.itemsElementNameField = value;
			}
		}

		// Token: 0x040010EA RID: 4330
		private object[] itemsField;

		// Token: 0x040010EB RID: 4331
		private ItemsChoiceType11[] itemsElementNameField;
	}
}
