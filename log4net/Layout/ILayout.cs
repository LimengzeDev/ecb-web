using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x0200008A RID: 138
	public interface ILayout
	{
		// Token: 0x06000470 RID: 1136
		void Format(TextWriter writer, LoggingEvent loggingEvent);

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000471 RID: 1137
		string ContentType { get; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000472 RID: 1138
		string Header { get; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000473 RID: 1139
		string Footer { get; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000474 RID: 1140
		bool IgnoresException { get; }
	}
}
