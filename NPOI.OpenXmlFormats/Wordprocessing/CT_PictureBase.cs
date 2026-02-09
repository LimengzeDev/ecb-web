using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000387 RID: 903
	[XmlInclude(typeof(CT_Object))]
	[XmlInclude(typeof(CT_Picture))]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_Background))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_PictureBase
	{
		// Token: 0x0600244E RID: 9294 RVA: 0x0006010D File Offset: 0x0005E30D
		public CT_PictureBase()
		{
			this.itemsElementNameField = new List<ItemsChoiceType9>();
			this.itemsField = new List<XmlNode>();
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x0600244F RID: 9295 RVA: 0x0006012B File Offset: 0x0005E32B
		// (set) Token: 0x06002450 RID: 9296 RVA: 0x00060133 File Offset: 0x0005E333
		[XmlAnyElement(Namespace = "urn:schemas-microsoft-com:vml", Order = 0)]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlAnyElement(Namespace = "urn:schemas-microsoft-com:office:office", Order = 0)]
		public List<XmlNode> Items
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

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06002451 RID: 9297 RVA: 0x0006013C File Offset: 0x0005E33C
		// (set) Token: 0x06002452 RID: 9298 RVA: 0x00060144 File Offset: 0x0005E344
		[XmlIgnore]
		[XmlElement("ItemsElementName", Order = 1)]
		public List<ItemsChoiceType9> ItemsElementName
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

		// Token: 0x06002453 RID: 9299 RVA: 0x00060150 File Offset: 0x0005E350
		public void Set(object obj)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(obj.GetType());
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
			{
				Encoding = Encoding.UTF8,
				OmitXmlDeclaration = true
			});
			xmlSerializer.Serialize(xmlWriter, obj);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(stringBuilder.ToString());
			lock (this)
			{
				this.itemsField.Add(xmlDocument.DocumentElement.CloneNode(true));
				this.itemsElementNameField.Add(ItemsChoiceType9.vml);
			}
		}

		// Token: 0x04001522 RID: 5410
		private List<XmlNode> itemsField;

		// Token: 0x04001523 RID: 5411
		private List<ItemsChoiceType9> itemsElementNameField;
	}
}
