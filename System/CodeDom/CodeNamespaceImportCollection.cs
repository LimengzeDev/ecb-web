using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000645 RID: 1605
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeNamespaceImportCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x17000E01 RID: 3585
		public CodeNamespaceImport this[int index]
		{
			get
			{
				return (CodeNamespaceImport)this.data[index];
			}
			set
			{
				this.data[index] = value;
				this.SyncKeys();
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06003A57 RID: 14935 RVA: 0x000F342F File Offset: 0x000F162F
		public int Count
		{
			get
			{
				return this.data.Count;
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06003A58 RID: 14936 RVA: 0x000F343C File Offset: 0x000F163C
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06003A59 RID: 14937 RVA: 0x000F343F File Offset: 0x000F163F
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003A5A RID: 14938 RVA: 0x000F3442 File Offset: 0x000F1642
		public void Add(CodeNamespaceImport value)
		{
			if (!this.keys.ContainsKey(value.Namespace))
			{
				this.keys[value.Namespace] = value;
				this.data.Add(value);
			}
		}

		// Token: 0x06003A5B RID: 14939 RVA: 0x000F3478 File Offset: 0x000F1678
		public void AddRange(CodeNamespaceImport[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			foreach (CodeNamespaceImport value2 in value)
			{
				this.Add(value2);
			}
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x000F34AE File Offset: 0x000F16AE
		public void Clear()
		{
			this.data.Clear();
			this.keys.Clear();
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x000F34C8 File Offset: 0x000F16C8
		private void SyncKeys()
		{
			this.keys = new Hashtable(StringComparer.OrdinalIgnoreCase);
			foreach (object obj in this)
			{
				CodeNamespaceImport codeNamespaceImport = (CodeNamespaceImport)obj;
				this.keys[codeNamespaceImport.Namespace] = codeNamespaceImport;
			}
		}

		// Token: 0x06003A5E RID: 14942 RVA: 0x000F3538 File Offset: 0x000F1738
		public IEnumerator GetEnumerator()
		{
			return this.data.GetEnumerator();
		}

		// Token: 0x17000E05 RID: 3589
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (CodeNamespaceImport)value;
				this.SyncKeys();
			}
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06003A61 RID: 14945 RVA: 0x000F3563 File Offset: 0x000F1763
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06003A62 RID: 14946 RVA: 0x000F356B File Offset: 0x000F176B
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06003A63 RID: 14947 RVA: 0x000F356E File Offset: 0x000F176E
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003A64 RID: 14948 RVA: 0x000F3571 File Offset: 0x000F1771
		void ICollection.CopyTo(Array array, int index)
		{
			this.data.CopyTo(array, index);
		}

		// Token: 0x06003A65 RID: 14949 RVA: 0x000F3580 File Offset: 0x000F1780
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06003A66 RID: 14950 RVA: 0x000F3588 File Offset: 0x000F1788
		int IList.Add(object value)
		{
			return this.data.Add((CodeNamespaceImport)value);
		}

		// Token: 0x06003A67 RID: 14951 RVA: 0x000F359B File Offset: 0x000F179B
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x06003A68 RID: 14952 RVA: 0x000F35A3 File Offset: 0x000F17A3
		bool IList.Contains(object value)
		{
			return this.data.Contains(value);
		}

		// Token: 0x06003A69 RID: 14953 RVA: 0x000F35B1 File Offset: 0x000F17B1
		int IList.IndexOf(object value)
		{
			return this.data.IndexOf((CodeNamespaceImport)value);
		}

		// Token: 0x06003A6A RID: 14954 RVA: 0x000F35C4 File Offset: 0x000F17C4
		void IList.Insert(int index, object value)
		{
			this.data.Insert(index, (CodeNamespaceImport)value);
			this.SyncKeys();
		}

		// Token: 0x06003A6B RID: 14955 RVA: 0x000F35DE File Offset: 0x000F17DE
		void IList.Remove(object value)
		{
			this.data.Remove((CodeNamespaceImport)value);
			this.SyncKeys();
		}

		// Token: 0x06003A6C RID: 14956 RVA: 0x000F35F7 File Offset: 0x000F17F7
		void IList.RemoveAt(int index)
		{
			this.data.RemoveAt(index);
			this.SyncKeys();
		}

		// Token: 0x04002BE3 RID: 11235
		private ArrayList data = new ArrayList();

		// Token: 0x04002BE4 RID: 11236
		private Hashtable keys = new Hashtable(StringComparer.OrdinalIgnoreCase);
	}
}
