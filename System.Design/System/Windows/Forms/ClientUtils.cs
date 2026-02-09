using System;
using System.Security;
using System.Threading;

namespace System.Windows.Forms
{
	// Token: 0x02000288 RID: 648
	internal static class ClientUtils
	{
		// Token: 0x060018BA RID: 6330 RVA: 0x0008B251 File Offset: 0x00089451
		public static bool IsCriticalException(Exception ex)
		{
			return ex is NullReferenceException || ex is StackOverflowException || ex is OutOfMemoryException || ex is ThreadAbortException || ex is ExecutionEngineException || ex is IndexOutOfRangeException || ex is AccessViolationException;
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x0008B28E File Offset: 0x0008948E
		public static bool IsSecurityOrCriticalException(Exception ex)
		{
			return ex is SecurityException || ClientUtils.IsCriticalException(ex);
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x0008B2A0 File Offset: 0x000894A0
		public static int GetBitCount(uint x)
		{
			int num = 0;
			while (x > 0U)
			{
				x &= x - 1U;
				num++;
			}
			return num;
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x0008B2C4 File Offset: 0x000894C4
		public static bool IsEnumValid(Enum enumValue, int value, int minValue, int maxValue)
		{
			return value >= minValue && value <= maxValue;
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x0008B2E4 File Offset: 0x000894E4
		public static bool IsEnumValid(Enum enumValue, int value, int minValue, int maxValue, int maxNumberOfBitsOn)
		{
			bool flag = value >= minValue && value <= maxValue;
			return flag && ClientUtils.GetBitCount((uint)value) <= maxNumberOfBitsOn;
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x0008B318 File Offset: 0x00089518
		public static bool IsEnumValid_Masked(Enum enumValue, int value, uint mask)
		{
			return ((long)value & (long)((ulong)mask)) == (long)value;
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x0008B330 File Offset: 0x00089530
		public static bool IsEnumValid_NotSequential(Enum enumValue, int value, params int[] enumValues)
		{
			for (int i = 0; i < enumValues.Length; i++)
			{
				if (enumValues[i] == value)
				{
					return true;
				}
			}
			return false;
		}
	}
}
