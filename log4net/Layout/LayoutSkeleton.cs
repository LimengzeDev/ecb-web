using System;
using System.Globalization;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x0200008B RID: 139
	public abstract class LayoutSkeleton : ILayout, IOptionHandler
	{
		// Token: 0x06000476 RID: 1142
		public abstract void ActivateOptions();

		// Token: 0x06000477 RID: 1143
		public abstract void Format(TextWriter writer, LoggingEvent loggingEvent);

		// Token: 0x06000478 RID: 1144 RVA: 0x0001252C File Offset: 0x0001152C
		public string Format(LoggingEvent loggingEvent)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.Format(stringWriter, loggingEvent);
			return stringWriter.ToString();
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00012558 File Offset: 0x00011558
		public virtual string ContentType
		{
			get
			{
				return "text/plain";
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00012570 File Offset: 0x00011570
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00012588 File Offset: 0x00011588
		public virtual string Header
		{
			get
			{
				return this.m_header;
			}
			set
			{
				this.m_header = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00012594 File Offset: 0x00011594
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x000125AC File Offset: 0x000115AC
		public virtual string Footer
		{
			get
			{
				return this.m_footer;
			}
			set
			{
				this.m_footer = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x000125B8 File Offset: 0x000115B8
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x000125D0 File Offset: 0x000115D0
		public virtual bool IgnoresException
		{
			get
			{
				return this.m_ignoresException;
			}
			set
			{
				this.m_ignoresException = value;
			}
		}

		// Token: 0x040001F1 RID: 497
		private string m_header = null;

		// Token: 0x040001F2 RID: 498
		private string m_footer = null;

		// Token: 0x040001F3 RID: 499
		private bool m_ignoresException = true;
	}
}
