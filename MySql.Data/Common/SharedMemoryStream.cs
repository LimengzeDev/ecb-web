using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using MySql.Data.MySqlClient;

namespace MySql.Data.Common
{
	// Token: 0x02000065 RID: 101
	internal class SharedMemoryStream : Stream
	{
		// Token: 0x06000542 RID: 1346 RVA: 0x0001F8A6 File Offset: 0x0001E8A6
		public SharedMemoryStream(string memName)
		{
			this.memoryName = memName;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001F8B5 File Offset: 0x0001E8B5
		public void Open(uint timeOut)
		{
			this.GetConnectNumber(timeOut);
			this.SetupEvents();
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001F8C4 File Offset: 0x0001E8C4
		public override void Close()
		{
			SharedMemoryStream.UnmapViewOfFile(this.dataView);
			SharedMemoryStream.CloseHandle(this.dataMap);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001F8E0 File Offset: 0x0001E8E0
		private void GetConnectNumber(uint timeOut)
		{
			AutoResetEvent autoResetEvent = new AutoResetEvent(false);
			IntPtr existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, this.memoryName + "_CONNECT_REQUEST");
			autoResetEvent.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			AutoResetEvent autoResetEvent2 = new AutoResetEvent(false);
			existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, this.memoryName + "_CONNECT_ANSWER");
			autoResetEvent2.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			IntPtr hFileMappingObject = SharedMemoryStream.OpenFileMapping(2U, false, this.memoryName + "_CONNECT_DATA");
			IntPtr ptr = SharedMemoryStream.MapViewOfFile(hFileMappingObject, 2U, 0U, 0U, (IntPtr)4);
			if (!autoResetEvent.Set())
			{
				throw new MySqlException("Failed to open shared memory connection");
			}
			autoResetEvent2.WaitOne((int)(timeOut * 1000U), false);
			this.connectNumber = Marshal.ReadInt32(ptr);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001F9A8 File Offset: 0x0001E9A8
		private void SetupEvents()
		{
			string str = this.memoryName + "_" + this.connectNumber;
			this.dataMap = SharedMemoryStream.OpenFileMapping(2U, false, str + "_DATA");
			this.dataView = SharedMemoryStream.MapViewOfFile(this.dataMap, 2U, 0U, 0U, (IntPtr)16004);
			this.serverWrote = new AutoResetEvent(false);
			IntPtr existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, str + "_SERVER_WROTE");
			this.serverWrote.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			this.serverRead = new AutoResetEvent(false);
			existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, str + "_SERVER_READ");
			this.serverRead.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			this.clientWrote = new AutoResetEvent(false);
			existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, str + "_CLIENT_WROTE");
			this.clientWrote.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			this.clientRead = new AutoResetEvent(false);
			existingHandle = SharedMemoryStream.OpenEvent(1048578U, false, str + "_CLIENT_READ");
			this.clientRead.SafeWaitHandle = new SafeWaitHandle(existingHandle, true);
			this.serverRead.Set();
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001FAE7 File Offset: 0x0001EAE7
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0001FAEA File Offset: 0x0001EAEA
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0001FAED File Offset: 0x0001EAED
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0001FAF0 File Offset: 0x0001EAF0
		public override long Length
		{
			get
			{
				throw new NotSupportedException("SharedMemoryStream does not support seeking - length");
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0001FAFC File Offset: 0x0001EAFC
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x0001FB08 File Offset: 0x0001EB08
		public override long Position
		{
			get
			{
				throw new NotSupportedException("SharedMemoryStream does not support seeking - postition");
			}
			set
			{
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0001FB0A File Offset: 0x0001EB0A
		public override void Flush()
		{
			SharedMemoryStream.FlushViewOfFile(this.dataView, 0U);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001FB1C File Offset: 0x0001EB1C
		public bool IsClosed()
		{
			bool result;
			try
			{
				this.dataView = SharedMemoryStream.MapViewOfFile(this.dataMap, 2U, 0U, 0U, (IntPtr)16004);
				if (this.dataView == IntPtr.Zero)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0001FB78 File Offset: 0x0001EB78
		public override int Read(byte[] buffer, int offset, int count)
		{
			while (this.bytesLeft == 0)
			{
				while (!this.serverWrote.WaitOne(500, false))
				{
					if (this.IsClosed())
					{
						return 0;
					}
				}
				this.bytesLeft = Marshal.ReadInt32(this.dataView);
				this.position = 4;
			}
			int num = Math.Min(count, this.bytesLeft);
			long num2 = this.dataView.ToInt64() + (long)this.position;
			int i = 0;
			while (i < num)
			{
				buffer[offset + i] = Marshal.ReadByte((IntPtr)(num2 + (long)i));
				i++;
				this.position++;
			}
			this.bytesLeft -= num;
			if (this.bytesLeft == 0)
			{
				this.clientRead.Set();
			}
			return num;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001FC35 File Offset: 0x0001EC35
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException("SharedMemoryStream does not support seeking");
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0001FC44 File Offset: 0x0001EC44
		public override void Write(byte[] buffer, int offset, int count)
		{
			int i = count;
			int num = offset;
			while (i > 0)
			{
				if (!this.serverRead.WaitOne())
				{
					throw new MySqlException("Writing to shared memory failed");
				}
				int num2 = Math.Min(i, 16004);
				long num3 = this.dataView.ToInt64() + 4L;
				Marshal.WriteInt32(this.dataView, num2);
				int j = 0;
				while (j < num2)
				{
					Marshal.WriteByte((IntPtr)(num3 + (long)j), buffer[num]);
					j++;
					num++;
				}
				i -= num2;
				if (!this.clientWrote.Set())
				{
					throw new MySqlException("Writing to shared memory failed");
				}
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0001FCE2 File Offset: 0x0001ECE2
		public override void SetLength(long value)
		{
			throw new NotSupportedException("SharedMemoryStream does not support seeking");
		}

		// Token: 0x06000553 RID: 1363
		[DllImport("kernel32.dll")]
		private static extern IntPtr OpenEvent(uint dwDesiredAccess, bool bInheritHandle, string lpName);

		// Token: 0x06000554 RID: 1364
		[DllImport("kernel32.dll")]
		private static extern IntPtr OpenFileMapping(uint dwDesiredAccess, bool bInheritHandle, string lpName);

		// Token: 0x06000555 RID: 1365
		[DllImport("kernel32.dll")]
		private static extern IntPtr MapViewOfFile(IntPtr hFileMappingObject, uint dwDesiredAccess, uint dwFileOffsetHigh, uint dwFileOffsetLow, IntPtr dwNumberOfBytesToMap);

		// Token: 0x06000556 RID: 1366
		[DllImport("kernel32.dll")]
		private static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

		// Token: 0x06000557 RID: 1367
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern int CloseHandle(IntPtr hObject);

		// Token: 0x06000558 RID: 1368
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern int FlushViewOfFile(IntPtr address, uint numBytes);

		// Token: 0x04000365 RID: 869
		private const uint SYNCHRONIZE = 1048576U;

		// Token: 0x04000366 RID: 870
		private const uint EVENT_MODIFY_STATE = 2U;

		// Token: 0x04000367 RID: 871
		private const uint FILE_MAP_WRITE = 2U;

		// Token: 0x04000368 RID: 872
		private const int BUFFERLENGTH = 16004;

		// Token: 0x04000369 RID: 873
		private string memoryName;

		// Token: 0x0400036A RID: 874
		private AutoResetEvent serverRead;

		// Token: 0x0400036B RID: 875
		private AutoResetEvent serverWrote;

		// Token: 0x0400036C RID: 876
		private AutoResetEvent clientRead;

		// Token: 0x0400036D RID: 877
		private AutoResetEvent clientWrote;

		// Token: 0x0400036E RID: 878
		private IntPtr dataMap;

		// Token: 0x0400036F RID: 879
		private IntPtr dataView;

		// Token: 0x04000370 RID: 880
		private int bytesLeft;

		// Token: 0x04000371 RID: 881
		private int position;

		// Token: 0x04000372 RID: 882
		private int connectNumber;
	}
}
