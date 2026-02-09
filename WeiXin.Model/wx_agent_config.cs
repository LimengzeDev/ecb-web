using System;

namespace WeiXin.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class wx_agent_config
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002354 File Offset: 0x00000554
		// (set) Token: 0x0600005B RID: 91 RVA: 0x0000234B File Offset: 0x0000054B
		public Guid Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002365 File Offset: 0x00000565
		// (set) Token: 0x0600005D RID: 93 RVA: 0x0000235C File Offset: 0x0000055C
		public Guid ConfigId
		{
			get
			{
				return this._configid;
			}
			set
			{
				this._configid = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002376 File Offset: 0x00000576
		// (set) Token: 0x0600005F RID: 95 RVA: 0x0000236D File Offset: 0x0000056D
		public string AgentName
		{
			get
			{
				return this._agentname;
			}
			set
			{
				this._agentname = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002387 File Offset: 0x00000587
		// (set) Token: 0x06000061 RID: 97 RVA: 0x0000237E File Offset: 0x0000057E
		public int AgentId
		{
			get
			{
				return this._agentid;
			}
			set
			{
				this._agentid = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002398 File Offset: 0x00000598
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000238F File Offset: 0x0000058F
		public string Secret
		{
			get
			{
				return this._secret;
			}
			set
			{
				this._secret = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000023A9 File Offset: 0x000005A9
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000023A0 File Offset: 0x000005A0
		public string Token
		{
			get
			{
				return this._token;
			}
			set
			{
				this._token = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000023BA File Offset: 0x000005BA
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000023B1 File Offset: 0x000005B1
		public string EncodingAESKey
		{
			get
			{
				return this._encodingaeskey;
			}
			set
			{
				this._encodingaeskey = value;
			}
		}

		// Token: 0x0400002C RID: 44
		private Guid _id;

		// Token: 0x0400002D RID: 45
		private Guid _configid;

		// Token: 0x0400002E RID: 46
		private string _agentname;

		// Token: 0x0400002F RID: 47
		private int _agentid;

		// Token: 0x04000030 RID: 48
		private string _secret;

		// Token: 0x04000031 RID: 49
		private string _token;

		// Token: 0x04000032 RID: 50
		private string _encodingaeskey;
	}
}
