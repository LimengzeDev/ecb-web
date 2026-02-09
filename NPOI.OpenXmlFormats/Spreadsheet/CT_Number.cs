using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000200 RID: 512
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Number
	{
		// Token: 0x060013A0 RID: 5024 RVA: 0x0002EC0C File Offset: 0x0002CE0C
		public CT_Number()
		{
			this.xField = new List<CT_X>();
			this.tplsField = new List<CT_Tuples>();
			this.iField = false;
			this.unField = false;
			this.stField = false;
			this.bField = false;
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x0002EC46 File Offset: 0x0002CE46
		// (set) Token: 0x060013A2 RID: 5026 RVA: 0x0002EC4E File Offset: 0x0002CE4E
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

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x0002EC57 File Offset: 0x0002CE57
		// (set) Token: 0x060013A4 RID: 5028 RVA: 0x0002EC5F File Offset: 0x0002CE5F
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

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x0002EC68 File Offset: 0x0002CE68
		// (set) Token: 0x060013A6 RID: 5030 RVA: 0x0002EC70 File Offset: 0x0002CE70
		[XmlAttribute]
		public double v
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

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x0002EC79 File Offset: 0x0002CE79
		// (set) Token: 0x060013A8 RID: 5032 RVA: 0x0002EC81 File Offset: 0x0002CE81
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

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x0002EC8A File Offset: 0x0002CE8A
		// (set) Token: 0x060013AA RID: 5034 RVA: 0x0002EC92 File Offset: 0x0002CE92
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

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x0002EC9B File Offset: 0x0002CE9B
		// (set) Token: 0x060013AC RID: 5036 RVA: 0x0002ECA3 File Offset: 0x0002CEA3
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

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x0002ECAC File Offset: 0x0002CEAC
		// (set) Token: 0x060013AE RID: 5038 RVA: 0x0002ECB4 File Offset: 0x0002CEB4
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

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060013AF RID: 5039 RVA: 0x0002ECBD File Offset: 0x0002CEBD
		// (set) Token: 0x060013B0 RID: 5040 RVA: 0x0002ECC5 File Offset: 0x0002CEC5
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

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060013B1 RID: 5041 RVA: 0x0002ECCE File Offset: 0x0002CECE
		// (set) Token: 0x060013B2 RID: 5042 RVA: 0x0002ECD6 File Offset: 0x0002CED6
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

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060013B3 RID: 5043 RVA: 0x0002ECDF File Offset: 0x0002CEDF
		// (set) Token: 0x060013B4 RID: 5044 RVA: 0x0002ECE7 File Offset: 0x0002CEE7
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

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060013B5 RID: 5045 RVA: 0x0002ECF0 File Offset: 0x0002CEF0
		// (set) Token: 0x060013B6 RID: 5046 RVA: 0x0002ECF8 File Offset: 0x0002CEF8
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

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x0002ED01 File Offset: 0x0002CF01
		// (set) Token: 0x060013B8 RID: 5048 RVA: 0x0002ED09 File Offset: 0x0002CF09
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

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x0002ED12 File Offset: 0x0002CF12
		// (set) Token: 0x060013BA RID: 5050 RVA: 0x0002ED1A File Offset: 0x0002CF1A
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

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x0002ED23 File Offset: 0x0002CF23
		// (set) Token: 0x060013BC RID: 5052 RVA: 0x0002ED2B File Offset: 0x0002CF2B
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

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x0002ED34 File Offset: 0x0002CF34
		// (set) Token: 0x060013BE RID: 5054 RVA: 0x0002ED3C File Offset: 0x0002CF3C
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

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x0002ED45 File Offset: 0x0002CF45
		// (set) Token: 0x060013C0 RID: 5056 RVA: 0x0002ED4D File Offset: 0x0002CF4D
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

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x0002ED56 File Offset: 0x0002CF56
		// (set) Token: 0x060013C2 RID: 5058 RVA: 0x0002ED5E File Offset: 0x0002CF5E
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

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x0002ED67 File Offset: 0x0002CF67
		// (set) Token: 0x060013C4 RID: 5060 RVA: 0x0002ED6F File Offset: 0x0002CF6F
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

		// Token: 0x060013C5 RID: 5061 RVA: 0x0002ED78 File Offset: 0x0002CF78
		public static CT_Number Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Number ct_Number = new CT_Number();
			if (node.Attributes["v"] != null)
			{
				ct_Number.v = XmlHelper.ReadDouble(node.Attributes["v"]);
			}
			if (node.Attributes["u"] != null)
			{
				ct_Number.u = XmlHelper.ReadBool(node.Attributes["u"]);
			}
			if (node.Attributes["f"] != null)
			{
				ct_Number.f = XmlHelper.ReadBool(node.Attributes["f"]);
			}
			ct_Number.c = XmlHelper.ReadString(node.Attributes["c"]);
			if (node.Attributes["cp"] != null)
			{
				ct_Number.cp = XmlHelper.ReadUInt(node.Attributes["cp"]);
			}
			if (node.Attributes["in"] != null)
			{
				ct_Number.@in = XmlHelper.ReadUInt(node.Attributes["in"]);
			}
			ct_Number.bc = XmlHelper.ReadBytes(node.Attributes["bc"]);
			ct_Number.fc = XmlHelper.ReadBytes(node.Attributes["fc"]);
			if (node.Attributes["i"] != null)
			{
				ct_Number.i = XmlHelper.ReadBool(node.Attributes["i"]);
			}
			if (node.Attributes["un"] != null)
			{
				ct_Number.un = XmlHelper.ReadBool(node.Attributes["un"]);
			}
			if (node.Attributes["st"] != null)
			{
				ct_Number.st = XmlHelper.ReadBool(node.Attributes["st"]);
			}
			if (node.Attributes["b"] != null)
			{
				ct_Number.b = XmlHelper.ReadBool(node.Attributes["b"]);
			}
			ct_Number.tpls = new List<CT_Tuples>();
			ct_Number.x = new List<CT_X>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tpls")
				{
					ct_Number.tpls.Add(CT_Tuples.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "x")
				{
					ct_Number.x.Add(CT_X.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Number;
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0002F01C File Offset: 0x0002D21C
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

		// Token: 0x04000AD5 RID: 2773
		private List<CT_Tuples> tplsField;

		// Token: 0x04000AD6 RID: 2774
		private List<CT_X> xField;

		// Token: 0x04000AD7 RID: 2775
		private double vField;

		// Token: 0x04000AD8 RID: 2776
		private bool uField;

		// Token: 0x04000AD9 RID: 2777
		private bool uFieldSpecified;

		// Token: 0x04000ADA RID: 2778
		private bool fField;

		// Token: 0x04000ADB RID: 2779
		private bool fFieldSpecified;

		// Token: 0x04000ADC RID: 2780
		private string cField;

		// Token: 0x04000ADD RID: 2781
		private uint cpField;

		// Token: 0x04000ADE RID: 2782
		private bool cpFieldSpecified;

		// Token: 0x04000ADF RID: 2783
		private uint inField;

		// Token: 0x04000AE0 RID: 2784
		private bool inFieldSpecified;

		// Token: 0x04000AE1 RID: 2785
		private byte[] bcField;

		// Token: 0x04000AE2 RID: 2786
		private byte[] fcField;

		// Token: 0x04000AE3 RID: 2787
		private bool iField;

		// Token: 0x04000AE4 RID: 2788
		private bool unField;

		// Token: 0x04000AE5 RID: 2789
		private bool stField;

		// Token: 0x04000AE6 RID: 2790
		private bool bField;
	}
}
