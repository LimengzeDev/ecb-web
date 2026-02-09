using System;
using System.Security;

namespace System.Collections.Generic
{
	// Token: 0x020003CE RID: 974
	internal class BitHelper
	{
		// Token: 0x0600253E RID: 9534 RVA: 0x000AD3F2 File Offset: 0x000AB5F2
		[SecurityCritical]
		internal unsafe BitHelper(int* bitArrayPtr, int length)
		{
			this.m_arrayPtr = bitArrayPtr;
			this.m_length = length;
			this.useStackAlloc = true;
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x000AD40F File Offset: 0x000AB60F
		internal BitHelper(int[] bitArray, int length)
		{
			this.m_array = bitArray;
			this.m_length = length;
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x000AD428 File Offset: 0x000AB628
		[SecurityCritical]
		internal unsafe void MarkBit(int bitPosition)
		{
			if (this.useStackAlloc)
			{
				int num = bitPosition / 32;
				if (num < this.m_length && num >= 0)
				{
					this.m_arrayPtr[num] |= 1 << bitPosition % 32;
					return;
				}
			}
			else
			{
				int num2 = bitPosition / 32;
				if (num2 < this.m_length && num2 >= 0)
				{
					this.m_array[num2] |= 1 << bitPosition % 32;
				}
			}
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x000AD494 File Offset: 0x000AB694
		[SecurityCritical]
		internal unsafe bool IsMarked(int bitPosition)
		{
			if (this.useStackAlloc)
			{
				int num = bitPosition / 32;
				return num < this.m_length && num >= 0 && (this.m_arrayPtr[num] & 1 << bitPosition % 32) != 0;
			}
			int num2 = bitPosition / 32;
			return num2 < this.m_length && num2 >= 0 && (this.m_array[num2] & 1 << bitPosition % 32) != 0;
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x000AD500 File Offset: 0x000AB700
		internal static int ToIntArrayLength(int n)
		{
			if (n <= 0)
			{
				return 0;
			}
			return (n - 1) / 32 + 1;
		}

		// Token: 0x0400202D RID: 8237
		private const byte MarkedBitFlag = 1;

		// Token: 0x0400202E RID: 8238
		private const byte IntSize = 32;

		// Token: 0x0400202F RID: 8239
		private int m_length;

		// Token: 0x04002030 RID: 8240
		[SecurityCritical]
		private unsafe int* m_arrayPtr;

		// Token: 0x04002031 RID: 8241
		private int[] m_array;

		// Token: 0x04002032 RID: 8242
		private bool useStackAlloc;
	}
}
