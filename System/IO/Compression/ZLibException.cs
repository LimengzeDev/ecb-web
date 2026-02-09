using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.IO.Compression
{
	// Token: 0x02000424 RID: 1060
	[Serializable]
	internal class ZLibException : IOException, ISerializable
	{
		// Token: 0x0600279E RID: 10142 RVA: 0x000B633D File Offset: 0x000B453D
		public ZLibException(string message, string zlibErrorContext, int zlibErrorCode, string zlibErrorMessage) : base(message)
		{
			this.Init(zlibErrorContext, (ZLibNative.ErrorCode)zlibErrorCode, zlibErrorMessage);
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x000B6350 File Offset: 0x000B4550
		public ZLibException()
		{
			this.Init();
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x000B635E File Offset: 0x000B455E
		public ZLibException(string message) : base(message)
		{
			this.Init();
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x000B636D File Offset: 0x000B456D
		public ZLibException(string message, Exception inner) : base(message, inner)
		{
			this.Init();
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x000B6380 File Offset: 0x000B4580
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		protected ZLibException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			string @string = info.GetString("zlibErrorContext");
			ZLibNative.ErrorCode @int = (ZLibNative.ErrorCode)info.GetInt32("zlibErrorCode");
			string string2 = info.GetString("zlibErrorMessage");
			this.Init(@string, @int, string2);
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x000B63C2 File Offset: 0x000B45C2
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
			si.AddValue("zlibErrorContext", this.zlibErrorContext);
			si.AddValue("zlibErrorCode", (int)this.zlibErrorCode);
			si.AddValue("zlibErrorMessage", this.zlibErrorMessage);
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x000B63FF File Offset: 0x000B45FF
		private void Init()
		{
			this.Init("", ZLibNative.ErrorCode.Ok, "");
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x000B6412 File Offset: 0x000B4612
		private void Init(string zlibErrorContext, ZLibNative.ErrorCode zlibErrorCode, string zlibErrorMessage)
		{
			this.zlibErrorContext = zlibErrorContext;
			this.zlibErrorCode = zlibErrorCode;
			this.zlibErrorMessage = zlibErrorMessage;
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x060027A6 RID: 10150 RVA: 0x000B6429 File Offset: 0x000B4629
		public string ZLibContext
		{
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.zlibErrorContext;
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060027A7 RID: 10151 RVA: 0x000B6431 File Offset: 0x000B4631
		public int ZLibErrorCode
		{
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return (int)this.zlibErrorCode;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060027A8 RID: 10152 RVA: 0x000B6439 File Offset: 0x000B4639
		public string ZLibErrorMessage
		{
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.zlibErrorMessage;
			}
		}

		// Token: 0x04002170 RID: 8560
		private string zlibErrorContext;

		// Token: 0x04002171 RID: 8561
		private string zlibErrorMessage;

		// Token: 0x04002172 RID: 8562
		private ZLibNative.ErrorCode zlibErrorCode;
	}
}
