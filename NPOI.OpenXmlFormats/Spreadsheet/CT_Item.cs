using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200022B RID: 555
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_Item
	{
		// Token: 0x060016FB RID: 5883 RVA: 0x0003702C File Offset: 0x0003522C
		public static CT_Item Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Item ct_Item = new CT_Item();
			ct_Item.n = XmlHelper.ReadString(node.Attributes["n"]);
			if (node.Attributes["t"] != null)
			{
				ct_Item.t = (ST_ItemType)Enum.Parse(typeof(ST_ItemType), node.Attributes["t"].Value);
			}
			if (node.Attributes["h"] != null)
			{
				ct_Item.h = XmlHelper.ReadBool(node.Attributes["h"]);
			}
			if (node.Attributes["s"] != null)
			{
				ct_Item.s = XmlHelper.ReadBool(node.Attributes["s"]);
			}
			if (node.Attributes["sd"] != null)
			{
				ct_Item.sd = XmlHelper.ReadBool(node.Attributes["sd"]);
			}
			if (node.Attributes["f"] != null)
			{
				ct_Item.f = XmlHelper.ReadBool(node.Attributes["f"]);
			}
			if (node.Attributes["m"] != null)
			{
				ct_Item.m = XmlHelper.ReadBool(node.Attributes["m"]);
			}
			if (node.Attributes["c"] != null)
			{
				ct_Item.c = XmlHelper.ReadBool(node.Attributes["c"]);
			}
			if (node.Attributes["x"] != null)
			{
				ct_Item.x = XmlHelper.ReadUInt(node.Attributes["x"]);
			}
			if (node.Attributes["d"] != null)
			{
				ct_Item.d = XmlHelper.ReadBool(node.Attributes["d"]);
			}
			if (node.Attributes["e"] != null)
			{
				ct_Item.e = XmlHelper.ReadBool(node.Attributes["e"]);
			}
			return ct_Item;
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x00037238 File Offset: 0x00035438
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "n", this.n);
			XmlHelper.WriteAttribute(sw, "t", this.t.ToString());
			XmlHelper.WriteAttribute(sw, "h", this.h);
			XmlHelper.WriteAttribute(sw, "s", this.s);
			XmlHelper.WriteAttribute(sw, "sd", this.sd);
			XmlHelper.WriteAttribute(sw, "f", this.f);
			XmlHelper.WriteAttribute(sw, "m", this.m);
			XmlHelper.WriteAttribute(sw, "c", this.c);
			XmlHelper.WriteAttribute(sw, "x", this.x);
			XmlHelper.WriteAttribute(sw, "d", this.d);
			XmlHelper.WriteAttribute(sw, "e", this.e);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x00037338 File Offset: 0x00035538
		public CT_Item()
		{
			this.tField = ST_ItemType.data;
			this.hField = false;
			this.sField = false;
			this.sdField = true;
			this.fField = false;
			this.mField = false;
			this.cField = false;
			this.dField = false;
			this.eField = true;
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x060016FE RID: 5886 RVA: 0x0003738A File Offset: 0x0003558A
		// (set) Token: 0x060016FF RID: 5887 RVA: 0x00037392 File Offset: 0x00035592
		[XmlAttribute]
		public string n
		{
			get
			{
				return this.nField;
			}
			set
			{
				this.nField = value;
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001700 RID: 5888 RVA: 0x0003739B File Offset: 0x0003559B
		// (set) Token: 0x06001701 RID: 5889 RVA: 0x000373A3 File Offset: 0x000355A3
		[XmlAttribute]
		[DefaultValue(ST_ItemType.data)]
		public ST_ItemType t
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

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001702 RID: 5890 RVA: 0x000373AC File Offset: 0x000355AC
		// (set) Token: 0x06001703 RID: 5891 RVA: 0x000373B4 File Offset: 0x000355B4
		[XmlAttribute]
		[DefaultValue(false)]
		public bool h
		{
			get
			{
				return this.hField;
			}
			set
			{
				this.hField = value;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001704 RID: 5892 RVA: 0x000373BD File Offset: 0x000355BD
		// (set) Token: 0x06001705 RID: 5893 RVA: 0x000373C5 File Offset: 0x000355C5
		[DefaultValue(false)]
		[XmlAttribute]
		public bool s
		{
			get
			{
				return this.sField;
			}
			set
			{
				this.sField = value;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001706 RID: 5894 RVA: 0x000373CE File Offset: 0x000355CE
		// (set) Token: 0x06001707 RID: 5895 RVA: 0x000373D6 File Offset: 0x000355D6
		[XmlAttribute]
		[DefaultValue(true)]
		public bool sd
		{
			get
			{
				return this.sdField;
			}
			set
			{
				this.sdField = value;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001708 RID: 5896 RVA: 0x000373DF File Offset: 0x000355DF
		// (set) Token: 0x06001709 RID: 5897 RVA: 0x000373E7 File Offset: 0x000355E7
		[XmlAttribute]
		[DefaultValue(false)]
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

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x0600170A RID: 5898 RVA: 0x000373F0 File Offset: 0x000355F0
		// (set) Token: 0x0600170B RID: 5899 RVA: 0x000373F8 File Offset: 0x000355F8
		[XmlAttribute]
		[DefaultValue(false)]
		public bool m
		{
			get
			{
				return this.mField;
			}
			set
			{
				this.mField = value;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x0600170C RID: 5900 RVA: 0x00037401 File Offset: 0x00035601
		// (set) Token: 0x0600170D RID: 5901 RVA: 0x00037409 File Offset: 0x00035609
		[XmlAttribute]
		[DefaultValue(false)]
		public bool c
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

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x0600170E RID: 5902 RVA: 0x00037412 File Offset: 0x00035612
		// (set) Token: 0x0600170F RID: 5903 RVA: 0x0003741A File Offset: 0x0003561A
		[XmlAttribute]
		public uint x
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

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001710 RID: 5904 RVA: 0x00037423 File Offset: 0x00035623
		// (set) Token: 0x06001711 RID: 5905 RVA: 0x0003742B File Offset: 0x0003562B
		[XmlIgnore]
		public bool xSpecified
		{
			get
			{
				return this.xFieldSpecified;
			}
			set
			{
				this.xFieldSpecified = value;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001712 RID: 5906 RVA: 0x00037434 File Offset: 0x00035634
		// (set) Token: 0x06001713 RID: 5907 RVA: 0x0003743C File Offset: 0x0003563C
		[XmlAttribute]
		[DefaultValue(false)]
		public bool d
		{
			get
			{
				return this.dField;
			}
			set
			{
				this.dField = value;
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001714 RID: 5908 RVA: 0x00037445 File Offset: 0x00035645
		// (set) Token: 0x06001715 RID: 5909 RVA: 0x0003744D File Offset: 0x0003564D
		[XmlAttribute]
		[DefaultValue(true)]
		public bool e
		{
			get
			{
				return this.eField;
			}
			set
			{
				this.eField = value;
			}
		}

		// Token: 0x04000C4E RID: 3150
		private string nField;

		// Token: 0x04000C4F RID: 3151
		private ST_ItemType tField;

		// Token: 0x04000C50 RID: 3152
		private bool hField;

		// Token: 0x04000C51 RID: 3153
		private bool sField;

		// Token: 0x04000C52 RID: 3154
		private bool sdField;

		// Token: 0x04000C53 RID: 3155
		private bool fField;

		// Token: 0x04000C54 RID: 3156
		private bool mField;

		// Token: 0x04000C55 RID: 3157
		private bool cField;

		// Token: 0x04000C56 RID: 3158
		private uint xField;

		// Token: 0x04000C57 RID: 3159
		private bool xFieldSpecified;

		// Token: 0x04000C58 RID: 3160
		private bool dField;

		// Token: 0x04000C59 RID: 3161
		private bool eField;
	}
}
