using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020002FF RID: 767
	[ListBindable(false)]
	public class NumericUpDownAccelerationCollection : MarshalByRefObject, ICollection<NumericUpDownAcceleration>, IEnumerable<NumericUpDownAcceleration>, IEnumerable
	{
		// Token: 0x06002E9C RID: 11932 RVA: 0x000D8C9C File Offset: 0x000D6E9C
		public void Add(NumericUpDownAcceleration acceleration)
		{
			if (acceleration == null)
			{
				throw new ArgumentNullException("acceleration");
			}
			int num = 0;
			while (num < this.items.Count && acceleration.Seconds >= this.items[num].Seconds)
			{
				num++;
			}
			this.items.Insert(num, acceleration);
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x000D8CF3 File Offset: 0x000D6EF3
		public void Clear()
		{
			this.items.Clear();
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x000D8D00 File Offset: 0x000D6F00
		public bool Contains(NumericUpDownAcceleration acceleration)
		{
			return this.items.Contains(acceleration);
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x000D8D0E File Offset: 0x000D6F0E
		public void CopyTo(NumericUpDownAcceleration[] array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002EA0 RID: 11936 RVA: 0x000D8D1D File Offset: 0x000D6F1D
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x000D8D2A File Offset: 0x000D6F2A
		public bool Remove(NumericUpDownAcceleration acceleration)
		{
			return this.items.Remove(acceleration);
		}

		// Token: 0x06002EA3 RID: 11939 RVA: 0x000D8D38 File Offset: 0x000D6F38
		IEnumerator<NumericUpDownAcceleration> IEnumerable<NumericUpDownAcceleration>.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x000D8D4A File Offset: 0x000D6F4A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this.items).GetEnumerator();
		}

		// Token: 0x06002EA5 RID: 11941 RVA: 0x000D8D57 File Offset: 0x000D6F57
		public NumericUpDownAccelerationCollection()
		{
			this.items = new List<NumericUpDownAcceleration>();
		}

		// Token: 0x06002EA6 RID: 11942 RVA: 0x000D8D6C File Offset: 0x000D6F6C
		public void AddRange(params NumericUpDownAcceleration[] accelerations)
		{
			if (accelerations == null)
			{
				throw new ArgumentNullException("accelerations");
			}
			for (int i = 0; i < accelerations.Length; i++)
			{
				if (accelerations[i] == null)
				{
					throw new ArgumentNullException(SR.GetString("NumericUpDownAccelerationCollectionAtLeastOneEntryIsNull"));
				}
			}
			foreach (NumericUpDownAcceleration acceleration in accelerations)
			{
				this.Add(acceleration);
			}
		}

		// Token: 0x17000B40 RID: 2880
		public NumericUpDownAcceleration this[int index]
		{
			get
			{
				return this.items[index];
			}
		}

		// Token: 0x04001D40 RID: 7488
		private List<NumericUpDownAcceleration> items;
	}
}
