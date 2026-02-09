using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.FileSystem;
using NPOI.POIFS.Storage;

namespace NPOI.POIFS.Properties
{
	// Token: 0x0200020F RID: 527
	public abstract class PropertyTableBase : BATManaged
	{
		// Token: 0x06001389 RID: 5001 RVA: 0x000467FA File Offset: 0x000449FA
		public PropertyTableBase(HeaderBlock header_block)
		{
			this._header_block = header_block;
			this._properties = new List<Property>();
			this.AddProperty(new RootProperty());
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0004681F File Offset: 0x00044A1F
		public PropertyTableBase(HeaderBlock header_block, List<Property> properties)
		{
			this._header_block = header_block;
			this._properties = properties;
			this.PopulatePropertyTree((DirectoryProperty)this._properties[0]);
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x0004684C File Offset: 0x00044A4C
		public void AddProperty(Property property)
		{
			this._properties.Add(property);
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x0004685A File Offset: 0x00044A5A
		public void RemoveProperty(Property property)
		{
			this._properties.Remove(property);
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00046869 File Offset: 0x00044A69
		public RootProperty Root
		{
			get
			{
				return (RootProperty)this._properties[0];
			}
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x0004687C File Offset: 0x00044A7C
		protected void PopulatePropertyTree(DirectoryProperty root)
		{
			try
			{
				int index = root.ChildIndex;
				if (Property.IsValidIndex(index))
				{
					Stack<Property> stack = new Stack<Property>();
					stack.Push(this._properties[index]);
					while (stack.Count != 0)
					{
						Property property = stack.Pop();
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
			}
			catch (IOException ex)
			{
				throw ex;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x0600138F RID: 5007 RVA: 0x0004693C File Offset: 0x00044B3C
		// (set) Token: 0x06001390 RID: 5008 RVA: 0x00046949 File Offset: 0x00044B49
		public virtual int StartBlock
		{
			get
			{
				return this._header_block.PropertyStart;
			}
			set
			{
				this._header_block.PropertyStart = value;
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001391 RID: 5009 RVA: 0x00046957 File Offset: 0x00044B57
		public virtual int CountBlocks
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x04000AEC RID: 2796
		protected HeaderBlock _header_block;

		// Token: 0x04000AED RID: 2797
		protected List<Property> _properties;
	}
}
