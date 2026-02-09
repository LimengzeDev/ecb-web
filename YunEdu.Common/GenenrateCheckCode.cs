using System;
using System.Security.Cryptography;

namespace YunEdu.Common
{
	// Token: 0x02000010 RID: 16
	public class GenenrateCheckCode
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00006D80 File Offset: 0x00005D80
		public string GenerateCheckCodeNum(int codeCount)
		{
			string text = string.Empty;
			long num = DateTime.Now.Ticks + (long)this.rep;
			this.rep++;
			Random random = new Random((int)(num & (long)((ulong)-1)) | (int)(num >> this.rep));
			for (int i = 0; i < codeCount; i++)
			{
				int num2 = random.Next();
				text += ((char)(48 + (ushort)(num2 % 10))).ToString();
			}
			return text;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00006E14 File Offset: 0x00005E14
		public string GenerateCheckCode(int codeCount)
		{
			string text = string.Empty;
			long num = DateTime.Now.Ticks + (long)this.rep;
			this.rep++;
			Random random = new Random((int)(num & (long)((ulong)-1)) | (int)(num >> this.rep));
			for (int i = 0; i < codeCount; i++)
			{
				int num2 = random.Next();
				bool flag = num2 % 2 == 0;
				char c;
				if (flag)
				{
					c = (char)(48 + (ushort)(num2 % 10));
				}
				else
				{
					c = (char)(65 + (ushort)(num2 % 26));
				}
				text += c.ToString();
			}
			return text;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00006EC4 File Offset: 0x00005EC4
		public static string GetRnd(int length, bool useNum, bool useLow, bool useUpp, bool useSpe, string custom)
		{
			byte[] array = new byte[4];
			new RNGCryptoServiceProvider().GetBytes(array);
			Random random = new Random(BitConverter.ToInt32(array, 0));
			string text = null;
			string text2 = custom;
			if (useNum)
			{
				text2 += "0123456789";
			}
			if (useLow)
			{
				text2 += "abcdefghijklmnopqrstuvwxyz";
			}
			if (useUpp)
			{
				text2 += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
			}
			if (useSpe)
			{
				text2 += "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";
			}
			for (int i = 0; i < length; i++)
			{
				text += text2.Substring(random.Next(0, text2.Length - 1), 1);
			}
			return text;
		}

		// Token: 0x0400001A RID: 26
		private int rep = 0;
	}
}
