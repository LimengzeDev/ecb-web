using System;
using System.IO;
using log4net.Core;
using log4net.Layout;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x02000020 RID: 32
	public class TextWriterAppender : AppenderSkeleton
	{
		// Token: 0x0600011B RID: 283 RVA: 0x00005AAA File Offset: 0x00004AAA
		public TextWriterAppender()
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00005ABC File Offset: 0x00004ABC
		[Obsolete("Instead use the default constructor and set the Layout & Writer properties")]
		public TextWriterAppender(ILayout layout, Stream os) : this(layout, new StreamWriter(os))
		{
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00005ACE File Offset: 0x00004ACE
		[Obsolete("Instead use the default constructor and set the Layout & Writer properties")]
		public TextWriterAppender(ILayout layout, TextWriter writer)
		{
			this.Layout = layout;
			this.Writer = writer;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00005AF0 File Offset: 0x00004AF0
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00005B08 File Offset: 0x00004B08
		public bool ImmediateFlush
		{
			get
			{
				return this.m_immediateFlush;
			}
			set
			{
				this.m_immediateFlush = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00005B14 File Offset: 0x00004B14
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00005B2C File Offset: 0x00004B2C
		public virtual TextWriter Writer
		{
			get
			{
				return this.m_qtw;
			}
			set
			{
				lock (this)
				{
					this.Reset();
					if (value != null)
					{
						this.m_qtw = new QuietTextWriter(value, this.ErrorHandler);
						this.WriteHeader();
					}
				}
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005B98 File Offset: 0x00004B98
		protected override bool PreAppendCheck()
		{
			bool result;
			if (!base.PreAppendCheck())
			{
				result = false;
			}
			else
			{
				if (this.m_qtw == null)
				{
					this.PrepareWriter();
					if (this.m_qtw == null)
					{
						this.ErrorHandler.Error("No output stream or file set for the appender named [" + base.Name + "].");
						return false;
					}
				}
				if (this.m_qtw.Closed)
				{
					this.ErrorHandler.Error("Output stream for appender named [" + base.Name + "] has been closed.");
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005C44 File Offset: 0x00004C44
		protected override void Append(LoggingEvent loggingEvent)
		{
			base.RenderLoggingEvent(this.m_qtw, loggingEvent);
			if (this.m_immediateFlush)
			{
				this.m_qtw.Flush();
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005C7C File Offset: 0x00004C7C
		protected override void Append(LoggingEvent[] loggingEvents)
		{
			foreach (LoggingEvent loggingEvent in loggingEvents)
			{
				base.RenderLoggingEvent(this.m_qtw, loggingEvent);
			}
			if (this.m_immediateFlush)
			{
				this.m_qtw.Flush();
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005CD0 File Offset: 0x00004CD0
		protected override void OnClose()
		{
			lock (this)
			{
				this.Reset();
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00005D18 File Offset: 0x00004D18
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00005D30 File Offset: 0x00004D30
		public override IErrorHandler ErrorHandler
		{
			get
			{
				return base.ErrorHandler;
			}
			set
			{
				lock (this)
				{
					if (value == null)
					{
						LogLog.Warn(TextWriterAppender.declaringType, "TextWriterAppender: You have tried to set a null error-handler.");
					}
					else
					{
						base.ErrorHandler = value;
						if (this.m_qtw != null)
						{
							this.m_qtw.ErrorHandler = value;
						}
					}
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00005DB8 File Offset: 0x00004DB8
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00005DCB File Offset: 0x00004DCB
		protected virtual void WriteFooterAndCloseWriter()
		{
			this.WriteFooter();
			this.CloseWriter();
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00005DDC File Offset: 0x00004DDC
		protected virtual void CloseWriter()
		{
			if (this.m_qtw != null)
			{
				try
				{
					this.m_qtw.Close();
				}
				catch (Exception e)
				{
					this.ErrorHandler.Error("Could not close writer [" + this.m_qtw + "]", e);
				}
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00005E44 File Offset: 0x00004E44
		protected virtual void Reset()
		{
			this.WriteFooterAndCloseWriter();
			this.m_qtw = null;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00005E58 File Offset: 0x00004E58
		protected virtual void WriteFooter()
		{
			if (this.Layout != null && this.m_qtw != null && !this.m_qtw.Closed)
			{
				string footer = this.Layout.Footer;
				if (footer != null)
				{
					this.m_qtw.Write(footer);
				}
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00005EB0 File Offset: 0x00004EB0
		protected virtual void WriteHeader()
		{
			if (this.Layout != null && this.m_qtw != null && !this.m_qtw.Closed)
			{
				string header = this.Layout.Header;
				if (header != null)
				{
					this.m_qtw.Write(header);
				}
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00005F06 File Offset: 0x00004F06
		protected virtual void PrepareWriter()
		{
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00005F0C File Offset: 0x00004F0C
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00005F24 File Offset: 0x00004F24
		protected QuietTextWriter QuietWriter
		{
			get
			{
				return this.m_qtw;
			}
			set
			{
				this.m_qtw = value;
			}
		}

		// Token: 0x04000082 RID: 130
		private QuietTextWriter m_qtw;

		// Token: 0x04000083 RID: 131
		private bool m_immediateFlush = true;

		// Token: 0x04000084 RID: 132
		private static readonly Type declaringType = typeof(TextWriterAppender);
	}
}
