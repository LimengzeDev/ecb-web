using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	// Token: 0x0200061A RID: 1562
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeAttributeArgumentCollection : CollectionBase
	{
		// Token: 0x06003917 RID: 14615 RVA: 0x000F1ABA File Offset: 0x000EFCBA
		public CodeAttributeArgumentCollection()
		{
		}

		// Token: 0x06003918 RID: 14616 RVA: 0x000F1AC2 File Offset: 0x000EFCC2
		public CodeAttributeArgumentCollection(CodeAttributeArgumentCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06003919 RID: 14617 RVA: 0x000F1AD1 File Offset: 0x000EFCD1
		public CodeAttributeArgumentCollection(CodeAttributeArgument[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000DA7 RID: 3495
		public CodeAttributeArgument this[int index]
		{
			get
			{
				return (CodeAttributeArgument)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x0600391C RID: 14620 RVA: 0x000F1B02 File Offset: 0x000EFD02
		public int Add(CodeAttributeArgument value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0600391D RID: 14621 RVA: 0x000F1B10 File Offset: 0x000EFD10
		public void AddRange(CodeAttributeArgument[] value)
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

		// Token: 0x0600391E RID: 14622 RVA: 0x000F1B44 File Offset: 0x000EFD44
		public void AddRange(CodeAttributeArgumentCollection value)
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

		// Token: 0x0600391F RID: 14623 RVA: 0x000F1B80 File Offset: 0x000EFD80
		public bool Contains(CodeAttributeArgument value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06003920 RID: 14624 RVA: 0x000F1B8E File Offset: 0x000EFD8E
		public void CopyTo(CodeAttributeArgument[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003921 RID: 14625 RVA: 0x000F1B9D File Offset: 0x000EFD9D
		public int IndexOf(CodeAttributeArgument value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06003922 RID: 14626 RVA: 0x000F1BAB File Offset: 0x000EFDAB
		public void Insert(int index, CodeAttributeArgument value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06003923 RID: 14627 RVA: 0x000F1BBA File Offset: 0x000EFDBA
		public void Remove(CodeAttributeArgument value)
		{
			base.List.Remove(value);
		}
	}
}
