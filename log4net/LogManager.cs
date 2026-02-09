using System;
using System.Reflection;
using log4net.Core;
using log4net.Repository;

namespace log4net
{
	// Token: 0x020000B7 RID: 183
	public sealed class LogManager
	{
		// Token: 0x06000519 RID: 1305 RVA: 0x00014C9E File Offset: 0x00013C9E
		private LogManager()
		{
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00014CAC File Offset: 0x00013CAC
		public static ILog Exists(string name)
		{
			return LogManager.Exists(Assembly.GetCallingAssembly(), name);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00014CCC File Offset: 0x00013CCC
		public static ILog Exists(string repository, string name)
		{
			return LogManager.WrapLogger(LoggerManager.Exists(repository, name));
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00014CEC File Offset: 0x00013CEC
		public static ILog Exists(Assembly repositoryAssembly, string name)
		{
			return LogManager.WrapLogger(LoggerManager.Exists(repositoryAssembly, name));
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00014D0C File Offset: 0x00013D0C
		public static ILog[] GetCurrentLoggers()
		{
			return LogManager.GetCurrentLoggers(Assembly.GetCallingAssembly());
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00014D28 File Offset: 0x00013D28
		public static ILog[] GetCurrentLoggers(string repository)
		{
			return LogManager.WrapLoggers(LoggerManager.GetCurrentLoggers(repository));
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00014D48 File Offset: 0x00013D48
		public static ILog[] GetCurrentLoggers(Assembly repositoryAssembly)
		{
			return LogManager.WrapLoggers(LoggerManager.GetCurrentLoggers(repositoryAssembly));
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00014D68 File Offset: 0x00013D68
		public static ILog GetLogger(string name)
		{
			return LogManager.GetLogger(Assembly.GetCallingAssembly(), name);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00014D88 File Offset: 0x00013D88
		public static ILog GetLogger(string repository, string name)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repository, name));
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00014DA8 File Offset: 0x00013DA8
		public static ILog GetLogger(Assembly repositoryAssembly, string name)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repositoryAssembly, name));
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00014DC8 File Offset: 0x00013DC8
		public static ILog GetLogger(Type type)
		{
			return LogManager.GetLogger(Assembly.GetCallingAssembly(), type.FullName);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00014DEC File Offset: 0x00013DEC
		public static ILog GetLogger(string repository, Type type)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repository, type));
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00014E0C File Offset: 0x00013E0C
		public static ILog GetLogger(Assembly repositoryAssembly, Type type)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repositoryAssembly, type));
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00014E2A File Offset: 0x00013E2A
		public static void Shutdown()
		{
			LoggerManager.Shutdown();
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00014E33 File Offset: 0x00013E33
		public static void ShutdownRepository()
		{
			LogManager.ShutdownRepository(Assembly.GetCallingAssembly());
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00014E41 File Offset: 0x00013E41
		public static void ShutdownRepository(string repository)
		{
			LoggerManager.ShutdownRepository(repository);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00014E4B File Offset: 0x00013E4B
		public static void ShutdownRepository(Assembly repositoryAssembly)
		{
			LoggerManager.ShutdownRepository(repositoryAssembly);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00014E55 File Offset: 0x00013E55
		public static void ResetConfiguration()
		{
			LogManager.ResetConfiguration(Assembly.GetCallingAssembly());
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00014E63 File Offset: 0x00013E63
		public static void ResetConfiguration(string repository)
		{
			LoggerManager.ResetConfiguration(repository);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00014E6D File Offset: 0x00013E6D
		public static void ResetConfiguration(Assembly repositoryAssembly)
		{
			LoggerManager.ResetConfiguration(repositoryAssembly);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00014E78 File Offset: 0x00013E78
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository()
		{
			return LogManager.GetRepository(Assembly.GetCallingAssembly());
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00014E94 File Offset: 0x00013E94
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(string repository)
		{
			return LogManager.GetRepository(repository);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00014EAC File Offset: 0x00013EAC
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(Assembly repositoryAssembly)
		{
			return LogManager.GetRepository(repositoryAssembly);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00014EC4 File Offset: 0x00013EC4
		public static ILoggerRepository GetRepository()
		{
			return LogManager.GetRepository(Assembly.GetCallingAssembly());
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00014EE0 File Offset: 0x00013EE0
		public static ILoggerRepository GetRepository(string repository)
		{
			return LoggerManager.GetRepository(repository);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00014EF8 File Offset: 0x00013EF8
		public static ILoggerRepository GetRepository(Assembly repositoryAssembly)
		{
			return LoggerManager.GetRepository(repositoryAssembly);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00014F10 File Offset: 0x00013F10
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Type repositoryType)
		{
			return LogManager.CreateRepository(Assembly.GetCallingAssembly(), repositoryType);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00014F30 File Offset: 0x00013F30
		public static ILoggerRepository CreateRepository(Type repositoryType)
		{
			return LogManager.CreateRepository(Assembly.GetCallingAssembly(), repositoryType);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00014F50 File Offset: 0x00013F50
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00014F68 File Offset: 0x00013F68
		public static ILoggerRepository CreateRepository(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00014F80 File Offset: 0x00013F80
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00014F9C File Offset: 0x00013F9C
		public static ILoggerRepository CreateRepository(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00014FB8 File Offset: 0x00013FB8
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00014FD4 File Offset: 0x00013FD4
		public static ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00014FF0 File Offset: 0x00013FF0
		public static ILoggerRepository[] GetAllRepositories()
		{
			return LoggerManager.GetAllRepositories();
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00015008 File Offset: 0x00014008
		private static ILog WrapLogger(ILogger logger)
		{
			return (ILog)LogManager.s_wrapperMap.GetWrapper(logger);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001502C File Offset: 0x0001402C
		private static ILog[] WrapLoggers(ILogger[] loggers)
		{
			ILog[] array = new ILog[loggers.Length];
			for (int i = 0; i < loggers.Length; i++)
			{
				array[i] = LogManager.WrapLogger(loggers[i]);
			}
			return array;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00015068 File Offset: 0x00014068
		private static ILoggerWrapper WrapperCreationHandler(ILogger logger)
		{
			return new LogImpl(logger);
		}

		// Token: 0x04000235 RID: 565
		private static readonly WrapperMap s_wrapperMap = new WrapperMap(new WrapperCreationHandler(LogManager.WrapperCreationHandler));
	}
}
