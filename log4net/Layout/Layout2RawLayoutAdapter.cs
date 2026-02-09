using System;
using System.Globalization;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x02000090 RID: 144
	public class Layout2RawLayoutAdapter : IRawLayout
	{
		// Token: 0x06000494 RID: 1172 RVA: 0x00012F46 File Offset: 0x00011F46
		public Layout2RawLayoutAdapter(ILayout layout)
		{
			this.m_layout = layout;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00012F58 File Offset: 0x00011F58
		public virtual object Format(LoggingEvent loggingEvent)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.m_layout.Format(stringWriter, loggingEvent);
			return stringWriter.ToString();
		}

		// Token: 0x040001FC RID: 508
		private ILayout m_layout;
	}
}
