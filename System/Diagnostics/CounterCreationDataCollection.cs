using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x020004BF RID: 1215
	[Serializable]
	public class CounterCreationDataCollection : CollectionBase
	{
		// Token: 0x06002D62 RID: 11618 RVA: 0x000CC1D3 File Offset: 0x000CA3D3
		public CounterCreationDataCollection()
		{
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x000CC1DB File Offset: 0x000CA3DB
		public CounterCreationDataCollection(CounterCreationDataCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x000CC1EA File Offset: 0x000CA3EA
		public CounterCreationDataCollection(CounterCreationData[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000AF2 RID: 2802
		public CounterCreationData this[int index]
		{
			get
			{
				return (CounterCreationData)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x000CC21B File Offset: 0x000CA41B
		public int Add(CounterCreationData value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x000CC22C File Offset: 0x000CA42C
		public void AddRange(CounterCreationData[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x000CC260 File Offset: 0x000CA460
		public void AddRange(CounterCreationDataCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06002D6A RID: 11626 RVA: 0x000CC29C File Offset: 0x000CA49C
		public bool Contains(CounterCreationData value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06002D6B RID: 11627 RVA: 0x000CC2AA File Offset: 0x000CA4AA
		public void CopyTo(CounterCreationData[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06002D6C RID: 11628 RVA: 0x000CC2B9 File Offset: 0x000CA4B9
		public int IndexOf(CounterCreationData value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06002D6D RID: 11629 RVA: 0x000CC2C7 File Offset: 0x000CA4C7
		public void Insert(int index, CounterCreationData value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06002D6E RID: 11630 RVA: 0x000CC2D6 File Offset: 0x000CA4D6
		public virtual void Remove(CounterCreationData value)
		{
			base.List.Remove(value);
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x000CC2E4 File Offset: 0x000CA4E4
		protected override void OnValidate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is CounterCreationData))
			{
				throw new ArgumentException(SR.GetString("MustAddCounterCreationData"));
			}
		}
	}
}
