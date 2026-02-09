using System;

namespace System.Web.UI
{
	// Token: 0x02000285 RID: 645
	public class EventEntry
	{
		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001E6E RID: 7790 RVA: 0x00061BE3 File Offset: 0x0005FDE3
		// (set) Token: 0x06001E6F RID: 7791 RVA: 0x00061BEB File Offset: 0x0005FDEB
		public string HandlerMethodName
		{
			get
			{
				return this._handlerMethodName;
			}
			set
			{
				this._handlerMethodName = value;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001E70 RID: 7792 RVA: 0x00061BF4 File Offset: 0x0005FDF4
		// (set) Token: 0x06001E71 RID: 7793 RVA: 0x00061BFC File Offset: 0x0005FDFC
		public Type HandlerType
		{
			get
			{
				return this._handlerType;
			}
			set
			{
				this._handlerType = value;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001E72 RID: 7794 RVA: 0x00061C05 File Offset: 0x0005FE05
		// (set) Token: 0x06001E73 RID: 7795 RVA: 0x00061C0D File Offset: 0x0005FE0D
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x04001991 RID: 6545
		private Type _handlerType;

		// Token: 0x04001992 RID: 6546
		private string _handlerMethodName;

		// Token: 0x04001993 RID: 6547
		private string _name;
	}
}
