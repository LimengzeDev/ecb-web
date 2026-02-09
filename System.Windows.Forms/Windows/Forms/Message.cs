using System;
using System.Security;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020002E8 RID: 744
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public struct Message
	{
		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06002CEB RID: 11499 RVA: 0x000D0FB3 File Offset: 0x000CF1B3
		// (set) Token: 0x06002CEC RID: 11500 RVA: 0x000D0FBB File Offset: 0x000CF1BB
		public IntPtr HWnd
		{
			get
			{
				return this.hWnd;
			}
			set
			{
				this.hWnd = value;
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06002CED RID: 11501 RVA: 0x000D0FC4 File Offset: 0x000CF1C4
		// (set) Token: 0x06002CEE RID: 11502 RVA: 0x000D0FCC File Offset: 0x000CF1CC
		public int Msg
		{
			get
			{
				return this.msg;
			}
			set
			{
				this.msg = value;
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06002CEF RID: 11503 RVA: 0x000D0FD5 File Offset: 0x000CF1D5
		// (set) Token: 0x06002CF0 RID: 11504 RVA: 0x000D0FDD File Offset: 0x000CF1DD
		public IntPtr WParam
		{
			get
			{
				return this.wparam;
			}
			set
			{
				this.wparam = value;
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06002CF1 RID: 11505 RVA: 0x000D0FE6 File Offset: 0x000CF1E6
		// (set) Token: 0x06002CF2 RID: 11506 RVA: 0x000D0FEE File Offset: 0x000CF1EE
		public IntPtr LParam
		{
			get
			{
				return this.lparam;
			}
			set
			{
				this.lparam = value;
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06002CF3 RID: 11507 RVA: 0x000D0FF7 File Offset: 0x000CF1F7
		// (set) Token: 0x06002CF4 RID: 11508 RVA: 0x000D0FFF File Offset: 0x000CF1FF
		public IntPtr Result
		{
			get
			{
				return this.result;
			}
			set
			{
				this.result = value;
			}
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x000D1008 File Offset: 0x000CF208
		public object GetLParam(Type cls)
		{
			return UnsafeNativeMethods.PtrToStructure(this.lparam, cls);
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x000D1018 File Offset: 0x000CF218
		public static Message Create(IntPtr hWnd, int msg, IntPtr wparam, IntPtr lparam)
		{
			return new Message
			{
				hWnd = hWnd,
				msg = msg,
				wparam = wparam,
				lparam = lparam,
				result = IntPtr.Zero
			};
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x000D105C File Offset: 0x000CF25C
		public override bool Equals(object o)
		{
			if (!(o is Message))
			{
				return false;
			}
			Message message = (Message)o;
			return this.hWnd == message.hWnd && this.msg == message.msg && this.wparam == message.wparam && this.lparam == message.lparam && this.result == message.result;
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x000D10D4 File Offset: 0x000CF2D4
		public static bool operator !=(Message a, Message b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x000D10EC File Offset: 0x000CF2EC
		public static bool operator ==(Message a, Message b)
		{
			return a.Equals(b);
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x000D1101 File Offset: 0x000CF301
		public override int GetHashCode()
		{
			return (int)this.hWnd << 4 | this.msg;
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x000D1118 File Offset: 0x000CF318
		public override string ToString()
		{
			bool flag = false;
			try
			{
				IntSecurity.UnmanagedCode.Demand();
				flag = true;
			}
			catch (SecurityException)
			{
			}
			if (flag)
			{
				return MessageDecoder.ToString(this);
			}
			return base.ToString();
		}

		// Token: 0x0400132B RID: 4907
		private IntPtr hWnd;

		// Token: 0x0400132C RID: 4908
		private int msg;

		// Token: 0x0400132D RID: 4909
		private IntPtr wparam;

		// Token: 0x0400132E RID: 4910
		private IntPtr lparam;

		// Token: 0x0400132F RID: 4911
		private IntPtr result;
	}
}
