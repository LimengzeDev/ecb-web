using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.Util;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000C3 RID: 195
	public class XWPFHeader : XWPFHeaderFooter
	{
		// Token: 0x06000A22 RID: 2594 RVA: 0x00027142 File Offset: 0x00025342
		public XWPFHeader()
		{
			this.headerFooter = new CT_Hdr();
			base.ReadHdrFtr();
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0002715B File Offset: 0x0002535B
		public XWPFHeader(POIXMLDocumentPart parent, PackagePart part, PackageRelationship rel) : base(parent, part, rel)
		{
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00027168 File Offset: 0x00025368
		public XWPFHeader(XWPFDocument doc, CT_HdrFtr hdrFtr) : base(doc, hdrFtr)
		{
			foreach (object obj in hdrFtr.Items)
			{
				if (obj is CT_P)
				{
					XWPFParagraph item = new XWPFParagraph((CT_P)obj, this);
					this.paragraphs.Add(item);
				}
				if (obj is CT_Tbl)
				{
					XWPFTable item2 = new XWPFTable((CT_Tbl)obj, this);
					this.tables.Add(item2);
				}
			}
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x00027204 File Offset: 0x00025404
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			using (Stream outputStream = packagePart.GetOutputStream())
			{
				HdrDocument hdrDocument = new HdrDocument((CT_Hdr)this.headerFooter);
				hdrDocument.Save(outputStream);
			}
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00027254 File Offset: 0x00025454
		internal override void OnDocumentRead()
		{
			base.OnDocumentRead();
			try
			{
				XmlDocument doc = DocumentHelper.LoadDocument(base.GetPackagePart().GetInputStream());
				HdrDocument hdrDocument = HdrDocument.Parse(doc, POIXMLDocumentPart.NamespaceManager);
				this.headerFooter = hdrDocument.Hdr;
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
					if (obj is CT_SdtBlock)
					{
						XWPFSDT item3 = new XWPFSDT((CT_SdtBlock)obj, this);
						this.bodyElements.Add(item3);
					}
				}
			}
			catch (Exception ex)
			{
				throw new POIXMLException(ex);
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x0002737C File Offset: 0x0002557C
		public override BodyType PartType
		{
			get
			{
				return BodyType.HEADER;
			}
		}
	}
}
