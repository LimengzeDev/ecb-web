using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000661 RID: 1633
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeParameterCollection : CollectionBase
	{
		// Token: 0x06003B27 RID: 15143 RVA: 0x000F4511 File Offset: 0x000F2711
		public CodeTypeParameterCollection()
		{
		}

		// Token: 0x06003B28 RID: 15144 RVA: 0x000F4519 File Offset: 0x000F2719
		public CodeTypeParameterCollection(CodeTypeParameterCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003B29 RID: 15145 RVA: 0x000F4528 File Offset: 0x000F2728
		public CodeTypeParameterCollection(CodeTypeParameter[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000E3E RID: 3646
		public CodeTypeParameter this[int index]
		{
			get
			{
				return (CodeTypeParameter)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003B2C RID: 15148 RVA: 0x000F4559 File Offset: 0x000F2759
		public int Add(CodeTypeParameter value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06003B2D RID: 15149 RVA: 0x000F4567 File Offset: 0x000F2767
		public void Add(string value)
		{
			this.Add(new CodeTypeParameter(value));
		}

		// Token: 0x06003B2E RID: 15150 RVA: 0x000F4578 File Offset: 0x000F2778
		public void AddRange(CodeTypeParameter[] value)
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

		// Token: 0x06003B2F RID: 15151 RVA: 0x000F45AC File Offset: 0x000F27AC
		public void AddRange(CodeTypeParameterCollection value)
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

		// Token: 0x06003B30 RID: 15152 RVA: 0x000F45E8 File Offset: 0x000F27E8
		public bool Contains(CodeTypeParameter value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06003B31 RID: 15153 RVA: 0x000F45F6 File Offset: 0x000F27F6
		public void CopyTo(CodeTypeParameter[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003B32 RID: 15154 RVA: 0x000F4605 File Offset: 0x000F2805
		public int IndexOf(CodeTypeParameter value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003B33 RID: 15155 RVA: 0x000F4613 File Offset: 0x000F2813
		public void Insert(int index, CodeTypeParameter value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003B34 RID: 15156 RVA: 0x000F4622 File Offset: 0x000F2822
		public void Remove(CodeTypeParameter value)
		{
			base.List.Remove(value);
		}
	}
}
