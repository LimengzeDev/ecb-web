using System;
using System.ComponentModel;
using System.Security;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004E9 RID: 1257
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Event, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public class PerformanceCounterPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06002F77 RID: 12151 RVA: 0x000D65CA File Offset: 0x000D47CA
		public PerformanceCounterPermissionAttribute(SecurityAction action) : base(action)
		{
			this.categoryName = "*";
			this.machineName = ".";
			this.permissionAccess = PerformanceCounterPermissionAccess.Write;
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06002F78 RID: 12152 RVA: 0x000D65F0 File Offset: 0x000D47F0
		// (set) Token: 0x06002F79 RID: 12153 RVA: 0x000D65F8 File Offset: 0x000D47F8
		public string CategoryName
		{
			get
			{
				return this.categoryName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.categoryName = value;
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06002F7A RID: 12154 RVA: 0x000D660F File Offset: 0x000D480F
		// (set) Token: 0x06002F7B RID: 12155 RVA: 0x000D6617 File Offset: 0x000D4817
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
			set
			{
				if (!SyntaxCheck.CheckMachineName(value))
				{
					throw new ArgumentException(SR.GetString("InvalidProperty", new object[]
					{
						"MachineName",
						value
					}));
				}
				this.machineName = value;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06002F7C RID: 12156 RVA: 0x000D664A File Offset: 0x000D484A
		// (set) Token: 0x06002F7D RID: 12157 RVA: 0x000D6652 File Offset: 0x000D4852
		public PerformanceCounterPermissionAccess PermissionAccess
		{
			get
			{
				return this.permissionAccess;
			}
			set
			{
				this.permissionAccess = value;
			}
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x000D665B File Offset: 0x000D485B
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new PerformanceCounterPermission(PermissionState.Unrestricted);
			}
			return new PerformanceCounterPermission(this.PermissionAccess, this.MachineName, this.CategoryName);
		}

		// Token: 0x040027EB RID: 10219
		private string categoryName;

		// Token: 0x040027EC RID: 10220
		private string machineName;

		// Token: 0x040027ED RID: 10221
		private PerformanceCounterPermissionAccess permissionAccess;
	}
}
