using System;

namespace System.IO.Compression
{
	// Token: 0x0200041B RID: 1051
	internal class CopyEncoder
	{
		// Token: 0x0600275A RID: 10074 RVA: 0x000B548C File Offset: 0x000B368C
		public void GetBlock(DeflateInput input, OutputBuffer output, bool isFinal)
		{
			int num = 0;
			if (input != null)
			{
				num = Math.Min(input.Count, output.FreeBytes - 5 - output.BitsInBuffer);
				if (num > 65531)
				{
					num = 65531;
				}
			}
			if (isFinal)
			{
				output.WriteBits(3, 1U);
			}
			else
			{
				output.WriteBits(3, 0U);
			}
			output.FlushBits();
			this.WriteLenNLen((ushort)num, output);
			if (input != null && num > 0)
			{
				output.WriteBytes(input.Buffer, input.StartIndex, num);
				input.ConsumeBytes(num);
			}
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x000B550C File Offset: 0x000B370C
		private void WriteLenNLen(ushort len, OutputBuffer output)
		{
			output.WriteUInt16(len);
			ushort value = ~len;
			output.WriteUInt16(value);
		}

		// Token: 0x0400214F RID: 8527
		private const int PaddingSize = 5;

		// Token: 0x04002150 RID: 8528
		private const int MaxUncompressedBlockSize = 65536;
	}
}
