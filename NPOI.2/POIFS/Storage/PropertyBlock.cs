using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.Storage
{
	// Token: 0x020002EA RID: 746
	public class PropertyBlock : BigBlock
	{
		// Token: 0x06001B33 RID: 6963 RVA: 0x0004CA55 File Offset: 0x0004AC55
		public override void Dispose()
		{
			this._properties = null;
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x0004CA60 File Offset: 0x0004AC60
		private PropertyBlock(Property[] properties, int offset)
		{
			this._properties = new Property[PropertyBlock._properties_per_block];
			for (int i = 0; i < PropertyBlock._properties_per_block; i++)
			{
				this._properties[i] = properties[i + offset];
			}
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x0004CAA0 File Offset: 0x0004ACA0
		public static BlockWritable[] CreatePropertyBlockArray(IList properties)
		{
			int num = (properties.Count + PropertyBlock._properties_per_block - 1) / PropertyBlock._properties_per_block;
			Property[] array = new Property[num * PropertyBlock._properties_per_block];
			Property[] array2 = new Property[properties.Count];
			properties.CopyTo(array2, 0);
			Array.Copy(array2, 0, array, 0, properties.Count);
			for (int i = properties.Count; i < array.Length; i++)
			{
				array[i] = new PropertyBlock.AnonymousProperty();
			}
			BlockWritable[] array3 = new BlockWritable[num];
			for (int j = 0; j < num; j++)
			{
				array3[j] = new PropertyBlock(array, j * PropertyBlock._properties_per_block);
			}
			return array3;
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x0004CB3C File Offset: 0x0004AD3C
		internal override void WriteData(Stream stream)
		{
			for (int i = 0; i < PropertyBlock._properties_per_block; i++)
			{
				this._properties[i].WriteData(stream);
			}
		}

		// Token: 0x04000D07 RID: 3335
		private static int _properties_per_block = 4;

		// Token: 0x04000D08 RID: 3336
		private Property[] _properties;

		// Token: 0x020002EB RID: 747
		private class AnonymousProperty : Property
		{
			// Token: 0x06001B38 RID: 6968 RVA: 0x0004CB6F File Offset: 0x0004AD6F
			public override void PreWrite()
			{
			}

			// Token: 0x170007CB RID: 1995
			// (get) Token: 0x06001B39 RID: 6969 RVA: 0x0004CB71 File Offset: 0x0004AD71
			public override bool IsDirectory
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06001B3A RID: 6970 RVA: 0x0004CB74 File Offset: 0x0004AD74
			public override void Dispose()
			{
			}
		}
	}
}
