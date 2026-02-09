using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200054D RID: 1357
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class EventDescriptor : MemberDescriptor
	{
		// Token: 0x060032F6 RID: 13046 RVA: 0x000E2934 File Offset: 0x000E0B34
		protected EventDescriptor(string name, Attribute[] attrs) : base(name, attrs)
		{
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x000E293E File Offset: 0x000E0B3E
		protected EventDescriptor(MemberDescriptor descr) : base(descr)
		{
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x000E2947 File Offset: 0x000E0B47
		protected EventDescriptor(MemberDescriptor descr, Attribute[] attrs) : base(descr, attrs)
		{
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x060032F9 RID: 13049
		public abstract Type ComponentType { get; }

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x060032FA RID: 13050
		public abstract Type EventType { get; }

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x060032FB RID: 13051
		public abstract bool IsMulticast { get; }

		// Token: 0x060032FC RID: 13052
		public abstract void AddEventHandler(object component, Delegate value);

		// Token: 0x060032FD RID: 13053
		public abstract void RemoveEventHandler(object component, Delegate value);
	}
}
