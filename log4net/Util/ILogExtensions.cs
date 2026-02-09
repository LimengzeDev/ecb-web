using System;

namespace log4net.Util
{
	// Token: 0x020000E9 RID: 233
	public static class ILogExtensions
	{
		// Token: 0x060006E8 RID: 1768 RVA: 0x0001B57C File Offset: 0x0001A57C
		public static void DebugExt(this ILog logger, Func<object> callback)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.Debug(callback());
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0001B5D0 File Offset: 0x0001A5D0
		public static void DebugExt(this ILog logger, Func<object> callback, Exception exception)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.Debug(callback(), exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0001B624 File Offset: 0x0001A624
		public static void DebugExt(this ILog logger, object message)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.Debug(message);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0001B674 File Offset: 0x0001A674
		public static void DebugExt(this ILog logger, object message, Exception exception)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.Debug(message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0001B6C4 File Offset: 0x0001A6C4
		public static void DebugFormatExt(this ILog logger, string format, object arg0)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat(format, arg0);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0001B714 File Offset: 0x0001A714
		public static void DebugFormatExt(this ILog logger, string format, params object[] args)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat(format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0001B764 File Offset: 0x0001A764
		public static void DebugFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat(provider, format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0001B7B4 File Offset: 0x0001A7B4
		public static void DebugFormatExt(this ILog logger, string format, object arg0, object arg1)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat(format, arg0, arg1);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0001B804 File Offset: 0x0001A804
		public static void DebugFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
		{
			try
			{
				if (logger.IsDebugEnabled)
				{
					logger.DebugFormat(format, arg0, arg1, arg2);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0001B858 File Offset: 0x0001A858
		public static void InfoExt(this ILog logger, Func<object> callback)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.Info(callback());
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0001B8AC File Offset: 0x0001A8AC
		public static void InfoExt(this ILog logger, Func<object> callback, Exception exception)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.Info(callback(), exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0001B900 File Offset: 0x0001A900
		public static void InfoExt(this ILog logger, object message)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.Info(message);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0001B950 File Offset: 0x0001A950
		public static void InfoExt(this ILog logger, object message, Exception exception)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.Info(message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0001B9A0 File Offset: 0x0001A9A0
		public static void InfoFormatExt(this ILog logger, string format, object arg0)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.InfoFormat(format, arg0);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0001B9F0 File Offset: 0x0001A9F0
		public static void InfoFormatExt(this ILog logger, string format, params object[] args)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.InfoFormat(format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001BA40 File Offset: 0x0001AA40
		public static void InfoFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.InfoFormat(provider, format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001BA90 File Offset: 0x0001AA90
		public static void InfoFormatExt(this ILog logger, string format, object arg0, object arg1)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.InfoFormat(format, arg0, arg1);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001BAE0 File Offset: 0x0001AAE0
		public static void InfoFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
		{
			try
			{
				if (logger.IsInfoEnabled)
				{
					logger.InfoFormat(format, arg0, arg1, arg2);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0001BB34 File Offset: 0x0001AB34
		public static void WarnExt(this ILog logger, Func<object> callback)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.Warn(callback());
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0001BB88 File Offset: 0x0001AB88
		public static void WarnExt(this ILog logger, Func<object> callback, Exception exception)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.Warn(callback(), exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0001BBDC File Offset: 0x0001ABDC
		public static void WarnExt(this ILog logger, object message)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.Warn(message);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0001BC2C File Offset: 0x0001AC2C
		public static void WarnExt(this ILog logger, object message, Exception exception)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.Warn(message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0001BC7C File Offset: 0x0001AC7C
		public static void WarnFormatExt(this ILog logger, string format, object arg0)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.WarnFormat(format, arg0);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0001BCCC File Offset: 0x0001ACCC
		public static void WarnFormatExt(this ILog logger, string format, params object[] args)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.WarnFormat(format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0001BD1C File Offset: 0x0001AD1C
		public static void WarnFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.WarnFormat(provider, format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0001BD6C File Offset: 0x0001AD6C
		public static void WarnFormatExt(this ILog logger, string format, object arg0, object arg1)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.WarnFormat(format, arg0, arg1);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0001BDBC File Offset: 0x0001ADBC
		public static void WarnFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
		{
			try
			{
				if (logger.IsWarnEnabled)
				{
					logger.WarnFormat(format, arg0, arg1, arg2);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001BE10 File Offset: 0x0001AE10
		public static void ErrorExt(this ILog logger, Func<object> callback)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.Error(callback());
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0001BE64 File Offset: 0x0001AE64
		public static void ErrorExt(this ILog logger, Func<object> callback, Exception exception)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.Error(callback(), exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0001BEB8 File Offset: 0x0001AEB8
		public static void ErrorExt(this ILog logger, object message)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.Error(message);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0001BF08 File Offset: 0x0001AF08
		public static void ErrorExt(this ILog logger, object message, Exception exception)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.Error(message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0001BF58 File Offset: 0x0001AF58
		public static void ErrorFormatExt(this ILog logger, string format, object arg0)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.ErrorFormat(format, arg0);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0001BFA8 File Offset: 0x0001AFA8
		public static void ErrorFormatExt(this ILog logger, string format, params object[] args)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.ErrorFormat(format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0001BFF8 File Offset: 0x0001AFF8
		public static void ErrorFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.ErrorFormat(provider, format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0001C048 File Offset: 0x0001B048
		public static void ErrorFormatExt(this ILog logger, string format, object arg0, object arg1)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.ErrorFormat(format, arg0, arg1);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0001C098 File Offset: 0x0001B098
		public static void ErrorFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
		{
			try
			{
				if (logger.IsErrorEnabled)
				{
					logger.ErrorFormat(format, arg0, arg1, arg2);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0001C0EC File Offset: 0x0001B0EC
		public static void FatalExt(this ILog logger, Func<object> callback)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.Fatal(callback());
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0001C140 File Offset: 0x0001B140
		public static void FatalExt(this ILog logger, Func<object> callback, Exception exception)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.Fatal(callback(), exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0001C194 File Offset: 0x0001B194
		public static void FatalExt(this ILog logger, object message)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.Fatal(message);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0001C1E4 File Offset: 0x0001B1E4
		public static void FatalExt(this ILog logger, object message, Exception exception)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.Fatal(message, exception);
				}
			}
			catch (Exception exception2)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception2);
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0001C234 File Offset: 0x0001B234
		public static void FatalFormatExt(this ILog logger, string format, object arg0)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.FatalFormat(format, arg0);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0001C284 File Offset: 0x0001B284
		public static void FatalFormatExt(this ILog logger, string format, params object[] args)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.FatalFormat(format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0001C2D4 File Offset: 0x0001B2D4
		public static void FatalFormatExt(this ILog logger, IFormatProvider provider, string format, params object[] args)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.FatalFormat(provider, format, args);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0001C324 File Offset: 0x0001B324
		public static void FatalFormatExt(this ILog logger, string format, object arg0, object arg1)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.FatalFormat(format, arg0, arg1);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0001C374 File Offset: 0x0001B374
		public static void FatalFormatExt(this ILog logger, string format, object arg0, object arg1, object arg2)
		{
			try
			{
				if (logger.IsFatalEnabled)
				{
					logger.FatalFormat(format, arg0, arg1, arg2);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(ILogExtensions.declaringType, "Exception while logging", exception);
			}
		}

		// Token: 0x040002A5 RID: 677
		private static readonly Type declaringType = typeof(ILogExtensions);
	}
}
