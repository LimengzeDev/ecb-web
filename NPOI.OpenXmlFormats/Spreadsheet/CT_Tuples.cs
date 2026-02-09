using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001FD RID: 509
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_Tuples
	{
		// Token: 0x06001365 RID: 4965 RVA: 0x0002E390 File Offset: 0x0002C590
		public CT_Tuples()
		{
			this.tplField = new List<CT_Tuple>();
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x0002E3A3 File Offset: 0x0002C5A3
		// (set) Token: 0x06001367 RID: 4967 RVA: 0x0002E3AB File Offset: 0x0002C5AB
		[XmlElement("tpl", Order = 0)]
		public List<CT_Tuple> tpl
		{
			get
			{
				return this.tplField;
			}
			set
			{
				this.tplField = value;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001368 RID: 4968 RVA: 0x0002E3B4 File Offset: 0x0002C5B4
		// (set) Token: 0x06001369 RID: 4969 RVA: 0x0002E3BC File Offset: 0x0002C5BC
		[XmlAttribute]
		public uint c
		{
			get
			{
				return this.cField;
			}
			set
			{
				this.cField = value;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x0600136A RID: 4970 RVA: 0x0002E3C5 File Offset: 0x0002C5C5
		// (set) Token: 0x0600136B RID: 4971 RVA: 0x0002E3CD File Offset: 0x0002C5CD
		[XmlIgnore]
		public bool cSpecified
		{
			get
			{
				return this.cFieldSpecified;
			}
			set
			{
				this.cFieldSpecified = value;
			}
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x0002E3D8 File Offset: 0x0002C5D8
		public static CT_Tuples Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Tuples ct_Tuples = new CT_Tuples();
			if (node.Attributes["c"] != null)
			{
				ct_Tuples.c = XmlHelper.ReadUInt(node.Attributes["c"]);
			}
			ct_Tuples.tpl = new List<CT_Tuple>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tpl")
				{
					ct_Tuples.tpl.Add(CT_Tuple.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Tuples;
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x0002E494 File Offset: 0x0002C694
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "c", this.c);
			sw.Write(">");
			if (this.tpl != null)
			{
				foreach (CT_Tuple ct_Tuple in this.tpl)
				{
					ct_Tuple.Write(sw, "tpl");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04000ABC RID: 2748
		private List<CT_Tuple> tplField;

		// Token: 0x04000ABD RID: 2749
		private uint cField;

		// Token: 0x04000ABE RID: 2750
		private bool cFieldSpecified;
	}
}
