using System;

namespace System.Diagnostics
{
	// Token: 0x020004D4 RID: 1236
	public class EventSourceCreationData
	{
		// Token: 0x06002E96 RID: 11926 RVA: 0x000D1A86 File Offset: 0x000CFC86
		private EventSourceCreationData()
		{
		}

		// Token: 0x06002E97 RID: 11927 RVA: 0x000D1AA4 File Offset: 0x000CFCA4
		public EventSourceCreationData(string source, string logName)
		{
			this._source = source;
			this._logName = logName;
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x000D1AD0 File Offset: 0x000CFCD0
		internal EventSourceCreationData(string source, string logName, string machineName)
		{
			this._source = source;
			this._logName = logName;
			this._machineName = machineName;
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x000D1B04 File Offset: 0x000CFD04
		private EventSourceCreationData(string source, string logName, string machineName, string messageResourceFile, string parameterResourceFile, string categoryResourceFile, short categoryCount)
		{
			this._source = source;
			this._logName = logName;
			this._machineName = machineName;
			this._messageResourceFile = messageResourceFile;
			this._parameterResourceFile = parameterResourceFile;
			this._categoryResourceFile = categoryResourceFile;
			this.CategoryCount = (int)categoryCount;
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002E9A RID: 11930 RVA: 0x000D1B62 File Offset: 0x000CFD62
		// (set) Token: 0x06002E9B RID: 11931 RVA: 0x000D1B6A File Offset: 0x000CFD6A
		public string LogName
		{
			get
			{
				return this._logName;
			}
			set
			{
				this._logName = value;
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002E9C RID: 11932 RVA: 0x000D1B73 File Offset: 0x000CFD73
		// (set) Token: 0x06002E9D RID: 11933 RVA: 0x000D1B7B File Offset: 0x000CFD7B
		public string MachineName
		{
			get
			{
				return this._machineName;
			}
			set
			{
				this._machineName = value;
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002E9E RID: 11934 RVA: 0x000D1B84 File Offset: 0x000CFD84
		// (set) Token: 0x06002E9F RID: 11935 RVA: 0x000D1B8C File Offset: 0x000CFD8C
		public string Source
		{
			get
			{
				return this._source;
			}
			set
			{
				this._source = value;
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002EA0 RID: 11936 RVA: 0x000D1B95 File Offset: 0x000CFD95
		// (set) Token: 0x06002EA1 RID: 11937 RVA: 0x000D1B9D File Offset: 0x000CFD9D
		public string MessageResourceFile
		{
			get
			{
				return this._messageResourceFile;
			}
			set
			{
				this._messageResourceFile = value;
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06002EA2 RID: 11938 RVA: 0x000D1BA6 File Offset: 0x000CFDA6
		// (set) Token: 0x06002EA3 RID: 11939 RVA: 0x000D1BAE File Offset: 0x000CFDAE
		public string ParameterResourceFile
		{
			get
			{
				return this._parameterResourceFile;
			}
			set
			{
				this._parameterResourceFile = value;
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06002EA4 RID: 11940 RVA: 0x000D1BB7 File Offset: 0x000CFDB7
		// (set) Token: 0x06002EA5 RID: 11941 RVA: 0x000D1BBF File Offset: 0x000CFDBF
		public string CategoryResourceFile
		{
			get
			{
				return this._categoryResourceFile;
			}
			set
			{
				this._categoryResourceFile = value;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x000D1BC8 File Offset: 0x000CFDC8
		// (set) Token: 0x06002EA7 RID: 11943 RVA: 0x000D1BD0 File Offset: 0x000CFDD0
		public int CategoryCount
		{
			get
			{
				return this._categoryCount;
			}
			set
			{
				if (value > 65535 || value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._categoryCount = value;
			}
		}

		// Token: 0x04002762 RID: 10082
		private string _logName = "Application";

		// Token: 0x04002763 RID: 10083
		private string _machineName = ".";

		// Token: 0x04002764 RID: 10084
		private string _source;

		// Token: 0x04002765 RID: 10085
		private string _messageResourceFile;

		// Token: 0x04002766 RID: 10086
		private string _parameterResourceFile;

		// Token: 0x04002767 RID: 10087
		private string _categoryResourceFile;

		// Token: 0x04002768 RID: 10088
		private int _categoryCount;
	}
}
