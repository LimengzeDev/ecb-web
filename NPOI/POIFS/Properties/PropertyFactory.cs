using System;
using System.Collections.Generic;
using NPOI.POIFS.Storage;

namespace NPOI.POIFS.Properties
{
	// Token: 0x0200031E RID: 798
	public class PropertyFactory
	{
		// Token: 0x06001E43 RID: 7747 RVA: 0x00069253 File Offset: 0x00067453
		private PropertyFactory()
		{
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x0006925C File Offset: 0x0006745C
		public static List<Property> ConvertToProperties(ListManagedBlock[] blocks)
		{
			List<Property> list = new List<Property>();
			for (int i = 0; i < blocks.Length; i++)
			{
				byte[] data = blocks[i].Data;
				PropertyFactory.ConvertToProperties(data, list);
			}
			return list;
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x00069290 File Offset: 0x00067490
		public static void ConvertToProperties(byte[] data, List<Property> properties)
		{
			int num = data.Length / 128;
			int num2 = 0;
			int i = 0;
			while (i < num)
			{
				switch (data[num2 + 66])
				{
				case 1:
					properties.Add(new DirectoryProperty(properties.Count, data, num2));
					break;
				case 2:
					properties.Add(new DocumentProperty(properties.Count, data, num2));
					break;
				case 3:
				case 4:
					goto IL_74;
				case 5:
					properties.Add(new RootProperty(properties.Count, data, num2));
					break;
				default:
					goto IL_74;
				}
				IL_7B:
				num2 += 128;
				i++;
				continue;
				IL_74:
				properties.Add(null);
				goto IL_7B;
			}
		}
	}
}
