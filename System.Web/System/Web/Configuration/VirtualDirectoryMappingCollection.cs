using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x0200076F RID: 1903
	[Serializable]
	public sealed class VirtualDirectoryMappingCollection : NameObjectCollectionBase
	{
		// Token: 0x06005BB2 RID: 23474 RVA: 0x0001649B File Offset: 0x0001469B
		public VirtualDirectoryMappingCollection() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x17001ADE RID: 6878
		// (get) Token: 0x06005BB3 RID: 23475 RVA: 0x00016B9D File Offset: 0x00014D9D
		public ICollection AllKeys
		{
			get
			{
				return base.BaseGetAllKeys();
			}
		}

		// Token: 0x17001ADF RID: 6879
		public VirtualDirectoryMapping this[string virtualDirectory]
		{
			get
			{
				virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
				return this.Get(virtualDirectory);
			}
		}

		// Token: 0x17001AE0 RID: 6880
		public VirtualDirectoryMapping this[int index]
		{
			get
			{
				return this.Get(index);
			}
		}

		// Token: 0x06005BB6 RID: 23478 RVA: 0x0013D8AD File Offset: 0x0013BAAD
		public void Add(string virtualDirectory, VirtualDirectoryMapping mapping)
		{
			virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
			if (mapping == null)
			{
				throw new ArgumentNullException("mapping");
			}
			if (this.Get(virtualDirectory) != null)
			{
				throw ExceptionUtil.ParameterInvalid("virtualDirectory");
			}
			mapping.SetVirtualDirectory(VirtualPath.CreateAbsoluteAllowNull(virtualDirectory));
			base.BaseAdd(virtualDirectory, mapping);
		}

		// Token: 0x06005BB7 RID: 23479 RVA: 0x0013D8ED File Offset: 0x0013BAED
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005BB8 RID: 23480 RVA: 0x0013D8F8 File Offset: 0x0013BAF8
		public void CopyTo(VirtualDirectoryMapping[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int count = this.Count;
			if (array.Length < count + index)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int i = 0;
			int num = index;
			while (i < count)
			{
				array[num] = this.Get(i);
				i++;
				num++;
			}
		}

		// Token: 0x06005BB9 RID: 23481 RVA: 0x0013D949 File Offset: 0x0013BB49
		public VirtualDirectoryMapping Get(int index)
		{
			return (VirtualDirectoryMapping)base.BaseGet(index);
		}

		// Token: 0x06005BBA RID: 23482 RVA: 0x0013D957 File Offset: 0x0013BB57
		public VirtualDirectoryMapping Get(string virtualDirectory)
		{
			virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
			return (VirtualDirectoryMapping)base.BaseGet(virtualDirectory);
		}

		// Token: 0x06005BBB RID: 23483 RVA: 0x000167F9 File Offset: 0x000149F9
		public string GetKey(int index)
		{
			return base.BaseGetKey(index);
		}

		// Token: 0x06005BBC RID: 23484 RVA: 0x0013D96D File Offset: 0x0013BB6D
		public void Remove(string virtualDirectory)
		{
			virtualDirectory = VirtualDirectoryMappingCollection.ValidateVirtualDirectoryParameter(virtualDirectory);
			base.BaseRemove(virtualDirectory);
		}

		// Token: 0x06005BBD RID: 23485 RVA: 0x0013D97E File Offset: 0x0013BB7E
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005BBE RID: 23486 RVA: 0x0013D988 File Offset: 0x0013BB88
		internal VirtualDirectoryMappingCollection Clone()
		{
			VirtualDirectoryMappingCollection virtualDirectoryMappingCollection = new VirtualDirectoryMappingCollection();
			for (int i = 0; i < this.Count; i++)
			{
				VirtualDirectoryMapping virtualDirectoryMapping = this[i];
				virtualDirectoryMappingCollection.Add(virtualDirectoryMapping.VirtualDirectory, virtualDirectoryMapping.Clone());
			}
			return virtualDirectoryMappingCollection;
		}

		// Token: 0x06005BBF RID: 23487 RVA: 0x0013D9C8 File Offset: 0x0013BBC8
		private static string ValidateVirtualDirectoryParameter(string virtualDirectory)
		{
			VirtualPath virtualPath = VirtualPath.CreateAbsoluteAllowNull(virtualDirectory);
			return VirtualPath.GetVirtualPathString(virtualPath);
		}
	}
}
