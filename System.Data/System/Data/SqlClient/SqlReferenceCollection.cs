using System;
using System.Data.ProviderBase;

namespace System.Data.SqlClient
{
	// Token: 0x020001F0 RID: 496
	internal sealed class SqlReferenceCollection : DbReferenceCollection
	{
		// Token: 0x06001F11 RID: 7953 RVA: 0x000D9260 File Offset: 0x000D8660
		public override void Add(object value, int tag)
		{
			base.AddItem(value, tag);
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x000D9278 File Offset: 0x000D8678
		internal void Deactivate()
		{
			base.Notify(0);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x000D928C File Offset: 0x000D868C
		internal SqlDataReader FindLiveReader(SqlCommand command)
		{
			if (command == null)
			{
				return base.FindItem<SqlDataReader>(1, (SqlDataReader dataReader) => !dataReader.IsClosed);
			}
			return base.FindItem<SqlDataReader>(1, (SqlDataReader dataReader) => !dataReader.IsClosed && command == dataReader.Command);
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x000D92E8 File Offset: 0x000D86E8
		internal SqlCommand FindLiveCommand(TdsParserStateObject stateObj)
		{
			return base.FindItem<SqlCommand>(2, (SqlCommand command) => command.StateObject == stateObj);
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x000D9318 File Offset: 0x000D8718
		protected override void NotifyItem(int message, int tag, object value)
		{
			if (tag == 1)
			{
				SqlDataReader sqlDataReader = (SqlDataReader)value;
				if (!sqlDataReader.IsClosed)
				{
					sqlDataReader.CloseReaderFromConnection();
					return;
				}
			}
			else
			{
				if (tag == 2)
				{
					((SqlCommand)value).OnConnectionClosed();
					return;
				}
				if (tag == 3)
				{
					((SqlBulkCopy)value).OnConnectionClosed();
				}
			}
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x000D9360 File Offset: 0x000D8760
		public override void Remove(object value)
		{
			base.RemoveItem(value);
		}

		// Token: 0x0400119A RID: 4506
		internal const int DataReaderTag = 1;

		// Token: 0x0400119B RID: 4507
		internal const int CommandTag = 2;

		// Token: 0x0400119C RID: 4508
		internal const int BulkCopyTag = 3;
	}
}
