using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000643 RID: 1603
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeNamespaceCollection : CollectionBase
	{
		// Token: 0x06003A42 RID: 14914 RVA: 0x000F32B2 File Offset: 0x000F14B2
		public CodeNamespaceCollection()
		{
		}

		// Token: 0x06003A43 RID: 14915 RVA: 0x000F32BA File Offset: 0x000F14BA
		public CodeNamespaceCollection(CodeNamespaceCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003A44 RID: 14916 RVA: 0x000F32C9 File Offset: 0x000F14C9
		public CodeNamespaceCollection(CodeNamespace[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000DFE RID: 3582
		public CodeNamespace this[int index]
		{
			get
			{
				return (CodeNamespace)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003A47 RID: 14919 RVA: 0x000F32FA File Offset: 0x000F14FA
		public int Add(CodeNamespace value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06003A48 RID: 14920 RVA: 0x000F3308 File Offset: 0x000F1508
		public void AddRange(CodeNamespace[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06003A49 RID: 14921 RVA: 0x000F333C File Offset: 0x000F153C
		public void AddRange(CodeNamespaceCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06003A4A RID: 14922 RVA: 0x000F3378 File Offset: 0x000F1578
		public bool Contains(CodeNamespace value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06003A4B RID: 14923 RVA: 0x000F3386 File Offset: 0x000F1586
		public void CopyTo(CodeNamespace[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x000F3395 File Offset: 0x000F1595
		public int IndexOf(CodeNamespace value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x000F33A3 File Offset: 0x000F15A3
		public void Insert(int index, CodeNamespace value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003A4E RID: 14926 RVA: 0x000F33B2 File Offset: 0x000F15B2
		public void Remove(CodeNamespace value)
		{
			base.List.Remove(value);
		}
	}
}
