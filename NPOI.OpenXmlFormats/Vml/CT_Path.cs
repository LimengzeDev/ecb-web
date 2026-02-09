using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;
using NPOI.OpenXmlFormats.Vml.Office;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005AF RID: 1455
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Path
	{
		// Token: 0x17001579 RID: 5497
		// (get) Token: 0x060039D4 RID: 14804 RVA: 0x0008B8EF File Offset: 0x00089AEF
		// (set) Token: 0x060039D5 RID: 14805 RVA: 0x0008B8F7 File Offset: 0x00089AF7
		[XmlAttribute]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x1700157A RID: 5498
		// (get) Token: 0x060039D6 RID: 14806 RVA: 0x0008B900 File Offset: 0x00089B00
		// (set) Token: 0x060039D7 RID: 14807 RVA: 0x0008B908 File Offset: 0x00089B08
		[XmlAttribute(Namespace = "urn:schemas-microsoft-com:office:office")]
		public ST_ConnectType connecttype
		{
			get
			{
				return this.connecttypeField;
			}
			set
			{
				this.connecttypeField = value;
			}
		}

		// Token: 0x1700157B RID: 5499
		// (get) Token: 0x060039D8 RID: 14808 RVA: 0x0008B911 File Offset: 0x00089B11
		// (set) Token: 0x060039D9 RID: 14809 RVA: 0x0008B919 File Offset: 0x00089B19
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

		// Token: 0x1700157C RID: 5500
		// (get) Token: 0x060039DA RID: 14810 RVA: 0x0008B922 File Offset: 0x00089B22
		// (set) Token: 0x060039DB RID: 14811 RVA: 0x0008B92A File Offset: 0x00089B2A
		[XmlAttribute]
		public string limo
		{
			get
			{
				return this.limoField;
			}
			set
			{
				this.limoField = value;
			}
		}

		// Token: 0x1700157D RID: 5501
		// (get) Token: 0x060039DC RID: 14812 RVA: 0x0008B933 File Offset: 0x00089B33
		// (set) Token: 0x060039DD RID: 14813 RVA: 0x0008B93B File Offset: 0x00089B3B
		[XmlAttribute]
		public string textboxrect
		{
			get
			{
				return this.textboxrectField;
			}
			set
			{
				this.textboxrectField = value;
			}
		}

		// Token: 0x1700157E RID: 5502
		// (get) Token: 0x060039DE RID: 14814 RVA: 0x0008B944 File Offset: 0x00089B44
		// (set) Token: 0x060039DF RID: 14815 RVA: 0x0008B94C File Offset: 0x00089B4C
		[XmlAttribute]
		public ST_TrueFalse fillok
		{
			get
			{
				return this.fillokField;
			}
			set
			{
				this.fillokField = value;
			}
		}

		// Token: 0x1700157F RID: 5503
		// (get) Token: 0x060039E0 RID: 14816 RVA: 0x0008B955 File Offset: 0x00089B55
		// (set) Token: 0x060039E1 RID: 14817 RVA: 0x0008B95D File Offset: 0x00089B5D
		[XmlIgnore]
		public bool fillokSpecified
		{
			get
			{
				return this.fillokFieldSpecified;
			}
			set
			{
				this.fillokFieldSpecified = value;
			}
		}

		// Token: 0x17001580 RID: 5504
		// (get) Token: 0x060039E2 RID: 14818 RVA: 0x0008B966 File Offset: 0x00089B66
		// (set) Token: 0x060039E3 RID: 14819 RVA: 0x0008B96E File Offset: 0x00089B6E
		[XmlAttribute]
		public ST_TrueFalse strokeok
		{
			get
			{
				return this.strokeokField;
			}
			set
			{
				this.strokeokField = value;
			}
		}

		// Token: 0x17001581 RID: 5505
		// (get) Token: 0x060039E4 RID: 14820 RVA: 0x0008B977 File Offset: 0x00089B77
		// (set) Token: 0x060039E5 RID: 14821 RVA: 0x0008B97F File Offset: 0x00089B7F
		[XmlIgnore]
		public bool strokeokSpecified
		{
			get
			{
				return this.strokeokFieldSpecified;
			}
			set
			{
				this.strokeokFieldSpecified = value;
			}
		}

		// Token: 0x17001582 RID: 5506
		// (get) Token: 0x060039E6 RID: 14822 RVA: 0x0008B988 File Offset: 0x00089B88
		// (set) Token: 0x060039E7 RID: 14823 RVA: 0x0008B990 File Offset: 0x00089B90
		[XmlAttribute]
		public ST_TrueFalse shadowok
		{
			get
			{
				return this.shadowokField;
			}
			set
			{
				this.shadowokField = value;
			}
		}

		// Token: 0x17001583 RID: 5507
		// (get) Token: 0x060039E8 RID: 14824 RVA: 0x0008B999 File Offset: 0x00089B99
		// (set) Token: 0x060039E9 RID: 14825 RVA: 0x0008B9A1 File Offset: 0x00089BA1
		[XmlIgnore]
		public bool shadowokSpecified
		{
			get
			{
				return this.shadowokFieldSpecified;
			}
			set
			{
				this.shadowokFieldSpecified = value;
			}
		}

		// Token: 0x17001584 RID: 5508
		// (get) Token: 0x060039EA RID: 14826 RVA: 0x0008B9AA File Offset: 0x00089BAA
		// (set) Token: 0x060039EB RID: 14827 RVA: 0x0008B9B2 File Offset: 0x00089BB2
		[XmlAttribute]
		public ST_TrueFalse arrowok
		{
			get
			{
				return this.arrowokField;
			}
			set
			{
				this.arrowokField = value;
			}
		}

		// Token: 0x17001585 RID: 5509
		// (get) Token: 0x060039EC RID: 14828 RVA: 0x0008B9BB File Offset: 0x00089BBB
		// (set) Token: 0x060039ED RID: 14829 RVA: 0x0008B9C3 File Offset: 0x00089BC3
		[XmlIgnore]
		public bool arrowokSpecified
		{
			get
			{
				return this.arrowokFieldSpecified;
			}
			set
			{
				this.arrowokFieldSpecified = value;
			}
		}

		// Token: 0x17001586 RID: 5510
		// (get) Token: 0x060039EE RID: 14830 RVA: 0x0008B9CC File Offset: 0x00089BCC
		// (set) Token: 0x060039EF RID: 14831 RVA: 0x0008B9D4 File Offset: 0x00089BD4
		[XmlAttribute]
		public ST_TrueFalse gradientshapeok
		{
			get
			{
				return this.gradientshapeokField;
			}
			set
			{
				this.gradientshapeokField = value;
			}
		}

		// Token: 0x17001587 RID: 5511
		// (get) Token: 0x060039F0 RID: 14832 RVA: 0x0008B9DD File Offset: 0x00089BDD
		// (set) Token: 0x060039F1 RID: 14833 RVA: 0x0008B9E5 File Offset: 0x00089BE5
		[XmlIgnore]
		public bool gradientshapeokSpecified
		{
			get
			{
				return this.gradientshapeokFieldSpecified;
			}
			set
			{
				this.gradientshapeokFieldSpecified = value;
			}
		}

		// Token: 0x17001588 RID: 5512
		// (get) Token: 0x060039F2 RID: 14834 RVA: 0x0008B9EE File Offset: 0x00089BEE
		// (set) Token: 0x060039F3 RID: 14835 RVA: 0x0008B9F6 File Offset: 0x00089BF6
		[XmlAttribute]
		public ST_TrueFalse textpathok
		{
			get
			{
				return this.textpathokField;
			}
			set
			{
				this.textpathokField = value;
			}
		}

		// Token: 0x17001589 RID: 5513
		// (get) Token: 0x060039F4 RID: 14836 RVA: 0x0008B9FF File Offset: 0x00089BFF
		// (set) Token: 0x060039F5 RID: 14837 RVA: 0x0008BA07 File Offset: 0x00089C07
		[XmlIgnore]
		public bool textpathokSpecified
		{
			get
			{
				return this.textpathokFieldSpecified;
			}
			set
			{
				this.textpathokFieldSpecified = value;
			}
		}

		// Token: 0x1700158A RID: 5514
		// (get) Token: 0x060039F6 RID: 14838 RVA: 0x0008BA10 File Offset: 0x00089C10
		// (set) Token: 0x060039F7 RID: 14839 RVA: 0x0008BA18 File Offset: 0x00089C18
		[XmlAttribute]
		public ST_TrueFalse insetpenok
		{
			get
			{
				return this.insetpenokField;
			}
			set
			{
				this.insetpenokField = value;
			}
		}

		// Token: 0x1700158B RID: 5515
		// (get) Token: 0x060039F8 RID: 14840 RVA: 0x0008BA21 File Offset: 0x00089C21
		// (set) Token: 0x060039F9 RID: 14841 RVA: 0x0008BA29 File Offset: 0x00089C29
		[XmlIgnore]
		public bool insetpenokSpecified
		{
			get
			{
				return this.insetpenokFieldSpecified;
			}
			set
			{
				this.insetpenokFieldSpecified = value;
			}
		}

		// Token: 0x1700158C RID: 5516
		// (get) Token: 0x060039FA RID: 14842 RVA: 0x0008BA32 File Offset: 0x00089C32
		// (set) Token: 0x060039FB RID: 14843 RVA: 0x0008BA3A File Offset: 0x00089C3A
		[XmlAttribute]
		public string connectlocs
		{
			get
			{
				return this.connectlocsField;
			}
			set
			{
				this.connectlocsField = value;
			}
		}

		// Token: 0x1700158D RID: 5517
		// (get) Token: 0x060039FC RID: 14844 RVA: 0x0008BA43 File Offset: 0x00089C43
		// (set) Token: 0x060039FD RID: 14845 RVA: 0x0008BA4B File Offset: 0x00089C4B
		[XmlIgnore]
		public bool connectlocsSpecified
		{
			get
			{
				return this.connectlocsFieldSpecified;
			}
			set
			{
				this.connectlocsFieldSpecified = value;
			}
		}

		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x060039FE RID: 14846 RVA: 0x0008BA54 File Offset: 0x00089C54
		// (set) Token: 0x060039FF RID: 14847 RVA: 0x0008BA5C File Offset: 0x00089C5C
		[XmlAttribute]
		public string connectangles
		{
			get
			{
				return this.connectanglesField;
			}
			set
			{
				this.connectanglesField = value;
			}
		}

		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x06003A00 RID: 14848 RVA: 0x0008BA65 File Offset: 0x00089C65
		// (set) Token: 0x06003A01 RID: 14849 RVA: 0x0008BA6D File Offset: 0x00089C6D
		[XmlIgnore]
		public bool connectanglesSpecified
		{
			get
			{
				return this.connectanglesFieldSpecified;
			}
			set
			{
				this.connectanglesFieldSpecified = value;
			}
		}

		// Token: 0x17001590 RID: 5520
		// (get) Token: 0x06003A02 RID: 14850 RVA: 0x0008BA76 File Offset: 0x00089C76
		// (set) Token: 0x06003A03 RID: 14851 RVA: 0x0008BA7E File Offset: 0x00089C7E
		[XmlAttribute(Namespace = "urn:schemas-microsoft-com:office:office")]
		public ST_TrueFalse extrusionok
		{
			get
			{
				return this.extrusionokField;
			}
			set
			{
				this.extrusionokField = value;
			}
		}

		// Token: 0x17001591 RID: 5521
		// (get) Token: 0x06003A04 RID: 14852 RVA: 0x0008BA87 File Offset: 0x00089C87
		// (set) Token: 0x06003A05 RID: 14853 RVA: 0x0008BA8F File Offset: 0x00089C8F
		[XmlIgnore]
		public bool extrusionokSpecified
		{
			get
			{
				return this.extrusionokFieldSpecified;
			}
			set
			{
				this.extrusionokFieldSpecified = value;
			}
		}

		// Token: 0x06003A06 RID: 14854 RVA: 0x0008BA98 File Offset: 0x00089C98
		public static CT_Path Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Path ct_Path = new CT_Path();
			ct_Path.id = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["id"]);
			if (node.Attributes["o:connecttype"] != null)
			{
				ct_Path.connecttype = (ST_ConnectType)Enum.Parse(typeof(ST_ConnectType), node.Attributes["o:connecttype"].Value);
			}
			ct_Path.v = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["v"]);
			ct_Path.limo = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["limo"]);
			ct_Path.textboxrect = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["textboxrect"]);
			if (node.Attributes["fillok"] != null)
			{
				ct_Path.fillok = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["fillok"]);
			}
			if (node.Attributes["strokeok"] != null)
			{
				ct_Path.strokeok = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["strokeok"]);
			}
			if (node.Attributes["shadowok"] != null)
			{
				ct_Path.shadowok = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["shadowok"]);
			}
			if (node.Attributes["arrowok"] != null)
			{
				ct_Path.arrowok = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["arrowok"]);
			}
			if (node.Attributes["gradientshapeok"] != null)
			{
				ct_Path.gradientshapeok = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["gradientshapeok"]);
			}
			if (node.Attributes["textpathok"] != null)
			{
				ct_Path.textpathok = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["textpathok"]);
			}
			if (node.Attributes["insetpenok"] != null)
			{
				ct_Path.insetpenok = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["insetpenok"]);
			}
			ct_Path.connectlocs = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["connectlocs"]);
			ct_Path.connectangles = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["connectangles"]);
			if (node.Attributes["o:extrusionok"] != null)
			{
				ct_Path.extrusionok = NPOI.OpenXmlFormats.Util.XmlHelper.ReadTrueFalse2(node.Attributes["o:extrusionok"]);
			}
			return ct_Path;
		}

		// Token: 0x06003A07 RID: 14855 RVA: 0x0008BCFC File Offset: 0x00089EFC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<v:{0}", nodeName));
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "id", this.id);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "o:connecttype", this.connecttype.ToString());
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "v", this.v);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "limo", this.limo);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "textboxrect", this.textboxrect);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "fillok", this.fillok);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "strokeok", this.strokeok);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "shadowok", this.shadowok);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "arrowok", this.arrowok);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "gradientshapeok", this.gradientshapeok);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "textpathok", this.textpathok);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "insetpenok", this.insetpenok);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "connectlocs", this.connectlocs);
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "connectangles", this.connectangles);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "o:extrusionok", this.extrusionok, false);
			sw.Write(">");
			sw.Write(string.Format("</v:{0}>", nodeName));
		}

		// Token: 0x04002453 RID: 9299
		private string idField;

		// Token: 0x04002454 RID: 9300
		private string vField;

		// Token: 0x04002455 RID: 9301
		private string limoField;

		// Token: 0x04002456 RID: 9302
		private string textboxrectField;

		// Token: 0x04002457 RID: 9303
		private ST_TrueFalse fillokField;

		// Token: 0x04002458 RID: 9304
		private bool fillokFieldSpecified;

		// Token: 0x04002459 RID: 9305
		private ST_TrueFalse strokeokField;

		// Token: 0x0400245A RID: 9306
		private bool strokeokFieldSpecified;

		// Token: 0x0400245B RID: 9307
		private ST_TrueFalse shadowokField;

		// Token: 0x0400245C RID: 9308
		private bool shadowokFieldSpecified;

		// Token: 0x0400245D RID: 9309
		private ST_TrueFalse arrowokField;

		// Token: 0x0400245E RID: 9310
		private bool arrowokFieldSpecified;

		// Token: 0x0400245F RID: 9311
		private ST_TrueFalse gradientshapeokField;

		// Token: 0x04002460 RID: 9312
		private bool gradientshapeokFieldSpecified;

		// Token: 0x04002461 RID: 9313
		private ST_TrueFalse textpathokField;

		// Token: 0x04002462 RID: 9314
		private bool textpathokFieldSpecified;

		// Token: 0x04002463 RID: 9315
		private ST_TrueFalse insetpenokField;

		// Token: 0x04002464 RID: 9316
		private bool insetpenokFieldSpecified;

		// Token: 0x04002465 RID: 9317
		private ST_ConnectType connecttypeField;

		// Token: 0x04002466 RID: 9318
		private string connectlocsField;

		// Token: 0x04002467 RID: 9319
		private bool connectlocsFieldSpecified;

		// Token: 0x04002468 RID: 9320
		private string connectanglesField;

		// Token: 0x04002469 RID: 9321
		private bool connectanglesFieldSpecified;

		// Token: 0x0400246A RID: 9322
		private ST_TrueFalse extrusionokField;

		// Token: 0x0400246B RID: 9323
		private bool extrusionokFieldSpecified;
	}
}
