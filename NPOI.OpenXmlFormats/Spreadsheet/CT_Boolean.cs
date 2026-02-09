using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001F9 RID: 505
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_Boolean
	{
		// Token: 0x0600130F RID: 4879 RVA: 0x0002D7AC File Offset: 0x0002B9AC
		public static CT_Boolean Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Boolean ct_Boolean = new CT_Boolean();
			if (node.Attributes["v"] != null)
			{
				ct_Boolean.v = XmlHelper.ReadBool(node.Attributes["v"]);
			}
			if (node.Attributes["u"] != null)
			{
				ct_Boolean.u = XmlHelper.ReadBool(node.Attributes["u"]);
			}
			if (node.Attributes["f"] != null)
			{
				ct_Boolean.f = XmlHelper.ReadBool(node.Attributes["f"]);
			}
			ct_Boolean.c = XmlHelper.ReadString(node.Attributes["c"]);
			if (node.Attributes["cp"] != null)
			{
				ct_Boolean.cp = XmlHelper.ReadUInt(node.Attributes["cp"]);
			}
			ct_Boolean.x = new List<CT_X>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "x")
				{
					ct_Boolean.x.Add(CT_X.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Boolean;
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x0002D908 File Offset: 0x0002BB08
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "v", this.v);
			XmlHelper.WriteAttribute(sw, "u", this.u);
			XmlHelper.WriteAttribute(sw, "f", this.f);
			XmlHelper.WriteAttribute(sw, "c", this.c);
			XmlHelper.WriteAttribute(sw, "cp", this.cp);
			sw.Write(">");
			if (this.x != null)
			{
				foreach (CT_X ct_X in this.x)
				{
					ct_X.Write(sw, "x");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x0002D9EC File Offset: 0x0002BBEC
		public CT_Boolean()
		{
			this.xField = new List<CT_X>();
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x0002D9FF File Offset: 0x0002BBFF
		// (set) Token: 0x06001313 RID: 4883 RVA: 0x0002DA07 File Offset: 0x0002BC07
		[XmlElement("x", Order = 0)]
		public List<CT_X> x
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

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x0002DA10 File Offset: 0x0002BC10
		// (set) Token: 0x06001315 RID: 4885 RVA: 0x0002DA18 File Offset: 0x0002BC18
		[XmlAttribute]
		public bool v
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

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x0002DA21 File Offset: 0x0002BC21
		// (set) Token: 0x06001317 RID: 4887 RVA: 0x0002DA29 File Offset: 0x0002BC29
		[XmlAttribute]
		public bool u
		{
			get
			{
				return this.uField;
			}
			set
			{
				this.uField = value;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x0002DA32 File Offset: 0x0002BC32
		// (set) Token: 0x06001319 RID: 4889 RVA: 0x0002DA3A File Offset: 0x0002BC3A
		[XmlIgnore]
		public bool uSpecified
		{
			get
			{
				return this.uFieldSpecified;
			}
			set
			{
				this.uFieldSpecified = value;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x0600131A RID: 4890 RVA: 0x0002DA43 File Offset: 0x0002BC43
		// (set) Token: 0x0600131B RID: 4891 RVA: 0x0002DA4B File Offset: 0x0002BC4B
		[XmlAttribute]
		public bool f
		{
			get
			{
				return this.fField;
			}
			set
			{
				this.fField = value;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x0600131C RID: 4892 RVA: 0x0002DA54 File Offset: 0x0002BC54
		// (set) Token: 0x0600131D RID: 4893 RVA: 0x0002DA5C File Offset: 0x0002BC5C
		[XmlIgnore]
		public bool fSpecified
		{
			get
			{
				return this.fFieldSpecified;
			}
			set
			{
				this.fFieldSpecified = value;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x0002DA65 File Offset: 0x0002BC65
		// (set) Token: 0x0600131F RID: 4895 RVA: 0x0002DA6D File Offset: 0x0002BC6D
		[XmlAttribute]
		public string c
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

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x0002DA76 File Offset: 0x0002BC76
		// (set) Token: 0x06001321 RID: 4897 RVA: 0x0002DA7E File Offset: 0x0002BC7E
		[XmlAttribute]
		public uint cp
		{
			get
			{
				return this.cpField;
			}
			set
			{
				this.cpField = value;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x0002DA87 File Offset: 0x0002BC87
		// (set) Token: 0x06001323 RID: 4899 RVA: 0x0002DA8F File Offset: 0x0002BC8F
		[XmlIgnore]
		public bool cpSpecified
		{
			get
			{
				return this.cpFieldSpecified;
			}
			set
			{
				this.cpFieldSpecified = value;
			}
		}

		// Token: 0x04000A97 RID: 2711
		private List<CT_X> xField;

		// Token: 0x04000A98 RID: 2712
		private bool vField;

		// Token: 0x04000A99 RID: 2713
		private bool uField;

		// Token: 0x04000A9A RID: 2714
		private bool uFieldSpecified;

		// Token: 0x04000A9B RID: 2715
		private bool fField;

		// Token: 0x04000A9C RID: 2716
		private bool fFieldSpecified;

		// Token: 0x04000A9D RID: 2717
		private string cField;

		// Token: 0x04000A9E RID: 2718
		private uint cpField;

		// Token: 0x04000A9F RID: 2719
		private bool cpFieldSpecified;
	}
}
