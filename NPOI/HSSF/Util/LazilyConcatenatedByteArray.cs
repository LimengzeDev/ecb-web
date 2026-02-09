using System;
using System.Collections.Generic;

namespace NPOI.HSSF.Util
{
	// Token: 0x02000117 RID: 279
	public class LazilyConcatenatedByteArray
	{
		// Token: 0x06000741 RID: 1857 RVA: 0x00019997 File Offset: 0x00017B97
		public void Clear()
		{
			this.arrays.Clear();
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x000199A4 File Offset: 0x00017BA4
		public void Concatenate(byte[] array)
		{
			if (array == null)
			{
				throw new ArgumentException("array cannot be null");
			}
			this.arrays.Add(array);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x000199C0 File Offset: 0x00017BC0
		public byte[] ToArray()
		{
			if (this.arrays.Count == 0)
			{
				return null;
			}
			if (this.arrays.Count > 1)
			{
				int num = 0;
				foreach (byte[] array in this.arrays)
				{
					num += array.Length;
				}
				byte[] array2 = new byte[num];
				int num2 = 0;
				foreach (byte[] array3 in this.arrays)
				{
					Array.Copy(array3, 0, array2, num2, array3.Length);
					num2 += array3.Length;
				}
				this.arrays.Clear();
				this.arrays.Add(array2);
			}
			return this.arrays[0];
		}

		// Token: 0x040004C4 RID: 1220
		private List<byte[]> arrays = new List<byte[]>(1);
	}
}
