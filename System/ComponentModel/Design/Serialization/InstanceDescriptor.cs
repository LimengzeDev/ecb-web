using System;
using System.Collections;
using System.Reflection;
using System.Security.Permissions;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x0200060D RID: 1549
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class InstanceDescriptor
	{
		// Token: 0x060038BD RID: 14525 RVA: 0x000F1103 File Offset: 0x000EF303
		public InstanceDescriptor(MemberInfo member, ICollection arguments) : this(member, arguments, true)
		{
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x000F1110 File Offset: 0x000EF310
		public InstanceDescriptor(MemberInfo member, ICollection arguments, bool isComplete)
		{
			this.member = member;
			this.isComplete = isComplete;
			if (arguments == null)
			{
				this.arguments = new object[0];
			}
			else
			{
				object[] array = new object[arguments.Count];
				arguments.CopyTo(array, 0);
				this.arguments = array;
			}
			if (member is FieldInfo)
			{
				FieldInfo fieldInfo = (FieldInfo)member;
				if (!fieldInfo.IsStatic)
				{
					throw new ArgumentException(SR.GetString("InstanceDescriptorMustBeStatic"));
				}
				if (this.arguments.Count != 0)
				{
					throw new ArgumentException(SR.GetString("InstanceDescriptorLengthMismatch"));
				}
			}
			else if (member is ConstructorInfo)
			{
				ConstructorInfo constructorInfo = (ConstructorInfo)member;
				if (constructorInfo.IsStatic)
				{
					throw new ArgumentException(SR.GetString("InstanceDescriptorCannotBeStatic"));
				}
				if (this.arguments.Count != constructorInfo.GetParameters().Length)
				{
					throw new ArgumentException(SR.GetString("InstanceDescriptorLengthMismatch"));
				}
			}
			else if (member is MethodInfo)
			{
				MethodInfo methodInfo = (MethodInfo)member;
				if (!methodInfo.IsStatic)
				{
					throw new ArgumentException(SR.GetString("InstanceDescriptorMustBeStatic"));
				}
				if (this.arguments.Count != methodInfo.GetParameters().Length)
				{
					throw new ArgumentException(SR.GetString("InstanceDescriptorLengthMismatch"));
				}
			}
			else if (member is PropertyInfo)
			{
				PropertyInfo propertyInfo = (PropertyInfo)member;
				if (!propertyInfo.CanRead)
				{
					throw new ArgumentException(SR.GetString("InstanceDescriptorMustBeReadable"));
				}
				MethodInfo getMethod = propertyInfo.GetGetMethod();
				if (getMethod != null && !getMethod.IsStatic)
				{
					throw new ArgumentException(SR.GetString("InstanceDescriptorMustBeStatic"));
				}
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x060038BF RID: 14527 RVA: 0x000F1294 File Offset: 0x000EF494
		public ICollection Arguments
		{
			get
			{
				return this.arguments;
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x060038C0 RID: 14528 RVA: 0x000F129C File Offset: 0x000EF49C
		public bool IsComplete
		{
			get
			{
				return this.isComplete;
			}
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x060038C1 RID: 14529 RVA: 0x000F12A4 File Offset: 0x000EF4A4
		public MemberInfo MemberInfo
		{
			get
			{
				return this.member;
			}
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x000F12AC File Offset: 0x000EF4AC
		public object Invoke()
		{
			object[] array = new object[this.arguments.Count];
			this.arguments.CopyTo(array, 0);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] is InstanceDescriptor)
				{
					array[i] = ((InstanceDescriptor)array[i]).Invoke();
				}
			}
			if (this.member is ConstructorInfo)
			{
				return ((ConstructorInfo)this.member).Invoke(array);
			}
			if (this.member is MethodInfo)
			{
				return ((MethodInfo)this.member).Invoke(null, array);
			}
			if (this.member is PropertyInfo)
			{
				return ((PropertyInfo)this.member).GetValue(null, array);
			}
			if (this.member is FieldInfo)
			{
				return ((FieldInfo)this.member).GetValue(null);
			}
			return null;
		}

		// Token: 0x04002B55 RID: 11093
		private MemberInfo member;

		// Token: 0x04002B56 RID: 11094
		private ICollection arguments;

		// Token: 0x04002B57 RID: 11095
		private bool isComplete;
	}
}
