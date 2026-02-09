using System;
using System.IO;
using ICSharpCode.SharpZipLib.Checksums;
using ICSharpCode.SharpZipLib.Zip;

namespace XSBD.BLL
{
	// Token: 0x0200000A RID: 10
	public class ZipHelper
	{
		// Token: 0x06000070 RID: 112 RVA: 0x000098AC File Offset: 0x00007AAC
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

		// Token: 0x06000071 RID: 113 RVA: 0x00009910 File Offset: 0x00007B10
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
