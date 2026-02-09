using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000696 RID: 1686
	[__DynamicallyInvokable]
	[Serializable]
	public class Group : Capture
	{
		// Token: 0x06003EB7 RID: 16055 RVA: 0x00104B33 File Offset: 0x00102D33
		internal Group(string text, int[] caps, int capcount, string name) : base(text, (capcount == 0) ? 0 : caps[(capcount - 1) * 2], (capcount == 0) ? 0 : caps[capcount * 2 - 1])
		{
			this._caps = caps;
			this._capcount = capcount;
			this._name = name;
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x00104B6C File Offset: 0x00102D6C
		[__DynamicallyInvokable]
		public bool Success
		{
			[__DynamicallyInvokable]
			get
			{
				return this._capcount != 0;
			}
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06003EB9 RID: 16057 RVA: 0x00104B77 File Offset: 0x00102D77
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06003EBA RID: 16058 RVA: 0x00104B7F File Offset: 0x00102D7F
		[__DynamicallyInvokable]
		public CaptureCollection Captures
		{
			[__DynamicallyInvokable]
			get
			{
				if (this._capcoll == null)
				{
					this._capcoll = new CaptureCollection(this);
				}
				return this._capcoll;
			}
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x00104B9C File Offset: 0x00102D9C
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public static Group Synchronized(Group inner)
		{
			if (inner == null)
			{
				throw new ArgumentNullException("inner");
			}
			CaptureCollection captures = inner.Captures;
			if (inner._capcount > 0)
			{
				Capture capture = captures[0];
			}
			return inner;
		}

		// Token: 0x04002DB7 RID: 11703
		internal static Group _emptygroup = new Group(string.Empty, new int[0], 0, string.Empty);

		// Token: 0x04002DB8 RID: 11704
		internal int[] _caps;

		// Token: 0x04002DB9 RID: 11705
		internal int _capcount;

		// Token: 0x04002DBA RID: 11706
		internal CaptureCollection _capcoll;

		// Token: 0x04002DBB RID: 11707
		[OptionalField]
		internal string _name;
	}
}
