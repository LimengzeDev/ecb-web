using System;
using System.Collections.Specialized;
using System.IO;
using System.Threading;

namespace System.Net.Cache
{
	// Token: 0x0200031D RID: 797
	internal class MetadataUpdateStream : BaseWrapperStream, ICloseEx
	{
		// Token: 0x06001C75 RID: 7285 RVA: 0x00087408 File Offset: 0x00085608
		internal MetadataUpdateStream(Stream parentStream, RequestCache cache, string key, DateTime expiresGMT, DateTime lastModifiedGMT, DateTime lastSynchronizedGMT, TimeSpan maxStale, StringCollection entryMetadata, StringCollection systemMetadata, bool isStrictCacheErrors) : base(parentStream)
		{
			this.m_Cache = cache;
			this.m_Key = key;
			this.m_Expires = expiresGMT;
			this.m_LastModified = lastModifiedGMT;
			this.m_LastSynchronized = lastSynchronizedGMT;
			this.m_MaxStale = maxStale;
			this.m_EntryMetadata = entryMetadata;
			this.m_SystemMetadata = systemMetadata;
			this.m_IsStrictCacheErrors = isStrictCacheErrors;
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x00087462 File Offset: 0x00085662
		private MetadataUpdateStream(Stream parentStream, RequestCache cache, string key, bool isStrictCacheErrors) : base(parentStream)
		{
			this.m_Cache = cache;
			this.m_Key = key;
			this.m_CacheDestroy = true;
			this.m_IsStrictCacheErrors = isStrictCacheErrors;
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001C77 RID: 7287 RVA: 0x00087488 File Offset: 0x00085688
		public override bool CanRead
		{
			get
			{
				return base.WrappedStream.CanRead;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x00087495 File Offset: 0x00085695
		public override bool CanSeek
		{
			get
			{
				return base.WrappedStream.CanSeek;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001C79 RID: 7289 RVA: 0x000874A2 File Offset: 0x000856A2
		public override bool CanWrite
		{
			get
			{
				return base.WrappedStream.CanWrite;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001C7A RID: 7290 RVA: 0x000874AF File Offset: 0x000856AF
		public override long Length
		{
			get
			{
				return base.WrappedStream.Length;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001C7B RID: 7291 RVA: 0x000874BC File Offset: 0x000856BC
		// (set) Token: 0x06001C7C RID: 7292 RVA: 0x000874C9 File Offset: 0x000856C9
		public override long Position
		{
			get
			{
				return base.WrappedStream.Position;
			}
			set
			{
				base.WrappedStream.Position = value;
			}
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x000874D7 File Offset: 0x000856D7
		public override long Seek(long offset, SeekOrigin origin)
		{
			return base.WrappedStream.Seek(offset, origin);
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x000874E6 File Offset: 0x000856E6
		public override void SetLength(long value)
		{
			base.WrappedStream.SetLength(value);
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x000874F4 File Offset: 0x000856F4
		public override void Write(byte[] buffer, int offset, int count)
		{
			base.WrappedStream.Write(buffer, offset, count);
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x00087504 File Offset: 0x00085704
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return base.WrappedStream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x00087518 File Offset: 0x00085718
		public override void EndWrite(IAsyncResult asyncResult)
		{
			base.WrappedStream.EndWrite(asyncResult);
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x00087526 File Offset: 0x00085726
		public override void Flush()
		{
			base.WrappedStream.Flush();
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00087533 File Offset: 0x00085733
		public override int Read(byte[] buffer, int offset, int count)
		{
			return base.WrappedStream.Read(buffer, offset, count);
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x00087543 File Offset: 0x00085743
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return base.WrappedStream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x00087557 File Offset: 0x00085757
		public override int EndRead(IAsyncResult asyncResult)
		{
			return base.WrappedStream.EndRead(asyncResult);
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x00087565 File Offset: 0x00085765
		protected sealed override void Dispose(bool disposing)
		{
			this.Dispose(disposing, CloseExState.Normal);
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x0008756F File Offset: 0x0008576F
		void ICloseEx.CloseEx(CloseExState closeState)
		{
			this.Dispose(true, closeState);
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001C88 RID: 7304 RVA: 0x00087579 File Offset: 0x00085779
		public override bool CanTimeout
		{
			get
			{
				return base.WrappedStream.CanTimeout;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001C89 RID: 7305 RVA: 0x00087586 File Offset: 0x00085786
		// (set) Token: 0x06001C8A RID: 7306 RVA: 0x00087593 File Offset: 0x00085793
		public override int ReadTimeout
		{
			get
			{
				return base.WrappedStream.ReadTimeout;
			}
			set
			{
				base.WrappedStream.ReadTimeout = value;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001C8B RID: 7307 RVA: 0x000875A1 File Offset: 0x000857A1
		// (set) Token: 0x06001C8C RID: 7308 RVA: 0x000875AE File Offset: 0x000857AE
		public override int WriteTimeout
		{
			get
			{
				return base.WrappedStream.WriteTimeout;
			}
			set
			{
				base.WrappedStream.WriteTimeout = value;
			}
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x000875BC File Offset: 0x000857BC
		protected virtual void Dispose(bool disposing, CloseExState closeState)
		{
			try
			{
				if (Interlocked.Increment(ref this._Disposed) == 1 && disposing)
				{
					ICloseEx closeEx = base.WrappedStream as ICloseEx;
					if (closeEx != null)
					{
						closeEx.CloseEx(closeState);
					}
					else
					{
						base.WrappedStream.Close();
					}
					if (this.m_CacheDestroy)
					{
						if (this.m_IsStrictCacheErrors)
						{
							this.m_Cache.Remove(this.m_Key);
						}
						else
						{
							this.m_Cache.TryRemove(this.m_Key);
						}
					}
					else if (this.m_IsStrictCacheErrors)
					{
						this.m_Cache.Update(this.m_Key, this.m_Expires, this.m_LastModified, this.m_LastSynchronized, this.m_MaxStale, this.m_EntryMetadata, this.m_SystemMetadata);
					}
					else
					{
						this.m_Cache.TryUpdate(this.m_Key, this.m_Expires, this.m_LastModified, this.m_LastSynchronized, this.m_MaxStale, this.m_EntryMetadata, this.m_SystemMetadata);
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x04001B84 RID: 7044
		private RequestCache m_Cache;

		// Token: 0x04001B85 RID: 7045
		private string m_Key;

		// Token: 0x04001B86 RID: 7046
		private DateTime m_Expires;

		// Token: 0x04001B87 RID: 7047
		private DateTime m_LastModified;

		// Token: 0x04001B88 RID: 7048
		private DateTime m_LastSynchronized;

		// Token: 0x04001B89 RID: 7049
		private TimeSpan m_MaxStale;

		// Token: 0x04001B8A RID: 7050
		private StringCollection m_EntryMetadata;

		// Token: 0x04001B8B RID: 7051
		private StringCollection m_SystemMetadata;

		// Token: 0x04001B8C RID: 7052
		private bool m_CacheDestroy;

		// Token: 0x04001B8D RID: 7053
		private bool m_IsStrictCacheErrors;

		// Token: 0x04001B8E RID: 7054
		private int _Disposed;
	}
}
