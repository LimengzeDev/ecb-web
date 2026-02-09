using System;
using System.Runtime.InteropServices;

namespace MySql.Data.Common
{
	// Token: 0x02000049 RID: 73
	internal class NativeMethods
	{
		// Token: 0x06000420 RID: 1056 RVA: 0x0001A6FC File Offset: 0x000196FC
		private NativeMethods()
		{
		}

		// Token: 0x06000421 RID: 1057
		[DllImport("Kernel32")]
		public static extern int CreateFile(string fileName, uint desiredAccess, uint shareMode, NativeMethods.SecurityAttributes securityAttributes, uint creationDisposition, uint flagsAndAttributes, uint templateFile);

		// Token: 0x06000422 RID: 1058
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool PeekNamedPipe(IntPtr handle, byte[] buffer, uint nBufferSize, ref uint bytesRead, ref uint bytesAvail, ref uint BytesLeftThisMessage);

		// Token: 0x06000423 RID: 1059
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool ReadFile(IntPtr hFile, [Out] byte[] lpBuffer, uint nNumberOfBytesToRead, out uint lpNumberOfBytesRead, IntPtr lpOverlapped);

		// Token: 0x06000424 RID: 1060
		[DllImport("Kernel32")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WriteFile(IntPtr hFile, [In] byte[] buffer, uint numberOfBytesToWrite, out uint numberOfBytesWritten, IntPtr lpOverlapped);

		// Token: 0x06000425 RID: 1061
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool CloseHandle(IntPtr handle);

		// Token: 0x06000426 RID: 1062
		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool FlushFileBuffers(IntPtr handle);

		// Token: 0x06000427 RID: 1063
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern IntPtr socket(int af, int type, int protocol);

		// Token: 0x06000428 RID: 1064
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern int ioctlsocket(IntPtr socket, uint cmd, ref uint arg);

		// Token: 0x06000429 RID: 1065
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern int WSAIoctl(IntPtr s, uint dwIoControlCode, byte[] inBuffer, uint cbInBuffer, byte[] outBuffer, uint cbOutBuffer, IntPtr lpcbBytesReturned, IntPtr lpOverlapped, IntPtr lpCompletionRoutine);

		// Token: 0x0600042A RID: 1066
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern int WSAGetLastError();

		// Token: 0x0600042B RID: 1067
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern int connect(IntPtr socket, byte[] addr, int addrlen);

		// Token: 0x0600042C RID: 1068
		[DllImport("ws2_32.dll", SetLastError = true)]
		public static extern int recv(IntPtr socket, byte[] buff, int len, int flags);

		// Token: 0x0600042D RID: 1069
		[DllImport("ws2_32.Dll", SetLastError = true)]
		public static extern int send(IntPtr socket, byte[] buff, int len, int flags);

		// Token: 0x040002F0 RID: 752
		public const uint GENERIC_READ = 2147483648U;

		// Token: 0x040002F1 RID: 753
		public const uint GENERIC_WRITE = 1073741824U;

		// Token: 0x040002F2 RID: 754
		public const int INVALIDpipeHandle_VALUE = -1;

		// Token: 0x040002F3 RID: 755
		public const uint FILE_FLAG_OVERLAPPED = 1073741824U;

		// Token: 0x040002F4 RID: 756
		public const uint FILE_FLAG_NO_BUFFERING = 536870912U;

		// Token: 0x040002F5 RID: 757
		public const uint OPEN_EXISTING = 3U;

		// Token: 0x0200004A RID: 74
		[StructLayout(LayoutKind.Sequential)]
		public class SecurityAttributes
		{
			// Token: 0x0600042E RID: 1070 RVA: 0x0001A704 File Offset: 0x00019704
			public SecurityAttributes()
			{
				this.Length = Marshal.SizeOf(typeof(NativeMethods.SecurityAttributes));
			}

			// Token: 0x040002F6 RID: 758
			public int Length;

			// Token: 0x040002F7 RID: 759
			public IntPtr securityDescriptor = IntPtr.Zero;

			// Token: 0x040002F8 RID: 760
			public bool inheritHandle;
		}
	}
}
