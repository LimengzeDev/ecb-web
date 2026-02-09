using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000205 RID: 517
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_DiscretePr
	{
		// Token: 0x0600141A RID: 5146 RVA: 0x0002FD2C File Offset: 0x0002DF2C
		public static CT_DiscretePr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DiscretePr ct_DiscretePr = new CT_DiscretePr();
			if (node.Attributes["count"] != null)
			{
				ct_DiscretePr.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_DiscretePr.x = new List<CT_Index>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "x")
				{
					ct_DiscretePr.x.Add(CT_Index.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DiscretePr;
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x0002FDE8 File Offset: 0x0002DFE8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.x != null)
			{
				foreach (CT_Index ct_Index in this.x)
				{
					ct_Index.Write(sw, "x");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x0002FE88 File Offset: 0x0002E088
		public CT_DiscretePr()
		{
			this.xField = new List<CT_Index>();
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x0002FE9B File Offset: 0x0002E09B
		// (set) Token: 0x0600141E RID: 5150 RVA: 0x0002FEA3 File Offset: 0x0002E0A3
		[XmlElement("x", Order = 0)]
		public List<CT_Index> x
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

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x0600141F RID: 5151 RVA: 0x0002FEAC File Offset: 0x0002E0AC
		// (set) Token: 0x06001420 RID: 5152 RVA: 0x0002FEB4 File Offset: 0x0002E0B4
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001421 RID: 5153 RVA: 0x0002FEBD File Offset: 0x0002E0BD
		// (set) Token: 0x06001422 RID: 5154 RVA: 0x0002FEC5 File Offset: 0x0002E0C5
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x04000B15 RID: 2837
		private List<CT_Index> xField;

		// Token: 0x04000B16 RID: 2838
		private uint countField;

		// Token: 0x04000B17 RID: 2839
		private bool countFieldSpecified;
	}
}
