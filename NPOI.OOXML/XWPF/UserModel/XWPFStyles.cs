using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000D5 RID: 213
	public class XWPFStyles : POIXMLDocumentPart
	{
		// Token: 0x06000B32 RID: 2866 RVA: 0x0002BBEA File Offset: 0x00029DEA
		public XWPFStyles(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0002BBFF File Offset: 0x00029DFF
		public XWPFStyles()
		{
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0002BC14 File Offset: 0x00029E14
		internal override void OnDocumentRead()
		{
			try
			{
				XmlDocument doc = POIXMLDocumentPart.ConvertStreamToXml(base.GetPackagePart().GetInputStream());
				StylesDocument stylesDocument = StylesDocument.Parse(doc, POIXMLDocumentPart.NamespaceManager);
				this.SetStyles(stylesDocument.Styles);
				this.latentStyles = new XWPFLatentStyles(this.ctStyles.latentStyles, this);
			}
			catch (XmlException ex)
			{
				throw new POIXMLException("Unable to read styles", ex);
			}
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0002BC80 File Offset: 0x00029E80
		protected internal override void Commit()
		{
			if (this.ctStyles == null)
			{
				throw new InvalidOperationException("Unable to write out styles that were never read in!");
			}
			PackagePart packagePart = base.GetPackagePart();
			using (Stream outputStream = packagePart.GetOutputStream())
			{
				StylesDocument stylesDocument = new StylesDocument(this.ctStyles);
				stylesDocument.Save(outputStream);
			}
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0002BCE0 File Offset: 0x00029EE0
		protected void EnsureDocDefaults()
		{
			if (!this.ctStyles.IsSetDocDefaults())
			{
				this.ctStyles.AddNewDocDefaults();
			}
			CT_DocDefaults docDefaults = this.ctStyles.docDefaults;
			if (!docDefaults.IsSetPPrDefault())
			{
				docDefaults.AddNewPPrDefault();
			}
			if (!docDefaults.IsSetRPrDefault())
			{
				docDefaults.AddNewRPrDefault();
			}
			CT_PPrDefault pPrDefault = docDefaults.pPrDefault;
			CT_RPrDefault rPrDefault = docDefaults.rPrDefault;
			if (!pPrDefault.IsSetPPr())
			{
				pPrDefault.AddNewPPr();
			}
			if (!rPrDefault.IsSetRPr())
			{
				rPrDefault.AddNewRPr();
			}
			this.defaultRunStyle = new XWPFDefaultRunStyle(rPrDefault.rPr);
			this.defaultParaStyle = new XWPFDefaultParagraphStyle(pPrDefault.pPr);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0002BD80 File Offset: 0x00029F80
		public void SetStyles(CT_Styles styles)
		{
			this.ctStyles = styles;
			foreach (CT_Style style in this.ctStyles.GetStyleList())
			{
				this.listStyle.Add(new XWPFStyle(style, this));
			}
			if (this.ctStyles.IsSetDocDefaults())
			{
				CT_DocDefaults docDefaults = this.ctStyles.docDefaults;
				if (docDefaults.IsSetRPrDefault() && docDefaults.rPrDefault.IsSetRPr())
				{
					this.defaultRunStyle = new XWPFDefaultRunStyle(docDefaults.rPrDefault.rPr);
				}
				if (docDefaults.IsSetPPrDefault() && docDefaults.pPrDefault.IsSetPPr())
				{
					this.defaultParaStyle = new XWPFDefaultParagraphStyle(docDefaults.pPrDefault.pPr);
				}
			}
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0002BE54 File Offset: 0x0002A054
		public bool StyleExist(string styleID)
		{
			foreach (XWPFStyle xwpfstyle in this.listStyle)
			{
				if (xwpfstyle.StyleId.Equals(styleID))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0002BEB8 File Offset: 0x0002A0B8
		public void AddStyle(XWPFStyle style)
		{
			this.listStyle.Add(style);
			this.ctStyles.AddNewStyle();
			int pos = this.ctStyles.GetStyleList().Count - 1;
			this.ctStyles.SetStyleArray(pos, style.GetCTStyle());
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0002BF04 File Offset: 0x0002A104
		public XWPFStyle GetStyle(string styleID)
		{
			foreach (XWPFStyle xwpfstyle in this.listStyle)
			{
				if (xwpfstyle.StyleId.Equals(styleID))
				{
					return xwpfstyle;
				}
			}
			return null;
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x0002BF68 File Offset: 0x0002A168
		public int NumberOfStyles
		{
			get
			{
				return this.listStyle.Count;
			}
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0002BF78 File Offset: 0x0002A178
		public List<XWPFStyle> GetUsedStyleList(XWPFStyle style)
		{
			return this.GetUsedStyleList(style, new List<XWPFStyle>
			{
				style
			});
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0002BF9C File Offset: 0x0002A19C
		private List<XWPFStyle> GetUsedStyleList(XWPFStyle style, List<XWPFStyle> usedStyleList)
		{
			string basisStyleID = style.BasisStyleID;
			XWPFStyle style2 = this.GetStyle(basisStyleID);
			if (style2 != null && !usedStyleList.Contains(style2))
			{
				usedStyleList.Add(style2);
				this.GetUsedStyleList(style2, usedStyleList);
			}
			string linkStyleID = style.LinkStyleID;
			XWPFStyle style3 = this.GetStyle(linkStyleID);
			if (style3 != null && !usedStyleList.Contains(style3))
			{
				usedStyleList.Add(style3);
				this.GetUsedStyleList(style3, usedStyleList);
			}
			string nextStyleID = style.NextStyleID;
			XWPFStyle style4 = this.GetStyle(nextStyleID);
			if (style4 != null && !usedStyleList.Contains(style4))
			{
				usedStyleList.Add(style3);
				this.GetUsedStyleList(style3, usedStyleList);
			}
			return usedStyleList;
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0002C030 File Offset: 0x0002A230
		protected CT_Language GetCTLanguage()
		{
			this.EnsureDocDefaults();
			CT_Language result;
			if (this.defaultRunStyle.GetRPr().IsSetLang())
			{
				result = this.defaultRunStyle.GetRPr().lang;
			}
			else
			{
				result = this.defaultRunStyle.GetRPr().AddNewLang();
			}
			return result;
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0002C07C File Offset: 0x0002A27C
		public void SetSpellingLanguage(string strSpellingLanguage)
		{
			CT_Language ctlanguage = this.GetCTLanguage();
			ctlanguage.val = strSpellingLanguage;
			ctlanguage.bidi = strSpellingLanguage;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0002C0A0 File Offset: 0x0002A2A0
		public void SetEastAsia(string strEastAsia)
		{
			CT_Language ctlanguage = this.GetCTLanguage();
			ctlanguage.eastAsia = strEastAsia;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0002C0BC File Offset: 0x0002A2BC
		public void SetDefaultFonts(CT_Fonts fonts)
		{
			this.EnsureDocDefaults();
			CT_RPr rpr = this.defaultRunStyle.GetRPr();
			rpr.rFonts = fonts;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0002C0E4 File Offset: 0x0002A2E4
		public XWPFStyle GetStyleWithSameName(XWPFStyle style)
		{
			foreach (XWPFStyle xwpfstyle in this.listStyle)
			{
				if (xwpfstyle.HasSameName(style))
				{
					return xwpfstyle;
				}
			}
			return null;
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x0002C140 File Offset: 0x0002A340
		public XWPFDefaultRunStyle DefaultRunStyle
		{
			get
			{
				this.EnsureDocDefaults();
				return this.defaultRunStyle;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x0002C14E File Offset: 0x0002A34E
		public XWPFDefaultParagraphStyle DefaultParagraphStyle
		{
			get
			{
				this.EnsureDocDefaults();
				return this.defaultParaStyle;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x0002C15C File Offset: 0x0002A35C
		public XWPFLatentStyles LatentStyles
		{
			get
			{
				return this.latentStyles;
			}
		}

		// Token: 0x040003E4 RID: 996
		private CT_Styles ctStyles;

		// Token: 0x040003E5 RID: 997
		private List<XWPFStyle> listStyle = new List<XWPFStyle>();

		// Token: 0x040003E6 RID: 998
		private XWPFLatentStyles latentStyles;

		// Token: 0x040003E7 RID: 999
		private XWPFDefaultRunStyle defaultRunStyle;

		// Token: 0x040003E8 RID: 1000
		private XWPFDefaultParagraphStyle defaultParaStyle;
	}
}
