using System;
using System.Text;

namespace System.Web.Security.AntiXss
{
	// Token: 0x02000610 RID: 1552
	internal static class EncoderUtil
	{
		// Token: 0x06004DE4 RID: 19940 RVA: 0x0010E59C File Offset: 0x0010C79C
		internal static StringBuilder GetOutputStringBuilder(int inputLength, int worstCaseOutputCharsPerInputChar)
		{
			int capacity;
			if (inputLength >= 16384)
			{
				capacity = inputLength;
			}
			else
			{
				long val = (long)inputLength * (long)worstCaseOutputCharsPerInputChar;
				capacity = (int)Math.Min(16384L, val);
			}
			return new StringBuilder(capacity);
		}
	}
}
