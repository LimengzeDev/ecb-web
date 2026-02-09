using System;
using System.Collections;
using System.Configuration;

namespace NPOI.Util
{
	// Token: 0x020003B5 RID: 949
	public class POILogFactory
	{
		// Token: 0x0600228E RID: 8846 RVA: 0x0006544F File Offset: 0x0006364F
		private POILogFactory()
		{
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x00065457 File Offset: 0x00063657
		public static POILogger GetLogger(Type type)
		{
			return POILogFactory.GetLogger(type.Name);
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x00065464 File Offset: 0x00063664
		public static POILogger GetLogger(string cat)
		{
			POILogger poilogger = null;
			if (POILogFactory._loggerClassName == null)
			{
				try
				{
					POILogFactory._loggerClassName = ConfigurationSettings.AppSettings["loggername"];
				}
				catch (Exception)
				{
				}
				if (POILogFactory._loggerClassName == null)
				{
					POILogFactory._loggerClassName = POILogFactory._nullLogger.GetType().Name;
				}
			}
			if (POILogFactory._loggerClassName.Equals(POILogFactory._nullLogger.GetType().Name))
			{
				return POILogFactory._nullLogger;
			}
			if (POILogFactory._loggers.ContainsKey(cat))
			{
				poilogger = (POILogger)POILogFactory._loggers[cat];
			}
			else
			{
				try
				{
					Type type = Type.GetType(POILogFactory._loggerClassName);
					poilogger = (Activator.CreateInstance(type) as POILogger);
					poilogger.Initialize(cat);
				}
				catch (Exception)
				{
					poilogger = POILogFactory._nullLogger;
				}
				POILogFactory._loggers[cat] = poilogger;
			}
			return poilogger;
		}

		// Token: 0x04001048 RID: 4168
		private static Hashtable _loggers = new Hashtable();

		// Token: 0x04001049 RID: 4169
		private static POILogger _nullLogger = new NullLogger();

		// Token: 0x0400104A RID: 4170
		private static string _loggerClassName = null;
	}
}
