using System;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Common
{
	// Token: 0x020002EF RID: 751
	public abstract class DbDataReader : MarshalByRefObject, IDataReader, IDisposable, IDataRecord, IEnumerable
	{
		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06002FCD RID: 12237
		public abstract int Depth { get; }

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002FCE RID: 12238
		public abstract int FieldCount { get; }

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06002FCF RID: 12239
		public abstract bool HasRows { get; }

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06002FD0 RID: 12240
		public abstract bool IsClosed { get; }

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06002FD1 RID: 12241
		public abstract int RecordsAffected { get; }

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06002FD2 RID: 12242 RVA: 0x0012EEF8 File Offset: 0x0012E2F8
		public virtual int VisibleFieldCount
		{
			get
			{
				return this.FieldCount;
			}
		}

		// Token: 0x170007C8 RID: 1992
		public abstract object this[int ordinal]
		{
			get;
		}

		// Token: 0x170007C9 RID: 1993
		public abstract object this[string name]
		{
			get;
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x0012EF0C File Offset: 0x0012E30C
		public virtual void Close()
		{
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x0012EF1C File Offset: 0x0012E31C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x0012EF30 File Offset: 0x0012E330
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Close();
			}
		}

		// Token: 0x06002FD8 RID: 12248
		public abstract string GetDataTypeName(int ordinal);

		// Token: 0x06002FD9 RID: 12249
		[EditorBrowsable(EditorBrowsableState.Never)]
		public abstract IEnumerator GetEnumerator();

		// Token: 0x06002FDA RID: 12250
		public abstract Type GetFieldType(int ordinal);

		// Token: 0x06002FDB RID: 12251
		public abstract string GetName(int ordinal);

		// Token: 0x06002FDC RID: 12252
		public abstract int GetOrdinal(string name);

		// Token: 0x06002FDD RID: 12253 RVA: 0x0012EF48 File Offset: 0x0012E348
		public virtual DataTable GetSchemaTable()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002FDE RID: 12254
		public abstract bool GetBoolean(int ordinal);

		// Token: 0x06002FDF RID: 12255
		public abstract byte GetByte(int ordinal);

		// Token: 0x06002FE0 RID: 12256
		public abstract long GetBytes(int ordinal, long dataOffset, byte[] buffer, int bufferOffset, int length);

		// Token: 0x06002FE1 RID: 12257
		public abstract char GetChar(int ordinal);

		// Token: 0x06002FE2 RID: 12258
		public abstract long GetChars(int ordinal, long dataOffset, char[] buffer, int bufferOffset, int length);

		// Token: 0x06002FE3 RID: 12259 RVA: 0x0012EF5C File Offset: 0x0012E35C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DbDataReader GetData(int ordinal)
		{
			return this.GetDbDataReader(ordinal);
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x0012EF70 File Offset: 0x0012E370
		IDataReader IDataRecord.GetData(int ordinal)
		{
			return this.GetDbDataReader(ordinal);
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x0012EF84 File Offset: 0x0012E384
		protected virtual DbDataReader GetDbDataReader(int ordinal)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002FE6 RID: 12262
		public abstract DateTime GetDateTime(int ordinal);

		// Token: 0x06002FE7 RID: 12263
		public abstract decimal GetDecimal(int ordinal);

		// Token: 0x06002FE8 RID: 12264
		public abstract double GetDouble(int ordinal);

		// Token: 0x06002FE9 RID: 12265
		public abstract float GetFloat(int ordinal);

		// Token: 0x06002FEA RID: 12266
		public abstract Guid GetGuid(int ordinal);

		// Token: 0x06002FEB RID: 12267
		public abstract short GetInt16(int ordinal);

		// Token: 0x06002FEC RID: 12268
		public abstract int GetInt32(int ordinal);

		// Token: 0x06002FED RID: 12269
		public abstract long GetInt64(int ordinal);

		// Token: 0x06002FEE RID: 12270 RVA: 0x0012EF98 File Offset: 0x0012E398
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual Type GetProviderSpecificFieldType(int ordinal)
		{
			return this.GetFieldType(ordinal);
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x0012EFAC File Offset: 0x0012E3AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual object GetProviderSpecificValue(int ordinal)
		{
			return this.GetValue(ordinal);
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x0012EFC0 File Offset: 0x0012E3C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual int GetProviderSpecificValues(object[] values)
		{
			return this.GetValues(values);
		}

		// Token: 0x06002FF1 RID: 12273
		public abstract string GetString(int ordinal);

		// Token: 0x06002FF2 RID: 12274 RVA: 0x0012EFD4 File Offset: 0x0012E3D4
		public virtual Stream GetStream(int ordinal)
		{
			Stream result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				long num = 0L;
				byte[] array = new byte[4096];
				long bytes;
				do
				{
					bytes = this.GetBytes(ordinal, num, array, 0, array.Length);
					memoryStream.Write(array, 0, (int)bytes);
					num += bytes;
				}
				while (bytes > 0L);
				result = new MemoryStream(memoryStream.ToArray(), false);
			}
			return result;
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x0012F054 File Offset: 0x0012E454
		public virtual TextReader GetTextReader(int ordinal)
		{
			if (this.IsDBNull(ordinal))
			{
				return new StringReader(string.Empty);
			}
			return new StringReader(this.GetString(ordinal));
		}

		// Token: 0x06002FF4 RID: 12276
		public abstract object GetValue(int ordinal);

		// Token: 0x06002FF5 RID: 12277 RVA: 0x0012F084 File Offset: 0x0012E484
		public virtual T GetFieldValue<T>(int ordinal)
		{
			return (T)((object)this.GetValue(ordinal));
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x0012F0A0 File Offset: 0x0012E4A0
		public Task<T> GetFieldValueAsync<T>(int ordinal)
		{
			return this.GetFieldValueAsync<T>(ordinal, CancellationToken.None);
		}

		// Token: 0x06002FF7 RID: 12279 RVA: 0x0012F0BC File Offset: 0x0012E4BC
		public virtual Task<T> GetFieldValueAsync<T>(int ordinal, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<T>();
			}
			Task<T> result;
			try
			{
				result = Task.FromResult<T>(this.GetFieldValue<T>(ordinal));
			}
			catch (Exception ex)
			{
				result = ADP.CreatedTaskWithException<T>(ex);
			}
			return result;
		}

		// Token: 0x06002FF8 RID: 12280
		public abstract int GetValues(object[] values);

		// Token: 0x06002FF9 RID: 12281
		public abstract bool IsDBNull(int ordinal);

		// Token: 0x06002FFA RID: 12282 RVA: 0x0012F110 File Offset: 0x0012E510
		public Task<bool> IsDBNullAsync(int ordinal)
		{
			return this.IsDBNullAsync(ordinal, CancellationToken.None);
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x0012F12C File Offset: 0x0012E52C
		public virtual Task<bool> IsDBNullAsync(int ordinal, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<bool>();
			}
			Task<bool> result;
			try
			{
				result = (this.IsDBNull(ordinal) ? ADP.TrueTask : ADP.FalseTask);
			}
			catch (Exception ex)
			{
				result = ADP.CreatedTaskWithException<bool>(ex);
			}
			return result;
		}

		// Token: 0x06002FFC RID: 12284
		public abstract bool NextResult();

		// Token: 0x06002FFD RID: 12285
		public abstract bool Read();

		// Token: 0x06002FFE RID: 12286 RVA: 0x0012F188 File Offset: 0x0012E588
		public Task<bool> ReadAsync()
		{
			return this.ReadAsync(CancellationToken.None);
		}

		// Token: 0x06002FFF RID: 12287 RVA: 0x0012F1A0 File Offset: 0x0012E5A0
		public virtual Task<bool> ReadAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<bool>();
			}
			Task<bool> result;
			try
			{
				result = (this.Read() ? ADP.TrueTask : ADP.FalseTask);
			}
			catch (Exception ex)
			{
				result = ADP.CreatedTaskWithException<bool>(ex);
			}
			return result;
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x0012F1FC File Offset: 0x0012E5FC
		public Task<bool> NextResultAsync()
		{
			return this.NextResultAsync(CancellationToken.None);
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x0012F214 File Offset: 0x0012E614
		public virtual Task<bool> NextResultAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<bool>();
			}
			Task<bool> result;
			try
			{
				result = (this.NextResult() ? ADP.TrueTask : ADP.FalseTask);
			}
			catch (Exception ex)
			{
				result = ADP.CreatedTaskWithException<bool>(ex);
			}
			return result;
		}
	}
}
