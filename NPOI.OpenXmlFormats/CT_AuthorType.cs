using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200048D RID: 1165
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_AuthorType
	{
		// Token: 0x06002DE0 RID: 11744 RVA: 0x00077357 File Offset: 0x00075557
		public CT_AuthorType()
		{
			this.itemsElementNameField = new List<ItemsChoiceType>();
			this.itemsField = new List<object>();
		}

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x06002DE1 RID: 11745 RVA: 0x00077375 File Offset: 0x00075575
		// (set) Token: 0x06002DE2 RID: 11746 RVA: 0x0007737D File Offset: 0x0007557D
		[XmlElement("Performer", typeof(CT_NameOrCorporateType))]
		[XmlElement("Inventor", typeof(CT_NameType))]
		[XmlElement("ProducerName", typeof(CT_NameType))]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("Interviewee", typeof(CT_NameType))]
		[XmlElement("Artist", typeof(CT_NameType))]
		[XmlElement("Author", typeof(CT_NameOrCorporateType))]
		[XmlElement("BookAuthor", typeof(CT_NameType))]
		[XmlElement("Compiler", typeof(CT_NameType))]
		[XmlElement("Writer", typeof(CT_NameType))]
		[XmlElement("Translator", typeof(CT_NameType))]
		[XmlElement("Composer", typeof(CT_NameType))]
		[XmlElement("Conductor", typeof(CT_NameType))]
		[XmlElement("Counsel", typeof(CT_NameType))]
		[XmlElement("Director", typeof(CT_NameType))]
		[XmlElement("Interviewer", typeof(CT_NameType))]
		[XmlElement("Editor", typeof(CT_NameType))]
		public List<object> Items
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

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06002DE3 RID: 11747 RVA: 0x00077386 File Offset: 0x00075586
		// (set) Token: 0x06002DE4 RID: 11748 RVA: 0x0007738E File Offset: 0x0007558E
		[XmlIgnore]
		public List<ItemsChoiceType> ItemsElementName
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

		// Token: 0x04001D6D RID: 7533
		private List<object> itemsField;

		// Token: 0x04001D6E RID: 7534
		private List<ItemsChoiceType> itemsElementNameField;
	}
}
