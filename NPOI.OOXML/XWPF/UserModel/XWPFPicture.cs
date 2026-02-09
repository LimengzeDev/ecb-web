using System;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Dml;
using NPOI.OpenXmlFormats.Dml.Picture;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000CB RID: 203
	public class XWPFPicture
	{
		// Token: 0x06000AEC RID: 2796 RVA: 0x0002AA71 File Offset: 0x00028C71
		public XWPFPicture(CT_Picture ctPic, XWPFRun Run)
		{
			this.run = Run;
			this.ctPic = ctPic;
			this.description = ctPic.nvPicPr.cNvPr.descr;
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0002AA9D File Offset: 0x00028C9D
		public void SetPictureReference(PackageRelationship rel)
		{
			this.ctPic.blipFill.blip.embed = rel.Id;
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0002AABA File Offset: 0x00028CBA
		public CT_Picture GetCTPicture()
		{
			return this.ctPic;
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0002AAC4 File Offset: 0x00028CC4
		public XWPFPictureData GetPictureData()
		{
			CT_BlipFillProperties blipFill = this.ctPic.blipFill;
			if (blipFill == null || !blipFill.IsSetBlip())
			{
				return null;
			}
			string embed = blipFill.blip.embed;
			POIXMLDocumentPart part = this.run.Parent.Part;
			if (part != null)
			{
				POIXMLDocumentPart relationById = part.GetRelationById(embed);
				if (relationById is XWPFPictureData)
				{
					return (XWPFPictureData)relationById;
				}
			}
			return null;
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0002AB22 File Offset: 0x00028D22
		public string GetDescription()
		{
			return this.description;
		}

		// Token: 0x040003B0 RID: 944
		private CT_Picture ctPic;

		// Token: 0x040003B1 RID: 945
		private string description;

		// Token: 0x040003B2 RID: 946
		private XWPFRun run;
	}
}
