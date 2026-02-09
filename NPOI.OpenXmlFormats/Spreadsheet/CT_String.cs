using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000201 RID: 513
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_String
	{
		// Token: 0x060013C7 RID: 5063 RVA: 0x0002F1C4 File Offset: 0x0002D3C4
		public CT_String()
		{
			this.xField = new List<CT_X>();
			this.tplsField = new List<CT_Tuples>();
			this.iField = false;
			this.unField = false;
			this.stField = false;
			this.bField = false;
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060013C8 RID: 5064 RVA: 0x0002F1FE File Offset: 0x0002D3FE
		// (set) Token: 0x060013C9 RID: 5065 RVA: 0x0002F206 File Offset: 0x0002D406
		[XmlElement("tpls", Order = 0)]
		public List<CT_Tuples> tpls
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

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060013CA RID: 5066 RVA: 0x0002F20F File Offset: 0x0002D40F
		// (set) Token: 0x060013CB RID: 5067 RVA: 0x0002F217 File Offset: 0x0002D417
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

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060013CC RID: 5068 RVA: 0x0002F220 File Offset: 0x0002D420
		// (set) Token: 0x060013CD RID: 5069 RVA: 0x0002F228 File Offset: 0x0002D428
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

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060013CE RID: 5070 RVA: 0x0002F231 File Offset: 0x0002D431
		// (set) Token: 0x060013CF RID: 5071 RVA: 0x0002F239 File Offset: 0x0002D439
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

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x0002F242 File Offset: 0x0002D442
		// (set) Token: 0x060013D1 RID: 5073 RVA: 0x0002F24A File Offset: 0x0002D44A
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

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x0002F253 File Offset: 0x0002D453
		// (set) Token: 0x060013D3 RID: 5075 RVA: 0x0002F25B File Offset: 0x0002D45B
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

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x0002F264 File Offset: 0x0002D464
		// (set) Token: 0x060013D5 RID: 5077 RVA: 0x0002F26C File Offset: 0x0002D46C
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

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x0002F275 File Offset: 0x0002D475
		// (set) Token: 0x060013D7 RID: 5079 RVA: 0x0002F27D File Offset: 0x0002D47D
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

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060013D8 RID: 5080 RVA: 0x0002F286 File Offset: 0x0002D486
		// (set) Token: 0x060013D9 RID: 5081 RVA: 0x0002F28E File Offset: 0x0002D48E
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

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060013DA RID: 5082 RVA: 0x0002F297 File Offset: 0x0002D497
		// (set) Token: 0x060013DB RID: 5083 RVA: 0x0002F29F File Offset: 0x0002D49F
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

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060013DC RID: 5084 RVA: 0x0002F2A8 File Offset: 0x0002D4A8
		// (set) Token: 0x060013DD RID: 5085 RVA: 0x0002F2B0 File Offset: 0x0002D4B0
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

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x0002F2B9 File Offset: 0x0002D4B9
		// (set) Token: 0x060013DF RID: 5087 RVA: 0x0002F2C1 File Offset: 0x0002D4C1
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

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060013E0 RID: 5088 RVA: 0x0002F2CA File Offset: 0x0002D4CA
		// (set) Token: 0x060013E1 RID: 5089 RVA: 0x0002F2D2 File Offset: 0x0002D4D2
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

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x0002F2DB File Offset: 0x0002D4DB
		// (set) Token: 0x060013E3 RID: 5091 RVA: 0x0002F2E3 File Offset: 0x0002D4E3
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

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060013E4 RID: 5092 RVA: 0x0002F2EC File Offset: 0x0002D4EC
		// (set) Token: 0x060013E5 RID: 5093 RVA: 0x0002F2F4 File Offset: 0x0002D4F4
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060013E6 RID: 5094 RVA: 0x0002F2FD File Offset: 0x0002D4FD
		// (set) Token: 0x060013E7 RID: 5095 RVA: 0x0002F305 File Offset: 0x0002D505
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060013E8 RID: 5096 RVA: 0x0002F30E File Offset: 0x0002D50E
		// (set) Token: 0x060013E9 RID: 5097 RVA: 0x0002F316 File Offset: 0x0002D516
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

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x0002F31F File Offset: 0x0002D51F
		// (set) Token: 0x060013EB RID: 5099 RVA: 0x0002F327 File Offset: 0x0002D527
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

		// Token: 0x060013EC RID: 5100 RVA: 0x0002F330 File Offset: 0x0002D530
		public static CT_String Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_String ct_String = new CT_String();
			ct_String.v = XmlHelper.ReadString(node.Attributes["v"]);
			if (node.Attributes["u"] != null)
			{
				ct_String.u = XmlHelper.ReadBool(node.Attributes["u"]);
			}
			if (node.Attributes["f"] != null)
			{
				ct_String.f = XmlHelper.ReadBool(node.Attributes["f"]);
			}
			ct_String.c = XmlHelper.ReadString(node.Attributes["c"]);
			if (node.Attributes["cp"] != null)
			{
				ct_String.cp = XmlHelper.ReadUInt(node.Attributes["cp"]);
			}
			if (node.Attributes["in"] != null)
			{
				ct_String.@in = XmlHelper.ReadUInt(node.Attributes["in"]);
			}
			ct_String.bc = XmlHelper.ReadBytes(node.Attributes["bc"]);
			ct_String.fc = XmlHelper.ReadBytes(node.Attributes["fc"]);
			if (node.Attributes["i"] != null)
			{
				ct_String.i = XmlHelper.ReadBool(node.Attributes["i"]);
			}
			if (node.Attributes["un"] != null)
			{
				ct_String.un = XmlHelper.ReadBool(node.Attributes["un"]);
			}
			if (node.Attributes["st"] != null)
			{
				ct_String.st = XmlHelper.ReadBool(node.Attributes["st"]);
			}
			if (node.Attributes["b"] != null)
			{
				ct_String.b = XmlHelper.ReadBool(node.Attributes["b"]);
			}
			ct_String.tpls = new List<CT_Tuples>();
			ct_String.x = new List<CT_X>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tpls")
				{
					ct_String.tpls.Add(CT_Tuples.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "x")
				{
					ct_String.x.Add(CT_X.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_String;
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x0002F5C4 File Offset: 0x0002D7C4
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
				foreach (CT_Tuples ct_Tuples in this.tpls)
				{
					ct_Tuples.Write(sw, "tpls");
				}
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

		// Token: 0x04000AE7 RID: 2791
		private List<CT_Tuples> tplsField;

		// Token: 0x04000AE8 RID: 2792
		private List<CT_X> xField;

		// Token: 0x04000AE9 RID: 2793
		private string vField;

		// Token: 0x04000AEA RID: 2794
		private bool uField;

		// Token: 0x04000AEB RID: 2795
		private bool uFieldSpecified;

		// Token: 0x04000AEC RID: 2796
		private bool fField;

		// Token: 0x04000AED RID: 2797
		private bool fFieldSpecified;

		// Token: 0x04000AEE RID: 2798
		private string cField;

		// Token: 0x04000AEF RID: 2799
		private uint cpField;

		// Token: 0x04000AF0 RID: 2800
		private bool cpFieldSpecified;

		// Token: 0x04000AF1 RID: 2801
		private uint inField;

		// Token: 0x04000AF2 RID: 2802
		private bool inFieldSpecified;

		// Token: 0x04000AF3 RID: 2803
		private byte[] bcField;

		// Token: 0x04000AF4 RID: 2804
		private byte[] fcField;

		// Token: 0x04000AF5 RID: 2805
		private bool iField;

		// Token: 0x04000AF6 RID: 2806
		private bool unField;

		// Token: 0x04000AF7 RID: 2807
		private bool stField;

		// Token: 0x04000AF8 RID: 2808
		private bool bField;
	}
}
