using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000570 RID: 1392
	public sealed class TransformerTypeCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060046B1 RID: 18097 RVA: 0x000DCD7E File Offset: 0x000DAF7E
		public TransformerTypeCollection()
		{
		}

		// Token: 0x060046B2 RID: 18098 RVA: 0x000E9C11 File Offset: 0x000E7E11
		public TransformerTypeCollection(ICollection transformerTypes)
		{
			this.Initialize(null, transformerTypes);
		}

		// Token: 0x060046B3 RID: 18099 RVA: 0x000E9C21 File Offset: 0x000E7E21
		public TransformerTypeCollection(TransformerTypeCollection existingTransformerTypes, ICollection transformerTypes)
		{
			this.Initialize(existingTransformerTypes, transformerTypes);
		}

		// Token: 0x060046B4 RID: 18100 RVA: 0x000E9C31 File Offset: 0x000E7E31
		internal int Add(Type value)
		{
			if (!value.IsSubclassOf(typeof(WebPartTransformer)))
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerAttribute_NotTransformer", new object[]
				{
					value.Name
				}));
			}
			return base.InnerList.Add(value);
		}

		// Token: 0x060046B5 RID: 18101 RVA: 0x000E9C70 File Offset: 0x000E7E70
		private void Initialize(TransformerTypeCollection existingTransformerTypes, ICollection transformerTypes)
		{
			if (existingTransformerTypes != null)
			{
				foreach (object obj in existingTransformerTypes)
				{
					Type value = (Type)obj;
					base.InnerList.Add(value);
				}
			}
			if (transformerTypes != null)
			{
				foreach (object obj2 in transformerTypes)
				{
					if (obj2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "transformerTypes");
					}
					if (!(obj2 is Type))
					{
						throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[]
						{
							"Type"
						}), "transformerTypes");
					}
					if (!((Type)obj2).IsSubclassOf(typeof(WebPartTransformer)))
					{
						throw new ArgumentException(SR.GetString("WebPartTransformerAttribute_NotTransformer", new object[]
						{
							((Type)obj2).Name
						}), "transformerTypes");
					}
					base.InnerList.Add(obj2);
				}
			}
		}

		// Token: 0x060046B6 RID: 18102 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public bool Contains(Type value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x060046B7 RID: 18103 RVA: 0x00043BCA File Offset: 0x00041DCA
		public int IndexOf(Type value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x170014CA RID: 5322
		public Type this[int index]
		{
			get
			{
				return (Type)base.InnerList[index];
			}
		}

		// Token: 0x060046B9 RID: 18105 RVA: 0x000DCE32 File Offset: 0x000DB032
		public void CopyTo(Type[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x040026B7 RID: 9911
		public static readonly TransformerTypeCollection Empty = new TransformerTypeCollection();
	}
}
