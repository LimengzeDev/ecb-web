using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.FileSystem;
using NPOI.POIFS.Storage;

namespace NPOI.POIFS.Properties
{
	// Token: 0x02000016 RID: 22
	public class PropertyTable : BATManaged, BlockWritable
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x00003458 File Offset: 0x00001658
		public PropertyTable()
		{
			this._start_block = -2;
			this._properties = new ArrayList();
			this.AddProperty(new RootProperty());
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00003480 File Offset: 0x00001680
		public PropertyTable(int startBlock, RawDataBlockList blockList)
		{
			this._start_block = -2;
			this._blocks = null;
			this._properties = PropertyFactory.ConvertToProperties(blockList.FetchBlocks(startBlock, -1));
			this.PopulatePropertyTree((DirectoryProperty)this._properties[0]);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000034CC File Offset: 0x000016CC
		public void AddProperty(Property property)
		{
			this._properties.Add(property);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000034DB File Offset: 0x000016DB
		public void RemoveProperty(Property property)
		{
			this._properties.Remove(property);
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000034E9 File Offset: 0x000016E9
		public RootProperty Root
		{
			get
			{
				return (RootProperty)this._properties[0];
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000034FC File Offset: 0x000016FC
		public void PreWrite()
		{
			Property[] array = new Property[this._properties.Count];
			this._properties.CopyTo(array, 0);
			Property[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Index = i;
			}
			this._blocks = PropertyBlock.CreatePropertyBlockArray(this._properties);
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].PreWrite();
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00003567 File Offset: 0x00001767
		// (set) Token: 0x060000CF RID: 207 RVA: 0x0000356F File Offset: 0x0000176F
		public int StartBlock
		{
			get
			{
				return this._start_block;
			}
			set
			{
				this._start_block = value;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00003578 File Offset: 0x00001778
		private void PopulatePropertyTree(DirectoryProperty root)
		{
			int index = root.ChildIndex;
			if (!Property.IsValidIndex(index))
			{
				return;
			}
			Stack stack = new Stack();
			stack.Push(this._properties[index]);
			while (stack.Count != 0)
			{
				Property property = (Property)stack.Pop();
				if (property != null)
				{
					root.AddChild(property);
					if (property.IsDirectory)
					{
						this.PopulatePropertyTree((DirectoryProperty)property);
					}
					index = property.PreviousChildIndex;
					if (Property.IsValidIndex(index))
					{
						stack.Push(this._properties[index]);
					}
					index = property.NextChildIndex;
					if (Property.IsValidIndex(index))
					{
						stack.Push(this._properties[index]);
					}
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00003623 File Offset: 0x00001823
		public int CountBlocks
		{
			get
			{
				if (this._blocks != null)
				{
					return this._blocks.Length;
				}
				return 0;
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00003638 File Offset: 0x00001838
		public void WriteBlocks(Stream stream)
		{
			if (this._blocks != null)
			{
				for (int i = 0; i < this._blocks.Length; i++)
				{
					this._blocks[i].WriteBlocks(stream);
				}
			}
		}

		// Token: 0x04000096 RID: 150
		private int _start_block;

		// Token: 0x04000097 RID: 151
		private IList _properties;

		// Token: 0x04000098 RID: 152
		private BlockWritable[] _blocks;
	}
}
