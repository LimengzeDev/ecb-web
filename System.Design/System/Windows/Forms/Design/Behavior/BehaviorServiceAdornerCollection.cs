using System;
using System.Collections;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000370 RID: 880
	public sealed class BehaviorServiceAdornerCollection : CollectionBase
	{
		// Token: 0x06002404 RID: 9220 RVA: 0x000E0546 File Offset: 0x000DE746
		public BehaviorServiceAdornerCollection(BehaviorService behaviorService)
		{
			this.behaviorService = behaviorService;
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x000E0555 File Offset: 0x000DE755
		public BehaviorServiceAdornerCollection(BehaviorServiceAdornerCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06002406 RID: 9222 RVA: 0x000E0564 File Offset: 0x000DE764
		public BehaviorServiceAdornerCollection(Adorner[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x170007A1 RID: 1953
		public Adorner this[int index]
		{
			get
			{
				return (Adorner)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x000E0586 File Offset: 0x000DE786
		public int Add(Adorner value)
		{
			value.BehaviorService = this.behaviorService;
			return base.List.Add(value);
		}

		// Token: 0x0600240A RID: 9226 RVA: 0x000E05A0 File Offset: 0x000DE7A0
		public void AddRange(Adorner[] value)
		{
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x000E05C8 File Offset: 0x000DE7C8
		public void AddRange(BehaviorServiceAdornerCollection value)
		{
			for (int i = 0; i < value.Count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x00057A25 File Offset: 0x00055C25
		public bool Contains(Adorner value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x00057A41 File Offset: 0x00055C41
		public void CopyTo(Adorner[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0600240E RID: 9230 RVA: 0x00057A17 File Offset: 0x00055C17
		public int IndexOf(Adorner value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x0600240F RID: 9231 RVA: 0x00057A08 File Offset: 0x00055C08
		public void Insert(int index, Adorner value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x000E05F4 File Offset: 0x000DE7F4
		public new BehaviorServiceAdornerCollectionEnumerator GetEnumerator()
		{
			return new BehaviorServiceAdornerCollectionEnumerator(this);
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x00057A33 File Offset: 0x00055C33
		public void Remove(Adorner value)
		{
			base.List.Remove(value);
		}

		// Token: 0x04001A49 RID: 6729
		private BehaviorService behaviorService;
	}
}
