using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000533 RID: 1331
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CustomProperties
	{
		// Token: 0x060034FE RID: 13566 RVA: 0x00084DE0 File Offset: 0x00082FE0
		public static CT_CustomProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomProperties ct_CustomProperties = new CT_CustomProperties();
			ct_CustomProperties.customPr = new List<CT_CustomProperty>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "customPr")
				{
					ct_CustomProperties.customPr.Add(CT_CustomProperty.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CustomProperties;
		}

		// Token: 0x060034FF RID: 13567 RVA: 0x00084E70 File Offset: 0x00083070
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.customPr != null)
			{
				foreach (CT_CustomProperty ct_CustomProperty in this.customPr)
				{
					ct_CustomProperty.Write(sw, "customPr");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x06003501 RID: 13569 RVA: 0x00084F08 File Offset: 0x00083108
		// (set) Token: 0x06003502 RID: 13570 RVA: 0x00084F10 File Offset: 0x00083110
		public List<CT_CustomProperty> customPr
		{
			get
			{
				return this.customPrField;
			}
			set
			{
				this.customPrField = value;
			}
		}

		// Token: 0x0400219E RID: 8606
		private List<CT_CustomProperty> customPrField;
	}
}
