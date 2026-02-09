using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200000D RID: 13
	internal enum DBCmd : byte
	{
		// Token: 0x04000070 RID: 112
		SLEEP,
		// Token: 0x04000071 RID: 113
		QUIT,
		// Token: 0x04000072 RID: 114
		INIT_DB,
		// Token: 0x04000073 RID: 115
		QUERY,
		// Token: 0x04000074 RID: 116
		FIELD_LIST,
		// Token: 0x04000075 RID: 117
		CREATE_DB,
		// Token: 0x04000076 RID: 118
		DROP_DB,
		// Token: 0x04000077 RID: 119
		RELOAD,
		// Token: 0x04000078 RID: 120
		SHUTDOWN,
		// Token: 0x04000079 RID: 121
		STATISTICS,
		// Token: 0x0400007A RID: 122
		PROCESS_INFO,
		// Token: 0x0400007B RID: 123
		CONNECT,
		// Token: 0x0400007C RID: 124
		PROCESS_KILL,
		// Token: 0x0400007D RID: 125
		DEBUG,
		// Token: 0x0400007E RID: 126
		PING,
		// Token: 0x0400007F RID: 127
		TIME,
		// Token: 0x04000080 RID: 128
		DELAYED_INSERT,
		// Token: 0x04000081 RID: 129
		CHANGE_USER,
		// Token: 0x04000082 RID: 130
		BINLOG_DUMP,
		// Token: 0x04000083 RID: 131
		TABLE_DUMP,
		// Token: 0x04000084 RID: 132
		CONNECT_OUT,
		// Token: 0x04000085 RID: 133
		REGISTER_SLAVE,
		// Token: 0x04000086 RID: 134
		PREPARE,
		// Token: 0x04000087 RID: 135
		EXECUTE,
		// Token: 0x04000088 RID: 136
		LONG_DATA,
		// Token: 0x04000089 RID: 137
		CLOSE_STMT,
		// Token: 0x0400008A RID: 138
		RESET_STMT,
		// Token: 0x0400008B RID: 139
		SET_OPTION,
		// Token: 0x0400008C RID: 140
		FETCH
	}
}
