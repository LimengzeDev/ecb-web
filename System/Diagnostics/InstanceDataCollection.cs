using System;
using System.Collections;
using System.Globalization;

namespace System.Diagnostics
{
	// Token: 0x020004D8 RID: 1240
	public class InstanceDataCollection : DictionaryBase
	{
		// Token: 0x06002ED5 RID: 11989 RVA: 0x000D245C File Offset: 0x000D065C
		[Obsolete("This constructor has been deprecated.  Please use System.Diagnostics.InstanceDataCollectionCollection.get_Item to get an instance of this collection instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		public InstanceDataCollection(string counterName)
		{
			if (counterName == null)
			{
				throw new ArgumentNullException("counterName");
			}
			this.counterName = counterName;
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06002ED6 RID: 11990 RVA: 0x000D2479 File Offset: 0x000D0679
		public string CounterName
		{
			get
			{
				return this.counterName;
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06002ED7 RID: 11991 RVA: 0x000D2481 File Offset: 0x000D0681
		public ICollection Keys
		{
			get
			{
				return base.Dictionary.Keys;
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x000D248E File Offset: 0x000D068E
		public ICollection Values
		{
			get
			{
				return base.Dictionary.Values;
			}
		}

		// Token: 0x17000B64 RID: 2916
		public InstanceData this[string instanceName]
		{
			get
			{
				if (instanceName == null)
				{
					throw new ArgumentNullException("instanceName");
				}
				if (instanceName.Length == 0)
				{
					instanceName = "systemdiagnosticsperfcounterlibsingleinstance";
				}
				object key = instanceName.ToLower(CultureInfo.InvariantCulture);
				return (InstanceData)base.Dictionary[key];
			}
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x000D24E4 File Offset: 0x000D06E4
		internal void Add(string instanceName, InstanceData value)
		{
			object key = instanceName.ToLower(CultureInfo.InvariantCulture);
			base.Dictionary.Add(key, value);
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x000D250C File Offset: 0x000D070C
		public bool Contains(string instanceName)
		{
			if (instanceName == null)
			{
				throw new ArgumentNullException("instanceName");
			}
			object key = instanceName.ToLower(CultureInfo.InvariantCulture);
			return base.Dictionary.Contains(key);
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x000D253F File Offset: 0x000D073F
		public void CopyTo(InstanceData[] instances, int index)
		{
			base.Dictionary.Values.CopyTo(instances, index);
		}

		// Token: 0x04002782 RID: 10114
		private string counterName;
	}
}
