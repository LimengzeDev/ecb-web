using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200057C RID: 1404
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[Serializable]
	public class LicenseException : SystemException
	{
		// Token: 0x060033EE RID: 13294 RVA: 0x000E37EC File Offset: 0x000E19EC
		public LicenseException(Type type) : this(type, null, SR.GetString("LicExceptionTypeOnly", new object[]
		{
			type.FullName
		}))
		{
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x000E380F File Offset: 0x000E1A0F
		public LicenseException(Type type, object instance) : this(type, null, SR.GetString("LicExceptionTypeAndInstance", new object[]
		{
			type.FullName,
			instance.GetType().FullName
		}))
		{
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x000E3840 File Offset: 0x000E1A40
		public LicenseException(Type type, object instance, string message) : base(message)
		{
			this.type = type;
			this.instance = instance;
			base.HResult = -2146232063;
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x000E3862 File Offset: 0x000E1A62
		public LicenseException(Type type, object instance, string message, Exception innerException) : base(message, innerException)
		{
			this.type = type;
			this.instance = instance;
			base.HResult = -2146232063;
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x000E3888 File Offset: 0x000E1A88
		protected LicenseException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.type = (Type)info.GetValue("type", typeof(Type));
			this.instance = info.GetValue("instance", typeof(object));
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x060033F3 RID: 13299 RVA: 0x000E38D8 File Offset: 0x000E1AD8
		public Type LicensedType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x000E38E0 File Offset: 0x000E1AE0
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("type", this.type);
			info.AddValue("instance", this.instance);
			base.GetObjectData(info, context);
		}

		// Token: 0x040029A5 RID: 10661
		private Type type;

		// Token: 0x040029A6 RID: 10662
		private object instance;
	}
}
