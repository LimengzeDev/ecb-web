using System;

namespace YunEdu.Model
{
	// Token: 0x02000054 RID: 84
	[Serializable]
	public class KQ_RemoteConfigs
	{
		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x000070F7 File Offset: 0x000060F7
		// (set) Token: 0x06000980 RID: 2432 RVA: 0x000070EE File Offset: 0x000060EE
		public Guid ConfigID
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

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x00007108 File Offset: 0x00006108
		// (set) Token: 0x06000982 RID: 2434 RVA: 0x000070FF File Offset: 0x000060FF
		public string ConfigName
		{
			get
			{
				return this._configname;
			}
			set
			{
				this._configname = value;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x00007119 File Offset: 0x00006119
		// (set) Token: 0x06000984 RID: 2436 RVA: 0x00007110 File Offset: 0x00006110
		public DateTime? StartTime
		{
			get
			{
				return this._starttime;
			}
			set
			{
				this._starttime = value;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x0000712A File Offset: 0x0000612A
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x00007121 File Offset: 0x00006121
		public int? TryTimes
		{
			get
			{
				return this._trytimes;
			}
			set
			{
				this._trytimes = value;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0000713B File Offset: 0x0000613B
		// (set) Token: 0x06000988 RID: 2440 RVA: 0x00007132 File Offset: 0x00006132
		public int? ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x0000714C File Offset: 0x0000614C
		// (set) Token: 0x0600098A RID: 2442 RVA: 0x00007143 File Offset: 0x00006143
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x0000715D File Offset: 0x0000615D
		// (set) Token: 0x0600098C RID: 2444 RVA: 0x00007154 File Offset: 0x00006154
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0000716E File Offset: 0x0000616E
		// (set) Token: 0x0600098E RID: 2446 RVA: 0x00007165 File Offset: 0x00006165
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x0000717F File Offset: 0x0000617F
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x00007176 File Offset: 0x00006176
		public int? ConnectionType
		{
			get
			{
				return this._connectiontype;
			}
			set
			{
				this._connectiontype = value;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x00007190 File Offset: 0x00006190
		// (set) Token: 0x06000992 RID: 2450 RVA: 0x00007187 File Offset: 0x00006187
		public string ConnectionStrings
		{
			get
			{
				return this._connectionstrings;
			}
			set
			{
				this._connectionstrings = value;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x000071A1 File Offset: 0x000061A1
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x00007198 File Offset: 0x00006198
		public string MatchTableName
		{
			get
			{
				return this._matchtablename;
			}
			set
			{
				this._matchtablename = value;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x000071B2 File Offset: 0x000061B2
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x000071A9 File Offset: 0x000061A9
		public string MatchStartTime
		{
			get
			{
				return this._matchstarttime;
			}
			set
			{
				this._matchstarttime = value;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x000071C3 File Offset: 0x000061C3
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x000071BA File Offset: 0x000061BA
		public string MatchEndTime
		{
			get
			{
				return this._matchendtime;
			}
			set
			{
				this._matchendtime = value;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x000071D4 File Offset: 0x000061D4
		// (set) Token: 0x0600099A RID: 2458 RVA: 0x000071CB File Offset: 0x000061CB
		public string MatchUserName
		{
			get
			{
				return this._matchusername;
			}
			set
			{
				this._matchusername = value;
			}
		}

		// Token: 0x040004AA RID: 1194
		private Guid _configid;

		// Token: 0x040004AB RID: 1195
		private string _configname;

		// Token: 0x040004AC RID: 1196
		private DateTime? _starttime;

		// Token: 0x040004AD RID: 1197
		private int? _trytimes;

		// Token: 0x040004AE RID: 1198
		private int? _columnid;

		// Token: 0x040004AF RID: 1199
		private string _columnpath;

		// Token: 0x040004B0 RID: 1200
		private DateTime? _createtime;

		// Token: 0x040004B1 RID: 1201
		private Guid _createuserid;

		// Token: 0x040004B2 RID: 1202
		private int? _connectiontype;

		// Token: 0x040004B3 RID: 1203
		private string _connectionstrings;

		// Token: 0x040004B4 RID: 1204
		private string _matchtablename;

		// Token: 0x040004B5 RID: 1205
		private string _matchstarttime;

		// Token: 0x040004B6 RID: 1206
		private string _matchendtime;

		// Token: 0x040004B7 RID: 1207
		private string _matchusername;
	}
}
