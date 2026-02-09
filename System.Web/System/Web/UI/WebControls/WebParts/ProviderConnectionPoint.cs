using System;
using System.Reflection;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000562 RID: 1378
	public class ProviderConnectionPoint : ConnectionPoint
	{
		// Token: 0x06004604 RID: 17924 RVA: 0x000E6F10 File Offset: 0x000E5110
		static ProviderConnectionPoint()
		{
			ConstructorInfo constructor = typeof(ProviderConnectionPoint).GetConstructors()[0];
			ProviderConnectionPoint.ConstructorTypes = WebPartUtil.GetTypesForConstructor(constructor);
		}

		// Token: 0x06004605 RID: 17925 RVA: 0x000E1872 File Offset: 0x000DFA72
		public ProviderConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections) : base(callbackMethod, interfaceType, controlType, displayName, id, allowsMultipleConnections)
		{
		}

		// Token: 0x06004606 RID: 17926 RVA: 0x000E6F3A File Offset: 0x000E513A
		public virtual ConnectionInterfaceCollection GetSecondaryInterfaces(Control control)
		{
			return ConnectionInterfaceCollection.Empty;
		}

		// Token: 0x06004607 RID: 17927 RVA: 0x000E6F41 File Offset: 0x000E5141
		public virtual object GetObject(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			return base.CallbackMethod.Invoke(control, null);
		}

		// Token: 0x0400268A RID: 9866
		internal static readonly Type[] ConstructorTypes;
	}
}
