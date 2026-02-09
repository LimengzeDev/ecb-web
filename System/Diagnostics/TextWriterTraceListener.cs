using System;
using System.IO;
using System.Security.Permissions;
using System.Text;

namespace System.Diagnostics
{
	// Token: 0x020004AA RID: 1194
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public class TextWriterTraceListener : TraceListener
	{
		// Token: 0x06002C35 RID: 11317 RVA: 0x000C72C8 File Offset: 0x000C54C8
		public TextWriterTraceListener()
		{
		}

		// Token: 0x06002C36 RID: 11318 RVA: 0x000C72D0 File Offset: 0x000C54D0
		public TextWriterTraceListener(Stream stream) : this(stream, string.Empty)
		{
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x000C72DE File Offset: 0x000C54DE
		public TextWriterTraceListener(Stream stream, string name) : base(name)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.writer = new StreamWriter(stream);
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x000C7301 File Offset: 0x000C5501
		public TextWriterTraceListener(TextWriter writer) : this(writer, string.Empty)
		{
		}

		// Token: 0x06002C39 RID: 11321 RVA: 0x000C730F File Offset: 0x000C550F
		public TextWriterTraceListener(TextWriter writer, string name) : base(name)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.writer = writer;
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x000C732D File Offset: 0x000C552D
		public TextWriterTraceListener(string fileName)
		{
			this.fileName = fileName;
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x000C733C File Offset: 0x000C553C
		public TextWriterTraceListener(string fileName, string name) : base(name)
		{
			this.fileName = fileName;
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06002C3C RID: 11324 RVA: 0x000C734C File Offset: 0x000C554C
		// (set) Token: 0x06002C3D RID: 11325 RVA: 0x000C735B File Offset: 0x000C555B
		public TextWriter Writer
		{
			get
			{
				this.EnsureWriter();
				return this.writer;
			}
			set
			{
				this.writer = value;
			}
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x000C7364 File Offset: 0x000C5564
		public override void Close()
		{
			if (this.writer != null)
			{
				try
				{
					this.writer.Close();
				}
				catch (ObjectDisposedException)
				{
				}
			}
			this.writer = null;
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x000C73A0 File Offset: 0x000C55A0
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.Close();
				}
				else
				{
					if (this.writer != null)
					{
						try
						{
							this.writer.Close();
						}
						catch (ObjectDisposedException)
						{
						}
					}
					this.writer = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x000C7400 File Offset: 0x000C5600
		public override void Flush()
		{
			if (!this.EnsureWriter())
			{
				return;
			}
			try
			{
				this.writer.Flush();
			}
			catch (ObjectDisposedException)
			{
			}
		}

		// Token: 0x06002C41 RID: 11329 RVA: 0x000C7438 File Offset: 0x000C5638
		public override void Write(string message)
		{
			if (!this.EnsureWriter())
			{
				return;
			}
			if (base.NeedIndent)
			{
				this.WriteIndent();
			}
			try
			{
				this.writer.Write(message);
			}
			catch (ObjectDisposedException)
			{
			}
		}

		// Token: 0x06002C42 RID: 11330 RVA: 0x000C7480 File Offset: 0x000C5680
		public override void WriteLine(string message)
		{
			if (!this.EnsureWriter())
			{
				return;
			}
			if (base.NeedIndent)
			{
				this.WriteIndent();
			}
			try
			{
				this.writer.WriteLine(message);
				base.NeedIndent = true;
			}
			catch (ObjectDisposedException)
			{
			}
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x000C74D0 File Offset: 0x000C56D0
		private static Encoding GetEncodingWithFallback(Encoding encoding)
		{
			Encoding encoding2 = (Encoding)encoding.Clone();
			encoding2.EncoderFallback = EncoderFallback.ReplacementFallback;
			encoding2.DecoderFallback = DecoderFallback.ReplacementFallback;
			return encoding2;
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x000C7500 File Offset: 0x000C5700
		internal bool EnsureWriter()
		{
			bool flag = true;
			if (this.writer == null)
			{
				flag = false;
				if (this.fileName == null)
				{
					return flag;
				}
				Encoding encodingWithFallback = TextWriterTraceListener.GetEncodingWithFallback(new UTF8Encoding(false));
				string path = Path.GetFullPath(this.fileName);
				string directoryName = Path.GetDirectoryName(path);
				string text = Path.GetFileName(path);
				for (int i = 0; i < 2; i++)
				{
					try
					{
						this.writer = new StreamWriter(path, true, encodingWithFallback, 4096);
						flag = true;
						break;
					}
					catch (IOException)
					{
						text = Guid.NewGuid().ToString() + text;
						path = Path.Combine(directoryName, text);
					}
					catch (UnauthorizedAccessException)
					{
						break;
					}
					catch (Exception)
					{
						break;
					}
				}
				if (!flag)
				{
					this.fileName = null;
				}
			}
			return flag;
		}

		// Token: 0x040026AA RID: 9898
		internal TextWriter writer;

		// Token: 0x040026AB RID: 9899
		private string fileName;
	}
}
