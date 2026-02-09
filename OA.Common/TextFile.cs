using System;
using System.IO;
using System.Text;

namespace OA.Common
{
	// Token: 0x02000032 RID: 50
	public class TextFile
	{
		// Token: 0x06000175 RID: 373 RVA: 0x00009E0C File Offset: 0x0000800C
		public static void WriteFile(string str, string FileName)
		{
			StreamWriter streamWriter;
			if (File.Exists(FileName))
			{
				streamWriter = File.CreateText(FileName);
			}
			else
			{
				streamWriter = File.CreateText(FileName);
			}
			streamWriter.WriteLine(str);
			streamWriter.Close();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00009E40 File Offset: 0x00008040
		public static void WriteToFile(string message, string filePath)
		{
			try
			{
				FileStream stream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8);
				streamWriter.Write(message);
				streamWriter.Flush();
				streamWriter.Close();
			}
			catch
			{
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00009E8C File Offset: 0x0000808C
		public static string ReadToString(string filePath)
		{
			FileStream fileStream = new FileStream(filePath, FileMode.OpenOrCreate);
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
			Encoding encoding = Encoding.GetEncoding("utf-8");
			string @string = encoding.GetString(array);
			fileStream.Close();
			return @string.Trim();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00009EDC File Offset: 0x000080DC
		public static void WriteToFile1(string message, string filePath)
		{
			try
			{
				FileStream fileStream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.Write(message);
				streamWriter.Flush();
				streamWriter.Close();
				fileStream.Close();
			}
			catch
			{
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00009F28 File Offset: 0x00008128
		public static string ReadToStringUTF8(string filePath)
		{
			string text = "";
			if (File.Exists(filePath))
			{
				StreamReader streamReader = new StreamReader(filePath, Encoding.GetEncoding("utf-8"));
				while (streamReader.Peek() > -1)
				{
					text += streamReader.ReadToEnd();
				}
				streamReader.Close();
			}
			return text;
		}
	}
}
