using System;
using System.IO;
using NPOI.OpenXml4Net.OPC;
using NPOI.Util;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000CC RID: 204
	public class XWPFPictureData : POIXMLDocumentPart
	{
		// Token: 0x06000AF1 RID: 2801 RVA: 0x0002AB2C File Offset: 0x00028D2C
		static XWPFPictureData()
		{
			XWPFPictureData.RELATIONS[2] = XWPFRelation.IMAGE_EMF;
			XWPFPictureData.RELATIONS[3] = XWPFRelation.IMAGE_WMF;
			XWPFPictureData.RELATIONS[4] = XWPFRelation.IMAGE_PICT;
			XWPFPictureData.RELATIONS[5] = XWPFRelation.IMAGE_JPEG;
			XWPFPictureData.RELATIONS[6] = XWPFRelation.IMAGE_PNG;
			XWPFPictureData.RELATIONS[7] = XWPFRelation.IMAGE_DIB;
			XWPFPictureData.RELATIONS[8] = XWPFRelation.IMAGE_GIF;
			XWPFPictureData.RELATIONS[9] = XWPFRelation.IMAGE_TIFF;
			XWPFPictureData.RELATIONS[10] = XWPFRelation.IMAGE_EPS;
			XWPFPictureData.RELATIONS[11] = XWPFRelation.IMAGE_BMP;
			XWPFPictureData.RELATIONS[12] = XWPFRelation.IMAGE_WPG;
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0002ABCD File Offset: 0x00028DCD
		protected XWPFPictureData()
		{
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0002ABE1 File Offset: 0x00028DE1
		public XWPFPictureData(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0002ABF7 File Offset: 0x00028DF7
		internal override void OnDocumentRead()
		{
			base.OnDocumentRead();
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x0002AC00 File Offset: 0x00028E00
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

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x0002AC3C File Offset: 0x00028E3C
		public string FileName
		{
			get
			{
				string name = base.GetPackagePart().PartName.Name;
				if (name == null)
				{
					return null;
				}
				return name.Substring(name.LastIndexOf('/') + 1);
			}
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0002AC6F File Offset: 0x00028E6F
		public string SuggestFileExtension()
		{
			return base.GetPackagePart().PartName.Extension;
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0002AC84 File Offset: 0x00028E84
		public int GetPictureType()
		{
			string contentType = base.GetPackagePart().ContentType;
			for (int i = 0; i < XWPFPictureData.RELATIONS.Length; i++)
			{
				if (XWPFPictureData.RELATIONS[i] != null && XWPFPictureData.RELATIONS[i].ContentType.Equals(contentType))
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x0002ACD0 File Offset: 0x00028ED0
		public long Checksum
		{
			get
			{
				if (this.checksum == null)
				{
					Stream stream = null;
					byte[] array;
					try
					{
						stream = base.GetPackagePart().GetInputStream();
						array = IOUtils.ToByteArray(stream);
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
						catch (IOException ex2)
						{
							throw new POIXMLException(ex2);
						}
					}
					this.checksum = new long?(IOUtils.CalculateChecksum(array));
				}
				return this.checksum.Value;
			}
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0002AD64 File Offset: 0x00028F64
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			if (obj == null)
			{
				return false;
			}
			if (!(obj is XWPFPictureData))
			{
				return false;
			}
			XWPFPictureData xwpfpictureData = (XWPFPictureData)obj;
			PackagePart packagePart = xwpfpictureData.GetPackagePart();
			PackagePart packagePart2 = base.GetPackagePart();
			if ((packagePart != null && packagePart2 == null) || (packagePart == null && packagePart2 != null))
			{
				return false;
			}
			if (packagePart2 != null)
			{
				OPCPackage package = packagePart.Package;
				OPCPackage package2 = packagePart2.Package;
				if ((package != null && package2 == null) || (package == null && package2 != null))
				{
					return false;
				}
				if (package2 != null && !package2.Equals(package))
				{
					return false;
				}
			}
			long obj2 = xwpfpictureData.Checksum;
			return this.Checksum.Equals(obj2) && Arrays.Equals(this.Data, xwpfpictureData.Data);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0002AE0C File Offset: 0x0002900C
		public override int GetHashCode()
		{
			return this.Checksum.GetHashCode();
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0002AE27 File Offset: 0x00029027
		protected internal override void PrepareForCommit()
		{
		}

		// Token: 0x040003B3 RID: 947
		internal static POIXMLRelation[] RELATIONS = new POIXMLRelation[13];

		// Token: 0x040003B4 RID: 948
		private long? checksum = null;
	}
}
