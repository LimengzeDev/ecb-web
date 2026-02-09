using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005AF RID: 1455
	public sealed class WebPartTransformerCollection : CollectionBase
	{
		// Token: 0x1700159E RID: 5534
		// (get) Token: 0x060049A2 RID: 18850 RVA: 0x000F4BE9 File Offset: 0x000F2DE9
		public bool IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
		}

		// Token: 0x1700159F RID: 5535
		public WebPartTransformer this[int index]
		{
			get
			{
				return (WebPartTransformer)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060049A5 RID: 18853 RVA: 0x0001722B File Offset: 0x0001542B
		public int Add(WebPartTransformer transformer)
		{
			return base.List.Add(transformer);
		}

		// Token: 0x060049A6 RID: 18854 RVA: 0x000F4C04 File Offset: 0x000F2E04
		private void CheckReadOnly()
		{
			if (this._readOnly)
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerCollection_ReadOnly"));
			}
		}

		// Token: 0x060049A7 RID: 18855 RVA: 0x000172D4 File Offset: 0x000154D4
		public bool Contains(WebPartTransformer transformer)
		{
			return base.List.Contains(transformer);
		}

		// Token: 0x060049A8 RID: 18856 RVA: 0x000172E2 File Offset: 0x000154E2
		public void CopyTo(WebPartTransformer[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060049A9 RID: 18857 RVA: 0x000172F1 File Offset: 0x000154F1
		public int IndexOf(WebPartTransformer transformer)
		{
			return base.List.IndexOf(transformer);
		}

		// Token: 0x060049AA RID: 18858 RVA: 0x000172FF File Offset: 0x000154FF
		public void Insert(int index, WebPartTransformer transformer)
		{
			base.List.Insert(index, transformer);
		}

		// Token: 0x060049AB RID: 18859 RVA: 0x000F4C1E File Offset: 0x000F2E1E
		protected override void OnClear()
		{
			this.CheckReadOnly();
			base.OnClear();
		}

		// Token: 0x060049AC RID: 18860 RVA: 0x000F4C2C File Offset: 0x000F2E2C
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			if (base.List.Count > 0)
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerCollection_NotEmpty"));
			}
			base.OnInsert(index, value);
		}

		// Token: 0x060049AD RID: 18861 RVA: 0x000F4C5A File Offset: 0x000F2E5A
		protected override void OnRemove(int index, object value)
		{
			this.CheckReadOnly();
			base.OnRemove(index, value);
		}

		// Token: 0x060049AE RID: 18862 RVA: 0x000F4C6A File Offset: 0x000F2E6A
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.CheckReadOnly();
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x060049AF RID: 18863 RVA: 0x000F4C7C File Offset: 0x000F2E7C
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.GetString("Collection_CantAddNull"));
			}
			if (!(value is WebPartTransformer))
			{
				throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
				{
					"WebPartTransformer"
				}), "value");
			}
		}

		// Token: 0x060049B0 RID: 18864 RVA: 0x0001730E File Offset: 0x0001550E
		public void Remove(WebPartTransformer transformer)
		{
			base.List.Remove(transformer);
		}

		// Token: 0x060049B1 RID: 18865 RVA: 0x000F4CD3 File Offset: 0x000F2ED3
		internal void SetReadOnly()
		{
			this._readOnly = true;
		}

		// Token: 0x040027B1 RID: 10161
		private bool _readOnly;
	}
}
