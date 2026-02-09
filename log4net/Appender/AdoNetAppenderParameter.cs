using System;
using System.Data;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x02000008 RID: 8
	public class AdoNetAppenderParameter
	{
		// Token: 0x0600005A RID: 90 RVA: 0x0000375D File Offset: 0x0000275D
		public AdoNetAppenderParameter()
		{
			this.m_precision = 0;
			this.m_scale = 0;
			this.m_size = 0;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003784 File Offset: 0x00002784
		// (set) Token: 0x0600005C RID: 92 RVA: 0x0000379C File Offset: 0x0000279C
		public string ParameterName
		{
			get
			{
				return this.m_parameterName;
			}
			set
			{
				this.m_parameterName = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000037A8 File Offset: 0x000027A8
		// (set) Token: 0x0600005E RID: 94 RVA: 0x000037C0 File Offset: 0x000027C0
		public DbType DbType
		{
			get
			{
				return this.m_dbType;
			}
			set
			{
				this.m_dbType = value;
				this.m_inferType = false;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000037D4 File Offset: 0x000027D4
		// (set) Token: 0x06000060 RID: 96 RVA: 0x000037EC File Offset: 0x000027EC
		public byte Precision
		{
			get
			{
				return this.m_precision;
			}
			set
			{
				this.m_precision = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000037F8 File Offset: 0x000027F8
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00003810 File Offset: 0x00002810
		public byte Scale
		{
			get
			{
				return this.m_scale;
			}
			set
			{
				this.m_scale = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000381C File Offset: 0x0000281C
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00003834 File Offset: 0x00002834
		public int Size
		{
			get
			{
				return this.m_size;
			}
			set
			{
				this.m_size = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003840 File Offset: 0x00002840
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00003858 File Offset: 0x00002858
		public IRawLayout Layout
		{
			get
			{
				return this.m_layout;
			}
			set
			{
				this.m_layout = value;
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003864 File Offset: 0x00002864
		public virtual void Prepare(IDbCommand command)
		{
			IDbDataParameter dbDataParameter = command.CreateParameter();
			dbDataParameter.ParameterName = this.m_parameterName;
			if (!this.m_inferType)
			{
				dbDataParameter.DbType = this.m_dbType;
			}
			if (this.m_precision != 0)
			{
				dbDataParameter.Precision = this.m_precision;
			}
			if (this.m_scale != 0)
			{
				dbDataParameter.Scale = this.m_scale;
			}
			if (this.m_size != 0)
			{
				dbDataParameter.Size = this.m_size;
			}
			command.Parameters.Add(dbDataParameter);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003900 File Offset: 0x00002900
		public virtual void FormatValue(IDbCommand command, LoggingEvent loggingEvent)
		{
			IDbDataParameter dbDataParameter = (IDbDataParameter)command.Parameters[this.m_parameterName];
			object obj = this.Layout.Format(loggingEvent);
			if (obj == null)
			{
				obj = DBNull.Value;
			}
			dbDataParameter.Value = obj;
		}

		// Token: 0x04000023 RID: 35
		private string m_parameterName;

		// Token: 0x04000024 RID: 36
		private DbType m_dbType;

		// Token: 0x04000025 RID: 37
		private bool m_inferType = true;

		// Token: 0x04000026 RID: 38
		private byte m_precision;

		// Token: 0x04000027 RID: 39
		private byte m_scale;

		// Token: 0x04000028 RID: 40
		private int m_size;

		// Token: 0x04000029 RID: 41
		private IRawLayout m_layout;
	}
}
