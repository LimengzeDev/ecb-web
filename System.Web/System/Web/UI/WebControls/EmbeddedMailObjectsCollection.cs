using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003F0 RID: 1008
	[Editor("System.Web.UI.Design.WebControls.EmbeddedMailObjectCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class EmbeddedMailObjectsCollection : CollectionBase
	{
		// Token: 0x17000E0E RID: 3598
		public EmbeddedMailObject this[int index]
		{
			get
			{
				return (EmbeddedMailObject)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x0001722B File Offset: 0x0001542B
		public int Add(EmbeddedMailObject value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x000172D4 File Offset: 0x000154D4
		public bool Contains(EmbeddedMailObject value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x000172E2 File Offset: 0x000154E2
		public void CopyTo(EmbeddedMailObject[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x000172F1 File Offset: 0x000154F1
		public int IndexOf(EmbeddedMailObject value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x000172FF File Offset: 0x000154FF
		public void Insert(int index, EmbeddedMailObject value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x0009EABC File Offset: 0x0009CCBC
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.GetString("Collection_CantAddNull"));
			}
			if (!(value is EmbeddedMailObject))
			{
				throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
				{
					"EmbeddedMailObject"
				}), "value");
			}
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x0001730E File Offset: 0x0001550E
		public void Remove(EmbeddedMailObject value)
		{
			base.List.Remove(value);
		}
	}
}
