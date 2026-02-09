using System;
using System.Reflection;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001E6 RID: 486
	internal class ArglessEventHandlerProxy
	{
		// Token: 0x060017FA RID: 6138 RVA: 0x0004B794 File Offset: 0x00049994
		internal ArglessEventHandlerProxy(object target, MethodInfo arglessMethod)
		{
			this._target = target;
			this._arglessMethod = arglessMethod;
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x0004B7AA File Offset: 0x000499AA
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.RestrictedMemberAccess)]
		internal void Callback(object sender, EventArgs e)
		{
			this._arglessMethod.Invoke(this._target, new object[0]);
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x0004B7C4 File Offset: 0x000499C4
		internal EventHandler Handler
		{
			get
			{
				return new EventHandler(this.Callback);
			}
		}

		// Token: 0x04001763 RID: 5987
		private object _target;

		// Token: 0x04001764 RID: 5988
		private MethodInfo _arglessMethod;
	}
}
