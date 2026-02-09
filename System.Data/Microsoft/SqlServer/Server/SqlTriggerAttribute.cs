using System;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000071 RID: 113
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	[Serializable]
	public sealed class SqlTriggerAttribute : Attribute
	{
		// Token: 0x0600054C RID: 1356 RVA: 0x00048C94 File Offset: 0x00048094
		public SqlTriggerAttribute()
		{
			this.m_fName = null;
			this.m_fTarget = null;
			this.m_fEvent = null;
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00048CBC File Offset: 0x000480BC
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00048CD0 File Offset: 0x000480D0
		public string Name
		{
			get
			{
				return this.m_fName;
			}
			set
			{
				this.m_fName = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00048CE4 File Offset: 0x000480E4
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x00048CF8 File Offset: 0x000480F8
		public string Target
		{
			get
			{
				return this.m_fTarget;
			}
			set
			{
				this.m_fTarget = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00048D0C File Offset: 0x0004810C
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00048D20 File Offset: 0x00048120
		public string Event
		{
			get
			{
				return this.m_fEvent;
			}
			set
			{
				this.m_fEvent = value;
			}
		}

		// Token: 0x040001EE RID: 494
		private string m_fName;

		// Token: 0x040001EF RID: 495
		private string m_fTarget;

		// Token: 0x040001F0 RID: 496
		private string m_fEvent;
	}
}
