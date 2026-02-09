using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.Util;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000BF RID: 191
	public abstract class XWPFHeaderFooter : POIXMLDocumentPart, IBody
	{
		// Token: 0x060009D5 RID: 2517 RVA: 0x000261B4 File Offset: 0x000243B4
		public XWPFHeaderFooter(XWPFDocument doc, CT_HdrFtr hdrFtr)
		{
			if (doc == null)
			{
				throw new NullReferenceException();
			}
			this.document = doc;
			this.headerFooter = hdrFtr;
			this.ReadHdrFtr();
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00026213 File Offset: 0x00024413
		protected XWPFHeaderFooter()
		{
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0002624C File Offset: 0x0002444C
		public XWPFHeaderFooter(POIXMLDocumentPart parent, PackagePart part, PackageRelationship rel) : base(parent, part, rel)
		{
			this.document = (XWPFDocument)base.GetParent();
			if (this.document == null)
			{
				throw new NullReferenceException();
			}
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x000262B0 File Offset: 0x000244B0
		internal override void OnDocumentRead()
		{
			foreach (POIXMLDocumentPart poixmldocumentPart in base.GetRelations())
			{
				if (poixmldocumentPart is XWPFPictureData)
				{
					XWPFPictureData xwpfpictureData = (XWPFPictureData)poixmldocumentPart;
					this.pictures.Add(xwpfpictureData);
					this.document.RegisterPackagePictureData(xwpfpictureData);
				}
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00026324 File Offset: 0x00024524
		public CT_HdrFtr _getHdrFtr()
		{
			return this.headerFooter;
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0002632C File Offset: 0x0002452C
		public IList<IBodyElement> BodyElements
		{
			get
			{
				return this.bodyElements.AsReadOnly();
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x00026339 File Offset: 0x00024539
		public IList<XWPFParagraph> Paragraphs
		{
			get
			{
				return this.paragraphs.AsReadOnly();
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x00026346 File Offset: 0x00024546
		public IList<XWPFTable> Tables
		{
			get
			{
				return this.tables.AsReadOnly();
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x00026354 File Offset: 0x00024554
		public string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.paragraphs.Count; i++)
				{
					if (!this.paragraphs[i].IsEmpty)
					{
						string text = this.paragraphs[i].Text;
						if (text != null && text.Length > 0)
						{
							stringBuilder.Append(text);
							stringBuilder.Append('\n');
						}
					}
				}
				IList<XWPFTable> list = this.Tables;
				for (int j = 0; j < list.Count; j++)
				{
					string text2 = list[j].Text;
					if (text2 != null && text2.Length > 0)
					{
						stringBuilder.Append(text2);
						stringBuilder.Append('\n');
					}
				}
				foreach (IBodyElement bodyElement in this.BodyElements)
				{
					if (bodyElement is XWPFSDT)
					{
						stringBuilder.Append(((XWPFSDT)bodyElement).Content.Text + '\n');
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0002647C File Offset: 0x0002467C
		public void SetHeaderFooter(CT_HdrFtr headerFooter)
		{
			this.headerFooter = headerFooter;
			this.ReadHdrFtr();
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0002648C File Offset: 0x0002468C
		public XWPFTable GetTable(CT_Tbl ctTable)
		{
			foreach (XWPFTable xwpftable in this.tables)
			{
				if (xwpftable == null)
				{
					return null;
				}
				if (xwpftable.GetCTTbl().Equals(ctTable))
				{
					return xwpftable;
				}
			}
			return null;
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x000264F4 File Offset: 0x000246F4
		public XWPFParagraph GetParagraph(CT_P p)
		{
			foreach (XWPFParagraph xwpfparagraph in this.paragraphs)
			{
				if (xwpfparagraph.GetCTP().Equals(p))
				{
					return xwpfparagraph;
				}
			}
			return null;
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00026558 File Offset: 0x00024758
		public XWPFParagraph GetParagraphArray(int pos)
		{
			return this.paragraphs[pos];
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00026566 File Offset: 0x00024766
		public List<XWPFParagraph> GetListParagraph()
		{
			return this.paragraphs;
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x0002656E File Offset: 0x0002476E
		public IList<XWPFPictureData> AllPictures
		{
			get
			{
				return this.pictures.AsReadOnly();
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x0002657B File Offset: 0x0002477B
		public IList<XWPFPictureData> AllPackagePictures
		{
			get
			{
				return this.document.AllPackagePictures;
			}
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00026588 File Offset: 0x00024788
		public string AddPictureData(byte[] pictureData, int format)
		{
			XWPFPictureData xwpfpictureData = this.document.FindPackagePictureData(pictureData, format);
			POIXMLRelation poixmlrelation = XWPFPictureData.RELATIONS[format];
			if (xwpfpictureData == null)
			{
				int nextPicNameNumber = this.document.GetNextPicNameNumber(format);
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
				this.document.RegisterPackagePictureData(xwpfpictureData);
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

		// Token: 0x060009E6 RID: 2534 RVA: 0x000266B8 File Offset: 0x000248B8
		public string AddPictureData(Stream is1, int format)
		{
			byte[] pictureData = IOUtils.ToByteArray(is1);
			return this.AddPictureData(pictureData, format);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x000266D4 File Offset: 0x000248D4
		public XWPFPictureData GetPictureDataByID(string blipID)
		{
			POIXMLDocumentPart relationById = base.GetRelationById(blipID);
			if (relationById != null && relationById is XWPFPictureData)
			{
				return (XWPFPictureData)relationById;
			}
			return null;
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x000266FC File Offset: 0x000248FC
		public POIXMLDocumentPart Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x000266FF File Offset: 0x000248FF
		public XWPFTable GetTableArray(int pos)
		{
			if (pos > 0 && pos < this.tables.Count)
			{
				return this.tables[pos];
			}
			return null;
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00026724 File Offset: 0x00024924
		public void InsertTable(int pos, XWPFTable table)
		{
			this.bodyElements.Insert(pos, table);
			int i;
			for (i = 0; i < this.headerFooter.GetTblList().Count; i++)
			{
				CT_Tbl tblArray = this.headerFooter.GetTblArray(i);
				if (tblArray == table.GetCTTbl())
				{
					break;
				}
			}
			this.tables.Insert(i, table);
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0002677C File Offset: 0x0002497C
		public void ReadHdrFtr()
		{
			this.bodyElements = new List<IBodyElement>();
			this.paragraphs = new List<XWPFParagraph>();
			this.tables = new List<XWPFTable>();
			foreach (object obj in this.headerFooter.Items)
			{
				if (obj is CT_P)
				{
					XWPFParagraph item = new XWPFParagraph((CT_P)obj, this);
					this.paragraphs.Add(item);
					this.bodyElements.Add(item);
				}
				if (obj is CT_Tbl)
				{
					XWPFTable item2 = new XWPFTable((CT_Tbl)obj, this);
					this.tables.Add(item2);
					this.bodyElements.Add(item2);
				}
			}
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0002684C File Offset: 0x00024A4C
		public XWPFTableCell GetTableCell(CT_Tc cell)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00026853 File Offset: 0x00024A53
		public void SetXWPFDocument(XWPFDocument doc)
		{
			this.document = doc;
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0002685C File Offset: 0x00024A5C
		public XWPFDocument GetXWPFDocument()
		{
			if (this.document != null)
			{
				return this.document;
			}
			return (XWPFDocument)base.GetParent();
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x00026878 File Offset: 0x00024A78
		public POIXMLDocumentPart Part
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0002687B File Offset: 0x00024A7B
		public virtual BodyType PartType
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00026882 File Offset: 0x00024A82
		public XWPFParagraph InsertNewParagraph(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00026889 File Offset: 0x00024A89
		public XWPFTable InsertNewTbl(XmlDocument cursor)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400038B RID: 907
		protected List<XWPFParagraph> paragraphs = new List<XWPFParagraph>(1);

		// Token: 0x0400038C RID: 908
		protected List<XWPFTable> tables = new List<XWPFTable>(1);

		// Token: 0x0400038D RID: 909
		protected List<XWPFPictureData> pictures = new List<XWPFPictureData>();

		// Token: 0x0400038E RID: 910
		protected List<IBodyElement> bodyElements = new List<IBodyElement>(1);

		// Token: 0x0400038F RID: 911
		protected CT_HdrFtr headerFooter;

		// Token: 0x04000390 RID: 912
		protected XWPFDocument document;
	}
}
