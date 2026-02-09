using System;
using System.IO;
using System.Security;
using System.Text;
using System.Threading;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000021 RID: 33
	public class FileAppender : TextWriterAppender
	{
		// Token: 0x06000132 RID: 306 RVA: 0x00005F3F File Offset: 0x00004F3F
		public FileAppender()
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005F78 File Offset: 0x00004F78
		[Obsolete("Instead use the default constructor and set the Layout, File & AppendToFile properties")]
		public FileAppender(ILayout layout, string filename, bool append)
		{
			this.Layout = layout;
			this.File = filename;
			this.AppendToFile = append;
			this.ActivateOptions();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005FD8 File Offset: 0x00004FD8
		[Obsolete("Instead use the default constructor and set the Layout & File properties")]
		public FileAppender(ILayout layout, string filename) : this(layout, filename, true)
		{
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00005FE8 File Offset: 0x00004FE8
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00006000 File Offset: 0x00005000
		public virtual string File
		{
			get
			{
				return this.m_fileName;
			}
			set
			{
				this.m_fileName = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000600C File Offset: 0x0000500C
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00006024 File Offset: 0x00005024
		public bool AppendToFile
		{
			get
			{
				return this.m_appendToFile;
			}
			set
			{
				this.m_appendToFile = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00006030 File Offset: 0x00005030
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00006048 File Offset: 0x00005048
		public Encoding Encoding
		{
			get
			{
				return this.m_encoding;
			}
			set
			{
				this.m_encoding = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00006054 File Offset: 0x00005054
		// (set) Token: 0x0600013C RID: 316 RVA: 0x0000606C File Offset: 0x0000506C
		public log4net.Core.SecurityContext SecurityContext
		{
			get
			{
				return this.m_securityContext;
			}
			set
			{
				this.m_securityContext = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00006078 File Offset: 0x00005078
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00006090 File Offset: 0x00005090
		public FileAppender.LockingModelBase LockingModel
		{
			get
			{
				return this.m_lockingModel;
			}
			set
			{
				this.m_lockingModel = value;
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000609C File Offset: 0x0000509C
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.m_securityContext == null)
			{
				this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			if (this.m_lockingModel == null)
			{
				this.m_lockingModel = new FileAppender.ExclusiveLock();
			}
			this.m_lockingModel.CurrentAppender = this;
			if (this.m_fileName != null)
			{
				using (this.SecurityContext.Impersonate(this))
				{
					this.m_fileName = FileAppender.ConvertToFullPath(this.m_fileName.Trim());
				}
				this.SafeOpenFile(this.m_fileName, this.m_appendToFile);
			}
			else
			{
				LogLog.Warn(FileAppender.declaringType, "FileAppender: File option not set for appender [" + base.Name + "].");
				LogLog.Warn(FileAppender.declaringType, "FileAppender: Are you using FileAppender instead of ConsoleAppender?");
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000619C File Offset: 0x0000519C
		protected override void Reset()
		{
			base.Reset();
			this.m_fileName = null;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000061AD File Offset: 0x000051AD
		protected override void PrepareWriter()
		{
			this.SafeOpenFile(this.m_fileName, this.m_appendToFile);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000061C4 File Offset: 0x000051C4
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_stream.AcquireLock())
			{
				try
				{
					base.Append(loggingEvent);
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00006214 File Offset: 0x00005214
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			if (this.m_stream.AcquireLock())
			{
				try
				{
					base.Append(loggingEvents);
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00006264 File Offset: 0x00005264
		protected override void WriteFooter()
		{
			if (this.m_stream != null)
			{
				this.m_stream.AcquireLock();
				try
				{
					base.WriteFooter();
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000062B8 File Offset: 0x000052B8
		protected override void WriteHeader()
		{
			if (this.m_stream != null)
			{
				if (this.m_stream.AcquireLock())
				{
					try
					{
						base.WriteHeader();
					}
					finally
					{
						this.m_stream.ReleaseLock();
					}
				}
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006314 File Offset: 0x00005314
		protected override void CloseWriter()
		{
			if (this.m_stream != null)
			{
				this.m_stream.AcquireLock();
				try
				{
					base.CloseWriter();
				}
				finally
				{
					this.m_stream.ReleaseLock();
				}
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006368 File Offset: 0x00005368
		protected void CloseFile()
		{
			this.WriteFooterAndCloseWriter();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00006374 File Offset: 0x00005374
		protected virtual void SafeOpenFile(string fileName, bool append)
		{
			try
			{
				this.OpenFile(fileName, append);
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error(string.Concat(new object[]
				{
					"OpenFile(",
					fileName,
					",",
					append,
					") call failed."
				}), e, ErrorCode.FileOpenFailure);
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000063E8 File Offset: 0x000053E8
		protected virtual void OpenFile(string fileName, bool append)
		{
			if (LogLog.IsErrorEnabled)
			{
				bool flag = false;
				using (this.SecurityContext.Impersonate(this))
				{
					flag = Path.IsPathRooted(fileName);
				}
				if (!flag)
				{
					LogLog.Error(FileAppender.declaringType, "INTERNAL ERROR. OpenFile(" + fileName + "): File name is not fully qualified.");
				}
			}
			lock (this)
			{
				this.Reset();
				LogLog.Debug(FileAppender.declaringType, string.Concat(new object[]
				{
					"Opening file for writing [",
					fileName,
					"] append [",
					append,
					"]"
				}));
				this.m_fileName = fileName;
				this.m_appendToFile = append;
				this.LockingModel.CurrentAppender = this;
				this.LockingModel.OpenFile(fileName, append, this.m_encoding);
				this.m_stream = new FileAppender.LockingStream(this.LockingModel);
				if (this.m_stream != null)
				{
					this.m_stream.AcquireLock();
					try
					{
						this.SetQWForFiles(new StreamWriter(this.m_stream, this.m_encoding));
					}
					finally
					{
						this.m_stream.ReleaseLock();
					}
				}
				this.WriteHeader();
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00006578 File Offset: 0x00005578
		protected virtual void SetQWForFiles(Stream fileStream)
		{
			this.SetQWForFiles(new StreamWriter(fileStream, this.m_encoding));
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000658E File Offset: 0x0000558E
		protected virtual void SetQWForFiles(TextWriter writer)
		{
			base.QuietWriter = new QuietTextWriter(writer, this.ErrorHandler);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000065A4 File Offset: 0x000055A4
		protected static string ConvertToFullPath(string path)
		{
			return SystemInfo.ConvertToFullPath(path);
		}

		// Token: 0x04000085 RID: 133
		private bool m_appendToFile = true;

		// Token: 0x04000086 RID: 134
		private string m_fileName = null;

		// Token: 0x04000087 RID: 135
		private Encoding m_encoding = Encoding.Default;

		// Token: 0x04000088 RID: 136
		private log4net.Core.SecurityContext m_securityContext;

		// Token: 0x04000089 RID: 137
		private FileAppender.LockingStream m_stream = null;

		// Token: 0x0400008A RID: 138
		private FileAppender.LockingModelBase m_lockingModel = new FileAppender.ExclusiveLock();

		// Token: 0x0400008B RID: 139
		private static readonly Type declaringType = typeof(FileAppender);

		// Token: 0x02000022 RID: 34
		private sealed class LockingStream : Stream, IDisposable
		{
			// Token: 0x0600014E RID: 334 RVA: 0x000065D0 File Offset: 0x000055D0
			public LockingStream(FileAppender.LockingModelBase locking)
			{
				if (locking == null)
				{
					throw new ArgumentException("Locking model may not be null", "locking");
				}
				this.m_lockingModel = locking;
			}

			// Token: 0x0600014F RID: 335 RVA: 0x00006628 File Offset: 0x00005628
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				this.AssertLocked();
				IAsyncResult asyncResult = this.m_realStream.BeginRead(buffer, offset, count, callback, state);
				this.m_readTotal = this.EndRead(asyncResult);
				return asyncResult;
			}

			// Token: 0x06000150 RID: 336 RVA: 0x00006664 File Offset: 0x00005664
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				this.AssertLocked();
				IAsyncResult asyncResult = this.m_realStream.BeginWrite(buffer, offset, count, callback, state);
				this.EndWrite(asyncResult);
				return asyncResult;
			}

			// Token: 0x06000151 RID: 337 RVA: 0x00006699 File Offset: 0x00005699
			public override void Close()
			{
				this.m_lockingModel.CloseFile();
			}

			// Token: 0x06000152 RID: 338 RVA: 0x000066A8 File Offset: 0x000056A8
			public override int EndRead(IAsyncResult asyncResult)
			{
				this.AssertLocked();
				return this.m_readTotal;
			}

			// Token: 0x06000153 RID: 339 RVA: 0x000066C7 File Offset: 0x000056C7
			public override void EndWrite(IAsyncResult asyncResult)
			{
			}

			// Token: 0x06000154 RID: 340 RVA: 0x000066CA File Offset: 0x000056CA
			public override void Flush()
			{
				this.AssertLocked();
				this.m_realStream.Flush();
			}

			// Token: 0x06000155 RID: 341 RVA: 0x000066E0 File Offset: 0x000056E0
			public override int Read(byte[] buffer, int offset, int count)
			{
				return this.m_realStream.Read(buffer, offset, count);
			}

			// Token: 0x06000156 RID: 342 RVA: 0x00006700 File Offset: 0x00005700
			public override int ReadByte()
			{
				return this.m_realStream.ReadByte();
			}

			// Token: 0x06000157 RID: 343 RVA: 0x00006720 File Offset: 0x00005720
			public override long Seek(long offset, SeekOrigin origin)
			{
				this.AssertLocked();
				return this.m_realStream.Seek(offset, origin);
			}

			// Token: 0x06000158 RID: 344 RVA: 0x00006746 File Offset: 0x00005746
			public override void SetLength(long value)
			{
				this.AssertLocked();
				this.m_realStream.SetLength(value);
			}

			// Token: 0x06000159 RID: 345 RVA: 0x0000675D File Offset: 0x0000575D
			void IDisposable.Dispose()
			{
				this.Close();
			}

			// Token: 0x0600015A RID: 346 RVA: 0x00006767 File Offset: 0x00005767
			public override void Write(byte[] buffer, int offset, int count)
			{
				this.AssertLocked();
				this.m_realStream.Write(buffer, offset, count);
			}

			// Token: 0x0600015B RID: 347 RVA: 0x00006780 File Offset: 0x00005780
			public override void WriteByte(byte value)
			{
				this.AssertLocked();
				this.m_realStream.WriteByte(value);
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x0600015C RID: 348 RVA: 0x00006798 File Offset: 0x00005798
			public override bool CanRead
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x0600015D RID: 349 RVA: 0x000067AC File Offset: 0x000057AC
			public override bool CanSeek
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.CanSeek;
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x0600015E RID: 350 RVA: 0x000067D0 File Offset: 0x000057D0
			public override bool CanWrite
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.CanWrite;
				}
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x0600015F RID: 351 RVA: 0x000067F4 File Offset: 0x000057F4
			public override long Length
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.Length;
				}
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x06000160 RID: 352 RVA: 0x00006818 File Offset: 0x00005818
			// (set) Token: 0x06000161 RID: 353 RVA: 0x0000683C File Offset: 0x0000583C
			public override long Position
			{
				get
				{
					this.AssertLocked();
					return this.m_realStream.Position;
				}
				set
				{
					this.AssertLocked();
					this.m_realStream.Position = value;
				}
			}

			// Token: 0x06000162 RID: 354 RVA: 0x00006854 File Offset: 0x00005854
			private void AssertLocked()
			{
				if (this.m_realStream == null)
				{
					throw new FileAppender.LockingStream.LockStateException("The file is not currently locked");
				}
			}

			// Token: 0x06000163 RID: 355 RVA: 0x00006880 File Offset: 0x00005880
			public bool AcquireLock()
			{
				bool result = false;
				lock (this)
				{
					if (this.m_lockLevel == 0)
					{
						this.m_realStream = this.m_lockingModel.AcquireLock();
					}
					if (this.m_realStream != null)
					{
						this.m_lockLevel++;
						result = true;
					}
				}
				return result;
			}

			// Token: 0x06000164 RID: 356 RVA: 0x00006910 File Offset: 0x00005910
			public void ReleaseLock()
			{
				lock (this)
				{
					this.m_lockLevel--;
					if (this.m_lockLevel == 0)
					{
						this.m_lockingModel.ReleaseLock();
						this.m_realStream = null;
					}
				}
			}

			// Token: 0x0400008C RID: 140
			private Stream m_realStream = null;

			// Token: 0x0400008D RID: 141
			private FileAppender.LockingModelBase m_lockingModel = null;

			// Token: 0x0400008E RID: 142
			private int m_readTotal = -1;

			// Token: 0x0400008F RID: 143
			private int m_lockLevel = 0;

			// Token: 0x02000024 RID: 36
			public sealed class LockStateException : LogException
			{
				// Token: 0x06000169 RID: 361 RVA: 0x000069B5 File Offset: 0x000059B5
				public LockStateException(string message) : base(message)
				{
				}
			}
		}

		// Token: 0x02000025 RID: 37
		public abstract class LockingModelBase
		{
			// Token: 0x0600016A RID: 362
			public abstract void OpenFile(string filename, bool append, Encoding encoding);

			// Token: 0x0600016B RID: 363
			public abstract void CloseFile();

			// Token: 0x0600016C RID: 364
			public abstract Stream AcquireLock();

			// Token: 0x0600016D RID: 365
			public abstract void ReleaseLock();

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x0600016E RID: 366 RVA: 0x000069C4 File Offset: 0x000059C4
			// (set) Token: 0x0600016F RID: 367 RVA: 0x000069DC File Offset: 0x000059DC
			public FileAppender CurrentAppender
			{
				get
				{
					return this.m_appender;
				}
				set
				{
					this.m_appender = value;
				}
			}

			// Token: 0x06000170 RID: 368 RVA: 0x000069E8 File Offset: 0x000059E8
			protected Stream CreateStream(string filename, bool append, FileShare fileShare)
			{
				Stream result;
				using (this.CurrentAppender.SecurityContext.Impersonate(this))
				{
					string directoryName = Path.GetDirectoryName(filename);
					if (!Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					FileMode mode = append ? FileMode.Append : FileMode.Create;
					result = new FileStream(filename, mode, FileAccess.Write, fileShare);
				}
				return result;
			}

			// Token: 0x06000171 RID: 369 RVA: 0x00006A60 File Offset: 0x00005A60
			protected void CloseStream(Stream stream)
			{
				using (this.CurrentAppender.SecurityContext.Impersonate(this))
				{
					stream.Close();
				}
			}

			// Token: 0x04000090 RID: 144
			private FileAppender m_appender = null;
		}

		// Token: 0x02000026 RID: 38
		public class ExclusiveLock : FileAppender.LockingModelBase
		{
			// Token: 0x06000173 RID: 371 RVA: 0x00006ABC File Offset: 0x00005ABC
			public override void OpenFile(string filename, bool append, Encoding encoding)
			{
				try
				{
					this.m_stream = base.CreateStream(filename, append, FileShare.Read);
				}
				catch (Exception ex)
				{
					base.CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + filename + ". " + ex.Message);
				}
			}

			// Token: 0x06000174 RID: 372 RVA: 0x00006B1C File Offset: 0x00005B1C
			public override void CloseFile()
			{
				base.CloseStream(this.m_stream);
				this.m_stream = null;
			}

			// Token: 0x06000175 RID: 373 RVA: 0x00006B34 File Offset: 0x00005B34
			public override Stream AcquireLock()
			{
				return this.m_stream;
			}

			// Token: 0x06000176 RID: 374 RVA: 0x00006B4C File Offset: 0x00005B4C
			public override void ReleaseLock()
			{
			}

			// Token: 0x04000091 RID: 145
			private Stream m_stream = null;
		}

		// Token: 0x02000027 RID: 39
		public class MinimalLock : FileAppender.LockingModelBase
		{
			// Token: 0x06000178 RID: 376 RVA: 0x00006B5F File Offset: 0x00005B5F
			public override void OpenFile(string filename, bool append, Encoding encoding)
			{
				this.m_filename = filename;
				this.m_append = append;
			}

			// Token: 0x06000179 RID: 377 RVA: 0x00006B70 File Offset: 0x00005B70
			public override void CloseFile()
			{
			}

			// Token: 0x0600017A RID: 378 RVA: 0x00006B74 File Offset: 0x00005B74
			public override Stream AcquireLock()
			{
				if (this.m_stream == null)
				{
					try
					{
						this.m_stream = base.CreateStream(this.m_filename, this.m_append, FileShare.Read);
						this.m_append = true;
					}
					catch (Exception ex)
					{
						base.CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + this.m_filename + ". " + ex.Message);
					}
				}
				return this.m_stream;
			}

			// Token: 0x0600017B RID: 379 RVA: 0x00006C04 File Offset: 0x00005C04
			public override void ReleaseLock()
			{
				base.CloseStream(this.m_stream);
				this.m_stream = null;
			}

			// Token: 0x04000092 RID: 146
			private string m_filename;

			// Token: 0x04000093 RID: 147
			private bool m_append;

			// Token: 0x04000094 RID: 148
			private Stream m_stream = null;
		}

		// Token: 0x02000028 RID: 40
		public class InterProcessLock : FileAppender.LockingModelBase
		{
			// Token: 0x0600017D RID: 381 RVA: 0x00006C2C File Offset: 0x00005C2C
			[SecuritySafeCritical]
			public override void OpenFile(string filename, bool append, Encoding encoding)
			{
				try
				{
					this.m_stream = base.CreateStream(filename, append, FileShare.ReadWrite);
					string name = filename.Replace("\\", "_").Replace(":", "_").Replace("/", "_");
					this.m_mutex = new Mutex(false, name);
				}
				catch (Exception ex)
				{
					base.CurrentAppender.ErrorHandler.Error("Unable to acquire lock on file " + filename + ". " + ex.Message);
				}
			}

			// Token: 0x0600017E RID: 382 RVA: 0x00006CC8 File Offset: 0x00005CC8
			public override void CloseFile()
			{
				try
				{
					base.CloseStream(this.m_stream);
					this.m_stream = null;
				}
				finally
				{
					this.m_mutex.ReleaseMutex();
					this.m_mutex.Close();
					this.m_mutexClosed = true;
				}
			}

			// Token: 0x0600017F RID: 383 RVA: 0x00006D24 File Offset: 0x00005D24
			public override Stream AcquireLock()
			{
				if (this.m_mutex != null)
				{
					this.m_mutex.WaitOne();
					if (this.m_stream.CanSeek)
					{
						this.m_stream.Seek(0L, SeekOrigin.End);
					}
				}
				return this.m_stream;
			}

			// Token: 0x06000180 RID: 384 RVA: 0x00006D7C File Offset: 0x00005D7C
			public override void ReleaseLock()
			{
				if (!this.m_mutexClosed && this.m_mutex != null)
				{
					this.m_mutex.ReleaseMutex();
				}
			}

			// Token: 0x04000095 RID: 149
			private Mutex m_mutex = null;

			// Token: 0x04000096 RID: 150
			private bool m_mutexClosed = false;

			// Token: 0x04000097 RID: 151
			private Stream m_stream = null;
		}
	}
}
