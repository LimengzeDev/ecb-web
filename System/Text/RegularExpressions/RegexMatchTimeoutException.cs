using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200069E RID: 1694
	[__DynamicallyInvokable]
	[Serializable]
	public class RegexMatchTimeoutException : TimeoutException, ISerializable
	{
		// Token: 0x06003F18 RID: 16152 RVA: 0x00106E8D File Offset: 0x0010508D
		[__DynamicallyInvokable]
		public RegexMatchTimeoutException(string regexInput, string regexPattern, TimeSpan matchTimeout) : base(SR.GetString("RegexMatchTimeoutException_Occurred"))
		{
			this.Init(regexInput, regexPattern, matchTimeout);
		}

		// Token: 0x06003F19 RID: 16153 RVA: 0x00106EB5 File Offset: 0x001050B5
		[__DynamicallyInvokable]
		public RegexMatchTimeoutException()
		{
			this.Init();
		}

		// Token: 0x06003F1A RID: 16154 RVA: 0x00106ED0 File Offset: 0x001050D0
		[__DynamicallyInvokable]
		public RegexMatchTimeoutException(string message) : base(message)
		{
			this.Init();
		}

		// Token: 0x06003F1B RID: 16155 RVA: 0x00106EEC File Offset: 0x001050EC
		[__DynamicallyInvokable]
		public RegexMatchTimeoutException(string message, Exception inner) : base(message, inner)
		{
			this.Init();
		}

		// Token: 0x06003F1C RID: 16156 RVA: 0x00106F0C File Offset: 0x0010510C
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		protected RegexMatchTimeoutException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			string @string = info.GetString("regexInput");
			string string2 = info.GetString("regexPattern");
			TimeSpan timeout = TimeSpan.FromTicks(info.GetInt64("timeoutTicks"));
			this.Init(@string, string2, timeout);
		}

		// Token: 0x06003F1D RID: 16157 RVA: 0x00106F60 File Offset: 0x00105160
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
			si.AddValue("regexInput", this.regexInput);
			si.AddValue("regexPattern", this.regexPattern);
			si.AddValue("timeoutTicks", this.matchTimeout.Ticks);
		}

		// Token: 0x06003F1E RID: 16158 RVA: 0x00106FAD File Offset: 0x001051AD
		private void Init()
		{
			this.Init("", "", TimeSpan.FromTicks(-1L));
		}

		// Token: 0x06003F1F RID: 16159 RVA: 0x00106FC6 File Offset: 0x001051C6
		private void Init(string input, string pattern, TimeSpan timeout)
		{
			this.regexInput = input;
			this.regexPattern = pattern;
			this.matchTimeout = timeout;
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06003F20 RID: 16160 RVA: 0x00106FDD File Offset: 0x001051DD
		[__DynamicallyInvokable]
		public string Pattern
		{
			[__DynamicallyInvokable]
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.regexPattern;
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06003F21 RID: 16161 RVA: 0x00106FE5 File Offset: 0x001051E5
		[__DynamicallyInvokable]
		public string Input
		{
			[__DynamicallyInvokable]
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.regexInput;
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06003F22 RID: 16162 RVA: 0x00106FED File Offset: 0x001051ED
		[__DynamicallyInvokable]
		public TimeSpan MatchTimeout
		{
			[__DynamicallyInvokable]
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.matchTimeout;
			}
		}

		// Token: 0x04002DE6 RID: 11750
		private string regexInput;

		// Token: 0x04002DE7 RID: 11751
		private string regexPattern;

		// Token: 0x04002DE8 RID: 11752
		private TimeSpan matchTimeout = TimeSpan.FromTicks(-1L);
	}
}
