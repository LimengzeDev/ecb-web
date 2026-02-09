using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.Storage
{
	// Token: 0x0200032D RID: 813
	public class PropertyBlock : BigBlock
	{
		// Token: 0x06001EC9 RID: 7881 RVA: 0x0006ACF4 File Offset: 0x00068EF4
		protected PropertyBlock(POIFSBigBlockSize bigBlockSize, Property[] properties, int offset) : base(bigBlockSize)
		{
			this._properties = new Property[bigBlockSize.GetPropertiesPerBlock()];
			for (int i = 0; i < this._properties.Length; i++)
			{
				this._properties[i] = properties[i + offset];
			}
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x0006AD3C File Offset: 0x00068F3C
		public static BlockWritable[] CreatePropertyBlockArray(POIFSBigBlockSize bigBlockSize, List<Property> properties)
		{
			int propertiesPerBlock = bigBlockSize.GetPropertiesPerBlock();
			int num = (properties.Count + propertiesPerBlock - 1) / propertiesPerBlock;
			Property[] array = new Property[num * propertiesPerBlock];
			Array.Copy(properties.ToArray(), 0, array, 0, properties.Count);
			for (int i = properties.Count; i < array.Length; i++)
			{
				array[i] = new PropertyBlock.AnonymousProperty();
			}
			BlockWritable[] array2 = new BlockWritable[num];
			for (int j = 0; j < num; j++)
			{
				array2[j] = new PropertyBlock(bigBlockSize, array, j * propertiesPerBlock);
			}
			return array2;
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x0006ADC0 File Offset: 0x00068FC0
		public override void WriteData(Stream stream)
		{
			int propertiesPerBlock = this.bigBlockSize.GetPropertiesPerBlock();
			for (int i = 0; i < propertiesPerBlock; i++)
			{
				this._properties[i].WriteData(stream);
			}
		}

		// Token: 0x04001122 RID: 4386
		private Property[] _properties;

		// Token: 0x0200032E RID: 814
		private class AnonymousProperty : Property
		{
			// Token: 0x06001ECC RID: 7884 RVA: 0x0006ADF3 File Offset: 0x00068FF3
			public override void PreWrite()
			{
			}

			// Token: 0x170008FF RID: 2303
			// (get) Token: 0x06001ECD RID: 7885 RVA: 0x0006ADF5 File Offset: 0x00068FF5
			public override bool IsDirectory
			{
				get
				{
					return false;
				}
			}
		}
	}
}
