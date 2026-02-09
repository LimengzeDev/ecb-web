using System;
using System.IO;
using System.Text;

namespace YunEdu.Common
{
	// Token: 0x02000036 RID: 54
	public class TextFile
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x000118A8 File Offset: 0x000108A8
		public static void WriteFile(string str, string FileName)
		{
			bool flag = File.Exists(FileName);
			StreamWriter streamWriter;
			if (flag)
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

		// Token: 0x060001C4 RID: 452 RVA: 0x000118E4 File Offset: 0x000108E4
		public static void WriteToFile(string message, string filePath)
		{
			try
			{
				FileStream fileStream = new FileStream(filePath, FileMode.OpenOrCreate);
				Encoding encoding = Encoding.GetEncoding("GB18030");
				byte[] bytes = encoding.GetBytes(message);
				fileStream.Write(bytes, 0, bytes.Length);
				fileStream.Close();
			}
			catch
			{
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0001193C File Offset: 0x0001093C
		public static string ReadToString(string filePath)
		{
			FileStream fileStream = new FileStream(filePath, FileMode.OpenOrCreate);
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
			Encoding encoding = Encoding.GetEncoding("GB18030");
			string @string = encoding.GetString(array);
			fileStream.Close();
			return @string;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0001198C File Offset: 0x0001098C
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

		// Token: 0x060001C7 RID: 455 RVA: 0x000119E0 File Offset: 0x000109E0
		public static string ReadToString1(string filePath)
		{
			StreamReader streamReader = new StreamReader(filePath, Encoding.GetEncoding("utf-8"));
			string text = "";
			while (streamReader.Peek() > -1)
			{
				text += streamReader.ReadToEnd();
			}
			streamReader.Close();
			return text;
		}
	}
}
