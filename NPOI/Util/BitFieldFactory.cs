using System;
using System.Collections;

namespace NPOI.Util
{
	// Token: 0x02000577 RID: 1399
	public class BitFieldFactory
	{
		// Token: 0x06002F6C RID: 12140 RVA: 0x0009A2C8 File Offset: 0x000984C8
		public static BitField GetInstance(int mask)
		{
			BitField bitField = (BitField)BitFieldFactory.instances[mask];
			if (bitField == null)
			{
				bitField = new BitField(mask);
				BitFieldFactory.instances[mask] = bitField;
			}
			return bitField;
		}

		// Token: 0x04001791 RID: 6033
		private static Hashtable instances = new Hashtable();
	}
}
