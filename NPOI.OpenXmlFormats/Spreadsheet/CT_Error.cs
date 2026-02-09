using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001FC RID: 508
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Error
	{
		// Token: 0x0600133E RID: 4926 RVA: 0x0002DE2C File Offset: 0x0002C02C
		public CT_Error()
		{
			this.xField = new List<CT_X>();
			this.tplsField = new CT_Tuples();
			this.iField = false;
			this.unField = false;
			this.stField = false;
			this.bField = false;
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x0002DE66 File Offset: 0x0002C066
		// (set) Token: 0x06001340 RID: 4928 RVA: 0x0002DE6E File Offset: 0x0002C06E
		[XmlElement(Order = 0)]
		public CT_Tuples tpls
		{
			get
			{
				return this.tplsField;
			}
			set
			{
				this.tplsField = value;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x0002DE77 File Offset: 0x0002C077
		// (set) Token: 0x06001342 RID: 4930 RVA: 0x0002DE7F File Offset: 0x0002C07F
		[XmlElement("x", Order = 1)]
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

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x0002DE88 File Offset: 0x0002C088
		// (set) Token: 0x06001344 RID: 4932 RVA: 0x0002DE90 File Offset: 0x0002C090
		[XmlAttribute]
		public string v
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

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x0002DE99 File Offset: 0x0002C099
		// (set) Token: 0x06001346 RID: 4934 RVA: 0x0002DEA1 File Offset: 0x0002C0A1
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

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06001347 RID: 4935 RVA: 0x0002DEAA File Offset: 0x0002C0AA
		// (set) Token: 0x06001348 RID: 4936 RVA: 0x0002DEB2 File Offset: 0x0002C0B2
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

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x0002DEBB File Offset: 0x0002C0BB
		// (set) Token: 0x0600134A RID: 4938 RVA: 0x0002DEC3 File Offset: 0x0002C0C3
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

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x0600134B RID: 4939 RVA: 0x0002DECC File Offset: 0x0002C0CC
		// (set) Token: 0x0600134C RID: 4940 RVA: 0x0002DED4 File Offset: 0x0002C0D4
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

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x0002DEDD File Offset: 0x0002C0DD
		// (set) Token: 0x0600134E RID: 4942 RVA: 0x0002DEE5 File Offset: 0x0002C0E5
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

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x0002DEEE File Offset: 0x0002C0EE
		// (set) Token: 0x06001350 RID: 4944 RVA: 0x0002DEF6 File Offset: 0x0002C0F6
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

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x0002DEFF File Offset: 0x0002C0FF
		// (set) Token: 0x06001352 RID: 4946 RVA: 0x0002DF07 File Offset: 0x0002C107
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

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x0002DF10 File Offset: 0x0002C110
		// (set) Token: 0x06001354 RID: 4948 RVA: 0x0002DF18 File Offset: 0x0002C118
		[XmlAttribute]
		public uint @in
		{
			get
			{
				return this.inField;
			}
			set
			{
				this.inField = value;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x0002DF21 File Offset: 0x0002C121
		// (set) Token: 0x06001356 RID: 4950 RVA: 0x0002DF29 File Offset: 0x0002C129
		[XmlIgnore]
		public bool inSpecified
		{
			get
			{
				return this.inFieldSpecified;
			}
			set
			{
				this.inFieldSpecified = value;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x0002DF32 File Offset: 0x0002C132
		// (set) Token: 0x06001358 RID: 4952 RVA: 0x0002DF3A File Offset: 0x0002C13A
		[XmlAttribute(DataType = "hexBinary")]
		public byte[] bc
		{
			get
			{
				return this.bcField;
			}
			set
			{
				this.bcField = value;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x0002DF43 File Offset: 0x0002C143
		// (set) Token: 0x0600135A RID: 4954 RVA: 0x0002DF4B File Offset: 0x0002C14B
		[XmlAttribute(DataType = "hexBinary")]
		public byte[] fc
		{
			get
			{
				return this.fcField;
			}
			set
			{
				this.fcField = value;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x0002DF54 File Offset: 0x0002C154
		// (set) Token: 0x0600135C RID: 4956 RVA: 0x0002DF5C File Offset: 0x0002C15C
		[XmlAttribute]
		[DefaultValue(false)]
		public bool i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x0600135D RID: 4957 RVA: 0x0002DF65 File Offset: 0x0002C165
		// (set) Token: 0x0600135E RID: 4958 RVA: 0x0002DF6D File Offset: 0x0002C16D
		[XmlAttribute]
		[DefaultValue(false)]
		public bool un
		{
			get
			{
				return this.unField;
			}
			set
			{
				this.unField = value;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x0002DF76 File Offset: 0x0002C176
		// (set) Token: 0x06001360 RID: 4960 RVA: 0x0002DF7E File Offset: 0x0002C17E
		[XmlAttribute]
		[DefaultValue(false)]
		public bool st
		{
			get
			{
				return this.stField;
			}
			set
			{
				this.stField = value;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06001361 RID: 4961 RVA: 0x0002DF87 File Offset: 0x0002C187
		// (set) Token: 0x06001362 RID: 4962 RVA: 0x0002DF8F File Offset: 0x0002C18F
		[XmlAttribute]
		[DefaultValue(false)]
		public bool b
		{
			get
			{
				return this.bField;
			}
			set
			{
				this.bField = value;
			}
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x0002DF98 File Offset: 0x0002C198
		public static CT_Error Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Error ct_Error = new CT_Error();
			ct_Error.v = XmlHelper.ReadString(node.Attributes["v"]);
			if (node.Attributes["u"] != null)
			{
				ct_Error.u = XmlHelper.ReadBool(node.Attributes["u"]);
			}
			if (node.Attributes["f"] != null)
			{
				ct_Error.f = XmlHelper.ReadBool(node.Attributes["f"]);
			}
			ct_Error.c = XmlHelper.ReadString(node.Attributes["c"]);
			if (node.Attributes["cp"] != null)
			{
				ct_Error.cp = XmlHelper.ReadUInt(node.Attributes["cp"]);
			}
			if (node.Attributes["in"] != null)
			{
				ct_Error.@in = XmlHelper.ReadUInt(node.Attributes["in"]);
			}
			ct_Error.bc = XmlHelper.ReadBytes(node.Attributes["bc"]);
			ct_Error.fc = XmlHelper.ReadBytes(node.Attributes["fc"]);
			if (node.Attributes["i"] != null)
			{
				ct_Error.i = XmlHelper.ReadBool(node.Attributes["i"]);
			}
			if (node.Attributes["un"] != null)
			{
				ct_Error.un = XmlHelper.ReadBool(node.Attributes["un"]);
			}
			if (node.Attributes["st"] != null)
			{
				ct_Error.st = XmlHelper.ReadBool(node.Attributes["st"]);
			}
			if (node.Attributes["b"] != null)
			{
				ct_Error.b = XmlHelper.ReadBool(node.Attributes["b"]);
			}
			ct_Error.x = new List<CT_X>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tpls")
				{
					ct_Error.tpls = CT_Tuples.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "x")
				{
					ct_Error.x.Add(CT_X.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Error;
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0002E21C File Offset: 0x0002C41C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "v", this.v);
			XmlHelper.WriteAttribute(sw, "u", this.u);
			XmlHelper.WriteAttribute(sw, "f", this.f);
			XmlHelper.WriteAttribute(sw, "c", this.c);
			XmlHelper.WriteAttribute(sw, "cp", this.cp);
			XmlHelper.WriteAttribute(sw, "in", this.@in);
			XmlHelper.WriteAttribute(sw, "bc", this.bc);
			XmlHelper.WriteAttribute(sw, "fc", this.fc);
			XmlHelper.WriteAttribute(sw, "i", this.i);
			XmlHelper.WriteAttribute(sw, "un", this.un);
			XmlHelper.WriteAttribute(sw, "st", this.st);
			XmlHelper.WriteAttribute(sw, "b", this.b);
			sw.Write(">");
			if (this.tpls != null)
			{
				this.tpls.Write(sw, "tpls");
			}
			if (this.x != null)
			{
				foreach (CT_X ct_X in this.x)
				{
					ct_X.Write(sw, "x");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04000AAA RID: 2730
		private CT_Tuples tplsField;

		// Token: 0x04000AAB RID: 2731
		private List<CT_X> xField;

		// Token: 0x04000AAC RID: 2732
		private string vField;

		// Token: 0x04000AAD RID: 2733
		private bool uField;

		// Token: 0x04000AAE RID: 2734
		private bool uFieldSpecified;

		// Token: 0x04000AAF RID: 2735
		private bool fField;

		// Token: 0x04000AB0 RID: 2736
		private bool fFieldSpecified;

		// Token: 0x04000AB1 RID: 2737
		private string cField;

		// Token: 0x04000AB2 RID: 2738
		private uint cpField;

		// Token: 0x04000AB3 RID: 2739
		private bool cpFieldSpecified;

		// Token: 0x04000AB4 RID: 2740
		private uint inField;

		// Token: 0x04000AB5 RID: 2741
		private bool inFieldSpecified;

		// Token: 0x04000AB6 RID: 2742
		private byte[] bcField;

		// Token: 0x04000AB7 RID: 2743
		private byte[] fcField;

		// Token: 0x04000AB8 RID: 2744
		private bool iField;

		// Token: 0x04000AB9 RID: 2745
		private bool unField;

		// Token: 0x04000ABA RID: 2746
		private bool stField;

		// Token: 0x04000ABB RID: 2747
		private bool bField;
	}
}
