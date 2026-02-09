using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002F0 RID: 752
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FFCheckBox
	{
		// Token: 0x06002053 RID: 8275 RVA: 0x00050EF5 File Offset: 0x0004F0F5
		public CT_FFCheckBox()
		{
			this.checkedField = new CT_OnOff();
			this.defaultField = new CT_OnOff();
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06002054 RID: 8276 RVA: 0x00050F13 File Offset: 0x0004F113
		// (set) Token: 0x06002055 RID: 8277 RVA: 0x00050F1B File Offset: 0x0004F11B
		[XmlElement("sizeAuto", typeof(CT_OnOff), Order = 0)]
		[XmlElement("size", typeof(CT_HpsMeasure), Order = 0)]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06002056 RID: 8278 RVA: 0x00050F24 File Offset: 0x0004F124
		// (set) Token: 0x06002057 RID: 8279 RVA: 0x00050F2C File Offset: 0x0004F12C
		[XmlElement(Order = 1)]
		public CT_OnOff @default
		{
			get
			{
				return this.defaultField;
			}
			set
			{
				this.defaultField = value;
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06002058 RID: 8280 RVA: 0x00050F35 File Offset: 0x0004F135
		// (set) Token: 0x06002059 RID: 8281 RVA: 0x00050F3D File Offset: 0x0004F13D
		[XmlElement(Order = 2)]
		public CT_OnOff @checked
		{
			get
			{
				return this.checkedField;
			}
			set
			{
				this.checkedField = value;
			}
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x00050F48 File Offset: 0x0004F148
		public static CT_FFCheckBox Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FFCheckBox ct_FFCheckBox = new CT_FFCheckBox();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "checked")
				{
					ct_FFCheckBox.checkedField = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "default")
				{
					ct_FFCheckBox.defaultField = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "size")
				{
					ct_FFCheckBox.itemField = CT_HpsMeasure.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sizeAuto")
				{
					ct_FFCheckBox.itemField = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_FFCheckBox;
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x00051030 File Offset: 0x0004F230
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}>", nodeName));
			if (this.defaultField != null)
			{
				this.defaultField.Write(sw, "w:default");
			}
			if (this.checkedField != null)
			{
				this.checkedField.Write(sw, "w:checked");
			}
			if (this.itemField != null)
			{
				if (this.itemField is CT_OnOff)
				{
					(this.itemField as CT_OnOff).Write(sw, "w:sizeAuto");
				}
				else
				{
					(this.itemField as CT_HpsMeasure).Write(sw, "w:size");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x0400118C RID: 4492
		private object itemField;

		// Token: 0x0400118D RID: 4493
		private CT_OnOff defaultField;

		// Token: 0x0400118E RID: 4494
		private CT_OnOff checkedField;
	}
}
