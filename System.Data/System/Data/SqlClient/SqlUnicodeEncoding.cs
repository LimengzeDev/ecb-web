using System;
using System.Text;

namespace System.Data.SqlClient
{
	// Token: 0x020001F8 RID: 504
	internal sealed class SqlUnicodeEncoding : UnicodeEncoding
	{
		// Token: 0x06001F5B RID: 8027 RVA: 0x000DA268 File Offset: 0x000D9668
		private SqlUnicodeEncoding() : base(false, false, false)
		{
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x000DA280 File Offset: 0x000D9680
		public override Decoder GetDecoder()
		{
			return new SqlUnicodeEncoding.SqlUnicodeDecoder();
		}

		// Token: 0x06001F5D RID: 8029 RVA: 0x000DA294 File Offset: 0x000D9694
		public override int GetMaxByteCount(int charCount)
		{
			return charCount * 2;
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001F5E RID: 8030 RVA: 0x000DA2A4 File Offset: 0x000D96A4
		public static Encoding SqlUnicodeEncodingInstance
		{
			get
			{
				return SqlUnicodeEncoding._singletonEncoding;
			}
		}

		// Token: 0x040011AF RID: 4527
		private static SqlUnicodeEncoding _singletonEncoding = new SqlUnicodeEncoding();

		// Token: 0x020003DE RID: 990
		private sealed class SqlUnicodeDecoder : Decoder
		{
			// Token: 0x0600355D RID: 13661 RVA: 0x001462E8 File Offset: 0x001456E8
			public override int GetCharCount(byte[] bytes, int index, int count)
			{
				return count / 2;
			}

			// Token: 0x0600355E RID: 13662 RVA: 0x001462F8 File Offset: 0x001456F8
			public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
			{
				int num;
				int result;
				bool flag;
				this.Convert(bytes, byteIndex, byteCount, chars, charIndex, chars.Length - charIndex, true, out num, out result, out flag);
				return result;
			}

			// Token: 0x0600355F RID: 13663 RVA: 0x00146324 File Offset: 0x00145724
			public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
			{
				charsUsed = Math.Min(charCount, byteCount / 2);
				bytesUsed = charsUsed * 2;
				completed = (bytesUsed == byteCount);
				Buffer.BlockCopy(bytes, byteIndex, chars, charIndex * 2, bytesUsed);
			}
		}
	}
}
