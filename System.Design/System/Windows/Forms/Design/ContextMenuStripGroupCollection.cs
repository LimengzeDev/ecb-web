using System;
using System.Collections;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002AD RID: 685
	internal class ContextMenuStripGroupCollection : DictionaryBase
	{
		// Token: 0x170005DD RID: 1501
		public ContextMenuStripGroup this[string key]
		{
			get
			{
				if (!base.InnerHashtable.ContainsKey(key))
				{
					base.InnerHashtable[key] = new ContextMenuStripGroup(key);
				}
				return base.InnerHashtable[key] as ContextMenuStripGroup;
			}
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x0009C423 File Offset: 0x0009A623
		public bool ContainsKey(string key)
		{
			return base.InnerHashtable.ContainsKey(key);
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x0009C431 File Offset: 0x0009A631
		protected override void OnInsert(object key, object value)
		{
			if (!(value is ContextMenuStripGroup))
			{
				throw new NotSupportedException();
			}
			base.OnInsert(key, value);
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0009C449 File Offset: 0x0009A649
		protected override void OnSet(object key, object oldValue, object newValue)
		{
			if (!(newValue is ContextMenuStripGroup))
			{
				throw new NotSupportedException();
			}
			base.OnSet(key, oldValue, newValue);
		}
	}
}
