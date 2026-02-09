using System;
using System.ComponentModel;
using System.Resources;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x02000046 RID: 70
	internal class DesignUtil
	{
		// Token: 0x06000411 RID: 1041 RVA: 0x00013CD0 File Offset: 0x00012CD0
		internal static ResourceManager GetResourceManager()
		{
			if (DesignUtil._ResourceManager == null)
			{
				Type typeFromHandle = typeof(DesignUtil);
				DesignUtil._ResourceManager = new ResourceManager(typeFromHandle.Namespace, typeFromHandle.Module.Assembly);
			}
			return DesignUtil._ResourceManager;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00013D10 File Offset: 0x00012D10
		internal static string GetStringResource(string name)
		{
			return (string)DesignUtil.GetResourceManager().GetObject(name);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00013D30 File Offset: 0x00012D30
		internal static PropertyDescriptor GetPropertyDescriptor(object obj, string propName)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
			if (properties != null)
			{
				foreach (object obj2 in properties)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj2;
					if (propertyDescriptor.Name == propName)
					{
						return propertyDescriptor;
					}
				}
			}
			return null;
		}

		// Token: 0x040000B6 RID: 182
		private static ResourceManager _ResourceManager = null;
	}
}
