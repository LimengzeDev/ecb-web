using System;
using System.Globalization;
using System.Reflection;
using System.Web.Hosting;

namespace System.Web.Administration
{
	// Token: 0x020001B4 RID: 436
	[Serializable]
	internal sealed class WebAdminConfigurationHelper : MarshalByRefObject, IRegisteredObject
	{
		// Token: 0x06001680 RID: 5760 RVA: 0x000475B8 File Offset: 0x000457B8
		public WebAdminConfigurationHelper()
		{
			HostingEnvironment.RegisterObject(this);
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x000475C6 File Offset: 0x000457C6
		public VirtualDirectory GetVirtualDirectory(string path)
		{
			if (HttpRuntime.NamedPermissionSet != null)
			{
				HttpRuntime.NamedPermissionSet.PermitOnly();
			}
			return HostingEnvironment.VirtualPathProvider.GetDirectory(path);
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x000475E4 File Offset: 0x000457E4
		public object CallMembershipProviderMethod(string methodName, object[] parameters, Type[] paramTypes)
		{
			Type type = typeof(HttpContext).Assembly.GetType("System.Web.Security.Membership");
			object obj = null;
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			MethodInfo method;
			if (paramTypes != null)
			{
				method = type.GetMethod(methodName, bindingAttr, null, paramTypes, null);
			}
			else
			{
				method = type.GetMethod(methodName, bindingAttr);
			}
			if (method != null)
			{
				if (HttpRuntime.NamedPermissionSet != null)
				{
					HttpRuntime.NamedPermissionSet.PermitOnly();
				}
				obj = method.Invoke(null, parameters);
			}
			object[] array = new object[parameters.Length + 1];
			array[0] = obj;
			int num = 1;
			for (int i = 0; i < parameters.Length; i++)
			{
				array[num++] = parameters[i];
			}
			return array;
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x00047688 File Offset: 0x00045888
		public object GetMembershipProviderProperty(string propertyName)
		{
			Type type = typeof(HttpContext).Assembly.GetType("System.Web.Security.Membership");
			BindingFlags invokeAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty;
			if (HttpRuntime.NamedPermissionSet != null)
			{
				HttpRuntime.NamedPermissionSet.PermitOnly();
			}
			return type.InvokeMember(propertyName, invokeAttr, null, null, null, CultureInfo.InvariantCulture);
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x000476DC File Offset: 0x000458DC
		public object CallRoleProviderMethod(string methodName, object[] parameters, Type[] paramTypes)
		{
			Type type = typeof(HttpContext).Assembly.GetType("System.Web.Security.Roles");
			object obj = null;
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			MethodInfo method;
			if (paramTypes != null)
			{
				method = type.GetMethod(methodName, bindingAttr, null, paramTypes, null);
			}
			else
			{
				method = type.GetMethod(methodName, bindingAttr);
			}
			if (method != null)
			{
				if (HttpRuntime.NamedPermissionSet != null)
				{
					HttpRuntime.NamedPermissionSet.PermitOnly();
				}
				obj = method.Invoke(null, parameters);
			}
			object[] array = new object[parameters.Length + 1];
			array[0] = obj;
			int num = 1;
			for (int i = 0; i < parameters.Length; i++)
			{
				array[num++] = parameters[i];
			}
			return array;
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x0004777F File Offset: 0x0004597F
		void IRegisteredObject.Stop(bool immediate)
		{
			HostingEnvironment.UnregisterObject(this);
		}
	}
}
