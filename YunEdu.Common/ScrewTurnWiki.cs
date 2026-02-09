using System;
using System.Security.Cryptography;
using System.Text;

namespace YunEdu.Common
{
	// Token: 0x02000040 RID: 64
	public class ScrewTurnWiki
	{
		// Token: 0x06000237 RID: 567 RVA: 0x000179BC File Offset: 0x000169BC
		private static byte[] ComputeHashBytes(string input)
		{
			SHA1 sha = SHA1.Create();
			return sha.ComputeHash(Encoding.ASCII.GetBytes(input));
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000179E8 File Offset: 0x000169E8
		public static string ComputeHash(string input)
		{
			byte[] array = ScrewTurnWiki.ComputeHashBytes(input);
			string text = "";
			for (int i = 0; i < array.Length; i++)
			{
				text += string.Format("{0:X2}", array[i]);
			}
			return text;
		}
	}
}
