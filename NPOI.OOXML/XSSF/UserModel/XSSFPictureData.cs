using System;
using System.Collections.Generic;
using System.IO;
using NPOI.OpenXml4Net.OPC;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000071 RID: 113
	public class XSSFPictureData : POIXMLDocumentPart, IPictureData
	{
		// Token: 0x060006F2 RID: 1778 RVA: 0x0001A08C File Offset: 0x0001828C
		static XSSFPictureData()
		{
			XSSFPictureData.RELATIONS[2] = XSSFRelation.IMAGE_EMF;
			XSSFPictureData.RELATIONS[3] = XSSFRelation.IMAGE_WMF;
			XSSFPictureData.RELATIONS[4] = XSSFRelation.IMAGE_PICT;
			XSSFPictureData.RELATIONS[5] = XSSFRelation.IMAGE_JPEG;
			XSSFPictureData.RELATIONS[6] = XSSFRelation.IMAGE_PNG;
			XSSFPictureData.RELATIONS[7] = XSSFRelation.IMAGE_DIB;
			XSSFPictureData.RELATIONS[XSSFWorkbook.PICTURE_TYPE_GIF] = XSSFRelation.IMAGE_GIF;
			XSSFPictureData.RELATIONS[XSSFWorkbook.PICTURE_TYPE_TIFF] = XSSFRelation.IMAGE_TIFF;
			XSSFPictureData.RELATIONS[XSSFWorkbook.PICTURE_TYPE_EPS] = XSSFRelation.IMAGE_EPS;
			XSSFPictureData.RELATIONS[XSSFWorkbook.PICTURE_TYPE_BMP] = XSSFRelation.IMAGE_BMP;
			XSSFPictureData.RELATIONS[XSSFWorkbook.PICTURE_TYPE_WPG] = XSSFRelation.IMAGE_WPG;
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0001A168 File Offset: 0x00018368
		public XSSFPictureData()
		{
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0001A170 File Offset: 0x00018370
		internal XSSFPictureData(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0001A17A File Offset: 0x0001837A
		public string SuggestFileExtension()
		{
			return base.GetPackagePart().PartName.Extension;
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0001A18C File Offset: 0x0001838C
		public PictureType PictureType
		{
			get
			{
				string contentType = base.GetPackagePart().ContentType;
				using (Dictionary<int, POIXMLRelation>.KeyCollection.Enumerator enumerator = XSSFPictureData.RELATIONS.Keys.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						PictureType pictureType = (PictureType)enumerator.Current;
						if (XSSFPictureData.RELATIONS[(int)pictureType].ContentType.Equals(contentType))
						{
							return pictureType;
						}
					}
				}
				return (PictureType)0;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x0001A208 File Offset: 0x00018408
		public byte[] Data
		{
			get
			{
				byte[] result;
				try
				{
					result = IOUtils.ToByteArray(base.GetPackagePart().GetInputStream());
				}
				catch (IOException ex)
				{
					throw new POIXMLException(ex);
				}
				return result;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0001A244 File Offset: 0x00018444
		public string MimeType
		{
			get
			{
				return base.GetPackagePart().ContentType;
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001A251 File Offset: 0x00018451
		protected internal override void PrepareForCommit()
		{
		}

		// Token: 0x04000180 RID: 384
		internal static Dictionary<int, POIXMLRelation> RELATIONS = new Dictionary<int, POIXMLRelation>(8);
	}
}
