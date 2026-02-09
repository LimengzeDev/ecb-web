using System;
using System.Reflection;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000534 RID: 1332
	public class ConsumerConnectionPoint : ConnectionPoint
	{
		// Token: 0x060043ED RID: 17389 RVA: 0x000E1848 File Offset: 0x000DFA48
		static ConsumerConnectionPoint()
		{
			ConstructorInfo constructor = typeof(ConsumerConnectionPoint).GetConstructors()[0];
			ConsumerConnectionPoint.ConstructorTypes = WebPartUtil.GetTypesForConstructor(constructor);
		}

		// Token: 0x060043EE RID: 17390 RVA: 0x000E1872 File Offset: 0x000DFA72
		public ConsumerConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections) : base(callbackMethod, interfaceType, controlType, displayName, id, allowsMultipleConnections)
		{
		}

		// Token: 0x060043EF RID: 17391 RVA: 0x000E1883 File Offset: 0x000DFA83
		public virtual void SetObject(Control control, object data)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			base.CallbackMethod.Invoke(control, new object[]
			{
				data
			});
		}

		// Token: 0x060043F0 RID: 17392 RVA: 0x000098C3 File Offset: 0x00007AC3
		public virtual bool SupportsConnection(Control control, ConnectionInterfaceCollection secondaryInterfaces)
		{
			return true;
		}

		// Token: 0x04002618 RID: 9752
		internal static readonly Type[] ConstructorTypes;
	}
}
