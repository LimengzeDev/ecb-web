using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200062F RID: 1583
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeDirectiveCollection : CollectionBase
	{
		// Token: 0x060039AC RID: 14764 RVA: 0x000F2563 File Offset: 0x000F0763
		public CodeDirectiveCollection()
		{
		}

		// Token: 0x060039AD RID: 14765 RVA: 0x000F256B File Offset: 0x000F076B
		public CodeDirectiveCollection(CodeDirectiveCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x060039AE RID: 14766 RVA: 0x000F257A File Offset: 0x000F077A
		public CodeDirectiveCollection(CodeDirective[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000DCE RID: 3534
		public CodeDirective this[int index]
		{
			get
			{
				return (CodeDirective)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x000F25AB File Offset: 0x000F07AB
		public int Add(CodeDirective value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060039B2 RID: 14770 RVA: 0x000F25BC File Offset: 0x000F07BC
		public void AddRange(CodeDirective[] value)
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

		// Token: 0x060039B3 RID: 14771 RVA: 0x000F25F0 File Offset: 0x000F07F0
		public void AddRange(CodeDirectiveCollection value)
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

		// Token: 0x060039B4 RID: 14772 RVA: 0x000F262C File Offset: 0x000F082C
		public bool Contains(CodeDirective value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060039B5 RID: 14773 RVA: 0x000F263A File Offset: 0x000F083A
		public void CopyTo(CodeDirective[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060039B6 RID: 14774 RVA: 0x000F2649 File Offset: 0x000F0849
		public int IndexOf(CodeDirective value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060039B7 RID: 14775 RVA: 0x000F2657 File Offset: 0x000F0857
		public void Insert(int index, CodeDirective value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060039B8 RID: 14776 RVA: 0x000F2666 File Offset: 0x000F0866
		public void Remove(CodeDirective value)
		{
			base.List.Remove(value);
		}
	}
}
