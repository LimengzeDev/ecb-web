using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000755 RID: 1877
	[ConfigurationCollection(typeof(SqlCacheDependencyDatabase))]
	public sealed class SqlCacheDependencyDatabaseCollection : ConfigurationElementCollection
	{
		// Token: 0x17001A59 RID: 6745
		// (get) Token: 0x06005A8D RID: 23181 RVA: 0x001248C1 File Offset: 0x00122AC1
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		// Token: 0x17001A5A RID: 6746
		public SqlCacheDependencyDatabase this[string name]
		{
			get
			{
				return (SqlCacheDependencyDatabase)base.BaseGet(name);
			}
		}

		// Token: 0x17001A5B RID: 6747
		public SqlCacheDependencyDatabase this[int index]
		{
			get
			{
				return (SqlCacheDependencyDatabase)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x06005A91 RID: 23185 RVA: 0x0013B508 File Offset: 0x00139708
		protected override ConfigurationElement CreateNewElement()
		{
			return new SqlCacheDependencyDatabase();
		}

		// Token: 0x06005A92 RID: 23186 RVA: 0x0013B50F File Offset: 0x0013970F
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SqlCacheDependencyDatabase)element).Name;
		}

		// Token: 0x06005A93 RID: 23187 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(SqlCacheDependencyDatabase name)
		{
			this.BaseAdd(name);
		}

		// Token: 0x06005A94 RID: 23188 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005A95 RID: 23189 RVA: 0x0013B4FA File Offset: 0x001396FA
		public SqlCacheDependencyDatabase Get(int index)
		{
			return (SqlCacheDependencyDatabase)base.BaseGet(index);
		}

		// Token: 0x06005A96 RID: 23190 RVA: 0x0013B4EC File Offset: 0x001396EC
		public SqlCacheDependencyDatabase Get(string name)
		{
			return (SqlCacheDependencyDatabase)base.BaseGet(name);
		}

		// Token: 0x06005A97 RID: 23191 RVA: 0x001248CE File Offset: 0x00122ACE
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		// Token: 0x06005A98 RID: 23192 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06005A99 RID: 23193 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005A9A RID: 23194 RVA: 0x001269FA File Offset: 0x00124BFA
		public void Set(SqlCacheDependencyDatabase user)
		{
			base.BaseAdd(user, false);
		}

		// Token: 0x04002FF5 RID: 12277
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
