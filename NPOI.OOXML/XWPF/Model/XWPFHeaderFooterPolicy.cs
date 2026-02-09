using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Vml;
using NPOI.OpenXmlFormats.Vml.Office;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.XWPF.UserModel;

namespace NPOI.XWPF.Model
{
	// Token: 0x0200009E RID: 158
	public class XWPFHeaderFooterPolicy
	{
		// Token: 0x06000903 RID: 2307 RVA: 0x000234F4 File Offset: 0x000216F4
		public XWPFHeaderFooterPolicy(XWPFDocument doc) : this(doc, doc.Document.body.sectPr)
		{
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00023510 File Offset: 0x00021710
		public XWPFHeaderFooterPolicy(XWPFDocument doc, CT_SectPr sectPr)
		{
			this.doc = doc;
			for (int i = 0; i < sectPr.SizeOfHeaderReferenceArray(); i++)
			{
				CT_HdrFtrRef headerReferenceArray = sectPr.GetHeaderReferenceArray(i);
				POIXMLDocumentPart relationById = doc.GetRelationById(headerReferenceArray.id);
				XWPFHeader hdr = null;
				if (relationById != null && relationById is XWPFHeader)
				{
					hdr = (XWPFHeader)relationById;
				}
				ST_HdrFtr type = headerReferenceArray.type;
				this.assignHeader(hdr, type);
			}
			for (int j = 0; j < sectPr.SizeOfFooterReferenceArray(); j++)
			{
				CT_HdrFtrRef footerReferenceArray = sectPr.GetFooterReferenceArray(j);
				POIXMLDocumentPart relationById2 = doc.GetRelationById(footerReferenceArray.id);
				XWPFFooter ftr = null;
				if (relationById2 != null && relationById2 is XWPFFooter)
				{
					ftr = (XWPFFooter)relationById2;
				}
				ST_HdrFtr type2 = footerReferenceArray.type;
				this.assignFooter(ftr, type2);
			}
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x000235CF File Offset: 0x000217CF
		private void assignFooter(XWPFFooter ftr, ST_HdrFtr type)
		{
			if (type == ST_HdrFtr.first)
			{
				this.firstPageFooter = ftr;
				return;
			}
			if (type == ST_HdrFtr.even)
			{
				this.evenPageFooter = ftr;
				return;
			}
			this.defaultFooter = ftr;
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x000235EF File Offset: 0x000217EF
		private void assignHeader(XWPFHeader hdr, ST_HdrFtr type)
		{
			if (type == ST_HdrFtr.first)
			{
				this.firstPageHeader = hdr;
				return;
			}
			if (type == ST_HdrFtr.even)
			{
				this.evenPageHeader = hdr;
				return;
			}
			this.defaultHeader = hdr;
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0002360F File Offset: 0x0002180F
		public XWPFHeader CreateHeader(ST_HdrFtr type)
		{
			return this.CreateHeader(type, null);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0002361C File Offset: 0x0002181C
		public XWPFHeader CreateHeader(ST_HdrFtr type, XWPFParagraph[] pars)
		{
			XWPFRelation header = XWPFRelation.HEADER;
			string pStyle = "Header";
			int relationIndex = this.GetRelationIndex(header);
			HdrDocument hdrDocument = new HdrDocument();
			XWPFHeader xwpfheader = (XWPFHeader)this.doc.CreateRelationship(header, XWPFFactory.GetInstance(), relationIndex);
			CT_HdrFtr ct_HdrFtr = this.buildHdr(type, pStyle, xwpfheader, pars);
			xwpfheader.SetHeaderFooter(ct_HdrFtr);
			hdrDocument.SetHdr((CT_Hdr)ct_HdrFtr);
			this.assignHeader(xwpfheader, type);
			using (Stream outputStream = xwpfheader.GetPackagePart().GetOutputStream())
			{
				hdrDocument.Save(outputStream);
			}
			return xwpfheader;
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x000236C0 File Offset: 0x000218C0
		public XWPFFooter CreateFooter(ST_HdrFtr type)
		{
			return this.CreateFooter(type, null);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x000236CC File Offset: 0x000218CC
		public XWPFFooter CreateFooter(ST_HdrFtr type, XWPFParagraph[] pars)
		{
			XWPFRelation footer = XWPFRelation.FOOTER;
			string pStyle = "Footer";
			int relationIndex = this.GetRelationIndex(footer);
			FtrDocument ftrDocument = new FtrDocument();
			XWPFFooter xwpffooter = (XWPFFooter)this.doc.CreateRelationship(footer, XWPFFactory.GetInstance(), relationIndex);
			CT_HdrFtr ct_HdrFtr = this.buildFtr(type, pStyle, xwpffooter, pars);
			xwpffooter.SetHeaderFooter(ct_HdrFtr);
			ftrDocument.SetFtr((CT_Ftr)ct_HdrFtr);
			this.assignFooter(xwpffooter, type);
			using (Stream outputStream = xwpffooter.GetPackagePart().GetOutputStream())
			{
				ftrDocument.Save(outputStream);
			}
			return xwpffooter;
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00023770 File Offset: 0x00021970
		private int GetRelationIndex(XWPFRelation relation)
		{
			List<POIXMLDocumentPart> relations = this.doc.GetRelations();
			int num = 1;
			foreach (POIXMLDocumentPart poixmldocumentPart in relations)
			{
				if (poixmldocumentPart.GetPackageRelationship().RelationshipType.Equals(relation.Relation))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x000237C8 File Offset: 0x000219C8
		private CT_HdrFtr buildFtr(ST_HdrFtr type, string pStyle, XWPFHeaderFooter wrapper, XWPFParagraph[] pars)
		{
			CT_HdrFtr result = this.buildHdrFtr(pStyle, pars, wrapper);
			this.SetFooterReference(type, wrapper);
			return result;
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x000237EC File Offset: 0x000219EC
		private CT_HdrFtr buildHdr(ST_HdrFtr type, string pStyle, XWPFHeaderFooter wrapper, XWPFParagraph[] pars)
		{
			CT_HdrFtr result = this.buildHdrFtr(pStyle, pars, wrapper);
			this.SetHeaderReference(type, wrapper);
			return result;
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00023810 File Offset: 0x00021A10
		private CT_HdrFtr buildHdrFtr(string pStyle, XWPFParagraph[] paragraphs)
		{
			CT_HdrFtr ct_HdrFtr = new CT_HdrFtr();
			if (paragraphs != null)
			{
				for (int i = 0; i < paragraphs.Length; i++)
				{
					ct_HdrFtr.AddNewP();
					ct_HdrFtr.SetPArray(i, paragraphs[i].GetCTP());
				}
			}
			else
			{
				CT_P ct_P = ct_HdrFtr.AddNewP();
				byte[] rsidR = this.doc.Document.body.GetPArray(0).rsidR;
				byte[] rsidRDefault = this.doc.Document.body.GetPArray(0).rsidRDefault;
				ct_P.rsidR = rsidR;
				ct_P.rsidRDefault = rsidRDefault;
				CT_PPr ct_PPr = ct_P.AddNewPPr();
				ct_PPr.AddNewPStyle().val = pStyle;
			}
			return ct_HdrFtr;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x000238B4 File Offset: 0x00021AB4
		private CT_HdrFtr buildHdrFtr(string pStyle, XWPFParagraph[] paragraphs, XWPFHeaderFooter wrapper)
		{
			CT_HdrFtr ct_HdrFtr = wrapper._getHdrFtr();
			if (paragraphs != null)
			{
				for (int i = 0; i < paragraphs.Length; i++)
				{
					ct_HdrFtr.AddNewP();
					ct_HdrFtr.SetPArray(i, paragraphs[i].GetCTP());
				}
			}
			else
			{
				CT_P ct_P = ct_HdrFtr.AddNewP();
				byte[] rsidR = this.doc.Document.body.GetPArray(0).rsidR;
				byte[] rsidRDefault = this.doc.Document.body.GetPArray(0).rsidRDefault;
				ct_P.rsidP = rsidR;
				ct_P.rsidRDefault = rsidRDefault;
				CT_PPr ct_PPr = ct_P.AddNewPPr();
				ct_PPr.AddNewPStyle().val = pStyle;
			}
			return ct_HdrFtr;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00023958 File Offset: 0x00021B58
		private void SetFooterReference(ST_HdrFtr type, XWPFHeaderFooter wrapper)
		{
			CT_HdrFtrRef ct_HdrFtrRef = this.doc.Document.body.sectPr.AddNewFooterReference();
			ct_HdrFtrRef.type = type;
			ct_HdrFtrRef.id = wrapper.GetPackageRelationship().Id;
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00023998 File Offset: 0x00021B98
		private void SetHeaderReference(ST_HdrFtr type, XWPFHeaderFooter wrapper)
		{
			CT_HdrFtrRef ct_HdrFtrRef = this.doc.Document.body.sectPr.AddNewHeaderReference();
			ct_HdrFtrRef.type = type;
			ct_HdrFtrRef.id = wrapper.GetPackageRelationship().Id;
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x000239D8 File Offset: 0x00021BD8
		private XmlSerializerNamespaces Commit(XWPFHeaderFooter wrapper)
		{
			return new XmlSerializerNamespaces(new XmlQualifiedName[]
			{
				new XmlQualifiedName("ve", "http://schemas.openxmlformats.org/markup-compatibility/2006"),
				new XmlQualifiedName("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"),
				new XmlQualifiedName("m", "http://schemas.openxmlformats.org/officeDocument/2006/math"),
				new XmlQualifiedName("v", "urn:schemas-microsoft-com:vml"),
				new XmlQualifiedName("wp", "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing"),
				new XmlQualifiedName("w10", "urn:schemas-microsoft-com:office:word"),
				new XmlQualifiedName("wne", "http://schemas.microsoft.com/office/word/2006/wordml"),
				new XmlQualifiedName("w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main")
			});
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00023A84 File Offset: 0x00021C84
		public XWPFHeader GetFirstPageHeader()
		{
			return this.firstPageHeader;
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00023A8C File Offset: 0x00021C8C
		public XWPFFooter GetFirstPageFooter()
		{
			return this.firstPageFooter;
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00023A94 File Offset: 0x00021C94
		public XWPFHeader GetOddPageHeader()
		{
			return this.defaultHeader;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00023A9C File Offset: 0x00021C9C
		public XWPFFooter GetOddPageFooter()
		{
			return this.defaultFooter;
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00023AA4 File Offset: 0x00021CA4
		public XWPFHeader GetEvenPageHeader()
		{
			return this.evenPageHeader;
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00023AAC File Offset: 0x00021CAC
		public XWPFFooter GetEvenPageFooter()
		{
			return this.evenPageFooter;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00023AB4 File Offset: 0x00021CB4
		public XWPFHeader GetDefaultHeader()
		{
			return this.defaultHeader;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00023ABC File Offset: 0x00021CBC
		public XWPFFooter GetDefaultFooter()
		{
			return this.defaultFooter;
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00023AC4 File Offset: 0x00021CC4
		public XWPFHeader GetHeader(int pageNumber)
		{
			if (pageNumber == 1 && this.firstPageHeader != null)
			{
				return this.firstPageHeader;
			}
			if (pageNumber % 2 == 0 && this.evenPageHeader != null)
			{
				return this.evenPageHeader;
			}
			return this.defaultHeader;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00023AF3 File Offset: 0x00021CF3
		public XWPFFooter GetFooter(int pageNumber)
		{
			if (pageNumber == 1 && this.firstPageFooter != null)
			{
				return this.firstPageFooter;
			}
			if (pageNumber % 2 == 0 && this.evenPageFooter != null)
			{
				return this.evenPageFooter;
			}
			return this.defaultFooter;
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00023B24 File Offset: 0x00021D24
		public void CreateWatermark(string text)
		{
			XWPFParagraph[] array = new XWPFParagraph[1];
			try
			{
				array[0] = this.GetWatermarkParagraph(text, 1);
				this.CreateHeader(XWPFHeaderFooterPolicy.DEFAULT, array);
				array[0] = this.GetWatermarkParagraph(text, 2);
				this.CreateHeader(XWPFHeaderFooterPolicy.FIRST, array);
				array[0] = this.GetWatermarkParagraph(text, 3);
				this.CreateHeader(XWPFHeaderFooterPolicy.EVEN, array);
			}
			catch (IOException ex)
			{
				Trace.Write(ex.StackTrace);
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00023BA0 File Offset: 0x00021DA0
		private XWPFParagraph GetWatermarkParagraph(string text, int idx)
		{
			CT_P ct_P = new CT_P();
			byte[] rsidR = this.doc.Document.body.GetPArray(0).rsidR;
			byte[] rsidRDefault = this.doc.Document.body.GetPArray(0).rsidRDefault;
			ct_P.rsidP = rsidR;
			ct_P.rsidRDefault = rsidRDefault;
			CT_PPr ct_PPr = ct_P.AddNewPPr();
			ct_PPr.AddNewPStyle().val = "Header";
			NPOI.OpenXmlFormats.Wordprocessing.CT_R ct_R = ct_P.AddNewR();
			CT_RPr ct_RPr = ct_R.AddNewRPr();
			ct_RPr.AddNewNoProof();
			CT_Picture ct_Picture = ct_R.AddNewPict();
			CT_Group ct_Group = new CT_Group();
			CT_Shapetype ct_Shapetype = ct_Group.AddNewShapetype();
			ct_Shapetype.id = "_x0000_t136";
			ct_Shapetype.coordsize = "1600,21600";
			ct_Shapetype.spt = 136f;
			ct_Shapetype.adj = "10800";
			ct_Shapetype.path2 = "m@7,0l@8,0m@5,21600l@6,21600e";
			CT_Formulas ct_Formulas = ct_Shapetype.AddNewFormulas();
			ct_Formulas.AddNewF().eqn = "sum #0 0 10800";
			ct_Formulas.AddNewF().eqn = "prod #0 2 1";
			ct_Formulas.AddNewF().eqn = "sum 21600 0 @1";
			ct_Formulas.AddNewF().eqn = "sum 0 0 @2";
			ct_Formulas.AddNewF().eqn = "sum 21600 0 @3";
			ct_Formulas.AddNewF().eqn = "if @0 @3 0";
			ct_Formulas.AddNewF().eqn = "if @0 21600 @1";
			ct_Formulas.AddNewF().eqn = "if @0 0 @2";
			ct_Formulas.AddNewF().eqn = "if @0 @4 21600";
			ct_Formulas.AddNewF().eqn = "mid @5 @6";
			ct_Formulas.AddNewF().eqn = "mid @8 @5";
			ct_Formulas.AddNewF().eqn = "mid @7 @8";
			ct_Formulas.AddNewF().eqn = "mid @6 @7";
			ct_Formulas.AddNewF().eqn = "sum @6 0 @5";
			CT_Path ct_Path = ct_Shapetype.AddNewPath();
			ct_Path.textpathok = NPOI.OpenXmlFormats.Vml.ST_TrueFalse.t;
			ct_Path.connecttype = ST_ConnectType.custom;
			ct_Path.connectlocs = "@9,0;@10,10800;@11,21600;@12,10800";
			ct_Path.connectangles = "270,180,90,0";
			CT_TextPath ct_TextPath = ct_Shapetype.AddNewTextpath();
			ct_TextPath.on = NPOI.OpenXmlFormats.Vml.ST_TrueFalse.t;
			ct_TextPath.fitshape = NPOI.OpenXmlFormats.Vml.ST_TrueFalse.t;
			CT_Handles ct_Handles = ct_Shapetype.AddNewHandles();
			CT_H ct_H = ct_Handles.AddNewH();
			ct_H.position = "#0,bottomRight";
			ct_H.xrange = "6629,14971";
			NPOI.OpenXmlFormats.Vml.Office.CT_Lock ct_Lock = ct_Shapetype.AddNewLock();
			ct_Lock.ext = ST_Ext.edit;
			CT_Shape ct_Shape = ct_Group.AddNewShape();
			ct_Shape.id = "PowerPlusWaterMarkObject" + idx;
			ct_Shape.spid = "_x0000_s102" + (4 + idx);
			ct_Shape.type = "#_x0000_t136";
			ct_Shape.style = "position:absolute;margin-left:0;margin-top:0;width:415pt;height:207.5pt;z-index:-251654144;mso-wrap-edited:f;mso-position-horizontal:center;mso-position-horizontal-relative:margin;mso-position-vertical:center;mso-position-vertical-relative:margin";
			ct_Shape.wrapcoords = "616 5068 390 16297 39 16921 -39 17155 7265 17545 7186 17467 -39 17467 18904 17467 10507 17467 8710 17545 18904 17077 18787 16843 18358 16297 18279 12554 19178 12476 20701 11774 20779 11228 21131 10059 21248 8811 21248 7563 20975 6316 20935 5380 19490 5146 14022 5068 2616 5068";
			ct_Shape.fillcolor = "black";
			ct_Shape.stroked = NPOI.OpenXmlFormats.Vml.ST_TrueFalse.@false;
			CT_TextPath ct_TextPath2 = ct_Shape.AddNewTextpath();
			ct_TextPath2.style = "font-family:&quot;Cambria&quot;;font-size:1pt";
			ct_TextPath2.@string = text;
			ct_Picture.Set(ct_Group);
			return new XWPFParagraph(ct_P, this.doc);
		}

		// Token: 0x0400020E RID: 526
		public static ST_HdrFtr DEFAULT = ST_HdrFtr.@default;

		// Token: 0x0400020F RID: 527
		public static ST_HdrFtr EVEN = ST_HdrFtr.even;

		// Token: 0x04000210 RID: 528
		public static ST_HdrFtr FIRST = ST_HdrFtr.first;

		// Token: 0x04000211 RID: 529
		private XWPFDocument doc;

		// Token: 0x04000212 RID: 530
		private XWPFHeader firstPageHeader;

		// Token: 0x04000213 RID: 531
		private XWPFFooter firstPageFooter;

		// Token: 0x04000214 RID: 532
		private XWPFHeader evenPageHeader;

		// Token: 0x04000215 RID: 533
		private XWPFFooter evenPageFooter;

		// Token: 0x04000216 RID: 534
		private XWPFHeader defaultHeader;

		// Token: 0x04000217 RID: 535
		private XWPFFooter defaultFooter;
	}
}
