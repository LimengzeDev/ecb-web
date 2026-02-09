using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000756 RID: 1878
	public sealed class SqlCacheDependencySection : ConfigurationSection
	{
		// Token: 0x06005A9B RID: 23195 RVA: 0x0013B51C File Offset: 0x0013971C
		static SqlCacheDependencySection()
		{
			SqlCacheDependencySection._properties.Add(SqlCacheDependencySection._propEnabled);
			SqlCacheDependencySection._properties.Add(SqlCacheDependencySection._propPollTime);
			SqlCacheDependencySection._properties.Add(SqlCacheDependencySection._propDatabases);
		}

		// Token: 0x17001A5C RID: 6748
		// (get) Token: 0x06005A9D RID: 23197 RVA: 0x0013B5E4 File Offset: 0x001397E4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SqlCacheDependencySection._properties;
			}
		}

		// Token: 0x17001A5D RID: 6749
		// (get) Token: 0x06005A9E RID: 23198 RVA: 0x0013B5EB File Offset: 0x001397EB
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return SqlCacheDependencySection.s_elemProperty;
			}
		}

		// Token: 0x06005A9F RID: 23199 RVA: 0x0013B5F4 File Offset: 0x001397F4
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("sqlCacheDependency");
			}
			SqlCacheDependencySection sqlCacheDependencySection = (SqlCacheDependencySection)value;
			int pollTime = sqlCacheDependencySection.PollTime;
			if (pollTime != 0 && pollTime < 500)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_sql_cache_dep_polltime"), sqlCacheDependencySection.ElementInformation.Properties["pollTime"].Source, sqlCacheDependencySection.ElementInformation.Properties["pollTime"].LineNumber);
			}
		}

		// Token: 0x06005AA0 RID: 23200 RVA: 0x0013B66C File Offset: 0x0013986C
		protected override void PostDeserialize()
		{
			int pollTime = this.PollTime;
			foreach (object obj in this.Databases)
			{
				SqlCacheDependencyDatabase sqlCacheDependencyDatabase = (SqlCacheDependencyDatabase)obj;
				sqlCacheDependencyDatabase.CheckDefaultPollTime(pollTime);
			}
		}

		// Token: 0x17001A5E RID: 6750
		// (get) Token: 0x06005AA1 RID: 23201 RVA: 0x0013B6CC File Offset: 0x001398CC
		// (set) Token: 0x06005AA2 RID: 23202 RVA: 0x0013B6DE File Offset: 0x001398DE
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool Enabled
		{
			get
			{
				return (bool)base[SqlCacheDependencySection._propEnabled];
			}
			set
			{
				base[SqlCacheDependencySection._propEnabled] = value;
			}
		}

		// Token: 0x17001A5F RID: 6751
		// (get) Token: 0x06005AA3 RID: 23203 RVA: 0x0013B6F1 File Offset: 0x001398F1
		// (set) Token: 0x06005AA4 RID: 23204 RVA: 0x0013B703 File Offset: 0x00139903
		[ConfigurationProperty("pollTime", DefaultValue = 60000)]
		public int PollTime
		{
			get
			{
				return (int)base[SqlCacheDependencySection._propPollTime];
			}
			set
			{
				base[SqlCacheDependencySection._propPollTime] = value;
			}
		}

		// Token: 0x17001A60 RID: 6752
		// (get) Token: 0x06005AA5 RID: 23205 RVA: 0x0013B716 File Offset: 0x00139916
		[ConfigurationProperty("databases")]
		public SqlCacheDependencyDatabaseCollection Databases
		{
			get
			{
				return (SqlCacheDependencyDatabaseCollection)base[SqlCacheDependencySection._propDatabases];
			}
		}

		// Token: 0x04002FF6 RID: 12278
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(SqlCacheDependencySection), new ValidatorCallback(SqlCacheDependencySection.Validate)));

		// Token: 0x04002FF7 RID: 12279
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002FF8 RID: 12280
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002FF9 RID: 12281
		private static readonly ConfigurationProperty _propPollTime = new ConfigurationProperty("pollTime", typeof(int), 60000, ConfigurationPropertyOptions.None);

		// Token: 0x04002FFA RID: 12282
		private static readonly ConfigurationProperty _propDatabases = new ConfigurationProperty("databases", typeof(SqlCacheDependencyDatabaseCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
