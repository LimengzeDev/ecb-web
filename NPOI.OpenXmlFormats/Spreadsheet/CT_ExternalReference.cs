using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200028E RID: 654
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ExternalReference
	{
		// Token: 0x06001DE4 RID: 7652 RVA: 0x0004733C File Offset: 0x0004553C
		public static CT_ExternalReference Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_ExternalReference
			{
				id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"])
			};
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x00047375 File Offset: 0x00045575
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06001DE6 RID: 7654 RVA: 0x000473B5 File Offset: 0x000455B5
		// (set) Token: 0x06001DE7 RID: 7655 RVA: 0x000473BD File Offset: 0x000455BD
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

		// Token: 0x04000F49 RID: 3913
		private string idField;
	}
}
