using System;
using System.Collections;
using System.Configuration;

namespace NPOI.Util
{
	// Token: 0x02000595 RID: 1429
	public class POILogFactory
	{
		// Token: 0x060030B8 RID: 12472 RVA: 0x0009E328 File Offset: 0x0009C528
		private POILogFactory()
		{
		}

		// Token: 0x060030B9 RID: 12473 RVA: 0x0009E330 File Offset: 0x0009C530
		public static POILogger GetLogger(Type type)
		{
			return POILogFactory.GetLogger(type.Name);
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x0009E340 File Offset: 0x0009C540
		public static POILogger GetLogger(string cat)
		{
			POILogger poilogger = null;
			if (POILogFactory._loggerClassName == null)
			{
				try
				{
					POILogFactory._loggerClassName = ConfigurationManager.AppSettings["loggername"];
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

		// Token: 0x04001804 RID: 6148
		private static Hashtable _loggers = new Hashtable();

		// Token: 0x04001805 RID: 6149
		private static POILogger _nullLogger = new NullLogger();

		// Token: 0x04001806 RID: 6150
		private static string _loggerClassName = null;
	}
}
