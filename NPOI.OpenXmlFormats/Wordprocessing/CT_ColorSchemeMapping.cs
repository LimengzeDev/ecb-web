using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000647 RID: 1607
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_ColorSchemeMapping
	{
		// Token: 0x060043B9 RID: 17337 RVA: 0x000A170C File Offset: 0x0009F90C
		public static CT_ColorSchemeMapping Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ColorSchemeMapping ct_ColorSchemeMapping = new CT_ColorSchemeMapping();
			if (node.Attributes["w:bg1"] != null)
			{
				ct_ColorSchemeMapping.bg1 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:bg1"].Value);
			}
			if (node.Attributes["w:t1"] != null)
			{
				ct_ColorSchemeMapping.t1 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:t1"].Value);
			}
			if (node.Attributes["w:bg2"] != null)
			{
				ct_ColorSchemeMapping.bg2 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:bg2"].Value);
			}
			if (node.Attributes["w:t2"] != null)
			{
				ct_ColorSchemeMapping.t2 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:t2"].Value);
			}
			if (node.Attributes["w:accent1"] != null)
			{
				ct_ColorSchemeMapping.accent1 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:accent1"].Value);
			}
			if (node.Attributes["w:accent2"] != null)
			{
				ct_ColorSchemeMapping.accent2 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:accent2"].Value);
			}
			if (node.Attributes["w:accent3"] != null)
			{
				ct_ColorSchemeMapping.accent3 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:accent3"].Value);
			}
			if (node.Attributes["w:accent4"] != null)
			{
				ct_ColorSchemeMapping.accent4 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:accent4"].Value);
			}
			if (node.Attributes["w:accent5"] != null)
			{
				ct_ColorSchemeMapping.accent5 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:accent5"].Value);
			}
			if (node.Attributes["w:accent6"] != null)
			{
				ct_ColorSchemeMapping.accent6 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:accent6"].Value);
			}
			if (node.Attributes["w:hyperlink"] != null)
			{
				ct_ColorSchemeMapping.hyperlink = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:hyperlink"].Value);
			}
			if (node.Attributes["w:followedHyperlink"] != null)
			{
				ct_ColorSchemeMapping.followedHyperlink = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["w:followedHyperlink"].Value);
			}
			return ct_ColorSchemeMapping;
		}

		// Token: 0x060043BA RID: 17338 RVA: 0x000A1A34 File Offset: 0x0009FC34
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:bg1", this.bg1.ToString());
			XmlHelper.WriteAttribute(sw, "w:t1", this.t1.ToString());
			XmlHelper.WriteAttribute(sw, "w:bg2", this.bg2.ToString());
			XmlHelper.WriteAttribute(sw, "w:t2", this.t2.ToString());
			XmlHelper.WriteAttribute(sw, "w:accent1", this.accent1.ToString());
			XmlHelper.WriteAttribute(sw, "w:accent2", this.accent2.ToString());
			XmlHelper.WriteAttribute(sw, "w:accent3", this.accent3.ToString());
			XmlHelper.WriteAttribute(sw, "w:accent4", this.accent4.ToString());
			XmlHelper.WriteAttribute(sw, "w:accent5", this.accent5.ToString());
			XmlHelper.WriteAttribute(sw, "w:accent6", this.accent6.ToString());
			XmlHelper.WriteAttribute(sw, "w:hyperlink", this.hyperlink.ToString());
			XmlHelper.WriteAttribute(sw, "w:followedHyperlink", this.followedHyperlink.ToString());
			sw.Write("/>");
		}

		// Token: 0x170019CA RID: 6602
		// (get) Token: 0x060043BB RID: 17339 RVA: 0x000A1BA1 File Offset: 0x0009FDA1
		// (set) Token: 0x060043BC RID: 17340 RVA: 0x000A1BA9 File Offset: 0x0009FDA9
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex bg1
		{
			get
			{
				return this.bg1Field;
			}
			set
			{
				this.bg1Field = value;
			}
		}

		// Token: 0x170019CB RID: 6603
		// (get) Token: 0x060043BD RID: 17341 RVA: 0x000A1BB2 File Offset: 0x0009FDB2
		// (set) Token: 0x060043BE RID: 17342 RVA: 0x000A1BBA File Offset: 0x0009FDBA
		[XmlIgnore]
		public bool bg1Specified
		{
			get
			{
				return this.bg1FieldSpecified;
			}
			set
			{
				this.bg1FieldSpecified = value;
			}
		}

		// Token: 0x170019CC RID: 6604
		// (get) Token: 0x060043BF RID: 17343 RVA: 0x000A1BC3 File Offset: 0x0009FDC3
		// (set) Token: 0x060043C0 RID: 17344 RVA: 0x000A1BCB File Offset: 0x0009FDCB
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex t1
		{
			get
			{
				return this.t1Field;
			}
			set
			{
				this.t1Field = value;
			}
		}

		// Token: 0x170019CD RID: 6605
		// (get) Token: 0x060043C1 RID: 17345 RVA: 0x000A1BD4 File Offset: 0x0009FDD4
		// (set) Token: 0x060043C2 RID: 17346 RVA: 0x000A1BDC File Offset: 0x0009FDDC
		[XmlIgnore]
		public bool t1Specified
		{
			get
			{
				return this.t1FieldSpecified;
			}
			set
			{
				this.t1FieldSpecified = value;
			}
		}

		// Token: 0x170019CE RID: 6606
		// (get) Token: 0x060043C3 RID: 17347 RVA: 0x000A1BE5 File Offset: 0x0009FDE5
		// (set) Token: 0x060043C4 RID: 17348 RVA: 0x000A1BED File Offset: 0x0009FDED
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex bg2
		{
			get
			{
				return this.bg2Field;
			}
			set
			{
				this.bg2Field = value;
			}
		}

		// Token: 0x170019CF RID: 6607
		// (get) Token: 0x060043C5 RID: 17349 RVA: 0x000A1BF6 File Offset: 0x0009FDF6
		// (set) Token: 0x060043C6 RID: 17350 RVA: 0x000A1BFE File Offset: 0x0009FDFE
		[XmlIgnore]
		public bool bg2Specified
		{
			get
			{
				return this.bg2FieldSpecified;
			}
			set
			{
				this.bg2FieldSpecified = value;
			}
		}

		// Token: 0x170019D0 RID: 6608
		// (get) Token: 0x060043C7 RID: 17351 RVA: 0x000A1C07 File Offset: 0x0009FE07
		// (set) Token: 0x060043C8 RID: 17352 RVA: 0x000A1C0F File Offset: 0x0009FE0F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex t2
		{
			get
			{
				return this.t2Field;
			}
			set
			{
				this.t2Field = value;
			}
		}

		// Token: 0x170019D1 RID: 6609
		// (get) Token: 0x060043C9 RID: 17353 RVA: 0x000A1C18 File Offset: 0x0009FE18
		// (set) Token: 0x060043CA RID: 17354 RVA: 0x000A1C20 File Offset: 0x0009FE20
		[XmlIgnore]
		public bool t2Specified
		{
			get
			{
				return this.t2FieldSpecified;
			}
			set
			{
				this.t2FieldSpecified = value;
			}
		}

		// Token: 0x170019D2 RID: 6610
		// (get) Token: 0x060043CB RID: 17355 RVA: 0x000A1C29 File Offset: 0x0009FE29
		// (set) Token: 0x060043CC RID: 17356 RVA: 0x000A1C31 File Offset: 0x0009FE31
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex accent1
		{
			get
			{
				return this.accent1Field;
			}
			set
			{
				this.accent1Field = value;
			}
		}

		// Token: 0x170019D3 RID: 6611
		// (get) Token: 0x060043CD RID: 17357 RVA: 0x000A1C3A File Offset: 0x0009FE3A
		// (set) Token: 0x060043CE RID: 17358 RVA: 0x000A1C42 File Offset: 0x0009FE42
		[XmlIgnore]
		public bool accent1Specified
		{
			get
			{
				return this.accent1FieldSpecified;
			}
			set
			{
				this.accent1FieldSpecified = value;
			}
		}

		// Token: 0x170019D4 RID: 6612
		// (get) Token: 0x060043CF RID: 17359 RVA: 0x000A1C4B File Offset: 0x0009FE4B
		// (set) Token: 0x060043D0 RID: 17360 RVA: 0x000A1C53 File Offset: 0x0009FE53
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex accent2
		{
			get
			{
				return this.accent2Field;
			}
			set
			{
				this.accent2Field = value;
			}
		}

		// Token: 0x170019D5 RID: 6613
		// (get) Token: 0x060043D1 RID: 17361 RVA: 0x000A1C5C File Offset: 0x0009FE5C
		// (set) Token: 0x060043D2 RID: 17362 RVA: 0x000A1C64 File Offset: 0x0009FE64
		[XmlIgnore]
		public bool accent2Specified
		{
			get
			{
				return this.accent2FieldSpecified;
			}
			set
			{
				this.accent2FieldSpecified = value;
			}
		}

		// Token: 0x170019D6 RID: 6614
		// (get) Token: 0x060043D3 RID: 17363 RVA: 0x000A1C6D File Offset: 0x0009FE6D
		// (set) Token: 0x060043D4 RID: 17364 RVA: 0x000A1C75 File Offset: 0x0009FE75
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex accent3
		{
			get
			{
				return this.accent3Field;
			}
			set
			{
				this.accent3Field = value;
			}
		}

		// Token: 0x170019D7 RID: 6615
		// (get) Token: 0x060043D5 RID: 17365 RVA: 0x000A1C7E File Offset: 0x0009FE7E
		// (set) Token: 0x060043D6 RID: 17366 RVA: 0x000A1C86 File Offset: 0x0009FE86
		[XmlIgnore]
		public bool accent3Specified
		{
			get
			{
				return this.accent3FieldSpecified;
			}
			set
			{
				this.accent3FieldSpecified = value;
			}
		}

		// Token: 0x170019D8 RID: 6616
		// (get) Token: 0x060043D7 RID: 17367 RVA: 0x000A1C8F File Offset: 0x0009FE8F
		// (set) Token: 0x060043D8 RID: 17368 RVA: 0x000A1C97 File Offset: 0x0009FE97
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex accent4
		{
			get
			{
				return this.accent4Field;
			}
			set
			{
				this.accent4Field = value;
			}
		}

		// Token: 0x170019D9 RID: 6617
		// (get) Token: 0x060043D9 RID: 17369 RVA: 0x000A1CA0 File Offset: 0x0009FEA0
		// (set) Token: 0x060043DA RID: 17370 RVA: 0x000A1CA8 File Offset: 0x0009FEA8
		[XmlIgnore]
		public bool accent4Specified
		{
			get
			{
				return this.accent4FieldSpecified;
			}
			set
			{
				this.accent4FieldSpecified = value;
			}
		}

		// Token: 0x170019DA RID: 6618
		// (get) Token: 0x060043DB RID: 17371 RVA: 0x000A1CB1 File Offset: 0x0009FEB1
		// (set) Token: 0x060043DC RID: 17372 RVA: 0x000A1CB9 File Offset: 0x0009FEB9
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex accent5
		{
			get
			{
				return this.accent5Field;
			}
			set
			{
				this.accent5Field = value;
			}
		}

		// Token: 0x170019DB RID: 6619
		// (get) Token: 0x060043DD RID: 17373 RVA: 0x000A1CC2 File Offset: 0x0009FEC2
		// (set) Token: 0x060043DE RID: 17374 RVA: 0x000A1CCA File Offset: 0x0009FECA
		[XmlIgnore]
		public bool accent5Specified
		{
			get
			{
				return this.accent5FieldSpecified;
			}
			set
			{
				this.accent5FieldSpecified = value;
			}
		}

		// Token: 0x170019DC RID: 6620
		// (get) Token: 0x060043DF RID: 17375 RVA: 0x000A1CD3 File Offset: 0x0009FED3
		// (set) Token: 0x060043E0 RID: 17376 RVA: 0x000A1CDB File Offset: 0x0009FEDB
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex accent6
		{
			get
			{
				return this.accent6Field;
			}
			set
			{
				this.accent6Field = value;
			}
		}

		// Token: 0x170019DD RID: 6621
		// (get) Token: 0x060043E1 RID: 17377 RVA: 0x000A1CE4 File Offset: 0x0009FEE4
		// (set) Token: 0x060043E2 RID: 17378 RVA: 0x000A1CEC File Offset: 0x0009FEEC
		[XmlIgnore]
		public bool accent6Specified
		{
			get
			{
				return this.accent6FieldSpecified;
			}
			set
			{
				this.accent6FieldSpecified = value;
			}
		}

		// Token: 0x170019DE RID: 6622
		// (get) Token: 0x060043E3 RID: 17379 RVA: 0x000A1CF5 File Offset: 0x0009FEF5
		// (set) Token: 0x060043E4 RID: 17380 RVA: 0x000A1CFD File Offset: 0x0009FEFD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex hyperlink
		{
			get
			{
				return this.hyperlinkField;
			}
			set
			{
				this.hyperlinkField = value;
			}
		}

		// Token: 0x170019DF RID: 6623
		// (get) Token: 0x060043E5 RID: 17381 RVA: 0x000A1D06 File Offset: 0x0009FF06
		// (set) Token: 0x060043E6 RID: 17382 RVA: 0x000A1D0E File Offset: 0x0009FF0E
		[XmlIgnore]
		public bool hyperlinkSpecified
		{
			get
			{
				return this.hyperlinkFieldSpecified;
			}
			set
			{
				this.hyperlinkFieldSpecified = value;
			}
		}

		// Token: 0x170019E0 RID: 6624
		// (get) Token: 0x060043E7 RID: 17383 RVA: 0x000A1D17 File Offset: 0x0009FF17
		// (set) Token: 0x060043E8 RID: 17384 RVA: 0x000A1D1F File Offset: 0x0009FF1F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ColorSchemeIndex followedHyperlink
		{
			get
			{
				return this.followedHyperlinkField;
			}
			set
			{
				this.followedHyperlinkField = value;
			}
		}

		// Token: 0x170019E1 RID: 6625
		// (get) Token: 0x060043E9 RID: 17385 RVA: 0x000A1D28 File Offset: 0x0009FF28
		// (set) Token: 0x060043EA RID: 17386 RVA: 0x000A1D30 File Offset: 0x0009FF30
		[XmlIgnore]
		public bool followedHyperlinkSpecified
		{
			get
			{
				return this.followedHyperlinkFieldSpecified;
			}
			set
			{
				this.followedHyperlinkFieldSpecified = value;
			}
		}

		// Token: 0x04002AD9 RID: 10969
		private ST_ColorSchemeIndex bg1Field;

		// Token: 0x04002ADA RID: 10970
		private bool bg1FieldSpecified;

		// Token: 0x04002ADB RID: 10971
		private ST_ColorSchemeIndex t1Field;

		// Token: 0x04002ADC RID: 10972
		private bool t1FieldSpecified;

		// Token: 0x04002ADD RID: 10973
		private ST_ColorSchemeIndex bg2Field;

		// Token: 0x04002ADE RID: 10974
		private bool bg2FieldSpecified;

		// Token: 0x04002ADF RID: 10975
		private ST_ColorSchemeIndex t2Field;

		// Token: 0x04002AE0 RID: 10976
		private bool t2FieldSpecified;

		// Token: 0x04002AE1 RID: 10977
		private ST_ColorSchemeIndex accent1Field;

		// Token: 0x04002AE2 RID: 10978
		private bool accent1FieldSpecified;

		// Token: 0x04002AE3 RID: 10979
		private ST_ColorSchemeIndex accent2Field;

		// Token: 0x04002AE4 RID: 10980
		private bool accent2FieldSpecified;

		// Token: 0x04002AE5 RID: 10981
		private ST_ColorSchemeIndex accent3Field;

		// Token: 0x04002AE6 RID: 10982
		private bool accent3FieldSpecified;

		// Token: 0x04002AE7 RID: 10983
		private ST_ColorSchemeIndex accent4Field;

		// Token: 0x04002AE8 RID: 10984
		private bool accent4FieldSpecified;

		// Token: 0x04002AE9 RID: 10985
		private ST_ColorSchemeIndex accent5Field;

		// Token: 0x04002AEA RID: 10986
		private bool accent5FieldSpecified;

		// Token: 0x04002AEB RID: 10987
		private ST_ColorSchemeIndex accent6Field;

		// Token: 0x04002AEC RID: 10988
		private bool accent6FieldSpecified;

		// Token: 0x04002AED RID: 10989
		private ST_ColorSchemeIndex hyperlinkField;

		// Token: 0x04002AEE RID: 10990
		private bool hyperlinkFieldSpecified;

		// Token: 0x04002AEF RID: 10991
		private ST_ColorSchemeIndex followedHyperlinkField;

		// Token: 0x04002AF0 RID: 10992
		private bool followedHyperlinkFieldSpecified;
	}
}
