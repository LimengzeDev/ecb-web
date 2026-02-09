using System;
using System.IO;
using ICSharpCode.SharpZipLib.Checksums;
using ICSharpCode.SharpZipLib.Zip;

namespace YunEdu.Common
{
	// Token: 0x02000046 RID: 70
	public class ZipHelper
	{
		// Token: 0x06000282 RID: 642 RVA: 0x0001A298 File Offset: 0x00019298
		public static void CreateZip(string sourceFilePath, string destinationZipFilePath)
		{
			bool flag = sourceFilePath[sourceFilePath.Length - 1] != Path.DirectorySeparatorChar;
			if (flag)
			{
				sourceFilePath += Path.DirectorySeparatorChar.ToString();
			}
			ZipOutputStream zipOutputStream = new ZipOutputStream(File.Create(destinationZipFilePath));
			zipOutputStream.SetLevel(6);
			ZipHelper.CreateZipFiles(sourceFilePath, zipOutputStream);
			zipOutputStream.Finish();
			zipOutputStream.Close();
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0001A304 File Offset: 0x00019304
		public static void PackFiles(string filename, string directory)
		{
			try
			{
				new FastZip
				{
					CreateEmptyDirectories = true
				}.CreateZip(filename, directory, true, "");
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0001A34C File Offset: 0x0001934C
		private static void CreateZipFiles(string sourceFilePath, ZipOutputStream zipStream)
		{
			Crc32 crc = new Crc32();
			string[] fileSystemEntries = Directory.GetFileSystemEntries(sourceFilePath);
			foreach (string text in fileSystemEntries)
			{
				bool flag = Directory.Exists(text);
				if (flag)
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
