using System;
using System.Reflection;
using System.Web;

namespace CKFinder.Utils
{
	// Token: 0x0200001D RID: 29
	public class StopAppDomainRestartModule : IHttpModule
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00006638 File Offset: 0x00005638
		public void Init(HttpApplication context)
		{
			PropertyInfo property = typeof(HttpRuntime).GetProperty("FileChangesMonitor", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			object value = property.GetValue(null, null);
			FieldInfo field = value.GetType().GetField("_dirMonSubdirs", BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.NonPublic);
			object value2 = field.GetValue(value);
			MethodInfo method = value2.GetType().GetMethod("StopMonitoring", BindingFlags.Instance | BindingFlags.NonPublic);
			method.Invoke(value2, new object[0]);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000066A4 File Offset: 0x000056A4
		public void Dispose()
		{
		}
	}
}
