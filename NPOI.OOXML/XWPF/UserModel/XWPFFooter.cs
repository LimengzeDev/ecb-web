using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000C0 RID: 192
	public class XWPFFooter : XWPFHeaderFooter
	{
		// Token: 0x060009F3 RID: 2547 RVA: 0x00026890 File Offset: 0x00024A90
		public XWPFFooter()
		{
			this.headerFooter = new CT_Ftr();
			base.ReadHdrFtr();
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x000268AC File Offset: 0x00024AAC
		public XWPFFooter(XWPFDocument doc, CT_HdrFtr hdrFtr) : base(doc, hdrFtr)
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

		// Token: 0x060009F5 RID: 2549 RVA: 0x00026948 File Offset: 0x00024B48
		public XWPFFooter(POIXMLDocumentPart parent, PackagePart part, PackageRelationship rel) : base(parent, part, rel)
		{
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00026954 File Offset: 0x00024B54
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			using (Stream outputStream = packagePart.GetOutputStream())
			{
				FtrDocument ftrDocument = new FtrDocument((CT_Ftr)this.headerFooter);
				ftrDocument.Save(outputStream);
			}
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000269A4 File Offset: 0x00024BA4
		internal override void OnDocumentRead()
		{
			base.OnDocumentRead();
			try
			{
				XmlDocument doc = POIXMLDocumentPart.ConvertStreamToXml(base.GetPackagePart().GetInputStream());
				FtrDocument ftrDocument = FtrDocument.Parse(doc, POIXMLDocumentPart.NamespaceManager);
				this.headerFooter = ftrDocument.Ftr;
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

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00026ACC File Offset: 0x00024CCC
		public override BodyType PartType
		{
			get
			{
				return BodyType.FOOTER;
			}
		}
	}
}
