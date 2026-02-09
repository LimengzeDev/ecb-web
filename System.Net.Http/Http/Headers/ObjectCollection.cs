using System;
using System.Collections.ObjectModel;

namespace System.Net.Http.Headers
{
	// Token: 0x02000029 RID: 41
	internal class ObjectCollection<T> : Collection<T> where T : class
	{
		// Token: 0x0600026E RID: 622 RVA: 0x0000A2FB File Offset: 0x000084FB
		public ObjectCollection() : this(ObjectCollection<T>.defaultValidator)
		{
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000A308 File Offset: 0x00008508
		public ObjectCollection(Action<T> validator)
		{
			this.validator = validator;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000A317 File Offset: 0x00008517
		protected override void InsertItem(int index, T item)
		{
			if (this.validator != null)
			{
				this.validator(item);
			}
			base.InsertItem(index, item);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000A335 File Offset: 0x00008535
		protected override void SetItem(int index, T item)
		{
			if (this.validator != null)
			{
				this.validator(item);
			}
			base.SetItem(index, item);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000A353 File Offset: 0x00008553
		private static void CheckNotNull(T item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
		}

		// Token: 0x040000B3 RID: 179
		private static readonly Action<T> defaultValidator = new Action<T>(ObjectCollection<T>.CheckNotNull);

		// Token: 0x040000B4 RID: 180
		private Action<T> validator;
	}
}
