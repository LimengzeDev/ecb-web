using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000277 RID: 631
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Cell
	{
		// Token: 0x06001B78 RID: 7032 RVA: 0x00041D70 File Offset: 0x0003FF70
		public static CT_Cell Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Cell ct_Cell = new CT_Cell();
			ct_Cell.r = XmlHelper.ReadString(node.Attributes["r"]);
			ct_Cell.s = XmlHelper.ReadUInt(node.Attributes["s"]);
			if (node.Attributes["t"] != null)
			{
				ct_Cell.t = (ST_CellType)Enum.Parse(typeof(ST_CellType), node.Attributes["t"].Value);
			}
			ct_Cell.cm = XmlHelper.ReadUInt(node.Attributes["cm"]);
			ct_Cell.vm = XmlHelper.ReadUInt(node.Attributes["vm"]);
			ct_Cell.ph = XmlHelper.ReadBool(node.Attributes["ph"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "f")
				{
					ct_Cell.f = CT_CellFormula.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "v")
				{
					ct_Cell.v = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "is")
				{
					ct_Cell.@is = CT_Rst.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Cell.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Cell;
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x00041F20 File Offset: 0x00040120
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r", this.r);
			XmlHelper.WriteAttribute(sw, "s", this.s);
			if (this.t != ST_CellType.n)
			{
				XmlHelper.WriteAttribute(sw, "t", this.t.ToString());
			}
			XmlHelper.WriteAttribute(sw, "cm", this.cm);
			XmlHelper.WriteAttribute(sw, "vm", this.vm);
			XmlHelper.WriteAttribute(sw, "ph", this.ph, false);
			if (this.f == null && this.v == null && this.@is == null && this.extLstField == null)
			{
				sw.Write("/>");
				return;
			}
			sw.Write(">");
			if (this.f != null)
			{
				this.f.Write(sw, "f");
			}
			if (this.v != null)
			{
				sw.Write(string.Format("<v>{0}</v>", XmlHelper.EncodeXml(this.v)));
			}
			if (this.@is != null)
			{
				this.@is.Write(sw, "is");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x00042070 File Offset: 0x00040270
		public void Set(CT_Cell cell)
		{
			this.fField = cell.fField;
			this.vField = cell.vField;
			this.isField = cell.isField;
			this.extLstField = cell.extLstField;
			this.rField = cell.rField;
			this.sField = cell.sField;
			this.tField = cell.tField;
			this.cmField = cell.cmField;
			this.vmField = cell.vmField;
			this.phField = cell.phField;
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x000420F8 File Offset: 0x000402F8
		public bool IsSetT()
		{
			return this.tField != ST_CellType.n;
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x00042124 File Offset: 0x00040324
		public bool IsSetS()
		{
			return this.sField != 0U;
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x0004214D File Offset: 0x0004034D
		public bool IsSetF()
		{
			return this.fField != null;
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x0004215B File Offset: 0x0004035B
		public bool IsSetV()
		{
			return this.vField != null;
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x00042169 File Offset: 0x00040369
		public bool IsSetIs()
		{
			return this.isField != null;
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x00042177 File Offset: 0x00040377
		public bool IsSetR()
		{
			return this.rField != null;
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x00042185 File Offset: 0x00040385
		public void unsetF()
		{
			this.fField = null;
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x0004218E File Offset: 0x0004038E
		public void unsetV()
		{
			this.vField = null;
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x00042197 File Offset: 0x00040397
		public void unsetS()
		{
			this.sField = new uint?(0U);
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x000421A5 File Offset: 0x000403A5
		public void unsetT()
		{
			this.tField = new ST_CellType?(ST_CellType.n);
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x000421B3 File Offset: 0x000403B3
		public void unsetIs()
		{
			this.isField = null;
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x000421BC File Offset: 0x000403BC
		public void unsetR()
		{
			this.rField = null;
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06001B87 RID: 7047 RVA: 0x000421C5 File Offset: 0x000403C5
		// (set) Token: 0x06001B88 RID: 7048 RVA: 0x000421CD File Offset: 0x000403CD
		[XmlElement]
		public CT_CellFormula f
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

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06001B89 RID: 7049 RVA: 0x000421D6 File Offset: 0x000403D6
		// (set) Token: 0x06001B8A RID: 7050 RVA: 0x000421DE File Offset: 0x000403DE
		[XmlElement]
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

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06001B8B RID: 7051 RVA: 0x000421E7 File Offset: 0x000403E7
		// (set) Token: 0x06001B8C RID: 7052 RVA: 0x000421EF File Offset: 0x000403EF
		[XmlElement("is")]
		public CT_Rst @is
		{
			get
			{
				return this.isField;
			}
			set
			{
				this.isField = value;
			}
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06001B8D RID: 7053 RVA: 0x000421F8 File Offset: 0x000403F8
		// (set) Token: 0x06001B8E RID: 7054 RVA: 0x00042200 File Offset: 0x00040400
		[XmlElement]
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06001B8F RID: 7055 RVA: 0x00042209 File Offset: 0x00040409
		// (set) Token: 0x06001B90 RID: 7056 RVA: 0x00042211 File Offset: 0x00040411
		[XmlAttribute]
		public string r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x0004221A File Offset: 0x0004041A
		// (set) Token: 0x06001B92 RID: 7058 RVA: 0x00042236 File Offset: 0x00040436
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint s
		{
			get
			{
				if (this.sField != null)
				{
					return this.sField.Value;
				}
				return 0U;
			}
			set
			{
				this.sField = new uint?(value);
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x00042244 File Offset: 0x00040444
		// (set) Token: 0x06001B94 RID: 7060 RVA: 0x00042260 File Offset: 0x00040460
		[XmlAttribute]
		[DefaultValue(ST_CellType.n)]
		public ST_CellType t
		{
			get
			{
				if (this.tField != null)
				{
					return this.tField.Value;
				}
				return ST_CellType.n;
			}
			set
			{
				this.tField = new ST_CellType?(value);
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x0004226E File Offset: 0x0004046E
		// (set) Token: 0x06001B96 RID: 7062 RVA: 0x0004228A File Offset: 0x0004048A
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint cm
		{
			get
			{
				if (this.cmField != null)
				{
					return this.cmField.Value;
				}
				return 0U;
			}
			set
			{
				this.cmField = new uint?(value);
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x00042298 File Offset: 0x00040498
		// (set) Token: 0x06001B98 RID: 7064 RVA: 0x000422B4 File Offset: 0x000404B4
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint vm
		{
			get
			{
				if (this.vmField != null)
				{
					return this.vmField.Value;
				}
				return 0U;
			}
			set
			{
				this.vmField = new uint?(value);
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x000422C2 File Offset: 0x000404C2
		// (set) Token: 0x06001B9A RID: 7066 RVA: 0x000422DE File Offset: 0x000404DE
		[DefaultValue(false)]
		[XmlAttribute]
		public bool ph
		{
			get
			{
				return this.phField != null && this.phField.Value;
			}
			set
			{
				this.phField = new bool?(value);
			}
		}

		// Token: 0x04000E6B RID: 3691
		private CT_CellFormula fField;

		// Token: 0x04000E6C RID: 3692
		private string vField;

		// Token: 0x04000E6D RID: 3693
		private CT_Rst isField;

		// Token: 0x04000E6E RID: 3694
		private CT_ExtensionList extLstField;

		// Token: 0x04000E6F RID: 3695
		private string rField;

		// Token: 0x04000E70 RID: 3696
		private uint? sField = null;

		// Token: 0x04000E71 RID: 3697
		private ST_CellType? tField = null;

		// Token: 0x04000E72 RID: 3698
		private uint? cmField = null;

		// Token: 0x04000E73 RID: 3699
		private uint? vmField = null;

		// Token: 0x04000E74 RID: 3700
		private bool? phField = null;
	}
}
