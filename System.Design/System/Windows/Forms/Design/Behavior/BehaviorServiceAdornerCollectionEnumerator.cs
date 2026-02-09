using System;
using System.Collections;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000371 RID: 881
	public class BehaviorServiceAdornerCollectionEnumerator : IEnumerator
	{
		// Token: 0x06002412 RID: 9234 RVA: 0x000E05FC File Offset: 0x000DE7FC
		public BehaviorServiceAdornerCollectionEnumerator(BehaviorServiceAdornerCollection mappings)
		{
			this.temp = mappings;
			this.baseEnumerator = this.temp.GetEnumerator();
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06002413 RID: 9235 RVA: 0x000E061C File Offset: 0x000DE81C
		public Adorner Current
		{
			get
			{
				return (Adorner)this.baseEnumerator.Current;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06002414 RID: 9236 RVA: 0x000E062E File Offset: 0x000DE82E
		object IEnumerator.Current
		{
			get
			{
				return this.baseEnumerator.Current;
			}
		}

		// Token: 0x06002415 RID: 9237 RVA: 0x000E063B File Offset: 0x000DE83B
		public bool MoveNext()
		{
			return this.baseEnumerator.MoveNext();
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x000E063B File Offset: 0x000DE83B
		bool IEnumerator.MoveNext()
		{
			return this.baseEnumerator.MoveNext();
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x000E0648 File Offset: 0x000DE848
		public void Reset()
		{
			this.baseEnumerator.Reset();
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x000E0648 File Offset: 0x000DE848
		void IEnumerator.Reset()
		{
			this.baseEnumerator.Reset();
		}

		// Token: 0x04001A4A RID: 6730
		private IEnumerator baseEnumerator;

		// Token: 0x04001A4B RID: 6731
		private IEnumerable temp;
	}
}
