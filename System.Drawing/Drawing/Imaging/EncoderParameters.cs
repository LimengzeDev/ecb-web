using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Drawing.Imaging
{
	// Token: 0x0200009A RID: 154
	public sealed class EncoderParameters : IDisposable
	{
		// Token: 0x06000946 RID: 2374 RVA: 0x0002398E File Offset: 0x00021B8E
		public EncoderParameters(int count)
		{
			this.param = new EncoderParameter[count];
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x000239A2 File Offset: 0x00021BA2
		public EncoderParameters()
		{
			this.param = new EncoderParameter[1];
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x000239B6 File Offset: 0x00021BB6
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x000239BE File Offset: 0x00021BBE
		public EncoderParameter[] Param
		{
			get
			{
				return this.param;
			}
			set
			{
				this.param = value;
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x000239C8 File Offset: 0x00021BC8
		internal IntPtr ConvertToMemory()
		{
			int num = Marshal.SizeOf(typeof(EncoderParameter));
			int num2 = this.param.Length;
			IntPtr intPtr;
			long num3;
			checked
			{
				intPtr = Marshal.AllocHGlobal(num2 * num + Marshal.SizeOf(typeof(IntPtr)));
				if (intPtr == IntPtr.Zero)
				{
					throw SafeNativeMethods.Gdip.StatusException(3);
				}
				Marshal.WriteIntPtr(intPtr, (IntPtr)num2);
				num3 = (long)intPtr + unchecked((long)Marshal.SizeOf(typeof(IntPtr)));
			}
			for (int i = 0; i < num2; i++)
			{
				Marshal.StructureToPtr(this.param[i], (IntPtr)(num3 + (long)(i * num)), false);
			}
			return intPtr;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00023A6C File Offset: 0x00021C6C
		internal static EncoderParameters ConvertFromMemory(IntPtr memory)
		{
			if (memory == IntPtr.Zero)
			{
				throw SafeNativeMethods.Gdip.StatusException(2);
			}
			int num = Marshal.ReadIntPtr(memory).ToInt32();
			EncoderParameters encoderParameters = new EncoderParameters(num);
			int num2 = Marshal.SizeOf(typeof(EncoderParameter));
			long num3 = (long)memory + (long)Marshal.SizeOf(typeof(IntPtr));
			IntSecurity.UnmanagedCode.Assert();
			try
			{
				for (int i = 0; i < num; i++)
				{
					Guid guid = (Guid)UnsafeNativeMethods.PtrToStructure((IntPtr)((long)(i * num2) + num3), typeof(Guid));
					int numberValues = Marshal.ReadInt32((IntPtr)((long)(i * num2) + num3 + 16L));
					EncoderParameterValueType type = (EncoderParameterValueType)Marshal.ReadInt32((IntPtr)((long)(i * num2) + num3 + 20L));
					IntPtr value = Marshal.ReadIntPtr((IntPtr)((long)(i * num2) + num3 + 24L));
					encoderParameters.param[i] = new EncoderParameter(new Encoder(guid), numberValues, type, value);
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return encoderParameters;
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00023B88 File Offset: 0x00021D88
		public void Dispose()
		{
			foreach (EncoderParameter encoderParameter in this.param)
			{
				if (encoderParameter != null)
				{
					encoderParameter.Dispose();
				}
			}
			this.param = null;
		}

		// Token: 0x04000883 RID: 2179
		private EncoderParameter[] param;
	}
}
