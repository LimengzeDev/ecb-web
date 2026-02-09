using System;
using System.IO;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.OpenXml4Net.OPC;

namespace NPOI.Util
{
	// Token: 0x02000014 RID: 20
	public class PackageHelper
	{
		// Token: 0x060000D6 RID: 214 RVA: 0x000065EC File Offset: 0x000047EC
		public static OPCPackage Open(Stream is1)
		{
			OPCPackage result;
			try
			{
				result = OPCPackage.Open(is1);
			}
			catch (InvalidFormatException ex)
			{
				throw new POIXMLException(ex);
			}
			return result;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000661C File Offset: 0x0000481C
		public static OPCPackage Clone(OPCPackage pkg, string path)
		{
			OPCPackage opcpackage = OPCPackage.Create(path);
			PackageRelationshipCollection relationships = pkg.Relationships;
			foreach (PackageRelationship packageRelationship in relationships)
			{
				PackagePart part = pkg.GetPart(packageRelationship);
				if (packageRelationship.RelationshipType.Equals("http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties"))
				{
					PackageHelper.CopyProperties(pkg.GetPackageProperties(), opcpackage.GetPackageProperties());
				}
				else
				{
					opcpackage.AddRelationship(part.PartName, packageRelationship.TargetMode.Value, packageRelationship.RelationshipType);
					PackagePart packagePart = opcpackage.CreatePart(part.PartName, part.ContentType);
					Stream outputStream = packagePart.GetOutputStream();
					IOUtils.Copy(part.GetInputStream(), outputStream);
					outputStream.Close();
					if (part.HasRelationships)
					{
						PackageHelper.Copy(pkg, part, opcpackage, packagePart);
					}
				}
			}
			opcpackage.Close();
			return OPCPackage.Open(path);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00006714 File Offset: 0x00004914
		public string CreateTempFile()
		{
			return TempFile.GetTempFilePath("poi-ooxml-", ".tmp");
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00006734 File Offset: 0x00004934
		private static void Copy(OPCPackage pkg, PackagePart part, OPCPackage tgt, PackagePart part_tgt)
		{
			PackageRelationshipCollection relationships = part.Relationships;
			if (relationships != null)
			{
				foreach (PackageRelationship packageRelationship in relationships)
				{
					if (packageRelationship.TargetMode == TargetMode.External)
					{
						part_tgt.AddExternalRelationship(packageRelationship.TargetUri.ToString(), packageRelationship.RelationshipType, packageRelationship.Id);
					}
					else
					{
						Uri targetUri = packageRelationship.TargetUri;
						if (targetUri.Fragment != null)
						{
							part_tgt.AddRelationship(targetUri, packageRelationship.TargetMode.Value, packageRelationship.RelationshipType, packageRelationship.Id);
						}
						else
						{
							PackagePartName partName = PackagingUriHelper.CreatePartName(packageRelationship.TargetUri);
							PackagePart part2 = pkg.GetPart(partName);
							part_tgt.AddRelationship(part2.PartName, packageRelationship.TargetMode.Value, packageRelationship.RelationshipType, packageRelationship.Id);
							if (!tgt.ContainPart(part2.PartName))
							{
								PackagePart packagePart = tgt.CreatePart(part2.PartName, part2.ContentType);
								Stream outputStream = packagePart.GetOutputStream();
								IOUtils.Copy(part2.GetInputStream(), outputStream);
								outputStream.Close();
								PackageHelper.Copy(pkg, part2, tgt, packagePart);
							}
						}
					}
				}
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00006898 File Offset: 0x00004A98
		private static void CopyProperties(PackageProperties src, PackageProperties tgt)
		{
			tgt.SetCategoryProperty(src.GetCategoryProperty());
			tgt.SetContentStatusProperty(src.GetContentStatusProperty());
			tgt.SetContentTypeProperty(src.GetContentTypeProperty());
			tgt.SetCreatorProperty(src.GetCreatorProperty());
			tgt.SetDescriptionProperty(src.GetDescriptionProperty());
			tgt.SetIdentifierProperty(src.GetIdentifierProperty());
			tgt.SetKeywordsProperty(src.GetKeywordsProperty());
			tgt.SetLanguageProperty(src.GetLanguageProperty());
			tgt.SetRevisionProperty(src.GetRevisionProperty());
			tgt.SetSubjectProperty(src.GetSubjectProperty());
			tgt.SetTitleProperty(src.GetTitleProperty());
			tgt.SetVersionProperty(src.GetVersionProperty());
		}
	}
}
