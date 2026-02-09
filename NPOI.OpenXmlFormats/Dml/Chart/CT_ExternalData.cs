using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000090 RID: 144
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_ExternalData
	{
		// Token: 0x06000575 RID: 1397 RVA: 0x0000C818 File Offset: 0x0000AA18
		public static CT_ExternalData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ExternalData ct_ExternalData = new CT_ExternalData();
			ct_ExternalData.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "autoUpdate")
				{
					ct_ExternalData.autoUpdate = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ExternalData;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0000C8B0 File Offset: 0x0000AAB0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			if (this.autoUpdate != null)
			{
				this.autoUpdate.Write(sw, "autoUpdate");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0000C914 File Offset: 0x0000AB14
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0000C91C File Offset: 0x0000AB1C
		[XmlElement(Order = 0)]
		public CT_Boolean autoUpdate
		{
			get
			{
				return this.autoUpdateField;
			}
			set
			{
				this.autoUpdateField = value;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0000C925 File Offset: 0x0000AB25
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x0000C92D File Offset: 0x0000AB2D
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x04000346 RID: 838
		private CT_Boolean autoUpdateField;

		// Token: 0x04000347 RID: 839
		private string idField;
	}
}
