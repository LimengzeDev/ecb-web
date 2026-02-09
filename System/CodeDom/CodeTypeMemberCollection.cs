using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200065E RID: 1630
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeMemberCollection : CollectionBase
	{
		// Token: 0x06003B0C RID: 15116 RVA: 0x000F431D File Offset: 0x000F251D
		public CodeTypeMemberCollection()
		{
		}

		// Token: 0x06003B0D RID: 15117 RVA: 0x000F4325 File Offset: 0x000F2525
		public CodeTypeMemberCollection(CodeTypeMemberCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003B0E RID: 15118 RVA: 0x000F4334 File Offset: 0x000F2534
		public CodeTypeMemberCollection(CodeTypeMember[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000E38 RID: 3640
		public CodeTypeMember this[int index]
		{
			get
			{
				return (CodeTypeMember)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003B11 RID: 15121 RVA: 0x000F4365 File Offset: 0x000F2565
		public int Add(CodeTypeMember value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06003B12 RID: 15122 RVA: 0x000F4374 File Offset: 0x000F2574
		public void AddRange(CodeTypeMember[] value)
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

		// Token: 0x06003B13 RID: 15123 RVA: 0x000F43A8 File Offset: 0x000F25A8
		public void AddRange(CodeTypeMemberCollection value)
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

		// Token: 0x06003B14 RID: 15124 RVA: 0x000F43E4 File Offset: 0x000F25E4
		public bool Contains(CodeTypeMember value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x000F43F2 File Offset: 0x000F25F2
		public void CopyTo(CodeTypeMember[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003B16 RID: 15126 RVA: 0x000F4401 File Offset: 0x000F2601
		public int IndexOf(CodeTypeMember value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003B17 RID: 15127 RVA: 0x000F440F File Offset: 0x000F260F
		public void Insert(int index, CodeTypeMember value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003B18 RID: 15128 RVA: 0x000F441E File Offset: 0x000F261E
		public void Remove(CodeTypeMember value)
		{
			base.List.Remove(value);
		}
	}
}
