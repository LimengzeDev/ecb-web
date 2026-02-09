using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI
{
	// Token: 0x0200032C RID: 812
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ViewStateModeByIdAttribute : Attribute
	{
		// Token: 0x060025DD RID: 9693 RVA: 0x0007CA90 File Offset: 0x0007AC90
		internal static bool IsEnabled(Type type)
		{
			if (!ViewStateModeByIdAttribute._viewStateIdTypes.ContainsKey(type))
			{
				AttributeCollection attributes = TypeDescriptor.GetAttributes(type);
				ViewStateModeByIdAttribute viewStateModeByIdAttribute = (ViewStateModeByIdAttribute)attributes[typeof(ViewStateModeByIdAttribute)];
				ViewStateModeByIdAttribute._viewStateIdTypes[type] = (viewStateModeByIdAttribute != null);
			}
			return (bool)ViewStateModeByIdAttribute._viewStateIdTypes[type];
		}

		// Token: 0x04001DA0 RID: 7584
		private static Hashtable _viewStateIdTypes = Hashtable.Synchronized(new Hashtable());
	}
}
