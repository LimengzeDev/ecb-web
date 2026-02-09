using System;
using System.IO;
using System.Xml;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout
{
	// Token: 0x020000B3 RID: 179
	public abstract class XmlLayoutBase : LayoutSkeleton
	{
		// Token: 0x060004FB RID: 1275 RVA: 0x0001416A File Offset: 0x0001316A
		protected XmlLayoutBase() : this(false)
		{
			this.IgnoresException = false;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0001417E File Offset: 0x0001317E
		protected XmlLayoutBase(bool locationInfo)
		{
			this.IgnoresException = false;
			this.m_locationInfo = locationInfo;
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x000141AC File Offset: 0x000131AC
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x000141C4 File Offset: 0x000131C4
		public bool LocationInfo
		{
			get
			{
				return this.m_locationInfo;
			}
			set
			{
				this.m_locationInfo = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x000141D0 File Offset: 0x000131D0
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x000141E8 File Offset: 0x000131E8
		public string InvalidCharReplacement
		{
			get
			{
				return this.m_invalidCharReplacement;
			}
			set
			{
				this.m_invalidCharReplacement = value;
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000141F2 File Offset: 0x000131F2
		public override void ActivateOptions()
		{
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x000141F8 File Offset: 0x000131F8
		public override string ContentType
		{
			get
			{
				return "text/xml";
			}
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00014210 File Offset: 0x00013210
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new ProtectCloseTextWriter(writer));
			xmlTextWriter.Formatting = Formatting.None;
			xmlTextWriter.Namespaces = false;
			this.FormatXml(xmlTextWriter, loggingEvent);
			xmlTextWriter.WriteWhitespace(SystemInfo.NewLine);
			xmlTextWriter.Close();
		}

		// Token: 0x06000504 RID: 1284
		protected abstract void FormatXml(XmlWriter writer, LoggingEvent loggingEvent);

		// Token: 0x04000212 RID: 530
		private bool m_locationInfo = false;

		// Token: 0x04000213 RID: 531
		private string m_invalidCharReplacement = "?";
	}
}
