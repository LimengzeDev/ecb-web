using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004EB RID: 1259
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellFormula
	{
		// Token: 0x0600318E RID: 12686 RVA: 0x0007CD14 File Offset: 0x0007AF14
		public static CT_CellFormula Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CellFormula ct_CellFormula = new CT_CellFormula();
			if (node.Attributes["t"] != null)
			{
				ct_CellFormula.t = (ST_CellFormulaType)Enum.Parse(typeof(ST_CellFormulaType), node.Attributes["t"].Value);
			}
			else
			{
				ct_CellFormula.t = ST_CellFormulaType.normal;
			}
			ct_CellFormula.aca = XmlHelper.ReadBool(node.Attributes["aca"]);
			ct_CellFormula.@ref = XmlHelper.ReadString(node.Attributes["ref"]);
			ct_CellFormula.dt2D = XmlHelper.ReadBool(node.Attributes["dt2D"]);
			ct_CellFormula.dtr = XmlHelper.ReadBool(node.Attributes["dtr"]);
			ct_CellFormula.del1 = XmlHelper.ReadBool(node.Attributes["del1"]);
			ct_CellFormula.del2 = XmlHelper.ReadBool(node.Attributes["del2"]);
			ct_CellFormula.r1 = XmlHelper.ReadString(node.Attributes["r1"]);
			ct_CellFormula.r2 = XmlHelper.ReadString(node.Attributes["r2"]);
			ct_CellFormula.ca = XmlHelper.ReadBool(node.Attributes["ca"]);
			ct_CellFormula.si = XmlHelper.ReadUInt(node.Attributes["si"]);
			ct_CellFormula.bx = XmlHelper.ReadBool(node.Attributes["bx"]);
			ct_CellFormula.Value = node.InnerText.Replace("\r", "");
			return ct_CellFormula;
		}

		// Token: 0x0600318F RID: 12687 RVA: 0x0007CEBC File Offset: 0x0007B0BC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (this.t != ST_CellFormulaType.normal)
			{
				XmlHelper.WriteAttribute(sw, "t", this.t.ToString());
			}
			XmlHelper.WriteAttribute(sw, "aca", this.aca, false);
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			XmlHelper.WriteAttribute(sw, "dt2D", this.dt2D, false);
			XmlHelper.WriteAttribute(sw, "dtr", this.dtr, false);
			XmlHelper.WriteAttribute(sw, "del1", this.del1, false);
			XmlHelper.WriteAttribute(sw, "del2", this.del2, false);
			XmlHelper.WriteAttribute(sw, "r1", this.r1);
			XmlHelper.WriteAttribute(sw, "r2", this.r2);
			XmlHelper.WriteAttribute(sw, "ca", this.ca, false);
			if (this.t != ST_CellFormulaType.normal)
			{
				XmlHelper.WriteAttribute(sw, "si", this.si, true);
			}
			XmlHelper.WriteAttribute(sw, "bx", this.bx, false);
			if (!string.IsNullOrEmpty(this.valueField))
			{
				sw.Write(">");
				sw.Write(XmlHelper.EncodeXml(this.valueField));
				sw.Write(string.Format("</{0}>", nodeName));
				return;
			}
			sw.Write("/>");
		}

		// Token: 0x06003190 RID: 12688 RVA: 0x0007D010 File Offset: 0x0007B210
		public CT_CellFormula()
		{
			this.tField = ST_CellFormulaType.normal;
			this.acaField = false;
			this.dt2DField = false;
			this.dtrField = false;
			this.del1Field = false;
			this.del2Field = false;
			this.caField = false;
			this.bxField = false;
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x0007D050 File Offset: 0x0007B250
		public bool isSetRef()
		{
			return this.refField != null;
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x0007D060 File Offset: 0x0007B260
		public CT_CellFormula Copy()
		{
			return new CT_CellFormula
			{
				acaField = this.acaField,
				bxField = this.bxField,
				caField = this.caField,
				del1Field = this.del1Field,
				del2Field = this.del2Field,
				dt2DField = this.dt2DField,
				dtrField = this.dtrField,
				r1Field = this.r1Field,
				r2Field = this.r2Field,
				refField = this.refField,
				siField = this.siField,
				siFieldSpecified = this.siFieldSpecified,
				tField = this.tField,
				valueField = this.valueField
			};
		}

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x06003193 RID: 12691 RVA: 0x0007D11C File Offset: 0x0007B31C
		// (set) Token: 0x06003194 RID: 12692 RVA: 0x0007D124 File Offset: 0x0007B324
		[XmlAttribute]
		[DefaultValue(ST_CellFormulaType.normal)]
		public ST_CellFormulaType t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x06003195 RID: 12693 RVA: 0x0007D12D File Offset: 0x0007B32D
		// (set) Token: 0x06003196 RID: 12694 RVA: 0x0007D135 File Offset: 0x0007B335
		[XmlAttribute]
		[DefaultValue(false)]
		public bool aca
		{
			get
			{
				return this.acaField;
			}
			set
			{
				this.acaField = value;
			}
		}

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x06003197 RID: 12695 RVA: 0x0007D13E File Offset: 0x0007B33E
		// (set) Token: 0x06003198 RID: 12696 RVA: 0x0007D146 File Offset: 0x0007B346
		[XmlAttribute]
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x06003199 RID: 12697 RVA: 0x0007D14F File Offset: 0x0007B34F
		// (set) Token: 0x0600319A RID: 12698 RVA: 0x0007D157 File Offset: 0x0007B357
		[DefaultValue(false)]
		[XmlAttribute]
		public bool dt2D
		{
			get
			{
				return this.dt2DField;
			}
			set
			{
				this.dt2DField = value;
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x0600319B RID: 12699 RVA: 0x0007D160 File Offset: 0x0007B360
		// (set) Token: 0x0600319C RID: 12700 RVA: 0x0007D168 File Offset: 0x0007B368
		[XmlAttribute]
		[DefaultValue(false)]
		public bool dtr
		{
			get
			{
				return this.dtrField;
			}
			set
			{
				this.dtrField = value;
			}
		}

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x0600319D RID: 12701 RVA: 0x0007D171 File Offset: 0x0007B371
		// (set) Token: 0x0600319E RID: 12702 RVA: 0x0007D179 File Offset: 0x0007B379
		[DefaultValue(false)]
		[XmlAttribute]
		public bool del1
		{
			get
			{
				return this.del1Field;
			}
			set
			{
				this.del1Field = value;
			}
		}

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x0600319F RID: 12703 RVA: 0x0007D182 File Offset: 0x0007B382
		// (set) Token: 0x060031A0 RID: 12704 RVA: 0x0007D18A File Offset: 0x0007B38A
		[XmlAttribute]
		[DefaultValue(false)]
		public bool del2
		{
			get
			{
				return this.del2Field;
			}
			set
			{
				this.del2Field = value;
			}
		}

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x060031A1 RID: 12705 RVA: 0x0007D193 File Offset: 0x0007B393
		// (set) Token: 0x060031A2 RID: 12706 RVA: 0x0007D19B File Offset: 0x0007B39B
		[XmlAttribute]
		public string r1
		{
			get
			{
				return this.r1Field;
			}
			set
			{
				this.r1Field = value;
			}
		}

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x060031A3 RID: 12707 RVA: 0x0007D1A4 File Offset: 0x0007B3A4
		// (set) Token: 0x060031A4 RID: 12708 RVA: 0x0007D1AC File Offset: 0x0007B3AC
		[XmlAttribute]
		public string r2
		{
			get
			{
				return this.r2Field;
			}
			set
			{
				this.r2Field = value;
			}
		}

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x060031A5 RID: 12709 RVA: 0x0007D1B5 File Offset: 0x0007B3B5
		// (set) Token: 0x060031A6 RID: 12710 RVA: 0x0007D1BD File Offset: 0x0007B3BD
		[DefaultValue(false)]
		public bool ca
		{
			get
			{
				return this.caField;
			}
			set
			{
				this.caField = value;
			}
		}

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x060031A7 RID: 12711 RVA: 0x0007D1C6 File Offset: 0x0007B3C6
		// (set) Token: 0x060031A8 RID: 12712 RVA: 0x0007D1CE File Offset: 0x0007B3CE
		[XmlAttribute]
		public uint si
		{
			get
			{
				return this.siField;
			}
			set
			{
				this.siField = value;
			}
		}

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x060031A9 RID: 12713 RVA: 0x0007D1D7 File Offset: 0x0007B3D7
		// (set) Token: 0x060031AA RID: 12714 RVA: 0x0007D1DF File Offset: 0x0007B3DF
		[XmlIgnore]
		public bool siSpecified
		{
			get
			{
				return this.siFieldSpecified;
			}
			set
			{
				this.siFieldSpecified = value;
			}
		}

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x060031AB RID: 12715 RVA: 0x0007D1E8 File Offset: 0x0007B3E8
		// (set) Token: 0x060031AC RID: 12716 RVA: 0x0007D1F0 File Offset: 0x0007B3F0
		[XmlAttribute]
		[DefaultValue(false)]
		public bool bx
		{
			get
			{
				return this.bxField;
			}
			set
			{
				this.bxField = value;
			}
		}

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x060031AD RID: 12717 RVA: 0x0007D1F9 File Offset: 0x0007B3F9
		// (set) Token: 0x060031AE RID: 12718 RVA: 0x0007D201 File Offset: 0x0007B401
		[XmlText]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x04001FBF RID: 8127
		private ST_CellFormulaType tField;

		// Token: 0x04001FC0 RID: 8128
		private bool acaField;

		// Token: 0x04001FC1 RID: 8129
		private string refField;

		// Token: 0x04001FC2 RID: 8130
		private bool dt2DField;

		// Token: 0x04001FC3 RID: 8131
		private bool dtrField;

		// Token: 0x04001FC4 RID: 8132
		private bool del1Field;

		// Token: 0x04001FC5 RID: 8133
		private bool del2Field;

		// Token: 0x04001FC6 RID: 8134
		private string r1Field;

		// Token: 0x04001FC7 RID: 8135
		private string r2Field;

		// Token: 0x04001FC8 RID: 8136
		private bool caField;

		// Token: 0x04001FC9 RID: 8137
		private uint siField;

		// Token: 0x04001FCA RID: 8138
		private bool siFieldSpecified;

		// Token: 0x04001FCB RID: 8139
		private bool bxField;

		// Token: 0x04001FCC RID: 8140
		private string valueField;
	}
}
