using System;
using System.IO;
using System.Xml;
using ICSharpCode.SharpZipLib.Zip;
using NPOI.Util;

namespace NPOI.OpenXml4Net.OPC.Internal.Marshallers
{
	// Token: 0x02000011 RID: 17
	public class ZipPartMarshaller : PartMarshaller
	{
		// Token: 0x06000045 RID: 69 RVA: 0x000039C0 File Offset: 0x00001BC0
		public bool Marshall(PackagePart part, Stream os)
		{
			if (!(os is ZipOutputStream))
			{
				ZipPartMarshaller.logger.Log(7, "Unexpected class " + os.GetType().Name);
				throw new OpenXml4NetException("ZipOutputStream expected !");
			}
			ZipOutputStream zipOutputStream = (ZipOutputStream)os;
			string zipItemNameFromOPCName = ZipHelper.GetZipItemNameFromOPCName(part.PartName.URI.OriginalString);
			ZipEntry entry = new ZipEntry(zipItemNameFromOPCName);
			try
			{
				zipOutputStream.PutNextEntry(entry);
				Stream inputStream = part.GetInputStream();
				byte[] array = new byte[ZipHelper.READ_WRITE_FILE_BUFFER_SIZE];
				int num = 0;
				for (;;)
				{
					int num2 = inputStream.Read(array, 0, array.Length);
					if (num2 == 0)
					{
						break;
					}
					zipOutputStream.Write(array, 0, num2);
					num += num2;
				}
				zipOutputStream.CloseEntry();
			}
			catch (IOException exception)
			{
				ZipPartMarshaller.logger.Log(7, "Cannot write: " + part.PartName + ": in ZIP", exception);
				return false;
			}
			if (part.HasRelationships)
			{
				PackagePartName relationshipPartName = PackagingUriHelper.GetRelationshipPartName(part.PartName);
				ZipPartMarshaller.MarshallRelationshipPart(part.Relationships, relationshipPartName, zipOutputStream);
			}
			return true;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003AD4 File Offset: 0x00001CD4
		public static bool MarshallRelationshipPart(PackageRelationshipCollection rels, PackagePartName relPartName, ZipOutputStream zos)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("x", "http://schemas.openxmlformats.org/package/2006/relationships");
			xmlDocument.AppendChild(xmlDocument.CreateElement(PackageRelationship.RELATIONSHIPS_TAG_NAME, "http://schemas.openxmlformats.org/package/2006/relationships"));
			Uri sourcePartUriFromRelationshipPartUri = PackagingUriHelper.GetSourcePartUriFromRelationshipPartUri(relPartName.URI);
			foreach (PackageRelationship packageRelationship in rels)
			{
				XmlElement xmlElement = xmlDocument.CreateElement(PackageRelationship.RELATIONSHIP_TAG_NAME, "http://schemas.openxmlformats.org/package/2006/relationships");
				xmlElement.SetAttribute(PackageRelationship.ID_ATTRIBUTE_NAME, packageRelationship.Id);
				xmlElement.SetAttribute(PackageRelationship.TYPE_ATTRIBUTE_NAME, packageRelationship.RelationshipType);
				Uri targetUri = packageRelationship.TargetUri;
				string value;
				if (packageRelationship.TargetMode == TargetMode.External)
				{
					value = targetUri.OriginalString;
					xmlElement.SetAttribute(PackageRelationship.TARGET_MODE_ATTRIBUTE_NAME, "External");
				}
				else
				{
					value = PackagingUriHelper.RelativizeUri(sourcePartUriFromRelationshipPartUri, packageRelationship.TargetUri, true).ToString();
				}
				xmlElement.SetAttribute(PackageRelationship.TARGET_ATTRIBUTE_NAME, value);
				xmlDocument.DocumentElement.AppendChild(xmlElement);
			}
			xmlDocument.Normalize();
			ZipEntry entry = new ZipEntry(ZipHelper.GetZipURIFromOPCName(relPartName.URI.ToString()).OriginalString);
			try
			{
				zos.PutNextEntry(entry);
				StreamHelper.SaveXmlInStream(xmlDocument, zos);
				zos.CloseEntry();
			}
			catch (IOException exception)
			{
				ZipPartMarshaller.logger.Log(7, "Cannot create zip entry " + relPartName, exception);
				return false;
			}
			return true;
		}

		// Token: 0x0400004D RID: 77
		private static POILogger logger = POILogFactory.GetLogger(typeof(ZipPartMarshaller));
	}
}
