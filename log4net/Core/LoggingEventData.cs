using System;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x0200006D RID: 109
	public struct LoggingEventData
	{
		// Token: 0x04000199 RID: 409
		public string LoggerName;

		// Token: 0x0400019A RID: 410
		public Level Level;

		// Token: 0x0400019B RID: 411
		public string Message;

		// Token: 0x0400019C RID: 412
		public string ThreadName;

		// Token: 0x0400019D RID: 413
		public DateTime TimeStamp;

		// Token: 0x0400019E RID: 414
		public LocationInfo LocationInfo;

		// Token: 0x0400019F RID: 415
		public string UserName;

		// Token: 0x040001A0 RID: 416
		public string Identity;

		// Token: 0x040001A1 RID: 417
		public string ExceptionString;

		// Token: 0x040001A2 RID: 418
		public string Domain;

		// Token: 0x040001A3 RID: 419
		public PropertiesDictionary Properties;
	}
}
