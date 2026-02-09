using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000611 RID: 1553
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SectPr
	{
		// Token: 0x06003F69 RID: 16233 RVA: 0x00095740 File Offset: 0x00093940
		public CT_SectPr()
		{
			this.docGridField = new CT_DocGrid();
			this.docGrid.type = ST_DocGrid.lines;
			this.docGrid.typeSpecified = true;
			this.docGrid.linePitch = "312";
			this.colsField = new CT_Columns();
			this.cols.space = 425UL;
			this.cols.spaceSpecified = true;
			this.pgMarField = new CT_PageMar();
			this.pgMar.top = "1440";
			this.pgMar.right = 1800UL;
			this.pgMar.bottom = "1440";
			this.pgMar.left = 1800UL;
			this.pgMar.header = 851UL;
			this.pgMar.footer = 992UL;
			this.pgMar.gutter = 0UL;
			this.pgSzField = new CT_PageSz();
			this.pgSz.w = 11906UL;
			this.pgSz.wSpecified = true;
			this.pgSz.h = 16838UL;
			this.pgSz.hSpecified = true;
		}

		// Token: 0x170017FC RID: 6140
		// (get) Token: 0x06003F6A RID: 16234 RVA: 0x0009586F File Offset: 0x00093A6F
		// (set) Token: 0x06003F6B RID: 16235 RVA: 0x00095877 File Offset: 0x00093A77
		public List<CT_HdrFtrRef> footerReference
		{
			get
			{
				return this.footerReferenceField;
			}
			set
			{
				this.footerReferenceField = value;
			}
		}

		// Token: 0x170017FD RID: 6141
		// (get) Token: 0x06003F6C RID: 16236 RVA: 0x00095880 File Offset: 0x00093A80
		// (set) Token: 0x06003F6D RID: 16237 RVA: 0x00095888 File Offset: 0x00093A88
		public List<CT_HdrFtrRef> headerReference
		{
			get
			{
				return this.headerReferenceField;
			}
			set
			{
				this.headerReferenceField = value;
			}
		}

		// Token: 0x170017FE RID: 6142
		// (get) Token: 0x06003F6E RID: 16238 RVA: 0x00095891 File Offset: 0x00093A91
		// (set) Token: 0x06003F6F RID: 16239 RVA: 0x00095899 File Offset: 0x00093A99
		[XmlElement(Order = 2)]
		public CT_FtnProps footnotePr
		{
			get
			{
				return this.footnotePrField;
			}
			set
			{
				this.footnotePrField = value;
			}
		}

		// Token: 0x170017FF RID: 6143
		// (get) Token: 0x06003F70 RID: 16240 RVA: 0x000958A2 File Offset: 0x00093AA2
		// (set) Token: 0x06003F71 RID: 16241 RVA: 0x000958AA File Offset: 0x00093AAA
		[XmlElement(Order = 3)]
		public CT_EdnProps endnotePr
		{
			get
			{
				return this.endnotePrField;
			}
			set
			{
				this.endnotePrField = value;
			}
		}

		// Token: 0x17001800 RID: 6144
		// (get) Token: 0x06003F72 RID: 16242 RVA: 0x000958B3 File Offset: 0x00093AB3
		// (set) Token: 0x06003F73 RID: 16243 RVA: 0x000958BB File Offset: 0x00093ABB
		[XmlElement(Order = 4)]
		public CT_SectType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17001801 RID: 6145
		// (get) Token: 0x06003F74 RID: 16244 RVA: 0x000958C4 File Offset: 0x00093AC4
		// (set) Token: 0x06003F75 RID: 16245 RVA: 0x000958CC File Offset: 0x00093ACC
		[XmlElement(Order = 5)]
		public CT_PageSz pgSz
		{
			get
			{
				return this.pgSzField;
			}
			set
			{
				this.pgSzField = value;
			}
		}

		// Token: 0x17001802 RID: 6146
		// (get) Token: 0x06003F76 RID: 16246 RVA: 0x000958D5 File Offset: 0x00093AD5
		// (set) Token: 0x06003F77 RID: 16247 RVA: 0x000958DD File Offset: 0x00093ADD
		[XmlElement(Order = 6)]
		public CT_PageMar pgMar
		{
			get
			{
				return this.pgMarField;
			}
			set
			{
				this.pgMarField = value;
			}
		}

		// Token: 0x17001803 RID: 6147
		// (get) Token: 0x06003F78 RID: 16248 RVA: 0x000958E6 File Offset: 0x00093AE6
		// (set) Token: 0x06003F79 RID: 16249 RVA: 0x000958EE File Offset: 0x00093AEE
		[XmlElement(Order = 7)]
		public CT_PaperSource paperSrc
		{
			get
			{
				return this.paperSrcField;
			}
			set
			{
				this.paperSrcField = value;
			}
		}

		// Token: 0x17001804 RID: 6148
		// (get) Token: 0x06003F7A RID: 16250 RVA: 0x000958F7 File Offset: 0x00093AF7
		// (set) Token: 0x06003F7B RID: 16251 RVA: 0x000958FF File Offset: 0x00093AFF
		[XmlElement(Order = 8)]
		public CT_PageBorders pgBorders
		{
			get
			{
				return this.pgBordersField;
			}
			set
			{
				this.pgBordersField = value;
			}
		}

		// Token: 0x17001805 RID: 6149
		// (get) Token: 0x06003F7C RID: 16252 RVA: 0x00095908 File Offset: 0x00093B08
		// (set) Token: 0x06003F7D RID: 16253 RVA: 0x00095910 File Offset: 0x00093B10
		[XmlElement(Order = 9)]
		public CT_LineNumber lnNumType
		{
			get
			{
				return this.lnNumTypeField;
			}
			set
			{
				this.lnNumTypeField = value;
			}
		}

		// Token: 0x17001806 RID: 6150
		// (get) Token: 0x06003F7E RID: 16254 RVA: 0x00095919 File Offset: 0x00093B19
		// (set) Token: 0x06003F7F RID: 16255 RVA: 0x00095921 File Offset: 0x00093B21
		[XmlElement(Order = 10)]
		public CT_PageNumber pgNumType
		{
			get
			{
				return this.pgNumTypeField;
			}
			set
			{
				this.pgNumTypeField = value;
			}
		}

		// Token: 0x17001807 RID: 6151
		// (get) Token: 0x06003F80 RID: 16256 RVA: 0x0009592A File Offset: 0x00093B2A
		// (set) Token: 0x06003F81 RID: 16257 RVA: 0x00095932 File Offset: 0x00093B32
		[XmlElement(Order = 11)]
		public CT_Columns cols
		{
			get
			{
				return this.colsField;
			}
			set
			{
				this.colsField = value;
			}
		}

		// Token: 0x17001808 RID: 6152
		// (get) Token: 0x06003F82 RID: 16258 RVA: 0x0009593B File Offset: 0x00093B3B
		// (set) Token: 0x06003F83 RID: 16259 RVA: 0x00095943 File Offset: 0x00093B43
		[XmlElement(Order = 12)]
		public CT_OnOff formProt
		{
			get
			{
				return this.formProtField;
			}
			set
			{
				this.formProtField = value;
			}
		}

		// Token: 0x17001809 RID: 6153
		// (get) Token: 0x06003F84 RID: 16260 RVA: 0x0009594C File Offset: 0x00093B4C
		// (set) Token: 0x06003F85 RID: 16261 RVA: 0x00095954 File Offset: 0x00093B54
		[XmlElement(Order = 13)]
		public CT_VerticalJc vAlign
		{
			get
			{
				return this.vAlignField;
			}
			set
			{
				this.vAlignField = value;
			}
		}

		// Token: 0x1700180A RID: 6154
		// (get) Token: 0x06003F86 RID: 16262 RVA: 0x0009595D File Offset: 0x00093B5D
		// (set) Token: 0x06003F87 RID: 16263 RVA: 0x00095965 File Offset: 0x00093B65
		[XmlElement(Order = 14)]
		public CT_OnOff noEndnote
		{
			get
			{
				return this.noEndnoteField;
			}
			set
			{
				this.noEndnoteField = value;
			}
		}

		// Token: 0x1700180B RID: 6155
		// (get) Token: 0x06003F88 RID: 16264 RVA: 0x0009596E File Offset: 0x00093B6E
		// (set) Token: 0x06003F89 RID: 16265 RVA: 0x00095976 File Offset: 0x00093B76
		[XmlElement(Order = 15)]
		public CT_OnOff titlePg
		{
			get
			{
				return this.titlePgField;
			}
			set
			{
				this.titlePgField = value;
			}
		}

		// Token: 0x1700180C RID: 6156
		// (get) Token: 0x06003F8A RID: 16266 RVA: 0x0009597F File Offset: 0x00093B7F
		// (set) Token: 0x06003F8B RID: 16267 RVA: 0x00095987 File Offset: 0x00093B87
		[XmlElement(Order = 16)]
		public CT_TextDirection textDirection
		{
			get
			{
				return this.textDirectionField;
			}
			set
			{
				this.textDirectionField = value;
			}
		}

		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x06003F8C RID: 16268 RVA: 0x00095990 File Offset: 0x00093B90
		// (set) Token: 0x06003F8D RID: 16269 RVA: 0x00095998 File Offset: 0x00093B98
		[XmlElement(Order = 17)]
		public CT_OnOff bidi
		{
			get
			{
				return this.bidiField;
			}
			set
			{
				this.bidiField = value;
			}
		}

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x06003F8E RID: 16270 RVA: 0x000959A1 File Offset: 0x00093BA1
		// (set) Token: 0x06003F8F RID: 16271 RVA: 0x000959A9 File Offset: 0x00093BA9
		[XmlElement(Order = 18)]
		public CT_OnOff rtlGutter
		{
			get
			{
				return this.rtlGutterField;
			}
			set
			{
				this.rtlGutterField = value;
			}
		}

		// Token: 0x1700180F RID: 6159
		// (get) Token: 0x06003F90 RID: 16272 RVA: 0x000959B2 File Offset: 0x00093BB2
		// (set) Token: 0x06003F91 RID: 16273 RVA: 0x000959BA File Offset: 0x00093BBA
		[XmlElement(Order = 19)]
		public CT_DocGrid docGrid
		{
			get
			{
				return this.docGridField;
			}
			set
			{
				this.docGridField = value;
			}
		}

		// Token: 0x17001810 RID: 6160
		// (get) Token: 0x06003F92 RID: 16274 RVA: 0x000959C3 File Offset: 0x00093BC3
		// (set) Token: 0x06003F93 RID: 16275 RVA: 0x000959CB File Offset: 0x00093BCB
		[XmlElement(Order = 20)]
		public CT_Rel printerSettings
		{
			get
			{
				return this.printerSettingsField;
			}
			set
			{
				this.printerSettingsField = value;
			}
		}

		// Token: 0x17001811 RID: 6161
		// (get) Token: 0x06003F94 RID: 16276 RVA: 0x000959D4 File Offset: 0x00093BD4
		// (set) Token: 0x06003F95 RID: 16277 RVA: 0x000959DC File Offset: 0x00093BDC
		[XmlElement(Order = 21)]
		public CT_SectPrChange sectPrChange
		{
			get
			{
				return this.sectPrChangeField;
			}
			set
			{
				this.sectPrChangeField = value;
			}
		}

		// Token: 0x17001812 RID: 6162
		// (get) Token: 0x06003F96 RID: 16278 RVA: 0x000959E5 File Offset: 0x00093BE5
		// (set) Token: 0x06003F97 RID: 16279 RVA: 0x000959ED File Offset: 0x00093BED
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] rsidRPr
		{
			get
			{
				return this.rsidRPrField;
			}
			set
			{
				this.rsidRPrField = value;
			}
		}

		// Token: 0x17001813 RID: 6163
		// (get) Token: 0x06003F98 RID: 16280 RVA: 0x000959F6 File Offset: 0x00093BF6
		// (set) Token: 0x06003F99 RID: 16281 RVA: 0x000959FE File Offset: 0x00093BFE
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] rsidDel
		{
			get
			{
				return this.rsidDelField;
			}
			set
			{
				this.rsidDelField = value;
			}
		}

		// Token: 0x17001814 RID: 6164
		// (get) Token: 0x06003F9A RID: 16282 RVA: 0x00095A07 File Offset: 0x00093C07
		// (set) Token: 0x06003F9B RID: 16283 RVA: 0x00095A0F File Offset: 0x00093C0F
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] rsidR
		{
			get
			{
				return this.rsidRField;
			}
			set
			{
				this.rsidRField = value;
			}
		}

		// Token: 0x17001815 RID: 6165
		// (get) Token: 0x06003F9C RID: 16284 RVA: 0x00095A18 File Offset: 0x00093C18
		// (set) Token: 0x06003F9D RID: 16285 RVA: 0x00095A20 File Offset: 0x00093C20
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] rsidSect
		{
			get
			{
				return this.rsidSectField;
			}
			set
			{
				this.rsidSectField = value;
			}
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x00095A2C File Offset: 0x00093C2C
		public CT_HdrFtrRef AddNewHeaderReference()
		{
			CT_HdrFtrRef ct_HdrFtrRef = new CT_HdrFtrRef();
			if (this.headerReferenceField == null)
			{
				this.headerReferenceField = new List<CT_HdrFtrRef>();
			}
			this.headerReferenceField.Add(ct_HdrFtrRef);
			return ct_HdrFtrRef;
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x00095A60 File Offset: 0x00093C60
		public CT_HdrFtrRef AddNewFooterReference()
		{
			CT_HdrFtrRef ct_HdrFtrRef = new CT_HdrFtrRef();
			if (this.footerReferenceField == null)
			{
				this.footerReferenceField = new List<CT_HdrFtrRef>();
			}
			this.footerReferenceField.Add(ct_HdrFtrRef);
			return ct_HdrFtrRef;
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x00095A93 File Offset: 0x00093C93
		public int SizeOfHeaderReferenceArray()
		{
			return this.headerReferenceField.Count;
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x00095AA0 File Offset: 0x00093CA0
		public CT_HdrFtrRef GetHeaderReferenceArray(int i)
		{
			return this.headerReferenceField[i];
		}

		// Token: 0x06003FA2 RID: 16290 RVA: 0x00095AAE File Offset: 0x00093CAE
		public int SizeOfFooterReferenceArray()
		{
			return this.footerReferenceField.Count;
		}

		// Token: 0x06003FA3 RID: 16291 RVA: 0x00095ABB File Offset: 0x00093CBB
		public CT_HdrFtrRef GetFooterReferenceArray(int i)
		{
			return this.footerReferenceField[i];
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x00095ACC File Offset: 0x00093CCC
		public static CT_SectPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SectPr ct_SectPr = new CT_SectPr();
			ct_SectPr.rsidRPr = XmlHelper.ReadBytes(node.Attributes["w:rsidRPr"]);
			ct_SectPr.rsidDel = XmlHelper.ReadBytes(node.Attributes["w:rsidDel"]);
			ct_SectPr.rsidR = XmlHelper.ReadBytes(node.Attributes["w:rsidR"]);
			ct_SectPr.rsidSect = XmlHelper.ReadBytes(node.Attributes["w:rsidSect"]);
			ct_SectPr.footerReference = new List<CT_HdrFtrRef>();
			ct_SectPr.headerReference = new List<CT_HdrFtrRef>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "footnotePr")
				{
					ct_SectPr.footnotePr = CT_FtnProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "endnotePr")
				{
					ct_SectPr.endnotePr = CT_EdnProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "type")
				{
					ct_SectPr.type = CT_SectType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pgSz")
				{
					ct_SectPr.pgSz = CT_PageSz.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pgMar")
				{
					ct_SectPr.pgMar = CT_PageMar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "paperSrc")
				{
					ct_SectPr.paperSrc = CT_PaperSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pgBorders")
				{
					ct_SectPr.pgBorders = CT_PageBorders.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lnNumType")
				{
					ct_SectPr.lnNumType = CT_LineNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pgNumType")
				{
					ct_SectPr.pgNumType = CT_PageNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cols")
				{
					ct_SectPr.cols = CT_Columns.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "formProt")
				{
					ct_SectPr.formProt = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vAlign")
				{
					ct_SectPr.vAlign = CT_VerticalJc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noEndnote")
				{
					ct_SectPr.noEndnote = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "titlePg")
				{
					ct_SectPr.titlePg = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textDirection")
				{
					ct_SectPr.textDirection = CT_TextDirection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bidi")
				{
					ct_SectPr.bidi = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rtlGutter")
				{
					ct_SectPr.rtlGutter = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "docGrid")
				{
					ct_SectPr.docGrid = CT_DocGrid.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printerSettings")
				{
					ct_SectPr.printerSettings = CT_Rel.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sectPrChange")
				{
					ct_SectPr.sectPrChange = CT_SectPrChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "footerReference")
				{
					ct_SectPr.footerReference.Add(CT_HdrFtrRef.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "headerReference")
				{
					ct_SectPr.headerReference.Add(CT_HdrFtrRef.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SectPr;
		}

		// Token: 0x06003FA5 RID: 16293 RVA: 0x00095ED4 File Offset: 0x000940D4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:rsidR", this.rsidR);
			XmlHelper.WriteAttribute(sw, "w:rsidRPr", this.rsidRPr);
			XmlHelper.WriteAttribute(sw, "w:rsidSect", this.rsidSect);
			XmlHelper.WriteAttribute(sw, "w:rsidDel", this.rsidDel);
			sw.Write(">");
			if (this.headerReference != null)
			{
				foreach (CT_HdrFtrRef ct_HdrFtrRef in this.headerReference)
				{
					ct_HdrFtrRef.Write(sw, "headerReference");
				}
			}
			if (this.footerReference != null)
			{
				foreach (CT_HdrFtrRef ct_HdrFtrRef2 in this.footerReference)
				{
					ct_HdrFtrRef2.Write(sw, "footerReference");
				}
			}
			if (this.footnotePr != null)
			{
				this.footnotePr.Write(sw, "footnotePr");
			}
			if (this.endnotePr != null)
			{
				this.endnotePr.Write(sw, "endnotePr");
			}
			if (this.type != null)
			{
				this.type.Write(sw, "type");
			}
			if (this.pgSz != null)
			{
				this.pgSz.Write(sw, "pgSz");
			}
			if (this.pgMar != null)
			{
				this.pgMar.Write(sw, "pgMar");
			}
			if (this.paperSrc != null)
			{
				this.paperSrc.Write(sw, "paperSrc");
			}
			if (this.pgBorders != null)
			{
				this.pgBorders.Write(sw, "pgBorders");
			}
			if (this.lnNumType != null)
			{
				this.lnNumType.Write(sw, "lnNumType");
			}
			if (this.pgNumType != null)
			{
				this.pgNumType.Write(sw, "pgNumType");
			}
			if (this.cols != null)
			{
				this.cols.Write(sw, "cols");
			}
			if (this.formProt != null)
			{
				this.formProt.Write(sw, "formProt");
			}
			if (this.vAlign != null)
			{
				this.vAlign.Write(sw, "vAlign");
			}
			if (this.noEndnote != null)
			{
				this.noEndnote.Write(sw, "noEndnote");
			}
			if (this.titlePg != null)
			{
				this.titlePg.Write(sw, "titlePg");
			}
			if (this.textDirection != null)
			{
				this.textDirection.Write(sw, "textDirection");
			}
			if (this.bidi != null)
			{
				this.bidi.Write(sw, "bidi");
			}
			if (this.rtlGutter != null)
			{
				this.rtlGutter.Write(sw, "rtlGutter");
			}
			if (this.docGrid != null)
			{
				this.docGrid.Write(sw, "docGrid");
			}
			if (this.printerSettings != null)
			{
				this.printerSettings.Write(sw, "printerSettings");
			}
			if (this.sectPrChange != null)
			{
				this.sectPrChange.Write(sw, "sectPrChange");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x04002883 RID: 10371
		private CT_FtnProps footnotePrField;

		// Token: 0x04002884 RID: 10372
		private CT_EdnProps endnotePrField;

		// Token: 0x04002885 RID: 10373
		private CT_SectType typeField;

		// Token: 0x04002886 RID: 10374
		private CT_PageSz pgSzField;

		// Token: 0x04002887 RID: 10375
		private CT_PageMar pgMarField;

		// Token: 0x04002888 RID: 10376
		private CT_PaperSource paperSrcField;

		// Token: 0x04002889 RID: 10377
		private CT_PageBorders pgBordersField;

		// Token: 0x0400288A RID: 10378
		private CT_LineNumber lnNumTypeField;

		// Token: 0x0400288B RID: 10379
		private CT_PageNumber pgNumTypeField;

		// Token: 0x0400288C RID: 10380
		private CT_Columns colsField;

		// Token: 0x0400288D RID: 10381
		private CT_OnOff formProtField;

		// Token: 0x0400288E RID: 10382
		private CT_VerticalJc vAlignField;

		// Token: 0x0400288F RID: 10383
		private CT_OnOff noEndnoteField;

		// Token: 0x04002890 RID: 10384
		private CT_OnOff titlePgField;

		// Token: 0x04002891 RID: 10385
		private CT_TextDirection textDirectionField;

		// Token: 0x04002892 RID: 10386
		private CT_OnOff bidiField;

		// Token: 0x04002893 RID: 10387
		private CT_OnOff rtlGutterField;

		// Token: 0x04002894 RID: 10388
		private CT_DocGrid docGridField;

		// Token: 0x04002895 RID: 10389
		private CT_Rel printerSettingsField;

		// Token: 0x04002896 RID: 10390
		private CT_SectPrChange sectPrChangeField;

		// Token: 0x04002897 RID: 10391
		private byte[] rsidRPrField;

		// Token: 0x04002898 RID: 10392
		private byte[] rsidDelField;

		// Token: 0x04002899 RID: 10393
		private byte[] rsidRField;

		// Token: 0x0400289A RID: 10394
		private byte[] rsidSectField;

		// Token: 0x0400289B RID: 10395
		private List<CT_HdrFtrRef> footerReferenceField;

		// Token: 0x0400289C RID: 10396
		private List<CT_HdrFtrRef> headerReferenceField;
	}
}
