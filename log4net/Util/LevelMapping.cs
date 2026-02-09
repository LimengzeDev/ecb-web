using System;
using System.Collections;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000EA RID: 234
	public sealed class LevelMapping : IOptionHandler
	{
		// Token: 0x06000717 RID: 1815 RVA: 0x0001C3F8 File Offset: 0x0001B3F8
		public void Add(LevelMappingEntry entry)
		{
			if (this.m_entriesMap.ContainsKey(entry.Level))
			{
				this.m_entriesMap.Remove(entry.Level);
			}
			this.m_entriesMap.Add(entry.Level, entry);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0001C448 File Offset: 0x0001B448
		public LevelMappingEntry Lookup(Level level)
		{
			if (this.m_entries != null)
			{
				foreach (LevelMappingEntry levelMappingEntry in this.m_entries)
				{
					if (level >= levelMappingEntry.Level)
					{
						return levelMappingEntry;
					}
				}
			}
			return null;
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0001C4A8 File Offset: 0x0001B4A8
		public void ActivateOptions()
		{
			Level[] array = new Level[this.m_entriesMap.Count];
			LevelMappingEntry[] array2 = new LevelMappingEntry[this.m_entriesMap.Count];
			this.m_entriesMap.Keys.CopyTo(array, 0);
			this.m_entriesMap.Values.CopyTo(array2, 0);
			Array.Sort<Level, LevelMappingEntry>(array, array2, 0, array.Length, null);
			Array.Reverse(array2, 0, array2.Length);
			foreach (LevelMappingEntry levelMappingEntry in array2)
			{
				levelMappingEntry.ActivateOptions();
			}
			this.m_entries = array2;
		}

		// Token: 0x040002A6 RID: 678
		private Hashtable m_entriesMap = new Hashtable();

		// Token: 0x040002A7 RID: 679
		private LevelMappingEntry[] m_entries = null;
	}
}
