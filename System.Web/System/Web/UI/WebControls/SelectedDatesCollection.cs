using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004BF RID: 1215
	public sealed class SelectedDatesCollection : ICollection, IEnumerable
	{
		// Token: 0x06003C93 RID: 15507 RVA: 0x000C441F File Offset: 0x000C261F
		public SelectedDatesCollection(ArrayList dateList)
		{
			this.dateList = dateList;
		}

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06003C94 RID: 15508 RVA: 0x000C442E File Offset: 0x000C262E
		public int Count
		{
			get
			{
				return this.dateList.Count;
			}
		}

		// Token: 0x170011B1 RID: 4529
		public DateTime this[int index]
		{
			get
			{
				return (DateTime)this.dateList[index];
			}
		}

		// Token: 0x06003C96 RID: 15510 RVA: 0x000C4450 File Offset: 0x000C2650
		public void Add(DateTime date)
		{
			int index;
			if (!this.FindIndex(date.Date, out index))
			{
				this.dateList.Insert(index, date.Date);
			}
		}

		// Token: 0x06003C97 RID: 15511 RVA: 0x000C4486 File Offset: 0x000C2686
		public void Clear()
		{
			this.dateList.Clear();
		}

		// Token: 0x06003C98 RID: 15512 RVA: 0x000C4494 File Offset: 0x000C2694
		public bool Contains(DateTime date)
		{
			int num;
			return this.FindIndex(date.Date, out num);
		}

		// Token: 0x06003C99 RID: 15513 RVA: 0x000C44B0 File Offset: 0x000C26B0
		private bool FindIndex(DateTime date, out int index)
		{
			int count = this.Count;
			int i = 0;
			int num = count;
			while (i < num)
			{
				index = (i + num) / 2;
				if (date == this[index])
				{
					return true;
				}
				if (date < this[index])
				{
					num = index;
				}
				else
				{
					i = index + 1;
				}
			}
			index = i;
			return false;
		}

		// Token: 0x06003C9A RID: 15514 RVA: 0x000C4505 File Offset: 0x000C2705
		public IEnumerator GetEnumerator()
		{
			return this.dateList.GetEnumerator();
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x000C4514 File Offset: 0x000C2714
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x06003C9C RID: 15516 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06003C9D RID: 15517 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x06003C9E RID: 15518 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003C9F RID: 15519 RVA: 0x000C4544 File Offset: 0x000C2744
		public void Remove(DateTime date)
		{
			int index;
			if (this.FindIndex(date.Date, out index))
			{
				this.dateList.RemoveAt(index);
			}
		}

		// Token: 0x06003CA0 RID: 15520 RVA: 0x000C4570 File Offset: 0x000C2770
		public void SelectRange(DateTime fromDate, DateTime toDate)
		{
			this.dateList.Clear();
			if (fromDate <= toDate)
			{
				this.dateList.Add(fromDate);
				DateTime dateTime = fromDate;
				while (dateTime < toDate)
				{
					dateTime = dateTime.AddDays(1.0);
					this.dateList.Add(dateTime);
				}
			}
		}

		// Token: 0x0400238B RID: 9099
		private ArrayList dateList;
	}
}
