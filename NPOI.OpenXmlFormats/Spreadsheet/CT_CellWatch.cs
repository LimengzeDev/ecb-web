using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000513 RID: 1299
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellWatch
	{
		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x06003395 RID: 13205 RVA: 0x00081B94 File Offset: 0x0007FD94
		// (set) Token: 0x06003396 RID: 13206 RVA: 0x00081B9C File Offset: 0x0007FD9C
		public string r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x00081BA8 File Offset: 0x0007FDA8
		public static CT_CellWatch Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_CellWatch
			{
				r = XmlHelper.ReadString(node.Attributes["r"])
			};
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x00081BDC File Offset: 0x0007FDDC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r", this.r);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002104 RID: 8452
		private string rField;
	}
}
