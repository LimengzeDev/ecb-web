using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001FF RID: 511
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_Missing
	{
		// Token: 0x0600137B RID: 4987 RVA: 0x0002E6A1 File Offset: 0x0002C8A1
		public CT_Missing()
		{
			this.xField = new List<CT_X>();
			this.tplsField = new List<CT_Tuples>();
			this.iField = false;
			this.unField = false;
			this.stField = false;
			this.bField = false;
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600137C RID: 4988 RVA: 0x0002E6DB File Offset: 0x0002C8DB
		// (set) Token: 0x0600137D RID: 4989 RVA: 0x0002E6E3 File Offset: 0x0002C8E3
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

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x0002E6EC File Offset: 0x0002C8EC
		// (set) Token: 0x0600137F RID: 4991 RVA: 0x0002E6F4 File Offset: 0x0002C8F4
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

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001380 RID: 4992 RVA: 0x0002E6FD File Offset: 0x0002C8FD
		// (set) Token: 0x06001381 RID: 4993 RVA: 0x0002E705 File Offset: 0x0002C905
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

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x0002E70E File Offset: 0x0002C90E
		// (set) Token: 0x06001383 RID: 4995 RVA: 0x0002E716 File Offset: 0x0002C916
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

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001384 RID: 4996 RVA: 0x0002E71F File Offset: 0x0002C91F
		// (set) Token: 0x06001385 RID: 4997 RVA: 0x0002E727 File Offset: 0x0002C927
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

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x0002E730 File Offset: 0x0002C930
		// (set) Token: 0x06001387 RID: 4999 RVA: 0x0002E738 File Offset: 0x0002C938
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

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x0002E741 File Offset: 0x0002C941
		// (set) Token: 0x06001389 RID: 5001 RVA: 0x0002E749 File Offset: 0x0002C949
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

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x0600138A RID: 5002 RVA: 0x0002E752 File Offset: 0x0002C952
		// (set) Token: 0x0600138B RID: 5003 RVA: 0x0002E75A File Offset: 0x0002C95A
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

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x0002E763 File Offset: 0x0002C963
		// (set) Token: 0x0600138D RID: 5005 RVA: 0x0002E76B File Offset: 0x0002C96B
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

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x0002E774 File Offset: 0x0002C974
		// (set) Token: 0x0600138F RID: 5007 RVA: 0x0002E77C File Offset: 0x0002C97C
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

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x0002E785 File Offset: 0x0002C985
		// (set) Token: 0x06001391 RID: 5009 RVA: 0x0002E78D File Offset: 0x0002C98D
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

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06001392 RID: 5010 RVA: 0x0002E796 File Offset: 0x0002C996
		// (set) Token: 0x06001393 RID: 5011 RVA: 0x0002E79E File Offset: 0x0002C99E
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

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001394 RID: 5012 RVA: 0x0002E7A7 File Offset: 0x0002C9A7
		// (set) Token: 0x06001395 RID: 5013 RVA: 0x0002E7AF File Offset: 0x0002C9AF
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

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06001396 RID: 5014 RVA: 0x0002E7B8 File Offset: 0x0002C9B8
		// (set) Token: 0x06001397 RID: 5015 RVA: 0x0002E7C0 File Offset: 0x0002C9C0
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

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06001398 RID: 5016 RVA: 0x0002E7C9 File Offset: 0x0002C9C9
		// (set) Token: 0x06001399 RID: 5017 RVA: 0x0002E7D1 File Offset: 0x0002C9D1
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

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x0600139A RID: 5018 RVA: 0x0002E7DA File Offset: 0x0002C9DA
		// (set) Token: 0x0600139B RID: 5019 RVA: 0x0002E7E2 File Offset: 0x0002C9E2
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

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x0600139C RID: 5020 RVA: 0x0002E7EB File Offset: 0x0002C9EB
		// (set) Token: 0x0600139D RID: 5021 RVA: 0x0002E7F3 File Offset: 0x0002C9F3
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x0600139E RID: 5022 RVA: 0x0002E7FC File Offset: 0x0002C9FC
		public static CT_Missing Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Missing ct_Missing = new CT_Missing();
			if (node.Attributes["u"] != null)
			{
				ct_Missing.u = XmlHelper.ReadBool(node.Attributes["u"]);
			}
			if (node.Attributes["f"] != null)
			{
				ct_Missing.f = XmlHelper.ReadBool(node.Attributes["f"]);
			}
			ct_Missing.c = XmlHelper.ReadString(node.Attributes["c"]);
			if (node.Attributes["cp"] != null)
			{
				ct_Missing.cp = XmlHelper.ReadUInt(node.Attributes["cp"]);
			}
			if (node.Attributes["in"] != null)
			{
				ct_Missing.@in = XmlHelper.ReadUInt(node.Attributes["in"]);
			}
			ct_Missing.bc = XmlHelper.ReadBytes(node.Attributes["bc"]);
			ct_Missing.fc = XmlHelper.ReadBytes(node.Attributes["fc"]);
			if (node.Attributes["i"] != null)
			{
				ct_Missing.i = XmlHelper.ReadBool(node.Attributes["i"]);
			}
			if (node.Attributes["un"] != null)
			{
				ct_Missing.un = XmlHelper.ReadBool(node.Attributes["un"]);
			}
			if (node.Attributes["st"] != null)
			{
				ct_Missing.st = XmlHelper.ReadBool(node.Attributes["st"]);
			}
			if (node.Attributes["b"] != null)
			{
				ct_Missing.b = XmlHelper.ReadBool(node.Attributes["b"]);
			}
			ct_Missing.tpls = new List<CT_Tuples>();
			ct_Missing.x = new List<CT_X>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tpls")
				{
					ct_Missing.tpls.Add(CT_Tuples.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "x")
				{
					ct_Missing.x.Add(CT_X.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Missing;
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x0002EA74 File Offset: 0x0002CC74
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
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

		// Token: 0x04000AC4 RID: 2756
		private List<CT_Tuples> tplsField;

		// Token: 0x04000AC5 RID: 2757
		private List<CT_X> xField;

		// Token: 0x04000AC6 RID: 2758
		private bool uField;

		// Token: 0x04000AC7 RID: 2759
		private bool uFieldSpecified;

		// Token: 0x04000AC8 RID: 2760
		private bool fField;

		// Token: 0x04000AC9 RID: 2761
		private bool fFieldSpecified;

		// Token: 0x04000ACA RID: 2762
		private string cField;

		// Token: 0x04000ACB RID: 2763
		private uint cpField;

		// Token: 0x04000ACC RID: 2764
		private bool cpFieldSpecified;

		// Token: 0x04000ACD RID: 2765
		private uint inField;

		// Token: 0x04000ACE RID: 2766
		private bool inFieldSpecified;

		// Token: 0x04000ACF RID: 2767
		private byte[] bcField;

		// Token: 0x04000AD0 RID: 2768
		private byte[] fcField;

		// Token: 0x04000AD1 RID: 2769
		private bool iField;

		// Token: 0x04000AD2 RID: 2770
		private bool unField;

		// Token: 0x04000AD3 RID: 2771
		private bool stField;

		// Token: 0x04000AD4 RID: 2772
		private bool bField;
	}
}
