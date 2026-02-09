using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000331 RID: 817
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SdtComboBox
	{
		// Token: 0x06002247 RID: 8775 RVA: 0x00055E48 File Offset: 0x00054048
		public static CT_SdtComboBox Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtComboBox ct_SdtComboBox = new CT_SdtComboBox();
			ct_SdtComboBox.lastValue = XmlHelper.ReadString(node.Attributes["w:lastValue"]);
			ct_SdtComboBox.listItem = new List<CT_SdtListItem>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "listItem")
				{
					ct_SdtComboBox.listItem.Add(CT_SdtListItem.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SdtComboBox;
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x00055EF0 File Offset: 0x000540F0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:lastValue", this.lastValue);
			sw.Write(">");
			if (this.listItem != null)
			{
				foreach (CT_SdtListItem ct_SdtListItem in this.listItem)
				{
					ct_SdtListItem.Write(sw, "listItem");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x0600224A RID: 8778 RVA: 0x00055F98 File Offset: 0x00054198
		// (set) Token: 0x0600224B RID: 8779 RVA: 0x00055FA0 File Offset: 0x000541A0
		[XmlElement("listItem", Order = 0)]
		public List<CT_SdtListItem> listItem
		{
			get
			{
				return this.listItemField;
			}
			set
			{
				this.listItemField = value;
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x0600224C RID: 8780 RVA: 0x00055FA9 File Offset: 0x000541A9
		// (set) Token: 0x0600224D RID: 8781 RVA: 0x00055FB1 File Offset: 0x000541B1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string lastValue
		{
			get
			{
				return this.lastValueField;
			}
			set
			{
				this.lastValueField = value;
			}
		}

		// Token: 0x0400130D RID: 4877
		private List<CT_SdtListItem> listItemField;

		// Token: 0x0400130E RID: 4878
		private string lastValueField;
	}
}
