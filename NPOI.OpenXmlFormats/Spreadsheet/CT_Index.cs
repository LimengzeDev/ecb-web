using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004E8 RID: 1256
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Index
	{
		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06003174 RID: 12660 RVA: 0x0007CA0B File Offset: 0x0007AC0B
		// (set) Token: 0x06003175 RID: 12661 RVA: 0x0007CA13 File Offset: 0x0007AC13
		public uint v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x06003176 RID: 12662 RVA: 0x0007CA1C File Offset: 0x0007AC1C
		public static CT_Index Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Index
			{
				v = XmlHelper.ReadUInt(node.Attributes["v"])
			};
		}

		// Token: 0x06003177 RID: 12663 RVA: 0x0007CA50 File Offset: 0x0007AC50
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "v", this.v);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04001FB1 RID: 8113
		private uint vField;
	}
}
