using System;
using System.Security.Principal;

namespace System.Net
{
	// Token: 0x020000F3 RID: 243
	public class HttpListenerBasicIdentity : GenericIdentity
	{
		// Token: 0x0600087A RID: 2170 RVA: 0x0002F4F9 File Offset: 0x0002D6F9
		public HttpListenerBasicIdentity(string username, string password) : base(username, "Basic")
		{
			this.m_Password = password;
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x0002F50E File Offset: 0x0002D70E
		public virtual string Password
		{
			get
			{
				return this.m_Password;
			}
		}

		// Token: 0x04000DD2 RID: 3538
		private string m_Password;
	}
}
