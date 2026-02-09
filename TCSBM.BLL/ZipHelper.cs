using System;
using System.IO;
using ICSharpCode.SharpZipLib.Checksums;
using ICSharpCode.SharpZipLib.Zip;

namespace TCSBM.BLL
{
	// Token: 0x02000008 RID: 8
	public class ZipHelper
	{
		// Token: 0x06000052 RID: 82 RVA: 0x0000706C File Offset: 0x0000526C
		public static void CreateZip(string sourceFilePath, string destinationZipFilePath)
		{
			if (sourceFilePath[sourceFilePath.Length - 1] != Path.DirectorySeparatorChar)
			{
				sourceFilePath += Path.DirectorySeparatorChar;
			}
			ZipOutputStream zipOutputStream = new ZipOutputStream(File.Create(destinationZipFilePath));
			zipOutputStream.SetLevel(6);
			ZipHelper.CreateZipFiles(sourceFilePath, zipOutputStream);
			zipOutputStream.Finish();
			zipOutputStream.Close();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000070D0 File Offset: 0x000052D0
		private static void CreateZipFiles(string sourceFilePath, ZipOutputStream zipStream)
		{
			Crc32 crc = new Crc32();
			string[] fileSystemEntries = Directory.GetFileSystemEntries(sourceFilePath);
			foreach (string text in fileSystemEntries)
			{
				if (Directory.Exists(text))
				{
					ZipHelper.CreateZipFiles(text, zipStream);
				}
				else
				{
					FileStream fileStream = File.OpenRead(text);
					byte[] array2 = new byte[fileStream.Length];
					fileStream.Read(array2, 0, array2.Length);
					string name = text.Substring(sourceFilePath.LastIndexOf("\\") + 1);
					ZipEntry zipEntry = new ZipEntry(name);
					zipEntry.DateTime = DateTime.Now;
					zipEntry.Size = fileStream.Length;
					fileStream.Close();
					crc.Reset();
					crc.Update(array2);
					zipEntry.Crc = crc.Value;
					zipStream.PutNextEntry(zipEntry);
					zipStream.Write(array2, 0, array2.Length);
				}
			}
		}
	}
}
