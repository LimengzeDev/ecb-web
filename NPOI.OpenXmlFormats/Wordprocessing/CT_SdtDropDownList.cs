using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000333 RID: 819
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SdtDropDownList
	{
		// Token: 0x06002259 RID: 8793 RVA: 0x00056160 File Offset: 0x00054360
		public static CT_SdtDropDownList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtDropDownList ct_SdtDropDownList = new CT_SdtDropDownList();
			ct_SdtDropDownList.lastValue = XmlHelper.ReadString(node.Attributes["w:lastValue"]);
			ct_SdtDropDownList.listItem = new List<CT_SdtListItem>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "listItem")
				{
					ct_SdtDropDownList.listItem.Add(CT_SdtListItem.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SdtDropDownList;
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x00056208 File Offset: 0x00054408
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

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x0600225B RID: 8795 RVA: 0x000562A8 File Offset: 0x000544A8
		// (set) Token: 0x0600225C RID: 8796 RVA: 0x000562B0 File Offset: 0x000544B0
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

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x0600225D RID: 8797 RVA: 0x000562B9 File Offset: 0x000544B9
		// (set) Token: 0x0600225E RID: 8798 RVA: 0x000562C1 File Offset: 0x000544C1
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

		// Token: 0x04001312 RID: 4882
		private List<CT_SdtListItem> listItemField;

		// Token: 0x04001313 RID: 4883
		private string lastValueField;
	}
}
