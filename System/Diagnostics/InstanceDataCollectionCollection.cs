using System;
using System.Collections;
using System.Globalization;

namespace System.Diagnostics
{
	// Token: 0x020004D9 RID: 1241
	public class InstanceDataCollectionCollection : DictionaryBase
	{
		// Token: 0x06002EDD RID: 11997 RVA: 0x000D2553 File Offset: 0x000D0753
		[Obsolete("This constructor has been deprecated.  Please use System.Diagnostics.PerformanceCounterCategory.ReadCategory() to get an instance of this collection instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		public InstanceDataCollectionCollection()
		{
		}

		// Token: 0x17000B65 RID: 2917
		public InstanceDataCollection this[string counterName]
		{
			get
			{
				if (counterName == null)
				{
					throw new ArgumentNullException("counterName");
				}
				object key = counterName.ToLower(CultureInfo.InvariantCulture);
				return (InstanceDataCollection)base.Dictionary[key];
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06002EDF RID: 11999 RVA: 0x000D2594 File Offset: 0x000D0794
		public ICollection Keys
		{
			get
			{
				return base.Dictionary.Keys;
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06002EE0 RID: 12000 RVA: 0x000D25A1 File Offset: 0x000D07A1
		public ICollection Values
		{
			get
			{
				return base.Dictionary.Values;
			}
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x000D25B0 File Offset: 0x000D07B0
		internal void Add(string counterName, InstanceDataCollection value)
		{
			object key = counterName.ToLower(CultureInfo.InvariantCulture);
			base.Dictionary.Add(key, value);
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x000D25D8 File Offset: 0x000D07D8
		public bool Contains(string counterName)
		{
			if (counterName == null)
			{
				throw new ArgumentNullException("counterName");
			}
			object key = counterName.ToLower(CultureInfo.InvariantCulture);
			return base.Dictionary.Contains(key);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x000D260B File Offset: 0x000D080B
		public void CopyTo(InstanceDataCollection[] counters, int index)
		{
			base.Dictionary.Values.CopyTo(counters, index);
		}
	}
}
