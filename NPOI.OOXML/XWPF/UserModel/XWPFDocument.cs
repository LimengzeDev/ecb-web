using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.Util;
using NPOI.XWPF.Model;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000BD RID: 189
	public class XWPFDocument : POIXMLDocument, Document, IBody
	{
		// Token: 0x06000977 RID: 2423 RVA: 0x00024888 File Offset: 0x00022A88
		public XWPFDocument(OPCPackage pkg) : base(pkg)
		{
			base.Load(XWPFFactory.GetInstance());
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00024930 File Offset: 0x00022B30
		public XWPFDocument(Stream is1) : base(PackageHelper.Open(is1))
		{
			base.Load(XWPFFactory.GetInstance());
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x000249DC File Offset: 0x00022BDC
		public XWPFDocument() : base(XWPFDocument.NewPackage())
		{
			this.OnDocumentCreate();
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00024A84 File Offset: 0x00022C84
		internal override void OnDocumentRead()
		{
			try
			{
				XmlDocument doc = DocumentHelper.LoadDocument(base.GetPackagePart().GetInputStream());
				DocumentDocument documentDocument = DocumentDocument.Parse(doc, POIXMLDocumentPart.NamespaceManager);
				this.ctDocument = documentDocument.Document;
				this.InitFootnotes();
				foreach (object obj in this.ctDocument.body.Items)
				{
					if (obj is CT_P)
					{
						XWPFParagraph item = new XWPFParagraph((CT_P)obj, this);
						this.bodyElements.Add(item);
						this.paragraphs.Add(item);
					}
					else if (obj is CT_Tbl)
					{
						XWPFTable item2 = new XWPFTable((CT_Tbl)obj, this);
						this.bodyElements.Add(item2);
						this.tables.Add(item2);
					}
					else if (obj is CT_SdtBlock)
					{
						XWPFSDT item3 = new XWPFSDT((CT_SdtBlock)obj, this);
						this.bodyElements.Add(item3);
						this.contentControls.Add(item3);
					}
				}
				if (documentDocument.Document.body.sectPr != null)
				{
					this.headerFooterPolicy = new XWPFHeaderFooterPolicy(this);
				}
				foreach (POIXMLDocumentPart poixmldocumentPart in base.GetRelations())
				{
					string relationshipType = poixmldocumentPart.GetPackageRelationship().RelationshipType;
					if (relationshipType.Equals(XWPFRelation.STYLES.Relation))
					{
						this.styles = (XWPFStyles)poixmldocumentPart;
						this.styles.OnDocumentRead();
					}
					else if (relationshipType.Equals(XWPFRelation.NUMBERING.Relation))
					{
						this.numbering = (XWPFNumbering)poixmldocumentPart;
						this.numbering.OnDocumentRead();
					}
					else if (relationshipType.Equals(XWPFRelation.FOOTER.Relation))
					{
						XWPFFooter xwpffooter = (XWPFFooter)poixmldocumentPart;
						this.footers.Add(xwpffooter);
						xwpffooter.OnDocumentRead();
					}
					else if (relationshipType.Equals(XWPFRelation.HEADER.Relation))
					{
						XWPFHeader xwpfheader = (XWPFHeader)poixmldocumentPart;
						this.headers.Add(xwpfheader);
						xwpfheader.OnDocumentRead();
					}
					else
					{
						if (relationshipType.Equals(XWPFRelation.COMMENT.Relation))
						{
							XmlDocument doc2 = POIXMLDocumentPart.ConvertStreamToXml(poixmldocumentPart.GetPackagePart().GetInputStream());
							CommentsDocument commentsDocument = CommentsDocument.Parse(doc2, POIXMLDocumentPart.NamespaceManager);
							using (List<CT_Comment>.Enumerator enumerator3 = commentsDocument.Comments.comment.GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									CT_Comment comment = enumerator3.Current;
									this.comments.Add(new XWPFComment(comment, this));
								}
								continue;
							}
						}
						if (relationshipType.Equals(XWPFRelation.SETTINGS.Relation))
						{
							this.Settings = (XWPFSettings)poixmldocumentPart;
							this.Settings.OnDocumentRead();
						}
						else if (relationshipType.Equals(XWPFRelation.IMAGES.Relation))
						{
							XWPFPictureData xwpfpictureData = (XWPFPictureData)poixmldocumentPart;
							xwpfpictureData.OnDocumentRead();
							this.RegisterPackagePictureData(xwpfpictureData);
							this.pictures.Add(xwpfpictureData);
						}
						else if (relationshipType.Equals(XWPFRelation.GLOSSARY_DOCUMENT.Relation))
						{
							foreach (POIXMLDocumentPart poixmldocumentPart2 in poixmldocumentPart.GetRelations())
							{
								try
								{
									poixmldocumentPart2.OnDocumentRead();
								}
								catch (Exception ex)
								{
									throw new POIXMLException(ex);
								}
							}
						}
					}
				}
				this.InitHyperlinks();
			}
			catch (XmlException ex2)
			{
				throw new POIXMLException(ex2);
			}
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00024EB0 File Offset: 0x000230B0
		private void InitHyperlinks()
		{
			try
			{
				foreach (PackageRelationship packageRelationship in base.GetPackagePart().GetRelationshipsByType(XWPFRelation.HYPERLINK.Relation))
				{
					this.hyperlinks.Add(new XWPFHyperlink(packageRelationship.Id, packageRelationship.TargetUri.ToString()));
				}
			}
			catch (InvalidDataException ex)
			{
				throw new POIXMLException(ex);
			}
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00024F24 File Offset: 0x00023124
		private void InitFootnotes()
		{
			foreach (POIXMLDocumentPart poixmldocumentPart in base.GetRelations())
			{
				string relationshipType = poixmldocumentPart.GetPackageRelationship().RelationshipType;
				if (relationshipType.Equals(XWPFRelation.FOOTNOTE.Relation))
				{
					this.footnotes = (XWPFFootnotes)poixmldocumentPart;
					this.footnotes.OnDocumentRead();
				}
				else if (relationshipType.Equals(XWPFRelation.ENDNOTE.Relation))
				{
					XmlDocument doc = POIXMLDocumentPart.ConvertStreamToXml(poixmldocumentPart.GetPackagePart().GetInputStream());
					EndnotesDocument endnotesDocument = EndnotesDocument.Parse(doc, POIXMLDocumentPart.NamespaceManager);
					foreach (CT_FtnEdn ct_FtnEdn in endnotesDocument.Endnotes.endnote)
					{
						this.endnotes.Add(int.Parse(ct_FtnEdn.id), new XWPFFootnote(this, ct_FtnEdn));
					}
				}
			}
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00025044 File Offset: 0x00023244
		protected static OPCPackage NewPackage()
		{
			OPCPackage result;
			try
			{
				OPCPackage opcpackage = OPCPackage.Create(new MemoryStream());
				PackagePartName packagePartName = PackagingUriHelper.CreatePartName(XWPFRelation.DOCUMENT.DefaultFileName);
				opcpackage.AddRelationship(packagePartName, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument");
				opcpackage.CreatePart(packagePartName, XWPFRelation.DOCUMENT.ContentType);
				opcpackage.GetPackageProperties().SetCreatorProperty(POIXMLDocument.DOCUMENT_CREATOR);
				result = opcpackage;
			}
			catch (Exception ex)
			{
				throw new POIXMLException(ex);
			}
			return result;
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x000250BC File Offset: 0x000232BC
		internal override void OnDocumentCreate()
		{
			this.ctDocument = new CT_Document();
			this.ctDocument.AddNewBody();
			this.Settings = (XWPFSettings)base.CreateRelationship(XWPFRelation.SETTINGS, XWPFFactory.GetInstance());
			this.CreateStyles();
			ExtendedProperties extendedProperties = base.GetProperties().ExtendedProperties;
			extendedProperties.GetUnderlyingProperties().Application = POIXMLDocument.DOCUMENT_CREATOR;
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x0002511D File Offset: 0x0002331D
		public CT_Document Document
		{
			get
			{
				return this.ctDocument;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x00025125 File Offset: 0x00023325
		internal IdentifierManager DrawingIdManager
		{
			get
			{
				return this.drawingIdManager;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x0002512D File Offset: 0x0002332D
		public IList<IBodyElement> BodyElements
		{
			get
			{
				return this.bodyElements.AsReadOnly();
			}
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0002513A File Offset: 0x0002333A
		public IEnumerator<IBodyElement> GetBodyElementsIterator()
		{
			return this.bodyElements.GetEnumerator();
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x0002514C File Offset: 0x0002334C
		public IList<XWPFParagraph> Paragraphs
		{
			get
			{
				return this.paragraphs.AsReadOnly();
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x00025159 File Offset: 0x00023359
		public IList<XWPFTable> Tables
		{
			get
			{
				return this.tables.AsReadOnly();
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00025166 File Offset: 0x00023366
		public XWPFTable GetTableArray(int pos)
		{
			if (pos > 0 && pos < this.tables.Count)
			{
				return this.tables[pos];
			}
			return null;
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x00025188 File Offset: 0x00023388
		public IList<XWPFFooter> FooterList
		{
			get
			{
				return this.footers.AsReadOnly();
			}
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00025195 File Offset: 0x00023395
		public XWPFFooter GetFooterArray(int pos)
		{
			return this.footers[pos];
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x000251A3 File Offset: 0x000233A3
		public IList<XWPFHeader> HeaderList
		{
			get
			{
				return this.headers.AsReadOnly();
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x000251B0 File Offset: 0x000233B0
		public XWPFHeader GetHeaderArray(int pos)
		{
			return this.headers[pos];
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x000251BE File Offset: 0x000233BE
		public string GetTblStyle(XWPFTable table)
		{
			return table.StyleID;
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x000251C8 File Offset: 0x000233C8
		public XWPFHyperlink GetHyperlinkByID(string id)
		{
			foreach (XWPFHyperlink xwpfhyperlink in this.hyperlinks)
			{
				if (xwpfhyperlink.Id.Equals(id))
				{
					return xwpfhyperlink;
				}
			}
			return null;
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00025208 File Offset: 0x00023408
		public XWPFFootnote GetFootnoteByID(int id)
		{
			if (this.footnotes == null)
			{
				return null;
			}
			return this.footnotes.GetFootnoteById(id);
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x00025220 File Offset: 0x00023420
		public Dictionary<int, XWPFFootnote> Endnotes
		{
			get
			{
				return this.endnotes;
			}
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00025228 File Offset: 0x00023428
		public XWPFFootnote GetEndnoteByID(int id)
		{
			if (this.endnotes == null || !this.endnotes.ContainsKey(id))
			{
				return null;
			}
			return this.endnotes[id];
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0002524E File Offset: 0x0002344E
		public List<XWPFFootnote> GetFootnotes()
		{
			if (this.footnotes == null)
			{
				return new List<XWPFFootnote>();
			}
			return this.footnotes.GetFootnotesList();
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00025269 File Offset: 0x00023469
		public XWPFHyperlink[] GetHyperlinks()
		{
			return this.hyperlinks.ToArray();
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00025278 File Offset: 0x00023478
		public XWPFComment GetCommentByID(string id)
		{
			foreach (XWPFComment xwpfcomment in this.comments)
			{
				if (xwpfcomment.Id.Equals(id))
				{
					return xwpfcomment;
				}
			}
			return null;
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x000252B8 File Offset: 0x000234B8
		public XWPFComment[] GetComments()
		{
			return this.comments.ToArray();
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x000252C8 File Offset: 0x000234C8
		public PackagePart GetPartById(string id)
		{
			PackagePart relatedPart;
			try
			{
				PackagePart corePart = base.CorePart;
				relatedPart = corePart.GetRelatedPart(corePart.GetRelationship(id));
			}
			catch (Exception innerException)
			{
				throw new ArgumentException("GetTargetPart exception", innerException);
			}
			return relatedPart;
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0002530C File Offset: 0x0002350C
		public XWPFHeaderFooterPolicy GetHeaderFooterPolicy()
		{
			return this.headerFooterPolicy;
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00025314 File Offset: 0x00023514
		public CT_Styles GetCTStyle()
		{
			PackagePart[] relatedByType;
			try
			{
				relatedByType = base.GetRelatedByType(XWPFRelation.STYLES.Relation);
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException("get Style document part exception", innerException);
			}
			if (relatedByType.Length != 1)
			{
				throw new InvalidOperationException("Expecting one Styles document part, but found " + relatedByType.Length);
			}
			XmlDocument doc = POIXMLDocumentPart.ConvertStreamToXml(relatedByType[0].GetInputStream());
			StylesDocument stylesDocument = StylesDocument.Parse(doc, POIXMLDocumentPart.NamespaceManager);
			return stylesDocument.Styles;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00025390 File Offset: 0x00023590
		public override List<PackagePart> GetAllEmbedds()
		{
			List<PackagePart> list = new List<PackagePart>();
			PackagePart packagePart = base.GetPackagePart();
			foreach (PackageRelationship rel in base.GetPackagePart().GetRelationshipsByType(POIXMLDocument.OLE_OBJECT_REL_TYPE))
			{
				list.Add(packagePart.GetRelatedPart(rel));
			}
			foreach (PackageRelationship rel2 in base.GetPackagePart().GetRelationshipsByType(POIXMLDocument.PACK_OBJECT_REL_TYPE))
			{
				list.Add(packagePart.GetRelatedPart(rel2));
			}
			return list;
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00025454 File Offset: 0x00023654
		private int GetBodyElementSpecificPos(int pos, List<IBodyElement> list)
		{
			if (list.Count == 0)
			{
				return -1;
			}
			if (pos >= 0 && pos < this.bodyElements.Count)
			{
				IBodyElement bodyElement = this.bodyElements[pos];
				if (bodyElement.ElementType != list[0].ElementType)
				{
					return -1;
				}
				int num = Math.Min(pos, list.Count - 1);
				for (int i = num; i >= 0; i--)
				{
					if (list[i] == bodyElement)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x000254C8 File Offset: 0x000236C8
		public int GetParagraphPos(int pos)
		{
			List<IBodyElement> list = new List<IBodyElement>();
			foreach (IBodyElement item in this.paragraphs)
			{
				list.Add(item);
			}
			return this.GetBodyElementSpecificPos(pos, list);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0002552C File Offset: 0x0002372C
		public int GetTablePos(int pos)
		{
			List<IBodyElement> list = new List<IBodyElement>();
			foreach (IBodyElement item in this.tables)
			{
				list.Add(item);
			}
			return this.GetBodyElementSpecificPos(pos, list);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00025590 File Offset: 0x00023790
		public XWPFParagraph InsertNewParagraph(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00025597 File Offset: 0x00023797
		public XWPFTable InsertNewTbl(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0002559E File Offset: 0x0002379E
		private bool IsCursorInBody(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x000255A8 File Offset: 0x000237A8
		private int GetPosOfBodyElement(IBodyElement needle)
		{
			BodyElementType elementType = needle.ElementType;
			for (int i = 0; i < this.bodyElements.Count; i++)
			{
				IBodyElement bodyElement = this.bodyElements[i];
				if (bodyElement.ElementType == elementType && bodyElement.Equals(needle))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x000255F4 File Offset: 0x000237F4
		public int GetPosOfParagraph(XWPFParagraph p)
		{
			return this.GetPosOfBodyElement(p);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x000255FD File Offset: 0x000237FD
		public int GetPosOfTable(XWPFTable t)
		{
			return this.GetPosOfBodyElement(t);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00025608 File Offset: 0x00023808
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			using (Stream outputStream = packagePart.GetOutputStream())
			{
				DocumentDocument documentDocument = new DocumentDocument(this.ctDocument);
				documentDocument.Save(outputStream);
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00025654 File Offset: 0x00023854
		private int GetRelationIndex(XWPFRelation relation)
		{
			List<POIXMLDocumentPart> relations = base.GetRelations();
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

		// Token: 0x060009A2 RID: 2466 RVA: 0x000256A4 File Offset: 0x000238A4
		public XWPFParagraph CreateParagraph()
		{
			XWPFParagraph xwpfparagraph = new XWPFParagraph(this.ctDocument.body.AddNewP(), this);
			this.bodyElements.Add(xwpfparagraph);
			this.paragraphs.Add(xwpfparagraph);
			return xwpfparagraph;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000256E4 File Offset: 0x000238E4
		public XWPFNumbering CreateNumbering()
		{
			if (this.numbering == null)
			{
				NumberingDocument numberingDocument = new NumberingDocument();
				XWPFRelation xwpfrelation = XWPFRelation.NUMBERING;
				int relationIndex = this.GetRelationIndex(xwpfrelation);
				XWPFNumbering xwpfnumbering = (XWPFNumbering)base.CreateRelationship(xwpfrelation, XWPFFactory.GetInstance(), relationIndex);
				xwpfnumbering.SetNumbering(numberingDocument.Numbering);
				this.numbering = xwpfnumbering;
			}
			return this.numbering;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0002573C File Offset: 0x0002393C
		public XWPFStyles CreateStyles()
		{
			if (this.styles == null)
			{
				StylesDocument stylesDocument = new StylesDocument();
				XWPFRelation xwpfrelation = XWPFRelation.STYLES;
				int relationIndex = this.GetRelationIndex(xwpfrelation);
				XWPFStyles xwpfstyles = (XWPFStyles)base.CreateRelationship(xwpfrelation, XWPFFactory.GetInstance(), relationIndex);
				xwpfstyles.SetStyles(stylesDocument.Styles);
				this.styles = xwpfstyles;
			}
			return this.styles;
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00025794 File Offset: 0x00023994
		public XWPFFootnotes CreateFootnotes()
		{
			if (this.footnotes == null)
			{
				FootnotesDocument footnotesDocument = new FootnotesDocument();
				XWPFRelation footnote = XWPFRelation.FOOTNOTE;
				int relationIndex = this.GetRelationIndex(footnote);
				XWPFFootnotes xwpffootnotes = (XWPFFootnotes)base.CreateRelationship(footnote, XWPFFactory.GetInstance(), relationIndex);
				xwpffootnotes.SetFootnotes(footnotesDocument.Footnotes);
				this.footnotes = xwpffootnotes;
			}
			return this.footnotes;
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x000257E9 File Offset: 0x000239E9
		public XWPFFootnote AddFootnote(CT_FtnEdn note)
		{
			return this.footnotes.AddFootnote(note);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x000257F8 File Offset: 0x000239F8
		public XWPFFootnote AddEndnote(CT_FtnEdn note)
		{
			XWPFFootnote xwpffootnote = new XWPFFootnote(this, note);
			this.endnotes.Add(int.Parse(note.id), xwpffootnote);
			return xwpffootnote;
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00025828 File Offset: 0x00023A28
		public bool RemoveBodyElement(int pos)
		{
			if (pos >= 0 && pos < this.bodyElements.Count)
			{
				BodyElementType elementType = this.bodyElements[pos].ElementType;
				if (elementType == BodyElementType.TABLE)
				{
					int tablePos = this.GetTablePos(pos);
					this.tables.RemoveAt(tablePos);
					this.ctDocument.body.RemoveTbl(tablePos);
				}
				if (elementType == BodyElementType.PARAGRAPH)
				{
					int paragraphPos = this.GetParagraphPos(pos);
					this.paragraphs.RemoveAt(paragraphPos);
					this.ctDocument.body.RemoveP(paragraphPos);
				}
				this.bodyElements.RemoveAt(pos);
				return true;
			}
			return false;
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x000258BD File Offset: 0x00023ABD
		public void SetParagraph(XWPFParagraph paragraph, int pos)
		{
			this.paragraphs[pos] = paragraph;
			this.ctDocument.body.SetPArray(pos, paragraph.GetCTP());
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x000258E4 File Offset: 0x00023AE4
		public XWPFParagraph GetLastParagraph()
		{
			int index = this.paragraphs.ToArray().Length - 1;
			return this.paragraphs[index];
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00025910 File Offset: 0x00023B10
		public XWPFTable CreateTable()
		{
			XWPFTable xwpftable = new XWPFTable(this.ctDocument.body.AddNewTbl(), this);
			this.bodyElements.Add(xwpftable);
			this.tables.Add(xwpftable);
			return xwpftable;
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00025950 File Offset: 0x00023B50
		public XWPFTable CreateTable(int rows, int cols)
		{
			XWPFTable xwpftable = new XWPFTable(this.ctDocument.body.AddNewTbl(), this, rows, cols);
			this.bodyElements.Add(xwpftable);
			this.tables.Add(xwpftable);
			return xwpftable;
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00025990 File Offset: 0x00023B90
		public void CreateTOC()
		{
			CT_SdtBlock block = this.Document.body.AddNewSdt();
			TOC toc = new TOC(block);
			foreach (XWPFParagraph xwpfparagraph in this.paragraphs)
			{
				string style = xwpfparagraph.Style;
				if (style != null && style.StartsWith("Heading"))
				{
					try
					{
						int level = int.Parse(style.Substring("Heading".Length));
						toc.AddRow(level, xwpfparagraph.Text, 1, "112723803");
					}
					catch (FormatException)
					{
					}
				}
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00025A48 File Offset: 0x00023C48
		public void SetTable(int pos, XWPFTable table)
		{
			this.tables[pos] = table;
			this.ctDocument.body.SetTblArray(pos, table.GetCTTbl());
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00025A6E File Offset: 0x00023C6E
		public bool IsEnforcedReadonlyProtection()
		{
			return this.Settings.IsEnforcedWith(ST_DocProtect.readOnly);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00025A7C File Offset: 0x00023C7C
		public bool IsEnforcedFillingFormsProtection()
		{
			return this.Settings.IsEnforcedWith(ST_DocProtect.forms);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00025A8A File Offset: 0x00023C8A
		public bool IsEnforcedCommentsProtection()
		{
			return this.Settings.IsEnforcedWith(ST_DocProtect.comments);
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00025A98 File Offset: 0x00023C98
		public bool IsEnforcedTrackedChangesProtection()
		{
			return this.Settings.IsEnforcedWith(ST_DocProtect.trackedChanges);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00025AA6 File Offset: 0x00023CA6
		public bool IsEnforcedUpdateFields()
		{
			return this.Settings.IsUpdateFields();
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00025AB3 File Offset: 0x00023CB3
		public void EnforceReadonlyProtection()
		{
			this.Settings.SetEnforcementEditValue(ST_DocProtect.readOnly);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00025AC1 File Offset: 0x00023CC1
		public void EnforceFillingFormsProtection()
		{
			this.Settings.SetEnforcementEditValue(ST_DocProtect.forms);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00025ACF File Offset: 0x00023CCF
		public void EnforceCommentsProtection()
		{
			this.Settings.SetEnforcementEditValue(ST_DocProtect.comments);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00025ADD File Offset: 0x00023CDD
		public void EnforceTrackedChangesProtection()
		{
			this.Settings.SetEnforcementEditValue(ST_DocProtect.trackedChanges);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00025AEB File Offset: 0x00023CEB
		public void RemoveProtectionEnforcement()
		{
			this.Settings.RemoveEnforcement();
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00025AF8 File Offset: 0x00023CF8
		public void EnforceUpdateFields()
		{
			this.Settings.SetUpdateFields();
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x00025B05 File Offset: 0x00023D05
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x00025B12 File Offset: 0x00023D12
		public bool IsTrackRevisions
		{
			get
			{
				return this.Settings.IsTrackRevisions;
			}
			set
			{
				this.Settings.IsTrackRevisions = value;
			}
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00025B20 File Offset: 0x00023D20
		public void InsertTable(int pos, XWPFTable table)
		{
			this.bodyElements.Insert(pos, table);
			CT_Tbl[] tblArray = this.ctDocument.body.GetTblArray();
			int num = 0;
			while (num < tblArray.Length && tblArray[num] != table.GetCTTbl())
			{
				num++;
			}
			this.tables.Insert(num, table);
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x00025B71 File Offset: 0x00023D71
		public IList<XWPFPictureData> AllPictures
		{
			get
			{
				return this.pictures.AsReadOnly();
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00025B80 File Offset: 0x00023D80
		public IList<XWPFPictureData> AllPackagePictures
		{
			get
			{
				List<XWPFPictureData> list = new List<XWPFPictureData>();
				foreach (List<XWPFPictureData> collection in this.packagePictures.Values)
				{
					list.AddRange(collection);
				}
				return list.AsReadOnly();
			}
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00025BE4 File Offset: 0x00023DE4
		public void RegisterPackagePictureData(XWPFPictureData picData)
		{
			List<XWPFPictureData> list = null;
			if (this.packagePictures.ContainsKey(picData.Checksum))
			{
				list = this.packagePictures[picData.Checksum];
			}
			if (list == null)
			{
				list = new List<XWPFPictureData>(1);
				this.packagePictures.Add(picData.Checksum, list);
			}
			if (!list.Contains(picData))
			{
				list.Add(picData);
			}
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00025C44 File Offset: 0x00023E44
		public XWPFPictureData FindPackagePictureData(byte[] pictureData, int format)
		{
			long key = IOUtils.CalculateChecksum(pictureData);
			XWPFPictureData xwpfpictureData = null;
			List<XWPFPictureData> list = null;
			if (this.packagePictures.ContainsKey(key))
			{
				list = this.packagePictures[key];
			}
			if (list != null)
			{
				IEnumerator<XWPFPictureData> enumerator = list.GetEnumerator();
				while (enumerator.MoveNext() && xwpfpictureData == null)
				{
					XWPFPictureData xwpfpictureData2 = enumerator.Current;
					if (Arrays.Equals(pictureData, xwpfpictureData2.Data))
					{
						xwpfpictureData = xwpfpictureData2;
					}
				}
			}
			return xwpfpictureData;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00025CB0 File Offset: 0x00023EB0
		public string AddPictureData(byte[] pictureData, int format)
		{
			XWPFPictureData xwpfpictureData = this.FindPackagePictureData(pictureData, format);
			POIXMLRelation poixmlrelation = XWPFPictureData.RELATIONS[format];
			if (xwpfpictureData == null)
			{
				int nextPicNameNumber = this.GetNextPicNameNumber(format);
				xwpfpictureData = (XWPFPictureData)base.CreateRelationship(poixmlrelation, XWPFFactory.GetInstance(), nextPicNameNumber);
				PackagePart packagePart = xwpfpictureData.GetPackagePart();
				Stream stream = null;
				try
				{
					stream = packagePart.GetOutputStream();
					stream.Write(pictureData, 0, pictureData.Length);
				}
				catch (IOException ex)
				{
					throw new POIXMLException(ex);
				}
				finally
				{
					try
					{
						if (stream != null)
						{
							stream.Close();
						}
					}
					catch (IOException)
					{
					}
				}
				this.RegisterPackagePictureData(xwpfpictureData);
				this.pictures.Add(xwpfpictureData);
				return base.GetRelationId(xwpfpictureData);
			}
			if (!base.GetRelations().Contains(xwpfpictureData))
			{
				PackagePart packagePart2 = xwpfpictureData.GetPackagePart();
				TargetMode targetMode = TargetMode.Internal;
				PackagePartName partName = packagePart2.PartName;
				string relation = poixmlrelation.Relation;
				PackageRelationship packageRelationship = base.GetPackagePart().AddRelationship(partName, targetMode, relation);
				string id = packageRelationship.Id;
				base.AddRelation(id, xwpfpictureData);
				this.pictures.Add(xwpfpictureData);
				return id;
			}
			return base.GetRelationId(xwpfpictureData);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00025DD4 File Offset: 0x00023FD4
		public string AddPictureData(Stream is1, int format)
		{
			string result;
			try
			{
				byte[] pictureData = IOUtils.ToByteArray(is1);
				result = this.AddPictureData(pictureData, format);
			}
			catch (IOException ex)
			{
				throw new POIXMLException(ex);
			}
			return result;
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00025E0C File Offset: 0x0002400C
		public int GetNextPicNameNumber(int format)
		{
			int num = this.AllPackagePictures.Count + 1;
			string fileName = XWPFPictureData.RELATIONS[format].GetFileName(num);
			PackagePartName partName = PackagingUriHelper.CreatePartName(fileName);
			while (base.Package.GetPart(partName) != null)
			{
				num++;
				fileName = XWPFPictureData.RELATIONS[format].GetFileName(num);
				partName = PackagingUriHelper.CreatePartName(fileName);
			}
			return num;
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00025E68 File Offset: 0x00024068
		public XWPFPictureData GetPictureDataByID(string blipID)
		{
			POIXMLDocumentPart relationById = base.GetRelationById(blipID);
			if (relationById is XWPFPictureData)
			{
				return (XWPFPictureData)relationById;
			}
			return null;
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00025E8F File Offset: 0x0002408F
		public XWPFNumbering GetNumbering()
		{
			if (this.numbering == null)
			{
				this.numbering = new XWPFNumbering();
			}
			return this.numbering;
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00025EAA File Offset: 0x000240AA
		public XWPFStyles GetStyles()
		{
			return this.styles;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00025EB4 File Offset: 0x000240B4
		public XWPFParagraph GetParagraph(CT_P p)
		{
			for (int i = 0; i < this.Paragraphs.Count; i++)
			{
				if (this.Paragraphs[i].GetCTP() == p)
				{
					return this.Paragraphs[i];
				}
			}
			return null;
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00025EFC File Offset: 0x000240FC
		public XWPFTable GetTable(CT_Tbl ctTbl)
		{
			for (int i = 0; i < this.tables.Count; i++)
			{
				if (this.tables[i].GetCTTbl() == ctTbl)
				{
					return this.tables[i];
				}
			}
			return null;
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00025F41 File Offset: 0x00024141
		public IEnumerator<XWPFTable> GetTablesEnumerator()
		{
			return this.tables.GetEnumerator();
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00025F53 File Offset: 0x00024153
		public IEnumerator<XWPFParagraph> GetParagraphsEnumerator()
		{
			return this.paragraphs.GetEnumerator();
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00025F65 File Offset: 0x00024165
		public XWPFParagraph GetParagraphArray(int pos)
		{
			if (pos >= 0 && pos < this.paragraphs.Count)
			{
				return this.paragraphs[pos];
			}
			return null;
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00025F87 File Offset: 0x00024187
		public POIXMLDocumentPart Part
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x00025F8A File Offset: 0x0002418A
		public BodyType PartType
		{
			get
			{
				return BodyType.DOCUMENT;
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00025F90 File Offset: 0x00024190
		public XWPFTableCell GetTableCell(CT_Tc cell)
		{
			if (cell == null || !(cell.Parent is CT_Row))
			{
				return null;
			}
			object parent = ((CT_Row)cell.Parent).Parent;
			if (parent == null || !(parent is CT_Tbl))
			{
				return null;
			}
			XWPFTable table = this.GetTable((CT_Tbl)parent);
			if (table == null)
			{
				return null;
			}
			XWPFTableRow row = table.GetRow((CT_Row)cell.Parent);
			if (row == null)
			{
				return null;
			}
			return row.GetTableCell(cell);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00025FFD File Offset: 0x000241FD
		public XWPFDocument GetXWPFDocument()
		{
			return this;
		}

		// Token: 0x04000377 RID: 887
		private CT_Document ctDocument;

		// Token: 0x04000378 RID: 888
		private XWPFSettings Settings;

		// Token: 0x04000379 RID: 889
		private IdentifierManager drawingIdManager = new IdentifierManager(0L, (long)((ulong)-1));

		// Token: 0x0400037A RID: 890
		protected List<XWPFFooter> footers = new List<XWPFFooter>();

		// Token: 0x0400037B RID: 891
		protected List<XWPFHeader> headers = new List<XWPFHeader>();

		// Token: 0x0400037C RID: 892
		protected List<XWPFComment> comments = new List<XWPFComment>();

		// Token: 0x0400037D RID: 893
		protected List<XWPFHyperlink> hyperlinks = new List<XWPFHyperlink>();

		// Token: 0x0400037E RID: 894
		protected List<XWPFParagraph> paragraphs = new List<XWPFParagraph>();

		// Token: 0x0400037F RID: 895
		protected List<XWPFTable> tables = new List<XWPFTable>();

		// Token: 0x04000380 RID: 896
		protected List<XWPFSDT> contentControls = new List<XWPFSDT>();

		// Token: 0x04000381 RID: 897
		protected List<IBodyElement> bodyElements = new List<IBodyElement>();

		// Token: 0x04000382 RID: 898
		protected List<XWPFPictureData> pictures = new List<XWPFPictureData>();

		// Token: 0x04000383 RID: 899
		protected Dictionary<long, List<XWPFPictureData>> packagePictures = new Dictionary<long, List<XWPFPictureData>>();

		// Token: 0x04000384 RID: 900
		protected Dictionary<int, XWPFFootnote> endnotes = new Dictionary<int, XWPFFootnote>();

		// Token: 0x04000385 RID: 901
		protected XWPFNumbering numbering;

		// Token: 0x04000386 RID: 902
		protected XWPFStyles styles;

		// Token: 0x04000387 RID: 903
		protected XWPFFootnotes footnotes;

		// Token: 0x04000388 RID: 904
		private XWPFHeaderFooterPolicy headerFooterPolicy;
	}
}
