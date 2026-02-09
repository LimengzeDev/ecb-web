using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200061C RID: 1564
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeAttributeDeclarationCollection : CollectionBase
	{
		// Token: 0x0600392D RID: 14637 RVA: 0x000F1C9D File Offset: 0x000EFE9D
		public CodeAttributeDeclarationCollection()
		{
		}

		// Token: 0x0600392E RID: 14638 RVA: 0x000F1CA5 File Offset: 0x000EFEA5
		public CodeAttributeDeclarationCollection(CodeAttributeDeclarationCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x0600392F RID: 14639 RVA: 0x000F1CB4 File Offset: 0x000EFEB4
		public CodeAttributeDeclarationCollection(CodeAttributeDeclaration[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000DAB RID: 3499
		public CodeAttributeDeclaration this[int index]
		{
			get
			{
				return (CodeAttributeDeclaration)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06003932 RID: 14642 RVA: 0x000F1CE5 File Offset: 0x000EFEE5
		public int Add(CodeAttributeDeclaration value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06003933 RID: 14643 RVA: 0x000F1CF4 File Offset: 0x000EFEF4
		public void AddRange(CodeAttributeDeclaration[] value)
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

		// Token: 0x06003934 RID: 14644 RVA: 0x000F1D28 File Offset: 0x000EFF28
		public void AddRange(CodeAttributeDeclarationCollection value)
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

		// Token: 0x06003935 RID: 14645 RVA: 0x000F1D64 File Offset: 0x000EFF64
		public bool Contains(CodeAttributeDeclaration value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06003936 RID: 14646 RVA: 0x000F1D72 File Offset: 0x000EFF72
		public void CopyTo(CodeAttributeDeclaration[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x000F1D81 File Offset: 0x000EFF81
		public int IndexOf(CodeAttributeDeclaration value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003938 RID: 14648 RVA: 0x000F1D8F File Offset: 0x000EFF8F
		public void Insert(int index, CodeAttributeDeclaration value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003939 RID: 14649 RVA: 0x000F1D9E File Offset: 0x000EFF9E
		public void Remove(CodeAttributeDeclaration value)
		{
			base.List.Remove(value);
		}
	}
}
