using System;

namespace System.Data.SqlClient
{
	// Token: 0x020001CA RID: 458
	internal class SqlNotification : MarshalByRefObject
	{
		// Token: 0x06001CF6 RID: 7414 RVA: 0x000CDD48 File Offset: 0x000CD148
		internal SqlNotification(SqlNotificationInfo info, SqlNotificationSource source, SqlNotificationType type, string key)
		{
			this._info = info;
			this._source = source;
			this._type = type;
			this._key = key;
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x000CDD78 File Offset: 0x000CD178
		internal SqlNotificationInfo Info
		{
			get
			{
				return this._info;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001CF8 RID: 7416 RVA: 0x000CDD8C File Offset: 0x000CD18C
		internal string Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x000CDDA0 File Offset: 0x000CD1A0
		internal SqlNotificationSource Source
		{
			get
			{
				return this._source;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001CFA RID: 7418 RVA: 0x000CDDB4 File Offset: 0x000CD1B4
		internal SqlNotificationType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x04001068 RID: 4200
		private readonly SqlNotificationInfo _info;

		// Token: 0x04001069 RID: 4201
		private readonly SqlNotificationSource _source;

		// Token: 0x0400106A RID: 4202
		private readonly SqlNotificationType _type;

		// Token: 0x0400106B RID: 4203
		private readonly string _key;
	}
}
