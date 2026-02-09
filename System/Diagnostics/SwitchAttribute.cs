using System;
using System.Collections;
using System.Reflection;

namespace System.Diagnostics
{
	// Token: 0x020004A5 RID: 1189
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event)]
	public sealed class SwitchAttribute : Attribute
	{
		// Token: 0x06002C0E RID: 11278 RVA: 0x000C6D58 File Offset: 0x000C4F58
		public SwitchAttribute(string switchName, Type switchType)
		{
			this.SwitchName = switchName;
			this.SwitchType = switchType;
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06002C0F RID: 11279 RVA: 0x000C6D6E File Offset: 0x000C4F6E
		// (set) Token: 0x06002C10 RID: 11280 RVA: 0x000C6D78 File Offset: 0x000C4F78
		public string SwitchName
		{
			get
			{
				return this.name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(SR.GetString("InvalidNullEmptyArgument", new object[]
					{
						"value"
					}), "value");
				}
				this.name = value;
			}
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06002C11 RID: 11281 RVA: 0x000C6DC5 File Offset: 0x000C4FC5
		// (set) Token: 0x06002C12 RID: 11282 RVA: 0x000C6DCD File Offset: 0x000C4FCD
		public Type SwitchType
		{
			get
			{
				return this.type;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.type = value;
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06002C13 RID: 11283 RVA: 0x000C6DEA File Offset: 0x000C4FEA
		// (set) Token: 0x06002C14 RID: 11284 RVA: 0x000C6DF2 File Offset: 0x000C4FF2
		public string SwitchDescription
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x000C6DFC File Offset: 0x000C4FFC
		public static SwitchAttribute[] GetAll(Assembly assembly)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			ArrayList arrayList = new ArrayList();
			object[] customAttributes = assembly.GetCustomAttributes(typeof(SwitchAttribute), false);
			arrayList.AddRange(customAttributes);
			Type[] types = assembly.GetTypes();
			for (int i = 0; i < types.Length; i++)
			{
				SwitchAttribute.GetAllRecursive(types[i], arrayList);
			}
			SwitchAttribute[] array = new SwitchAttribute[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x000C6E74 File Offset: 0x000C5074
		private static void GetAllRecursive(Type type, ArrayList switchAttribs)
		{
			SwitchAttribute.GetAllRecursive(type, switchAttribs);
			MemberInfo[] members = type.GetMembers(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < members.Length; i++)
			{
				if (!(members[i] is Type))
				{
					SwitchAttribute.GetAllRecursive(members[i], switchAttribs);
				}
			}
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x000C6EB4 File Offset: 0x000C50B4
		private static void GetAllRecursive(MemberInfo member, ArrayList switchAttribs)
		{
			object[] customAttributes = member.GetCustomAttributes(typeof(SwitchAttribute), false);
			switchAttribs.AddRange(customAttributes);
		}

		// Token: 0x0400269B RID: 9883
		private Type type;

		// Token: 0x0400269C RID: 9884
		private string name;

		// Token: 0x0400269D RID: 9885
		private string description;
	}
}
