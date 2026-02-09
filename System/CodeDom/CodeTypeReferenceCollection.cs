using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x02000664 RID: 1636
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeReferenceCollection : CollectionBase
	{
		// Token: 0x06003B4D RID: 15181 RVA: 0x000F4CD9 File Offset: 0x000F2ED9
		public CodeTypeReferenceCollection()
		{
		}

		// Token: 0x06003B4E RID: 15182 RVA: 0x000F4CE1 File Offset: 0x000F2EE1
		public CodeTypeReferenceCollection(CodeTypeReferenceCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003B4F RID: 15183 RVA: 0x000F4CF0 File Offset: 0x000F2EF0
		public CodeTypeReferenceCollection(CodeTypeReference[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000E46 RID: 3654
		public CodeTypeReference this[int index]
		{
			get
			{
				return (CodeTypeReference)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x000F4D21 File Offset: 0x000F2F21
		public int Add(CodeTypeReference value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x000F4D2F File Offset: 0x000F2F2F
		public void Add(string value)
		{
			this.Add(new CodeTypeReference(value));
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x000F4D3E File Offset: 0x000F2F3E
		public void Add(Type value)
		{
			this.Add(new CodeTypeReference(value));
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x000F4D50 File Offset: 0x000F2F50
		public void AddRange(CodeTypeReference[] value)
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

		// Token: 0x06003B56 RID: 15190 RVA: 0x000F4D84 File Offset: 0x000F2F84
		public void AddRange(CodeTypeReferenceCollection value)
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

		// Token: 0x06003B57 RID: 15191 RVA: 0x000F4DC0 File Offset: 0x000F2FC0
		public bool Contains(CodeTypeReference value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06003B58 RID: 15192 RVA: 0x000F4DCE File Offset: 0x000F2FCE
		public void CopyTo(CodeTypeReference[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x000F4DDD File Offset: 0x000F2FDD
		public int IndexOf(CodeTypeReference value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x000F4DEB File Offset: 0x000F2FEB
		public void Insert(int index, CodeTypeReference value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x000F4DFA File Offset: 0x000F2FFA
		public void Remove(CodeTypeReference value)
		{
			base.List.Remove(value);
		}
	}
}
