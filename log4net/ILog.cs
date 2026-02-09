using System;
using log4net.Core;

namespace log4net
{
	// Token: 0x02000070 RID: 112
	public interface ILog : ILoggerWrapper
	{
		// Token: 0x060003BC RID: 956
		void Debug(object message);

		// Token: 0x060003BD RID: 957
		void Debug(object message, Exception exception);

		// Token: 0x060003BE RID: 958
		void DebugFormat(string format, params object[] args);

		// Token: 0x060003BF RID: 959
		void DebugFormat(string format, object arg0);

		// Token: 0x060003C0 RID: 960
		void DebugFormat(string format, object arg0, object arg1);

		// Token: 0x060003C1 RID: 961
		void DebugFormat(string format, object arg0, object arg1, object arg2);

		// Token: 0x060003C2 RID: 962
		void DebugFormat(IFormatProvider provider, string format, params object[] args);

		// Token: 0x060003C3 RID: 963
		void Info(object message);

		// Token: 0x060003C4 RID: 964
		void Info(object message, Exception exception);

		// Token: 0x060003C5 RID: 965
		void InfoFormat(string format, params object[] args);

		// Token: 0x060003C6 RID: 966
		void InfoFormat(string format, object arg0);

		// Token: 0x060003C7 RID: 967
		void InfoFormat(string format, object arg0, object arg1);

		// Token: 0x060003C8 RID: 968
		void InfoFormat(string format, object arg0, object arg1, object arg2);

		// Token: 0x060003C9 RID: 969
		void InfoFormat(IFormatProvider provider, string format, params object[] args);

		// Token: 0x060003CA RID: 970
		void Warn(object message);

		// Token: 0x060003CB RID: 971
		void Warn(object message, Exception exception);

		// Token: 0x060003CC RID: 972
		void WarnFormat(string format, params object[] args);

		// Token: 0x060003CD RID: 973
		void WarnFormat(string format, object arg0);

		// Token: 0x060003CE RID: 974
		void WarnFormat(string format, object arg0, object arg1);

		// Token: 0x060003CF RID: 975
		void WarnFormat(string format, object arg0, object arg1, object arg2);

		// Token: 0x060003D0 RID: 976
		void WarnFormat(IFormatProvider provider, string format, params object[] args);

		// Token: 0x060003D1 RID: 977
		void Error(object message);

		// Token: 0x060003D2 RID: 978
		void Error(object message, Exception exception);

		// Token: 0x060003D3 RID: 979
		void ErrorFormat(string format, params object[] args);

		// Token: 0x060003D4 RID: 980
		void ErrorFormat(string format, object arg0);

		// Token: 0x060003D5 RID: 981
		void ErrorFormat(string format, object arg0, object arg1);

		// Token: 0x060003D6 RID: 982
		void ErrorFormat(string format, object arg0, object arg1, object arg2);

		// Token: 0x060003D7 RID: 983
		void ErrorFormat(IFormatProvider provider, string format, params object[] args);

		// Token: 0x060003D8 RID: 984
		void Fatal(object message);

		// Token: 0x060003D9 RID: 985
		void Fatal(object message, Exception exception);

		// Token: 0x060003DA RID: 986
		void FatalFormat(string format, params object[] args);

		// Token: 0x060003DB RID: 987
		void FatalFormat(string format, object arg0);

		// Token: 0x060003DC RID: 988
		void FatalFormat(string format, object arg0, object arg1);

		// Token: 0x060003DD RID: 989
		void FatalFormat(string format, object arg0, object arg1, object arg2);

		// Token: 0x060003DE RID: 990
		void FatalFormat(IFormatProvider provider, string format, params object[] args);

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060003DF RID: 991
		bool IsDebugEnabled { get; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060003E0 RID: 992
		bool IsInfoEnabled { get; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060003E1 RID: 993
		bool IsWarnEnabled { get; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060003E2 RID: 994
		bool IsErrorEnabled { get; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060003E3 RID: 995
		bool IsFatalEnabled { get; }
	}
}
