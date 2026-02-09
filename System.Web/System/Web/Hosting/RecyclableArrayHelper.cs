using System;

namespace System.Web.Hosting
{
	// Token: 0x020007C1 RID: 1985
	internal class RecyclableArrayHelper
	{
		// Token: 0x06005F25 RID: 24357 RVA: 0x00148474 File Offset: 0x00146674
		internal static int[] GetIntegerArray(int minimumLength)
		{
			if (minimumLength <= 128)
			{
				return (int[])RecyclableArrayHelper.s_IntegerArrayAllocator.GetBuffer();
			}
			return new int[minimumLength];
		}

		// Token: 0x06005F26 RID: 24358 RVA: 0x00148494 File Offset: 0x00146694
		internal static IntPtr[] GetIntPtrArray(int minimumLength)
		{
			if (minimumLength <= 128)
			{
				return (IntPtr[])RecyclableArrayHelper.s_IntPtrArrayAllocator.GetBuffer();
			}
			return new IntPtr[minimumLength];
		}

		// Token: 0x06005F27 RID: 24359 RVA: 0x001484B4 File Offset: 0x001466B4
		internal static void ReuseIntegerArray(int[] array)
		{
			if (array != null && array.Length == 128)
			{
				RecyclableArrayHelper.s_IntegerArrayAllocator.ReuseBuffer(array);
			}
		}

		// Token: 0x06005F28 RID: 24360 RVA: 0x001484CE File Offset: 0x001466CE
		internal static void ReuseIntPtrArray(IntPtr[] array)
		{
			if (array != null && array.Length == 128)
			{
				RecyclableArrayHelper.s_IntPtrArrayAllocator.ReuseBuffer(array);
			}
		}

		// Token: 0x04003193 RID: 12691
		private const int ARRAY_SIZE = 128;

		// Token: 0x04003194 RID: 12692
		private const int MAX_FREE_ARRAYS = 64;

		// Token: 0x04003195 RID: 12693
		private static IntegerArrayAllocator s_IntegerArrayAllocator = new IntegerArrayAllocator(128, 64);

		// Token: 0x04003196 RID: 12694
		private static IntPtrArrayAllocator s_IntPtrArrayAllocator = new IntPtrArrayAllocator(128, 64);
	}
}
