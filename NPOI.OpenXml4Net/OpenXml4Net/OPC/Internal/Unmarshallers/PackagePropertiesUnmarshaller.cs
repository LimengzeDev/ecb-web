using System;
using System.Collections;
using System.IO;
using System.Xml;
using ICSharpCode.SharpZipLib.Zip;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.Util;

namespace NPOI.OpenXml4Net.OPC.Internal.Unmarshallers
{
	// Token: 0x02000019 RID: 25
	public class PackagePropertiesUnmarshaller : PartUnmarshaller
	{
		// Token: 0x060000EC RID: 236 RVA: 0x000047A4 File Offset: 0x000029A4
		public PackagePart Unmarshall(UnmarshallContext context, Stream in1)
		{
			PackagePropertiesPart packagePropertiesPart = new PackagePropertiesPart(context.Package, context.PartName);
			if (in1 == null)
			{
				if (context.ZipEntry != null)
				{
					in1 = ((ZipPackage)context.Package).ZipArchive.GetInputStream(context.ZipEntry);
				}
				else
				{
					if (context.Package == null)
					{
						throw new IOException("Error while trying to get the part input stream.");
					}
					ZipEntry corePropertiesZipEntry;
					try
					{
						corePropertiesZipEntry = ZipHelper.GetCorePropertiesZipEntry((ZipPackage)context.Package);
					}
					catch (OpenXml4NetException)
					{
						throw new IOException("Error while trying to get the part input stream.");
					}
					in1 = ((ZipPackage)context.Package).ZipArchive.GetInputStream(corePropertiesZipEntry);
				}
			}
			XmlDocument xmlDocument = null;
			try
			{
				xmlDocument = DocumentHelper.LoadDocument(in1);
				this.nsmgr = new XmlNamespaceManager(xmlDocument.NameTable);
				this.nsmgr.AddNamespace("cp", PackagePropertiesUnmarshaller.namespaceCP);
				this.nsmgr.AddNamespace("dc", PackagePropertiesUnmarshaller.namespaceDC);
				this.nsmgr.AddNamespace("dcterms", PackagePropertiesUnmarshaller.namespaceDcTerms);
				this.nsmgr.AddNamespace("xsi", PackagePropertiesUnmarshaller.namespaceXSI);
				this.nsmgr.AddNamespace("cml", "http://schemas.openxmlformats.org/markup-compatibility/2006");
				this.nsmgr.AddNamespace("dcmitype", "http://purl.org/dc/dcmitype/");
				this.CheckElementForOPCCompliance(xmlDocument.DocumentElement);
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message, ex);
			}
			if (xmlDocument != null && xmlDocument.DocumentElement != null)
			{
				packagePropertiesPart.SetCategoryProperty(this.LoadCategory(xmlDocument));
				packagePropertiesPart.SetContentStatusProperty(this.LoadContentStatus(xmlDocument));
				packagePropertiesPart.SetContentTypeProperty(this.LoadContentType(xmlDocument));
				packagePropertiesPart.SetCreatedProperty(this.LoadCreated(xmlDocument));
				packagePropertiesPart.SetCreatorProperty(this.LoadCreator(xmlDocument));
				packagePropertiesPart.SetDescriptionProperty(this.LoadDescription(xmlDocument));
				packagePropertiesPart.SetIdentifierProperty(this.LoadIdentifier(xmlDocument));
				packagePropertiesPart.SetKeywordsProperty(this.LoadKeywords(xmlDocument));
				packagePropertiesPart.SetLanguageProperty(this.LoadLanguage(xmlDocument));
				packagePropertiesPart.SetLastModifiedByProperty(this.LoadLastModifiedBy(xmlDocument));
				packagePropertiesPart.SetLastPrintedProperty(this.LoadLastPrinted(xmlDocument));
				packagePropertiesPart.SetModifiedProperty(this.LoadModified(xmlDocument));
				packagePropertiesPart.SetRevisionProperty(this.LoadRevision(xmlDocument));
				packagePropertiesPart.SetSubjectProperty(this.LoadSubject(xmlDocument));
				packagePropertiesPart.SetTitleProperty(this.LoadTitle(xmlDocument));
				packagePropertiesPart.SetVersionProperty(this.LoadVersion(xmlDocument));
			}
			return packagePropertiesPart;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000049EC File Offset: 0x00002BEC
		private string LoadCategory(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("cp:" + PackagePropertiesUnmarshaller.KEYWORD_CATEGORY, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00004A2C File Offset: 0x00002C2C
		private string LoadContentStatus(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("cp:" + PackagePropertiesUnmarshaller.KEYWORD_CONTENT_STATUS, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00004A6C File Offset: 0x00002C6C
		private string LoadContentType(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("cp:" + PackagePropertiesUnmarshaller.KEYWORD_CONTENT_TYPE, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00004AAC File Offset: 0x00002CAC
		private string LoadCreated(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("dcterms:" + PackagePropertiesUnmarshaller.KEYWORD_CREATED, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00004AEC File Offset: 0x00002CEC
		private string LoadCreator(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("dc:" + PackagePropertiesUnmarshaller.KEYWORD_CREATOR, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00004B2C File Offset: 0x00002D2C
		private string LoadDescription(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("dc:" + PackagePropertiesUnmarshaller.KEYWORD_DESCRIPTION, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00004B6C File Offset: 0x00002D6C
		private string LoadIdentifier(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("dc:" + PackagePropertiesUnmarshaller.KEYWORD_IDENTIFIER, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00004BAC File Offset: 0x00002DAC
		private string LoadKeywords(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("cp:" + PackagePropertiesUnmarshaller.KEYWORD_KEYWORDS, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00004BEC File Offset: 0x00002DEC
		private string LoadLanguage(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("dc:" + PackagePropertiesUnmarshaller.KEYWORD_LANGUAGE, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00004C2C File Offset: 0x00002E2C
		private string LoadLastModifiedBy(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("cp:" + PackagePropertiesUnmarshaller.KEYWORD_LAST_MODIFIED_BY, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00004C6C File Offset: 0x00002E6C
		private string LoadLastPrinted(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("cp:" + PackagePropertiesUnmarshaller.KEYWORD_LAST_PRINTED, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00004CAC File Offset: 0x00002EAC
		private string LoadModified(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("dcterms:" + PackagePropertiesUnmarshaller.KEYWORD_MODIFIED, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004CEC File Offset: 0x00002EEC
		private string LoadRevision(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("cp:" + PackagePropertiesUnmarshaller.KEYWORD_REVISION, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004D2C File Offset: 0x00002F2C
		private string LoadSubject(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("dc:" + PackagePropertiesUnmarshaller.KEYWORD_SUBJECT, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00004D6C File Offset: 0x00002F6C
		private string LoadTitle(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("dc:" + PackagePropertiesUnmarshaller.KEYWORD_TITLE, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00004DAC File Offset: 0x00002FAC
		private string LoadVersion(XmlDocument xmlDoc)
		{
			XmlNode xmlNode = xmlDoc.DocumentElement.SelectNodes("cp:" + PackagePropertiesUnmarshaller.KEYWORD_VERSION, this.nsmgr)[0];
			if (xmlNode == null)
			{
				return null;
			}
			return xmlNode.InnerText;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004DEC File Offset: 0x00002FEC
		public void CheckElementForOPCCompliance(XmlElement el)
		{
			foreach (object obj in el.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				if (xmlAttribute.Name.StartsWith("xmlns:"))
				{
					string prefix = xmlAttribute.Name.Substring(6);
					if (this.nsmgr.LookupNamespace(prefix).Equals("http://schemas.openxmlformats.org/markup-compatibility/2006"))
					{
						throw new InvalidFormatException("OPC Compliance error [M4.2]: A format consumer shall consider the use of the Markup Compatibility namespace to be an error.");
					}
				}
			}
			if (el.NamespaceURI.Equals(PackagePropertiesUnmarshaller.namespaceDcTerms) && !el.LocalName.Equals(PackagePropertiesUnmarshaller.KEYWORD_CREATED) && !el.LocalName.Equals(PackagePropertiesUnmarshaller.KEYWORD_MODIFIED))
			{
				throw new InvalidFormatException("OPC Compliance error [M4.3]: Producers shall not create a document element that contains refinements to the Dublin Core elements, except for the two specified in the schema: <dcterms:created> and <dcterms:modified> Consumers shall consider a document element that violates this constraint to be an error.");
			}
			if (el.Attributes["lang", PackagePropertiesUnmarshaller.namespaceXML] != null)
			{
				throw new InvalidFormatException("OPC Compliance error [M4.4]: Producers shall not create a document element that contains the xml:lang attribute. Consumers shall consider a document element that violates this constraint to be an error.");
			}
			if (el.NamespaceURI.Equals(PackagePropertiesUnmarshaller.namespaceDcTerms))
			{
				string localName = el.LocalName;
				if (!localName.Equals(PackagePropertiesUnmarshaller.KEYWORD_CREATED) && !localName.Equals(PackagePropertiesUnmarshaller.KEYWORD_MODIFIED))
				{
					throw new InvalidFormatException("Namespace error : " + localName + " shouldn't have the following naemspace -> " + PackagePropertiesUnmarshaller.namespaceDcTerms);
				}
				XmlAttribute xmlAttribute2 = el.Attributes["xsi:type"];
				if (xmlAttribute2 == null)
				{
					throw new InvalidFormatException(string.Concat(new string[]
					{
						"The element '",
						localName,
						"' must have the '",
						this.nsmgr.LookupPrefix(PackagePropertiesUnmarshaller.namespaceXSI),
						":type' attribute present !"
					}));
				}
				if (!xmlAttribute2.Value.Equals("dcterms:W3CDTF"))
				{
					throw new InvalidFormatException(string.Concat(new string[]
					{
						"The element '",
						localName,
						"' must have the '",
						this.nsmgr.LookupPrefix(PackagePropertiesUnmarshaller.namespaceXSI),
						":type' attribute with the value 'dcterms:W3CDTF' !"
					}));
				}
			}
			IEnumerator enumerator2 = el.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				if (enumerator2.Current is XmlElement)
				{
					this.CheckElementForOPCCompliance((XmlElement)enumerator2.Current);
				}
			}
		}

		// Token: 0x0400006C RID: 108
		private static string namespaceDC = "http://purl.org/dc/elements/1.1/";

		// Token: 0x0400006D RID: 109
		private static string namespaceCP = "http://schemas.openxmlformats.org/package/2006/metadata/core-properties";

		// Token: 0x0400006E RID: 110
		private static string namespaceDcTerms = "http://purl.org/dc/terms/";

		// Token: 0x0400006F RID: 111
		private static string namespaceXML = "http://www.w3.org/XML/1998/namespace";

		// Token: 0x04000070 RID: 112
		private static string namespaceXSI = "http://www.w3.org/2001/XMLSchema-instance";

		// Token: 0x04000071 RID: 113
		protected static string KEYWORD_CATEGORY = "category";

		// Token: 0x04000072 RID: 114
		protected static string KEYWORD_CONTENT_STATUS = "contentStatus";

		// Token: 0x04000073 RID: 115
		protected static string KEYWORD_CONTENT_TYPE = "contentType";

		// Token: 0x04000074 RID: 116
		protected static string KEYWORD_CREATED = "created";

		// Token: 0x04000075 RID: 117
		protected static string KEYWORD_CREATOR = "creator";

		// Token: 0x04000076 RID: 118
		protected static string KEYWORD_DESCRIPTION = "description";

		// Token: 0x04000077 RID: 119
		protected static string KEYWORD_IDENTIFIER = "identifier";

		// Token: 0x04000078 RID: 120
		protected static string KEYWORD_KEYWORDS = "keywords";

		// Token: 0x04000079 RID: 121
		protected static string KEYWORD_LANGUAGE = "language";

		// Token: 0x0400007A RID: 122
		protected static string KEYWORD_LAST_MODIFIED_BY = "lastModifiedBy";

		// Token: 0x0400007B RID: 123
		protected static string KEYWORD_LAST_PRINTED = "lastPrinted";

		// Token: 0x0400007C RID: 124
		protected static string KEYWORD_MODIFIED = "modified";

		// Token: 0x0400007D RID: 125
		protected static string KEYWORD_REVISION = "revision";

		// Token: 0x0400007E RID: 126
		protected static string KEYWORD_SUBJECT = "subject";

		// Token: 0x0400007F RID: 127
		protected static string KEYWORD_TITLE = "title";

		// Token: 0x04000080 RID: 128
		protected static string KEYWORD_VERSION = "version";

		// Token: 0x04000081 RID: 129
		protected XmlNamespaceManager nsmgr;
	}
}
