using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Win32;

namespace System.ComponentModel
{
	// Token: 0x020005BA RID: 1466
	[SuppressUnmanagedCodeSecurity]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[Serializable]
	public class Win32Exception : ExternalException, ISerializable
	{
		// Token: 0x060036FB RID: 14075 RVA: 0x000EEDA3 File Offset: 0x000ECFA3
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public Win32Exception() : this(Marshal.GetLastWin32Error())
		{
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x000EEDB0 File Offset: 0x000ECFB0
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public Win32Exception(int error) : this(error, Win32Exception.GetErrorMessage(error))
		{
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x000EEDBF File Offset: 0x000ECFBF
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public Win32Exception(int error, string message) : base(message)
		{
			this.nativeErrorCode = error;
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x000EEDCF File Offset: 0x000ECFCF
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public Win32Exception(string message) : this(Marshal.GetLastWin32Error(), message)
		{
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x000EEDDD File Offset: 0x000ECFDD
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public Win32Exception(string message, Exception innerException) : base(message, innerException)
		{
			this.nativeErrorCode = Marshal.GetLastWin32Error();
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x000EEDF2 File Offset: 0x000ECFF2
		protected Win32Exception(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			IntSecurity.UnmanagedCode.Demand();
			this.nativeErrorCode = info.GetInt32("NativeErrorCode");
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06003701 RID: 14081 RVA: 0x000EEE17 File Offset: 0x000ED017
		public int NativeErrorCode
		{
			get
			{
				return this.nativeErrorCode;
			}
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x000EEE20 File Offset: 0x000ED020
		private static bool TryGetErrorMessage(int error, StringBuilder sb, out string errorMsg)
		{
			errorMsg = "";
			int num = SafeNativeMethods.FormatMessage(12800, IntPtr.Zero, (uint)error, 0, sb, sb.Capacity + 1, null);
			if (num != 0)
			{
				int i;
				for (i = sb.Length; i > 0; i--)
				{
					char c = sb[i - 1];
					if (c > ' ' && c != '.')
					{
						break;
					}
				}
				errorMsg = sb.ToString(0, i);
			}
			else
			{
				if (Marshal.GetLastWin32Error() == 122)
				{
					return false;
				}
				errorMsg = "Unknown error (0x" + Convert.ToString(error, 16) + ")";
			}
			return true;
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x000EEEAC File Offset: 0x000ED0AC
		private static string GetErrorMessage(int error)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			string result;
			while (!Win32Exception.TryGetErrorMessage(error, stringBuilder, out result))
			{
				stringBuilder.Capacity *= 4;
				if (stringBuilder.Capacity >= 66560)
				{
					return "Unknown error (0x" + Convert.ToString(error, 16) + ")";
				}
			}
			return result;
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x000EEF03 File Offset: 0x000ED103
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("NativeErrorCode", this.nativeErrorCode);
			base.GetObjectData(info, context);
		}

		// Token: 0x04002A9E RID: 10910
		private readonly int nativeErrorCode;

		// Token: 0x04002A9F RID: 10911
		private const int MaxAllowedBufferSize = 66560;
	}
}
