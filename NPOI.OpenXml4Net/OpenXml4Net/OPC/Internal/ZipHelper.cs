using System;
using System.Collections;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace NPOI.OpenXml4Net.OPC.Internal
{
	// Token: 0x0200001C RID: 28
	public class ZipHelper
	{
		// Token: 0x0600010A RID: 266 RVA: 0x00005222 File Offset: 0x00003422
		private ZipHelper()
		{
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000522C File Offset: 0x0000342C
		public static ZipEntry GetCorePropertiesZipEntry(ZipPackage pkg)
		{
			PackageRelationship relationship = pkg.GetRelationshipsByType("http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties").GetRelationship(0);
			if (relationship == null)
			{
				return null;
			}
			return new ZipEntry(relationship.TargetUri.OriginalString);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005264 File Offset: 0x00003464
		public static ZipEntry GetContentTypeZipEntry(ZipPackage pkg)
		{
			IEnumerator entries = pkg.ZipArchive.Entries;
			while (entries.MoveNext())
			{
				object obj = entries.Current;
				ZipEntry zipEntry = (ZipEntry)obj;
				if (zipEntry.Name.Equals("[Content_Types].xml"))
				{
					return zipEntry;
				}
			}
			return null;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000052A8 File Offset: 0x000034A8
		public static string GetOPCNameFromZipItemName(string zipItemName)
		{
			if (zipItemName == null)
			{
				throw new ArgumentException("zipItemName");
			}
			if (zipItemName.StartsWith(ZipHelper.FORWARD_SLASH))
			{
				return zipItemName;
			}
			return ZipHelper.FORWARD_SLASH + zipItemName;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000052D4 File Offset: 0x000034D4
		public static string GetZipItemNameFromOPCName(string opcItemName)
		{
			if (opcItemName == null)
			{
				throw new ArgumentException("opcItemName");
			}
			string text = opcItemName;
			while (text.StartsWith(ZipHelper.FORWARD_SLASH))
			{
				text = text.Substring(1);
			}
			return text;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000530C File Offset: 0x0000350C
		public static Uri GetZipURIFromOPCName(string opcItemName)
		{
			if (opcItemName == null)
			{
				throw new ArgumentException("opcItemName");
			}
			string text = opcItemName;
			while (text.StartsWith(ZipHelper.FORWARD_SLASH))
			{
				text = text.Substring(1);
			}
			Uri result;
			try
			{
				result = PackagingUriHelper.ParseUri(text, UriKind.RelativeOrAbsolute);
			}
			catch (UriFormatException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00005360 File Offset: 0x00003560
		public static ZipFile OpenZipFile(FileInfo file)
		{
			if (!file.Exists)
			{
				return null;
			}
			return new ZipFile(File.OpenRead(file.FullName));
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000537C File Offset: 0x0000357C
		public static ZipFile OpenZipFile(string path)
		{
			if (!File.Exists(path))
			{
				return null;
			}
			return new ZipFile(File.OpenRead(path));
		}

		// Token: 0x04000086 RID: 134
		private static string FORWARD_SLASH = "/";

		// Token: 0x04000087 RID: 135
		public static int READ_WRITE_FILE_BUFFER_SIZE = 8192;
	}
}
