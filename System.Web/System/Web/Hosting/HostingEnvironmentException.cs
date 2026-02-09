using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	// Token: 0x020007AD RID: 1965
	[Serializable]
	internal class HostingEnvironmentException : Exception
	{
		// Token: 0x06005DAB RID: 23979 RVA: 0x00144AE2 File Offset: 0x00142CE2
		protected HostingEnvironmentException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this._details = info.GetString("_details");
		}

		// Token: 0x06005DAC RID: 23980 RVA: 0x00144AFD File Offset: 0x00142CFD
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("_details", this._details);
		}

		// Token: 0x06005DAD RID: 23981 RVA: 0x00144B18 File Offset: 0x00142D18
		internal HostingEnvironmentException(string message, string details) : base(message)
		{
			this._details = details;
		}

		// Token: 0x17001B52 RID: 6994
		// (get) Token: 0x06005DAE RID: 23982 RVA: 0x00144B28 File Offset: 0x00142D28
		internal string Details
		{
			get
			{
				if (this._details == null)
				{
					return string.Empty;
				}
				return this._details;
			}
		}

		// Token: 0x0400312F RID: 12591
		private string _details;
	}
}
