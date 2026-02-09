using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000230 RID: 560
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_Field
	{
		// Token: 0x06001726 RID: 5926 RVA: 0x0003772C File Offset: 0x0003592C
		public static CT_Field Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Field ct_Field = new CT_Field();
			if (node.Attributes["x"] != null)
			{
				ct_Field.x = XmlHelper.ReadInt(node.Attributes["x"]);
			}
			return ct_Field;
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x00037772 File Offset: 0x00035972
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "x", this.x);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001728 RID: 5928 RVA: 0x000377B2 File Offset: 0x000359B2
		// (set) Token: 0x06001729 RID: 5929 RVA: 0x000377BA File Offset: 0x000359BA
		[XmlAttribute]
		public int x
		{
			get
			{
				return this.xField;
			}
			set
			{
				this.xField = value;
			}
		}

		// Token: 0x04000C71 RID: 3185
		private int xField;
	}
}
