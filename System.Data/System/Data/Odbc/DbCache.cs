using System;

namespace System.Data.Odbc
{
	// Token: 0x02000289 RID: 649
	internal sealed class DbCache
	{
		// Token: 0x06002716 RID: 10006 RVA: 0x00109B78 File Offset: 0x00108F78
		internal DbCache(OdbcDataReader record, int count)
		{
			this._count = count;
			this._record = record;
			this._randomaccess = !record.IsBehavior(CommandBehavior.SequentialAccess);
			this._values = new object[count];
			this._isBadValue = new bool[count];
		}

		// Token: 0x1700064B RID: 1611
		internal object this[int i]
		{
			get
			{
				if (this._isBadValue[i])
				{
					OverflowException ex = (OverflowException)this.Values[i];
					throw new OverflowException(ex.Message, ex);
				}
				return this.Values[i];
			}
			set
			{
				this.Values[i] = value;
				this._isBadValue[i] = false;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06002719 RID: 10009 RVA: 0x00109C28 File Offset: 0x00109028
		internal int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x00109C3C File Offset: 0x0010903C
		internal void InvalidateValue(int i)
		{
			this._isBadValue[i] = true;
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x0600271B RID: 10011 RVA: 0x00109C54 File Offset: 0x00109054
		internal object[] Values
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x00109C68 File Offset: 0x00109068
		internal object AccessIndex(int i)
		{
			object[] values = this.Values;
			if (this._randomaccess)
			{
				for (int j = 0; j < i; j++)
				{
					if (values[j] == null)
					{
						values[j] = this._record.GetValue(j);
					}
				}
			}
			return values[i];
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x00109CA8 File Offset: 0x001090A8
		internal DbSchemaInfo GetSchema(int i)
		{
			if (this._schema == null)
			{
				this._schema = new DbSchemaInfo[this.Count];
			}
			if (this._schema[i] == null)
			{
				this._schema[i] = new DbSchemaInfo();
			}
			return this._schema[i];
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x00109CF0 File Offset: 0x001090F0
		internal void FlushValues()
		{
			int num = this._values.Length;
			for (int i = 0; i < num; i++)
			{
				this._values[i] = null;
			}
		}

		// Token: 0x040019F3 RID: 6643
		private bool[] _isBadValue;

		// Token: 0x040019F4 RID: 6644
		private DbSchemaInfo[] _schema;

		// Token: 0x040019F5 RID: 6645
		private object[] _values;

		// Token: 0x040019F6 RID: 6646
		private OdbcDataReader _record;

		// Token: 0x040019F7 RID: 6647
		internal int _count;

		// Token: 0x040019F8 RID: 6648
		internal bool _randomaccess = true;
	}
}
