using System;
using log4net.Appender;

namespace log4net.Core
{
	// Token: 0x02000014 RID: 20
	public interface IAppenderAttachable
	{
		// Token: 0x060000D1 RID: 209
		void AddAppender(IAppender appender);

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000D2 RID: 210
		AppenderCollection Appenders { get; }

		// Token: 0x060000D3 RID: 211
		IAppender GetAppender(string name);

		// Token: 0x060000D4 RID: 212
		void RemoveAllAppenders();

		// Token: 0x060000D5 RID: 213
		IAppender RemoveAppender(IAppender appender);

		// Token: 0x060000D6 RID: 214
		IAppender RemoveAppender(string name);
	}
}
