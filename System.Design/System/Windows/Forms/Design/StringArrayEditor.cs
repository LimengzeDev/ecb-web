using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000339 RID: 825
	internal class StringArrayEditor : StringCollectionEditor
	{
		// Token: 0x06002081 RID: 8321 RVA: 0x0001EFDE File Offset: 0x0001D1DE
		public StringArrayEditor(Type type) : base(type)
		{
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x0001F154 File Offset: 0x0001D354
		protected override Type CreateCollectionItemType()
		{
			return base.CollectionType.GetElementType();
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x000C5914 File Offset: 0x000C3B14
		protected override object[] GetItems(object editValue)
		{
			Array array = editValue as Array;
			if (array == null)
			{
				return new object[0];
			}
			object[] array2 = new object[array.GetLength(0)];
			Array.Copy(array, array2, array2.Length);
			return array2;
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x000C594C File Offset: 0x000C3B4C
		protected override object SetItems(object editValue, object[] value)
		{
			if (editValue is Array || editValue == null)
			{
				Array array = Array.CreateInstance(base.CollectionItemType, value.Length);
				Array.Copy(value, array, value.Length);
				return array;
			}
			return editValue;
		}
	}
}
