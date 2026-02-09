using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000610 RID: 1552
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SectPrBase
	{
		// Token: 0x06003F39 RID: 16185 RVA: 0x00094FE4 File Offset: 0x000931E4
		public static CT_SectPrBase Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SectPrBase ct_SectPrBase = new CT_SectPrBase();
			ct_SectPrBase.rsidRPr = XmlHelper.ReadBytes(node.Attributes["w:rsidRPr"]);
			ct_SectPrBase.rsidDel = XmlHelper.ReadBytes(node.Attributes["w:rsidDel"]);
			ct_SectPrBase.rsidR = XmlHelper.ReadBytes(node.Attributes["w:rsidR"]);
			ct_SectPrBase.rsidSect = XmlHelper.ReadBytes(node.Attributes["w:rsidSect"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "footnotePr")
				{
					ct_SectPrBase.footnotePr = CT_FtnProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "endnotePr")
				{
					ct_SectPrBase.endnotePr = CT_EdnProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "type")
				{
					ct_SectPrBase.type = CT_SectType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pgSz")
				{
					ct_SectPrBase.pgSz = CT_PageSz.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pgMar")
				{
					ct_SectPrBase.pgMar = CT_PageMar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "paperSrc")
				{
					ct_SectPrBase.paperSrc = CT_PaperSource.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pgBorders")
				{
					ct_SectPrBase.pgBorders = CT_PageBorders.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lnNumType")
				{
					ct_SectPrBase.lnNumType = CT_LineNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pgNumType")
				{
					ct_SectPrBase.pgNumType = CT_PageNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cols")
				{
					ct_SectPrBase.cols = CT_Columns.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "formProt")
				{
					ct_SectPrBase.formProt = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vAlign")
				{
					ct_SectPrBase.vAlign = CT_VerticalJc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noEndnote")
				{
					ct_SectPrBase.noEndnote = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "titlePg")
				{
					ct_SectPrBase.titlePg = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textDirection")
				{
					ct_SectPrBase.textDirection = CT_TextDirection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bidi")
				{
					ct_SectPrBase.bidi = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rtlGutter")
				{
					ct_SectPrBase.rtlGutter = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "docGrid")
				{
					ct_SectPrBase.docGrid = CT_DocGrid.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printerSettings")
				{
					ct_SectPrBase.printerSettings = CT_Rel.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SectPrBase;
		}

		// Token: 0x06003F3A RID: 16186 RVA: 0x00095360 File Offset: 0x00093560
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:rsidRPr", this.rsidRPr);
			XmlHelper.WriteAttribute(sw, "w:rsidDel", this.rsidDel);
			XmlHelper.WriteAttribute(sw, "w:rsidR", this.rsidR);
			XmlHelper.WriteAttribute(sw, "w:rsidSect", this.rsidSect);
			sw.Write(">");
			if (this.footnotePr != null)
			{
				this.footnotePr.Write(sw, "w:footnotePr");
			}
			if (this.endnotePr != null)
			{
				this.endnotePr.Write(sw, "w:endnotePr");
			}
			if (this.type != null)
			{
				this.type.Write(sw, "w:type");
			}
			if (this.pgSz != null)
			{
				this.pgSz.Write(sw, "w:pgSz");
			}
			if (this.pgMar != null)
			{
				this.pgMar.Write(sw, "w:pgMar");
			}
			if (this.paperSrc != null)
			{
				this.paperSrc.Write(sw, "w:paperSrc");
			}
			if (this.pgBorders != null)
			{
				this.pgBorders.Write(sw, "w:pgBorders");
			}
			if (this.lnNumType != null)
			{
				this.lnNumType.Write(sw, "w:lnNumType");
			}
			if (this.pgNumType != null)
			{
				this.pgNumType.Write(sw, "w:pgNumType");
			}
			if (this.cols != null)
			{
				this.cols.Write(sw, "w:cols");
			}
			if (this.formProt != null)
			{
				this.formProt.Write(sw, "w:formProt");
			}
			if (this.vAlign != null)
			{
				this.vAlign.Write(sw, "w:vAlign");
			}
			if (this.noEndnote != null)
			{
				this.noEndnote.Write(sw, "w:noEndnote");
			}
			if (this.titlePg != null)
			{
				this.titlePg.Write(sw, "w:titlePg");
			}
			if (this.textDirection != null)
			{
				this.textDirection.Write(sw, "w:textDirection");
			}
			if (this.bidi != null)
			{
				this.bidi.Write(sw, "w:bidi");
			}
			if (this.rtlGutter != null)
			{
				this.rtlGutter.Write(sw, "w:rtlGutter");
			}
			if (this.docGrid != null)
			{
				this.docGrid.Write(sw, "w:docGrid");
			}
			if (this.printerSettings != null)
			{
				this.printerSettings.Write(sw, "w:printerSettings");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170017E5 RID: 6117
		// (get) Token: 0x06003F3B RID: 16187 RVA: 0x000955B9 File Offset: 0x000937B9
		// (set) Token: 0x06003F3C RID: 16188 RVA: 0x000955C1 File Offset: 0x000937C1
		[XmlElement(Order = 0)]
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

		// Token: 0x170017E6 RID: 6118
		// (get) Token: 0x06003F3D RID: 16189 RVA: 0x000955CA File Offset: 0x000937CA
		// (set) Token: 0x06003F3E RID: 16190 RVA: 0x000955D2 File Offset: 0x000937D2
		[XmlElement(Order = 1)]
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

		// Token: 0x170017E7 RID: 6119
		// (get) Token: 0x06003F3F RID: 16191 RVA: 0x000955DB File Offset: 0x000937DB
		// (set) Token: 0x06003F40 RID: 16192 RVA: 0x000955E3 File Offset: 0x000937E3
		[XmlElement(Order = 2)]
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

		// Token: 0x170017E8 RID: 6120
		// (get) Token: 0x06003F41 RID: 16193 RVA: 0x000955EC File Offset: 0x000937EC
		// (set) Token: 0x06003F42 RID: 16194 RVA: 0x000955F4 File Offset: 0x000937F4
		[XmlElement(Order = 3)]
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

		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x06003F43 RID: 16195 RVA: 0x000955FD File Offset: 0x000937FD
		// (set) Token: 0x06003F44 RID: 16196 RVA: 0x00095605 File Offset: 0x00093805
		[XmlElement(Order = 4)]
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

		// Token: 0x170017EA RID: 6122
		// (get) Token: 0x06003F45 RID: 16197 RVA: 0x0009560E File Offset: 0x0009380E
		// (set) Token: 0x06003F46 RID: 16198 RVA: 0x00095616 File Offset: 0x00093816
		[XmlElement(Order = 5)]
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

		// Token: 0x170017EB RID: 6123
		// (get) Token: 0x06003F47 RID: 16199 RVA: 0x0009561F File Offset: 0x0009381F
		// (set) Token: 0x06003F48 RID: 16200 RVA: 0x00095627 File Offset: 0x00093827
		[XmlElement(Order = 6)]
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

		// Token: 0x170017EC RID: 6124
		// (get) Token: 0x06003F49 RID: 16201 RVA: 0x00095630 File Offset: 0x00093830
		// (set) Token: 0x06003F4A RID: 16202 RVA: 0x00095638 File Offset: 0x00093838
		[XmlElement(Order = 7)]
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

		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x06003F4B RID: 16203 RVA: 0x00095641 File Offset: 0x00093841
		// (set) Token: 0x06003F4C RID: 16204 RVA: 0x00095649 File Offset: 0x00093849
		[XmlElement(Order = 8)]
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

		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x06003F4D RID: 16205 RVA: 0x00095652 File Offset: 0x00093852
		// (set) Token: 0x06003F4E RID: 16206 RVA: 0x0009565A File Offset: 0x0009385A
		[XmlElement(Order = 9)]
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

		// Token: 0x170017EF RID: 6127
		// (get) Token: 0x06003F4F RID: 16207 RVA: 0x00095663 File Offset: 0x00093863
		// (set) Token: 0x06003F50 RID: 16208 RVA: 0x0009566B File Offset: 0x0009386B
		[XmlElement(Order = 10)]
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

		// Token: 0x170017F0 RID: 6128
		// (get) Token: 0x06003F51 RID: 16209 RVA: 0x00095674 File Offset: 0x00093874
		// (set) Token: 0x06003F52 RID: 16210 RVA: 0x0009567C File Offset: 0x0009387C
		[XmlElement(Order = 11)]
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

		// Token: 0x170017F1 RID: 6129
		// (get) Token: 0x06003F53 RID: 16211 RVA: 0x00095685 File Offset: 0x00093885
		// (set) Token: 0x06003F54 RID: 16212 RVA: 0x0009568D File Offset: 0x0009388D
		[XmlElement(Order = 12)]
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

		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x06003F55 RID: 16213 RVA: 0x00095696 File Offset: 0x00093896
		// (set) Token: 0x06003F56 RID: 16214 RVA: 0x0009569E File Offset: 0x0009389E
		[XmlElement(Order = 13)]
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

		// Token: 0x170017F3 RID: 6131
		// (get) Token: 0x06003F57 RID: 16215 RVA: 0x000956A7 File Offset: 0x000938A7
		// (set) Token: 0x06003F58 RID: 16216 RVA: 0x000956AF File Offset: 0x000938AF
		[XmlElement(Order = 14)]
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

		// Token: 0x170017F4 RID: 6132
		// (get) Token: 0x06003F59 RID: 16217 RVA: 0x000956B8 File Offset: 0x000938B8
		// (set) Token: 0x06003F5A RID: 16218 RVA: 0x000956C0 File Offset: 0x000938C0
		[XmlElement(Order = 15)]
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

		// Token: 0x170017F5 RID: 6133
		// (get) Token: 0x06003F5B RID: 16219 RVA: 0x000956C9 File Offset: 0x000938C9
		// (set) Token: 0x06003F5C RID: 16220 RVA: 0x000956D1 File Offset: 0x000938D1
		[XmlElement(Order = 16)]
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

		// Token: 0x170017F6 RID: 6134
		// (get) Token: 0x06003F5D RID: 16221 RVA: 0x000956DA File Offset: 0x000938DA
		// (set) Token: 0x06003F5E RID: 16222 RVA: 0x000956E2 File Offset: 0x000938E2
		[XmlElement(Order = 17)]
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

		// Token: 0x170017F7 RID: 6135
		// (get) Token: 0x06003F5F RID: 16223 RVA: 0x000956EB File Offset: 0x000938EB
		// (set) Token: 0x06003F60 RID: 16224 RVA: 0x000956F3 File Offset: 0x000938F3
		[XmlElement(Order = 18)]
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

		// Token: 0x170017F8 RID: 6136
		// (get) Token: 0x06003F61 RID: 16225 RVA: 0x000956FC File Offset: 0x000938FC
		// (set) Token: 0x06003F62 RID: 16226 RVA: 0x00095704 File Offset: 0x00093904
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

		// Token: 0x170017F9 RID: 6137
		// (get) Token: 0x06003F63 RID: 16227 RVA: 0x0009570D File Offset: 0x0009390D
		// (set) Token: 0x06003F64 RID: 16228 RVA: 0x00095715 File Offset: 0x00093915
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

		// Token: 0x170017FA RID: 6138
		// (get) Token: 0x06003F65 RID: 16229 RVA: 0x0009571E File Offset: 0x0009391E
		// (set) Token: 0x06003F66 RID: 16230 RVA: 0x00095726 File Offset: 0x00093926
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

		// Token: 0x170017FB RID: 6139
		// (get) Token: 0x06003F67 RID: 16231 RVA: 0x0009572F File Offset: 0x0009392F
		// (set) Token: 0x06003F68 RID: 16232 RVA: 0x00095737 File Offset: 0x00093937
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

		// Token: 0x0400286C RID: 10348
		private CT_FtnProps footnotePrField;

		// Token: 0x0400286D RID: 10349
		private CT_EdnProps endnotePrField;

		// Token: 0x0400286E RID: 10350
		private CT_SectType typeField;

		// Token: 0x0400286F RID: 10351
		private CT_PageSz pgSzField;

		// Token: 0x04002870 RID: 10352
		private CT_PageMar pgMarField;

		// Token: 0x04002871 RID: 10353
		private CT_PaperSource paperSrcField;

		// Token: 0x04002872 RID: 10354
		private CT_PageBorders pgBordersField;

		// Token: 0x04002873 RID: 10355
		private CT_LineNumber lnNumTypeField;

		// Token: 0x04002874 RID: 10356
		private CT_PageNumber pgNumTypeField;

		// Token: 0x04002875 RID: 10357
		private CT_Columns colsField;

		// Token: 0x04002876 RID: 10358
		private CT_OnOff formProtField;

		// Token: 0x04002877 RID: 10359
		private CT_VerticalJc vAlignField;

		// Token: 0x04002878 RID: 10360
		private CT_OnOff noEndnoteField;

		// Token: 0x04002879 RID: 10361
		private CT_OnOff titlePgField;

		// Token: 0x0400287A RID: 10362
		private CT_TextDirection textDirectionField;

		// Token: 0x0400287B RID: 10363
		private CT_OnOff bidiField;

		// Token: 0x0400287C RID: 10364
		private CT_OnOff rtlGutterField;

		// Token: 0x0400287D RID: 10365
		private CT_DocGrid docGridField;

		// Token: 0x0400287E RID: 10366
		private CT_Rel printerSettingsField;

		// Token: 0x0400287F RID: 10367
		private byte[] rsidRPrField;

		// Token: 0x04002880 RID: 10368
		private byte[] rsidDelField;

		// Token: 0x04002881 RID: 10369
		private byte[] rsidRField;

		// Token: 0x04002882 RID: 10370
		private byte[] rsidSectField;
	}
}
