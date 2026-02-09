using System;
using System.Collections;

namespace NPOI.Util
{
	// Token: 0x02000190 RID: 400
	public class BitFieldFactory
	{
		// Token: 0x06000EDE RID: 3806 RVA: 0x000275DC File Offset: 0x000257DC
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

		// Token: 0x040005F1 RID: 1521
		private static Hashtable instances = new Hashtable();
	}
}
