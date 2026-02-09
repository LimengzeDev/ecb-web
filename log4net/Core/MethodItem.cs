using System;
using System.Collections;
using System.Reflection;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000072 RID: 114
	[Serializable]
	public class MethodItem
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x000114D8 File Offset: 0x000104D8
		public MethodItem()
		{
			this.m_name = "?";
			this.m_parameters = new string[0];
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x000114FA File Offset: 0x000104FA
		public MethodItem(string name) : this()
		{
			this.m_name = name;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0001150C File Offset: 0x0001050C
		public MethodItem(string name, string[] parameters) : this(name)
		{
			this.m_parameters = parameters;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0001151F File Offset: 0x0001051F
		public MethodItem(MethodBase methodBase) : this(methodBase.Name, MethodItem.GetMethodParameterNames(methodBase))
		{
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00011538 File Offset: 0x00010538
		private static string[] GetMethodParameterNames(MethodBase methodBase)
		{
			ArrayList arrayList = new ArrayList();
			try
			{
				ParameterInfo[] parameters = methodBase.GetParameters();
				int upperBound = parameters.GetUpperBound(0);
				for (int i = 0; i <= upperBound; i++)
				{
					arrayList.Add(parameters[i].ParameterType + " " + parameters[i].Name);
				}
			}
			catch (Exception exception)
			{
				LogLog.Error(MethodItem.declaringType, "An exception ocurred while retreiving method parameters.", exception);
			}
			return (string[])arrayList.ToArray(typeof(string));
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x000115DC File Offset: 0x000105DC
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x000115F4 File Offset: 0x000105F4
		public string[] Parameters
		{
			get
			{
				return this.m_parameters;
			}
		}

		// Token: 0x040001C5 RID: 453
		private const string NA = "?";

		// Token: 0x040001C6 RID: 454
		private readonly string m_name;

		// Token: 0x040001C7 RID: 455
		private readonly string[] m_parameters;

		// Token: 0x040001C8 RID: 456
		private static readonly Type declaringType = typeof(MethodItem);
	}
}
