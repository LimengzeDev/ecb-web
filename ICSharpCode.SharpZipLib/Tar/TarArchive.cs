using System;
using System.IO;
using System.Text;

namespace ICSharpCode.SharpZipLib.Tar
{
	// Token: 0x02000031 RID: 49
	public class TarArchive : IDisposable
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600016C RID: 364 RVA: 0x00009E78 File Offset: 0x00008E78
		// (remove) Token: 0x0600016D RID: 365 RVA: 0x00009E9C File Offset: 0x00008E9C
		public event ProgressMessageHandler ProgressMessageEvent;

		// Token: 0x0600016E RID: 366 RVA: 0x00009EC0 File Offset: 0x00008EC0
		protected virtual void OnProgressMessageEvent(TarEntry entry, string message)
		{
			ProgressMessageHandler progressMessageEvent = this.ProgressMessageEvent;
			if (progressMessageEvent != null)
			{
				progressMessageEvent(this, entry, message);
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00009EE0 File Offset: 0x00008EE0
		protected TarArchive()
		{
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00009F0C File Offset: 0x00008F0C
		protected TarArchive(TarInputStream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.tarIn = stream;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00009F4C File Offset: 0x00008F4C
		protected TarArchive(TarOutputStream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.tarOut = stream;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00009F8C File Offset: 0x00008F8C
		public static TarArchive CreateInputTarArchive(Stream inputStream)
		{
			if (inputStream == null)
			{
				throw new ArgumentNullException("inputStream");
			}
			TarInputStream tarInputStream = inputStream as TarInputStream;
			TarArchive result;
			if (tarInputStream != null)
			{
				result = new TarArchive(tarInputStream);
			}
			else
			{
				result = TarArchive.CreateInputTarArchive(inputStream, 20);
			}
			return result;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00009FC4 File Offset: 0x00008FC4
		public static TarArchive CreateInputTarArchive(Stream inputStream, int blockFactor)
		{
			if (inputStream == null)
			{
				throw new ArgumentNullException("inputStream");
			}
			if (inputStream is TarInputStream)
			{
				throw new ArgumentException("TarInputStream not valid");
			}
			return new TarArchive(new TarInputStream(inputStream, blockFactor));
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000A000 File Offset: 0x00009000
		public static TarArchive CreateOutputTarArchive(Stream outputStream)
		{
			if (outputStream == null)
			{
				throw new ArgumentNullException("outputStream");
			}
			TarOutputStream tarOutputStream = outputStream as TarOutputStream;
			TarArchive result;
			if (tarOutputStream != null)
			{
				result = new TarArchive(tarOutputStream);
			}
			else
			{
				result = TarArchive.CreateOutputTarArchive(outputStream, 20);
			}
			return result;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000A038 File Offset: 0x00009038
		public static TarArchive CreateOutputTarArchive(Stream outputStream, int blockFactor)
		{
			if (outputStream == null)
			{
				throw new ArgumentNullException("outputStream");
			}
			if (outputStream is TarOutputStream)
			{
				throw new ArgumentException("TarOutputStream is not valid");
			}
			return new TarArchive(new TarOutputStream(outputStream, blockFactor));
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000A074 File Offset: 0x00009074
		public void SetKeepOldFiles(bool keepExistingFiles)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("TarArchive");
			}
			this.keepOldFiles = keepExistingFiles;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000A09C File Offset: 0x0000909C
		// (set) Token: 0x06000178 RID: 376 RVA: 0x0000A0C4 File Offset: 0x000090C4
		public bool AsciiTranslate
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				return this.asciiTranslate;
			}
			set
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				this.asciiTranslate = value;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000A0EC File Offset: 0x000090EC
		[Obsolete("Use the AsciiTranslate property")]
		public void SetAsciiTranslation(bool translateAsciiFiles)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("TarArchive");
			}
			this.asciiTranslate = translateAsciiFiles;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000A114 File Offset: 0x00009114
		// (set) Token: 0x0600017B RID: 379 RVA: 0x0000A13C File Offset: 0x0000913C
		public string PathPrefix
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				return this.pathPrefix;
			}
			set
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				this.pathPrefix = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000A164 File Offset: 0x00009164
		// (set) Token: 0x0600017D RID: 381 RVA: 0x0000A18C File Offset: 0x0000918C
		public string RootPath
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				return this.rootPath;
			}
			set
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				this.rootPath = value;
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000A1B4 File Offset: 0x000091B4
		public void SetUserInfo(int userId, string userName, int groupId, string groupName)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("TarArchive");
			}
			this.userId = userId;
			this.userName = userName;
			this.groupId = groupId;
			this.groupName = groupName;
			this.applyUserInfoOverrides = true;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000A1F8 File Offset: 0x000091F8
		// (set) Token: 0x06000180 RID: 384 RVA: 0x0000A220 File Offset: 0x00009220
		public bool ApplyUserInfoOverrides
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				return this.applyUserInfoOverrides;
			}
			set
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				this.applyUserInfoOverrides = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000A248 File Offset: 0x00009248
		public int UserId
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				return this.userId;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000A270 File Offset: 0x00009270
		public string UserName
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				return this.userName;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000183 RID: 387 RVA: 0x0000A298 File Offset: 0x00009298
		public int GroupId
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				return this.groupId;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000A2C0 File Offset: 0x000092C0
		public string GroupName
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				return this.groupName;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000A2E8 File Offset: 0x000092E8
		public int RecordSize
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("TarArchive");
				}
				if (this.tarIn != null)
				{
					return this.tarIn.RecordSize;
				}
				if (this.tarOut != null)
				{
					return this.tarOut.RecordSize;
				}
				return 10240;
			}
		}

		// Token: 0x1700004D RID: 77
		// (set) Token: 0x06000186 RID: 390 RVA: 0x0000A338 File Offset: 0x00009338
		public bool IsStreamOwner
		{
			set
			{
				if (this.tarIn != null)
				{
					this.tarIn.IsStreamOwner = value;
					return;
				}
				this.tarOut.IsStreamOwner = value;
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000A368 File Offset: 0x00009368
		[Obsolete("Use Close instead")]
		public void CloseArchive()
		{
			this.Close();
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000A37C File Offset: 0x0000937C
		public void ListContents()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("TarArchive");
			}
			for (;;)
			{
				TarEntry nextEntry = this.tarIn.GetNextEntry();
				if (nextEntry == null)
				{
					break;
				}
				this.OnProgressMessageEvent(nextEntry, null);
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000A3B8 File Offset: 0x000093B8
		public void ExtractContents(string destinationDirectory)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("TarArchive");
			}
			for (;;)
			{
				TarEntry nextEntry = this.tarIn.GetNextEntry();
				if (nextEntry == null)
				{
					break;
				}
				this.ExtractEntry(destinationDirectory, nextEntry);
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000A3F4 File Offset: 0x000093F4
		private void ExtractEntry(string destDir, TarEntry entry)
		{
			this.OnProgressMessageEvent(entry, null);
			string text = entry.Name;
			if (Path.IsPathRooted(text))
			{
				text = text.Substring(Path.GetPathRoot(text).Length);
			}
			text = text.Replace('/', Path.DirectorySeparatorChar);
			string text2 = Path.Combine(destDir, text);
			if (entry.IsDirectory)
			{
				TarArchive.EnsureDirectoryExists(text2);
				return;
			}
			string directoryName = Path.GetDirectoryName(text2);
			TarArchive.EnsureDirectoryExists(directoryName);
			bool flag = true;
			FileInfo fileInfo = new FileInfo(text2);
			if (fileInfo.Exists)
			{
				if (this.keepOldFiles)
				{
					this.OnProgressMessageEvent(entry, "Destination file already exists");
					flag = false;
				}
				else if ((fileInfo.Attributes & FileAttributes.ReadOnly) != (FileAttributes)0)
				{
					this.OnProgressMessageEvent(entry, "Destination file already exists, and is read-only");
					flag = false;
				}
			}
			if (flag)
			{
				bool flag2 = false;
				Stream stream = File.Create(text2);
				if (this.asciiTranslate)
				{
					flag2 = !TarArchive.IsBinary(text2);
				}
				StreamWriter streamWriter = null;
				if (flag2)
				{
					streamWriter = new StreamWriter(stream);
				}
				byte[] array = new byte[32768];
				for (;;)
				{
					int num = this.tarIn.Read(array, 0, array.Length);
					if (num <= 0)
					{
						break;
					}
					if (flag2)
					{
						int num2 = 0;
						for (int i = 0; i < num; i++)
						{
							if (array[i] == 10)
							{
								string @string = Encoding.ASCII.GetString(array, num2, i - num2);
								streamWriter.WriteLine(@string);
								num2 = i + 1;
							}
						}
					}
					else
					{
						stream.Write(array, 0, num);
					}
				}
				if (flag2)
				{
					streamWriter.Close();
					return;
				}
				stream.Close();
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000A564 File Offset: 0x00009564
		public void WriteEntry(TarEntry sourceEntry, bool recurse)
		{
			if (sourceEntry == null)
			{
				throw new ArgumentNullException("sourceEntry");
			}
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("TarArchive");
			}
			try
			{
				if (recurse)
				{
					TarHeader.SetValueDefaults(sourceEntry.UserId, sourceEntry.UserName, sourceEntry.GroupId, sourceEntry.GroupName);
				}
				this.WriteEntryCore(sourceEntry, recurse);
			}
			finally
			{
				if (recurse)
				{
					TarHeader.RestoreSetValues();
				}
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000A5E4 File Offset: 0x000095E4
		private void WriteEntryCore(TarEntry sourceEntry, bool recurse)
		{
			string text = null;
			string text2 = sourceEntry.File;
			TarEntry tarEntry = (TarEntry)sourceEntry.Clone();
			if (this.applyUserInfoOverrides)
			{
				tarEntry.GroupId = this.groupId;
				tarEntry.GroupName = this.groupName;
				tarEntry.UserId = this.userId;
				tarEntry.UserName = this.userName;
			}
			this.OnProgressMessageEvent(tarEntry, null);
			if (this.asciiTranslate && !tarEntry.IsDirectory && !TarArchive.IsBinary(text2))
			{
				text = Path.GetTempFileName();
				using (StreamReader streamReader = File.OpenText(text2))
				{
					using (Stream stream = File.Create(text))
					{
						for (;;)
						{
							string text3 = streamReader.ReadLine();
							if (text3 == null)
							{
								break;
							}
							byte[] bytes = Encoding.ASCII.GetBytes(text3);
							stream.Write(bytes, 0, bytes.Length);
							stream.WriteByte(10);
						}
						stream.Flush();
					}
				}
				tarEntry.Size = new FileInfo(text).Length;
				text2 = text;
			}
			string text4 = null;
			if (this.rootPath != null && tarEntry.Name.StartsWith(this.rootPath))
			{
				text4 = tarEntry.Name.Substring(this.rootPath.Length + 1);
			}
			if (this.pathPrefix != null)
			{
				text4 = ((text4 == null) ? (this.pathPrefix + "/" + tarEntry.Name) : (this.pathPrefix + "/" + text4));
			}
			if (text4 != null)
			{
				tarEntry.Name = text4;
			}
			this.tarOut.PutNextEntry(tarEntry);
			if (tarEntry.IsDirectory)
			{
				if (recurse)
				{
					TarEntry[] directoryEntries = tarEntry.GetDirectoryEntries();
					for (int i = 0; i < directoryEntries.Length; i++)
					{
						this.WriteEntryCore(directoryEntries[i], recurse);
					}
					return;
				}
			}
			else
			{
				using (Stream stream2 = File.OpenRead(text2))
				{
					byte[] array = new byte[32768];
					for (;;)
					{
						int num = stream2.Read(array, 0, array.Length);
						if (num <= 0)
						{
							break;
						}
						this.tarOut.Write(array, 0, num);
					}
				}
				if (text != null && text.Length > 0)
				{
					File.Delete(text);
				}
				this.tarOut.CloseEntry();
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000A850 File Offset: 0x00009850
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000A86C File Offset: 0x0000986C
		protected virtual void Dispose(bool disposing)
		{
			if (!this.isDisposed)
			{
				this.isDisposed = true;
				if (disposing)
				{
					if (this.tarOut != null)
					{
						this.tarOut.Flush();
						this.tarOut.Close();
					}
					if (this.tarIn != null)
					{
						this.tarIn.Close();
					}
				}
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000A8BC File Offset: 0x000098BC
		public virtual void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000A8D0 File Offset: 0x000098D0
		~TarArchive()
		{
			this.Dispose(false);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000A90C File Offset: 0x0000990C
		private static void EnsureDirectoryExists(string directoryName)
		{
			if (!Directory.Exists(directoryName))
			{
				try
				{
					Directory.CreateDirectory(directoryName);
				}
				catch (Exception ex)
				{
					throw new TarException("Exception creating directory '" + directoryName + "', " + ex.Message, ex);
				}
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000A964 File Offset: 0x00009964
		private static bool IsBinary(string filename)
		{
			using (FileStream fileStream = File.OpenRead(filename))
			{
				int num = Math.Min(4096, (int)fileStream.Length);
				byte[] array = new byte[num];
				int num2 = fileStream.Read(array, 0, num);
				for (int i = 0; i < num2; i++)
				{
					byte b = array[i];
					if (b < 8 || (b > 13 && b < 32) || b == 255)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x040000CC RID: 204
		private bool keepOldFiles;

		// Token: 0x040000CD RID: 205
		private bool asciiTranslate;

		// Token: 0x040000CE RID: 206
		private int userId;

		// Token: 0x040000CF RID: 207
		private string userName = string.Empty;

		// Token: 0x040000D0 RID: 208
		private int groupId;

		// Token: 0x040000D1 RID: 209
		private string groupName = string.Empty;

		// Token: 0x040000D2 RID: 210
		private string rootPath;

		// Token: 0x040000D3 RID: 211
		private string pathPrefix;

		// Token: 0x040000D4 RID: 212
		private bool applyUserInfoOverrides;

		// Token: 0x040000D5 RID: 213
		private TarInputStream tarIn;

		// Token: 0x040000D6 RID: 214
		private TarOutputStream tarOut;

		// Token: 0x040000D7 RID: 215
		private bool isDisposed;
	}
}
