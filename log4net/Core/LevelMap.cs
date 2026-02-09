using System;
using System.Collections;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000069 RID: 105
	public sealed class LevelMap
	{
		// Token: 0x06000366 RID: 870 RVA: 0x0000ED6C File Offset: 0x0000DD6C
		public void Clear()
		{
			this.m_mapName2Level.Clear();
		}

		// Token: 0x170000C8 RID: 200
		public Level this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				Level result;
				lock (this)
				{
					result = (Level)this.m_mapName2Level[name];
				}
				return result;
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000EDE8 File Offset: 0x0000DDE8
		public void Add(string name, int value)
		{
			this.Add(name, value, null);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000EDF8 File Offset: 0x0000DDF8
		public void Add(string name, int value, string displayName)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("name", name, "Parameter: name, Value: [" + name + "] out of range. Level name must not be empty");
			}
			if (displayName == null || displayName.Length == 0)
			{
				displayName = name;
			}
			this.Add(new Level(value, name, displayName));
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000EE78 File Offset: 0x0000DE78
		public void Add(Level level)
		{
			if (level == null)
			{
				throw new ArgumentNullException("level");
			}
			lock (this)
			{
				this.m_mapName2Level[level.Name] = level;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000EEE8 File Offset: 0x0000DEE8
		public LevelCollection AllLevels
		{
			get
			{
				LevelCollection result;
				lock (this)
				{
					result = new LevelCollection(this.m_mapName2Level.Values);
				}
				return result;
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000EF3C File Offset: 0x0000DF3C
		public Level LookupWithDefault(Level defaultLevel)
		{
			if (defaultLevel == null)
			{
				throw new ArgumentNullException("defaultLevel");
			}
			Level result;
			lock (this)
			{
				Level level = (Level)this.m_mapName2Level[defaultLevel.Name];
				if (level == null)
				{
					this.m_mapName2Level[defaultLevel.Name] = defaultLevel;
					result = defaultLevel;
				}
				else
				{
					result = level;
				}
			}
			return result;
		}

		// Token: 0x0400018D RID: 397
		private Hashtable m_mapName2Level = SystemInfo.CreateCaseInsensitiveHashtable();
	}
}
