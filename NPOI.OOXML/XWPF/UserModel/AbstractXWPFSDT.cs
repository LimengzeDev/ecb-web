using System;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000A1 RID: 161
	public abstract class AbstractXWPFSDT : ISDTContents
	{
		// Token: 0x06000923 RID: 2339 RVA: 0x00024018 File Offset: 0x00022218
		public AbstractXWPFSDT(CT_SdtPr pr, IBody part)
		{
			CT_String[] aliasArray = pr.GetAliasArray();
			if (aliasArray != null && aliasArray.Length > 0)
			{
				this.title = aliasArray[0].val;
			}
			else
			{
				this.title = "";
			}
			CT_String[] aliasArray2 = pr.GetAliasArray();
			if (aliasArray2 != null && aliasArray2.Length > 0)
			{
				this.tag = aliasArray2[0].val;
			}
			else
			{
				this.tag = "";
			}
			this.part = part;
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00024088 File Offset: 0x00022288
		public string GetTitle()
		{
			return this.title;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00024090 File Offset: 0x00022290
		public string GetTag()
		{
			return this.tag;
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000926 RID: 2342
		public abstract ISDTContent Content { get; }

		// Token: 0x06000927 RID: 2343 RVA: 0x00024098 File Offset: 0x00022298
		public IBody GetBody()
		{
			return null;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0002409B File Offset: 0x0002229B
		public POIXMLDocumentPart GetPart()
		{
			return this.part.Part;
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x000240A8 File Offset: 0x000222A8
		public BodyType GetPartType()
		{
			return BodyType.CONTENTCONTROL;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x000240AB File Offset: 0x000222AB
		public BodyElementType GetElementType()
		{
			return BodyElementType.CONTENTCONTROL;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x000240AE File Offset: 0x000222AE
		public XWPFDocument GetDocument()
		{
			return this.part.GetXWPFDocument();
		}

		// Token: 0x04000219 RID: 537
		private string title;

		// Token: 0x0400021A RID: 538
		private string tag;

		// Token: 0x0400021B RID: 539
		private IBody part;
	}
}
