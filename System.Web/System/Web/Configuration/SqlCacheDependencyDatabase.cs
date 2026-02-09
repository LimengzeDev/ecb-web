using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000754 RID: 1876
	public sealed class SqlCacheDependencyDatabase : ConfigurationElement
	{
		// Token: 0x06005A7D RID: 23165 RVA: 0x0013B2A8 File Offset: 0x001394A8
		static SqlCacheDependencyDatabase()
		{
			SqlCacheDependencyDatabase._properties.Add(SqlCacheDependencyDatabase._propName);
			SqlCacheDependencyDatabase._properties.Add(SqlCacheDependencyDatabase._propConnectionStringName);
			SqlCacheDependencyDatabase._properties.Add(SqlCacheDependencyDatabase._propPollTime);
		}

		// Token: 0x06005A7E RID: 23166 RVA: 0x0013B377 File Offset: 0x00139577
		public SqlCacheDependencyDatabase(string name, string connectionStringName, int pollTime)
		{
			this.Name = name;
			this.ConnectionStringName = connectionStringName;
			this.PollTime = pollTime;
		}

		// Token: 0x06005A7F RID: 23167 RVA: 0x0013B394 File Offset: 0x00139594
		public SqlCacheDependencyDatabase(string name, string connectionStringName)
		{
			this.Name = name;
			this.ConnectionStringName = connectionStringName;
		}

		// Token: 0x06005A80 RID: 23168 RVA: 0x00117C72 File Offset: 0x00115E72
		internal SqlCacheDependencyDatabase()
		{
		}

		// Token: 0x17001A54 RID: 6740
		// (get) Token: 0x06005A81 RID: 23169 RVA: 0x0013B3AA File Offset: 0x001395AA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SqlCacheDependencyDatabase._properties;
			}
		}

		// Token: 0x17001A55 RID: 6741
		// (get) Token: 0x06005A82 RID: 23170 RVA: 0x0013B3B1 File Offset: 0x001395B1
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return SqlCacheDependencyDatabase.s_elemProperty;
			}
		}

		// Token: 0x06005A83 RID: 23171 RVA: 0x0013B3B8 File Offset: 0x001395B8
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("sqlCacheDependencyDatabase");
			}
			SqlCacheDependencyDatabase sqlCacheDependencyDatabase = (SqlCacheDependencyDatabase)value;
			if (sqlCacheDependencyDatabase.PollTime != 0 && sqlCacheDependencyDatabase.PollTime < 500)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_sql_cache_dep_polltime"), sqlCacheDependencyDatabase.ElementInformation.Properties["pollTime"].Source, sqlCacheDependencyDatabase.ElementInformation.Properties["pollTime"].LineNumber);
			}
		}

		// Token: 0x06005A84 RID: 23172 RVA: 0x0013B433 File Offset: 0x00139633
		internal void CheckDefaultPollTime(int value)
		{
			if (base.ElementInformation.Properties["pollTime"].ValueOrigin == PropertyValueOrigin.Default)
			{
				this.defaultPollTime = value;
			}
		}

		// Token: 0x17001A56 RID: 6742
		// (get) Token: 0x06005A85 RID: 23173 RVA: 0x0013B458 File Offset: 0x00139658
		// (set) Token: 0x06005A86 RID: 23174 RVA: 0x0013B46A File Offset: 0x0013966A
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[SqlCacheDependencyDatabase._propName];
			}
			set
			{
				base[SqlCacheDependencyDatabase._propName] = value;
			}
		}

		// Token: 0x17001A57 RID: 6743
		// (get) Token: 0x06005A87 RID: 23175 RVA: 0x0013B478 File Offset: 0x00139678
		// (set) Token: 0x06005A88 RID: 23176 RVA: 0x0013B48A File Offset: 0x0013968A
		[ConfigurationProperty("connectionStringName", IsRequired = true)]
		[StringValidator(MinLength = 1)]
		public string ConnectionStringName
		{
			get
			{
				return (string)base[SqlCacheDependencyDatabase._propConnectionStringName];
			}
			set
			{
				base[SqlCacheDependencyDatabase._propConnectionStringName] = value;
			}
		}

		// Token: 0x17001A58 RID: 6744
		// (get) Token: 0x06005A89 RID: 23177 RVA: 0x0013B498 File Offset: 0x00139698
		// (set) Token: 0x06005A8A RID: 23178 RVA: 0x0013B4CD File Offset: 0x001396CD
		[ConfigurationProperty("pollTime", DefaultValue = 60000)]
		public int PollTime
		{
			get
			{
				if (base.ElementInformation.Properties["pollTime"].ValueOrigin == PropertyValueOrigin.Default)
				{
					return this.defaultPollTime;
				}
				return (int)base[SqlCacheDependencyDatabase._propPollTime];
			}
			set
			{
				base[SqlCacheDependencyDatabase._propPollTime] = value;
			}
		}

		// Token: 0x04002FEF RID: 12271
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(SqlCacheDependencyDatabase), new ValidatorCallback(SqlCacheDependencyDatabase.Validate)));

		// Token: 0x04002FF0 RID: 12272
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002FF1 RID: 12273
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002FF2 RID: 12274
		private static readonly ConfigurationProperty _propConnectionStringName = new ConfigurationProperty("connectionStringName", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04002FF3 RID: 12275
		private static readonly ConfigurationProperty _propPollTime = new ConfigurationProperty("pollTime", typeof(int), 60000, ConfigurationPropertyOptions.None);

		// Token: 0x04002FF4 RID: 12276
		private int defaultPollTime;
	}
}
