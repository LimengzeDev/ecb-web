using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001FA RID: 506
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_X
	{
		// Token: 0x06001324 RID: 4900 RVA: 0x0002DA98 File Offset: 0x0002BC98
		public CT_X()
		{
			this.vField = 0;
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x0002DAA7 File Offset: 0x0002BCA7
		// (set) Token: 0x06001326 RID: 4902 RVA: 0x0002DAAF File Offset: 0x0002BCAF
		[DefaultValue(0)]
		[XmlAttribute]
		public int v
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

		// Token: 0x06001327 RID: 4903 RVA: 0x0002DAB8 File Offset: 0x0002BCB8
		public static CT_X Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_X ct_X = new CT_X();
			if (node.Attributes["v"] != null)
			{
				ct_X.v = XmlHelper.ReadInt(node.Attributes["v"]);
			}
			return ct_X;
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x0002DAFE File Offset: 0x0002BCFE
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "v", this.v);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04000AA0 RID: 2720
		private int vField;
	}
}
