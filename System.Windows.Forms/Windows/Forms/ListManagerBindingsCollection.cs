using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020002C2 RID: 706
	[DefaultEvent("CollectionChanged")]
	internal class ListManagerBindingsCollection : BindingsCollection
	{
		// Token: 0x06002969 RID: 10601 RVA: 0x000C0DB8 File Offset: 0x000BEFB8
		internal ListManagerBindingsCollection(BindingManagerBase bindingManagerBase)
		{
			this.bindingManagerBase = bindingManagerBase;
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x000C0DC8 File Offset: 0x000BEFC8
		protected override void AddCore(Binding dataBinding)
		{
			if (dataBinding == null)
			{
				throw new ArgumentNullException("dataBinding");
			}
			if (dataBinding.BindingManagerBase == this.bindingManagerBase)
			{
				throw new ArgumentException(SR.GetString("BindingsCollectionAdd1"), "dataBinding");
			}
			if (dataBinding.BindingManagerBase != null)
			{
				throw new ArgumentException(SR.GetString("BindingsCollectionAdd2"), "dataBinding");
			}
			dataBinding.SetListManager(this.bindingManagerBase);
			base.AddCore(dataBinding);
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x000C0E38 File Offset: 0x000BF038
		protected override void ClearCore()
		{
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				Binding binding = base[i];
				binding.SetListManager(null);
			}
			base.ClearCore();
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x000C0E6D File Offset: 0x000BF06D
		protected override void RemoveCore(Binding dataBinding)
		{
			if (dataBinding.BindingManagerBase != this.bindingManagerBase)
			{
				throw new ArgumentException(SR.GetString("BindingsCollectionForeign"));
			}
			dataBinding.SetListManager(null);
			base.RemoveCore(dataBinding);
		}

		// Token: 0x040011E0 RID: 4576
		private BindingManagerBase bindingManagerBase;
	}
}
