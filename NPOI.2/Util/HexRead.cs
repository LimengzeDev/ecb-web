using System;
using System.Collections;
using System.IO;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x02000375 RID: 885
	public class HexRead
	{
		// Token: 0x060020B7 RID: 8375 RVA: 0x0005EF00 File Offset: 0x0005D100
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

		// Token: 0x060020B8 RID: 8376 RVA: 0x0005EF38 File Offset: 0x0005D138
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

		// Token: 0x060020B9 RID: 8377 RVA: 0x0005EFF8 File Offset: 0x0005D1F8
		public static byte[] ReadData(string filename, string section)
		{
			FileStream stream = new FileStream(filename, FileMode.Open, FileAccess.Read);
			return HexRead.ReadData(stream, section);
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x0005F018 File Offset: 0x0005D218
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

		// Token: 0x060020BB RID: 8379 RVA: 0x0005F1AB File Offset: 0x0005D3AB
		public static byte[] ReadFromString(string data)
		{
			return HexRead.ReadData(new MemoryStream(Encoding.UTF8.GetBytes(data)), -1);
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x0005F1C4 File Offset: 0x0005D3C4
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
