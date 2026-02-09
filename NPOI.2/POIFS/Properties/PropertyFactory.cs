using System;
using System.Collections;
using NPOI.POIFS.Storage;

namespace NPOI.POIFS.Properties
{
	// Token: 0x020002EC RID: 748
	public class PropertyFactory
	{
		// Token: 0x06001B3C RID: 6972 RVA: 0x0004CB7E File Offset: 0x0004AD7E
		private PropertyFactory()
		{
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x0004CB88 File Offset: 0x0004AD88
		public static IList ConvertToProperties(ListManagedBlock[] blocks)
		{
			IList list = new ArrayList();
			for (int i = 0; i < blocks.Length; i++)
			{
				byte[] data = blocks[i].Data;
				int num = data.Length / 128;
				int num2 = 0;
				int j = 0;
				while (j < num)
				{
					switch (data[num2 + 66])
					{
					case 1:
						list.Add(new DirectoryProperty(list.Count, data, num2));
						break;
					case 2:
						list.Add(new DocumentProperty(list.Count, data, num2));
						break;
					case 3:
					case 4:
						goto IL_98;
					case 5:
						list.Add(new RootProperty(list.Count, data, num2));
						break;
					default:
						goto IL_98;
					}
					IL_A0:
					num2 += 128;
					j++;
					continue;
					IL_98:
					list.Add(null);
					goto IL_A0;
				}
			}
			return list;
		}
	}
}
