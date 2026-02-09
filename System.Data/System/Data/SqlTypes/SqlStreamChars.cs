using System;
using System.IO;

namespace System.Data.SqlTypes
{
	// Token: 0x02000158 RID: 344
	internal abstract class SqlStreamChars : INullable, IDisposable
	{
		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06001484 RID: 5252
		public abstract bool IsNull { get; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06001485 RID: 5253
		public abstract bool CanRead { get; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06001486 RID: 5254
		public abstract bool CanSeek { get; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06001487 RID: 5255
		public abstract bool CanWrite { get; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06001488 RID: 5256
		public abstract long Length { get; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06001489 RID: 5257
		// (set) Token: 0x0600148A RID: 5258
		public abstract long Position { get; set; }

		// Token: 0x0600148B RID: 5259
		public abstract int Read(char[] buffer, int offset, int count);

		// Token: 0x0600148C RID: 5260
		public abstract void Write(char[] buffer, int offset, int count);

		// Token: 0x0600148D RID: 5261
		public abstract long Seek(long offset, SeekOrigin origin);

		// Token: 0x0600148E RID: 5262
		public abstract void SetLength(long value);

		// Token: 0x0600148F RID: 5263
		public abstract void Flush();

		// Token: 0x06001490 RID: 5264 RVA: 0x0009F2B8 File Offset: 0x0009E6B8
		public virtual void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x0009F2CC File Offset: 0x0009E6CC
		void IDisposable.Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x0009F2E0 File Offset: 0x0009E6E0
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x0009F2F0 File Offset: 0x0009E6F0
		public virtual int ReadChar()
		{
			char[] array = new char[1];
			if (this.Read(array, 0, 1) == 0)
			{
				return -1;
			}
			return (int)array[0];
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x0009F318 File Offset: 0x0009E718
		public virtual void WriteChar(char value)
		{
			this.Write(new char[]
			{
				value
			}, 0, 1);
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06001495 RID: 5269 RVA: 0x0009F33C File Offset: 0x0009E73C
		public static SqlStreamChars Null
		{
			get
			{
				return new SqlStreamChars.NullSqlStreamChars();
			}
		}

		// Token: 0x02000372 RID: 882
		private class NullSqlStreamChars : SqlStreamChars
		{
			// Token: 0x0600345E RID: 13406 RVA: 0x00141FA0 File Offset: 0x001413A0
			internal NullSqlStreamChars()
			{
			}

			// Token: 0x17000847 RID: 2119
			// (get) Token: 0x0600345F RID: 13407 RVA: 0x00141FB4 File Offset: 0x001413B4
			public override bool IsNull
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000848 RID: 2120
			// (get) Token: 0x06003460 RID: 13408 RVA: 0x00141FC4 File Offset: 0x001413C4
			public override bool CanRead
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000849 RID: 2121
			// (get) Token: 0x06003461 RID: 13409 RVA: 0x00141FD4 File Offset: 0x001413D4
			public override bool CanSeek
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700084A RID: 2122
			// (get) Token: 0x06003462 RID: 13410 RVA: 0x00141FE4 File Offset: 0x001413E4
			public override bool CanWrite
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700084B RID: 2123
			// (get) Token: 0x06003463 RID: 13411 RVA: 0x00141FF4 File Offset: 0x001413F4
			public override long Length
			{
				get
				{
					throw new SqlNullValueException();
				}
			}

			// Token: 0x1700084C RID: 2124
			// (get) Token: 0x06003464 RID: 13412 RVA: 0x00142008 File Offset: 0x00141408
			// (set) Token: 0x06003465 RID: 13413 RVA: 0x0014201C File Offset: 0x0014141C
			public override long Position
			{
				get
				{
					throw new SqlNullValueException();
				}
				set
				{
					throw new SqlNullValueException();
				}
			}

			// Token: 0x06003466 RID: 13414 RVA: 0x00142030 File Offset: 0x00141430
			public override int Read(char[] buffer, int offset, int count)
			{
				throw new SqlNullValueException();
			}

			// Token: 0x06003467 RID: 13415 RVA: 0x00142044 File Offset: 0x00141444
			public override void Write(char[] buffer, int offset, int count)
			{
				throw new SqlNullValueException();
			}

			// Token: 0x06003468 RID: 13416 RVA: 0x00142058 File Offset: 0x00141458
			public override long Seek(long offset, SeekOrigin origin)
			{
				throw new SqlNullValueException();
			}

			// Token: 0x06003469 RID: 13417 RVA: 0x0014206C File Offset: 0x0014146C
			public override void SetLength(long value)
			{
				throw new SqlNullValueException();
			}

			// Token: 0x0600346A RID: 13418 RVA: 0x00142080 File Offset: 0x00141480
			public override void Flush()
			{
				throw new SqlNullValueException();
			}

			// Token: 0x0600346B RID: 13419 RVA: 0x00142094 File Offset: 0x00141494
			public override void Close()
			{
			}
		}
	}
}
