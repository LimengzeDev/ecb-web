using System;
using System.Collections;
using System.IO;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x02000581 RID: 1409
	public class HexRead
	{
		// Token: 0x06002FC0 RID: 12224 RVA: 0x0009B934 File Offset: 0x00099B34
		public static byte[] ReadData(string filename)
		{
			FileStream fileStream = new FileStream(filename, FileMode.Open, FileAccess.Read);
			byte[] result;
			try
			{
				result = HexRead.ReadData(fileStream, -1);
			}
			finally
			{
				fileStream.Close();
			}
			return result;
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x0009B96C File Offset: 0x00099B6C
		public static byte[] ReadData(Stream stream, string section)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = false;
				for (int num = stream.ReadByte(); num != -1; num = stream.ReadByte())
				{
					int num2 = num;
					if (num2 != 10 && num2 != 13)
					{
						switch (num2)
						{
						case 91:
							flag = true;
							goto IL_75;
						case 93:
							flag = false;
							if (stringBuilder.ToString().Equals(section))
							{
								return HexRead.ReadData(stream, 91);
							}
							stringBuilder = new StringBuilder();
							goto IL_75;
						}
						if (flag)
						{
							stringBuilder.Append((char)num);
						}
					}
					else
					{
						flag = false;
						stringBuilder = new StringBuilder();
					}
					IL_75:;
				}
			}
			finally
			{
				stream.Close();
			}
			throw new IOException("Section '" + section + "' not found");
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x0009BA2C File Offset: 0x00099C2C
		public static byte[] ReadData(string filename, string section)
		{
			byte[] result;
			using (FileStream fileStream = new FileStream(filename, FileMode.Open, FileAccess.Read))
			{
				result = HexRead.ReadData(fileStream, section);
			}
			return result;
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x0009BA68 File Offset: 0x00099C68
		public static byte[] ReadData(Stream stream, int eofChar)
		{
			int num = 0;
			byte b = 0;
			ArrayList arrayList = new ArrayList();
			bool flag = false;
			while (!flag)
			{
				int num2 = stream.ReadByte();
				char c = 'a';
				if (num2 == eofChar)
				{
					break;
				}
				int num3 = num2;
				if (num3 <= 35)
				{
					if (num3 != -1)
					{
						if (num3 == 35)
						{
							HexRead.ReadToEOL(stream);
						}
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					switch (num3)
					{
					case 48:
					case 49:
					case 50:
					case 51:
					case 52:
					case 53:
					case 54:
					case 55:
					case 56:
					case 57:
						b = (byte)(b << 4);
						b += (byte)(num2 - 48);
						num++;
						if (num == 2)
						{
							arrayList.Add(b);
							num = 0;
							b = 0;
						}
						break;
					case 58:
					case 59:
					case 60:
					case 61:
					case 62:
					case 63:
					case 64:
						break;
					case 65:
					case 66:
					case 67:
					case 68:
					case 69:
					case 70:
						c = 'A';
						b = (byte)(b << 4);
						b += (byte)(num2 + 10 - (int)c);
						num++;
						if (num == 2)
						{
							arrayList.Add(b);
							num = 0;
							b = 0;
						}
						break;
					default:
						switch (num3)
						{
						case 97:
						case 98:
						case 99:
						case 100:
						case 101:
						case 102:
							b = (byte)(b << 4);
							b += (byte)(num2 + 10 - (int)c);
							num++;
							if (num == 2)
							{
								arrayList.Add(b);
								num = 0;
								b = 0;
							}
							break;
						}
						break;
					}
				}
			}
			return (byte[])arrayList.ToArray(typeof(byte));
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x0009BBFC File Offset: 0x00099DFC
		public static byte[] ReadFromString(string data)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(data)))
			{
				result = HexRead.ReadData(memoryStream, -1);
			}
			return result;
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x0009BC40 File Offset: 0x00099E40
		private static void ReadToEOL(Stream stream)
		{
			int num = stream.ReadByte();
			while (num != -1 && num != 10 && num != 13)
			{
				num = stream.ReadByte();
			}
		}
	}
}
